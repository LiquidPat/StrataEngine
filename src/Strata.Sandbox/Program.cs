namespace Strata.Sandbox;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args is ["--help"])
        {
            Console.WriteLine("Strata Sandbox [--bodies 1..100] [--benchmark <directory> --warmup <seconds> --seconds <seconds> --camera fixed|sweep]\n" +
                              "Strata Sandbox --world [default|<world directory>] [--benchmark <directory> --warmup <seconds> --seconds <seconds>]\n" +
                              "Strata Sandbox --vehicles [<count> --benchmark <directory> --warmup <seconds> --seconds <seconds>]\n" +
                              "Strata Sandbox --style-study\nStrata Sandbox --verify-style <directory>\nStrata Sandbox --style-budget <directory>\n" +
                              "Strata Sandbox --verify-renderer\nStrata Sandbox --verify-camera <directory>\nStrata Sandbox --verify-controls\nStrata Sandbox --verify-world <directory>\nStrata Sandbox --verify-vehicles <directory>\nStrata Sandbox --vehicle-check <directory>\nStrata Sandbox --physics-baseline <directory>\nStrata Sandbox --world-baseline <directory>\nStrata Sandbox --vehicle-baseline <directory>");
            return 0;
        }
        try
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
                throw new PlatformNotSupportedException("Strata requires Windows 11 with a DirectX 12-capable GPU.");
            if (args is ["--style-study"] or ["--verify-style", _] or ["--style-budget", _])
            {
#if DEBUG
                if (args[0] == "--style-budget") throw new InvalidOperationException("Use a Release build for the style budget.");
#endif
                using var study = new StyleStudyGame(args[0] == "--verify-style" ? Path.GetFullPath(args[1]) : null,
                    args[0] == "--style-budget" ? Path.GetFullPath(args[1]) : null);
                study.Run();
                if (!study.Completed) throw new InvalidOperationException("Style study diagnostic did not finish.");
                return 0;
            }
            if (args is ["--physics-baseline", var directory])
            {
                PhysicsBaseline.Run(Path.GetFullPath(directory));
                return 0;
            }
            if (args is ["--world-baseline", var worldDirectory])
            {
                WorldBaseline.Run(Path.GetFullPath(worldDirectory));
                return 0;
            }
            if (args is ["--vehicle-check", var checkDirectory])
            {
                VehicleDiagnostics.Run(Path.GetFullPath(checkDirectory));
                return 0;
            }
            if (args is ["--vehicle-baseline", var vehicleDirectory])
            {
                VehicleBaseline.Run(Path.GetFullPath(vehicleDirectory));
                return 0;
            }
            var options = SandboxOptions.Parse(args);
#if DEBUG
            if (options.BenchmarkDirectory is not null)
                throw new InvalidOperationException("Run the benchmark using a Release build.");
#endif
            if (options.Vehicles)
            {
                using var vehicle = new VehicleGame(options);
                vehicle.Run();
                if (!vehicle.Completed) throw new InvalidOperationException("Requested vehicle diagnostic did not finish.");
                return 0;
            }
            if (options.WorldDirectory is not null)
            {
                using var world = new WorldGame(options);
                world.Run();
                if (!world.Completed) throw new InvalidOperationException("Requested world diagnostic did not finish.");
                return 0;
            }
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
