using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class RaidRecoveryTests
{
    static Expedition Setup()
    {
        var g=new Expedition{scares=true,silence=999,day=2,minutes=750,X=80,Z=80,transmitted=true};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.heat=35;g.camp.nextRaid=2;
        g.camp.sites.Add(new Installation{kind=Facility.Fence,bay=0});
        g.enemies.Add(new Infected(1001,5,15));g.enemies.Add(new Infected(1002,6,-15));g.Refresh(true);return g;
    }
    static Expedition RoundTrip(string path,Expedition g){Assert.True(SaveSlots.Write(path,g));var restored=SaveSlots.Read(path);Assert.NotNull(restored);return restored;}
    [Test] public void PhysicalRaidDamageAndTrackedRepairPersistAcrossSaves()
    {
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var g=Setup();var f=g.camp.At(0);
            for(int i=0;i<45&&!f.raidRecoveryPending;i++)g.Advance(5);
            Assert.True(f.raidRecoveryPending);Assert.True(g.camp.physicalRaid);Assert.False(g.RaidRecoveryActive);
            g=RoundTrip(path,g);Assert.True(g.camp.At(0).raidRecoveryPending);
            Assert.True(g.camp.physicalRaid);Assert.False(g.RaidRecoveryActive);
            foreach(var e in g.enemies)e.hp=0;
            g.Advance(5);g.Progress();Assert.True(g.RaidRecoveryActive);Assert.True(g.TrackRaidRecovery());
            g=RoundTrip(path,g);f=g.camp.At(0);
            Assert.True(g.RaidRecoveryActive);Assert.AreEqual(Expedition.RaidRecoveryTracking,g.tracking);
            Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(f.X,x);Assert.AreEqual(f.Z,z);
            g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
            while(g.bag.Take(Item.Parts)){}while(g.locker.Take(Item.Parts)){}
            Assert.AreEqual("Need scrap",g.Construct(f,"Repair"));
            Assert.True(g.locker.Add(Item.Parts));Assert.AreEqual("Repaired",g.Construct(f,"Repair"));
            g=RoundTrip(path,g);g.Progress();Assert.False(g.RaidRecoveryActive);Assert.AreEqual(1,g.raidRecoveryCompleted);
            Assert.AreEqual(0,g.tracking);Assert.AreEqual(0,g.locker.Count(Item.Parts));
        }
        finally{File.Delete(path);}
    }
    [Test] public void LegacyDamagedFenceWithoutPhysicalMarkerIsNotAnEvent()
    {
        var g=Setup();g.enemies.Clear();g.camp.At(0).hp=10;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try{g=RoundTrip(path,g);g.Progress();Assert.False(g.RaidRecoveryActive);Assert.AreEqual(0,g.raidRecoveryCompleted);}
        finally{File.Delete(path);}
    }
    [Test] public void VietnameseRaidLabelsPreserveSettlementName()
    {
        foreach(string value in new[]{"Raid recovery","RAID RECOVERY","Restore the damaged palisade","Raid recovery needed • Greywood","Palisade restored • Greywood"})
        {Assert.AreEqual(value,FieldLocalization.Translate(value,false));Assert.AreNotEqual(value,FieldLocalization.Translate(value,true));}
        StringAssert.EndsWith("Greywood",FieldLocalization.Translate("Raid recovery needed • Greywood",true));
    }
}
