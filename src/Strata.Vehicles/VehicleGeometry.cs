using System.Numerics;
using Strata.Physics;

namespace Strata.Vehicles;

public static class VehicleGeometry
{
    public const float WheelRadius = 0.32f;
    public const float WheelWidth = 0.28f;
    public const float SuspensionRest = 0.43f;
    public const float SuspensionDroop = 0.60f;
    public const float MaximumSteering = 0.52f;
    private static readonly ColliderBox[] Parts =
    [
        new(new Vector3(0, 0, 1.6f), new Vector3(1.84f, 0.62f, 1.0f)),
        new(new Vector3(0, 0, 0), new Vector3(1.84f, 0.62f, 2.2f)),
        new(new Vector3(0, 0, -1.6f), new Vector3(1.84f, 0.62f, 1.0f)),
        new(new Vector3(0, 0.585f, -0.25f), new Vector3(1.58f, 0.55f, 2.0f))
    ];
    private static readonly Vector3[] Mounts =
    [new(-0.88f, 0, 1.35f), new(0.88f, 0, 1.35f), new(-0.88f, 0, -1.35f), new(0.88f, 0, -1.35f)];

    public static ReadOnlySpan<ColliderBox> ChassisParts => Parts;
    public static ReadOnlySpan<Vector3> WheelMounts => Mounts;

    internal static bool ContainsPayload(Vector3 point, Vector3 half)
    {
        if (!float.IsFinite(point.X) || !float.IsFinite(point.Y) || !float.IsFinite(point.Z)) return false;
        // The base is continuous across the front, center and rear collision children.
        var baseExtent = new Vector3(0.92f, 0.31f, 2.1f);
        Vector3 absolute = Vector3.Abs(point) + half;
        if (absolute.X <= baseExtent.X && absolute.Y <= baseExtent.Y && absolute.Z <= baseExtent.Z) return true;
        var cabin = Parts[3];
        absolute = Vector3.Abs(point - cabin.Center) + half;
        Vector3 extent = cabin.Size / 2;
        return absolute.X <= extent.X && absolute.Y <= extent.Y && absolute.Z <= extent.Z;
    }

    internal static MassBox[] MassParts(VehicleDefinition definition)
    {
        MassBox[] parts = new MassBox[Parts.Length + (definition.PayloadMass > 0 ? 1 : 0)];
        float[] fractions = [0.2f, 0.4f, 0.2f, 0.2f];
        for (int i = 0; i < Parts.Length; i++) parts[i] = new MassBox(Parts[i], definition.BaseMass * fractions[i]);
        if (definition.PayloadMass > 0)
            parts[^1] = new MassBox(new ColliderBox(definition.PayloadPosition, new Vector3(0.2f)), definition.PayloadMass);
        return parts;
    }
}
