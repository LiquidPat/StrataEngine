using System.Numerics;
using Strata.Core;
using Strata.Physics;
using Xunit;

namespace Strata.Tests;

public sealed class BoxSimulationTests
{
    private static BoxSimulation CreateWorld() => new(new Vector3(24, 1, 24));

    [Fact]
    public void FullMotionCanBeTransferredToAnotherLocalPhysicsOrigin()
    {
        using var source = CreateWorld();
        using var destination = new BoxSimulation();
        int id = source.AddBox(new BoxMotion(new Vector3(0, 5, 0), Quaternion.Identity,
            new Vector3(2, 1, 0), new Vector3(0.5f, 1, 1.5f), true));
        source.Step(1f / 60);
        var state = source.GetMotion(id);
        Vector3 offset = new(32, 0, -32);
        int restoredId = destination.AddBox(state with { Position = state.Position + offset });
        var restored = destination.GetMotion(restoredId);
        Assert.Equal(state.Position + offset, restored.Position);
        Assert.Equal(state.LinearVelocity, restored.LinearVelocity);
        Assert.Equal(state.AngularVelocity, restored.AngularVelocity);
        Assert.InRange(Math.Abs(Quaternion.Dot(state.Orientation, restored.Orientation)), 0.99999f, 1.00001f);
        Assert.True(restored.Awake);
    }

    [Fact]
    public void FallingBoxesCollideWithFloorAndEachOther()
    {
        using var world = CreateWorld();
        int bottom = world.AddBox(new Vector3(0, 3, 0), Quaternion.Identity);
        int top = world.AddBox(new Vector3(0, 5, 0), Quaternion.Identity);
        for (int i = 0; i < 30; i++)
            world.Step(1f / 60);
        Assert.InRange(world.GetBox(bottom).Position.Y, 1, 2.5f);
        for (int i = 0; i < 330; i++)
            world.Step(1f / 60);
        Assert.InRange(world.GetBox(bottom).Position.Y, 0.48f, 0.52f);
        Assert.InRange(world.GetBox(top).Position.Y, 1.47f, 1.53f);
        Assert.Equal(1, world.StaticBodyCount);
    }

    [Fact]
    public void FrameSchedulesProduceEquivalentPhysicsStates()
    {
        using var fast = CreateWorld();
        using var irregular = CreateWorld();
        foreach (var world in new[] { fast, irregular })
        {
            world.AddBox(new Vector3(0, 3, 0), Quaternion.Identity);
            world.AddBox(new Vector3(0.2f, 5, 0), Quaternion.Identity);
        }
        var fastClock = new FixedStepClock();
        var irregularClock = new FixedStepClock();
        for (int i = 0; i < 200; i++)
            fastClock.Advance(TimeSpan.FromMilliseconds(10), fast.Step);
        for (int i = 0; i < 20; i++)
        {
            irregularClock.Advance(TimeSpan.FromMilliseconds(7), irregular.Step);
            irregularClock.Advance(TimeSpan.FromMilliseconds(33), irregular.Step);
            irregularClock.Advance(TimeSpan.FromMilliseconds(60), irregular.Step);
        }
        Assert.Equal(120, fastClock.CompletedSteps);
        Assert.Equal(fastClock.CompletedSteps, irregularClock.CompletedSteps);
        var fastStates = new BoxSnapshot[2];
        var irregularStates = new BoxSnapshot[2];
        fast.CopySnapshots(fastStates);
        irregular.CopySnapshots(irregularStates);
        for (int i = 0; i < 2; i++)
        {
            Assert.InRange(Vector3.Distance(fastStates[i].Position, irregularStates[i].Position), 0, 1e-4f);
            Assert.InRange(MathF.Abs(Quaternion.Dot(fastStates[i].Orientation, irregularStates[i].Orientation)), 0.99999f, 1.00001f);
            Assert.Equal(fastStates[i].Awake, irregularStates[i].Awake);
        }
    }

    [Fact]
    public void HundredBoxesRemainFiniteAndAboveTheFloorDuringCollisions()
    {
        using var world = CreateWorld();
        for (int i = 0; i < 100; i++)
        {
            int level = i / 25;
            world.AddBox(new Vector3((i % 5 - 2) * 1.65f + level * 0.07f,
                2f + level * 1.45f, (i / 5 % 5 - 2) * 1.65f), Quaternion.Identity);
        }
        var snapshots = new BoxSnapshot[100];
        for (int tick = 0; tick < 300; tick++)
        {
            world.Step(1f / 60);
            Assert.Equal(100, world.CopySnapshots(snapshots));
            Assert.All(snapshots, box =>
            {
                Assert.True(float.IsFinite(box.Position.X) && float.IsFinite(box.Position.Z));
                Assert.InRange(box.Position.Y, 0.3f, 10f);
                Assert.InRange(box.Orientation.LengthSquared(), 0.999f, 1.001f);
            });
        }
        Assert.Contains(snapshots, box => box.Position.Y < 0.6f);
        Assert.Contains(snapshots, box => box.Position.Y > 1.2f);
    }

    [Fact]
    public void InvalidPoseCannotCreateACorruptBody()
    {
        using var world = CreateWorld();
        Assert.Throws<ArgumentException>(() => world.AddBox(new Vector3(float.NaN, 1, 0), Quaternion.Identity));
        Assert.Throws<ArgumentOutOfRangeException>(() => world.AddBox(Vector3.Zero, default));
        Assert.Equal(0, world.BoxCount);
    }

    [Fact]
    public void BodyLifecycleKeepsSnapshotsAndIdsConsistentThroughRepeatedResets()
    {
        using var world = CreateWorld();
        int id = world.AddBox(Vector3.UnitY, Quaternion.Identity);
        world.Step(1f / 60);
        Assert.True(world.RemoveBox(id));
        Assert.False(world.RemoveBox(id));
        Assert.Throws<KeyNotFoundException>(() => world.GetBox(id));
        var snapshots = new BoxSnapshot[100];
        for (int cycle = 0; cycle < 3; cycle++)
        {
            for (int i = 0; i < 100; i++)
                world.AddBox(new Vector3(i % 5 * 1.1f, 2 + i / 25 * 1.2f, i / 5 % 5 * 1.1f), Quaternion.Identity);
            world.Step(1f / 60);
            Assert.Equal(100, world.CopySnapshots(snapshots));
            Assert.Equal(100, snapshots.Select(s => s.Id).Distinct().Count());
            Assert.All(snapshots, s => Assert.True(s.Id > id && float.IsFinite(s.Position.Y)));
            Assert.Equal(2, world.ShapeCount);
            id = snapshots.Max(s => s.Id);
            world.ClearBoxes();
            Assert.Equal(0, world.BoxCount);
            Assert.Equal(0, world.CopySnapshots(snapshots));
        }
        world.Dispose();
        Assert.Throws<ObjectDisposedException>(() => world.Step(1f / 60));
    }
}
