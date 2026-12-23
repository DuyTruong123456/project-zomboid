using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class RegionalRoadIntersectionTests
    {
        [Test] public void ExactActualStreetIntersectionSpans()=>RegionalRoadIntersectionChecks.Run();
    }
}
