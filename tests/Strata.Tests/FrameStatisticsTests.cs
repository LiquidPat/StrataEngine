using Strata.Core;
using Xunit;

namespace Strata.Tests;

public sealed class FrameStatisticsTests
{
    [Fact]
    public void SummaryReflectsSlowFramesAndUsesTotalElapsedTimeForFps()
    {
        var statistics = FrameStatistics.Calculate(Enumerable.Repeat(10d, 95).Concat(Enumerable.Repeat(50d, 4)).Append(100d));
        Assert.Equal(80, statistics.Fps, 10);
        Assert.Equal(10, statistics.P50Ms);
        Assert.Equal(10, statistics.P95Ms);
        Assert.Equal(50, statistics.P99Ms);
        Assert.Equal(100, statistics.WorstMs);
    }
}
