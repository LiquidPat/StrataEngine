using System.Numerics;
using Strata.Core;
using Strata.Physics;
using Strata.Vehicles;
using Xunit;

namespace Strata.Tests;

public sealed class VehicleTests
{
    private static VehicleSimulation Flat(SurfaceMaterial surface)
    {
        var scene = new VehicleSimulation();
        scene.AddStaticBox(new ColliderBox(new(0, -0.5f, 0), new(200, 1, 200)), surface);
        return scene;
    }

    private static Vehicle Spawn(VehicleSimulation scene, VehicleDefinition? definition = null, Vector3? origin = null) =>
        scene.AddVehicle(definition ?? new VehicleDefinition(), origin ?? new Vector3(0, 0.66f, 0), Quaternion.Identity);

    private static void Steps(VehicleSimulation scene, int count)
    {
        for (int i = 0; i < count; i++) scene.Step(VehicleSimulation.StepSeconds);
    }

    private static float FrontLoad(Vehicle car) => car.Wheels[0].NormalLoad + car.Wheels[1].NormalLoad;
    private static float RearLoad(Vehicle car) => car.Wheels[2].NormalLoad + car.Wheels[3].NormalLoad;

    [Fact]
    public void ActualMassAndPayloadPositionChangeAxleLoadsAndAcceleration()
    {
        using var front = Flat(RoadSurfaces.Asphalt);
        using var rear = Flat(RoadSurfaces.Asphalt);
        using var light = Flat(RoadSurfaces.Asphalt);
        var frontCar = Spawn(front, new VehicleDefinition(PayloadMass: 600, PayloadPosition: new(0, 0, 1.3f)));
        var rearCar = Spawn(rear, new VehicleDefinition(PayloadMass: 600, PayloadPosition: new(0, 0, -1.3f)));
        var lightCar = Spawn(light, new VehicleDefinition(PayloadMass: 0));
        Steps(front, 180); Steps(rear, 180); Steps(light, 180);
        Assert.Equal(1700, frontCar.Mass, 2);
        Assert.Equal(1100, lightCar.Mass, 2);
        Assert.True(frontCar.CenterOfMass.Z > rearCar.CenterOfMass.Z + 0.7f);
        Assert.True(FrontLoad(frontCar) > FrontLoad(rearCar) + 1800);
        Assert.True(RearLoad(rearCar) > RearLoad(frontCar) + 1800);
        Assert.InRange(FrontLoad(frontCar) + RearLoad(frontCar), frontCar.Mass * 9.81f * 0.95f, frontCar.Mass * 9.81f * 1.05f);
        Assert.InRange(FrontLoad(lightCar) + RearLoad(lightCar), lightCar.Mass * 9.81f * 0.95f, lightCar.Mass * 9.81f * 1.05f);
        frontCar.SetInput(new VehicleInput(1, 0, 0));
        lightCar.SetInput(new VehicleInput(1, 0, 0));
        Steps(front, 60); Steps(light, 60);
        Assert.True(lightCar.Motion.LinearVelocity.Z > frontCar.Motion.LinearVelocity.Z + 1);
    }

    [Fact]
    public void EachWheelUsesTheMaterialItActuallyHitsAndRespectsCombinedGrip()
    {
        using var scene = new VehicleSimulation();
        scene.AddStaticBox(new ColliderBox(new(-10, -0.5f, 0), new(20, 1, 100)), RoadSurfaces.Asphalt);
        scene.AddStaticBox(new ColliderBox(new(10, -0.5f, 0), new(20, 1, 100)), RoadSurfaces.Ice);
        var car = Spawn(scene);
        Steps(scene, 180);
        Assert.Equal("asphalt", car.Wheels[0].Surface);
        Assert.Equal("ice", car.Wheels[1].Surface);
        Assert.Equal("asphalt", car.Wheels[2].Surface);
        Assert.Equal("ice", car.Wheels[3].Surface);
        car.SetVelocity(new Vector3(1, 0, 10));
        car.SetInput(new VehicleInput(0, 0.7f, 1));
        scene.Step(VehicleSimulation.StepSeconds);
        foreach (var wheel in car.Wheels)
        {
            Assert.True(wheel.HasContact);
            float force = MathF.Sqrt(wheel.LongitudinalForce * wheel.LongitudinalForce + wheel.LateralForce * wheel.LateralForce);
            Assert.InRange(force, 0, wheel.Grip * wheel.NormalLoad + 0.01f);
        }
        Assert.True(Math.Abs(car.Wheels[0].LongitudinalForce) > Math.Abs(car.Wheels[1].LongitudinalForce) * 2);
    }

    [Fact]
    public void BrakingDistanceIsLongerOnIceThanAsphalt()
    {
        float asphalt = BrakeDistance(RoadSurfaces.Asphalt);
        float ice = BrakeDistance(RoadSurfaces.Ice);
        Assert.InRange(asphalt, 5, 13);
        Assert.True(ice > asphalt * 3, $"asphalt={asphalt}, ice={ice}");
    }

    [Fact]
    public void TireCoefficientChangesBrakingOnTheSameSurface()
    {
        float standard = BrakeDistance(RoadSurfaces.Asphalt);
        float lowGrip = BrakeDistance(RoadSurfaces.Asphalt, 0.5f);
        Assert.True(lowGrip > standard * 1.5f, $"standard={standard}, low-grip={lowGrip}");
    }

    private static float BrakeDistance(SurfaceMaterial material, float tireGrip = 1)
    {
        using var scene = Flat(material);
        var car = Spawn(scene, new VehicleDefinition(TireGrip: tireGrip));
        Steps(scene, 180);
        car.SetVelocity(new(0, 0, 12));
        float start = car.Origin.Z;
        car.SetInput(new VehicleInput(0, 0, 1));
        for (int i = 0; i < 720; i++)
        {
            scene.Step(VehicleSimulation.StepSeconds);
            if (Math.Abs(car.Motion.LinearVelocity.Z) < 0.35f) return car.Origin.Z - start;
        }
        throw new InvalidOperationException("Vehicle did not stop in 12 seconds.");
    }

    [Fact]
    public void CompoundReplacementPreservesMotionMassAndShapeCount()
    {
        using var space = new RigidBodySpace();
        ColliderBox first = new(new(0, 0, 1), new(1, 1, 1));
        ColliderBox second = new(new(0, 0, -1), new(1, 1, 1));
        var body = space.AddCompound([new(first, 400), new(second, 600)], new(3, 5, 7), Quaternion.Identity);
        space.SetVelocity(body.Id, new(1, 2, 3), new(0.1f, 0.2f, 0.3f));
        var motion = space.GetMotion(body.Id);
        int shapes = space.ShapeCount;
        space.ReplaceCompound(body.Id, [first with { Size = new(0.8f, 1, 1) }, second]);
        Assert.Equal(motion, space.GetMotion(body.Id));
        Assert.Equal(shapes, space.ShapeCount);
        Assert.Equal(1, space.BodyCount);
        space.ApplyImpulse(body.Id, new(1000, 0, 0), motion.Position);
        var after = space.GetMotion(body.Id);
        Assert.Equal(2, after.LinearVelocity.X, 5);
        Assert.Equal(motion.AngularVelocity, after.AngularVelocity);
    }

    [Fact]
    public void SteeringProducesStrongerTurningOnAsphaltThanIce()
    {
        float asphalt = TurnYaw(RoadSurfaces.Asphalt);
        float ice = TurnYaw(RoadSurfaces.Ice);
        Assert.True(asphalt > 0.4f, $"asphalt={asphalt}");
        Assert.True(asphalt > ice + 0.15f, $"asphalt={asphalt}, ice={ice}");
    }

    private static float TurnYaw(SurfaceMaterial surface)
    {
        using var scene = Flat(surface);
        var car = Spawn(scene);
        Steps(scene, 180);
        car.SetVelocity(new(0, 0, 8));
        car.SetInput(new VehicleInput(0.35f, 0.6f, 0));
        Steps(scene, 90);
        var forward = Vector3.Transform(Vector3.UnitZ, car.Motion.Orientation);
        return Math.Abs(MathF.Atan2(forward.X, forward.Z));
    }

    [Fact]
    public void AirborneVehicleDoesNotGenerateTireTraction()
    {
        using var scene = Flat(RoadSurfaces.Asphalt);
        var car = Spawn(scene, origin: new Vector3(0, 5, 0));
        car.SetInput(new VehicleInput(1, 1, 0));
        Steps(scene, 10);
        foreach (var wheel in car.Wheels)
        {
            Assert.False(wheel.HasContact);
            Assert.Equal(0, wheel.NormalLoad);
            Assert.Equal(0, wheel.LongitudinalForce);
        }
        Assert.Equal(0, car.Motion.LinearVelocity.Z, 5);
    }

    [Fact]
    public void SolvedFrontAndSideCollisionsProduceDifferentLocalizedPermanentDents()
    {
        var low = Crash(false, 5);
        var high = Crash(false, 16);
        var side = Crash(true, 16);
        Assert.True(high.Impulse > low.Impulse * 1.5f, $"low={low.Impulse}, high={high.Impulse}");
        Assert.True(high.Dent > low.Dent + 0.025f, $"low={low.Dent}, high={high.Dent}");
        Assert.True(high.Front > high.Rear + 0.08f, $"front={high.Front}, rear={high.Rear}");
        Assert.True(side.Right > side.Left + 0.08f, $"right={side.Right}, left={side.Left}");
        Assert.InRange(high.Dent, 0.08f, DeformableShell.MaximumDisplacement + 0.0001f);
        Assert.InRange(side.Dent, 0.08f, DeformableShell.MaximumDisplacement + 0.0001f);
    }

    private static (float Impulse, float Dent, float Front, float Rear, float Right, float Left) Crash(bool side, float speed)
    {
        using var scene = Flat(RoadSurfaces.Asphalt);
        if (side) scene.AddStaticBox(new ColliderBox(new(3, 1, 0), new(1, 2, 20)), RoadSurfaces.Asphalt);
        else scene.AddStaticBox(new ColliderBox(new(0, 1, 5), new(20, 2, 1)), RoadSurfaces.Asphalt);
        var car = Spawn(scene);
        Steps(scene, 120);
        int shapes = scene.GetStatistics().Shapes;
        car.SetVelocity(side ? new Vector3(speed, 0, 0) : new Vector3(0, 0, speed));
        Steps(scene, 100);
        Assert.True(car.PeakContactImpulse > 100, "No solved contact impulse.");
        Assert.True(car.ShapeReplacements > 0, "Damaged collider was never updated.");
        Assert.Equal(shapes, scene.GetStatistics().Shapes);
        float front = 0, rear = 0, right = 0, left = 0;
        for (int i = 0; i < car.Shell.Vertices.Length; i++)
        {
            Vector3 rest = car.Shell.RestPositions[i];
            Vector3 pos = car.Shell.Vertices[i].Position;
            float dent = Vector3.Distance(rest, pos);
            if (rest.Z > 1.1f) front = Math.Max(front, dent);
            if (rest.Z < -1.1f) rear = Math.Max(rear, dent);
            if (rest.X > 0.7f) right = Math.Max(right, dent);
            if (rest.X < -0.7f) left = Math.Max(left, dent);
            var proxy = car.Shell.ColliderBounds[car.Shell.PartIndices[i]];
            Vector3 relative = Vector3.Abs(pos - proxy.Center) - proxy.Size / 2;
            Assert.InRange(Math.Max(relative.X, Math.Max(relative.Y, relative.Z)), -10, 0.0001f);
        }
        float before = car.Shell.MaximumDent;
        Steps(scene, 180);
        Assert.True(car.Shell.MaximumDent >= before - 0.0001f);
        Assert.Equal(shapes, scene.GetStatistics().Shapes);
        return (car.PeakContactImpulse, before, front, rear, right, left);
    }

    [Fact]
    public void FixedStepScheduleCannotChangeVehicleMotionOrDamage()
    {
        using var regular = Flat(RoadSurfaces.Asphalt);
        using var irregular = Flat(RoadSurfaces.Asphalt);
        var a = Spawn(regular); var b = Spawn(irregular);
        a.SetInput(new VehicleInput(0.8f, 0.3f, 0)); b.SetInput(new VehicleInput(0.8f, 0.3f, 0));
        var clockA = new FixedStepClock(); var clockB = new FixedStepClock();
        for (int i = 0; i < 200; i++) clockA.Advance(TimeSpan.FromMilliseconds(10), regular.Step);
        for (int i = 0; i < 20; i++)
        {
            clockB.Advance(TimeSpan.FromMilliseconds(7), irregular.Step);
            clockB.Advance(TimeSpan.FromMilliseconds(33), irregular.Step);
            clockB.Advance(TimeSpan.FromMilliseconds(60), irregular.Step);
        }
        Assert.Equal(120, regular.Tick);
        Assert.Equal(regular.Tick, irregular.Tick);
        Assert.InRange(Vector3.Distance(a.Origin, b.Origin), 0, 1e-5f);
        Assert.Equal(a.Shell.MaximumDent, b.Shell.MaximumDent);
        Assert.Equal(a.Motion.LinearVelocity, b.Motion.LinearVelocity);
    }
}
