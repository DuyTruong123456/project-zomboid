using System;
using Greywood;

public static class CourierMissionChecks
{
    static void Need(bool ok,string label){if(!ok)throw new Exception("Courier distress: "+label);}
    static Expedition Setup(out Settlement dest,out Resident courier,bool radio=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=radio};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var h=g.ByKey(87);g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();dest=g.Current;
        Need(dest.id==87,"second real property claimed");dest.nextRaid=99;
        g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);
        courier=g.camp.people[0];courier.joined=courier.seen=true;courier.homeId=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
        Need(g.locker.Add(Item.Water,2),"origin supply fixture");
        Need(g.DispatchCourier(courier,dest.id,Item.Water,2)=="Courier dispatched","real supply route");
        Need(g.locker.Count(Item.Water)==0&&dest.stores.Count(Item.Water)==0,"real origin deduction");
        return g;
    }
    static void Ambush(Expedition g,Resident p)
    {
        g.Advance(15);p.hp=55;g.X=-110;g.Z=60;g.Refresh(true);
        g.enemies.Add(new Infected(9920,p.x+.5f,p.z));g.Advance(5);g.Progress();
        Need(p.hp<55&&p.bleedRate>0&&p.courier.returning&&p.courierIncident==Expedition.CourierNeedsAid,"real road injury triggers retreat and rescue");
    }
    static void Near(Expedition g,Resident p)
    {
        g.enemies.Clear();g.X=p.x+.65f;g.Z=p.z;g.Refresh(true);g.Travel(0);g.Progress();
    }
    public static void Run()
    {
        var g=Setup(out var dest,out var p);Ambush(g,p);
        Need(p.courierIncidentKnown&&g.HasOpenCourierIncident,"radio call known");
        g.Progress();g.Progress();
        Need(g.entries.FindAll(e=>e.EndsWith("Roadside distress • "+p.Name)).Count==1,"single call per dispatch");
        Need(g.TrackCourierIncident()&&g.tracking==Expedition.CourierMissionTracking&&g.Destination(out float x,out float z)&&x==p.x&&z==p.z,"live bearing tracks actual courier");
        Need(g.TreatCourierMission()=="Approach the wounded courier","no remote heal");
        Near(g,p);
        int bandages=g.bag.Count(Item.Bandage);
        g.bag.Take(Item.Bandage,bandages);Need(g.TreatCourierMission()=="Need a bandage or first-aid kit","no free field aid");
        Need(g.bag.Add(Item.Bandage),"supply one real bandage");
        g.enemies.Add(new Infected(9921,g.X+.5f,g.Z){intent=Intent.Hunt});
        Need(g.TreatCourierMission()=="Clear the threats before treating the courier"&&g.bag.Count(Item.Bandage)==1,"unsafe aid refused without consuming stock");
        g.enemies.Clear();Need(g.TreatCourierMission()=="Courier stabilized","local actual treatment");
        Need(p.bleedRate==0&&p.courierIncident==Expedition.CourierStabilized&&p.courierIncidentAided&&g.bag.Count(Item.Bandage)==0,"one bandage consumed and real bleed stopped");
        Need(g.TreatCourierMission()=="Approach the wounded courier","no repeat aid credit");
        Need(p.RelationshipLevel==0,"courier aid is not a second medical bond credit before actual return");
        g.locker.limit=0;g.Advance(105);g.Progress();
        Need(p.courier.Active&&p.courier.HasCargo&&p.courierIncident==Expedition.CourierStabilized&&g.locker.Count(Item.Water)==0,"full origin keeps real return pending");
        int courierPoints=g.MissionSkillPoints;g.locker.limit=90;g.Advance(35);g.Progress();
        Need(g.MissionSkillPoints==courierPoints+2,"first genuine assisted return earns one mission reward");
        Need(p.RelationshipLevel==1&&p.relationshipEvidence==Resident.BondCourier,"genuine assisted physical return records exactly one personal bond");
        Need(!p.courier.Active&&p.courierIncident==Expedition.CourierReturned&&g.tracking==0&&g.locker.Count(Item.Water)==2&&dest.stores.Count(Item.Water)==0,"one authentic safe return and no new goods");
        g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);
        Need(g.DispatchCourier(p,dest.id,Item.Water,2)=="Courier dispatched"&&p.courierIncident==0,"a successfully paid new route resets old incident");
        int once=g.MissionSkillPoints;Ambush(g,p);g.enemies.Clear();g.Advance(75);g.Progress();
        Need(g.MissionSkillPoints==once,"new/unassisted return cannot farm the courier reward");
        Need(p.RelationshipLevel==1,"unassisted later return cannot farm personal bond");
        Need(!p.courier.Active&&p.courierIncident==Expedition.CourierReturnedAlone&&!p.courierIncidentAided&&g.locker.Count(Item.Water)==2,"unassisted actual return remains distinct");
        Near(g,p);g.bag.Add(Item.Kit);Need(g.Supply(p,Item.Kit).Contains(p.Name),"genuine post-return medicine before another route");
        int bondBefore=p.relationshipEvidence,levelBefore=p.RelationshipLevel;
        g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);
        Need(g.DispatchCourier(p,dest.id,Item.Water,2)=="Courier dispatched","second assisted route begins");
        Ambush(g,p);Near(g,p);g.bag.Add(Item.Bandage);Need(g.TreatCourierMission()=="Courier stabilized","actual later paid courier aid");
        g.Advance(140);g.Progress();
        Need(p.courierIncident==Expedition.CourierReturned&&!p.courier.Active&&p.relationshipEvidence==bondBefore&&p.RelationshipLevel==levelBefore,"repeated assisted physical return cannot farm bond");
        var hidden=Setup(out _,out var undiscovered,false);Ambush(hidden,undiscovered);
        Need(!undiscovered.courierIncidentKnown&&!hidden.HasOpenCourierIncident&&!hidden.TrackCourierIncident(),"no magical remote emergency map before radio");
        Near(hidden,undiscovered);Need(undiscovered.courierIncidentKnown&&hidden.TrackCourierIncident(),"real local sight reveals incident");
        var lost=Setup(out var empty,out var fallen);fallen.hp=5;lost.X=9;lost.Z=0;lost.Refresh(true);
        lost.enemies.Add(new Infected(9912,fallen.x-.5f,fallen.z));lost.Think(.05f,false);
        Need(fallen.hp==0&&fallen.courierIncident==Expedition.CourierFallen&&fallen.courierIncidentKnown&&lost.TrackCourierIncident(),"real fatal attack opens cargo rescue");
        Need(lost.RecoverCourierMissionCargo()=="Walk up to the lost cargo","remote recover blocked");
        Near(lost,fallen);
        int water=lost.bag.Count(Item.Water);lost.bag.limit=lost.bag.Load;
        Need(lost.RecoverCourierMissionCargo()=="Pack full • courier cargo left"&&fallen.courier.HasCargo,"cargo capacity guard");
        lost.bag.limit=24;int cargoReward=lost.MissionSkillPoints;Need(lost.RecoverCourierMissionCargo()=="Courier cargo recovered","legal actual cargo recovery");
        Need(lost.MissionSkillPoints==cargoReward+2,"first actual cargo recovery earns one mission reward");
        Need(lost.bag.Count(Item.Water)==water+2&&empty.stores.Count(Item.Water)==0&&lost.locker.Count(Item.Water)==0&&fallen.courierIncident==Expedition.CourierCargoRecovered&&lost.tracking==0,"finite original goods only");
        Need(lost.RecoverCourierMissionCargo()=="No recoverable courier cargo"&&lost.bag.Count(Item.Water)==water+2,"no duplicate recovery");
        Console.WriteLine("Roadside distress passed: actual attack, finite aid, physical return, hidden no-radio call, real fallen cargo, capacity and duplicate guards.");
    }
}
