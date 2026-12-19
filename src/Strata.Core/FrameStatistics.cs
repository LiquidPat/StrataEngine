namespace Strata.Core;

public readonly record struct FrameStatistics(double Fps, double MeanMs, double P50Ms, double P95Ms,
    double P99Ms, double WorstMs)
{
    public static FrameStatistics Calculate(IEnumerable<double> frameTimesMs)
    {
        double[] sorted = frameTimesMs.Order().ToArray();
        if (sorted.Length == 0 || sorted.Any(t => !double.IsFinite(t) || t <= 0))
            throw new ArgumentException("Frame times must contain positive finite samples.", nameof(frameTimesMs));
        double mean = sorted.Average();
        double Percentile(double fraction) => sorted[(int)Math.Ceiling(sorted.Length * fraction) - 1];
        return new FrameStatistics(1000 / mean, mean, Percentile(0.5), Percentile(0.95), Percentile(0.99), sorted[^1]);
    }
}
