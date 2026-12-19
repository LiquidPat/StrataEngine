namespace Strata.Core;

/// <summary>Accumulates elapsed time, retaining simulation debt when a frame is overloaded.</summary>
public sealed class FixedStepClock
{
    // One TimeSpan tick represents TickRate units. A simulation tick consumes
    // TimeSpan.TicksPerSecond units, so 60 ticks consume exactly one second.
    private long pendingUnits;

    public int TickRate { get; }
    public int MaxStepsPerUpdate { get; }
    public float StepSeconds => 1f / TickRate;
    public long CompletedSteps { get; private set; }
    public long OverloadedUpdates { get; private set; }
    public double PendingSeconds => (double)pendingUnits / TickRate / TimeSpan.TicksPerSecond;

    public FixedStepClock(int tickRate = 60, int maxStepsPerUpdate = 8)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tickRate);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxStepsPerUpdate);
        TickRate = tickRate;
        MaxStepsPerUpdate = maxStepsPerUpdate;
    }

    public int Advance(TimeSpan elapsed, Action<float> simulate)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(elapsed, TimeSpan.Zero);
        ArgumentNullException.ThrowIfNull(simulate);
        pendingUnits = checked(pendingUnits + elapsed.Ticks * TickRate);
        int steps = 0;
        while (pendingUnits >= TimeSpan.TicksPerSecond && steps < MaxStepsPerUpdate)
        {
            StepOnce(simulate);
            pendingUnits -= TimeSpan.TicksPerSecond;
            steps++;
        }

        if (pendingUnits >= TimeSpan.TicksPerSecond)
            OverloadedUpdates++;
        return steps;
    }

    /// <summary>Runs a diagnostic single step without accumulating or consuming wall time.</summary>
    public void StepOnce(Action<float> simulate)
    {
        ArgumentNullException.ThrowIfNull(simulate);
        simulate(StepSeconds);
        CompletedSteps++;
    }
}
