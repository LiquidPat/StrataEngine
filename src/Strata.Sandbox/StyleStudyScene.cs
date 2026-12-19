using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Strata.Rendering;
using Strata.Vehicles;

namespace Strata.Sandbox;

/// <summary>Original, hand-arranged forest service area for comparing the two render paths.</summary>
internal sealed class StyleStudyScene : IDisposable
{
    private readonly List<VertexBuffer> buffers = new();
    private readonly List<StyledMesh> instances = new();
    public StyledMesh[] Meshes { get; }
    public RenderMesh[] ClassicMeshes { get; }

    public StyleStudyScene(GraphicsDevice device)
    {
        void Bake(MeshBuilder builder, PixelSurface pattern, bool castsShadow = true) =>
            Add(builder.Vertices.ToArray(), Matrix.Identity, Color.White, pattern, castsShadow);
        void Add(VertexPositionColor[] vertices, Matrix world, Color color, PixelSurface pattern, bool castsShadow = true)
        {
            var buffer = new VertexBuffer(device, VertexPositionColor.VertexDeclaration, vertices.Length, BufferUsage.WriteOnly);
            buffer.SetData(vertices);
            buffers.Add(buffer);
            instances.Add(new StyledMesh(new RenderMesh(buffer, world, color), pattern, castsShadow));
        }

        var grass = new MeshBuilder();
        grass.Box(new Vector3(0, -0.22f, 0), new Vector3(30, 0.44f, 26), new Color(111, 130, 75));
        Bake(grass, PixelSurface.Grass, false);

        var paving = new MeshBuilder();
        paving.Box(new Vector3(4, 0.015f, 3.2f), new Vector3(10, 0.03f, 8), new Color(123, 130, 124));
        paving.Box(new Vector3(4, 0.005f, 10.1f), new Vector3(4, 0.01f, 5.8f), new Color(129, 133, 122));
        Bake(paving, PixelSurface.Paving, false);

        var wood = new MeshBuilder();
        var foliage = new MeshBuilder();
        (float X, float Z, float Height, bool Broadleaf)[] trees =
        [
            (-12, -9, 5.3f, false), (-8.4f, -10.2f, 6.1f, false), (-4.2f, -10, 5.7f, true), (0.4f, -10.3f, 4.7f, false),
            (5.2f, -10, 5.8f, true), (11.6f, -9, 6.2f, false), (-12.3f, -5, 6.4f, true), (-7.8f, -6.3f, 4.8f, false),
            (-10.9f, -1.5f, 5.2f, false), (-6.6f, -1.8f, 4.6f, true), (-12.2f, 3.5f, 5.8f, false), (-8.9f, 5.8f, 5.4f, true),
            (-12.0f, 10.5f, 6.2f, true), (-5.9f, 10.2f, 5.3f, false), (12.1f, -4.8f, 5.4f, false), (12.8f, 0.8f, 6.2f, true),
            (12.3f, 6.5f, 5.6f, false), (11.0f, 11.0f, 4.7f, true), (-2.3f, -6.5f, 4.3f, false), (7.4f, -6.2f, 4.9f, false)
        ];
        for (int i = 0; i < trees.Length; i++)
        {
            var tree = trees[i];
            var root = new Vector3(tree.X, 0, tree.Z);
            var random = new Random(i * 83 + 731);
            wood.Column(root, tree.Height * 0.9f, tree.Height * 0.037f, 0.045f, 7, new Color(103, 78, 55));
            Color dark = tree.Broadleaf ? new(61, 102, 57) : new(41, 81, 64);
            Color light = tree.Broadleaf ? new(95, 133, 67) : new(64, 112, 80);
            for (int layer = 0; layer < 4; layer++)
            {
                float t = layer / 3f;
                float height = tree.Height * (tree.Broadleaf ? 0.44f + t * 0.45f : 0.39f + t * 0.53f);
                float spread = tree.Height * (tree.Broadleaf ? 0.27f * (1 - 0.42f * MathF.Abs(t * 2 - 1)) : 0.29f * (1 - 0.60f * t));
                int lobes = tree.Broadleaf ? 6 : 8;
                for (int lobe = 0; lobe < lobes; lobe++)
                {
                    float angle = lobe * MathHelper.TwoPi / lobes + layer * 1.3f;
                    var center = root + new Vector3(MathF.Cos(angle) * spread * 0.55f, height + (float)random.NextDouble() * 0.18f,
                        MathF.Sin(angle) * spread * 0.55f);
                    float length = spread * (0.57f + (float)random.NextDouble() * 0.39f);
                    foliage.Lobe(center, new Vector3(length, tree.Height * 0.12f, length * 0.83f), random,
                        Color.Lerp(dark, light, t * 0.65f + (float)random.NextDouble() * 0.25f));
                }
            }
            foliage.Lobe(root + Vector3.Up * tree.Height * 0.95f, new Vector3(tree.Height * 0.10f, tree.Height * 0.14f, tree.Height * 0.10f), random, light);
        }
        Bake(wood, PixelSurface.Stone);
        Bake(foliage, PixelSurface.Foliage);

        var stones = new MeshBuilder();
        var bushes = new MeshBuilder();
        Vector3[] rocks = [new(-5, 0.55f, 2.5f), new(-4.2f, 0.4f, 3.8f), new(-6.3f, 0.6f, 1.8f), new(10.3f, 0.42f, -1), new(-3, 0.25f, -3), new(9.8f, 0.22f, 9.5f)];
        for (int i = 0; i < rocks.Length; i++)
        {
            var p = rocks[i];
            stones.Lobe(p, new Vector3(p.Y * 1.9f, p.Y * 1.1f, p.Y * 1.6f), new Random(11 + i), new Color(130, 130, 119));
        }
        Vector2[] shrubs = [new(-11, 0), new(-9, 2), new(-7, 4), new(-4, 6), new(-9, -4), new(-2, -4), new(9, -5), new(11, 4), new(8, 8), new(-6, -8), new(-2, 8)];
        for (int i = 0; i < shrubs.Length; i++)
        {
            var random = new Random(127 + i);
            var p = new Vector3(shrubs[i].X, 0.28f, shrubs[i].Y);
            bushes.Lobe(p, new Vector3(0.65f, 0.4f, 0.55f), random, new Color(95, 126, 62));
            bushes.Lobe(p + new Vector3(0.3f, 0.19f, 0.23f), new Vector3(0.4f, 0.35f, 0.48f), random, new Color(106, 137, 72));
        }
        var grassDetail = new MeshBuilder();
        Vector2[] tufts = [new(-5.4f,-0.6f), new(-4.3f,1.3f), new(-3.2f,2.4f), new(-4.6f,4.7f), new(-7,1), new(-7.3f,1.8f), new(-8.1f,3.8f), new(-2.2f,-1.7f), new(-0.2f,-2.8f), new(-1.1f,5.1f), new(10.2f,1), new(10.4f,6), new(10,7.7f), new(-8,-3), new(-6,-4), new(-10,6)];
        foreach (var tuft in tufts)
        {
            var center = new Vector3(tuft.X, 0.02f, tuft.Y);
            grassDetail.Tuft(center, new Color(126, 145, 83));
            grassDetail.Tuft(center + new Vector3(0.23f, 0, -0.17f), new Color(98, 125, 68));
        }
        Bake(stones, PixelSurface.Stone);
        Bake(bushes, PixelSurface.Foliage);
        Bake(grassDetail, PixelSurface.Foliage, false);

        var structure = new MeshBuilder();
        var roof = new MeshBuilder();
        // An open timber canopy and a compact service cabinet form a small roadside workshop.
        foreach (float x in new[] { 1.2f, 7.8f })
        foreach (float z in new[] { -3.2f, 0.4f })
            structure.Box(new Vector3(x, 1.45f, z), new Vector3(0.2f, 2.9f, 0.2f), new Color(144, 109, 72));
        structure.Box(new Vector3(4.5f, 2.82f, -3.2f), new Vector3(7, 0.22f, 0.24f), new Color(158, 120, 74));
        structure.Box(new Vector3(4.5f, 2.82f, 0.4f), new Vector3(7, 0.22f, 0.24f), new Color(158, 120, 74));
        structure.Box(new Vector3(7.1f, 0.68f, -2.7f), new Vector3(1.1f, 1.36f, 0.65f), new Color(165, 121, 71));
        roof.Box(new Vector3(4.5f, 3.0f, -1.4f), new Vector3(7.5f, 0.16f, 4.3f), new Color(106, 121, 112));
        for (int i = 0; i < 10; i++)
            roof.Box(new Vector3(1.05f + i * 0.76f, 3.10f, -1.4f), new Vector3(0.045f, 0.045f, 4.3f), new Color(132, 145, 136));
        Bake(structure, PixelSurface.Stone);
        Bake(roof, PixelSurface.Plain);

        var shell = new DeformableShell();
        var carVertices = shell.Vertices.ToArray().Select(vertex => new VertexPositionColor(vertex.Position, new Color(vertex.Color))).ToArray();
        var carBuffer = new VertexBuffer(device, VertexPositionColor.VertexDeclaration, carVertices.Length, BufferUsage.WriteOnly);
        carBuffer.SetData(carVertices);
        buffers.Add(carBuffer);
        var wheelVertices = VehicleView.CreateWheel();
        var wheelBuffer = new VertexBuffer(device, VertexPositionColor.VertexDeclaration, wheelVertices.Length, BufferUsage.WriteOnly);
        wheelBuffer.SetData(wheelVertices);
        buffers.Add(wheelBuffer);
        void Car(Vector3 position, float angle, Color color)
        {
            var world = Matrix.CreateRotationY(angle) * Matrix.CreateTranslation(position);
            instances.Add(new StyledMesh(new RenderMesh(carBuffer, world, color), PixelSurface.Plain));
            foreach (var mount in VehicleGeometry.WheelMounts)
            {
                var wheelWorld = Matrix.CreateTranslation((Vector3)mount - Vector3.Up * VehicleGeometry.SuspensionRest) * world;
                instances.Add(new StyledMesh(new RenderMesh(wheelBuffer, wheelWorld, Color.White), PixelSurface.Plain));
            }
        }
        Car(new Vector3(3.1f, 0.66f, 3.3f), MathHelper.ToRadians(-12), new Color(203, 178, 109));
        Car(new Vector3(7.05f, 0.66f, 4.2f), MathHelper.ToRadians(18), new Color(115, 160, 162));

        Meshes = instances.ToArray();
        ClassicMeshes = Meshes.Select(item => item.Mesh).ToArray();
    }

    public void Dispose()
    {
        foreach (var buffer in buffers) buffer.Dispose();
    }

    private sealed class MeshBuilder
    {
        public readonly List<VertexPositionColor> Vertices = new();

        private void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            Vertices.Add(new VertexPositionColor(a, color));
            Vertices.Add(new VertexPositionColor(b, color));
            Vertices.Add(new VertexPositionColor(c, color));
        }

        private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
        {
            Triangle(a, b, c, color);
            Triangle(a, c, d, color);
        }

        public void Box(Vector3 center, Vector3 size, Color color)
        {
            var h = size * 0.5f;
            Vector3 P(float x, float y, float z) => center + new Vector3(x * h.X, y * h.Y, z * h.Z);
            Quad(P(-1,-1,1), P(1,-1,1), P(1,1,1), P(-1,1,1), color);
            Quad(P(1,-1,-1), P(-1,-1,-1), P(-1,1,-1), P(1,1,-1), color);
            Quad(P(-1,-1,-1), P(-1,-1,1), P(-1,1,1), P(-1,1,-1), color);
            Quad(P(1,-1,1), P(1,-1,-1), P(1,1,-1), P(1,1,1), color);
            Quad(P(-1,1,1), P(1,1,1), P(1,1,-1), P(-1,1,-1), color);
            Quad(P(-1,-1,-1), P(1,-1,-1), P(1,-1,1), P(-1,-1,1), color);
        }

        public void Column(Vector3 root, float height, float lower, float upper, int sides, Color color)
        {
            for (int i = 0; i < sides; i++)
            {
                float a = MathHelper.TwoPi * i / sides, b = MathHelper.TwoPi * (i + 1) / sides;
                Vector3 P(float angle, float radius, float y) => root + new Vector3(MathF.Cos(angle) * radius, y, MathF.Sin(angle) * radius);
                Quad(P(a, lower, 0), P(b, lower, 0), P(b, upper, height), P(a, upper, height), color);
                Triangle(root + Vector3.Up * height, P(a, upper, height), P(b, upper, height), color);
            }
        }

        public void Tuft(Vector3 center, Color color)
        {
            for (int blade = 0; blade < 5; blade++)
            {
                float angle = blade * MathHelper.TwoPi / 5;
                Vector3 lean = new(MathF.Cos(angle), 0, MathF.Sin(angle));
                Vector3 across = new(-lean.Z, 0, lean.X);
                Triangle(center + across * 0.035f, center - across * 0.035f,
                    center + lean * 0.12f + Vector3.Up * (0.15f + blade * 0.025f), color);
            }
        }

        public void Lobe(Vector3 center, Vector3 radius, Random random, Color color)
        {
            const int sides = 8;
            var ring = new Vector3[2, sides];
            for (int r = 0; r < 2; r++)
            for (int i = 0; i < sides; i++)
            {
                float angle = MathHelper.TwoPi * i / sides + r * 0.16f;
                float variation = 0.8f + (float)random.NextDouble() * 0.35f;
                float scale = (r == 0 ? 1f : 0.77f) * variation;
                ring[r,i] = center + new Vector3(MathF.Cos(angle) * radius.X * scale,
                    radius.Y * (r == 0 ? -0.25f : 0.44f), MathF.Sin(angle) * radius.Z * scale);
            }
            Vector3 top = center + Vector3.Up * radius.Y;
            Vector3 bottom = center - Vector3.Up * radius.Y * 0.8f;
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                Color shade = Color.Lerp(color, new Color(154, 168, 126), (float)random.NextDouble() * 0.12f);
                Quad(ring[0,i], ring[0,next], ring[1,next], ring[1,i], shade);
                Triangle(ring[1,i], ring[1,next], top, shade);
                Triangle(ring[0,next], ring[0,i], bottom, color);
            }
        }
    }
}
