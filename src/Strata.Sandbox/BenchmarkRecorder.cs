using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Strata.Core;
using Strata.Rendering;

namespace Strata.Sandbox;

internal readonly record struct FrameSample(double FrameMs, double UpdateMs, double SimulationMs, double DrawMs,
    int Steps, long CompletedSteps, double PendingMs, long OverloadedUpdates, int Boxes, int Awake, int StaticBodies,
    int Shapes, int Resets);

internal sealed class BenchmarkRecorder
{
    private readonly SandboxOptions options;
    private readonly List<FrameSample> samples;
    private readonly int[] initialCollections = new int[GC.MaxGeneration + 1];
    private long initialAllocations;
    private bool started;

    public BenchmarkRecorder(SandboxOptions options)
    {
        this.options = options;
        samples = new List<FrameSample>(options.DurationSeconds * 240);
    }

    public void Start()
    {
        initialAllocations = GC.GetTotalAllocatedBytes(true);
        for (int i = 0; i < initialCollections.Length; i++)
            initialCollections[i] = GC.CollectionCount(i);
        started = true;
    }

    public void Add(FrameSample sample)
    {
        if (!started)
            throw new InvalidOperationException("Benchmark has not started.");
        samples.Add(sample);
    }

    public void WriteReport(PixelRenderer renderer, int outputWidth, int outputHeight, string presentInterval)
    {
        if (samples.Count == 0)
            throw new InvalidOperationException("Benchmark produced no frames.");
        long allocatedBytes = GC.GetTotalAllocatedBytes(true) - initialAllocations;
        int[] collections = initialCollections.Select((initial, generation) => GC.CollectionCount(generation) - initial).ToArray();
        using var process = Process.GetCurrentProcess();
        long peakWorkingSetBytes = process.PeakWorkingSet64;
        var frameStatistics = FrameStatistics.Calculate(samples.Select(s => s.FrameMs));
        string directory = options.BenchmarkDirectory!;
        Directory.CreateDirectory(directory);
        // Unique file names prevent accidentally overwriting a previous run.
        string runId = $"{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";
        string csvPath = Path.Combine(directory, $"{runId}.csv");
        string summaryPath = Path.Combine(directory, $"{runId}.json");
        using (var csv = new StreamWriter(csvPath))
        {
            csv.WriteLine("frame,frame_ms,update_ms,simulation_ms,draw_ms,steps,completed_steps,pending_ms,overloaded_updates,boxes,awake,sleeping,static_bodies,shapes,resets");
            for (int i = 0; i < samples.Count; i++)
            {
                var s = samples[i];
                csv.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{i + 1},{s.FrameMs:F6},{s.UpdateMs:F6},{s.SimulationMs:F6},{s.DrawMs:F6},{s.Steps},{s.CompletedSteps},{s.PendingMs:F6},{s.OverloadedUpdates},{s.Boxes},{s.Awake},{s.Boxes - s.Awake},{s.StaticBodies},{s.Shapes},{s.Resets}"));
            }
        }
        var report = new
        {
            scenario = "v0.1 simple box drops; fixed layout resets every 300 simulation ticks",
            runId,
            timestampUtc = DateTimeOffset.UtcNow,
            operatingSystem = RuntimeInformation.OSDescription,
            runtime = RuntimeInformation.FrameworkDescription,
            architecture = RuntimeInformation.ProcessArchitecture.ToString(),
            cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"),
            logicalProcessors = Environment.ProcessorCount,
            adapter = renderer.AdapterDescription,
            adapterVendorId = renderer.AdapterVendorId,
            adapterDeviceId = renderer.AdapterDeviceId,
            backend = renderer.Backend.ToString(),
            monoGameAssembly = typeof(Microsoft.Xna.Framework.Game).Assembly.GetName().Version?.ToString(),
            monoGamePackage = "3.8.6.1",
            bepuPackage = "2.4.0",
            requestedBodies = options.Bodies,
            warmupSeconds = options.WarmupSeconds,
            requestedMeasurementSeconds = options.DurationSeconds,
            actualMeasurementSeconds = samples.Sum(s => s.FrameMs) / 1000,
            frames = samples.Count,
            outputWidth,
            outputHeight,
            internalWidth = PixelRenderer.InternalWidth,
            internalHeight = PixelRenderer.InternalHeight,
            presentInterval,
            windowed = true,
            frameStatistics,
            meanUpdateMs = samples.Average(s => s.UpdateMs),
            meanSimulationMs = samples.Average(s => s.SimulationMs),
            meanDrawMs = samples.Average(s => s.DrawMs),
            simulationSteps = samples.Sum(s => (long)s.Steps),
            maxPendingMs = samples.Max(s => s.PendingMs),
            overloadsDuringMeasurement = samples[^1].OverloadedUpdates,
            minAwake = samples.Min(s => s.Awake),
            maxAwake = samples.Max(s => s.Awake),
            meanAwake = samples.Average(s => s.Awake),
            staticBodies = samples[^1].StaticBodies,
            shapes = samples[^1].Shapes,
            sceneResets = samples[^1].Resets,
            minBoxes = samples.Min(s => s.Boxes),
            maxBoxes = samples.Max(s => s.Boxes),
            allocatedBytes,
            gcCollectionsByGeneration = collections,
            peakWorkingSetBytes,
            gpuTimeMs = (double?)null,
            notes = "CPU-side wall times; Draw excludes Present. Frame interval includes Present and scheduling. " +
                    "Update includes simulation and snapshots. Simulation includes scripted resets. Allocation includes recorder. " +
                    "GPU timestamps unavailable. No mixed-object performance acceptance."
        };
        File.WriteAllText(summaryPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Benchmark: {samples.Count} frames, {frameStatistics.Fps:F2} FPS, p95 {frameStatistics.P95Ms:F3} ms.");
        Console.WriteLine($"Raw frames: {csvPath}\nReport: {summaryPath}");
    }
}
