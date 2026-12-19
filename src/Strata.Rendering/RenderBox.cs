using Microsoft.Xna.Framework;

namespace Strata.Rendering;

/// <summary>A unit cube with a world transform and shader tint, independent of simulation state.</summary>
public readonly record struct RenderBox(Matrix World, Color Tint);
