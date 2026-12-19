using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Framework.Utilities;

namespace Strata.Rendering;

public sealed class PixelRenderer : IDisposable
{
    public const int InternalWidth = 480;
    public const int InternalHeight = 270;
    private static readonly Color Sky = new(19, 26, 38);

    private readonly GraphicsDevice device;
    private readonly Effect effect;
    private readonly EffectParameter transformParameter;
    private readonly EffectParameter tintParameter;
    private readonly RenderTarget2D target;
    private readonly SpriteBatch spriteBatch;
    private readonly VertexBuffer cube;

    public GraphicsBackend Backend { get; }
    public string AdapterDescription => device.Adapter.Description;
    public int AdapterVendorId => device.Adapter.VendorId;
    public int AdapterDeviceId => device.Adapter.DeviceId;
    public Rectangle OutputArea { get; private set; }

    public PixelRenderer(GraphicsDevice device, Effect effect)
    {
        this.device = device;
        this.effect = effect;
        Backend = RequireDirectX12(device);

        transformParameter = effect.Parameters["WorldViewProjection"]
            ?? throw new InvalidOperationException("PixelScene effect has no WorldViewProjection parameter.");
        tintParameter = effect.Parameters["Tint"]
            ?? throw new InvalidOperationException("PixelScene effect has no Tint parameter.");
        target = new RenderTarget2D(device, InternalWidth, InternalHeight, false, SurfaceFormat.Color,
            DepthFormat.Depth24, 0, RenderTargetUsage.PreserveContents);
        spriteBatch = new SpriteBatch(device);
        var vertices = CreateCubeVertices();
        cube = new VertexBuffer(device, VertexPositionColor.VertexDeclaration, vertices.Length, BufferUsage.WriteOnly);
        cube.SetData(vertices);
    }

    public static GraphicsBackend RequireDirectX12(GraphicsDevice device)
    {
        var handles = device.GetNativeHandles();
        if (handles.Backend != GraphicsBackend.DirectX12 || handles.LogicalDevice == 0 || handles.PhysicalDevice == 0 || handles.Queue == 0)
            throw new InvalidOperationException($"DX12 device, adapter and queue required. Actual backend: {handles.Backend}.");
        return handles.Backend;
    }

    public void Render(ReadOnlySpan<RenderBox> boxes, Matrix viewProjection) => Render(boxes, [], viewProjection);

    public void Render(ReadOnlySpan<RenderBox> boxes, ReadOnlySpan<RenderMesh> meshes, Matrix viewProjection)
    {
        BeginScene();
        foreach (var box in boxes)
            DrawGeometry(box.World * viewProjection, box.Tint, 12);
        foreach (var mesh in meshes)
        {
            device.SetVertexBuffer(mesh.Buffer);
            DrawGeometry(mesh.World * viewProjection, mesh.Tint, mesh.Buffer.VertexCount / 3);
        }
        EndScene();
        PresentPixels();
    }

    public void RenderStyled(PixelStylePass style, ReadOnlySpan<StyledMesh> meshes, Matrix viewProjection,
        Matrix lightViewProjection, Vector3 cameraDirection, Vector3 lightDirection, bool shadows = true)
    {
        style.RenderShadow(meshes, lightViewProjection);
        BeginScene();
        style.RenderScene(meshes, viewProjection, lightViewProjection, cameraDirection, lightDirection, shadows);
        EndScene();
        PresentPixels();
    }

    /// <summary>GPU readback probe for the production shader, depth target and point scaling.</summary>
    public void VerifyRenderPath()
    {
        var viewProjection = Matrix.CreateLookAt(new Vector3(0, 0, 10), Vector3.Zero, Vector3.Up)
            * Matrix.CreateOrthographic(4f * InternalWidth / InternalHeight, 4f, 0.1f, 100f);
        // The red box is closer; green is drawn later and remains visible on its right edge.
        Render([new(Matrix.CreateTranslation(-0.2f, 0, 2), Color.Red),
            new(Matrix.CreateTranslation(0.2f, 0, 0), Color.Lime)], viewProjection);
        var internalPixels = ReadScene();
        int center = InternalHeight / 2 * InternalWidth + InternalWidth / 2;
        RequireColor(internalPixels[center], new Color(204, 0, 0), "near box wins depth test");
        RequireColor(internalPixels[center + 33], new Color(0, 204, 0), "far box and HLSL palette");
        RequireColor(internalPixels[0], Sky, "render target clear");

        var parameters = device.PresentationParameters;
        int width = parameters.BackBufferWidth;
        int height = parameters.BackBufferHeight;
        var output = new Color[width * height];
        device.GetBackBufferData(output);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color expected = OutputArea.Contains(x, y)
                    ? internalPixels[((2 * (y - OutputArea.Y) + 1) * InternalHeight / (2 * OutputArea.Height)) * InternalWidth
                      + (2 * (x - OutputArea.X) + 1) * InternalWidth / (2 * OutputArea.Width)]
                    : Color.Black;
                Color actual = output[y * width + x];
                if (!ColorsMatch(actual, expected))
                    throw new InvalidOperationException($"Point-scaled output ({x}, {y}): expected {expected}, read {actual}.");
            }
        }
    }

    public Color[] ReadScene()
    {
        var pixels = new Color[InternalWidth * InternalHeight];
        target.GetData(pixels);
        return pixels;
    }

    public void SaveScene(string path)
    {
        using var stream = File.Create(path);
        target.SaveAsPng(stream, InternalWidth, InternalHeight);
    }

    private static void RequireColor(Color actual, Color expected, string check)
    {
        if (!ColorsMatch(actual, expected))
            throw new InvalidOperationException($"{check}: expected {expected}, read {actual}.");
    }

    private static bool ColorsMatch(Color actual, Color expected) =>
        Math.Abs(actual.R - expected.R) <= 1 && Math.Abs(actual.G - expected.G) <= 1 && Math.Abs(actual.B - expected.B) <= 1;

    private void BeginScene()
    {
        device.SetRenderTarget(target);
        device.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Sky, 1f, 0);
        device.BlendState = BlendState.Opaque;
        device.DepthStencilState = DepthStencilState.Default;
        device.RasterizerState = RasterizerState.CullNone;
        device.SetVertexBuffer(cube);
    }

    private void DrawGeometry(Matrix transform, Color tint, int triangles)
    {
        transformParameter.SetValue(transform);
        tintParameter.SetValue(tint.ToVector4());
        foreach (var pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            device.DrawPrimitives(PrimitiveType.TriangleList, 0, triangles);
        }
    }

    private void EndScene()
    {
        device.SetVertexBuffer(null);
        device.SetRenderTarget(null);
    }

    private void PresentPixels()
    {
        var parameters = device.PresentationParameters;
        int width = parameters.BackBufferWidth;
        int height = parameters.BackBufferHeight;
        OutputArea = CalculateOutputArea(width, height);
        device.Clear(Color.Black);
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.PointClamp,
            DepthStencilState.None, RasterizerState.CullNone);
        spriteBatch.Draw(target, OutputArea, Color.White);
        spriteBatch.End();
    }

    public static Rectangle CalculateOutputArea(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        int scale = Math.Min(width / InternalWidth, height / InternalHeight);
        int outputWidth = scale >= 1 ? InternalWidth * scale : (int)Math.Min(width, (long)height * InternalWidth / InternalHeight);
        int outputHeight = scale >= 1 ? InternalHeight * scale : (int)Math.Min(height, (long)width * InternalHeight / InternalWidth);
        outputWidth = Math.Max(1, outputWidth);
        outputHeight = Math.Max(1, outputHeight);
        return new Rectangle((width - outputWidth) / 2, (height - outputHeight) / 2, outputWidth, outputHeight);
    }

    private static VertexPositionColor[] CreateCubeVertices()
    {
        const float h = 0.5f;
        var vertices = new List<VertexPositionColor>(36);
        void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, byte shade)
        {
            Color color = new(shade, shade, shade);
            foreach (var point in new[] { a, b, c, a, c, d })
                vertices.Add(new VertexPositionColor(point, color));
        }
        Face(new(-h, -h, h), new(h, -h, h), new(h, h, h), new(-h, h, h), 192);
        Face(new(h, -h, -h), new(-h, -h, -h), new(-h, h, -h), new(h, h, -h), 128);
        Face(new(-h, -h, -h), new(-h, -h, h), new(-h, h, h), new(-h, h, -h), 145);
        Face(new(h, -h, h), new(h, -h, -h), new(h, h, -h), new(h, h, h), 160);
        Face(new(-h, h, h), new(h, h, h), new(h, h, -h), new(-h, h, -h), 255);
        Face(new(-h, -h, -h), new(h, -h, -h), new(h, -h, h), new(-h, -h, h), 95);
        return vertices.ToArray();
    }

    public void Dispose()
    {
        cube.Dispose();
        spriteBatch.Dispose();
        target.Dispose();
    }
}
