using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Strata.Core;
using Strata.Rendering;
using Strata.World;

namespace Strata.Sandbox;

internal sealed class WorldGame : Game
{
    private const int Width = 960;
    private const int Height = 540;
    private readonly GraphicsDeviceManager graphics;
    private readonly SandboxOptions options;
    private readonly WorldCatalog catalog;
    private readonly WorldScript script;
    private readonly PixelCamera camera = new();
    private readonly BenchmarkRecorder? recorder;
    private readonly Action<float> simulate;
    private readonly HashSet<Keys> heldKeys = new();
    private readonly Queue<Keys> pendingKeys = new();
    private WorldSimulation world;
    private WorldView view;
    private FixedStepClock clock = new();
    private PixelRenderer? renderer;
    private RegionId origin;
    private bool paused;
    private bool drewFrame;
    private int previousWheel;
    private long previousUpdate;
    private long warmupStart;
    private long measurementStart;
    private long titleUpdate;
    private int steps;
    private double updateMs, simulationMs, drawMs, viewMs, focusMs;
    private WorldStatistics statistics;
    public bool Completed { get; private set; }

    public WorldGame(SandboxOptions options)
    {
        this.options = options;
        catalog = new WorldCatalog(options.WorldDirectory!);
        script = new WorldScript(catalog);
        world = new WorldSimulation(catalog, script.Start);
        view = new WorldView(catalog);
        camera.SetZoom(0.4f);
        CenterCamera(script.Start);
        graphics = new GraphicsDeviceManager(this)
        {
            GraphicsProfile = GraphicsProfile.HiDef,
            PreferredBackBufferWidth = Width,
            PreferredBackBufferHeight = Height,
            PreferredBackBufferFormat = SurfaceFormat.Color,
            PreferredDepthStencilFormat = DepthFormat.None,
            PreferMultiSampling = false,
            SynchronizeWithVerticalRetrace = options.BenchmarkDirectory is null
        };
        IsFixedTimeStep = false;
        InactiveSleepTime = TimeSpan.Zero;
        IsMouseVisible = true;
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = options.BenchmarkDirectory is null;
        Window.Title = "Strata Engine v0.3 | World";
        if (options.BenchmarkDirectory is not null)
            recorder = new BenchmarkRecorder(options with { Bodies = world.ObjectCount });
        Completed = recorder is null && options.WorldCaptureDirectory is null;
        simulate = seconds =>
        {
            if (recorder is null) world.Step(seconds);
            else focusMs += script.Step(world);
        };
        if (Completed)
        {
            Window.KeyDown += OnKeyDown;
            Window.KeyUp += OnKeyUp;
            Deactivated += ClearInput;
        }
    }

    protected override void LoadContent()
    {
        var handles = GraphicsDevice.GetNativeHandles();
        Console.WriteLine($"Backend={handles.Backend}; adapter={GraphicsDevice.Adapter.Description}; " +
            $"device={handles.LogicalDevice != 0}; physicalDevice={handles.PhysicalDevice != 0}; queue={handles.Queue != 0}; OS={Environment.OSVersion}; runtime={Environment.Version}");
        renderer = new PixelRenderer(GraphicsDevice, Content.Load<Effect>("PixelScene"));
        previousWheel = Mouse.GetState().ScrollWheelValue;
        Console.WriteLine($"PixelScene HLSL loaded (WindowsDX12, SM6). World: {catalog.Regions.Count} authored regions, {world.ObjectCount} objects.");
    }

    protected override void Update(GameTime gameTime)
    {
        if (options.WorldCaptureDirectory is not null) return;
        long now = Stopwatch.GetTimestamp();
        var elapsed = previousUpdate == 0 ? TimeSpan.Zero : Stopwatch.GetElapsedTime(previousUpdate, now);
        previousUpdate = now;
        bool hadDraw = drewFrame;
        drewFrame = false;
        if (recorder is not null)
        {
            if (!AdvanceBenchmark(ref now, ref elapsed, hadDraw)) return;
        }
        else
        {
            bool wasPaused = paused;
            long priorTick = clock.CompletedSteps;
            HandleInput(elapsed);
            if (wasPaused || clock.CompletedSteps < priorTick) elapsed = TimeSpan.Zero;
        }

        focusMs = 0;
        long start = Stopwatch.GetTimestamp();
        steps = paused ? 0 : clock.Advance(elapsed, simulate);
        simulationMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        statistics = world.GetStatistics();
        if (recorder is not null) UpdateScriptedCamera();
        start = Stopwatch.GetTimestamp();
        view.Prepare(world, camera, origin);
        viewMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        if (recorder is null && (titleUpdate == 0 || Stopwatch.GetElapsedTime(titleUpdate, now).TotalSeconds >= 0.5))
        {
            Window.Title = $"Strata v0.3 | view {origin} focus {world.Focus} | tick {world.Tick} | " +
                $"active {statistics.Active} reduced {statistics.Reduced} sleep {statistics.Sleeping} | visible {view.VisibleObjects} | zoom {camera.Zoom:F3}";
            titleUpdate = now;
        }
        updateMs = Stopwatch.GetElapsedTime(now).TotalMilliseconds;
        base.Update(gameTime);
    }

    private bool AdvanceBenchmark(ref long now, ref TimeSpan elapsed, bool hadDraw)
    {
        var pp = GraphicsDevice.PresentationParameters;
        if (pp.BackBufferWidth != Width || pp.BackBufferHeight != Height || pp.IsFullScreen || pp.PresentationInterval != PresentInterval.Immediate)
            throw new InvalidOperationException("World benchmark requires 960x540 windowed Immediate presentation.");
        if (warmupStart == 0) warmupStart = now;
        if (measurementStart == 0)
        {
            if (Stopwatch.GetElapsedTime(warmupStart, now).TotalSeconds >= options.WarmupSeconds)
            {
                ResetWorld();
                recorder!.Start();
                now = Stopwatch.GetTimestamp();
                measurementStart = previousUpdate = now;
                elapsed = TimeSpan.Zero;
                Console.WriteLine("World benchmark measurement started.");
            }
            return true;
        }
        if (!hadDraw) throw new InvalidOperationException("A benchmark update did not produce a draw.");
        recorder!.Add(new FrameSample(elapsed.TotalMilliseconds, updateMs, simulationMs, drawMs, steps,
            clock.CompletedSteps, clock.PendingSeconds * 1000, clock.OverloadedUpdates, statistics.Objects,
            statistics.Active + statistics.Reduced, statistics.StaticBodies, statistics.Shapes, 0, camera.Zoom, camera.Yaw, camera.Pitch,
            new WorldFrameSample(statistics, view.LoadedRegions.Count, view.VisibleObjects, view.Loads, view.Unloads,
                viewMs, focusMs, world.Focus, origin), IsActive));
        if (Stopwatch.GetElapsedTime(measurementStart, now).TotalSeconds < options.DurationSeconds) return true;
        recorder.WriteReport(renderer!, pp.BackBufferWidth, pp.BackBufferHeight, pp.PresentationInterval.ToString());
        Completed = true;
        SuppressDraw();
        Exit();
        return false;
    }

    private void UpdateScriptedCamera()
    {
        RegionId target = script.CameraRegion(world.Tick);
        if (target != origin) CenterCamera(target);
        float phase = world.Tick % 900 / 900f;
        float triangle = 1 - Math.Abs(phase * 2 - 1);
        camera.SetZoom(camera.Settings.MinimumZoom * MathF.Pow(camera.Settings.MaximumZoom / camera.Settings.MinimumZoom, triangle));
        camera.SetRotationEnabled(true);
        camera.SetTiltEnabled(true);
        camera.SetOrbit(360 * phase, MathHelper.Lerp(camera.Settings.MinimumPitch, camera.Settings.MaximumPitch, triangle));
    }

    private void CenterCamera(RegionId region)
    {
        origin = region;
        camera.SetTarget(new Vector3(RegionId.Size / 2f, 1.8f, RegionId.Size / 2f));
    }

    private void ResetWorld()
    {
        var replacement = new WorldSimulation(catalog, script.Start);
        world.Dispose();
        world = replacement;
        view = new WorldView(catalog);
        clock = new FixedStepClock();
        camera.Reset();
        camera.SetZoom(0.4f);
        CenterCamera(script.Start);
    }

    private void OnKeyDown(object? sender, InputKeyEventArgs args)
    {
        if (heldKeys.Add(args.Key)) pendingKeys.Enqueue(args.Key);
    }
    private void OnKeyUp(object? sender, InputKeyEventArgs args) => heldKeys.Remove(args.Key);
    private void ClearInput(object? sender, EventArgs args) { heldKeys.Clear(); pendingKeys.Clear(); }

    private void HandleInput(TimeSpan elapsed)
    {
        int wheel = Mouse.GetState().ScrollWheelValue;
        if (!IsActive && options.WorldCaptureDirectory is null) { previousWheel = wheel; return; }
        while (pendingKeys.TryDequeue(out var key))
        {
            switch (key)
            {
                case Keys.Escape: Exit(); break;
                case Keys.Space: paused = !paused; break;
                case Keys.N when paused: clock.StepOnce(simulate); break;
                case Keys.R: ResetWorld(); break;
                case Keys.Tab:
                    int index = Array.IndexOf(script.Route.ToArray(), origin);
                    RegionId next = script.Route[(index + 1) % script.Route.Count];
                    world.SetFocus(next);
                    CenterCamera(next);
                    view.Invalidate();
                    break;
                case Keys.F: world.SetFocus(origin); view.Invalidate(); break;
                case Keys.Home: camera.Reset(); camera.SetZoom(0.4f); CenterCamera(world.Focus); break;
                case Keys.Q: camera.SetRotationEnabled(!camera.RotationEnabled); break;
                case Keys.E: camera.SetTiltEnabled(!camera.TiltEnabled); break;
                case Keys.Left: camera.SetOrbit(camera.Yaw - 10, camera.Pitch); break;
                case Keys.Right: camera.SetOrbit(camera.Yaw + 10, camera.Pitch); break;
                case Keys.Up: camera.SetOrbit(camera.Yaw, camera.Pitch + 5); break;
                case Keys.Down: camera.SetOrbit(camera.Yaw, camera.Pitch - 5); break;
                case Keys.OemPlus: case Keys.Add: camera.SetZoom(camera.Zoom * 1.15f); break;
                case Keys.OemMinus: case Keys.Subtract: camera.SetZoom(camera.Zoom / 1.15f); break;
                case Keys.A: Pan(-8, 0); break;
                case Keys.D: Pan(8, 0); break;
                case Keys.W: Pan(0, 8); break;
                case Keys.S: Pan(0, -8); break;
            }
        }
        if (options.WorldCaptureDirectory is null)
        {
            float wheelSteps = Math.Clamp(((long)wheel - previousWheel) / 120f, -100, 100);
            camera.SetZoom(camera.Zoom * MathF.Pow(1.15f, wheelSteps));
        }
        previousWheel = wheel;
        float seconds = (float)Math.Min(elapsed.TotalSeconds, 0.1);
        int Axis(Keys positive, Keys negative) => (heldKeys.Contains(positive) ? 1 : 0) - (heldKeys.Contains(negative) ? 1 : 0);
        int right = Axis(Keys.D, Keys.A), forward = Axis(Keys.W, Keys.S);
        if (right != 0 || forward != 0) Pan(right * 160 * seconds, forward * 160 * seconds);
        int yaw = Axis(Keys.Right, Keys.Left), pitch = Axis(Keys.Up, Keys.Down);
        if (yaw != 0 || pitch != 0) camera.SetOrbit(camera.Yaw + yaw * 90 * seconds, camera.Pitch + pitch * 60 * seconds);
    }

    private void Pan(float right, float forward)
    {
        float yaw = MathHelper.ToRadians(camera.Yaw);
        Vector3 movement = new Vector3(MathF.Cos(yaw) * right - MathF.Sin(yaw) * forward, 0,
            -MathF.Sin(yaw) * right - MathF.Cos(yaw) * forward) * camera.WorldUnitsPerPixel;
        Vector3 target = camera.Target + movement;
        var global = new WorldPosition(origin.OriginX + target.X, target.Y, origin.OriginZ + target.Z);
        origin = global.Region;
        camera.SetTarget(global.RelativeTo(origin));
    }

    protected override void Draw(GameTime gameTime)
    {
        if (options.WorldCaptureDirectory is not null)
        {
            VerifyWorldControls();
            WorldProbe.Run(renderer!, catalog, options.WorldCaptureDirectory);
            Completed = true;
            Exit();
            return;
        }
        long start = Stopwatch.GetTimestamp();
        renderer!.Render(view.Instances, view.ViewProjection);
        drawMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        drewFrame = true;
        base.Draw(gameTime);
    }

    private void VerifyWorldControls()
    {
        void Tap(Keys key)
        {
            var args = new InputKeyEventArgs(key);
            OnKeyDown(this, args);
            OnKeyDown(this, args);
            OnKeyUp(this, args);
            HandleInput(TimeSpan.Zero);
        }
        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException($"World controls: {message}");
        }
        RegionId initial = world.Focus;
        Tap(Keys.Tab);
        Require(world.Focus != initial && world.Focus == origin && world.Focus == script.Route[1], "Tab did not visit exactly one authored region.");
        RegionId beforePan = origin;
        camera.SetTarget(new Vector3(31.99f, 1.8f, 16));
        Tap(Keys.D);
        Require(origin != beforePan && world.Focus == beforePan, "Camera pan changed simulation focus or failed to cross the edge.");
        Tap(Keys.F);
        Require(world.Focus == origin, "Focus did not move to the camera region.");
        Tap(Keys.Q);
        Tap(Keys.E);
        Tap(Keys.Right);
        Tap(Keys.Up);
        Require(camera.RotationEnabled && camera.TiltEnabled && camera.Yaw != PixelCamera.DefaultYaw && camera.Pitch != PixelCamera.DefaultPitch,
            "Camera orbit controls did not apply.");
        Tap(Keys.Home);
        Require(origin == world.Focus && !camera.RotationEnabled && !camera.TiltEnabled && camera.Zoom == 0.4f, "Home did not reset the view.");
        Tap(Keys.Space);
        Tap(Keys.N);
        Require(paused && world.Tick == 1 && clock.CompletedSteps == 1, "Paused single step did not advance exactly once.");
        Tap(Keys.Space);
        Require(!paused, "Resume failed.");
        Tap(Keys.R);
        Require(world.Tick == 0 && clock.CompletedSteps == 0 && world.ObjectCount == catalog.Objects.Count, "World reset failed.");
        Console.WriteLine("PASS: buffered world controls, independent camera/focus, region navigation, orbit, pause/step and reset.");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Window.KeyDown -= OnKeyDown;
            Window.KeyUp -= OnKeyUp;
            Deactivated -= ClearInput;
            renderer?.Dispose();
            world.Dispose();
        }
        base.Dispose(disposing);
    }
}
