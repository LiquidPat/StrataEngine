using System.Numerics;

namespace Strata.World;

public readonly record struct RegionId(int X, int Z)
{
    public const int Size = 32;
    public double OriginX => (double)X * Size;
    public double OriginZ => (double)Z * Size;
    public WorldPosition Center => new(OriginX + Size / 2, 0, OriginZ + Size / 2);

    public bool IsWithin(RegionId other, int radius) =>
        Math.Abs((long)X - other.X) <= radius && Math.Abs((long)Z - other.Z) <= radius;

    public override string ToString() => $"({X},{Z})";
}

/// <summary>Global horizontal coordinates retain precision across region changes; physics uses local float coordinates.</summary>
public readonly record struct WorldPosition(double X, float Y, double Z)
{
    public RegionId Region => new(ToRegion(X), ToRegion(Z));

    public Vector3 RelativeTo(RegionId origin) => new((float)(X - origin.OriginX), Y, (float)(Z - origin.OriginZ));

    public static WorldPosition FromLocal(RegionId origin, Vector3 position) =>
        new(origin.OriginX + position.X, position.Y, origin.OriginZ + position.Z);

    private static int ToRegion(double value)
    {
        double region = Math.Floor(value / RegionId.Size);
        if (!double.IsFinite(region) || region < int.MinValue || region > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(value), "Position is outside the representable region grid.");
        return (int)region;
    }
}
