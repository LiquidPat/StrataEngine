using System.Numerics;
using System.Diagnostics;
using Strata.World;

namespace Strata.Sandbox;

/// <summary>Repeatable gameplay relevance changes and events, plus a separate diagnostic camera route.</summary>
internal sealed class WorldScript
{
    private readonly RegionId[] route;
    private readonly int[] eventObjects;
    public IReadOnlyList<RegionId> Route => route;
    public RegionId Start => route[0];

    public WorldScript(WorldCatalog catalog)
    {
        route = catalog.Regions.OrderBy(id => id == new RegionId(0, 0) ? 0 : 1)
            .ThenBy(id => id.X).ThenBy(id => id.Z).ToArray();
        eventObjects = catalog.Objects.Select(item => item.Id).Where(id => id % 5 == 0).ToArray();
    }

    public double Step(WorldSimulation world)
    {
        long tick = world.Tick;
        double focusMs = 0;
        if (tick % 300 == 0)
        {
            long start = Stopwatch.GetTimestamp();
            world.SetFocus(route[(int)((tick / 300) % route.Length)]);
            focusMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        }
        if (tick % 180 == 0)
            foreach (int id in eventObjects)
                world.SetLinearVelocity(id, new Vector3(0, 5, 0));
        world.Step(1f / WorldSimulation.TickRate);
        return focusMs;
    }

    public RegionId CameraRegion(long tick)
    {
        long interval = Math.Max(0, tick - 1) / 300;
        long half = Math.Max(0, tick - 1) / 150 % 2;
        return route[(int)((interval + half) % route.Length)];
    }
}
