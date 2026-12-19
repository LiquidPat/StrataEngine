namespace Strata.Sandbox;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args is ["--help"])
        {
            Console.WriteLine("Strata Sandbox [--bodies 1..100] [--benchmark <directory> --warmup <seconds> --seconds <seconds> --camera fixed|sweep]\n" +
                              "Strata Sandbox --verify-renderer\nStrata Sandbox --verify-camera <directory>\nStrata Sandbox --verify-controls\nStrata Sandbox --physics-baseline <directory>");
            return 0;
        }
        try
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
                throw new PlatformNotSupportedException("Strata requires Windows 11 with a DirectX 12-capable GPU.");
            if (args is ["--physics-baseline", var directory])
            {
                PhysicsBaseline.Run(Path.GetFullPath(directory));
                return 0;
            }
            var options = SandboxOptions.Parse(args);
#if DEBUG
            if (options.BenchmarkDirectory is not null)
                throw new InvalidOperationException("Run the benchmark using a Release build.");
#endif
            using var sandbox = new SandboxGame(options);
            sandbox.Run();
            if (!sandbox.Completed)
                throw new InvalidOperationException("Requested diagnostic did not finish.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Strata Sandbox failed: {exception}");
            return 1;
        }
    }
}
