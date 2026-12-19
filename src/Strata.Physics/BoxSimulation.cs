using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using Strata.Core;

namespace Strata.Physics;

/// <summary>Single-threaded rigid-body simulation of unit boxes on a static floor.</summary>
public sealed class BoxSimulation : IDisposable
{
    private readonly BufferPool pool = new();
    private readonly Simulation simulation;
    private readonly TypedIndex boxShape;
    private readonly BodyInertia boxInertia;
    private readonly Dictionary<int, BodyHandle> bodies = new();
    private int nextId;
    private bool disposed;

    public int BoxCount => bodies.Count;
    public int StaticBodyCount => 1;
    public int ShapeCount => 2; // Shared unit box shape and floor shape.

    public BoxSimulation(Vector3 floorSize)
    {
        if (!float.IsFinite(floorSize.X) || !float.IsFinite(floorSize.Y) || !float.IsFinite(floorSize.Z)
            || floorSize.X <= 0 || floorSize.Y <= 0 || floorSize.Z <= 0)
            throw new ArgumentOutOfRangeException(nameof(floorSize));

        simulation = Simulation.Create(pool, new ContactCallbacks(), new GravityCallbacks(), new SolveDescription(8, 1));
        var box = new Box(1, 1, 1);
        boxShape = simulation.Shapes.Add(box);
        boxInertia = box.ComputeInertia(1f);
        var floor = simulation.Shapes.Add(new Box(floorSize.X, floorSize.Y, floorSize.Z));
        simulation.Statics.Add(new StaticDescription(new Vector3(0, -floorSize.Y / 2, 0), floor));
    }

    public int AddBox(Vector3 position, Quaternion orientation, Vector3 velocity = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!IsFinite(position) || !IsFinite(velocity))
            throw new ArgumentException("Box position and velocity must be finite.");
        float lengthSquared = orientation.LengthSquared();
        if (!float.IsFinite(lengthSquared) || lengthSquared < 1e-8f)
            throw new ArgumentOutOfRangeException(nameof(orientation));
        orientation = Quaternion.Normalize(orientation);
        int id = checked(nextId++);
        var description = BodyDescription.CreateDynamic(new RigidPose(position, orientation), new BodyVelocity(velocity),
            boxInertia, new CollidableDescription(boxShape, 0.1f), new BodyActivityDescription(0.01f));
        bodies.Add(id, simulation.Bodies.Add(description));
        return id;
    }

    public bool RemoveBox(int id)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!bodies.Remove(id, out var handle))
            return false;
        simulation.Bodies.Remove(handle);
        return true;
    }

    public void ClearBoxes()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        foreach (var handle in bodies.Values)
            simulation.Bodies.Remove(handle);
        bodies.Clear();
    }

    public void Step(float seconds)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!float.IsFinite(seconds) || seconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(seconds));
        simulation.Timestep(seconds);
    }

    public BoxSnapshot GetBox(int id)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        return ReadBox(id, bodies[id]);
    }

    public int CopySnapshots(Span<BoxSnapshot> destination)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (destination.Length < bodies.Count)
            throw new ArgumentException("Snapshot buffer is too small.", nameof(destination));
        int index = 0;
        foreach (var (id, handle) in bodies)
            destination[index++] = ReadBox(id, handle);
        return index;
    }

    private static bool IsFinite(Vector3 vector) =>
        float.IsFinite(vector.X) && float.IsFinite(vector.Y) && float.IsFinite(vector.Z);

    private BoxSnapshot ReadBox(int id, BodyHandle handle)
    {
        var body = simulation.Bodies.GetBodyReference(handle);
        return new BoxSnapshot(id, body.Pose.Position, body.Pose.Orientation, body.Awake);
    }

    public void Dispose()
    {
        if (disposed)
            return;
        disposed = true;
        simulation.Dispose();
        pool.Clear();
        bodies.Clear();
    }
}
