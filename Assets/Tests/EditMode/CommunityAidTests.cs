using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class CommunityAidTests
{
    static Expedition Setup(out Settlement b,out Resident p,bool radio=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=radio};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var house=g.ByKey(87);g.X=house.x;g.Z=house.z;g.Refresh(true);g.Establish();b=g.Current;Assert.AreEqual(87,b.id);b.nextRaid=99;
        g.selectedCamp=0;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        p=Local(g,b,0,70,0);g.Progress();return g;
    }
    static Resident Local(Expedition g,Settlement b,int id,float hunger,float thirst)
    {
        var p=g.camp.people[id];p.joined=p.seen=p.armed=true;p.homeId=b.id;p.level=0;p.x=b.GateX+(id==0?0:.8f);p.z=b.GateZ;
        p.hunger=hunger;p.thirst=thirst;return p;
    }
    static void Gate(Expedition g,Settlement b)
    {g.X=g.CameraX=b.GateX;g.Z=g.CameraZ=b.GateZ-.7f;g.Refresh(true);g.Travel(0);g.Progress();}
    static Expedition RoundTrip(string path,Expedition g)
    {Assert.True(SaveSlots.Write(path,g));var read=SaveSlots.Read(path);Assert.NotNull(read);return read;}
    [Test] public void PartialPledgedReliefAndFiniteSkillRewardSurviveReload()
    {
        var g=Setup(out var b,out var p);var second=Local(g,b,1,70,0);
        g.Advance(115);Assert.False(g.CommunityAidActive);g.Advance(5);Assert.True(g.CommunityAidActive);
        Assert.AreEqual(2,g.communityRequested);Assert.True(g.PledgeCommunityAid());Assert.True(g.TrackCommunityAid());
        Gate(g,b);Assert.AreEqual("Relief partly delivered",g.DeliverCommunityAid());Assert.AreEqual(1,g.communityServed);
        Assert.AreEqual(0,g.bag.Count(Item.Food));Assert.AreEqual(0,b.stores.Count(Item.Food));Assert.False(g.communityAidEverFulfilled);
        int deadline=g.communityDeadline;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);b=g.Base(87);p=g.camp.people[0];second=g.camp.people[1];
            Assert.True(g.CommunityAidActive);Assert.True(g.communityPledged);Assert.AreEqual(deadline,g.communityDeadline);
            Assert.AreEqual(1,g.communityServed);Assert.AreEqual(Expedition.CommunityAidTracking,g.tracking);
            Assert.True(g.bag.Add(Item.Food));Assert.AreEqual("Relief delivered",g.DeliverCommunityAid());g.Progress();
            Assert.AreEqual(2,g.communityServed);Assert.AreEqual(Expedition.AidFulfilled,g.communityStatus);Assert.AreEqual(1,b.communityTrust);
            Assert.True(g.communityAidEverFulfilled);Assert.AreEqual(1<<19,g.skillPointMissions&(1<<19));
            Assert.Less(p.hunger,40);Assert.Less(second.hunger,40);Assert.AreEqual(0,g.bag.Count(Item.Food));Assert.AreEqual(0,b.stores.Count(Item.Food));
            int cooldown=b.communityCooldownUntil,points=g.MissionSkillPoints;
            g=RoundTrip(path,g);b=g.Base(87);Assert.AreEqual(cooldown,b.communityCooldownUntil);
            Assert.AreEqual(Expedition.AidFulfilled,g.communityStatus);Assert.False(g.TrackCommunityAid());Assert.AreEqual(0,g.tracking);
            Assert.AreEqual("No active community appeal",g.DeliverCommunityAid());Assert.AreEqual(1,b.communityTrust);Assert.AreEqual(points,g.MissionSkillPoints);
        }
        finally{File.Delete(path);}
    }
    [Test] public void CourierArrivalConsumesFiniteWaterAndDoesNotAwardOnDispatch()
    {
        var g=Setup(out var b,out var p);p.hunger=5;p.thirst=75;var second=Local(g,b,1,5,75);
        g.Advance(120);Assert.True(g.CommunityAidActive);Assert.AreEqual(Item.Water,g.CommunityAidItem);Assert.AreEqual(2,g.communityRequested);
        g.selectedCamp=0;g.X=g.CameraX=6;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        var courier=g.camp.people[3];courier.joined=courier.seen=courier.armed=true;courier.homeId=0;courier.level=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
        Assert.True(g.locker.Add(Item.Water,2));b.stores.limit=0;
        Assert.AreEqual("Courier dispatched",g.DispatchCourier(courier,b.id,Item.Water,2));g.Advance(90);
        Assert.AreEqual(0,g.communityServed);Assert.AreEqual(2,courier.courier.amount);Assert.False(g.communityAidEverFulfilled);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);b=g.Base(87);p=g.camp.people[0];second=g.camp.people[1];courier=g.camp.people[3];
            Assert.AreEqual(2,courier.courier.amount);Assert.AreEqual(0,g.communityServed);
            float firstThirst=p.thirst,secondThirst=second.thirst;b.stores.limit=90;g.Advance(8);g.Progress();
            Assert.AreEqual(Expedition.AidFulfilled,g.communityStatus);Assert.AreEqual(2,g.communityServed);Assert.AreEqual(1,b.communityTrust);
            Assert.AreEqual(0,g.locker.Count(Item.Water));Assert.AreEqual(0,b.stores.Count(Item.Water));Assert.AreEqual(0,courier.courier.amount);
            Assert.Less(p.thirst,firstThirst-40);Assert.Less(second.thirst,secondThirst-40);
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.AidFulfilled,g.communityStatus);Assert.AreEqual(1,g.Base(87).communityTrust);
            Assert.AreEqual(0,g.Base(87).stores.Count(Item.Water));Assert.AreEqual(0,g.locker.Count(Item.Water));
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord
    {
        public int version=1;public string data;public bool ended;
    }
    [Test] public void LegacySaveWithoutCommunityFieldsLoadsAndEnforcesRealShortage()
    {
        var g=Setup(out var b,out _,false);
        string json=JsonUtility.ToJson(g);
        json=Regex.Replace(json,",\"community[A-Za-z]+\":(?:-?[0-9]+|true|false)","");
        Assert.False(json.Contains("communityTrust"));Assert.False(json.Contains("communityStatus"));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            File.WriteAllText(path,JsonUtility.ToJson(new LegacyRecord{data=json}));
            g=SaveSlots.Read(path);Assert.NotNull(g);b=g.Base(87);
            Assert.AreEqual(0,b.communityTrust);Assert.False(g.CommunityAidActive);Assert.False(g.communityAidEverFulfilled);
            g.Advance(120);Assert.False(g.CommunityAidActive);Gate(g,b);Assert.True(g.CommunityAidActive);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ExpiredPledgeRemainsTerminalWithoutDuplicatePenalty()
    {
        var g=Setup(out var b,out var p);b.communityTrust=1;g.Advance(120);Assert.True(g.PledgeCommunityAid());
        g.Advance(Expedition.CommunityAidWindow);Assert.AreEqual(Expedition.AidExpired,g.communityStatus);
        Assert.Greater(p.hp,0);Assert.AreEqual(0,b.communityTrust);Assert.False(g.communityAidEverFulfilled);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.AidExpired,g.communityStatus);
            Assert.AreEqual(0,g.Base(87).communityTrust);Assert.False(g.PledgeCommunityAid());
            Assert.AreEqual("No active community appeal",g.DeliverCommunityAid());
        }
        finally{File.Delete(path);}
    }
    [Test] public void InvalidRequestDataClearsTrackerWithoutCreatingAReward()
    {
        var g=Setup(out var b,out var p);g.Advance(120);Assert.True(g.TrackCommunityAid());
        g.communityRequested=999;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.False(g.CommunityAidActive);Assert.AreEqual(0,g.tracking);
            Assert.False(g.communityAidEverFulfilled);Assert.AreEqual(0,g.skillPointMissions&(1<<19));Assert.AreEqual(0,g.Base(87).communityTrust);
        }
        finally{File.Delete(path);}
    }
    [Test] public void NewCommunityAidLabelsHaveVietnameseTranslations()
    {
        foreach(string value in new[]{"Community aid","MUTUAL AID NETWORK","Pledge relief","Deliver relief","Reliable partners","Relief partly delivered","First successful relief • 2 skill points"})
        {
            Assert.AreEqual(value,FieldLocalization.Translate(value,false));Assert.AreNotEqual(value,FieldLocalization.Translate(value,true));
        }
        StringAssert.EndsWith("Greywood",FieldLocalization.Translate("Community aid request • Greywood",true));
    }
}
