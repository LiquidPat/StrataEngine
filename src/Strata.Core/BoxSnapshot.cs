using System.Numerics;

namespace Strata.Core;

/// <summary>Read-only presentation state for a unit box. The pose uses physics coordinates.</summary>
public readonly record struct BoxSnapshot(int Id, Vector3 Position, Quaternion Orientation, bool Awake);
