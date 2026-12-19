using Microsoft.Xna.Framework;
using Strata.Rendering;
using Strata.Vehicles;

namespace Strata.Sandbox;

internal static class VehicleProbe
{
    public static void Run(PixelRenderer renderer, VehicleView view, string directory)
    {
        Directory.CreateDirectory(directory);
        var camera = new PixelCamera();
        using (var track = new VehicleTrack(1, false))
        {
            track.Selected.SetInput(new VehicleInput(0.8f, 0, 0));
            for (int i = 0; i < 100; i++) track.Step(VehicleSimulation.StepSeconds);
            camera.SetTarget((Vector3)track.Selected.Origin + new Vector3(0, 0.4f, 0));
            camera.SetZoom(1.0f);
            view.Render(renderer, track.Simulation.Vehicles, track.StaticGeometry, camera.GetViewProjectionForHeightRange(0, 0, -2, 8));
            Require(view.VisibleVehicles == 1, "Driving car not visible.");
            renderer.SaveScene(Path.Combine(directory, "01-driving-track.png"));
        }
        camera.Reset();
        camera.SetTarget(new Vector3(0, 0.25f, 0));
        camera.SetZoom(2.2f);
        camera.SetRotationEnabled(true);
        camera.SetTiltEnabled(true);
        camera.SetOrbit(38, 35);
        Matrix inspection = camera.ViewProjection;
        using var front = VehicleDiagnostics.CrashScene(false);
        var car = front.Vehicles[0];
        view.RenderInspection(renderer, car, inspection, false);
        Color[] pristine = renderer.ReadScene();
        renderer.SaveScene(Path.Combine(directory, "02-pristine-shell.png"));
        long uploads = view.MeshUploads;
        int shapes = front.GetStatistics().Shapes;
        car.SetVelocity(new System.Numerics.Vector3(0, 0, 16));
        for (int i = 0; i < 100; i++) front.Step(VehicleSimulation.StepSeconds);
        view.RenderInspection(renderer, car, inspection, false);
        Color[] deformed = renderer.ReadScene();
        renderer.SaveScene(Path.Combine(directory, "03-front-crash-shell.png"));
        int changed = pristine.Zip(deformed).Count(p => p.First != p.Second);
        Require(changed > 100 && view.MeshUploads > uploads && car.Shell.MaximumDent > 0.08f && car.PeakContactImpulse > 100 &&
            front.GetStatistics().Shapes == shapes, "Solved collision did not change the GPU geometry and stable proxy.");
        Console.WriteLine($"PASS: actual front crash impulse {car.PeakContactImpulse:F1} Ns; dent {car.Shell.MaximumDent:F3} m; {changed} changed GPU pixels at identical inspection camera.");
        view.RenderInspection(renderer, car, inspection, true);
        renderer.SaveScene(Path.Combine(directory, "04-front-crash-car.png"));

        using var side = VehicleDiagnostics.CrashScene(true);
        var sideCar = side.Vehicles[0];
        sideCar.SetVelocity(new System.Numerics.Vector3(16, 0, 0));
        for (int i = 0; i < 100; i++) side.Step(VehicleSimulation.StepSeconds);
        view.RenderInspection(renderer, sideCar, inspection, false);
        Color[] sidePixels = renderer.ReadScene();
        renderer.SaveScene(Path.Combine(directory, "05-side-crash-shell.png"));
        Require(!sidePixels.SequenceEqual(deformed) && sideCar.Shell.MaximumDent > 0.08f, "Side impact did not produce different visible mesh geometry.");
        Console.WriteLine($"PASS: actual side crash impulse {sideCar.PeakContactImpulse:F1} Ns, dent {sideCar.Shell.MaximumDent:F3} m; distinct GPU geometry.");
    }

    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
