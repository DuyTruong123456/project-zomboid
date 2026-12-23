using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class WorldGeographyTests
    {
        [Test] public void ContinuousRegionalFieldAndActualWorldValidation()=>WorldGeographyChecks.Run();
    }
}
