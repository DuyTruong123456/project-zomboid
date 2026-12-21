using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class AutoReliefTests
{
    static Expedition Setup(out Settlement target,out Resident courier)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var house=g.ByKey(87);g.X=house.x;g.Z=house.z;g.Refresh(true);g.Establish();target=g.Current;target.nextRaid=99;
        Assert.AreEqual(87,target.id);
        for(int i=0;i<2;i++)
        {
            var p=g.camp.people[i];p.joined=p.seen=p.armed=true;p.homeId=target.id;p.level=0;p.x=target.GateX+i*.7f;p.z=target.GateZ;p.hunger=70;p.thirst=0;
        }
        g.selectedCamp=0;g.X=g.CameraX=6;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        courier=g.camp.people[3];courier.joined=courier.seen=courier.armed=true;courier.homeId=0;courier.level=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
        var guard=g.camp.people[4];guard.joined=guard.seen=guard.armed=true;guard.homeId=0;guard.level=0;guard.x=6;guard.z=2;guard.hunger=guard.thirst=5;guard.job=Duty.Guard;
        Assert.True(g.locker.Add(Item.Food,7));return g;
    }
    static Expedition RoundTrip(string path,Expedition g)
    {Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void PolicyAndAssignedShipmentPersistAndArrivalCannotDuplicate()
    {
        var g=Setup(out var target,out var courier);g.Advance(120);Assert.True(g.CommunityAidActive);Assert.False(courier.courier.Active);
        Assert.AreEqual(Expedition.ReliefPolicyOn,g.ToggleAutoRelief());
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.True(g.camp.autoRelief);Assert.False(g.Base(87).autoRelief);Assert.AreEqual(7,g.locker.Count(Item.Food));
            g.Advance(5);courier=g.camp.people[3];target=g.Base(87);Assert.True(courier.courier.Active);Assert.AreEqual(2,courier.courier.amount);
            Assert.AreEqual(5,g.locker.Count(Item.Food));Assert.AreEqual(g.communityDeadline,g.autoReliefSentDeadline);
            target.stores.limit=0;g.Advance(75);Assert.AreEqual(0,g.communityServed);Assert.AreEqual(2,courier.courier.amount);
            g=RoundTrip(path,g);Assert.True(g.camp.autoRelief);courier=g.camp.people[3];target=g.Base(87);
            Assert.AreEqual(2,courier.courier.amount);Assert.AreEqual(g.communityDeadline,g.autoReliefSentDeadline);
            target.stores.limit=90;g.Advance(30);g.Progress();
            Assert.AreEqual(Expedition.AidFulfilled,g.communityStatus);Assert.AreEqual(2,g.communityServed);
            Assert.AreEqual(1,target.communityTrust);Assert.AreEqual(0,target.stores.Count(Item.Food));Assert.AreEqual(5,g.locker.Count(Item.Food));
            Assert.AreEqual(1,g.entries.FindAll(e=>e.EndsWith("Automatic relief dispatched • Greywood")).Count);
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord {public int version=1;public string data;public bool ended;}
    [Test] public void LegacySaveWithoutPolicyRemainsOff()
    {
        var g=Setup(out var target,out var courier);g.Advance(120);Assert.True(g.CommunityAidActive);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:autoRelief|autoReliefCheckAt|autoReliefSentDeadline)\\\":(?:true|false|[0-9]+)","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            g.Advance(30);Assert.False(g.camp.autoRelief);Assert.False(g.Base(87).autoRelief);
            Assert.False(g.camp.people[3].courier.Active);Assert.AreEqual(7,g.locker.Count(Item.Food));
        }
        finally{File.Delete(path);}
    }
    [Test] public void PolicyLabelsAreBilingual()
    {
        foreach(string label in new[]{Expedition.ReliefPolicyOn,Expedition.ReliefPolicyOff,"Automatic relief dispatched • Greywood","Matching courier cargo is already on the road"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
        StringAssert.EndsWith("Greywood",FieldLocalization.Translate("Automatic relief dispatched • Greywood",true));
    }
}
