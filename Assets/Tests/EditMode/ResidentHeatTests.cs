using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentHeatTests
{
    [Test] public void ActualBurningWreckNavigation()=>ResidentHeatChecks.Run();
    [Test] public void SavedMoveOrderReplansSafelyAroundActiveWreck()
    {
        var g=ResidentHeatChecks.WreckDetour();var p=g.camp.people[0];
        for(int i=0;i<30;i++)g.Step(0,0,false,false,false,.05f);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var member=copy.camp.people[0];var blaze=copy.fires[0];
            Assert.True(blaze.Active);Assert.AreEqual(Order.Move,member.order);Assert.AreEqual(p.aimX,member.aimX,.001);Assert.AreEqual(p.aimZ,member.aimZ,.001);
            for(int i=0;i<400&&member.Gap(member.aimX,member.aimZ)>.45f;i++)
            {
                copy.Step(0,0,false,false,false,.05f);
                Assert.GreaterOrEqual(member.Gap(blaze.x,blaze.z),2.849f);
                Assert.False(copy.obstacles.Exists(b=>b.Overlaps(member.x,member.z)));
            }
            Assert.Less(member.Gap(member.aimX,member.aimZ),.45f);
        }
        finally{File.Delete(path);}
    }
}
