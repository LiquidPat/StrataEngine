using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using Strata.Core;

namespace Strata.Physics;

/// <summary>Single-threaded rigid-body simulation of unit boxes and static box colliders.</summary>
public sealed class BoxSimulation : IDisposable
{
    private readonly BufferPool pool = new();
    private readonly Simulation simulation;
    private readonly TypedIndex boxShape;
    private readonly BodyInertia boxInertia;
    private readonly Dictionary<int, BodyHandle> bodies = new();
    private readonly Dictionary<Vector3, TypedIndex> staticShapes = new();
    private int staticBodyCount;
    private int nextId;
    private bool disposed;

    public int BoxCount => bodies.Count;
    public int StaticBodyCount => staticBodyCount;
    public int ShapeCount => 1 + staticShapes.Count;

    public BoxSimulation()
    {
        simulation = Simulation.Create(pool, new ContactCallbacks(), new GravityCallbacks(), new SolveDescription(8, 1));
        var box = new Box(1, 1, 1);
        boxShape = simulation.Shapes.Add(box);
        boxInertia = box.ComputeInertia(1f);
    }

    public BoxSimulation(Vector3 floorSize) : this()
    {
        try { AddStaticBox(new Vector3(0, -floorSize.Y / 2, 0), floorSize); }
        catch { Dispose(); throw; }
    }

    public void AddStaticBox(Vector3 position, Vector3 size)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!IsFinite(position) || !IsFinite(size) || size.X <= 0 || size.Y <= 0 || size.Z <= 0)
            throw new ArgumentOutOfRangeException(nameof(size));
        if (!staticShapes.TryGetValue(size, out var shape))
        {
            shape = simulation.Shapes.Add(new Box(size.X, size.Y, size.Z));
            staticShapes.Add(size, shape);
        }
        simulation.Statics.Add(new StaticDescription(position, shape));
        staticBodyCount++;
    }

    public int AddBox(Vector3 position, Quaternion orientation, Vector3 velocity = default) =>
        AddBox(new BoxMotion(position, orientation, velocity, Vector3.Zero, true));

    public int AddBox(BoxMotion motion)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!IsFinite(motion.Position) || !IsFinite(motion.LinearVelocity) || !IsFinite(motion.AngularVelocity))
            throw new ArgumentException("Box position and velocity must be finite.");
        float lengthSquared = motion.Orientation.LengthSquared();
        if (!float.IsFinite(lengthSquared) || lengthSquared < 1e-8f)
            throw new ArgumentOutOfRangeException(nameof(motion));
        int id = checked(nextId++);
        var description = BodyDescription.CreateDynamic(new RigidPose(motion.Position, Quaternion.Normalize(motion.Orientation)),
            new BodyVelocity(motion.LinearVelocity, motion.AngularVelocity),
            boxInertia, new CollidableDescription(boxShape, 0.1f), new BodyActivityDescription(0.01f));
        var handle = simulation.Bodies.Add(description);
        bodies.Add(id, handle);
        if (!motion.Awake)
        {
            var body = simulation.Bodies.GetBodyReference(handle);
            body.Awake = false;
        }
        return id;
    }

    public BoxMotion GetMotion(int id)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var body = simulation.Bodies.GetBodyReference(bodies[id]);
        return new BoxMotion(body.Pose.Position, body.Pose.Orientation, body.Velocity.Linear, body.Velocity.Angular, body.Awake);
    }

    public void SetLinearVelocity(int id, Vector3 velocity)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!IsFinite(velocity))
            throw new ArgumentException("Velocity must be finite.", nameof(velocity));
        var body = simulation.Bodies.GetBodyReference(bodies[id]);
        body.Awake = true;
        body.Velocity.Linear = velocity;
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
