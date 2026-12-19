using Microsoft.Xna.Framework;
using Strata.Rendering;

namespace Strata.Sandbox;

internal static class CameraProbe
{
    public static void Run(PixelRenderer renderer, string directory)
    {
        Directory.CreateDirectory(directory);
        var camera = new PixelCamera();
        camera.SetTarget(Vector3.Zero);
        RenderBox[] cube = [new(Matrix.Identity, Color.Red)];
        renderer.Render(cube, camera.ViewProjection);
        Color[] origin = renderer.ReadScene();
        camera.PanPixels(0.25f, 0.25f);
        renderer.Render(cube, camera.ViewProjection);
        Require(origin.SequenceEqual(renderer.ReadScene()), "Subpixel pan changed the scene pixels.");
        camera.PanPixels(0.75f, 0.75f);
        renderer.Render(cube, camera.ViewProjection);
        var shifted = renderer.ReadScene();
        for (int y = 1; y < PixelRenderer.InternalHeight - 1; y++)
        for (int x = 1; x < PixelRenderer.InternalWidth - 1; x++)
            Require(shifted[y * PixelRenderer.InternalWidth + x] == origin[(y - 1) * PixelRenderer.InternalWidth + x + 1],
                $"One-pixel camera pan failed at {x},{y}.");
        Console.WriteLine("PASS: unchanged GPU pixels for subpixel pan; exactly one-pixel image movement on both axes.");

        camera.Reset();
        camera.SetTarget(Vector3.Zero);
        camera.SetRotationEnabled(true);
        camera.SetTiltEnabled(true);
        int center = PixelRenderer.InternalHeight / 2 * PixelRenderer.InternalWidth + PixelRenderer.InternalWidth / 2;
        foreach (float zoom in new[] { camera.Settings.MinimumZoom, camera.Settings.MaximumZoom })
        foreach (float pitch in new[] { camera.Settings.MinimumPitch, camera.Settings.MaximumPitch })
        foreach (float yaw in new[] { 0f, 90f, 180f, 270f })
        {
            camera.SetZoom(zoom);
            camera.SetOrbit(yaw, pitch);
            renderer.Render(cube, camera.ViewProjection);
            Color middle = renderer.ReadScene()[center];
            Require(middle.R > 90 && middle.G < 2 && middle.B < 2, $"Centered cube missing at zoom {zoom}, yaw {yaw}, pitch {pitch}.");
        }
        Console.WriteLine("PASS: centered geometry visible at 16 combinations of near/far zoom, pitch limits and cardinal rotations.");

        // A fixed reference layout makes captures directly comparable across runs.
        RenderBox[] scene =
        [
            new(Matrix.CreateTranslation(0, 0.5f, 0), new Color(236, 159, 72)),
            new(Matrix.CreateTranslation(0, 1.5f, 0), new Color(84, 180, 191)),
            new(Matrix.CreateTranslation(-2, 0.5f, 1), new Color(199, 101, 98)),
            new(Matrix.CreateTranslation(2, 0.5f, -1), new Color(84, 180, 191)),
            new(Matrix.CreateScale(24, 1, 24) * Matrix.CreateTranslation(0, -0.5f, 0), new Color(90, 116, 113))
        ];
        void Capture(string name)
        {
            renderer.Render(scene, camera.ViewProjection);
            renderer.SaveScene(Path.Combine(directory, name + ".png"));
        }

        camera.Reset();
        camera.SetTarget(new Vector3(0, 1.5f, 0));
        Capture("01-fixed-default");
        camera.SetZoom(camera.Settings.MaximumZoom);
        Capture("02-fixed-near");
        camera.SetZoom(camera.Settings.MinimumZoom);
        Capture("03-fixed-far");
        camera.SetZoom(1);
        camera.SetRotationEnabled(true);
        camera.SetOrbit(-50, camera.Pitch);
        Capture("04-rotated");
        camera.SetTiltEnabled(true);
        camera.SetOrbit(camera.Yaw, camera.Settings.MaximumPitch);
        Capture("05-steep");
        camera.SetOrbit(camera.Yaw, camera.Settings.MinimumPitch);
        Capture("06-shallow");
        camera.SetRotationEnabled(false);
        camera.SetTiltEnabled(false);
        renderer.Render(scene, camera.ViewProjection);
        Color[] restored = renderer.ReadScene();
        camera.Reset();
        camera.SetTarget(new Vector3(0, 1.5f, 0));
        renderer.Render(scene, camera.ViewProjection);
        Require(restored.SequenceEqual(renderer.ReadScene()), "Orbit toggle did not restore the fixed GPU image.");
        Console.WriteLine($"PASS: fixed image restored; six GPU scene captures saved in {directory}.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
