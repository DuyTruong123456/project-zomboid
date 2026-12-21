using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class MapRoadPlanTests
    {
        [Test] public void RealSurveyedRouteAndNegativeCases()=>MapRoadPlanChecks.Run();
    }
}
