using System.Numerics;
using Strata.Physics;

namespace Strata.Sandbox;

internal sealed class DropScene : IDisposable
{
    public static readonly Vector3 FloorSize = new(24, 1, 24);
    public const int ResetIntervalTicks = 300;
    private readonly int boxCount;
    private int stepsSinceReset;
    public BoxSimulation Physics { get; private set; }
    public int ResetCount { get; private set; }

    public DropScene(int boxCount)
    {
        this.boxCount = boxCount;
        Physics = CreateWorld();
    }

    private BoxSimulation CreateWorld()
    {
        var world = new BoxSimulation(FloorSize);
        // Use up to four levels so smaller scenes also demonstrate box-to-box contacts.
        // At 100 bodies the arrangement is 5 x 5 columns with four levels.
        int side = (int)Math.Ceiling(Math.Sqrt(Math.Ceiling(boxCount / 4.0)));
        int columns = side * side;
        float center = (side - 1) / 2f;
        for (int i = 0; i < boxCount; i++)
        {
            int level = i / columns;
            var position = new Vector3((i % side - center) * 1.65f + level * 0.07f,
                2f + level * 1.45f, (i / side % side - center) * 1.65f);
            world.AddBox(position, Quaternion.Identity);
        }
        return world;
    }

    public void Step(float seconds, bool autoReset)
    {
        if (autoReset && stepsSinceReset == ResetIntervalTicks)
            Reset();
        Physics.Step(seconds);
        stepsSinceReset++;
    }

    public void Reset()
    {
        // Recreate the simulation so solver caches, IDs and sleeping states return to the same initial conditions.
        var replacement = CreateWorld();
        Physics.Dispose();
        Physics = replacement;
        stepsSinceReset = 0;
        ResetCount++;
    }

    public void Dispose() => Physics.Dispose();
}
