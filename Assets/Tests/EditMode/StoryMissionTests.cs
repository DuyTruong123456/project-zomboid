using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class StoryMissionTests
{
    static void At(Expedition g,float x,float z,int level=0)
    {
        g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();
    }
    static void Use(Expedition g,Fitting o,string verb)
    {
        Assert.NotNull(o);At(g,o.X,o.Z-.62f,o.house.Level);g.Act(o,verb);g.Progress();
    }
    static Expedition RoundTrip(string path,Expedition g)
    {
        Assert.True(SaveSlots.Write(path,g));var reloaded=SaveSlots.Read(path);Assert.NotNull(reloaded);return reloaded;
    }
    [Test] public void CampaignOpensAfterTutorialAndUsesRealCountyFixtures()
    {
        var g=new Expedition{Kit=true,Done=true,rested=true,transmitted=true,pump=true,scares=false};g.enemies.Clear();g.Progress();
        Assert.AreEqual(5,g.Stage);Assert.AreEqual(5,g.CampaignChapter);
        Assert.False(g.FileNetworkReport());
        var police=g.ByKey(Parcel.PoliceFloor);
        Use(g,police.Find(Fixture.Radio),"Broadcast");Assert.AreEqual(5,g.CampaignChapter);
        Use(g,police.Find(Fixture.Panel),"Switch on");Use(g,police.Find(Fixture.Radio),"Broadcast");Assert.AreEqual(6,g.CampaignChapter);
        At(g,0,0);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.AreEqual(6,g.CampaignChapter);Assert.True(g.dispatchBroadcast);
            Use(g,g.ByKey(Parcel.FireStation).Find(Fixture.Note),"Inspect");Assert.AreEqual(7,g.CampaignChapter);
            var rail=g.ByKey(RailYard.Id);Use(g,rail.Find(Fixture.Note),"Inspect");
            Use(g,rail.Find(Fixture.Panel),"Switch on");Assert.True(g.bag.Add(Item.Parts));
            Use(g,g.RailSignal,"Test freight signal");Assert.AreEqual(8,g.CampaignChapter);Assert.True(g.SignalLive);
            Assert.False(g.FileNetworkReport());At(g,0,0);g.locker.limit=0;
            Assert.False(g.FileNetworkReport());g.locker.limit=90;
            Assert.True(g.FileNetworkReport());Assert.AreEqual(2,g.locker.Count(Item.Fuel));
            g=RoundTrip(path,g);Assert.AreEqual(9,g.CampaignChapter);Assert.False(g.FileNetworkReport());Assert.AreEqual(2,g.locker.Count(Item.Fuel));
        }
        finally{File.Delete(path);}
    }
    [Test] public void StormMissionRetainsItsDeadlineAndRecoveryAfterSave()
    {
        var g=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=true};g.enemies.Clear();g.explored.Add(6);g.Refresh(true);g.Travel(0);
        Assert.AreEqual(1,g.rainMission);g.tracking=Expedition.RainMissionTracking;
        int deadline=g.rainDeadline;
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.AreEqual(1,g.rainMission);Assert.AreEqual(deadline,g.rainDeadline);
            Assert.True(g.Destination(out _,out _));var cache=g.RainbreakCache;
            g.enemies.Clear();At(g,cache.X-1.15f,cache.Z);g.Act(cache,"Open");g.Act(cache,"Search");g.Travel(4);g.Act(cache,"Take");
            Assert.AreEqual(2,g.rainMission);Assert.AreEqual(1,g.bag.Count(Item.Antiseptic));
            g=RoundTrip(path,g);Assert.AreEqual(2,g.rainMission);Assert.False(g.FileRainReport());
            At(g,0,0);Assert.True(g.FileRainReport());Assert.AreEqual(1,g.locker.Count(Item.Kit));
            g=RoundTrip(path,g);Assert.AreEqual(3,g.rainMission);Assert.AreEqual(0,g.tracking);Assert.False(g.FileRainReport());Assert.AreEqual(1,g.locker.Count(Item.Kit));
        }
        finally{File.Delete(path);}
    }
    [Test] public void StormMissionExpiryDoesNotRearmOrGrantReward()
    {
        var g=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=true};g.enemies.Clear();g.explored.Add(6);g.Refresh(true);g.Travel(0);
        g.tracking=Expedition.RainMissionTracking;g.Advance(Expedition.RainMissionWindow);
        Assert.AreEqual(4,g.rainMission);Assert.AreEqual(0,g.tracking);
        var cache=g.RainbreakCache;g.enemies.Clear();At(g,cache.X-1.15f,cache.Z);
        g.Act(cache,"Open");g.Act(cache,"Search");g.Travel(4);g.Act(cache,"Take");
        Assert.AreEqual(4,g.rainMission);Assert.False(g.FileRainReport());Assert.AreEqual(1,g.bag.Count(Item.Antiseptic));
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{g=RoundTrip(path,g);Assert.AreEqual(4,g.rainMission);Assert.False(g.FileRainReport());}
        finally{File.Delete(path);}
    }
}
