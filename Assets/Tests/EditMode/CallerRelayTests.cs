using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class CallerRelayTests
    {
        [Test] public void PhysicalCallAndFairAcoustics()=>CallerRelayChecks.Run();
    }
}
