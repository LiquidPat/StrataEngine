using System.Numerics;
using Strata.Physics;

namespace Strata.Vehicles;

public readonly record struct ShellVertex(Vector3 Position, Vector3 Color);

/// <summary>Subdivided continuous shell with bounded, localized permanent displacement of its vertices.</summary>
public sealed class DeformableShell
{
    public const float MaximumDisplacement = 0.42f;
    private const float ImpactRadius = 1.45f;
    private readonly Vector3[] rest;
    private readonly Vector3[] positions;
    private readonly Vector3[] materials;
    private readonly int[] partIndices;
    private readonly ShellVertex[] vertices;
    private readonly ColliderBox[] bounds = new ColliderBox[VehicleGeometry.ChassisParts.Length];

    public ReadOnlySpan<ShellVertex> Vertices => vertices;
    public ReadOnlySpan<Vector3> RestPositions => rest;
    public ReadOnlySpan<int> PartIndices => partIndices;
    public ReadOnlySpan<ColliderBox> ColliderBounds => bounds;
    public int Revision { get; private set; }
    public int ImpactCount { get; private set; }
    public float MaximumDent { get; private set; }

    public DeformableShell()
    {
        var baseVertices = new List<Vector3>();
        var baseMaterials = new List<Vector3>();
        var indices = new List<int>();
        for (int i = 0; i < VehicleGeometry.ChassisParts.Length; i++)
        {
            var part = VehicleGeometry.ChassisParts[i];
            int index = i;
            Vector3 half = part.Size / 2;
            bool cabin = i == 3;
            Vector3 paint = Vector3.One;
            Vector3 glass = new(0.35f, 0.55f, 0.68f);
            Vector3 Vertex(Vector3 local)
            {
                if (cabin)
                {
                    float height = (local.Y + half.Y) / part.Size.Y;
                    local.X *= 1f - 0.18f * height;
                    local.Z *= 1f - 0.30f * height;
                }
                return part.Center + local;
            }
            void Face(Vector3 start, Vector3 across, Vector3 up, int uSteps, int vSteps, Vector3 color, int end = 0)
            {
                for (int u = 0; u < uSteps; u++)
                for (int v = 0; v < vSteps; v++)
                {
                    Vector3 a = Vertex(start + across * (u / (float)uSteps) + up * (v / (float)vSteps));
                    Vector3 b = Vertex(start + across * ((u + 1f) / uSteps) + up * (v / (float)vSteps));
                    Vector3 c = Vertex(start + across * ((u + 1f) / uSteps) + up * ((v + 1f) / vSteps));
                    Vector3 d = Vertex(start + across * (u / (float)uSteps) + up * ((v + 1f) / vSteps));
                    Vector3 panel = color;
                    if (end != 0 && v == 0) panel *= 0.52f;
                    if (end != 0 && v == 1 && (u == 0 || u == uSteps - 1))
                        panel = end > 0 ? new Vector3(1, 0.95f, 0.7f) : new Vector3(0.8f, 0.18f, 0.16f);
                    foreach (var vertex in new[] { a, b, c, a, c, d })
                    {
                        baseVertices.Add(vertex);
                        baseMaterials.Add(panel);
                        indices.Add(index);
                    }
                }
            }
            Vector3 width = new(part.Size.X, 0, 0), height = new(0, part.Size.Y, 0), length = new(0, 0, part.Size.Z);
            // The neighboring segments share edges. Internal faces are omitted.
            if (i == 0 || cabin) Face(new(-half.X, -half.Y, half.Z), width, height, 4, 2, cabin ? glass : paint, cabin ? 0 : 1);
            if (i == 2 || cabin) Face(new(half.X, -half.Y, -half.Z), -width, height, 4, 2, cabin ? glass : paint, cabin ? 0 : -1);
            Face(new(-half.X, -half.Y, -half.Z), length, height, 4, 2, cabin ? glass : paint);
            Face(new(half.X, -half.Y, half.Z), -length, height, 4, 2, cabin ? glass : paint);
            Face(new(-half.X, half.Y, half.Z), width, -length, 4, 4, paint);
            Face(new(-half.X, -half.Y, -half.Z), width, length, 4, 4, paint * 0.65f);
        }
        rest = baseVertices.ToArray();
        positions = rest.ToArray();
        materials = baseMaterials.ToArray();
        partIndices = indices.ToArray();
        vertices = new ShellVertex[rest.Length];
        Rebuild();
    }

    public bool ApplyImpact(Vector3 localPoint, Vector3 inwardNormal, float normalImpulse, float mass)
    {
        if (!float.IsFinite(normalImpulse) || !float.IsFinite(mass) || mass <= 0 || normalImpulse <= mass * 0.16f ||
            !float.IsFinite(localPoint.LengthSquared()) || !float.IsFinite(inwardNormal.LengthSquared()) || inwardNormal.LengthSquared() < 0.1f)
            return false;
        Vector3 direction = Vector3.Normalize(inwardNormal);
        float magnitude = Math.Min(0.18f, (normalImpulse - mass * 0.16f) / (mass * 4.5f));
        bool changed = false;
        for (int i = 0; i < rest.Length; i++)
        {
            float distance = Vector3.Distance(rest[i], localPoint);
            if (distance >= ImpactRadius) continue;
            float t = 1 - distance / ImpactRadius;
            Vector3 offset = positions[i] - rest[i] + direction * (magnitude * t * t * (3 - 2 * t));
            offset.Y = Math.Clamp(offset.Y, -0.16f, 0.16f);
            float length = offset.Length();
            if (length > MaximumDisplacement) offset *= MaximumDisplacement / length;
            Vector3 next = rest[i] + offset;
            if (Vector3.DistanceSquared(next, positions[i]) <= 1e-10f) continue;
            positions[i] = next;
            changed = true;
        }
        if (changed)
        {
            ImpactCount++;
            Revision++;
            Rebuild();
        }
        return changed;
    }

    private void Rebuild()
    {
        MaximumDent = 0;
        Span<Vector3> minima = stackalloc Vector3[bounds.Length];
        Span<Vector3> maxima = stackalloc Vector3[bounds.Length];
        minima.Fill(new Vector3(float.MaxValue));
        maxima.Fill(new Vector3(float.MinValue));
        for (int i = 0; i < positions.Length; i++)
        {
            int part = partIndices[i];
            minima[part] = Vector3.Min(minima[part], positions[i]);
            maxima[part] = Vector3.Max(maxima[part], positions[i]);
            MaximumDent = Math.Max(MaximumDent, Vector3.Distance(rest[i], positions[i]));
        }
        for (int part = 0; part < bounds.Length; part++)
            bounds[part] = new ColliderBox((minima[part] + maxima[part]) / 2, Vector3.Max(maxima[part] - minima[part], new Vector3(0.05f)));

        var light = Vector3.Normalize(new Vector3(-0.4f, 1, 0.55f));
        for (int i = 0; i < vertices.Length; i += 3)
        {
            Vector3 normal = Vector3.Cross(positions[i + 1] - positions[i], positions[i + 2] - positions[i]);
            float shade = normal.LengthSquared() > 1e-10f ? 0.38f + 0.62f * Math.Max(0, Vector3.Dot(Vector3.Normalize(normal), light)) : 0.38f;
            for (int j = 0; j < 3; j++) vertices[i + j] = new ShellVertex(positions[i + j], materials[i + j] * shade);
        }
    }
}
