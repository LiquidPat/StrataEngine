using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Strata.Core;
using Strata.Rendering;
using Strata.World;

namespace Strata.Sandbox;

internal readonly record struct FrameSample(double FrameMs, double UpdateMs, double SimulationMs, double DrawMs,
    int Steps, long CompletedSteps, double PendingMs, long OverloadedUpdates, int Boxes, int Awake, int StaticBodies,
    int Shapes, int Resets, float Zoom, float Yaw, float Pitch, WorldFrameSample World = default, bool WindowActive = true,
    VehicleFrameSample Vehicle = default);

internal readonly record struct WorldFrameSample(WorldStatistics Statistics, int RenderRegions, int VisibleObjects,
    long RenderLoads, long RenderUnloads, double ViewMs, double FocusMs, RegionId Focus, RegionId View);
internal readonly record struct VehicleFrameSample(VehicleTrackSample Track, int Visible, long MeshUploads);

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
            csv.WriteLine("frame,frame_ms,update_ms,simulation_ms,draw_ms,steps,completed_steps,pending_ms,overloaded_updates,boxes,awake,sleeping,static_bodies,shapes,resets,camera_zoom,camera_yaw,camera_pitch,window_active,full_bodies,active_objects,reduced_objects,physics_regions,render_regions,visible_objects,focus_changes,body_transitions,region_crossings,reduced_updates,max_reduced_per_tick,physics_loads,physics_unloads,render_loads,render_unloads,view_ms,focus_ms,focus_x,focus_z,view_x,view_z,vehicles,vehicle_bodies,vehicle_awake,vehicle_visible,tire_contacts,normal_load_n,tire_force_n,tire_samples_total,tire_contacts_total,impact_events_total,shape_replacements_total,peak_impulse_ns,peak_dent_m,mesh_uploads_total");
            for (int i = 0; i < samples.Count; i++)
            {
                var s = samples[i];
                var w = s.World;
                var stats = w.Statistics;
                var v = s.Vehicle;
                var vehicle = v.Track.Current;
                csv.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{i + 1},{s.FrameMs:F6},{s.UpdateMs:F6},{s.SimulationMs:F6},{s.DrawMs:F6},{s.Steps},{s.CompletedSteps},{s.PendingMs:F6},{s.OverloadedUpdates},{s.Boxes},{s.Awake},{s.Boxes - s.Awake},{s.StaticBodies},{s.Shapes},{s.Resets},{s.Zoom:F6},{s.Yaw:F6},{s.Pitch:F6},{(s.WindowActive ? 1 : 0)},{stats.FullBodies},{stats.Active},{stats.Reduced},{stats.PhysicsRegions},{w.RenderRegions},{w.VisibleObjects},{stats.FocusChanges},{stats.BodyTransitions},{stats.RegionCrossings},{stats.ReducedUpdates},{stats.MaximumReducedUpdatesPerTick},{stats.RegionLoads},{stats.RegionUnloads},{w.RenderLoads},{w.RenderUnloads},{w.ViewMs:F6},{w.FocusMs:F6},{w.Focus.X},{w.Focus.Z},{w.View.X},{w.View.Z},{vehicle.Vehicles},{vehicle.RigidBodies},{vehicle.Awake},{v.Visible},{vehicle.TireContacts},{vehicle.TotalNormalLoad:F4},{vehicle.TotalTireForce:F4},{v.Track.TireSamples},{v.Track.TireContacts},{v.Track.Impacts},{v.Track.ShapeReplacements},{v.Track.PeakImpulse:F4},{v.Track.PeakDent:F6},{v.MeshUploads}"));
            }
        }
        var report = new
        {
            scenario = options.Vehicles ? "v0.4 vehicles; surface-dependent tire forces and repeated solved-impulse chassis deformation" :
                options.WorldDirectory is null ? "v0.4 legacy box drops; fixed layout resets every 300 simulation ticks" :
                "v0.3 authored regions; independent simulation focus/camera route and periodic vertical velocity events",
            cameraMode = options.Vehicles ? "vehicle-route" : options.WorldDirectory is not null ? "world-route" : options.CameraSweep ? "sweep" : "fixed",
            camera = new { minZoom = samples.Min(s => s.Zoom), maxZoom = samples.Max(s => s.Zoom),
                minPitch = samples.Min(s => s.Pitch), maxPitch = samples.Max(s => s.Pitch),
                minYaw = samples.Min(s => s.Yaw), maxYaw = samples.Max(s => s.Yaw) },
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
            inactiveFrames = samples.Count(s => !s.WindowActive),
            world = options.WorldDirectory is null ? null : new
            {
                minFullBodies = samples.Min(s => s.World.Statistics.FullBodies),
                maxFullBodies = samples.Max(s => s.World.Statistics.FullBodies),
                maxActive = samples.Max(s => s.World.Statistics.Active),
                maxReduced = samples.Max(s => s.World.Statistics.Reduced),
                maxSleeping = samples.Max(s => s.World.Statistics.Sleeping),
                maxPhysicsRegions = samples.Max(s => s.World.Statistics.PhysicsRegions),
                maxRenderRegions = samples.Max(s => s.World.RenderRegions),
                minVisible = samples.Min(s => s.World.VisibleObjects),
                maxVisible = samples.Max(s => s.World.VisibleObjects),
                focusChanges = samples[^1].World.Statistics.FocusChanges,
                bodyTransitions = samples[^1].World.Statistics.BodyTransitions,
                regionCrossings = samples[^1].World.Statistics.RegionCrossings,
                reducedUpdates = samples[^1].World.Statistics.ReducedUpdates,
                maxReducedPerTick = samples[^1].World.Statistics.MaximumReducedUpdatesPerTick,
                physicsLoads = samples[^1].World.Statistics.RegionLoads,
                physicsUnloads = samples[^1].World.Statistics.RegionUnloads,
                renderLoads = samples[^1].World.RenderLoads,
                renderUnloads = samples[^1].World.RenderUnloads,
                meanViewMs = samples.Average(s => s.World.ViewMs),
                maxViewMs = samples.Max(s => s.World.ViewMs),
                maxFocusMs = samples.Max(s => s.World.FocusMs)
            },
            vehicles = !options.Vehicles ? null : new
            {
                minVehicles = samples.Min(s => s.Vehicle.Track.Current.Vehicles),
                maxVehicles = samples.Max(s => s.Vehicle.Track.Current.Vehicles),
                maxRigidBodies = samples.Max(s => s.Vehicle.Track.Current.RigidBodies),
                maxShapes = samples.Max(s => s.Shapes),
                minVisible = samples.Min(s => s.Vehicle.Visible),
                maxVisible = samples.Max(s => s.Vehicle.Visible),
                maxTireContacts = samples.Max(s => s.Vehicle.Track.Current.TireContacts),
                meanNormalLoad = samples.Average(s => s.Vehicle.Track.Current.TotalNormalLoad),
                meanTireForce = samples.Average(s => s.Vehicle.Track.Current.TotalTireForce),
                tireSamples = samples[^1].Vehicle.Track.TireSamples,
                tireContacts = samples[^1].Vehicle.Track.TireContacts,
                impacts = samples[^1].Vehicle.Track.Impacts,
                shapeReplacements = samples[^1].Vehicle.Track.ShapeReplacements,
                peakImpulse = samples[^1].Vehicle.Track.PeakImpulse,
                peakDent = samples[^1].Vehicle.Track.PeakDent,
                meshUploads = samples[^1].Vehicle.MeshUploads
            },
            allocatedBytes,
            gcCollectionsByGeneration = collections,
            peakWorkingSetBytes,
            gpuTimeMs = (double?)null,
            notes = "CPU-side wall times; Draw excludes Present. Frame interval includes Present and scheduling. " +
                    (options.Vehicles ? "Simulation includes tire raycasts, solver, chassis deformation and scripted resets; Draw includes mesh uploads. " :
                        options.WorldDirectory is null ? "Update includes simulation and snapshots. Simulation includes scripted resets. " :
                        "Update includes simulation and view preparation. Simulation includes focus changes, loading and scripted events. ") +
                    "Allocation includes recorder. " +
                    "GPU timestamps unavailable. No mixed-object performance acceptance."
        };
        File.WriteAllText(summaryPath, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Benchmark: {samples.Count} frames, {frameStatistics.Fps:F2} FPS, p95 {frameStatistics.P95Ms:F3} ms.");
        Console.WriteLine($"Raw frames: {csvPath}\nReport: {summaryPath}");
    }
}
