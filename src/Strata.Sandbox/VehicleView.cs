using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Strata.Rendering;
using Strata.Vehicles;

namespace Strata.Sandbox;

/// <summary>Uploads revised chassis vertices and renders shared wheel meshes through the standard pixel pipeline.</summary>
internal sealed class VehicleView : IDisposable
{
    private readonly GraphicsDevice device;
    private readonly Dictionary<int, ShellBuffer> shells = new();
    private readonly VertexBuffer wheel;
    private readonly List<RenderMesh> meshes = new();
    private readonly List<RenderBox> staticBoxes = new();
    private readonly BoundingFrustum frustum = new(Matrix.Identity);
    private static readonly Color[] Paint = [new(235, 155, 70), new(95, 169, 205), new(195, 95, 90), new(205, 200, 150)];
    public int VisibleVehicles { get; private set; }
    public long MeshUploads { get; private set; }

    public VehicleView(GraphicsDevice device)
    {
        this.device = device;
        VertexPositionColor[] vertices = CreateWheel();
        wheel = new VertexBuffer(device, VertexPositionColor.VertexDeclaration, vertices.Length, BufferUsage.WriteOnly);
        wheel.SetData(vertices);
    }

    public void Render(PixelRenderer renderer, IReadOnlyList<Vehicle> vehicles, IReadOnlyList<RenderBox> track, Matrix viewProjection)
    {
        meshes.Clear();
        staticBoxes.Clear();
        frustum.Matrix = viewProjection;
        foreach (var box in track) staticBoxes.Add(box);
        VisibleVehicles = 0;
        foreach (var car in vehicles)
        {
            var motion = car.Motion;
            Vector3 origin = car.Origin;
            if (!frustum.Intersects(new BoundingSphere(origin, 3f))) continue;
            VisibleVehicles++;
            AddVehicle(car, origin, motion.Orientation, Paint[car.Id % Paint.Length], true);
        }
        renderer.Render(CollectionsMarshal.AsSpan(staticBoxes), CollectionsMarshal.AsSpan(meshes), viewProjection);
    }

    public void RenderInspection(PixelRenderer renderer, Vehicle vehicle, Matrix viewProjection, bool includeWheels)
    {
        meshes.Clear();
        staticBoxes.Clear();
        AddVehicle(vehicle, Vector3.Zero, Quaternion.Identity, Paint[0], includeWheels);
        renderer.Render([], CollectionsMarshal.AsSpan(meshes), viewProjection);
    }

    private void AddVehicle(Vehicle car, Vector3 origin, Quaternion orientation, Color tint, bool includeWheels)
    {
        if (!shells.TryGetValue(car.Id, out var buffer))
        {
            buffer = new ShellBuffer(device, car.Shell.Vertices.Length);
            shells.Add(car.Id, buffer);
        }
        if (buffer.Shell != car.Shell || buffer.Revision != car.Shell.Revision)
        {
            buffer.Upload(car.Shell);
            MeshUploads++;
        }
        Matrix chassis = Matrix.CreateFromQuaternion(orientation) * Matrix.CreateTranslation(origin);
        meshes.Add(new RenderMesh(buffer.Buffer, chassis, tint));
        if (!includeWheels) return;
        for (int i = 0; i < car.Wheels.Length; i++)
        {
            var state = car.Wheels[i];
            float length = state.SuspensionLength > 0 ? state.SuspensionLength : VehicleGeometry.SuspensionRest;
            Vector3 mount = VehicleGeometry.WheelMounts[i];
            Matrix wheelWorld = Matrix.CreateRotationX(state.Spin) * Matrix.CreateRotationY(state.Steering) *
                Matrix.CreateTranslation(mount - Vector3.Up * length) * chassis;
            meshes.Add(new RenderMesh(wheel, wheelWorld, Color.White));
        }
    }

    internal static VertexPositionColor[] CreateWheel()
    {
        var vertices = new List<VertexPositionColor>();
        const int sides = 16;
        float radius = VehicleGeometry.WheelRadius, half = VehicleGeometry.WheelWidth / 2;
        void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            vertices.Add(new VertexPositionColor(a, color));
            vertices.Add(new VertexPositionColor(b, color));
            vertices.Add(new VertexPositionColor(c, color));
        }
        for (int i = 0; i < sides; i++)
        {
            float angle0 = MathHelper.TwoPi * i / sides, angle1 = MathHelper.TwoPi * (i + 1) / sides;
            Vector3 Point(float x, float r, float angle) => new(x, r * MathF.Cos(angle), r * MathF.Sin(angle));
            var a = Point(-half, radius, angle0); var b = Point(half, radius, angle0);
            var c = Point(half, radius, angle1); var d = Point(-half, radius, angle1);
            byte shade = (byte)(48 + 40 * Math.Max(0, MathF.Cos(angle0)));
            Color tread = new(shade, shade, shade);
            Triangle(a, b, c, tread); Triangle(a, c, d, tread);
            foreach (float x in new[] { -half, half })
            {
                var outerA = Point(x, radius, angle0); var outerB = Point(x, radius, angle1);
                var innerA = Point(x, radius * 0.54f, angle0); var innerB = Point(x, radius * 0.54f, angle1);
                var tire = new Color(51, 55, 62);
                Triangle(outerA, outerB, innerB, tire); Triangle(outerA, innerB, innerA, tire);
                Triangle(new Vector3(x, 0, 0), innerA, innerB, new Color(150, 155, 160));
            }
        }
        return vertices.ToArray();
    }

    public void Dispose()
    {
        foreach (var shell in shells.Values) shell.Buffer.Dispose();
        wheel.Dispose();
    }

    private sealed class ShellBuffer
    {
        public DynamicVertexBuffer Buffer { get; }
        public DeformableShell? Shell { get; private set; }
        public int Revision { get; private set; }
        private readonly VertexPositionColor[] staging;

        public ShellBuffer(GraphicsDevice device, int count)
        {
            Buffer = new DynamicVertexBuffer(device, VertexPositionColor.VertexDeclaration, count, BufferUsage.WriteOnly);
            staging = new VertexPositionColor[count];
        }

        public void Upload(DeformableShell shell)
        {
            for (int i = 0; i < staging.Length; i++)
            {
                var vertex = shell.Vertices[i];
                staging[i] = new VertexPositionColor(vertex.Position, new Color(vertex.Color));
            }
            Buffer.SetData(staging, 0, staging.Length, SetDataOptions.Discard);
            Shell = shell;
            Revision = shell.Revision;
        }
    }
}
