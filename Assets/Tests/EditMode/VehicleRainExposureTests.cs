using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class VehicleRainExposureTests
    {
        [Test] public void ActualWinterFrostBraking(){FrostGripChecks.Run();}
    [Test] public void ActualGlazingWeatherRepairAndSound()=>VehicleRainChecks.Run();
    }
}
