using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Strata.Core;
using Strata.Rendering;

namespace Strata.Sandbox;

internal sealed class SandboxGame : Game
{
    private const int InitialWidth = 960;
    private const int InitialHeight = 540;
    private readonly GraphicsDeviceManager graphics;
    private readonly SandboxOptions options;
    private readonly DropScene scene;
    private FixedStepClock clock = new();
    private readonly BoxSnapshot[] snapshots;
    private readonly BenchmarkRecorder? recorder;
    private readonly Action<float> simulate;
    private PixelRenderer? renderer;
    private readonly HashSet<Keys> heldKeys = [];
    private readonly Queue<Keys> pendingKeys = [];
    private int previousWheel;
    private float zoom = 1f;
    private bool paused;
    private long previousUpdate;
    private long warmupStart;
    private long measurementStart;
    private long titleUpdate;
    private int resetsAtStart;
    private double updateMs;
    private double simulationMs;
    private double drawMs;
    private int steps;
    private int boxCount;
    private int awake;
    private bool drewFrame;
    private int verificationStage;
    private int controlStage;
    private long controlStageStart;
    private long controlTick;
    private float controlZoom;
    private float initialMinY;

    public bool Completed { get; private set; }

    public SandboxGame(SandboxOptions options)
    {
        this.options = options;
        graphics = new GraphicsDeviceManager(this)
        {
            GraphicsProfile = GraphicsProfile.HiDef,
            PreferredBackBufferWidth = InitialWidth,
            PreferredBackBufferHeight = InitialHeight,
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
        Window.Title = "Strata Engine v0.1 | WindowsDX12";
        scene = new DropScene(options.Bodies);
        snapshots = new BoxSnapshot[options.Bodies];
        if (options.BenchmarkDirectory is not null)
            recorder = new BenchmarkRecorder(options);
        Completed = recorder is null && !options.VerifyRenderer && !options.VerifyControls;
        simulate = seconds => scene.Step(seconds, recorder is not null);
        if (Completed)
        {
            Window.KeyDown += OnKeyDown;
            Window.KeyUp += OnKeyUp;
            Deactivated += ClearHeldInput;
        }
    }

    protected override void LoadContent()
    {
        // Read actual handles from the native graphics device before loading the effect.
        var handles = GraphicsDevice.GetNativeHandles();
        Console.WriteLine($"Backend={handles.Backend}; adapter={GraphicsDevice.Adapter.Description}; " +
                          $"vendor=0x{GraphicsDevice.Adapter.VendorId:X4}; adapterId=0x{GraphicsDevice.Adapter.DeviceId:X4}; " +
                          $"device={handles.LogicalDevice != 0}; physicalDevice={handles.PhysicalDevice != 0}; queue={handles.Queue != 0}; " +
                          $"OS={Environment.OSVersion}; runtime={Environment.Version}");
        PixelRenderer.RequireDirectX12(GraphicsDevice);
        renderer = new PixelRenderer(GraphicsDevice, Content.Load<Effect>("PixelScene"));
        previousWheel = Mouse.GetState().ScrollWheelValue;
        Console.WriteLine("PixelScene HLSL effect loaded (WindowsDX12, SM6).");
    }

    protected override void Update(GameTime gameTime)
    {
        long now = Stopwatch.GetTimestamp();
        var elapsed = previousUpdate == 0 ? TimeSpan.Zero : Stopwatch.GetElapsedTime(previousUpdate, now);
        bool hadDraw = drewFrame;
        drewFrame = false;
        previousUpdate = now;

        if (options.VerifyRenderer)
        {
            if (verificationStage == 1)
            {
                graphics.PreferredBackBufferWidth = 720;
                graphics.PreferredBackBufferHeight = 405;
                graphics.ApplyChanges();
                verificationStage = 2;
            }
            return;
        }

        if (recorder is not null)
        {
            if (!AdvanceBenchmark(ref now, ref elapsed, hadDraw))
                return;
        }
        else
        {
            bool wasPaused = paused;
            if (options.VerifyControls)
                PrepareControlProbe();
            HandleInput();
            if (wasPaused)
                elapsed = TimeSpan.Zero;
        }

        long simulationStart = Stopwatch.GetTimestamp();
        if (!paused)
            steps = clock.Advance(elapsed, simulate);
        else
            steps = 0;
        simulationMs = Stopwatch.GetElapsedTime(simulationStart).TotalMilliseconds;
        boxCount = scene.Physics.CopySnapshots(snapshots);
        awake = 0;
        for (int i = 0; i < boxCount; i++)
            if (snapshots[i].Awake)
                awake++;

        if (options.VerifyControls)
            CheckControlProbe(now);

        if (recorder is null && (titleUpdate == 0 || Stopwatch.GetElapsedTime(titleUpdate, now).TotalSeconds >= 0.5))
        {
            Window.Title = $"Strata DX12 | {awake}/{boxCount} awake | tick {clock.CompletedSteps} | " +
                           $"debt {clock.PendingSeconds * 1000:F1} ms | {(paused ? "paused" : "running")} | zoom {zoom:F2}";
            titleUpdate = now;
        }
        updateMs = Stopwatch.GetElapsedTime(now).TotalMilliseconds;
        base.Update(gameTime);
    }

    private bool AdvanceBenchmark(ref long now, ref TimeSpan elapsed, bool hadDraw)
    {
        var parameters = GraphicsDevice.PresentationParameters;
        if (parameters.BackBufferWidth != InitialWidth || parameters.BackBufferHeight != InitialHeight || parameters.IsFullScreen
            || parameters.PresentationInterval != PresentInterval.Immediate)
            throw new InvalidOperationException("Benchmark requires a 960x540 window and Immediate presentation.");
        if (warmupStart == 0)
            warmupStart = now;
        if (measurementStart == 0)
        {
            if (Stopwatch.GetElapsedTime(warmupStart, now).TotalSeconds >= options.WarmupSeconds)
            {
                // Start every measured run at the same tick, independent of warmup scheduling.
                scene.Reset();
                clock = new FixedStepClock();
                resetsAtStart = scene.ResetCount;
                Console.WriteLine("Benchmark measurement started.");
                recorder!.Start();
                now = Stopwatch.GetTimestamp();
                measurementStart = now;
                previousUpdate = now;
                elapsed = TimeSpan.Zero;
            }
            return true;
        }
        if (!hadDraw)
            throw new InvalidOperationException("A benchmark update did not produce a draw.");
        recorder!.Add(new FrameSample(elapsed.TotalMilliseconds, updateMs, simulationMs, drawMs, steps,
            clock.CompletedSteps, clock.PendingSeconds * 1000,
            clock.OverloadedUpdates, boxCount, awake, scene.Physics.StaticBodyCount,
            scene.Physics.ShapeCount, scene.ResetCount - resetsAtStart));
        if (Stopwatch.GetElapsedTime(measurementStart, now).TotalSeconds < options.DurationSeconds)
            return true;
        recorder.WriteReport(renderer!, parameters.BackBufferWidth, parameters.BackBufferHeight, parameters.PresentationInterval.ToString());
        Completed = true;
        SuppressDraw();
        Exit();
        return false;
    }

    private void OnKeyDown(object? sender, InputKeyEventArgs args)
    {
        // Native MonoGame drains both key events before Update. Keep short taps
        // and ignore operating-system key repeats until the matching KeyUp.
        if (heldKeys.Add(args.Key))
            pendingKeys.Enqueue(args.Key);
    }

    private void OnKeyUp(object? sender, InputKeyEventArgs args) => heldKeys.Remove(args.Key);

    private void ClearHeldInput(object? sender, EventArgs args)
    {
        heldKeys.Clear();
        pendingKeys.Clear();
    }

    private void HandleInput()
    {
        var mouse = Mouse.GetState();
        if (!IsActive && !options.VerifyControls)
        {
            previousWheel = mouse.ScrollWheelValue;
            return;
        }

        while (pendingKeys.TryDequeue(out var key))
        {
            switch (key)
            {
                case Keys.Escape: Exit(); break;
                case Keys.Space: paused = !paused; break;
                case Keys.N when paused: clock.StepOnce(simulate); break;
                case Keys.R: scene.Reset(); break;
                case Keys.OemPlus:
                case Keys.Add: zoom *= 1.15f; break;
                case Keys.OemMinus:
                case Keys.Subtract: zoom /= 1.15f; break;
            }
        }

        if (!options.VerifyControls)
            zoom *= MathF.Pow(1.15f, (mouse.ScrollWheelValue - previousWheel) / 120f);
        zoom = Math.Clamp(zoom, PixelRenderer.MinimumZoom, PixelRenderer.MaximumZoom);
        previousWheel = mouse.ScrollWheelValue;
    }

    private void PrepareControlProbe()
    {
        // Feed the same buffered handlers as NativeGameWindow, with down and up
        // deliberately arriving before Update. No operating-system input required.
        void Tap(Keys key)
        {
            var args = new InputKeyEventArgs(key);
            OnKeyDown(this, args);
            OnKeyDown(this, args); // Held-key repeat must not produce another action.
            OnKeyUp(this, args);
        }

        switch (controlStage)
        {
            case 0:
                controlTick = clock.CompletedSteps;
                Tap(Keys.Space);
                break;
            case 2: Tap(Keys.N); break;
            case 3: Tap(Keys.R); break;
            case 4:
                controlZoom = zoom;
                Tap(Keys.Add);
                break;
            case 5: Tap(Keys.Subtract); break;
            case 6: Tap(Keys.Space); break;
        }
    }

    private void CheckControlProbe(long now)
    {
        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException($"Control probe: {message}");
        }

        switch (controlStage)
        {
            case 0:
                Require(paused && clock.CompletedSteps == controlTick, "pause did not stop simulation.");
                controlStageStart = now;
                controlStage = 1;
                break;
            case 1:
                Require(paused && clock.CompletedSteps == controlTick, "ticks advanced during pause.");
                if (Stopwatch.GetElapsedTime(controlStageStart, now).TotalMilliseconds >= 350)
                {
                    Console.WriteLine($"PASS: pause held tick {controlTick} for 350 ms.");
                    controlStage = 2;
                }
                break;
            case 2:
                Require(paused && clock.CompletedSteps == controlTick + 1, "single step did not advance exactly once.");
                controlTick = clock.CompletedSteps;
                Console.WriteLine($"PASS: short N tap with repeated keydown advanced to tick {controlTick}.");
                controlStage = 3;
                break;
            case 3:
                Require(paused && clock.CompletedSteps == controlTick && scene.ResetCount == 1 && awake == boxCount,
                    "reset did not recreate the paused scene.");
                initialMinY = snapshots.Take(boxCount).Min(box => box.Position.Y);
                Require(initialMinY >= 2f, "reset did not restore airborne boxes.");
                Console.WriteLine($"PASS: reset restored {boxCount} awake boxes at height >= {initialMinY:F2}.");
                controlStage = 4;
                break;
            case 4:
                Require(Math.Abs(zoom - Math.Clamp(controlZoom * 1.15f, PixelRenderer.MinimumZoom, PixelRenderer.MaximumZoom)) < 0.0001f,
                    "zoom-in input not applied.");
                controlStage = 5;
                break;
            case 5:
                Require(Math.Abs(zoom - controlZoom) < 0.0001f, "zoom-out did not restore the zoom.");
                Console.WriteLine("PASS: zoom-in and zoom-out through buffered input.");
                controlStage = 6;
                break;
            case 6:
                Require(!paused && clock.CompletedSteps == controlTick, "resume consumed paused time.");
                controlStageStart = now;
                controlStage = 7;
                break;
            case 7:
                Require(Stopwatch.GetElapsedTime(controlStageStart, now).TotalSeconds < 20, "boxes did not settle.");
                if (clock.CompletedSteps > controlTick && awake == 0)
                {
                    float minimumY = snapshots.Take(boxCount).Min(box => box.Position.Y);
                    Require(boxCount == options.Bodies && minimumY < initialMinY && Math.Abs(minimumY - 0.5f) <= 0.05f,
                        "resting boxes did not reach the floor.");
                    Console.WriteLine($"PASS: resumed simulation, {boxCount} boxes settled on floor (minimum Y={minimumY:F3}, tick {clock.CompletedSteps}).");
                    Completed = true;
                    Exit();
                }
                break;
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        if (options.VerifyRenderer)
        {
            var pp = GraphicsDevice.PresentationParameters;
            int expectedWidth = verificationStage == 0 ? InitialWidth : 720;
            int expectedHeight = verificationStage == 0 ? InitialHeight : 405;
            if (pp.BackBufferWidth != expectedWidth || pp.BackBufferHeight != expectedHeight)
                throw new InvalidOperationException($"Expected {expectedWidth}x{expectedHeight}, got {pp.BackBufferWidth}x{pp.BackBufferHeight}.");
            renderer!.VerifyRenderPath();
            Console.WriteLine($"PASS: HLSL palette, 3D depth, render target and point-scaled backbuffer at {pp.BackBufferWidth}x{pp.BackBufferHeight}.");
            if (verificationStage == 2)
            {
                Completed = true;
                Exit();
            }
            else
            {
                verificationStage = 1;
            }
            return;
        }
        long start = Stopwatch.GetTimestamp();
        renderer!.Render(snapshots.AsSpan(0, boxCount), DropScene.FloorSize, zoom);
        drawMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        drewFrame = true;
        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Window.KeyDown -= OnKeyDown;
            Window.KeyUp -= OnKeyUp;
            Deactivated -= ClearHeldInput;
            renderer?.Dispose();
            renderer = null;
            scene.Dispose();
        }
        base.Dispose(disposing);
    }
}
