using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Strata.Rendering;

public enum PixelSurface { Plain, Grass, Foliage, Paving, Stone }

public readonly record struct StyledMesh(RenderMesh Mesh, PixelSurface Surface, bool CastsShadow = true);

/// <summary>Experimental directional light and material pass for bounded, local 3D scenes.</summary>
public sealed class PixelStylePass : IDisposable
{
    public const int ShadowSize = 1024;
    private readonly GraphicsDevice device;
    private readonly Effect effect;
    private readonly RenderTarget2D shadow;

    public PixelStylePass(GraphicsDevice device, Effect effect)
    {
        this.device = device;
        this.effect = effect;
        shadow = new RenderTarget2D(device, ShadowSize, ShadowSize, false, SurfaceFormat.Color,
            DepthFormat.Depth24, 0, RenderTargetUsage.PreserveContents);
    }

    internal void RenderShadow(ReadOnlySpan<StyledMesh> meshes, Matrix lightViewProjection)
    {
        // Release the previous frame's shader resource before writing to it again.
        device.Textures[0] = null;
        device.SetRenderTarget(shadow);
        device.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Color.White, 1, 0);
        device.BlendState = BlendState.Opaque;
        device.DepthStencilState = DepthStencilState.Default;
        device.RasterizerState = RasterizerState.CullNone;
        effect.CurrentTechnique = effect.Techniques["ShadowDepth"];
        effect.Parameters["LightViewProjection"].SetValue(lightViewProjection);
        foreach (var item in meshes)
        {
            if (!item.CastsShadow) continue;
            effect.Parameters["World"].SetValue(item.Mesh.World);
            Draw(item.Mesh);
        }
        device.SetVertexBuffer(null);
        device.SetRenderTarget(null);
    }

    internal void RenderScene(ReadOnlySpan<StyledMesh> meshes, Matrix viewProjection, Matrix lightViewProjection,
        Vector3 cameraDirection, Vector3 lightDirection, bool shadows)
    {
        effect.CurrentTechnique = effect.Techniques["PixelStyle"];
        effect.Parameters["ViewProjection"].SetValue(viewProjection);
        effect.Parameters["LightViewProjection"].SetValue(lightViewProjection);
        effect.Parameters["CameraDirection"].SetValue(Vector3.Normalize(cameraDirection));
        effect.Parameters["LightDirection"].SetValue(Vector3.Normalize(lightDirection));
        effect.Parameters["ShadowTexture"].SetValue(shadow);
        effect.Parameters["ShadowEnabled"].SetValue(shadows ? 1f : 0f);
        foreach (var item in meshes)
        {
            effect.Parameters["World"].SetValue(item.Mesh.World);
            effect.Parameters["Tint"].SetValue(item.Mesh.Tint.ToVector4());
            effect.Parameters["SurfacePattern"].SetValue((float)item.Surface);
            Draw(item.Mesh);
        }
    }

    private void Draw(RenderMesh mesh)
    {
        device.SetVertexBuffer(mesh.Buffer);
        foreach (var pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            device.DrawPrimitives(PrimitiveType.TriangleList, 0, mesh.Buffer.VertexCount / 3);
        }
    }

    public void Dispose() => shadow.Dispose();
}
