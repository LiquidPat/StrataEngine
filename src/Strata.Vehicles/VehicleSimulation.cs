using System.Numerics;
using Strata.Physics;

namespace Strata.Vehicles;

public readonly record struct WheelState(Vector3 Center, bool HasContact, string? Surface, float Grip,
    float NormalLoad, float LongitudinalForce, float LateralForce, float Steering, float Spin, float SuspensionLength);

public readonly record struct VehicleStatistics(int Vehicles, int RigidBodies, int StaticBodies, int Shapes,
    int Awake, int TireContacts, float TotalNormalLoad, float TotalTireForce, int ImpactEvents, int ShapeReplacements,
    float PeakContactImpulse, float MaximumDent);

/// <summary>Fixed-step vehicle simulation with ray suspension, combined tire grip and solved-impact damage.</summary>
public sealed class VehicleSimulation : IDisposable
{
    private readonly RigidBodySpace physics = new();
    private readonly List<Vehicle> vehicles = new();
    public IReadOnlyList<Vehicle> Vehicles => vehicles;
    public const float StepSeconds = 1f / 60;
    public long Tick { get; private set; }

    public void AddStaticBox(ColliderBox box, SurfaceMaterial material) => physics.AddStaticBox(box, material);

    public Vehicle AddVehicle(VehicleDefinition definition, Vector3 origin, Quaternion orientation, Vector3 velocity = default)
    {
        definition.Validate();
        var parts = VehicleGeometry.MassParts(definition);
        var info = physics.AddCompound(parts, origin, orientation, velocity);
        var vehicle = new Vehicle(physics, info, definition, parts);
        vehicles.Add(vehicle);
        return vehicle;
    }

    public void Step(float seconds)
    {
        if (seconds != StepSeconds) throw new ArgumentOutOfRangeException(nameof(seconds), "Vehicle simulation uses 60 Hz fixed steps.");
        foreach (var vehicle in vehicles) vehicle.ApplyTires(seconds);
        physics.Step(seconds);
        foreach (var vehicle in vehicles) vehicle.ReadImpacts();
        // Shape replacement is deferred until every vehicle has read solved contacts for this tick.
        foreach (var vehicle in vehicles) vehicle.UpdateCollision();
        Tick++;
    }

    public VehicleStatistics GetStatistics()
    {
        int awake = 0, contacts = 0, impacts = 0, replacements = 0;
        float load = 0, force = 0, peak = 0, dent = 0;
        foreach (var vehicle in vehicles)
        {
            if (vehicle.Motion.Awake) awake++;
            foreach (var wheel in vehicle.Wheels)
            {
                if (wheel.HasContact) contacts++;
                load += wheel.NormalLoad;
                force += MathF.Sqrt(wheel.LongitudinalForce * wheel.LongitudinalForce + wheel.LateralForce * wheel.LateralForce);
            }
            impacts += vehicle.Shell.ImpactCount;
            replacements += vehicle.ShapeReplacements;
            peak = Math.Max(peak, vehicle.PeakContactImpulse);
            dent = Math.Max(dent, vehicle.Shell.MaximumDent);
        }
        return new VehicleStatistics(vehicles.Count, physics.BodyCount, physics.StaticBodyCount, physics.ShapeCount,
            awake, contacts, load, force, impacts, replacements, peak, dent);
    }

    public void Dispose() => physics.Dispose();
}

public sealed class Vehicle
{
    private readonly RigidBodySpace physics;
    private readonly RigidBodyInfo body;
    private readonly ColliderBox[] collisionParts;
    private readonly List<SolvedContact> contacts = new();
    private readonly WheelState[] wheels = new WheelState[4];
    private VehicleInput input;
    private int collisionRevision;
    public int Id => body.Id;
    public VehicleDefinition Definition { get; }
    public Vector3 CenterOfMass => body.CenterOfMass;
    public float Mass => body.Mass;
    public BoxMotion Motion => physics.GetMotion(Id);
    public Vector3 Origin
    {
        get { var motion = Motion; return motion.Position - Vector3.Transform(CenterOfMass, motion.Orientation); }
    }
    public ReadOnlySpan<WheelState> Wheels => wheels;
    public ReadOnlySpan<SolvedContact> Contacts => System.Runtime.InteropServices.CollectionsMarshal.AsSpan(contacts);
    public DeformableShell Shell { get; } = new();
    public int ShapeReplacements { get; private set; }
    public float PeakContactImpulse { get; private set; }

    internal Vehicle(RigidBodySpace physics, RigidBodyInfo body, VehicleDefinition definition, MassBox[] parts)
    {
        this.physics = physics;
        this.body = body;
        Definition = definition;
        collisionParts = parts.Select(part => part.Collider).ToArray();
    }

    public void SetInput(VehicleInput value) => input = value.Clamped();
    public void SetVelocity(Vector3 linear, Vector3 angular = default) => physics.SetVelocity(Id, linear, angular);

    internal void ApplyTires(float seconds)
    {
        var motion = Motion;
        Vector3 origin = motion.Position - Vector3.Transform(CenterOfMass, motion.Orientation);
        Vector3 up = Vector3.Transform(Vector3.UnitY, motion.Orientation);
        for (int i = 0; i < wheels.Length; i++)
        {
            Vector3 anchor = origin + Vector3.Transform(VehicleGeometry.WheelMounts[i], motion.Orientation);
            float steering = i < 2 ? input.Steering * VehicleGeometry.MaximumSteering : 0;
            Vector3 forward = Vector3.Transform(Vector3.Transform(Vector3.UnitZ, Quaternion.CreateFromAxisAngle(Vector3.UnitY, steering)), motion.Orientation);
            float spin = wheels[i].Spin;
            float rayLength = VehicleGeometry.SuspensionDroop + VehicleGeometry.WheelRadius;
            if (!physics.RayCastSurface(anchor, -up, rayLength, out var hit) || Vector3.Dot(hit.Normal, up) < 0.35f)
            {
                wheels[i] = new WheelState(anchor - up * VehicleGeometry.SuspensionDroop, false, null, 0, 0, 0, 0, steering, spin, VehicleGeometry.SuspensionDroop);
                continue;
            }

            float length = Math.Clamp(hit.Distance - VehicleGeometry.WheelRadius, 0.12f, VehicleGeometry.SuspensionDroop);
            Vector3 offset = hit.Position - motion.Position;
            Vector3 pointVelocity = motion.LinearVelocity + Vector3.Cross(motion.AngularVelocity, offset);
            float compression = VehicleGeometry.SuspensionRest - length;
            float load = Math.Clamp(30000f * compression - 4200f * Vector3.Dot(pointVelocity, hit.Normal), 0, Mass * 9.81f * 1.5f);
            Vector3 tangent = forward - hit.Normal * Vector3.Dot(forward, hit.Normal);
            if (tangent.LengthSquared() < 1e-6f) tangent = Vector3.Cross(hit.Normal, Vector3.Transform(Vector3.UnitX, motion.Orientation));
            tangent = Vector3.Normalize(tangent);
            Vector3 right = Vector3.Cross(hit.Normal, tangent);
            float longitudinalSpeed = Vector3.Dot(pointVelocity, tangent);
            float lateralSpeed = Vector3.Dot(pointVelocity, right);
            float rolling = Math.Clamp(longitudinalSpeed * load * 0.05f, -0.018f * load, 0.018f * load);
            float braking = input.Brake * Math.Clamp(longitudinalSpeed * Mass / (4 * seconds), -Definition.BrakeForce / 4, Definition.BrakeForce / 4);
            float longitudinal = input.Throttle * Definition.DriveForce / 4 * (1 - input.Brake) - braking - rolling;
            float lateral = -lateralSpeed * load * 1.4f;
            float grip = Definition.TireGrip * hit.Material.Grip;
            float capacity = grip * load;
            float demand = MathF.Sqrt(longitudinal * longitudinal + lateral * lateral);
            if (demand > capacity && demand > 0)
            {
                longitudinal *= capacity / demand;
                lateral *= capacity / demand;
            }
            Vector3 force = hit.Normal * load + tangent * longitudinal + right * lateral;
            physics.ApplyImpulse(Id, force * seconds, hit.Position);
            spin = MathF.IEEERemainder(spin + longitudinalSpeed * seconds / VehicleGeometry.WheelRadius, MathF.Tau);
            wheels[i] = new WheelState(anchor - up * length, true, hit.Material.Name, grip, load, longitudinal, lateral, steering, spin, length);
        }
    }

    internal void ReadImpacts()
    {
        physics.ReadSolvedContacts(Id, contacts);
        foreach (var contact in contacts)
        {
            PeakContactImpulse = Math.Max(PeakContactImpulse, contact.NormalImpulse);
            Shell.ApplyImpact(contact.LocalOffset + CenterOfMass, contact.LocalNormal, contact.NormalImpulse, Mass);
        }
    }

    internal void UpdateCollision()
    {
        if (collisionRevision == Shell.Revision) return;
        Shell.ColliderBounds.CopyTo(collisionParts);
        physics.ReplaceCompound(Id, collisionParts);
        collisionRevision = Shell.Revision;
        ShapeReplacements++;
    }
}
