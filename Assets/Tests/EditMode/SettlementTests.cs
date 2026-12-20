using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public class SettlementTests
{
    [Test] public void OutpostRoundTrip()
    {
        var g=SettlementChecks.Outposts();
        var file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);
            Assert.NotNull(loaded);
            Assert.AreEqual("Timber yard",loaded.Current.Name);
            Assert.AreEqual(-6.37f,loaded.Current.At(0).X);
            Assert.AreEqual(1,loaded.Current.At(0).turn);
            Assert.AreEqual(2,loaded.Stores.Count(Item.Wood));
            Assert.AreEqual(81,loaded.camp.people[0].homeId);
            Assert.True(loaded.Current.house.Find(Fixture.Door).state.open);
        }
        finally{File.Delete(file);}
    }
    [Test] public void CommunityRoundTrip()
    {
        var g=SettlementChecks.Run();
        g.camp.sites[1].growth=.51f;g.camp.sites[1].crop=2;g.camp.sites[1].wet=18;
        g.camp.people[1].joined=g.camp.people[1].team=true;g.camp.people[1].spare=3;
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var r=SaveSlots.Read(file);Assert.NotNull(r);
            Assert.True(r.camp.claimed);Assert.AreEqual(g.camp.people[0].hp,r.camp.people[0].hp);
            Assert.AreEqual(Duty.Guard,r.camp.people[0].job);Assert.True(r.camp.people[1].team);
            Assert.AreEqual(3,r.camp.people[1].spare);Assert.AreEqual(g.camp.water,r.camp.water);
            Assert.AreEqual(g.locker.Load,r.locker.Load);Assert.AreEqual(2,r.camp.sites[1].crop);
            Assert.AreEqual(.51f,r.camp.sites[1].growth);Assert.AreEqual(18,r.camp.sites[1].wet);
        }
        finally{File.Delete(file);}
    }
    [Test] public void SupplyNavigationAndRaids()=>SettlementChecks.Workers();
    [Test] public void RainAndGuard()
    {
        var g=new Expedition{scares=false,minutes=1050};g.enemies.Clear();g.Claim();g.Claim();
        g.camp.sites.Add(new Installation{kind=Facility.Collector});g.Advance(60);
        Assert.True(g.Raining);Assert.Greater(g.camp.raw,0);
        var guard=g.camp.people[1];guard.joined=true;guard.job=Duty.Guard;guard.x=5;guard.z=-2;
        var e=new Infected(450,6,-2);g.enemies.Add(e);g.Step(0,0,false,false,false,.035f);
        Assert.Less(e.hp,65);Assert.Greater(guard.wear,0);
    }
}
