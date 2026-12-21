using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class MapRoadPlanTests
    {
    [Test] public void StationaryVehicleUsesActualSurveyedRoadAndExteriorApproach(){MapRoadPlanChecks.DriveChecks();}

        [Test] public void RealSurveyedRouteAndNegativeCases()=>MapRoadPlanChecks.Run();
    }
}
