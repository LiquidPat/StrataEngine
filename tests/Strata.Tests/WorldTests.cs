using System.Numerics;
using System.Text.Json;
using Strata.Core;
using Strata.World;
using Xunit;

namespace Strata.Tests;

public sealed class WorldTests
{
    private static readonly RegionId Origin = new(0, 0);
    private static readonly RegionId East = new(1, 0);
    private static readonly RegionId Far = new(312, 312);

    [Fact]
    public void RegionCoordinatesHandleNegativeEdgesAndDistantLocalPrecision()
    {
        Assert.Equal(new RegionId(-1, -2), new WorldPosition(-0.001, 0, -32.001).Region);
        Assert.Equal(East, new WorldPosition(32, 0, 0).Region);
        var local = new Vector3(15.123456f, 4.25f, 13.765432f);
        var global = WorldPosition.FromLocal(Far, local);
        Assert.Equal(local, global.RelativeTo(Far));
        var distant = new RegionId(1_000_000, -1_000_000);
        Assert.Equal(local, WorldPosition.FromLocal(distant, local).RelativeTo(distant));
    }

    [Fact]
    public void AuthoredDataStreamsLazilyAndFailedLoadKeepsPreviousRegions()
    {
        using var content = new TestContent();
        content.AddRegion(Origin);
        content.AddRegion(East);
        File.WriteAllText(content.RegionPath(new RegionId(2, 0)), "invalid json");
        content.WriteObjects();
        var catalog = new WorldCatalog(content.DirectoryPath);
        Assert.Equal(3, catalog.Regions.Count);
        var stream = new RegionStream(catalog);
        stream.SetRegions([Origin]);
        Assert.Equal(1, stream.Loads);
        Assert.Throws<JsonException>(() => stream.SetRegions([East, new RegionId(2, 0)]));
        Assert.Equal(Origin, Assert.Single(stream.Loaded.Keys));
        Assert.Equal(1, stream.Loads);
        stream.SetRegions([East]);
        Assert.Equal(1, stream.Unloads);
        Assert.Equal(2, stream.Loads);
        content.AddRegion(Far);
        var expanded = new WorldCatalog(content.DirectoryPath);
        Assert.Equal(Far, Assert.Single(expanded.Query(Far, Far)));
        Assert.Equal(Far, expanded.LoadRegion(Far).Id);
    }

    [Fact]
    public void InvalidRequestedRegionCannotReplaceRunningPhysics()
    {
        using var content = new TestContent();
        content.AddRegion(Origin);
        File.WriteAllText(content.RegionPath(Far), "invalid json");
        content.WriteObjects(Spawn(0, Origin, 5, 4, 5));
        using var world = new WorldSimulation(new WorldCatalog(content.DirectoryPath), Origin);
        world.Step(1f / 60);
        var before = world.GetObject(0);
        Assert.Throws<JsonException>(() => world.SetFocus(Far));
        Assert.Equal(Origin, world.Focus);
        Assert.Equal(before, world.GetObject(0));
        Assert.Equal(1, world.GetStatistics().PhysicsRegions);
        world.Step(1f / 60);
        Assert.True(world.GetObject(0).Position.Y < before.Position.Y);
    }

    [Fact]
    public void DuplicateAuthoredIdsAndInvalidLocalCoordinatesAreRejected()
    {
        using var content = new TestContent();
        content.AddRegion(Origin);
        content.WriteObjects(Spawn(1, Origin, 5, 2, 5), Spawn(1, Origin, 6, 2, 6));
        Assert.Throws<InvalidDataException>(() => new WorldCatalog(content.DirectoryPath));
        content.WriteObjects(Spawn(1, Origin, 32, 2, 5));
        Assert.Throws<InvalidDataException>(() => new WorldCatalog(content.DirectoryPath));
    }

    [Fact]
    public void DifferentViewStreamingAndFrameSchedulesProduceSameSimulation()
    {
        using var content = new TestContent();
        foreach (var id in new[] { Origin, East, Far }) content.AddRegion(id);
        content.WriteObjects(Spawn(1, Origin, 5, 4, 5), Spawn(2, Far, 5, 4, 5));
        var catalog = new WorldCatalog(content.DirectoryPath);
        using var visible = new WorldSimulation(catalog, Origin);
        using var away = new WorldSimulation(catalog, Origin);
        var visibleStream = new RegionStream(catalog);
        var awayStream = new RegionStream(catalog);
        visibleStream.SetRegions([Origin]);
        awayStream.SetRegions([Far]);
        var regularClock = new FixedStepClock();
        var irregularClock = new FixedStepClock();
        for (int i = 0; i < 20; i++)
        {
            for (int j = 0; j < 10; j++) regularClock.Advance(TimeSpan.FromMilliseconds(10), visible.Step);
            irregularClock.Advance(TimeSpan.FromMilliseconds(7), away.Step);
            irregularClock.Advance(TimeSpan.FromMilliseconds(33), away.Step);
            irregularClock.Advance(TimeSpan.FromMilliseconds(60), away.Step);
            awayStream.SetRegions(i % 2 == 0 ? [East] : [Far]);
        }
        Assert.Equal(120, visible.Tick);
        Assert.Equal(visible.Tick, away.Tick);
        foreach (int id in new[] { 1, 2 }) Assert.Equal(visible.GetObject(id), away.GetObject(id));
        Assert.InRange(away.GetObject(1).Position.Y, 0.48f, 0.52f);
        Assert.Equal(ObjectActivity.Sleeping, away.GetObject(2).Activity);
        Assert.True(awayStream.Unloads > 0);
    }

    [Fact]
    public void ReducedDropContinuesAtTenHertzAndApproximatesIsolatedFullPhysics()
    {
        using var content = new TestContent();
        content.AddRegion(Origin);
        content.AddRegion(Far);
        content.WriteObjects(Spawn(0, Origin, 5, 4, 5));
        var catalog = new WorldCatalog(content.DirectoryPath);
        using var full = new WorldSimulation(catalog, Origin);
        using var reduced = new WorldSimulation(catalog, Far);
        for (int i = 0; i < 18; i++) { full.Step(1f / 60); reduced.Step(1f / 60); }
        Assert.Equal(ObjectActivity.Reduced, reduced.GetObject(0).Activity);
        Assert.Equal(3, reduced.ReducedUpdates);
        Assert.InRange(Math.Abs(full.GetObject(0).Position.Y - reduced.GetObject(0).Position.Y), 0, 0.03f);
        Assert.InRange(Math.Abs(full.GetObject(0).LinearVelocity.Y - reduced.GetObject(0).LinearVelocity.Y), 0, 0.03f);
        for (int i = 0; i < 180; i++) { full.Step(1f / 60); reduced.Step(1f / 60); }
        Assert.Equal(ObjectActivity.Sleeping, reduced.GetObject(0).Activity);
        Assert.InRange(reduced.GetObject(0).Position.Y, 0.49f, 0.51f);
        Assert.InRange(full.GetObject(0).Position.Y, 0.48f, 0.52f);
        long work = reduced.ReducedUpdates;
        for (int i = 0; i < 60; i++) reduced.Step(1f / 60);
        Assert.Equal(work, reduced.ReducedUpdates);
        reduced.SetFocus(Origin);
        Assert.Equal(ObjectActivity.Sleeping, reduced.GetObject(0).Activity);
        Assert.Equal(1, reduced.GetStatistics().FullBodies);
        reduced.SetLinearVelocity(0, new Vector3(0, 4, 0));
        reduced.Step(1f / 60);
        Assert.Equal(ObjectActivity.Active, reduced.GetObject(0).Activity);
        Assert.True(reduced.GetObject(0).Position.Y > 0.5f);
    }

    [Fact]
    public void MovingObjectsCrossRegionEdgesAndKeepIdentityThroughReactivation()
    {
        using var content = new TestContent();
        var east2 = new RegionId(2, 0);
        foreach (var id in new[] { Origin, East, east2, Far }) content.AddRegion(id);
        content.WriteObjects(Spawn(17, Origin, 31.8f, 5, 12, [24, 0, 0]),
            Spawn(23, East, 31.8f, 5, 12, [24, 0, 0]));
        using var world = new WorldSimulation(new WorldCatalog(content.DirectoryPath), Origin);
        world.Step(1f / 60);
        Assert.Equal(East, world.GetObject(17).Position.Region);
        Assert.Equal(ObjectActivity.Active, world.GetObject(17).Activity);
        Assert.Equal(east2, world.GetObject(23).Position.Region);
        Assert.Equal(ObjectActivity.Reduced, world.GetObject(23).Activity);
        Assert.Equal(2, world.RegionCrossings);
        Assert.Equal(1, world.BodyTransitions);
        var moving = world.GetObject(23);
        world.SetFocus(east2);
        var promoted = world.GetObject(23);
        Assert.Equal(moving.Position, promoted.Position);
        Assert.Equal(moving.LinearVelocity, promoted.LinearVelocity);
        Assert.Equal(ObjectActivity.Active, promoted.Activity);
        var snapshots = new List<WorldObjectState>();
        world.CopyObjects(new HashSet<RegionId> { Origin, East, east2 }, snapshots);
        Assert.Equal(new[] { 17, 23 }, snapshots.Select(x => x.Id).Order());
        world.Step(1f / 60);
        Assert.True(world.GetObject(23).Position.X > promoted.Position.X);
        Assert.Equal(2, world.ObjectCount);
    }

    [Fact]
    public void RepeatedFocusChangesPreserveObjectsAndBoundReducedWork()
    {
        using var content = new TestContent();
        content.AddRegion(Origin);
        content.AddRegion(Far);
        content.WriteObjects(Enumerable.Range(0, 60).Select(i => Spawn(i, i < 30 ? Origin : Far,
            3 + i % 6 * 4, 8, 3 + i % 5 * 5)).ToArray());
        using var world = new WorldSimulation(new WorldCatalog(content.DirectoryPath), Origin);
        for (int cycle = 0; cycle < 30; cycle++)
        {
            world.SetFocus(cycle % 2 == 0 ? Far : Origin);
            for (int i = 0; i < 7; i++) world.Step(1f / 60);
            var stats = world.GetStatistics();
            Assert.Equal(60, stats.Objects);
            Assert.Equal(stats.Objects, stats.Active + stats.Reduced + stats.Sleeping);
            Assert.Equal(30, stats.FullBodies);
            Assert.Equal(1, stats.PhysicsRegions);
            Assert.InRange(stats.MaximumReducedUpdatesPerTick, 0, 10);
            var snapshots = new List<WorldObjectState>();
            world.CopyObjects(new HashSet<RegionId> { Origin, Far }, snapshots);
            Assert.Equal(60, snapshots.Select(s => s.Id).Distinct().Count());
            Assert.All(snapshots, s => Assert.True(float.IsFinite(s.Position.Y)));
        }
        Assert.Equal(30, world.FocusChanges);
        Assert.Equal(210, world.Tick);
    }

    [Fact]
    public void AuthoredStaticGeometryParticipatesInFullPhysics()
    {
        using var content = new TestContent();
        content.AddRegion(Origin, new { position = new[] { 10f, 0.5f, 10f }, size = new[] { 4f, 1f, 4f }, color = "#cccccc" });
        content.WriteObjects(Spawn(1, Origin, 10, 4, 10), Spawn(2, Origin, 20, 4, 20));
        using var world = new WorldSimulation(new WorldCatalog(content.DirectoryPath), Origin);
        for (int i = 0; i < 240; i++) world.Step(1f / 60);
        Assert.InRange(world.GetObject(1).Position.Y, 1.48f, 1.52f);
        Assert.InRange(world.GetObject(2).Position.Y, 0.48f, 0.52f);
        Assert.Equal(2, world.GetStatistics().StaticBodies);
    }

    private static object Spawn(int id, RegionId region, float x, float y, float z, float[]? velocity = null) =>
        new { id, regionX = region.X, regionZ = region.Z, position = new[] { x, y, z }, color = "#aabbcc", velocity };

    private sealed class TestContent : IDisposable
    {
        public string DirectoryPath { get; } = Directory.CreateTempSubdirectory("strata-world-").FullName;
        public TestContent() => Directory.CreateDirectory(Path.Combine(DirectoryPath, "regions"));
        public string RegionPath(RegionId id) => Path.Combine(DirectoryPath, "regions", $"{id.X}_{id.Z}.json");
        public void AddRegion(RegionId id, params object[] statics) => File.WriteAllText(RegionPath(id),
            JsonSerializer.Serialize(new { name = id.ToString(), floorColor = "#808080", statics }));
        public void WriteObjects(params object[] objects) => File.WriteAllText(Path.Combine(DirectoryPath, "objects.json"),
            JsonSerializer.Serialize(new { objects }));
        public void Dispose() => Directory.Delete(DirectoryPath, recursive: true);
    }
}
