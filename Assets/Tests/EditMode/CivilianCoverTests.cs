using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class CivilianCoverTests
    {
        [Test] public void LocalCoverAndPriorities()=>CivilianCoverChecks.Run();
    }
}
