using Strata.Core;
using Xunit;

namespace Strata.Tests;

public sealed class FixedStepClockTests
{
    [Fact]
    public void IrregularFramesAdvanceExactlySixtyTicksPerSecond()
    {
        var clock = new FixedStepClock();
        var stepSizes = new List<float>();
        for (int i = 0; i < 10; i++)
        {
            clock.Advance(TimeSpan.FromMilliseconds(7), stepSizes.Add);
            clock.Advance(TimeSpan.FromMilliseconds(23), stepSizes.Add);
            clock.Advance(TimeSpan.FromMilliseconds(70), stepSizes.Add);
        }

        Assert.Equal(60, clock.CompletedSteps);
        Assert.Equal(60, stepSizes.Count);
        Assert.All(stepSizes, dt => Assert.Equal(1f / 60, dt));
        Assert.Equal(0, clock.PendingSeconds);
        Assert.Equal(0, clock.OverloadedUpdates);
    }

    [Fact]
    public void OverloadIsBoundedAndDebtCanBeRecovered()
    {
        var clock = new FixedStepClock(maxStepsPerUpdate: 4);
        int calls = 0;
        void Simulate(float _) => calls++;
        Assert.Equal(4, clock.Advance(TimeSpan.FromSeconds(1), Simulate));
        Assert.True(clock.PendingSeconds > 0.9);
        Assert.Equal(1, clock.OverloadedUpdates);
        for (int i = 0; i < 14; i++)
            clock.Advance(TimeSpan.Zero, Simulate);
        Assert.Equal(60, calls);
        Assert.Equal(0, clock.PendingSeconds);
    }

    [Fact]
    public void ManualStepDoesNotConsumeAccumulatedWallTime()
    {
        var clock = new FixedStepClock();
        clock.Advance(TimeSpan.FromMilliseconds(10), _ => throw new InvalidOperationException());
        clock.StepOnce(dt => Assert.Equal(1f / 60, dt));
        Assert.Equal(1, clock.CompletedSteps);
        Assert.Equal(0.01, clock.PendingSeconds, 10);
        Assert.Equal(1, clock.Advance(TimeSpan.FromMilliseconds(7), _ => { }));
    }

    [Fact]
    public void InvalidTimeAndTickRateAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new FixedStepClock(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FixedStepClock(maxStepsPerUpdate: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FixedStepClock().Advance(TimeSpan.FromTicks(-1), _ => { }));
    }
}
