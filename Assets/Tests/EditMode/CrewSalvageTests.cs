using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class CrewSalvageTests
{
    [Test] public void CargoAndConsumedCachePersistThroughReload()
    {
        var g=new Expedition{X=6,Z=1,Open=true,minutes=700,scares=false};
        g.camp.claimed=true;g.camp.nextRaid=99;
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);
        var p=g.camp.people[6];p.x=5.4f;p.z=.3f;p.seen=p.joined=true;p.job=Duty.Scavenger;
        p.salvageRun=2;g.Refresh(true);g.Travel(0);
        for(int i=0;i<400 && p.salvageLoad==0;i++)g.Step(0,0,false,false,false,.05f);
        Assert.AreEqual(2,p.salvageLoad);Assert.False(g.CacheAvailable(1));Assert.AreEqual(0,g.locker.Count(Item.Parts));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var saved=SaveSlots.Read(file);Assert.NotNull(saved);
            var worker=saved.camp.people[6];
            Assert.AreEqual(2,worker.salvageLoad);Assert.False(saved.CacheAvailable(1));
            for(int i=0;i<400 && worker.salvageLoad>0;i++)saved.Step(0,0,false,false,false,.05f);
            Assert.AreEqual(0,worker.salvageLoad);Assert.AreEqual(4,saved.locker.Count(Item.Parts));Assert.AreEqual(1,saved.locker.Count(Item.Wood));
        }
        finally{File.Delete(file);}
    }
    [Test] public void TwoWorkersDoNotReserveSameSupplyCache()
    {
        var g=new Expedition{X=6,Z=1,Open=true,minutes=700,scares=false};
        g.camp.claimed=true;g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);
        var a=g.camp.people[6];a.x=5.5f;a.z=0;a.seen=a.joined=true;a.job=Duty.Scavenger;
        var b=g.camp.people[1];b.x=5.3f;b.z=.9f;b.seen=b.joined=true;b.job=Duty.Scavenger;
        g.Refresh(true);g.Travel(0);g.Step(0,0,false,false,false,.05f);
        Assert.That(a.salvageRun,Is.GreaterThan(0));Assert.That(b.salvageRun,Is.GreaterThan(0));
        Assert.AreNotEqual(a.salvageRun,b.salvageRun);
    }
}
