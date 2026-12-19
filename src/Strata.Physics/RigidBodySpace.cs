using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints.Contact;
using BepuPhysics.Trees;
using BepuUtilities;
using BepuUtilities.Memory;

namespace Strata.Physics;

public readonly record struct ColliderBox(Vector3 Center, Vector3 Size);
public readonly record struct MassBox(ColliderBox Collider, float Mass);
public readonly record struct RigidBodyInfo(int Id, Vector3 CenterOfMass, float Mass);
public readonly record struct SurfaceMaterial(string Name, float Grip);
public readonly record struct SurfaceHit(Vector3 Position, Vector3 Normal, float Distance, SurfaceMaterial Material);
public readonly record struct SolvedContact(Vector3 LocalOffset, Vector3 LocalNormal, float NormalImpulse, float Depth);

/// <summary>Local Bepu scene providing compound shapes, material queries and solved contact impulses.</summary>
public sealed class RigidBodySpace : IDisposable
{
    private readonly BufferPool pool = new();
    private readonly Simulation simulation;
    private readonly Dictionary<int, Body> bodies = new();
    private readonly Dictionary<BodyHandle, RigidPose> stepPoses = new();
    private readonly Dictionary<Vector3, TypedIndex> staticShapes = new();
    private readonly Dictionary<StaticHandle, SurfaceMaterial> surfaces = new();
    private int nextId;
    private bool disposed;

    public int BodyCount => bodies.Count;
    public int StaticBodyCount => surfaces.Count;
    public int ShapeCount => staticShapes.Count + bodies.Values.Sum(body => body.ChildCount + 1);

    public RigidBodySpace() => simulation = Simulation.Create(pool, new ContactCallbacks(), new GravityCallbacks(), new SolveDescription(8, 1));

    public void AddStaticBox(ColliderBox box, SurfaceMaterial material)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        ValidateBox(box);
        if (string.IsNullOrWhiteSpace(material.Name) || !float.IsFinite(material.Grip) || material.Grip < 0 || material.Grip > 2)
            throw new ArgumentOutOfRangeException(nameof(material));
        if (!staticShapes.TryGetValue(box.Size, out var shape))
        {
            shape = simulation.Shapes.Add(new Box(box.Size.X, box.Size.Y, box.Size.Z));
            staticShapes.Add(box.Size, shape);
        }
        var handle = simulation.Statics.Add(new StaticDescription(box.Center, shape));
        surfaces.Add(handle, material);
    }

    public RigidBodyInfo AddCompound(ReadOnlySpan<MassBox> parts, Vector3 origin, Quaternion orientation, Vector3 velocity = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (parts.IsEmpty || !Finite(origin) || !Finite(velocity) || !float.IsFinite(orientation.LengthSquared()) || orientation.LengthSquared() < 1e-8f)
            throw new ArgumentException("Invalid compound initial state.");
        float mass = 0;
        foreach (var part in parts)
        {
            ValidateBox(part.Collider);
            if (!float.IsFinite(part.Mass) || part.Mass <= 0) throw new ArgumentOutOfRangeException(nameof(parts));
            mass += part.Mass;
        }
        if (!float.IsFinite(mass)) throw new ArgumentOutOfRangeException(nameof(parts));
        var builder = new CompoundBuilder(pool, simulation.Shapes, parts.Length);
        foreach (var part in parts)
        {
            var size = part.Collider.Size;
            builder.Add(new Box(size.X, size.Y, size.Z), new RigidPose(part.Collider.Center), part.Mass);
        }
        builder.BuildDynamicCompound(out var children, out var inertia, out var center);
        builder.Dispose();
        var shape = simulation.Shapes.Add(new Compound(children));
        orientation = Quaternion.Normalize(orientation);
        var pose = new RigidPose(origin + Vector3.Transform(center, orientation), orientation);
        var description = BodyDescription.CreateDynamic(pose, new BodyVelocity(velocity), inertia,
            new CollidableDescription(shape, 0.05f, ContinuousDetection.Continuous(0.001f, 0.001f)),
            new BodyActivityDescription(-1));
        var handle = simulation.Bodies.Add(description);
        int id = checked(nextId++);
        bodies.Add(id, new Body(handle, shape, parts.Length, center));
        return new RigidBodyInfo(id, center, mass);
    }

    public BoxMotion GetMotion(int id)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var body = simulation.Bodies.GetBodyReference(bodies[id].Handle);
        return new BoxMotion(body.Pose.Position, body.Pose.Orientation, body.Velocity.Linear, body.Velocity.Angular, body.Awake);
    }

    public void SetVelocity(int id, Vector3 linear, Vector3 angular = default)
    {
        if (!Finite(linear) || !Finite(angular)) throw new ArgumentException("Velocities must be finite.");
        var body = simulation.Bodies.GetBodyReference(bodies[id].Handle);
        body.Awake = true;
        body.Velocity = new BodyVelocity(linear, angular);
    }

    public void ApplyImpulse(int id, Vector3 impulse, Vector3 point)
    {
        if (!Finite(impulse) || !Finite(point)) throw new ArgumentException("Impulse and point must be finite.");
        var body = simulation.Bodies.GetBodyReference(bodies[id].Handle);
        body.ApplyImpulse(impulse, point - body.Pose.Position);
    }

    public bool RayCastSurface(Vector3 origin, Vector3 direction, float maximumDistance, out SurfaceHit hit)
    {
        if (!Finite(origin) || !Finite(direction) || Math.Abs(direction.LengthSquared() - 1) > 0.001f ||
            !float.IsFinite(maximumDistance) || maximumDistance <= 0)
            throw new ArgumentException("Invalid surface ray.");
        var handler = new SurfaceRay(surfaces);
        simulation.RayCast(origin, direction, maximumDistance, ref handler);
        hit = handler.Hit;
        return handler.Found;
    }

    /// <summary>Replace unique collision children without changing the rigid body's mass, COM, pose or velocity.</summary>
    public void ReplaceCompound(int id, ReadOnlySpan<ColliderBox> boxes)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var entry = bodies[id];
        if (boxes.Length != entry.ChildCount) throw new ArgumentException("Replacement child count differs.");
        foreach (var box in boxes) ValidateBox(box);
        pool.Take(boxes.Length, out Buffer<CompoundChild> children);
        for (int i = 0; i < boxes.Length; i++)
        {
            var box = boxes[i];
            children[i] = new CompoundChild { LocalPose = new RigidPose(box.Center - entry.CenterOfMass),
                ShapeIndex = simulation.Shapes.Add(new Box(box.Size.X, box.Size.Y, box.Size.Z)) };
        }
        var replacement = simulation.Shapes.Add(new Compound(children));
        var body = simulation.Bodies.GetBodyReference(entry.Handle);
        body.SetShape(replacement);
        simulation.Shapes.RecursivelyRemoveAndDispose(entry.Shape, pool);
        entry.Shape = replacement;
    }

    public void Step(float seconds)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!float.IsFinite(seconds) || seconds <= 0) throw new ArgumentOutOfRangeException(nameof(seconds));
        stepPoses.Clear();
        foreach (var body in bodies.Values) stepPoses.Add(body.Handle, simulation.Bodies.GetBodyReference(body.Handle).Pose);
        simulation.Timestep(seconds);
    }

    public void ReadSolvedContacts(int id, List<SolvedContact> destination)
    {
        destination.Clear();
        var entry = bodies[id];
        if (!stepPoses.TryGetValue(entry.Handle, out var pose)) return;
        var body = simulation.Bodies.GetBodyReference(entry.Handle);
        if (!body.Awake) return;
        var reader = new ContactReader(entry.Handle, pose, stepPoses, destination);
        for (int i = 0; i < body.Constraints.Count; i++)
            simulation.NarrowPhase.TryExtractSolverContactData(body.Constraints[i].ConnectingConstraintHandle, ref reader);
    }

    private static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);
    private static void ValidateBox(ColliderBox box)
    {
        if (!Finite(box.Center) || !Finite(box.Size) || box.Size.X <= 0 || box.Size.Y <= 0 || box.Size.Z <= 0)
            throw new ArgumentOutOfRangeException(nameof(box));
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        // Compound children are private, so return their pooled buffers before disposing the simulation.
        foreach (var body in bodies.Values)
        {
            simulation.Bodies.Remove(body.Handle);
            simulation.Shapes.RecursivelyRemoveAndDispose(body.Shape, pool);
        }
        simulation.Dispose();
        pool.Clear();
        bodies.Clear();
    }

    private sealed class Body(BodyHandle handle, TypedIndex shape, int childCount, Vector3 centerOfMass)
    {
        public readonly BodyHandle Handle = handle;
        public TypedIndex Shape = shape;
        public readonly int ChildCount = childCount;
        public readonly Vector3 CenterOfMass = centerOfMass;
    }

    private struct SurfaceRay(Dictionary<StaticHandle, SurfaceMaterial> materials) : IRayHitHandler
    {
        public bool Found;
        public SurfaceHit Hit;
        public bool AllowTest(CollidableReference collidable) => collidable.Mobility == CollidableMobility.Static && materials.ContainsKey(collidable.StaticHandle);
        public bool AllowTest(CollidableReference collidable, int childIndex) => true;
        public void OnRayHit(in RayData ray, ref float maximumT, float t, in Vector3 normal, CollidableReference collidable, int childIndex)
        {
            if (t < 0 || t > maximumT) return;
            maximumT = t;
            Found = true;
            Hit = new SurfaceHit(ray.Origin + ray.Direction * t, normal, t, materials[collidable.StaticHandle]);
        }
    }

    private struct ContactReader(BodyHandle target, RigidPose targetPose, Dictionary<BodyHandle, RigidPose> poses,
        List<SolvedContact> output) : ISolverContactDataExtractor
    {
        private void Add(BodyHandle a, Vector3 offsetA, Vector3 normal, float depth, float impulse)
        {
            if (!(impulse > 0) || !float.IsFinite(impulse) || !poses.TryGetValue(a, out var poseA)) return;
            var inverse = Quaternion.Conjugate(targetPose.Orientation);
            var offset = poseA.Position + offsetA - targetPose.Position;
            output.Add(new SolvedContact(Vector3.Transform(offset, inverse),
                Vector3.Transform(a == target ? normal : -normal, inverse), impulse, depth));
        }

        private void Convex<TPrestep, TImpulses>(BodyHandle a, ref TPrestep prestep, ref TImpulses impulses)
            where TPrestep : struct, IConvexContactPrestep<TPrestep>
            where TImpulses : struct, IConvexContactAccumulatedImpulses<TImpulses>
        {
            Vector3Wide.ReadFirst(prestep.GetNormal(ref prestep), out var normal);
            for (int i = 0; i < prestep.ContactCount; i++)
            {
                ref var contact = ref prestep.GetContact(ref prestep, i);
                Vector3Wide.ReadFirst(contact.OffsetA, out var offset);
                Add(a, offset, normal, contact.Depth[0], impulses.GetPenetrationImpulseForContact(ref impulses, i)[0]);
            }
        }

        private void Nonconvex<TPrestep, TImpulses>(BodyHandle a, ref TPrestep prestep, ref TImpulses impulses)
            where TPrestep : struct, INonconvexContactPrestep<TPrestep>
            where TImpulses : struct, INonconvexContactAccumulatedImpulses<TImpulses>
        {
            for (int i = 0; i < prestep.ContactCount; i++)
            {
                ref var contact = ref prestep.GetContact(ref prestep, i);
                Vector3Wide.ReadFirst(contact.Offset, out var offset);
                Vector3Wide.ReadFirst(contact.Normal, out var normal);
                Add(a, offset, normal, contact.Depth[0], impulses.GetImpulsesForContact(ref impulses, i).Penetration[0]);
            }
        }

        public void ConvexOneBody<TPrestep, TImpulses>(BodyHandle a, ref TPrestep prestep, ref TImpulses impulses)
            where TPrestep : struct, IConvexContactPrestep<TPrestep>
            where TImpulses : struct, IConvexContactAccumulatedImpulses<TImpulses> => Convex(a, ref prestep, ref impulses);
        public void ConvexTwoBody<TPrestep, TImpulses>(BodyHandle a, BodyHandle b, ref TPrestep prestep, ref TImpulses impulses)
            where TPrestep : struct, ITwoBodyConvexContactPrestep<TPrestep>
            where TImpulses : struct, IConvexContactAccumulatedImpulses<TImpulses> => Convex(a, ref prestep, ref impulses);
        public void NonconvexOneBody<TPrestep, TImpulses>(BodyHandle a, ref TPrestep prestep, ref TImpulses impulses)
            where TPrestep : struct, INonconvexContactPrestep<TPrestep>
            where TImpulses : struct, INonconvexContactAccumulatedImpulses<TImpulses> => Nonconvex(a, ref prestep, ref impulses);
        public void NonconvexTwoBody<TPrestep, TImpulses>(BodyHandle a, BodyHandle b, ref TPrestep prestep, ref TImpulses impulses)
            where TPrestep : struct, ITwoBodyNonconvexContactPrestep<TPrestep>
            where TImpulses : struct, INonconvexContactAccumulatedImpulses<TImpulses> => Nonconvex(a, ref prestep, ref impulses);
    }
}
