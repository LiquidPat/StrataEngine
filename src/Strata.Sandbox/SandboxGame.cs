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
    private KeyboardState previousKeyboard;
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
        Completed = recorder is null && !options.VerifyRenderer;
        simulate = seconds => scene.Step(seconds, recorder is not null);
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

    private void HandleInput()
    {
        var keyboard = Keyboard.GetState();
        var mouse = Mouse.GetState();
        bool Pressed(Keys key) => keyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
        if (Pressed(Keys.Escape))
            Exit();
        if (Pressed(Keys.Space))
            paused = !paused;
        if (paused && Pressed(Keys.N))
            clock.StepOnce(simulate);
        if (Pressed(Keys.R))
            scene.Reset();
        if (Pressed(Keys.OemPlus) || Pressed(Keys.Add))
            zoom *= 1.15f;
        if (Pressed(Keys.OemMinus) || Pressed(Keys.Subtract))
            zoom /= 1.15f;
        zoom *= MathF.Pow(1.15f, (mouse.ScrollWheelValue - previousWheel) / 120f);
        zoom = Math.Clamp(zoom, PixelRenderer.MinimumZoom, PixelRenderer.MaximumZoom);
        previousKeyboard = keyboard;
        previousWheel = mouse.ScrollWheelValue;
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
            renderer?.Dispose();
            renderer = null;
            scene.Dispose();
        }
        base.Dispose(disposing);
    }
}
