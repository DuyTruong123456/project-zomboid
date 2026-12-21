using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class CourierMissionTests
{
    static Expedition Setup(out Settlement dest,out Resident courier,bool radio=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=radio};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var h=g.ByKey(87);g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();dest=g.Current;Assert.AreEqual(87,dest.id);dest.nextRaid=99;
        g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);
        courier=g.camp.people[0];courier.joined=courier.seen=true;courier.homeId=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
        Assert.True(g.locker.Add(Item.Water,2));Assert.AreEqual("Courier dispatched",g.DispatchCourier(courier,dest.id,Item.Water,2));return g;
    }
    static void Ambush(Expedition g,Resident p)
    {
        g.Advance(15);p.hp=55;g.X=-110;g.Z=60;g.Refresh(true);
        g.enemies.Add(new Infected(9920,p.x+.5f,p.z));g.Advance(5);g.Progress();
        Assert.Less(p.hp,55);Assert.Greater(p.bleedRate,0);Assert.True(p.courier.returning);
        Assert.AreEqual(Expedition.CourierNeedsAid,p.courierIncident);
    }
    static void Near(Expedition g,Resident p)
    {
        g.enemies.Clear();g.X=p.x+.65f;g.Z=p.z;g.Refresh(true);g.Travel(0);g.Progress();
    }
    static Expedition RoundTrip(string path,Expedition g)
    {
        Assert.True(SaveSlots.Write(path,g));var result=SaveSlots.Read(path);Assert.NotNull(result);return result;
    }
    [Test] public void InjuredCourierRescueSavesAndReturnsOnlyOriginalCargo()
    {
        var g=Setup(out var dest,out var p);Ambush(g,p);Assert.True(p.courierIncidentKnown);Assert.True(g.TrackCourierIncident());
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);p=g.camp.people[0];dest=g.Base(87);
            Assert.AreEqual(Expedition.CourierNeedsAid,p.courierIncident);Assert.AreEqual(Expedition.CourierMissionTracking,g.tracking);
            Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(p.x,x);Assert.AreEqual(p.z,z);
            Assert.AreEqual("Approach the wounded courier",g.TreatCourierMission());Near(g,p);
            int supply=g.bag.Count(Item.Bandage);
            Assert.AreEqual("Courier stabilized",g.TreatCourierMission());Assert.AreEqual(supply-1,g.bag.Count(Item.Bandage));Assert.AreEqual(0,p.bleedRate);
            g=RoundTrip(path,g);p=g.camp.people[0];dest=g.Base(87);
            Assert.AreEqual(Expedition.CourierStabilized,p.courierIncident);Assert.True(p.courierIncidentAided);
            g.locker.limit=0;g.Advance(105);Assert.True(p.courier.Active);Assert.AreEqual(2,p.courier.amount);
            g.locker.limit=90;g.Advance(35);Assert.False(p.courier.Active);
            Assert.AreEqual(Expedition.CourierReturned,p.courierIncident);Assert.AreEqual(0,g.tracking);
            Assert.AreEqual(2,g.locker.Count(Item.Water));Assert.AreEqual(0,dest.stores.Count(Item.Water));
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.CourierReturned,g.camp.people[0].courierIncident);Assert.AreEqual(2,g.locker.Count(Item.Water));Assert.False(g.TrackCourierIncident());
        }
        finally{File.Delete(path);}
    }
    [Test] public void FallenCargoRecoveryPersistsAndCannotDuplicate()
    {
        var g=Setup(out _,out var p);p.hp=5;g.X=9;g.Z=0;g.Refresh(true);
        g.enemies.Add(new Infected(9912,p.x-.5f,p.z));g.Think(.05f,false);Assert.AreEqual(0,p.hp);
        Assert.AreEqual(Expedition.CourierFallen,p.courierIncident);Assert.True(g.TrackCourierIncident());
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.AreEqual(Expedition.CourierFallen,p.courierIncident);Assert.AreEqual(2,p.courier.amount);
            Near(g,p);int water=g.bag.Count(Item.Water);g.bag.limit=g.bag.Load;
            Assert.AreEqual("Pack full • courier cargo left",g.RecoverCourierMissionCargo());Assert.AreEqual(2,p.courier.amount);
            g.bag.limit=24;Assert.AreEqual("Courier cargo recovered",g.RecoverCourierMissionCargo());Assert.AreEqual(water+2,g.bag.Count(Item.Water));
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.AreEqual(Expedition.CourierCargoRecovered,p.courierIncident);
            Assert.AreEqual("No recoverable courier cargo",g.RecoverCourierMissionCargo());Assert.AreEqual(water+2,g.bag.Count(Item.Water));Assert.AreEqual(0,g.Base(87).stores.Count(Item.Water));Assert.AreEqual(0,g.locker.Count(Item.Water));
        }
        finally{File.Delete(path);}
    }
    [Test] public void UnheardWithoutRadioUntilApproach()
    {
        var g=Setup(out _,out var p,false);Ambush(g,p);Assert.False(p.courierIncidentKnown);Assert.False(g.TrackCourierIncident());Near(g,p);
        Assert.True(p.courierIncidentKnown);Assert.True(g.TrackCourierIncident());
    }
    [Test] public void CourierWorldEventJournalHasVietnameseTranslation()
    {
        var g=new Expedition();var p=g.camp.people[0];
        for(int status=1;status<=Expedition.CourierReturnedAlone;status++)
        {
            p.courierIncident=status;
            string label=g.CourierIncidentLabel(p),instruction=g.CourierIncidentInstruction(p);
            Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));
            Assert.AreNotEqual(instruction,FieldLocalization.Translate(instruction,true));
        }
        Assert.AreEqual("Roadside distress • Nora",FieldLocalization.Translate("Roadside distress • Nora",false));
        Assert.AreNotEqual("Roadside distress • Nora",FieldLocalization.Translate("Roadside distress • Nora",true));
        StringAssert.EndsWith("Nora",FieldLocalization.Translate("Roadside distress • Nora",true));
    }
}
