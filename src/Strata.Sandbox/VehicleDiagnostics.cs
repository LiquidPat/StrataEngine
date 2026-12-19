using System.Globalization;
using System.Numerics;
using System.Text.Json;
using Strata.Physics;
using Strata.Vehicles;

namespace Strata.Sandbox;

internal static class VehicleDiagnostics
{
    public static VehicleSimulation Flat(SurfaceMaterial surface)
    {
        var simulation = new VehicleSimulation();
        simulation.AddStaticBox(new ColliderBox(new(0, -0.5f, 0), new(200, 1, 200)), surface);
        return simulation;
    }

    public static Vehicle Spawn(VehicleSimulation scene, VehicleDefinition? definition = null) =>
        scene.AddVehicle(definition ?? new VehicleDefinition(), new Vector3(0, 0.66f, 0), Quaternion.Identity);

    public static void Settle(VehicleSimulation scene, int ticks = 180)
    {
        for (int i = 0; i < ticks; i++) scene.Step(VehicleSimulation.StepSeconds);
    }

    public static VehicleSimulation CrashScene(bool lateral)
    {
        var scene = Flat(RoadSurfaces.Asphalt);
        scene.AddStaticBox(lateral ? new ColliderBox(new(3, 1, 0), new(1, 2, 20)) :
            new ColliderBox(new(0, 1, 5), new(20, 2, 1)), RoadSurfaces.Asphalt);
        Spawn(scene);
        Settle(scene, 120);
        return scene;
    }

    public static void Run(string directory)
    {
        Directory.CreateDirectory(directory);
        using var wheels = new StreamWriter(Path.Combine(directory, "wheel-forces.csv"));
        using var contacts = new StreamWriter(Path.Combine(directory, "solved-contacts.csv"));
        wheels.WriteLine("case,tick,vehicle_id,wheel,surface,contact,grip,normal_load_n,longitudinal_force_n,lateral_force_n,x_m,y_m,z_m,vx_mps,vy_mps,vz_mps,mass_kg,com_x_m,com_y_m,com_z_m,dent_m");
        contacts.WriteLine("case,tick,vehicle_id,point_x_m,point_y_m,point_z_m,normal_x,normal_y,normal_z,normal_impulse_ns,depth_m");

        void Sample(string label, VehicleSimulation scene, Vehicle car)
        {
            var motion = car.Motion;
            var position = car.Origin;
            for (int i = 0; i < car.Wheels.Length; i++)
            {
                var w = car.Wheels[i];
                wheels.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{label},{scene.Tick},{car.Id},{i},{w.Surface ?? "air"},{(w.HasContact ? 1 : 0)},{w.Grip:F6},{w.NormalLoad:F6},{w.LongitudinalForce:F6},{w.LateralForce:F6},{position.X:F6},{position.Y:F6},{position.Z:F6},{motion.LinearVelocity.X:F6},{motion.LinearVelocity.Y:F6},{motion.LinearVelocity.Z:F6},{car.Mass:F6},{car.CenterOfMass.X:F6},{car.CenterOfMass.Y:F6},{car.CenterOfMass.Z:F6},{car.Shell.MaximumDent:F6}"));
                float force = MathF.Sqrt(w.LongitudinalForce * w.LongitudinalForce + w.LateralForce * w.LateralForce);
                Require(force <= w.NormalLoad * w.Grip + 0.02f, "Combined tire force exceeded the grip limit.");
            }
            foreach (var c in car.Contacts)
            {
                var p = c.LocalOffset + car.CenterOfMass;
                contacts.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{label},{scene.Tick},{car.Id},{p.X:F6},{p.Y:F6},{p.Z:F6},{c.LocalNormal.X:F6},{c.LocalNormal.Y:F6},{c.LocalNormal.Z:F6},{c.NormalImpulse:F6},{c.Depth:F6}"));
            }
        }

        var masses = new List<MassResult>();
        foreach (var (label, definition) in new (string, VehicleDefinition)[]
        {
            ("light", new VehicleDefinition(PayloadMass: 0)),
            ("front-payload", new VehicleDefinition(PayloadMass: 600, PayloadPosition: new(0, 0, 1.3f))),
            ("rear-payload", new VehicleDefinition(PayloadMass: 600, PayloadPosition: new(0, 0, -1.3f))),
            ("high-payload", new VehicleDefinition(PayloadMass: 600, PayloadPosition: new(0, 0.55f, -0.25f)))
        })
        {
            using var scene = Flat(RoadSurfaces.Asphalt);
            var car = Spawn(scene, definition);
            Settle(scene);
            Sample(label, scene, car);
            float front = car.Wheels[0].NormalLoad + car.Wheels[1].NormalLoad;
            float rear = car.Wheels[2].NormalLoad + car.Wheels[3].NormalLoad;
            car.SetInput(new VehicleInput(1, 0, 0));
            for (int i = 0; i < 60; i++) { scene.Step(VehicleSimulation.StepSeconds); Sample(label, scene, car); }
            masses.Add(new MassResult(label, car.Mass, car.CenterOfMass.X, car.CenterOfMass.Y, car.CenterOfMass.Z, front, rear, car.Motion.LinearVelocity.Z));
        }
        Require(masses[1].FrontLoad > masses[2].FrontLoad + 1800 && masses[2].RearLoad > masses[1].RearLoad + 1800 &&
            masses[0].SpeedAfterOneSecond > masses[1].SpeedAfterOneSecond + 1 && masses[3].CenterY > masses[1].CenterY,
            "Mass or center-of-mass test failed.");

        var brakes = new List<BrakeResult>();
        var turns = new List<TurnResult>();
        foreach (var surface in new[] { RoadSurfaces.Asphalt, RoadSurfaces.Gravel, RoadSurfaces.Ice })
        {
            using (var scene = Flat(surface))
            {
                var car = Spawn(scene); Settle(scene);
                car.SetVelocity(new Vector3(0, 0, 12));
                car.SetInput(new VehicleInput(0, 0, 1));
                float start = car.Origin.Z;
                int ticks = 0;
                while (ticks < 720)
                {
                    scene.Step(VehicleSimulation.StepSeconds); ticks++;
                    Sample("brake-" + surface.Name, scene, car);
                    if (Math.Abs(car.Motion.LinearVelocity.Z) < 0.35f) break;
                }
                Require(ticks < 720, "Vehicle failed to stop.");
                brakes.Add(new BrakeResult(surface.Name, surface.Grip, 12, car.Origin.Z - start, ticks, ticks / 60f));
            }
            using (var scene = Flat(surface))
            {
                var car = Spawn(scene); Settle(scene);
                car.SetVelocity(new Vector3(0, 0, 8));
                car.SetInput(new VehicleInput(0.35f, 0.6f, 0));
                for (int i = 0; i < 90; i++) { scene.Step(VehicleSimulation.StepSeconds); Sample("turn-" + surface.Name, scene, car); }
                Vector3 forward = Vector3.Transform(Vector3.UnitZ, car.Motion.Orientation);
                turns.Add(new TurnResult(surface.Name, surface.Grip, MathF.Atan2(forward.X, forward.Z) * 180 / MathF.PI,
                    car.Origin.X, car.Origin.Z, car.Motion.LinearVelocity.Length()));
            }
        }
        Require(brakes[0].Distance < brakes[1].Distance && brakes[1].Distance < brakes[2].Distance &&
            Math.Abs(turns[0].YawDegrees) > Math.Abs(turns[2].YawDegrees) + 8, "Surface-dependent handling test failed.");

        var crashes = new List<CrashResult>();
        foreach (var (name, lateral, speed) in new[] { ("front-5", false, 5f), ("front-16", false, 16f), ("side-16", true, 16f) })
        {
            using var scene = CrashScene(lateral);
            var car = scene.Vehicles[0];
            int shapes = scene.GetStatistics().Shapes;
            car.SetVelocity(lateral ? new Vector3(speed, 0, 0) : new Vector3(0, 0, speed));
            for (int i = 0; i < 100; i++) { scene.Step(VehicleSimulation.StepSeconds); Sample(name, scene, car); }
            Require(shapes == scene.GetStatistics().Shapes && car.ShapeReplacements > 0, "Collision proxy lifecycle failed.");
            float front = 0, rear = 0, right = 0, left = 0;
            for (int i = 0; i < car.Shell.Vertices.Length; i++)
            {
                Vector3 original = car.Shell.RestPositions[i];
                Vector3 deformed = car.Shell.Vertices[i].Position;
                float dent = Vector3.Distance(original, deformed);
                if (original.Z > 1.1f) front = Math.Max(front, dent);
                if (original.Z < -1.1f) rear = Math.Max(rear, dent);
                if (original.X > 0.7f) right = Math.Max(right, dent);
                if (original.X < -0.7f) left = Math.Max(left, dent);
                var proxy = car.Shell.ColliderBounds[car.Shell.PartIndices[i]];
                Vector3 excess = Vector3.Abs(deformed - proxy.Center) - proxy.Size / 2;
                Require(Math.Max(excess.X, Math.Max(excess.Y, excess.Z)) <= 0.0001f, "Deformed vertex escaped its collision envelope.");
            }
            crashes.Add(new CrashResult(name, speed, car.PeakContactImpulse, car.Shell.MaximumDent, front, rear, right, left,
                car.Shell.ImpactCount, car.ShapeReplacements, shapes));
        }
        Require(crashes[1].PeakImpulse > crashes[0].PeakImpulse * 1.5f && crashes[1].Dent > crashes[0].Dent + 0.025f &&
            crashes[1].FrontDent > crashes[1].RearDent + 0.08f && crashes[2].RightDent > crashes[2].LeftDent + 0.08f,
            "Impact-dependent geometry test failed.");
        var report = new { scenario = "v0.4 controlled vehicle measurements", mass = masses, braking = brakes, turning = turns, crashes };
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(directory, "vehicle-check.json"), json);
        Console.WriteLine(json);
        Console.WriteLine("PASS: mass, axle load, tire grip, brake and steering tests; solved front/side collision impulses and updated collision geometry.");
    }

    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private sealed record MassResult(string Case, float Mass, float CenterX, float CenterY, float CenterZ, float FrontLoad, float RearLoad, float SpeedAfterOneSecond);
    private sealed record BrakeResult(string Surface, float Grip, float InitialSpeed, float Distance, int Ticks, float Seconds);
    private sealed record TurnResult(string Surface, float Grip, float YawDegrees, float X, float Z, float Speed);
    private sealed record CrashResult(string Case, float InitialSpeed, float PeakImpulse, float Dent, float FrontDent, float RearDent,
        float RightDent, float LeftDent, int Impacts, int ShapeReplacements, int ShapeCount);
}
