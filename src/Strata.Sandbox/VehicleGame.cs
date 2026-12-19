using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Strata.Core;
using Strata.Rendering;
using Strata.Vehicles;

namespace Strata.Sandbox;

internal sealed class VehicleGame : Game
{
    private const int Width = 960;
    private const int Height = 540;
    private readonly GraphicsDeviceManager graphics;
    private readonly SandboxOptions options;
    private readonly PixelCamera camera = new();
    private readonly BenchmarkRecorder? recorder;
    private readonly HashSet<Keys> heldKeys = new();
    private readonly Queue<Keys> pendingKeys = new();
    private VehicleTrack track;
    private VehicleView? view;
    private PixelRenderer? renderer;
    private FixedStepClock clock = new();
    private bool paused, drewFrame;
    private int previousWheel, steps;
    private long previousUpdate, warmupStart, measurementStart, titleUpdate;
    private double updateMs, simulationMs, drawMs;
    private VehicleTrackSample statistics;
    private VehicleInput control;
    public bool Completed { get; private set; }

    public VehicleGame(SandboxOptions options)
    {
        this.options = options;
        bool benchmark = options.BenchmarkDirectory is not null;
        track = new VehicleTrack(benchmark ? options.Bodies : 1, benchmark);
        graphics = new GraphicsDeviceManager(this)
        {
            GraphicsProfile = GraphicsProfile.HiDef,
            PreferredBackBufferWidth = Width, PreferredBackBufferHeight = Height,
            PreferredBackBufferFormat = SurfaceFormat.Color, PreferredDepthStencilFormat = DepthFormat.None,
            PreferMultiSampling = false, SynchronizeWithVerticalRetrace = !benchmark
        };
        IsFixedTimeStep = false;
        InactiveSleepTime = TimeSpan.Zero;
        IsMouseVisible = true;
        Content.RootDirectory = "Content";
        Window.AllowUserResizing = !benchmark;
        Window.Title = "Strata Engine v0.4 | Vehicles";
        camera.SetZoom(benchmark ? 0.125f : 1.35f);
        if (benchmark) recorder = new BenchmarkRecorder(options);
        Completed = !benchmark && options.VehicleCaptureDirectory is null;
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
        Console.WriteLine($"Backend={handles.Backend}; adapter={GraphicsDevice.Adapter.Description}; device={handles.LogicalDevice != 0}; " +
            $"physicalDevice={handles.PhysicalDevice != 0}; queue={handles.Queue != 0}; OS={Environment.OSVersion}; runtime={Environment.Version}");
        renderer = new PixelRenderer(GraphicsDevice, Content.Load<Effect>("PixelScene"));
        view = new VehicleView(GraphicsDevice);
        previousWheel = Mouse.GetState().ScrollWheelValue;
        Console.WriteLine($"PixelScene HLSL loaded (WindowsDX12, SM6). Vehicle proving ground: {track.Simulation.Vehicles.Count} original vehicles.");
    }

    protected override void Update(GameTime gameTime)
    {
        if (options.VehicleCaptureDirectory is not null) return;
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
        long start = Stopwatch.GetTimestamp();
        steps = paused ? 0 : clock.Advance(elapsed, track.Step);
        simulationMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        statistics = track.GetSample();
        if (recorder is not null)
        {
            float phase = track.Tick % 900 / 900f;
            camera.SetTarget(new Vector3(0, 0.5f, 0));
            camera.SetZoom(MathHelper.Lerp(0.125f, 0.45f, 1 - Math.Abs(phase * 2 - 1)));
            camera.SetRotationEnabled(true);
            camera.SetTiltEnabled(true);
            camera.SetOrbit(phase * 360, MathHelper.Lerp(25, 65, 1 - Math.Abs(phase * 2 - 1)));
        }
        else
        {
            Vector3 position = track.Selected.Origin;
            camera.SetTarget(position + new Vector3(0, 0.4f, 0));
            if (titleUpdate == 0 || Stopwatch.GetElapsedTime(titleUpdate, now).TotalSeconds >= 0.25)
            {
                var car = track.Selected;
                float speed = car.Motion.LinearVelocity.Length() * 3.6f;
                string surfaces = string.Join('/', car.Wheels.ToArray().Select(w => w.Surface ?? "air"));
                Window.Title = $"Strata v0.4 | {speed:F0} km/h | {car.Mass:F0} kg | {surfaces} | dent {car.Shell.MaximumDent * 100:F1} cm | {(paused ? "paused" : "running")} | tick {track.Tick}";
                titleUpdate = now;
            }
        }
        updateMs = Stopwatch.GetElapsedTime(now).TotalMilliseconds;
        base.Update(gameTime);
    }

    private bool AdvanceBenchmark(ref long now, ref TimeSpan elapsed, bool hadDraw)
    {
        var pp = GraphicsDevice.PresentationParameters;
        if (pp.BackBufferWidth != Width || pp.BackBufferHeight != Height || pp.IsFullScreen || pp.PresentationInterval != PresentInterval.Immediate)
            throw new InvalidOperationException("Vehicle benchmark requires 960x540 windowed Immediate presentation.");
        if (warmupStart == 0) warmupStart = now;
        if (measurementStart == 0)
        {
            if (Stopwatch.GetElapsedTime(warmupStart, now).TotalSeconds >= options.WarmupSeconds)
            {
                track.Dispose(); track = new VehicleTrack(options.Bodies, true);
                view!.Dispose(); view = new VehicleView(GraphicsDevice);
                clock = new FixedStepClock();
                recorder!.Start();
                now = Stopwatch.GetTimestamp();
                measurementStart = previousUpdate = now;
                elapsed = TimeSpan.Zero;
                Console.WriteLine("Vehicle benchmark measurement started.");
            }
            return true;
        }
        if (!hadDraw) throw new InvalidOperationException("Vehicle benchmark update did not produce a draw.");
        recorder!.Add(new FrameSample(elapsed.TotalMilliseconds, updateMs, simulationMs, drawMs, steps,
            clock.CompletedSteps, clock.PendingSeconds * 1000, clock.OverloadedUpdates, 0, 0, statistics.Current.StaticBodies,
            statistics.Current.Shapes, statistics.Resets, camera.Zoom, camera.Yaw, camera.Pitch, WindowActive: IsActive,
            Vehicle: new VehicleFrameSample(statistics, view!.VisibleVehicles, view.MeshUploads)));
        if (Stopwatch.GetElapsedTime(measurementStart, now).TotalSeconds < options.DurationSeconds) return true;
        recorder.WriteReport(renderer!, pp.BackBufferWidth, pp.BackBufferHeight, pp.PresentationInterval.ToString());
        Completed = true;
        SuppressDraw(); Exit(); return false;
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
        if (!IsActive && options.VehicleCaptureDirectory is null)
        {
            previousWheel = wheel;
            track.Selected.SetInput(default);
            return;
        }
        int Axis(Keys positive, Keys negative) => (heldKeys.Contains(positive) ? 1 : 0) - (heldKeys.Contains(negative) ? 1 : 0);
        control = new VehicleInput(Axis(Keys.W, Keys.S), Axis(Keys.D, Keys.A), heldKeys.Contains(Keys.Space) ? 1 : 0);
        track.Selected.SetInput(control);
        while (pendingKeys.TryDequeue(out var key))
        {
            switch (key)
            {
                case Keys.Escape: Exit(); break;
                case Keys.P: paused = !paused; break;
                case Keys.N when paused: clock.StepOnce(track.Step); break;
                case Keys.R: case Keys.Tab:
                    track.Restart(key == Keys.Tab);
                    clock = new FixedStepClock();
                    break;
                case Keys.Home: camera.Reset(); camera.SetZoom(1.35f); break;
                case Keys.Q: camera.SetRotationEnabled(!camera.RotationEnabled); break;
                case Keys.E: camera.SetTiltEnabled(!camera.TiltEnabled); break;
                case Keys.Left: camera.SetOrbit(camera.Yaw - 10, camera.Pitch); break;
                case Keys.Right: camera.SetOrbit(camera.Yaw + 10, camera.Pitch); break;
                case Keys.Up: camera.SetOrbit(camera.Yaw, camera.Pitch + 5); break;
                case Keys.Down: camera.SetOrbit(camera.Yaw, camera.Pitch - 5); break;
                case Keys.OemPlus: case Keys.Add: camera.SetZoom(camera.Zoom * 1.15f); break;
                case Keys.OemMinus: case Keys.Subtract: camera.SetZoom(camera.Zoom / 1.15f); break;
            }
        }
        track.Selected.SetInput(control);
        if (options.VehicleCaptureDirectory is null)
            camera.SetZoom(camera.Zoom * MathF.Pow(1.15f, Math.Clamp(((long)wheel - previousWheel) / 120f, -100, 100)));
        previousWheel = wheel;
        float seconds = (float)Math.Min(elapsed.TotalSeconds, 0.1);
        int yaw = Axis(Keys.Right, Keys.Left), pitch = Axis(Keys.Up, Keys.Down);
        if (yaw != 0 || pitch != 0) camera.SetOrbit(camera.Yaw + yaw * 90 * seconds, camera.Pitch + pitch * 60 * seconds);
    }

    protected override void Draw(GameTime gameTime)
    {
        if (options.VehicleCaptureDirectory is not null)
        {
            VerifyControls();
            VehicleProbe.Run(renderer!, view!, options.VehicleCaptureDirectory);
            Completed = true;
            Exit();
            return;
        }
        long start = Stopwatch.GetTimestamp();
        view!.Render(renderer!, track.Simulation.Vehicles, track.StaticGeometry, camera.GetViewProjectionForHeightRange(0, 0, -2, 8));
        drawMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        drewFrame = true;
        base.Draw(gameTime);
    }

    private void VerifyControls()
    {
        void Tap(Keys key)
        {
            var args = new InputKeyEventArgs(key);
            OnKeyDown(this, args); OnKeyDown(this, args); OnKeyUp(this, args);
            HandleInput(TimeSpan.Zero);
        }
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        OnKeyDown(this, new InputKeyEventArgs(Keys.W));
        OnKeyDown(this, new InputKeyEventArgs(Keys.D));
        HandleInput(TimeSpan.Zero);
        Require(control.Throttle == 1 && control.Steering == 1, "Held driving input failed.");
        OnKeyUp(this, new InputKeyEventArgs(Keys.W)); OnKeyUp(this, new InputKeyEventArgs(Keys.D));
        OnKeyDown(this, new InputKeyEventArgs(Keys.Space)); HandleInput(TimeSpan.Zero);
        Require(control.Throttle == 0 && control.Steering == 0 && control.Brake == 1, "Brake/release input failed.");
        OnKeyUp(this, new InputKeyEventArgs(Keys.Space));
        Tap(Keys.P); Tap(Keys.N);
        Require(paused && track.Tick == 1 && clock.CompletedSteps == 1, "Pause and single-step failed.");
        var before = track.Selected.Origin;
        Tap(Keys.Tab);
        Require(track.Tick == 0 && track.Selected.Origin.X != before.X, "Surface restart failed.");
        Tap(Keys.P); Tap(Keys.Q); Tap(Keys.E); Tap(Keys.Right); Tap(Keys.Up);
        Require(!paused && camera.RotationEnabled && camera.TiltEnabled, "Camera controls failed.");
        Tap(Keys.Home);
        Require(!camera.RotationEnabled && !camera.TiltEnabled && camera.Zoom == 1.35f, "Camera reset failed.");
        Console.WriteLine("PASS: buffered vehicle throttle, steering, brake, surface selection, pause/step, camera controls.");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Window.KeyDown -= OnKeyDown; Window.KeyUp -= OnKeyUp; Deactivated -= ClearInput;
            view?.Dispose(); renderer?.Dispose(); track.Dispose();
        }
        base.Dispose(disposing);
    }
}
