using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class FollowerBreakTests
    {
        [Test] public void ActualRestAndInterruptions()=>FollowerBreakChecks.Run();
    }
}
