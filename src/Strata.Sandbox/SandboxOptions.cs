namespace Strata.Sandbox;

internal sealed record SandboxOptions(int Bodies, string? BenchmarkDirectory, int WarmupSeconds, int DurationSeconds,
    bool VerifyRenderer, bool VerifyControls)
{
    public static SandboxOptions Parse(string[] args)
    {
        if (args is ["--verify-renderer"])
            return new SandboxOptions(24, null, 10, 60, true, false);
        if (args is ["--verify-controls"])
            return new SandboxOptions(24, null, 10, 60, false, true);

        int? bodies = null;
        string? directory = null;
        int warmup = 10;
        int duration = 60;
        for (int i = 0; i < args.Length; i += 2)
        {
            if (i + 1 >= args.Length)
                throw new ArgumentException($"Missing value for {args[i]}.");
            switch (args[i])
            {
                case "--bodies": bodies = ParseRange(args[i + 1], 1, 100, "Bodies"); break;
                case "--benchmark": directory = Path.GetFullPath(args[i + 1]); break;
                case "--warmup": warmup = ParseRange(args[i + 1], 1, 120, "Warmup seconds"); break;
                case "--seconds": duration = ParseRange(args[i + 1], 1, 600, "Measurement seconds"); break;
                default: throw new ArgumentException($"Unknown argument {args[i]}.");
            }
        }
        if (directory is null && (warmup != 10 || duration != 60))
            throw new ArgumentException("--warmup and --seconds require --benchmark.");
        return new SandboxOptions(bodies ?? (directory is null ? 24 : 100), directory, warmup, duration, false, false);
    }

    private static int ParseRange(string text, int min, int max, string name)
    {
        if (!int.TryParse(text, out int value) || value < min || value > max)
            throw new ArgumentException($"{name} must be between {min} and {max}.");
        return value;
    }
}
