using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentRainRestTests
{
    [Test] public void ActualDryWinterIdleResidentSeeksRealRoof()=>ResidentRainRestChecks.ColdRestChecks();
    [Test] public void ActualShelterPreferenceDuringRain()=>ResidentRainRestChecks.Run();
    [Test] public void LoadedIdleResidentRecomputesRealRainRoute()
    {
        var g=ResidentRainRestChecks.ExposedBunk();
        for(int i=0;i<70;i++)g.Step(0,0,false,false,false,.05f);
        var p=g.camp.people[0];string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var member=copy.camp.people[0];
            Assert.AreEqual(p.x,member.x,.001);Assert.AreEqual(p.z,member.z,.001);Assert.AreEqual(Duty.Rest,member.job);
            Assert.False(member.rainRestGoal,"transient route must not become durable order");
            for(int i=0;i<450;i++)
            {
                float x=member.x,z=member.z;copy.Step(0,0,false,false,false,.05f);
                Assert.Less(member.Gap(x,z),.25f);Assert.False(copy.obstacles.Exists(b=>b.Overlaps(member.x,member.z)));
            }
            Assert.True(copy.shelter.Contains(member.x,member.z));Assert.AreEqual("Sheltering from rain",member.activity);
        }
        finally{File.Delete(path);}
    }
    [Test] public void VietnameseWeatherRestLabels()
    {
        Assert.AreEqual("Đang trú mưa",FieldLocalization.Translate("Sheltering from rain",true));
        Assert.AreEqual("Đang tìm nơi trú mưa",FieldLocalization.Translate("Seeking shelter from rain",true));
    }
}
