using Greywood;
using NUnit.Framework;
public sealed class FootstepSurfaceTests
{
    [Test] public void ActualColdGroundFootstepCue(){FootstepSurfaceChecks.FrostChecks();}
    [Test] public void RealSurfaceAndMovementNoise()=>FootstepSurfaceChecks.Run();
}
