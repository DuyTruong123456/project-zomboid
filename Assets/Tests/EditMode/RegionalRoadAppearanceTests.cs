using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class RegionalRoadAppearanceTests
    {
        [Test] public void EveryActualRoadModuleUsesBoundedContinuousRegionalPalette()=>RegionalRoadAppearanceChecks.Run();
    }
}
