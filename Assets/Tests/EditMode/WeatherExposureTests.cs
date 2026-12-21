using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class WeatherExposureTests
{
    [Test] public void RainVisualRoofUsesRealShelterAndOtherParcelFootprints()
    {
        var g=new Expedition{X=1,Z=0,scares=false};g.Refresh(true);
        Assert.True(g.RainVisualCovered(1,0));Assert.False(g.RainVisualCovered(8,10));
        var house=g.ByKey(19);g.X=house.x;g.Z=house.z;g.Refresh(true);Assert.True(g.RainVisualCovered(house.x,house.z));
    }

    [Test] public void ActualWinterExposureAndCough(){ExposureStrainChecks.Run();}
    [Test] public void ExposureStrainAndCoughClockPersist()
    {
        var g=ExposureStrainChecks.Outside();g.exposureStrain=73;g.exposureCoughAt=g.MealNow+45;
        string path=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(73,copy.exposureStrain);Assert.That(copy.exposureCoughAt,Is.EqualTo(g.exposureCoughAt).Within(.001f));}
        finally{System.IO.File.Delete(path);}
    }
    [Test] public void ActualWinterRoomPowerAndDrafts(){ColdRoomChecks.Run();}
    [Test] public void WetnessAndChillSurviveReload()
    {
        var g=new Expedition{wetness=68,chill=46};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));
            var saved=SaveSlots.Read(file);Assert.NotNull(saved);
            Assert.AreEqual(68,saved.wetness);
            Assert.AreEqual(46,saved.chill);
            Assert.That(saved.WeatherRecovery,Is.LessThan(1));
        }
        finally{File.Delete(file);}
    }

    [Test] public void ShelterAndWearableGearHaveDifferentEffects()
    {
        var a=new Expedition{X=-90,Z=49,minutes=455,scares=false};
        var b=new Expedition{X=-90,Z=49,minutes=455,scares=false};
        var c=new Expedition{X=0,Z=0,minutes=455,scares=false};
        b.gear[1]=(int)Item.Coat+1;
        a.Advance(90);b.Advance(90);c.Advance(90);
        Assert.That(a.wetness,Is.GreaterThan(55));
        Assert.That(b.wetness,Is.LessThan(28));
        Assert.AreEqual(0,c.wetness);
        Assert.AreEqual(100,a.health);
    }
}
