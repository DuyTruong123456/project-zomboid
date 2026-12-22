using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class VehicleRainExposureTests
    {
        [Test] public void ActualInfectedFrostGripOnPhysicalTerrain()=>FrostGripChecks.InfectedGrip();
    [Test] public void ActualWinterFrostBraking(){FrostGripChecks.Run();}
    [Test] public void RealTankLeakRateAndRepair()=>VehicleRainChecks.LeakChecks();
    [Test] public void ActualLateRainBodyWearSurvivesSave()
    {
        VehicleRainChecks.BodyWeatherChecks();var g=VehicleRainChecks.AgedBody();var v=g.Car;
        string path=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.NotNull(copy.Car);
            Assert.AreEqual(v.bodyWeatherDamage,copy.Car.bodyWeatherDamage);Assert.AreEqual(v.bodyWeatherMinutes,copy.Car.bodyWeatherMinutes,.001f);
            Assert.AreEqual(v.parts[(int)CarPart.Body],copy.Car.parts[(int)CarPart.Body]);
        }
        finally{System.IO.File.Delete(path);}
    }
    [Test] public void ActualGlazingWeatherRepairAndSound()=>VehicleRainChecks.Run();
    }
}
