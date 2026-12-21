using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class StairTrafficTests
{
    [Test] public void ActualOpposingQueues()=>StairTrafficChecks.Run();
    [Test] public void SaveWhileInfectedClimbingAndCompanionYields()
    {
        var g=StairTrafficChecks.MercyOpposed();
        for(int i=0;i<20;i++)g.Step(0,0,false,false,false,.05f);
        Assert.True(g.enemies[0].stair.InFlight);Assert.False(g.camp.people[0].stair.InFlight);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var e=copy.enemies[0];var p=copy.camp.people[0];
            Assert.True(e.stair.InFlight);Assert.AreEqual(g.enemies[0].stair.progress,e.stair.progress,.001);
            Assert.AreEqual(g.camp.people[0].x,p.x,.001);Assert.AreEqual(g.camp.people[0].z,p.z,.001);
            for(int i=0;i<600&&(e.stair.Active||p.stair.Active);i++)
            {
                copy.Step(0,0,false,false,false,.05f);
                Assert.False(e.stair.InFlight&&p.stair.InFlight);
            }
            Assert.AreEqual(copy.ByKey(Parcel.Mercy).above.Level,e.level);Assert.Zero(p.level);
            Assert.False(e.stair.Active);Assert.False(p.stair.Active);
        }
        finally{File.Delete(path);}
    }
    [Test] public void LocalizedStairWaitNotice()
    {
        Assert.AreEqual("Chờ cầu thang thông thoáng • lùi lại",FieldLocalization.Translate("Wait for the stair flight to clear • step back",true));
    }
}
