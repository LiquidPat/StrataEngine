using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Strata.Rendering;
using Strata.World;

namespace Strata.Sandbox;

/// <summary>Camera-dependent geometry streaming and culling. It only reads simulation state.</summary>
internal sealed class WorldView(WorldCatalog catalog)
{
    // Cover authored geometry (0..32) and give dynamic boxes room above and below the ground.
    public const float MinimumSceneY = -2;
    public const float MaximumSceneY = 48;
    private readonly RegionStream stream = new(catalog);
    private readonly HashSet<RegionId> query = new();
    private readonly List<WorldObjectState> objects = new();
    private readonly List<RenderBox> statics = new();
    private readonly List<RenderBox> instances = new();
    private BoundingFrustum? frustum;
    private RegionId origin;
    private long preparedTick = -1;

    public Matrix ViewProjection { get; private set; }
    public int VisibleObjects { get; private set; }
    public IReadOnlyDictionary<RegionId, RegionData> LoadedRegions => stream.Loaded;
    public long Loads => stream.Loads;
    public long Unloads => stream.Unloads;
    public ReadOnlySpan<RenderBox> Instances => CollectionsMarshal.AsSpan(instances);
    public void Invalidate() => preparedTick = -1;

    public void Prepare(WorldSimulation world, PixelCamera camera, RegionId renderOrigin)
    {
        Matrix matrix = camera.GetViewProjectionForHeightRange(renderOrigin.OriginX, renderOrigin.OriginZ, MinimumSceneY, MaximumSceneY);
        bool cameraChanged = frustum is null || matrix != ViewProjection || origin != renderOrigin;
        if (!cameraChanged && world.Tick == preparedTick) return;
        if (cameraChanged)
        {
            origin = renderOrigin;
            ViewProjection = matrix;
            frustum = new BoundingFrustum(matrix);
            RefreshRegions();
        }
        instances.Clear();
        instances.AddRange(statics);
        world.CopyObjects(query, objects);
        VisibleObjects = 0;
        foreach (var box in objects)
        {
            Vector3 position = box.Position.RelativeTo(origin);
            var extent = new Vector3(0.8661f);
            if (!frustum!.Intersects(new BoundingBox(position - extent, position + extent))) continue;
            instances.Add(new RenderBox(Matrix.CreateFromQuaternion(box.Orientation) * Matrix.CreateTranslation(position),
                ToColor(box.Color)));
            VisibleObjects++;
        }
        preparedTick = world.Tick;
    }

    private void RefreshRegions()
    {
        var corners = frustum!.GetCorners();
        Vector3 min = corners[0];
        Vector3 max = corners[0];
        foreach (var corner in corners)
        {
            min = Vector3.Min(min, corner);
            max = Vector3.Max(max, corner);
        }
        // Include neighboring cells whose objects can straddle the edge of the frustum.
        var lower = new WorldPosition(origin.OriginX + min.X - 1, min.Y, origin.OriginZ + min.Z - 1).Region;
        var upper = new WorldPosition(origin.OriginX + max.X + 1, max.Y, origin.OriginZ + max.Z + 1).Region;
        query.Clear();
        for (long z = lower.Z; z <= upper.Z; z++)
        for (long x = lower.X; x <= upper.X; x++)
            query.Add(new RegionId((int)x, (int)z));
        stream.SetRegions(catalog.Query(lower, upper).Where(RegionVisible));

        statics.Clear();
        foreach (var region in stream.Loaded.Values)
        {
            Vector3 offset = new WorldPosition(region.Id.OriginX, 0, region.Id.OriginZ).RelativeTo(origin);
            AddStatic(offset + new Vector3(RegionId.Size / 2f, -0.5f, RegionId.Size / 2f),
                new Vector3(RegionId.Size, 1, RegionId.Size), region.FloorColor);
            foreach (var box in region.StaticBoxes) AddStatic(offset + box.Position, box.Size, box.Color);
        }
    }

    private bool RegionVisible(RegionId id)
    {
        Vector3 originPoint = new WorldPosition(id.OriginX, 0, id.OriginZ).RelativeTo(origin);
        return frustum!.Intersects(new BoundingBox(originPoint + new Vector3(0, -1, 0),
            originPoint + new Vector3(RegionId.Size, RegionId.Size, RegionId.Size)));
    }

    private void AddStatic(Vector3 position, Vector3 size, uint color)
    {
        if (frustum!.Intersects(new BoundingBox(position - size / 2, position + size / 2)))
            statics.Add(new RenderBox(Matrix.CreateScale(size) * Matrix.CreateTranslation(position), ToColor(color)));
    }

    private static Color ToColor(uint value) => new((byte)(value >> 16), (byte)(value >> 8), (byte)value);
}
