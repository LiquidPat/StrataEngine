using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Strata.Core;
using Strata.World;

namespace Strata.Sandbox;

internal static class WorldBaseline
{
    public static void Run(string directory)
    {
#if DEBUG
        throw new InvalidOperationException("Use a Release build for the world baseline.");
#else
        const int measuredSteps = 3000;
        var catalog = new WorldCatalog(SandboxOptions.DefaultWorldDirectory);
        var script = new WorldScript(catalog);
        using (var warmup = new WorldSimulation(catalog, script.Start))
            for (int i = 0; i < 300; i++) script.Step(warmup);
        using var world = new WorldSimulation(catalog, script.Start);
        Directory.CreateDirectory(directory);
        string prefix = Path.Combine(directory, $"world-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        var times = new double[measuredSteps];
        var focusTimes = new double[measuredSteps];
        int maxBodies = 0, maxRegions = 0, maxReduced = 0;
        using (var csv = new StreamWriter(prefix + ".csv"))
        {
            csv.WriteLine("tick,tick_ms,focus_ms,objects,full_bodies,active,reduced,sleeping,physics_regions,static_bodies,shapes,focus_changes,body_transitions,region_crossings,reduced_updates,max_reduced_per_tick,physics_loads,physics_unloads,focus_x,focus_z");
            for (int i = 0; i < measuredSteps; i++)
            {
                long start = Stopwatch.GetTimestamp();
                focusTimes[i] = script.Step(world);
                times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                var s = world.GetStatistics();
                if (s.Objects != catalog.Objects.Count || s.Objects != s.Active + s.Reduced + s.Sleeping ||
                    s.PhysicsRegions > 9 || s.FullBodies > s.Objects)
                    throw new InvalidOperationException($"World state inconsistent at tick {world.Tick}.");
                maxBodies = Math.Max(maxBodies, s.FullBodies);
                maxRegions = Math.Max(maxRegions, s.PhysicsRegions);
                maxReduced = Math.Max(maxReduced, s.Reduced);
                csv.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{world.Tick},{times[i]:F6},{focusTimes[i]:F6},{s.Objects},{s.FullBodies},{s.Active},{s.Reduced},{s.Sleeping},{s.PhysicsRegions},{s.StaticBodies},{s.Shapes},{s.FocusChanges},{s.BodyTransitions},{s.RegionCrossings},{s.ReducedUpdates},{s.MaximumReducedUpdatesPerTick},{s.RegionLoads},{s.RegionUnloads},{world.Focus.X},{world.Focus.Z}"));
            }
        }
        var stats = FrameStatistics.Calculate(times);
        var result = new
        {
            scenario = "v0.3 authored world fixed ticks, independent from rendering",
            commit = Environment.GetEnvironmentVariable("GITHUB_SHA"),
            os = Environment.OSVersion.ToString(), runtime = Environment.Version.ToString(),
            warmupTicks = 300, measuredSteps, simulatedSeconds = world.Tick / 60.0,
            meanTickMs = stats.MeanMs, p50TickMs = stats.P50Ms, p95TickMs = stats.P95Ms,
            p99TickMs = stats.P99Ms, maxTickMs = stats.WorstMs, maxFocusMs = focusTimes.Max(),
            maxBodies, maxRegions, maxReduced, final = world.GetStatistics()
        };
        string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(prefix + ".json", json);
        Console.WriteLine(json);
#endif
    }
}
