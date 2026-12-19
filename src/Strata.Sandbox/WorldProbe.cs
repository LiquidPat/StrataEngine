using Microsoft.Xna.Framework;
using Strata.Rendering;
using Strata.World;

namespace Strata.Sandbox;

internal static class WorldProbe
{
    public static void Run(PixelRenderer renderer, WorldCatalog catalog, string directory)
    {
        Directory.CreateDirectory(directory);
        var start = new RegionId(0, 0);
        var distant = new RegionId(312, 312);
        Require(catalog.Contains(start) && catalog.Contains(distant) && catalog.Objects.Count == 100,
            "Default authored world is incomplete.");
        using var visible = new WorldSimulation(catalog, start);
        using var away = new WorldSimulation(catalog, start);
        var visibleView = new WorldView(catalog);
        var awayView = new WorldView(catalog);
        var camera = new PixelCamera();
        camera.SetTarget(new Vector3(16, 1.8f, 16));
        camera.SetZoom(0.4f);

        void Capture(WorldSimulation world, WorldView view, RegionId origin, string name)
        {
            view.Prepare(world, camera, origin);
            renderer.Render(view.Instances, view.ViewProjection);
            var pixels = renderer.ReadScene();
            Require(pixels.Any(pixel => pixel != pixels[0]), $"No geometry in {name}.");
            renderer.SaveScene(Path.Combine(directory, name + ".png"));
        }

        Capture(visible, visibleView, start, "01-central-region");
        Capture(away, awayView, distant, "02-distant-region");
        Require(visibleView.LoadedRegions.ContainsKey(start) && !visibleView.LoadedRegions.ContainsKey(distant) &&
            awayView.LoadedRegions.ContainsKey(distant) && !awayView.LoadedRegions.ContainsKey(start), "View streaming did not follow the camera.");
        Require(visible.Focus == away.Focus && awayView.VisibleObjects > 0, "Camera changed simulation relevance or lost distant objects.");
        for (int i = 0; i < 120; i++)
        {
            visible.Step(1f / 60);
            away.Step(1f / 60);
            if (i % 15 == 0)
            {
                visibleView.Prepare(visible, camera, start);
                renderer.Render(visibleView.Instances, visibleView.ViewProjection);
                awayView.Prepare(away, camera, distant);
                renderer.Render(awayView.Instances, awayView.ViewProjection);
            }
        }
        foreach (var item in catalog.Objects)
            Require(visible.GetObject(item.Id) == away.GetObject(item.Id), $"Camera-dependent state for object {item.Id}.");
        Require(away.GetStatistics().ReducedUpdates > 0, "Offscreen reduction did not run.");
        Console.WriteLine("PASS: visible and distant rendered views produced identical states for all 100 objects after 120 fixed ticks.");

        camera.SetZoom(0.125f);
        Capture(visible, visibleView, start, "03-world-overview");
        Require(visibleView.LoadedRegions.Count >= 5, "Wide zoom did not stream the authored neighboring regions.");
        camera.SetZoom(0.4f);
        Capture(visible, visibleView, distant, "04-stream-to-distant");
        Require(visibleView.Unloads > 0 && visibleView.LoadedRegions.ContainsKey(distant) && !visibleView.LoadedRegions.ContainsKey(start),
            "Distant view failed to release old geometry.");

        int originalId = catalog.Objects.First(item => item.Position.Region == start).Id;
        var previous = visible.GetObject(originalId);
        visible.SetFocus(distant);
        var left = visible.GetObject(originalId);
        Require(previous.Position == left.Position && previous.Orientation == left.Orientation && previous.LinearVelocity == left.LinearVelocity,
            "Leaving the full physics neighborhood changed the object pose or motion.");
        for (int i = 0; i < 60; i++) visible.Step(1f / 60);
        visible.SetFocus(start);
        Require(visible.GetStatistics().Objects == 100 && visible.GetStatistics().FocusChanges == 2 && visible.GetStatistics().BodyTransitions > 0,
            "Focus roundtrip lost objects or did not transition bodies.");
        Require(visible.GetObject(originalId).Position.Region == start, "Original object did not survive reactivation.");
        Capture(visible, visibleView, start, "05-return-to-central");
        Require(visibleView.LoadedRegions.ContainsKey(start) && !visibleView.LoadedRegions.ContainsKey(distant), "Return did not reload the original region.");
        Console.WriteLine("PASS: view and full-physics neighborhoods loaded, unloaded and returned independently; object count and identity preserved.");

        // Same global target and projection using two neighboring render origins, at approximately 10 km.
        camera.SetZoom(2);
        camera.SetTarget(new Vector3(12.375f, 1.8f, 12.625f));
        Capture(visible, visibleView, distant, "06-distant-precision");
        Color[] first = renderer.ReadScene();
        var neighborOrigin = new RegionId(distant.X - 1, distant.Z);
        camera.SetTarget(new Vector3(12.375f + RegionId.Size, 1.8f, 12.625f));
        Capture(visible, visibleView, neighborOrigin, "07-rebased-precision");
        Color[] second = renderer.ReadScene();
        int different = first.Zip(second).Count(pair => pair.First != pair.Second);
        Require(different == 0, $"Changing the local origin changed {different} pixels at the distant site.");
        Console.WriteLine($"PASS: distant local-origin rebase at ~10 km; {different}/{first.Length} pixels differ.");

        // At shallow pitch, a wide orthographic view can see ground farther toward the viewer than the old eye location.
        camera.Reset();
        camera.SetTarget(new Vector3(16, 1.8f, 16));
        camera.SetZoom(camera.Settings.MinimumZoom);
        camera.SetRotationEnabled(true);
        camera.SetTiltEnabled(true);
        camera.SetOrbit(90, camera.Settings.MinimumPitch);
        var nearMarker = new Vector3(80, 0.5f, 16);
        var farMarker = new Vector3(-100, 0.5f, 16);
        Matrix oldProjection = camera.ViewProjection;
        Matrix fittedProjection = camera.GetViewProjectionForHeightRange(0, 0, WorldView.MinimumSceneY, WorldView.MaximumSceneY);
        RenderBox[] markers = [new(Matrix.CreateScale(5) * Matrix.CreateTranslation(nearMarker), Color.Red),
            new(Matrix.CreateScale(5) * Matrix.CreateTranslation(farMarker), Color.Lime)];
        renderer.Render(markers, oldProjection);
        Color[] clipped = renderer.ReadScene();
        Require(clipped.All(pixel => pixel == clipped[0]), "The reference markers no longer reproduce the previous depth clipping.");
        renderer.Render(markers, fittedProjection);
        Color[] fitted = renderer.ReadScene();
        Require(fitted.Any(pixel => pixel.R > 90 && pixel.G < 2 && pixel.B < 2) &&
            fitted.Any(pixel => pixel.G > 90 && pixel.R < 2 && pixel.B < 2), "Depth fit still clips visible ground markers.");
        Capture(visible, visibleView, start, "08-wide-shallow");
        Require(visibleView.LoadedRegions.Count == 7 && visibleView.VisibleObjects >= 75,
            "Shallow overview clipped authored ground or objects at the lower image edge.");
        Color[] correctedScene = renderer.ReadScene();
        renderer.Render(visibleView.Instances, oldProjection);
        Color[] previousScene = renderer.ReadScene();
        Require(correctedScene.Count(pixel => pixel != correctedScene[0]) > previousScene.Count(pixel => pixel != previousScene[0]),
            "Expected recovered ground pixels in the authored world overview.");
        renderer.SaveScene(Path.Combine(directory, "09-wide-shallow-before.png"));
        renderer.Render(visibleView.Instances, visibleView.ViewProjection);
        Console.WriteLine("PASS: reproduced legacy near/far clipping; fitted world depth preserves both markers and all seven contiguous authored regions at shallow wide zoom.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
