using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class WeatherExposureTests
{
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
