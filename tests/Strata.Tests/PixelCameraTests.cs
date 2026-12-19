using Microsoft.Xna.Framework;
using Strata.Rendering;
using Xunit;

namespace Strata.Tests;

public sealed class PixelCameraTests
{
    [Fact]
    public void RebasedWorldCameraProjectsTheSameDistantPoint()
    {
        var camera = new PixelCamera();
        camera.SetZoom(8);
        camera.SetTarget(new Vector3(12.375f, 1.8f, 12.625f));
        Vector3 point = new(12.5f, 1.5f, 12.5f);
        Vector3 first = Vector3.Transform(point, camera.GetViewProjection(9984, 9984));
        camera.SetTarget(camera.Target + new Vector3(32, 0, 0));
        Vector3 second = Vector3.Transform(point + new Vector3(32, 0, 0), camera.GetViewProjection(9952, 9984));
        Assert.InRange(Vector3.Distance(first, second), 0, 0.00002f);
    }

    [Theory]
    [InlineData(0.125f, 10f, 90f)]
    [InlineData(0.125f, 25f, -45f)]
    [InlineData(0.125f, 75f, 180f)]
    [InlineData(8f, 10f, 90f)]
    public void WorldDepthFitIncludesImageEdgesAtTheHeightLimits(float zoom, float pitch, float yaw)
    {
        var camera = new PixelCamera();
        camera.SetZoom(zoom);
        camera.SetRotationEnabled(true);
        camera.SetTiltEnabled(true);
        camera.SetOrbit(yaw, pitch);
        camera.SetTarget(new Vector3(16, 1.8f, 16));
        const float minimumY = -2, maximumY = 48;
        Matrix projection = camera.GetViewProjectionForHeightRange(0, 0, minimumY, maximumY);
        float pitchRadians = MathHelper.ToRadians(pitch);
        float yawRadians = MathHelper.ToRadians(yaw);
        float halfHeight = PixelCamera.BaseVerticalSize / zoom / 2;
        Vector3 backward = new(MathF.Sin(yawRadians), 0, MathF.Cos(yawRadians));
        foreach (float height in new[] { minimumY, maximumY })
        foreach (float imageY in new[] { -0.98f, 0.98f })
        {
            float deltaY = height - camera.Target.Y;
            float distance = (deltaY * MathF.Cos(pitchRadians) - imageY * halfHeight) / MathF.Sin(pitchRadians);
            Vector3 point = camera.Target + backward * distance + Vector3.Up * deltaY;
            Vector3 result = Vector3.Transform(point, projection);
            Assert.InRange(Math.Abs(result.X), 0, 1f / PixelRenderer.InternalWidth + 0.00001f);
            Assert.InRange(Math.Abs(result.Y - imageY), 0, 1f / PixelRenderer.InternalHeight + 0.00005f);
            Assert.InRange(result.Z, 0, 1);
        }
    }
    [Fact]
    public void ConfigurableLimitsAreEnforcedAndInvalidInputsRejected()
    {
        var camera = new PixelCamera(new CameraSettings(0.25f, 4, 15, 60));
        camera.SetZoom(0);
        Assert.Equal(0.25f, camera.Zoom);
        camera.SetZoom(100);
        Assert.Equal(4, camera.Zoom);
        camera.SetTiltEnabled(true);
        camera.SetOrbit(0, -180);
        Assert.Equal(15, camera.Pitch);
        camera.SetOrbit(0, 180);
        Assert.Equal(60, camera.Pitch);
        Assert.Throws<ArgumentOutOfRangeException>(() => new CameraSettings(maximumZoom: 0.5f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CameraSettings(maximumPitch: 90));
        Assert.Throws<ArgumentOutOfRangeException>(() => camera.SetZoom(float.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => camera.SetOrbit(float.PositiveInfinity, 20));
        Assert.Throws<ArgumentOutOfRangeException>(() => camera.SetTarget(new Vector3(float.NaN, 0, 0)));
    }

    [Fact]
    public void RotationAndTiltAreIndependentAndRestoreFixedAngles()
    {
        var camera = new PixelCamera();
        Matrix baseline = camera.ViewProjection;
        camera.SetOrbit(90, 60);
        Assert.Equal(baseline, camera.ViewProjection);
        camera.SetRotationEnabled(true);
        camera.SetOrbit(450, 60);
        Assert.Equal(90, camera.Yaw, 4);
        Assert.Equal(PixelCamera.DefaultPitch, camera.Pitch);
        camera.SetTiltEnabled(true);
        camera.SetOrbit(450, 60);
        Assert.Equal(60, camera.Pitch);
        camera.SetRotationEnabled(false);
        Assert.Equal(PixelCamera.DefaultYaw, camera.Yaw);
        Assert.Equal(60, camera.Pitch);
        camera.SetTiltEnabled(false);
        Assert.Equal(baseline, camera.ViewProjection);
        camera.PanPixels(20, 10);
        camera.SetZoom(2);
        camera.Reset();
        Assert.Equal(baseline, camera.ViewProjection);
    }

    [Theory]
    [InlineData(0.125f, -180, 10)]
    [InlineData(0.125f, 90, 75)]
    [InlineData(8f, -90, 75)]
    [InlineData(8f, 180, 10)]
    public void ExtremeViewsHaveFiniteProjectionAndExpectedScale(float zoom, float yaw, float pitch)
    {
        var camera = new PixelCamera();
        camera.SetRotationEnabled(true);
        camera.SetTiltEnabled(true);
        camera.SetOrbit(yaw, pitch);
        camera.SetZoom(zoom);
        camera.SetTarget(Vector3.Zero);
        Matrix viewProjection = camera.ViewProjection;
        Vector3 center = Vector3.Transform(Vector3.Zero, viewProjection);
        Assert.Equal(0, center.X, 5);
        Assert.Equal(0, center.Y, 5);
        Assert.InRange(center.Z, 0.01f, 0.99f);
        // Unit displacement along the screen's vertical direction has the expected pixel scale.
        var up = Vector3.Normalize(new Vector3(viewProjection.M12, viewProjection.M22, viewProjection.M32));
        Vector3 projected = Vector3.Transform(up, viewProjection);
        Assert.Equal(2f * zoom / PixelCamera.BaseVerticalSize, projected.Y, 5);
        Assert.Equal(0, projected.X, 5);
        // The entire floor's depth remains within the clip planes, regardless of horizontal cropping.
        foreach (float x in new[] { -12f, 12f })
        foreach (float z in new[] { -12f, 12f })
            Assert.InRange(Vector3.Transform(new Vector3(x, -1, z), viewProjection).Z, 0.01f, 0.99f);
    }

    [Theory]
    [InlineData(0.125f)]
    [InlineData(1f)]
    [InlineData(8f)]
    public void PanningRetainsSubpixelsAndMovesTheProjectionByWholePixels(float zoom)
    {
        var camera = new PixelCamera();
        camera.SetZoom(zoom);
        camera.SetTarget(Vector3.Zero);
        Vector3 baseline = Vector3.Transform(Vector3.Zero, camera.ViewProjection);
        camera.PanPixels(0.25f, 0.25f);
        Assert.NotEqual(Vector3.Zero, camera.Target);
        Vector3 first = Vector3.Transform(Vector3.Zero, camera.ViewProjection);
        Assert.Equal(baseline.X, first.X, 6);
        Assert.Equal(baseline.Y, first.Y, 6);
        camera.PanPixels(0.75f, 0.75f);
        Vector3 second = Vector3.Transform(Vector3.Zero, camera.ViewProjection);
        Assert.Equal(-2f / PixelRenderer.InternalWidth, second.X - baseline.X, 6);
        Assert.Equal(-2f / PixelRenderer.InternalHeight, second.Y - baseline.Y, 6);
        camera.PanPixels(-1, -1);
        Vector3 restored = Vector3.Transform(Vector3.Zero, camera.ViewProjection);
        Assert.Equal(baseline.X, restored.X, 6);
        Assert.Equal(baseline.Y, restored.Y, 6);
    }

    [Theory]
    [InlineData(960, 540, 0, 0, 960, 540)]
    [InlineData(721, 405, 120, 67, 480, 270)]
    [InlineData(1920, 1080, 0, 0, 1920, 1080)]
    [InlineData(384, 216, 0, 0, 384, 216)]
    [InlineData(300, 200, 0, 16, 300, 168)]
    [InlineData(1, 1, 0, 0, 1, 1)]
    public void OutputAreaFitsAndUsesIntegerUpscalingWhenPossible(int width, int height, int x, int y, int w, int h)
    {
        Assert.Equal(new Rectangle(x, y, w, h), PixelRenderer.CalculateOutputArea(width, height));
    }
}
