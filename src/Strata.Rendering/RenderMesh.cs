using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Strata.Rendering;

/// <summary>Triangle-list mesh instance owned by the caller, using the same position/color shader as boxes.</summary>
public readonly record struct RenderMesh(VertexBuffer Buffer, Matrix World, Color Tint);
