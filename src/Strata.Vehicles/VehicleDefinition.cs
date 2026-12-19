using System.Numerics;
using Strata.Physics;

namespace Strata.Vehicles;

public static class RoadSurfaces
{
    public static readonly SurfaceMaterial Asphalt = new("asphalt", 1f);
    public static readonly SurfaceMaterial Gravel = new("gravel", 0.55f);
    public static readonly SurfaceMaterial Ice = new("ice", 0.18f);
}

public sealed record VehicleDefinition(float BaseMass = 1100, float PayloadMass = 150,
    Vector3 PayloadPosition = default, float TireGrip = 1, float DriveForce = 8000, float BrakeForce = 16000)
{
    public float Mass => BaseMass + PayloadMass;

    internal void Validate()
    {
        if (!float.IsFinite(BaseMass) || BaseMass < 300 || BaseMass > 5000 || !float.IsFinite(PayloadMass) || PayloadMass < 0 || PayloadMass > 1500 ||
            !float.IsFinite(TireGrip) || TireGrip <= 0 || TireGrip > 2 || !float.IsFinite(DriveForce) || DriveForce <= 0 ||
            !float.IsFinite(BrakeForce) || BrakeForce <= 0)
            throw new ArgumentOutOfRangeException(nameof(BaseMass), "Invalid vehicle mass, tire or power parameters.");
        // The small payload volume must be inside either the base or the cabin.
        var half = new Vector3(0.1f);
        if (!VehicleGeometry.ContainsPayload(PayloadPosition, half))
            throw new ArgumentOutOfRangeException(nameof(PayloadPosition));
    }
}

public readonly record struct VehicleInput(float Throttle, float Steering, float Brake)
{
    internal VehicleInput Clamped()
    {
        if (!float.IsFinite(Throttle) || !float.IsFinite(Steering) || !float.IsFinite(Brake))
            throw new ArgumentException("Vehicle inputs must be finite.");
        return new VehicleInput(Math.Clamp(Throttle, -1, 1), Math.Clamp(Steering, -1, 1), Math.Clamp(Brake, 0, 1));
    }
}
