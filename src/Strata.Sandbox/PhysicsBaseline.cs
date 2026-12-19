using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Strata.Core;

namespace Strata.Sandbox;

/// <summary>Measures the same 100-box scenario without creating a graphics device.</summary>
internal static class PhysicsBaseline
{
    public static void Run(string directory)
    {
#if DEBUG
        throw new InvalidOperationException("Run the physics baseline using a Release build.");
#else
        const int bodies = 100;
        const int measuredSteps = 3000;
        using var scene = new DropScene(bodies);
        var clock = new FixedStepClock();
        Action<float> simulate = seconds => scene.Step(seconds, autoReset: true);
        for (int i = 0; i < DropScene.ResetIntervalTicks; i++)
            clock.StepOnce(simulate);
        scene.Reset();
        clock = new FixedStepClock();
        int resetsAtStart = scene.ResetCount;
        var snapshots = new BoxSnapshot[bodies];
        var times = new double[measuredSteps];
        var awakeCounts = new int[measuredSteps];
        var resetCounts = new int[measuredSteps];
        for (int i = 0; i < measuredSteps; i++)
        {
            long start = Stopwatch.GetTimestamp();
            clock.StepOnce(simulate);
            times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            if (scene.Physics.CopySnapshots(snapshots) != bodies)
                throw new InvalidOperationException("Physics baseline lost bodies.");
            foreach (var box in snapshots)
            {
                if (!float.IsFinite(box.Position.Y) || box.Position.Y < 0.3f)
                    throw new InvalidOperationException($"Invalid body position at tick {i + 1}.");
                if (box.Awake)
                    awakeCounts[i]++;
            }
            resetCounts[i] = scene.ResetCount - resetsAtStart;
        }
        var stats = FrameStatistics.Calculate(times);
        Directory.CreateDirectory(directory);
        string name = $"physics-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";
        using (var csv = new StreamWriter(Path.Combine(directory, name + ".csv")))
        {
            csv.WriteLine("tick,simulation_ms,boxes,awake,sleeping,static_bodies,shapes,resets");
            for (int i = 0; i < measuredSteps; i++)
                csv.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{i + 1},{times[i]:F6},{bodies},{awakeCounts[i]},{bodies - awakeCounts[i]},1,2,{resetCounts[i]}"));
        }
        var report = new
        {
            scenario = "v0.1 CPU-only simple box drops; no graphics device or frame timing",
            timestampUtc = DateTimeOffset.UtcNow,
            commit = Environment.GetEnvironmentVariable("GITHUB_SHA"),
            os = RuntimeInformation.OSDescription,
            runtime = RuntimeInformation.FrameworkDescription,
            architecture = RuntimeInformation.ProcessArchitecture.ToString(),
            cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"),
            logicalProcessors = Environment.ProcessorCount,
            bodies,
            staticBodies = scene.Physics.StaticBodyCount,
            shapes = scene.Physics.ShapeCount,
            warmupTicks = DropScene.ResetIntervalTicks,
            measuredSteps,
            tickRate = clock.TickRate,
            simulatedSeconds = (double)clock.CompletedSteps / clock.TickRate,
            sceneResets = resetCounts[^1],
            meanSimulationMs = stats.MeanMs,
            p50SimulationMs = stats.P50Ms,
            p95SimulationMs = stats.P95Ms,
            p99SimulationMs = stats.P99Ms,
            worstSimulationMs = stats.WorstMs,
            minAwake = awakeCounts.Min(),
            maxAwake = awakeCounts.Max(),
            meanAwake = awakeCounts.Average(),
            measurement = "CPU-side elapsed time for one fixed tick, including scripted resets. No GPU or FPS measurement."
        };
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(directory, name + ".json"), json);
        Console.WriteLine(json);
#endif
    }
}
