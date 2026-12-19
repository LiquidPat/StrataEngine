using System.Numerics;
using BepuPhysics;
using BepuUtilities;

namespace Strata.Physics;

internal struct GravityCallbacks : IPoseIntegratorCallbacks
{
    private Vector3Wide gravityDelta;

    public AngularIntegrationMode AngularIntegrationMode => AngularIntegrationMode.Nonconserving;
    public bool AllowSubstepsForUnconstrainedBodies => false;
    public bool IntegrateVelocityForKinematics => false;

    public void Initialize(Simulation simulation) { }

    public void PrepareForIntegration(float dt)
    {
        gravityDelta = Vector3Wide.Broadcast(new Vector3(0, -9.81f * dt, 0));
    }

    public void IntegrateVelocity(Vector<int> bodyIndices, Vector3Wide position, QuaternionWide orientation,
        BodyInertiaWide localInertia, Vector<int> integrationMask, int workerIndex, Vector<float> dt,
        ref BodyVelocityWide velocity)
    {
        velocity.Linear += gravityDelta;
    }
}
