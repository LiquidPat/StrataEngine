using Microsoft.Xna.Framework;

namespace Strata.Rendering;

public sealed class CameraSettings
{
    public float MinimumZoom { get; }
    public float MaximumZoom { get; }
    public float MinimumPitch { get; }
    public float MaximumPitch { get; }

    public CameraSettings(float minimumZoom = 0.125f, float maximumZoom = 8f,
        float minimumPitch = 10f, float maximumPitch = 75f)
    {
        if (!float.IsFinite(minimumZoom) || !float.IsFinite(maximumZoom) ||
            minimumZoom < 0.001f || minimumZoom > 1 || maximumZoom < 1 || maximumZoom > 1000)
            throw new ArgumentOutOfRangeException(nameof(minimumZoom), "Zoom range must contain 1 and stay within 0.001–1000.");
        if (!float.IsFinite(minimumPitch) || !float.IsFinite(maximumPitch) ||
            minimumPitch <= 0 || minimumPitch > PixelCamera.DefaultPitch ||
            maximumPitch < PixelCamera.DefaultPitch || maximumPitch >= 90)
            throw new ArgumentOutOfRangeException(nameof(minimumPitch), "Pitch range must contain the default and stay between 0 and 90 degrees.");
        MinimumZoom = minimumZoom;
        MaximumZoom = maximumZoom;
        MinimumPitch = minimumPitch;
        MaximumPitch = maximumPitch;
    }
}

/// <summary>Orthographic camera with optional orbit axes and screen-space pixel snapping.</summary>
public sealed class PixelCamera
{
    public const float DefaultYaw = 38.29016f;
    public const float DefaultPitch = 24.81565f;
    public const float BaseVerticalSize = 13f;
    public const float Distance = 48f;
    public const float NearPlane = 0.1f;
    public const float FarPlane = 128f;
    public static readonly Vector3 DefaultTarget = new(0, 1.8f, 0);

    public CameraSettings Settings { get; }
    public Vector3 Target { get; private set; }
    public float Zoom { get; private set; }
    public float Yaw { get; private set; }
    public float Pitch { get; private set; }
    public bool RotationEnabled { get; private set; }
    public bool TiltEnabled { get; private set; }
    public float WorldUnitsPerPixel => BaseVerticalSize / Zoom / PixelRenderer.InternalHeight;

    public PixelCamera(CameraSettings? settings = null)
    {
        Settings = settings ?? new CameraSettings();
        Reset();
    }

    public void Reset()
    {
        Target = DefaultTarget;
        Zoom = 1;
        Yaw = DefaultYaw;
        Pitch = DefaultPitch;
        RotationEnabled = false;
        TiltEnabled = false;
    }

    public void SetZoom(float zoom)
    {
        RequireFinite(zoom);
        Zoom = Math.Clamp(zoom, Settings.MinimumZoom, Settings.MaximumZoom);
    }

    public void SetRotationEnabled(bool enabled)
    {
        RotationEnabled = enabled;
        if (!enabled)
            Yaw = DefaultYaw;
    }

    public void SetTiltEnabled(bool enabled)
    {
        TiltEnabled = enabled;
        if (!enabled)
            Pitch = DefaultPitch;
    }

    public void SetOrbit(float yaw, float pitch)
    {
        RequireFinite(yaw);
        RequireFinite(pitch);
        if (RotationEnabled)
            Yaw = MathHelper.ToDegrees(MathHelper.WrapAngle(MathHelper.ToRadians(yaw % 360f)));
        if (TiltEnabled)
            Pitch = Math.Clamp(pitch, Settings.MinimumPitch, Settings.MaximumPitch);
    }

    public void SetTarget(Vector3 target)
    {
        RequireFinite(target.X);
        RequireFinite(target.Y);
        RequireFinite(target.Z);
        Target = target;
    }

    public void PanPixels(float right, float up)
    {
        RequireFinite(right);
        RequireFinite(up);
        var (screenRight, screenUp, _) = GetAxes();
        SetTarget(Target + (screenRight * right + screenUp * up) * WorldUnitsPerPixel);
    }

    public Matrix ViewProjection => GetViewProjection(0, 0);

    /// <summary>Render relative to a horizontal world origin while keeping the pixel grid anchored globally.</summary>
    public Matrix GetViewProjection(double originX, double originZ) =>
        BuildViewProjection(originX, originZ, Distance, FarPlane);

    /// <summary>Fit depth planes to the portion of a height range that lies inside the orthographic image.</summary>
    public Matrix GetViewProjectionForHeightRange(double originX, double originZ, float minimumY, float maximumY)
    {
        RequireFinite(minimumY);
        RequireFinite(maximumY);
        if (minimumY > maximumY) throw new ArgumentOutOfRangeException(nameof(minimumY));
        float pitch = MathHelper.ToRadians(Pitch);
        float sin = MathF.Sin(pitch);
        float halfHeight = BaseVerticalSize / Zoom / 2;
        float verticalContribution = halfHeight * MathF.Cos(pitch);
        // World Y = target Y + view-up * cos(pitch) + view-depth * sin(pitch).
        // At shallow pitch the visible ground can extend far behind the legacy eye position.
        float nearestDepth = (maximumY - Target.Y + verticalContribution) / sin;
        float farthestDepth = (minimumY - Target.Y - verticalContribution) / sin;
        const float margin = 4;
        float distance = Math.Max(Distance, nearestDepth + NearPlane + margin);
        float far = Math.Max(FarPlane, distance - farthestDepth + margin);
        return BuildViewProjection(originX, originZ, distance, far);
    }

    private Matrix BuildViewProjection(double originX, double originZ, float distance, float farPlane)
    {
        if (!double.IsFinite(originX) || !double.IsFinite(originZ)) throw new ArgumentOutOfRangeException(nameof(originX));
        RequireFinite(distance);
        RequireFinite(farPlane);
        var (right, up, backward) = GetAxes();
        double pixel = WorldUnitsPerPixel;
        double originRight = originX * right.X + originZ * right.Z;
        double originUp = originX * up.X + originZ * up.Z;
        float x = (float)(Math.Round((originRight + Vector3.Dot(Target, right)) / pixel) * pixel - originRight);
        float y = (float)(Math.Round((originUp + Vector3.Dot(Target, up)) / pixel) * pixel - originUp);
        float z = Vector3.Dot(Target, backward) + distance;
        var view = new Matrix(right.X, up.X, backward.X, 0,
            right.Y, up.Y, backward.Y, 0, right.Z, up.Z, backward.Z, 0,
            -x, -y, -z, 1);
        float height = BaseVerticalSize / Zoom;
        return view * Matrix.CreateOrthographic(height * PixelRenderer.InternalWidth / PixelRenderer.InternalHeight,
            height, NearPlane, farPlane);
    }

    private (Vector3 Right, Vector3 Up, Vector3 Backward) GetAxes()
    {
        float yaw = MathHelper.ToRadians(Yaw);
        float pitch = MathHelper.ToRadians(Pitch);
        var backward = new Vector3(MathF.Sin(yaw) * MathF.Cos(pitch), MathF.Sin(pitch), MathF.Cos(yaw) * MathF.Cos(pitch));
        var right = new Vector3(MathF.Cos(yaw), 0, -MathF.Sin(yaw));
        return (right, Vector3.Cross(backward, right), backward);
    }

    private static void RequireFinite(float value)
    {
        if (!float.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value), "Camera inputs must be finite.");
    }
}
