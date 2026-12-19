using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Framework.Utilities;
using Strata.Core;

namespace Strata.Rendering;

public sealed class PixelRenderer : IDisposable
{
    public const int InternalWidth = 480;
    public const int InternalHeight = 270;
    public const float MinimumZoom = 0.7f;
    public const float MaximumZoom = 2.5f;
    private static readonly Color Sky = new(19, 26, 38);
    private static readonly Color[] BoxColors = [new(236, 159, 72), new(84, 180, 191), new(199, 101, 98)];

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

    public void Render(ReadOnlySpan<BoxSnapshot> boxes, Vector3 floorSize, float zoom)
    {
        zoom = Math.Clamp(zoom, MinimumZoom, MaximumZoom);
        var view = Matrix.CreateLookAt(new Vector3(15, 13, 19), new Vector3(0, 1.8f, 0), Vector3.Up);
        float verticalSize = 13f / zoom;
        var projection = Matrix.CreateOrthographic(verticalSize * InternalWidth / InternalHeight, verticalSize, 0.1f, 100f);
        var viewProjection = view * projection;

        BeginScene();
        foreach (var box in boxes)
        {
            var world = Matrix.CreateFromQuaternion(box.Orientation) * Matrix.CreateTranslation(box.Position);
            DrawCube(world * viewProjection, BoxColors[box.Id % BoxColors.Length]);
        }
        // Draw the floor last so correct occlusion relies on the depth buffer.
        var floor = Matrix.CreateScale(floorSize) * Matrix.CreateTranslation(0, -floorSize.Y / 2, 0);
        DrawCube(floor * viewProjection, new Color(90, 116, 113));
        EndScene();
        PresentPixels();
    }

    /// <summary>GPU readback probe for the exact shader, depth target and integer point upscale.</summary>
    public void VerifyRenderPath()
    {
        var viewProjection = Matrix.CreateLookAt(new Vector3(0, 0, 10), Vector3.Zero, Vector3.Up)
            * Matrix.CreateOrthographic(4f * InternalWidth / InternalHeight, 4f, 0.1f, 100f);
        BeginScene();
        // The red box is closer; green is drawn later and remains visible on its right edge.
        DrawCube(Matrix.CreateTranslation(-0.2f, 0, 2) * viewProjection, Color.Red);
        DrawCube(Matrix.CreateTranslation(0.2f, 0, 0) * viewProjection, Color.Lime);
        EndScene();
        var internalPixels = new Color[InternalWidth * InternalHeight];
        target.GetData(internalPixels);
        int center = InternalHeight / 2 * InternalWidth + InternalWidth / 2;
        RequireColor(internalPixels[center], new Color(204, 0, 0), "near box wins depth test");
        RequireColor(internalPixels[center + 33], new Color(0, 204, 0), "far box and HLSL palette");
        RequireColor(internalPixels[0], Sky, "render target clear");

        PresentPixels();
        var parameters = device.PresentationParameters;
        int width = parameters.BackBufferWidth;
        int height = parameters.BackBufferHeight;
        var output = new Color[width * height];
        device.GetBackBufferData(output);
        int scale = OutputArea.Width / InternalWidth;
        if (scale < 1 || OutputArea.Width != InternalWidth * scale || OutputArea.Height != InternalHeight * scale)
            throw new InvalidOperationException("Render probe requires an integer upscale or 1:1 output.");

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color expected = OutputArea.Contains(x, y)
                    ? internalPixels[(y - OutputArea.Y) / scale * InternalWidth + (x - OutputArea.X) / scale]
                    : Color.Black;
                Color actual = output[y * width + x];
                if (!ColorsMatch(actual, expected))
                    throw new InvalidOperationException($"Point-scaled output ({x}, {y}): expected {expected}, read {actual}.");
            }
        }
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

    private void DrawCube(Matrix transform, Color tint)
    {
        transformParameter.SetValue(transform);
        tintParameter.SetValue(tint.ToVector4());
        foreach (var pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            device.DrawPrimitives(PrimitiveType.TriangleList, 0, 12);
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
        float scale = Math.Min((float)width / InternalWidth, (float)height / InternalHeight);
        if (scale >= 1)
            scale = MathF.Floor(scale);
        int outputWidth = Math.Clamp((int)(InternalWidth * scale), 1, width);
        int outputHeight = Math.Clamp((int)(InternalHeight * scale), 1, height);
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
