using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Strata.Core;
using Strata.Rendering;

namespace Strata.Sandbox;

internal sealed class StyleStudyGame : Game
{
    private readonly GraphicsDeviceManager graphics;
    private readonly PixelCamera camera = new();
    private readonly string? captureDirectory;
    private readonly string? budgetDirectory;
    private readonly List<(double FrameMs, double DrawMs, bool Active)> budgetFrames = new();
    private long phaseStart, previousFrame;
    private double lastDrawMs;
    private bool measuring;
    private int budgetStage;
    private readonly HashSet<Keys> held = new();
    private bool styled = true, shadows = true, closeView;
    private PixelRenderer? renderer;
    private PixelStylePass? style;
    private StyleStudyScene? scene;
    private static readonly Vector3 Sun = Vector3.Normalize(new Vector3(-0.74f, 1.0f, -0.5f));
    private static readonly Matrix LightViewProjection = Matrix.CreateLookAt(Sun * 38, Vector3.Zero, Vector3.Up)
        * Matrix.CreateOrthographic(48, 48, 0.1f, 80);
    public bool Completed { get; private set; }

    public StyleStudyGame(string? captureDirectory, string? budgetDirectory = null)
    {
        this.captureDirectory = captureDirectory;
        this.budgetDirectory = budgetDirectory;
        Completed = captureDirectory is null && budgetDirectory is null;
        graphics = new GraphicsDeviceManager(this)
        {
            GraphicsProfile = GraphicsProfile.HiDef,
            PreferredBackBufferWidth = 960, PreferredBackBufferHeight = 540,
            PreferredBackBufferFormat = SurfaceFormat.Color, PreferredDepthStencilFormat = DepthFormat.None,
            PreferMultiSampling = false, SynchronizeWithVerticalRetrace = budgetDirectory is null
        };
        IsFixedTimeStep = false;
        IsMouseVisible = true;
        Window.AllowUserResizing = budgetDirectory is null;
        Content.RootDirectory = "Content";
        SetView(false);
        if (budgetDirectory is null)
        {
            Window.KeyDown += KeyDown;
            Window.KeyUp += KeyUp;
        }
        Deactivated += (_, _) => held.Clear();
        UpdateTitle();
    }

    protected override void LoadContent()
    {
        renderer = new PixelRenderer(GraphicsDevice, Content.Load<Effect>("PixelScene"));
        style = new PixelStylePass(GraphicsDevice, Content.Load<Effect>("PixelStyle"));
        scene = new StyleStudyScene(GraphicsDevice);
        Console.WriteLine($"Backend={renderer.Backend}; adapter={renderer.AdapterDescription}; original 3D render-style study.");
    }

    private void SetView(bool close)
    {
        closeView = close;
        camera.Reset();
        camera.SetRotationEnabled(true);
        camera.SetTiltEnabled(true);
        camera.SetTarget(close ? new Vector3(4.5f, 0.8f, 2.0f) : new Vector3(0, 1.1f, 0));
        camera.SetZoom(close ? 1.12f : 0.45f);
        camera.SetOrbit(38, close ? 35 : 46);
    }

    private void KeyDown(object? sender, InputKeyEventArgs e)
    {
        if (!held.Add(e.Key)) return;
        switch (e.Key)
        {
            case Keys.Escape: Exit(); break;
            case Keys.Space: styled = !styled; break;
            case Keys.L: shadows = !shadows; break;
            case Keys.Tab: SetView(!closeView); break;
            case Keys.Home: SetView(closeView); break;
            case Keys.OemPlus: case Keys.Add: camera.SetZoom(camera.Zoom * 1.15f); break;
            case Keys.OemMinus: case Keys.Subtract: camera.SetZoom(camera.Zoom / 1.15f); break;
        }
        UpdateTitle();
    }

    private void KeyUp(object? sender, InputKeyEventArgs e) => held.Remove(e.Key);

    protected override void Update(GameTime gameTime)
    {
        float delta = (float)Math.Min(gameTime.ElapsedGameTime.TotalSeconds, 0.1);
        int Axis(Keys positive, Keys negative) => (held.Contains(positive) ? 1 : 0) - (held.Contains(negative) ? 1 : 0);
        camera.SetOrbit(camera.Yaw + Axis(Keys.Right, Keys.Left) * 55 * delta, camera.Pitch + Axis(Keys.Up, Keys.Down) * 45 * delta);
        camera.PanPixels(Axis(Keys.D, Keys.A) * 100 * delta, Axis(Keys.W, Keys.S) * 100 * delta);
        base.Update(gameTime);
    }

    private void UpdateTitle() => Window.Title = $"Strata | Pixel style study | {(styled ? "lit materials" : "classic")} | shadows {(shadows ? "on" : "off")} | Space / L / Tab";

    private Vector3 CameraDirection()
    {
        float yaw = MathHelper.ToRadians(camera.Yaw), pitch = MathHelper.ToRadians(camera.Pitch);
        return new Vector3(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch));
    }

    private void DrawStudy(bool useStyle, bool useShadows, StyledMesh[]? meshes = null)
    {
        Matrix viewProjection = camera.GetViewProjectionForHeightRange(0, 0, -1, 8);
        if (useStyle)
            renderer!.RenderStyled(style!, meshes ?? scene!.Meshes, viewProjection, LightViewProjection, CameraDirection(), Sun, useShadows);
        else
            renderer!.Render([], scene!.ClassicMeshes, viewProjection);
    }

    protected override void Draw(GameTime gameTime)
    {
        if (budgetDirectory is not null)
        {
            DrawBudget();
            return;
        }
        if (captureDirectory is not null)
        {
            Verify();
            Completed = true;
            Exit();
            return;
        }
        DrawStudy(styled, shadows);
        base.Draw(gameTime);
    }

    private void DrawBudget()
    {
        const int warmupSeconds = 3, measurementSeconds = 15;
        long start = Stopwatch.GetTimestamp();
        if (phaseStart == 0) phaseStart = start;
        if (!measuring && Stopwatch.GetElapsedTime(phaseStart, start).TotalSeconds >= warmupSeconds)
        {
            measuring = true;
            phaseStart = start;
            previousFrame = 0;
        }
        if (measuring && previousFrame != 0)
        {
            budgetFrames.Add((Stopwatch.GetElapsedTime(previousFrame, start).TotalMilliseconds, lastDrawMs, IsActive));
            if (Stopwatch.GetElapsedTime(phaseStart, start).TotalSeconds >= measurementSeconds)
            {
                WriteBudget(warmupSeconds, measurementSeconds);
                budgetFrames.Clear();
                measuring = false;
                phaseStart = previousFrame = 0;
                if (++budgetStage > 1)
                {
                    Completed = true;
                    Exit();
                    return;
                }
            }
        }
        long drawStart = Stopwatch.GetTimestamp();
        DrawStudy(budgetStage == 1, true);
        lastDrawMs = Stopwatch.GetElapsedTime(drawStart).TotalMilliseconds;
        previousFrame = start;
    }

    private void WriteBudget(int warmupSeconds, int measurementSeconds)
    {
        string mode = budgetStage == 0 ? "classic" : "styled";
        Directory.CreateDirectory(budgetDirectory!);
        using (var csv = new StreamWriter(Path.Combine(budgetDirectory!, mode + ".csv")))
        {
            csv.WriteLine("frame,frame_ms,draw_ms,window_active");
            for (int i = 0; i < budgetFrames.Count; i++)
            {
                var frame = budgetFrames[i];
                csv.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{i + 1},{frame.FrameMs:F6},{frame.DrawMs:F6},{(frame.Active ? 1 : 0)}"));
            }
        }
        var frames = FrameStatistics.Calculate(budgetFrames.Select(frame => frame.FrameMs));
        var parameters = GraphicsDevice.PresentationParameters;
        var report = new { mode, backend = renderer!.Backend.ToString(), adapter = renderer.AdapterDescription,
            warmupSeconds, measurementSeconds, actualSeconds = budgetFrames.Sum(frame => frame.FrameMs) / 1000,
            outputWidth = parameters.BackBufferWidth, outputHeight = parameters.BackBufferHeight, presentInterval = parameters.PresentationInterval.ToString(),
            internalWidth = PixelRenderer.InternalWidth, internalHeight = PixelRenderer.InternalHeight, shadowSize = PixelStylePass.ShadowSize,
            frames, count = budgetFrames.Count, meanDrawMs = budgetFrames.Average(frame => frame.DrawMs),
            inactiveFrames = budgetFrames.Count(frame => !frame.Active), gpuTimeMs = (double?)null };
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(budgetDirectory!, mode + ".json"), json);
        Console.WriteLine(json);
    }

    private void Verify()
    {
        Directory.CreateDirectory(captureDirectory!);
        Color[] Capture(string name, bool useStyle, bool useShadows, StyledMesh[]? meshes = null)
        {
            DrawStudy(useStyle, useShadows, meshes);
            renderer!.SaveScene(Path.Combine(captureDirectory!, name + ".png"));
            return renderer.ReadScene();
        }
        SetView(false);
        Color[] classic = Capture("01-classic-forest", false, false);
        Color[] lit = Capture("02-lit-forest", true, true);
        Color[] withoutShadows = Capture("03-no-shadows", true, false);
        var plain = scene!.Meshes.Select(item => item with { Surface = PixelSurface.Plain }).ToArray();
        Color[] withoutPatterns = Capture("04-no-material-pattern", true, false, plain);
        DrawStudy(true, true, scene.Meshes.Select(item => item with { CastsShadow = false }).ToArray());
        if (!renderer!.ReadScene().SequenceEqual(withoutShadows))
            throw new InvalidOperationException("An empty shadow map changed the unoccluded scene.");
        int Changed(Color[] a, Color[] b) => a.Zip(b).Count(pair => pair.First != pair.Second);
        int darker = lit.Zip(withoutShadows).Count(pair => Luminance(pair.First) + 10 < Luminance(pair.Second));
        int materialPixels = Changed(withoutShadows, withoutPatterns);
        if (Changed(classic, lit) < 1000 || darker < 100 || materialPixels < 1000)
            throw new InvalidOperationException($"Style readback failed: shadowed pixels={darker}, patterned pixels={materialPixels}.");
        SetView(true);
        Capture("05-lit-vehicles", true, true);
        camera.SetOrbit(-45, 50);
        Capture("06-lit-orbit", true, true);
        SetView(false);
        DrawStudy(true, true);
        if (!renderer!.ReadScene().SequenceEqual(lit)) throw new InvalidOperationException("Style study pixels changed after identical camera restoration.");
        Console.WriteLine($"PASS: {darker} pixels darkened by actual light-space occlusion; {materialPixels} pixels changed by world-space material patterns; identical image after camera restoration.");
    }

    private static float Luminance(Color color) => color.R * 0.2126f + color.G * 0.7152f + color.B * 0.0722f;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Window.KeyDown -= KeyDown;
            Window.KeyUp -= KeyUp;
            scene?.Dispose();
            style?.Dispose();
            renderer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
