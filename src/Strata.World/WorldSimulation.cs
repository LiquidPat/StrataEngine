using System.Numerics;
using Strata.Physics;

namespace Strata.World;

public enum ObjectActivity { Active, Reduced, Sleeping }

public readonly record struct WorldObjectState(int Id, WorldPosition Position, Quaternion Orientation,
    Vector3 LinearVelocity, Vector3 AngularVelocity, bool Awake, ObjectActivity Activity, long LastTick, uint Color);

public readonly record struct WorldStatistics(int Objects, int FullBodies, int Active, int Reduced, int Sleeping,
    int PhysicsRegions, int StaticBodies, int Shapes, long FocusChanges, long BodyTransitions, long RegionCrossings,
    long ReducedUpdates, int MaximumReducedUpdatesPerTick, long RegionLoads, long RegionUnloads);

/// <summary>Owns persistent object identities and a bounded, region-local full physics neighborhood.</summary>
public sealed class WorldSimulation : IDisposable
{
    public const int TickRate = 60;
    public const int ActiveRadius = 1;
    public const int ReducedInterval = 6;
    private const float StepSeconds = 1f / TickRate;
    private readonly WorldCatalog catalog;
    private readonly RegionStream physicsRegions;
    private readonly Dictionary<int, Entry> objects = new();
    private readonly Dictionary<RegionId, HashSet<int>> spatial = new();
    private readonly HashSet<int> active = new();
    private readonly HashSet<int>[] reduced = Enumerable.Range(0, ReducedInterval).Select(_ => new HashSet<int>()).ToArray();
    private readonly List<int> work = new();
    private BoxSimulation? physics;
    private bool disposed;

    public RegionId Focus { get; private set; }
    public long Tick { get; private set; }
    public int ObjectCount => objects.Count;
    public long FocusChanges { get; private set; }
    public long BodyTransitions { get; private set; }
    public long RegionCrossings { get; private set; }
    public long ReducedUpdates { get; private set; }
    public int MaximumReducedUpdatesPerTick { get; private set; }

    public WorldSimulation(WorldCatalog catalog, RegionId focus)
    {
        this.catalog = catalog;
        physicsRegions = new RegionStream(catalog);
        foreach (var definition in catalog.Objects)
        {
            var entry = new Entry(definition);
            objects.Add(entry.Id, entry);
            AddSpatial(entry.Position.Region, entry.Id);
            reduced[entry.Id % ReducedInterval].Add(entry.Id);
        }
        SetFocus(focus);
        BodyTransitions = 0;
    }

    /// <summary>Changes gameplay relevance independently from any camera. Call between fixed ticks.</summary>
    public void SetFocus(RegionId focus)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (physics is not null && Focus == focus) return;
        var (min, max) = Neighborhood(focus, ActiveRadius);
        var residency = physicsRegions.Prepare(catalog.Query(min, max));

        var candidates = new List<int>();
        for (long z = min.Z; z <= max.Z; z++)
        for (long x = min.X; x <= max.X; x++)
            if (spatial.TryGetValue(new RegionId((int)x, (int)z), out var ids))
                candidates.AddRange(ids);
        candidates.Sort();

        var replacement = new BoxSimulation();
        var nextActive = new Dictionary<int, int>();
        var advanced = new Dictionary<int, ReducedMotion>();
        try
        {
            foreach (var region in residency.Regions.Values)
            {
                Vector3 origin = WorldPosition.FromLocal(region.Id, Vector3.Zero).RelativeTo(focus);
                replacement.AddStaticBox(origin + new Vector3(RegionId.Size / 2f, -0.5f, RegionId.Size / 2f),
                    new Vector3(RegionId.Size, 1, RegionId.Size));
                foreach (var box in region.StaticBoxes)
                    replacement.AddStaticBox(origin + box.Position, box.Size);
            }
            foreach (int id in candidates)
            {
                var entry = objects[id];
                if (!entry.PhysicsId.HasValue && entry.Awake)
                {
                    var motion = PredictReduced(entry, Tick);
                    advanced.Add(id, motion);
                    if (motion.Position.Region.IsWithin(focus, ActiveRadius))
                        nextActive.Add(id, replacement.AddBox(new BoxMotion(motion.Position.RelativeTo(focus), motion.Orientation,
                            motion.LinearVelocity, motion.AngularVelocity, motion.Awake)));
                }
                else if (entry.Position.Region.IsWithin(focus, ActiveRadius))
                    nextActive.Add(id, replacement.AddBox(ToMotion(entry, focus)));
            }
        }
        catch
        {
            replacement.Dispose();
            throw;
        }

        // The entire replacement was built before committing either residency or dynamic state.
        physicsRegions.Commit(residency);
        foreach (var (id, motion) in advanced)
        {
            var entry = objects[id];
            ApplyReduced(entry, motion, Tick);
            ScheduleReduced(entry);
        }
        foreach (int id in active)
        {
            if (nextActive.ContainsKey(id)) continue;
            var entry = objects[id];
            entry.PhysicsId = null;
            entry.LastTick = Tick;
            ScheduleReduced(entry);
            BodyTransitions++;
        }
        foreach (var (id, physicsId) in nextActive)
        {
            var entry = objects[id];
            if (!entry.PhysicsId.HasValue) BodyTransitions++;
            entry.PhysicsId = physicsId;
            entry.LastTick = Tick;
            reduced[id % ReducedInterval].Remove(id);
        }
        active.Clear();
        active.UnionWith(nextActive.Keys);
        if (physics is not null)
        {
            physics.Dispose();
            FocusChanges++;
        }
        physics = replacement;
        Focus = focus;
    }

    public void Step(float seconds)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (seconds != StepSeconds)
            throw new ArgumentOutOfRangeException(nameof(seconds), "World simulation requires a 60 Hz fixed tick.");
        Tick++;
        physics!.Step(seconds);

        work.Clear();
        foreach (int id in active)
        {
            var entry = objects[id];
            var motion = physics.GetMotion(entry.PhysicsId!.Value);
            Move(entry, WorldPosition.FromLocal(Focus, motion.Position));
            entry.Orientation = motion.Orientation;
            entry.LinearVelocity = motion.LinearVelocity;
            entry.AngularVelocity = motion.AngularVelocity;
            entry.Awake = motion.Awake;
            entry.LastTick = Tick;
            if (!entry.Position.Region.IsWithin(Focus, ActiveRadius)) work.Add(id);
        }
        foreach (int id in work)
        {
            var entry = objects[id];
            physics.RemoveBox(entry.PhysicsId!.Value);
            entry.PhysicsId = null;
            active.Remove(id);
            ScheduleReduced(entry);
            BodyTransitions++;
        }

        work.Clear();
        work.AddRange(reduced[(int)(Tick % ReducedInterval)]);
        int processed = 0;
        foreach (int id in work)
        {
            var entry = objects[id];
            if (entry.LastTick == Tick) continue;
            AdvanceReduced(entry, Tick);
            processed++;
            if (entry.Position.Region.IsWithin(Focus, ActiveRadius)) Promote(entry);
            else ScheduleReduced(entry);
        }
        ReducedUpdates += processed;
        MaximumReducedUpdatesPerTick = Math.Max(MaximumReducedUpdatesPerTick, processed);
    }

    public void SetLinearVelocity(int id, Vector3 velocity)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!float.IsFinite(velocity.X) || !float.IsFinite(velocity.Y) || !float.IsFinite(velocity.Z))
            throw new ArgumentException("Velocity must be finite.", nameof(velocity));
        var entry = objects[id];
        if (!entry.PhysicsId.HasValue && entry.Awake) AdvanceReduced(entry, Tick);
        entry.LinearVelocity = velocity;
        entry.Awake = true;
        entry.LastTick = Tick;
        if (entry.PhysicsId.HasValue) physics!.SetLinearVelocity(entry.PhysicsId.Value, velocity);
        else if (entry.Position.Region.IsWithin(Focus, ActiveRadius)) Promote(entry);
        else ScheduleReduced(entry);
    }

    public WorldObjectState GetObject(int id) => objects[id].Snapshot();

    public void CopyObjects(IReadOnlySet<RegionId> regions, List<WorldObjectState> destination)
    {
        destination.Clear();
        foreach (var region in regions)
            if (spatial.TryGetValue(region, out var ids))
                foreach (int id in ids) destination.Add(objects[id].Snapshot());
    }

    public WorldStatistics GetStatistics()
    {
        int activeAwake = 0;
        foreach (int id in active)
            if (objects[id].Awake) activeAwake++;
        int reducedCount = 0;
        foreach (var bucket in reduced) reducedCount += bucket.Count;
        return new WorldStatistics(objects.Count, active.Count, activeAwake, reducedCount,
            objects.Count - activeAwake - reducedCount, physicsRegions.Loaded.Count, physics!.StaticBodyCount,
            physics.ShapeCount, FocusChanges, BodyTransitions, RegionCrossings, ReducedUpdates,
            MaximumReducedUpdatesPerTick, physicsRegions.Loads, physicsRegions.Unloads);
    }

    private void AdvanceReduced(Entry entry, long tick) => ApplyReduced(entry, PredictReduced(entry, tick), tick);

    private ReducedMotion PredictReduced(Entry entry, long tick)
    {
        int steps = checked((int)(tick - entry.LastTick));
        if (steps == 0) return new ReducedMotion(entry.Position, entry.Orientation, entry.LinearVelocity, entry.AngularVelocity, entry.Awake);
        if (steps < 0 || steps > ReducedInterval)
            throw new InvalidOperationException($"Unbounded reduced simulation debt for object {entry.Id}: {steps} ticks.");
        float elapsed = steps * StepSeconds;
        var velocity = entry.LinearVelocity;
        // Closed-form sum of the same fixed-step, semi-implicit gravity updates, without a catch-up loop.
        float y = entry.Position.Y + velocity.Y * elapsed - 9.81f * StepSeconds * StepSeconds * steps * (steps + 1) / 2;
        velocity.Y -= 9.81f * elapsed;
        var position = new WorldPosition(entry.Position.X + (double)velocity.X * elapsed, y,
            entry.Position.Z + (double)velocity.Z * elapsed);
        Quaternion orientation = entry.Orientation;
        Vector3 angularVelocity = entry.AngularVelocity;
        bool awake = entry.Awake;
        float speed = angularVelocity.Length();
        if (speed > 1e-6f)
            orientation = Quaternion.Normalize(Quaternion.CreateFromAxisAngle(angularVelocity / speed, speed * elapsed) * orientation);

        // Reduced boxes approximate support as the authored ground plane and sleep at contact.
        float support = 0.5f * (Math.Abs(Vector3.Transform(Vector3.UnitX, orientation).Y) +
            Math.Abs(Vector3.Transform(Vector3.UnitY, orientation).Y) + Math.Abs(Vector3.Transform(Vector3.UnitZ, orientation).Y));
        if (catalog.Contains(position.Region) && position.Y <= support && velocity.Y <= 0)
        {
            position = position with { Y = support };
            velocity = Vector3.Zero;
            angularVelocity = Vector3.Zero;
            awake = false;
        }
        if (!float.IsFinite(position.Y)) throw new InvalidOperationException($"Non-finite reduced height for object {entry.Id}.");
        return new ReducedMotion(position, orientation, velocity, angularVelocity, awake);
    }

    private void ApplyReduced(Entry entry, ReducedMotion motion, long tick)
    {
        Move(entry, motion.Position);
        entry.Orientation = motion.Orientation;
        entry.LinearVelocity = motion.LinearVelocity;
        entry.AngularVelocity = motion.AngularVelocity;
        entry.Awake = motion.Awake;
        entry.LastTick = tick;
    }

    private void Promote(Entry entry)
    {
        entry.PhysicsId = physics!.AddBox(ToMotion(entry, Focus));
        active.Add(entry.Id);
        reduced[entry.Id % ReducedInterval].Remove(entry.Id);
        BodyTransitions++;
    }

    private void ScheduleReduced(Entry entry)
    {
        var bucket = reduced[entry.Id % ReducedInterval];
        if (entry.Awake) bucket.Add(entry.Id);
        else bucket.Remove(entry.Id);
    }

    private void Move(Entry entry, WorldPosition position)
    {
        if (!float.IsFinite(position.Y)) throw new InvalidOperationException($"Non-finite height for object {entry.Id}.");
        RegionId oldRegion = entry.Position.Region;
        RegionId next = position.Region;
        if (oldRegion != next)
        {
            var ids = spatial[oldRegion];
            ids.Remove(entry.Id);
            if (ids.Count == 0) spatial.Remove(oldRegion);
            AddSpatial(next, entry.Id);
            RegionCrossings++;
        }
        entry.Position = position;
    }

    private void AddSpatial(RegionId region, int id)
    {
        if (!spatial.TryGetValue(region, out var ids)) spatial.Add(region, ids = new HashSet<int>());
        ids.Add(id);
    }

    private static BoxMotion ToMotion(Entry entry, RegionId origin) => new(entry.Position.RelativeTo(origin),
        entry.Orientation, entry.LinearVelocity, entry.AngularVelocity, entry.Awake);

    private static (RegionId Minimum, RegionId Maximum) Neighborhood(RegionId center, int radius) =>
        (new RegionId((int)Math.Max(int.MinValue, (long)center.X - radius), (int)Math.Max(int.MinValue, (long)center.Z - radius)),
            new RegionId((int)Math.Min(int.MaxValue, (long)center.X + radius), (int)Math.Min(int.MaxValue, (long)center.Z + radius)));

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        physics?.Dispose();
    }

    private readonly record struct ReducedMotion(WorldPosition Position, Quaternion Orientation, Vector3 LinearVelocity,
        Vector3 AngularVelocity, bool Awake);

    private sealed class Entry(WorldObjectDefinition definition)
    {
        public int Id { get; } = definition.Id;
        public uint Color { get; } = definition.Color;
        public WorldPosition Position = definition.Position;
        public Quaternion Orientation = Quaternion.Identity;
        public Vector3 LinearVelocity = definition.Velocity;
        public Vector3 AngularVelocity;
        public bool Awake = true;
        public int? PhysicsId;
        public long LastTick;

        public WorldObjectState Snapshot() => new(Id, Position, Orientation, LinearVelocity, AngularVelocity, Awake,
            !Awake ? ObjectActivity.Sleeping : PhysicsId.HasValue ? ObjectActivity.Active : ObjectActivity.Reduced, LastTick, Color);
    }
}
