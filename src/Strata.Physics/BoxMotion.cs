using System.Numerics;

namespace Strata.Physics;

public readonly record struct BoxMotion(Vector3 Position, Quaternion Orientation, Vector3 LinearVelocity,
    Vector3 AngularVelocity, bool Awake);
