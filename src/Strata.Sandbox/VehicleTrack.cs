using Microsoft.Xna.Framework;
using Strata.Physics;
using Strata.Rendering;
using Strata.Vehicles;
using Numerics = System.Numerics;

namespace Strata.Sandbox;

internal readonly record struct VehicleTrackSample(VehicleStatistics Current, long TireSamples, long TireContacts,
    long Impacts, long ShapeReplacements, float PeakImpulse, float PeakDent, int Resets);

/// <summary>Small authored proving ground and a repeatable multi-vehicle crash/handling workload.</summary>
internal sealed class VehicleTrack : IDisposable
{
    private static readonly SurfaceMaterial[] Surfaces = [RoadSurfaces.Asphalt, RoadSurfaces.Gravel, RoadSurfaces.Ice];
    private static readonly Color[] GroundColors = [new(90, 100, 110), new(157, 125, 83), new(125, 185, 207)];
    private readonly int count;
    private readonly bool benchmark;
    private int startSurface;
    private int sinceReset;
    private int lastImpacts, lastReplacements;
    private long tireSamples, tireContacts, impacts, replacements;
    private float peakImpulse, peakDent;
    private readonly List<RenderBox> statics = new();
    public VehicleSimulation Simulation { get; private set; } = new();
    public IReadOnlyList<RenderBox> StaticGeometry => statics;
    public long Tick { get; private set; }
    public int Resets { get; private set; }
    public Vehicle Selected => Simulation.Vehicles[0];

    public VehicleTrack(int count, bool benchmark)
    {
        this.count = count;
        this.benchmark = benchmark;
        Build();
    }

    private void Static(Vector3 center, Vector3 size, SurfaceMaterial material, Color tint)
    {
        Simulation.AddStaticBox(new ColliderBox(new Numerics.Vector3(center.X, center.Y, center.Z),
            new Numerics.Vector3(size.X, size.Y, size.Z)), material);
        statics.Add(new RenderBox(Matrix.CreateScale(size) * Matrix.CreateTranslation(center), tint));
    }

    private void Mark(Vector3 center, Vector3 size, Color tint) =>
        statics.Add(new RenderBox(Matrix.CreateScale(size) * Matrix.CreateTranslation(center), tint));

    private void Build()
    {
        if (benchmark)
        {
            int columns = Math.Min(5, count), rows = (count + columns - 1) / columns;
            const float width = 8, depth = 26;
            for (int x = 0; x < columns; x++)
            {
                float centerX = (x - (columns - 1) / 2f) * width;
                Static(new Vector3(centerX, -0.5f, 0), new Vector3(width, 1, rows * depth), Surfaces[x % 3], GroundColors[x % 3]);
                Mark(new Vector3(centerX + width / 2 - 0.15f, 0.012f, 0), new Vector3(0.06f, 0.02f, rows * depth), new Color(210, 210, 195));
            }
            for (int i = 0; i < count; i++)
            {
                int column = i % columns, row = i / columns;
                float x = (column - (columns - 1) / 2f) * width;
                float z = (row - (rows - 1) / 2f) * depth;
                Static(new Vector3(x, 0.65f, z + 10), new Vector3(width - 0.25f, 1.3f, 0.8f), RoadSurfaces.Asphalt, new Color(170, 166, 151));
                Simulation.AddVehicle(new VehicleDefinition(PayloadMass: 100 + 50 * (i % 3), PayloadPosition: new Numerics.Vector3(0, 0, i % 2 == 0 ? -0.8f : 0.8f)),
                    new Numerics.Vector3(x, 0.66f, z - 8), Numerics.Quaternion.Identity);
            }
        }
        else
        {
            for (int i = 0; i < Surfaces.Length; i++)
            {
                float x = (i - 1) * 12;
                Static(new Vector3(x, -0.5f, 0), new Vector3(12, 1, 70), Surfaces[i], GroundColors[i]);
                Mark(new Vector3(x + 5.85f, 0.012f, 0), new Vector3(0.10f, 0.02f, 70), new Color(220, 220, 207));
                for (int z = -30; z <= 28; z += 6)
                    Mark(new Vector3(x, 0.012f, z), new Vector3(0.12f, 0.02f, 2), new Color(208, 208, 192));
            }
            Static(new Vector3(0, 0.75f, 34.3f), new Vector3(36, 1.5f, 1.2f), RoadSurfaces.Asphalt, new Color(178, 170, 148));
            Static(new Vector3(-17.7f, 0.5f, 0), new Vector3(0.6f, 1, 68), RoadSurfaces.Asphalt, new Color(178, 170, 148));
            Static(new Vector3(17.7f, 0.5f, 0), new Vector3(0.6f, 1, 68), RoadSurfaces.Asphalt, new Color(178, 170, 148));
            Static(new Vector3(0, 0.6f, -34.3f), new Vector3(36, 1.2f, 1), RoadSurfaces.Asphalt, new Color(178, 170, 148));
            Simulation.AddVehicle(new VehicleDefinition(), new Numerics.Vector3((startSurface - 1) * 12, 0.66f, -20), Numerics.Quaternion.Identity);
        }
    }

    public void Step(float seconds)
    {
        if (benchmark && sinceReset == 300) Reset();
        if (benchmark)
        {
            foreach (var car in Simulation.Vehicles)
            {
                float throttle = sinceReset < 250 ? 1 : 0;
                float brake = sinceReset >= 250 ? 1 : car.Id % 5 == 0 && sinceReset is >= 75 and < 105 ? 0.6f : 0;
                float steer = car.Id % 4 == 0 && sinceReset is >= 90 and < 120 ? 0.12f : 0;
                car.SetInput(new VehicleInput(throttle, steer, brake));
            }
        }
        Simulation.Step(seconds);
        sinceReset++;
        Tick++;
        var stats = Simulation.GetStatistics();
        tireSamples += stats.Vehicles * 4;
        tireContacts += stats.TireContacts;
        impacts += stats.ImpactEvents - lastImpacts;
        replacements += stats.ShapeReplacements - lastReplacements;
        lastImpacts = stats.ImpactEvents;
        lastReplacements = stats.ShapeReplacements;
        peakImpulse = Math.Max(peakImpulse, stats.PeakContactImpulse);
        peakDent = Math.Max(peakDent, stats.MaximumDent);
    }

    public VehicleTrackSample GetSample() => new(Simulation.GetStatistics(), tireSamples, tireContacts, impacts, replacements, peakImpulse, peakDent, Resets);

    private void Reset()
    {
        Simulation.Dispose();
        Simulation = new VehicleSimulation();
        statics.Clear();
        sinceReset = lastImpacts = lastReplacements = 0;
        Resets++;
        Build();
    }

    public void Restart(bool nextSurface)
    {
        if (benchmark) throw new InvalidOperationException("Interactive restart is only for the test track.");
        if (nextSurface) startSurface = (startSurface + 1) % Surfaces.Length;
        Reset();
        Tick = tireSamples = tireContacts = impacts = replacements = 0;
        Resets = 0;
        peakImpulse = peakDent = 0;
    }

    public void Dispose() => Simulation.Dispose();
}
