using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Strata.Core;
using Strata.Vehicles;

namespace Strata.Sandbox;

internal static class VehicleBaseline
{
    public static void Run(string directory)
    {
#if DEBUG
        throw new InvalidOperationException("Use a Release build for the vehicle baseline.");
#else
        const int count = 20, ticks = 3000;
        using (var warmup = new VehicleTrack(count, true))
            for (int i = 0; i < 300; i++) warmup.Step(VehicleSimulation.StepSeconds);
        using var track = new VehicleTrack(count, true);
        Directory.CreateDirectory(directory);
        string prefix = Path.Combine(directory, $"vehicles-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        var times = new double[ticks];
        using (var csv = new StreamWriter(prefix + ".csv"))
        {
            csv.WriteLine("tick,tick_ms,vehicles,rigid_bodies,static_bodies,shapes,awake,tire_contacts,normal_load_n,tire_force_n,tire_samples_total,tire_contacts_total,impact_events_total,shape_replacements_total,peak_impulse_ns,peak_dent_m,resets");
            for (int i = 0; i < ticks; i++)
            {
                long start = Stopwatch.GetTimestamp();
                track.Step(VehicleSimulation.StepSeconds);
                times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                var sample = track.GetSample();
                var s = sample.Current;
                if (s.Vehicles != count || s.RigidBodies != count || s.TireContacts > count * 4 || !float.IsFinite(sample.PeakDent) ||
                    sample.PeakDent > DeformableShell.MaximumDisplacement + 0.0001f)
                    throw new InvalidOperationException($"Vehicle workload inconsistent at tick {track.Tick}.");
                foreach (var car in track.Simulation.Vehicles)
                {
                    var position = car.Origin;
                    if (!float.IsFinite(position.LengthSquared()) || position.Y < -1 || position.Y > 10)
                        throw new InvalidOperationException($"Vehicle {car.Id} left the proving ground at tick {track.Tick}: {position}.");
                }
                csv.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"{track.Tick},{times[i]:F6},{s.Vehicles},{s.RigidBodies},{s.StaticBodies},{s.Shapes},{s.Awake},{s.TireContacts},{s.TotalNormalLoad:F4},{s.TotalTireForce:F4},{sample.TireSamples},{sample.TireContacts},{sample.Impacts},{sample.ShapeReplacements},{sample.PeakImpulse:F4},{sample.PeakDent:F6},{sample.Resets}"));
            }
        }
        var stat = FrameStatistics.Calculate(times);
        var final = track.GetSample();
        if (final.Impacts == 0 || final.ShapeReplacements == 0 || final.TireContacts == 0) throw new InvalidOperationException("Vehicle workload did not exercise steering/terrain and impacts.");
        var report = new { scenario = "v0.4 fixed ticks, 20 vehicles and repeated collisions", commit = Environment.GetEnvironmentVariable("GITHUB_SHA"),
            os = Environment.OSVersion.ToString(), runtime = Environment.Version.ToString(), warmupTicks = 300, measuredSteps = ticks,
            simulatedSeconds = ticks / 60.0, meanTickMs = stat.MeanMs, p50TickMs = stat.P50Ms, p95TickMs = stat.P95Ms,
            p99TickMs = stat.P99Ms, maxTickMs = stat.WorstMs, final };
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(prefix + ".json", json);
        Console.WriteLine(json);
#endif
    }
}
