using System.IO;
using Greywood;
using NUnit.Framework;
public class RegionalRecoveryTests
{
    static Expedition Setup()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();return g;
    }
    static void Services(Expedition g,Settlement b,int guardId,int medicId)
    {
        b.nextRaid=99;b.water=2;b.diesel=180;
        var store=b==g.camp?g.locker:b.stores;store.Add(Item.Food,2);store.Add(Item.Bandage,2);
        int bay=0;
        foreach(var kind in new[]{Facility.Hearth,Facility.Garden,Facility.Generator,Facility.Infirmary,Facility.Beacon})
        {
            var s=new Installation{kind=kind,bay=bay,placed=true,worldX=b.X+6+bay%2*2,worldZ=b.Z+6+bay/2*2};
            if(kind==Facility.Garden){s.crop=0;s.wet=60;}
            b.sites.Add(s);bay++;
        }
        var guard=g.camp.people[guardId];guard.joined=guard.seen=true;guard.level=0;guard.hp=100;guard.homeId=b.id;
        guard.job=Duty.Guard;guard.x=b.GateX;guard.z=b.GateZ;guard.hunger=guard.thirst=5;
        var medic=g.camp.people[medicId];medic.joined=medic.seen=true;medic.level=0;medic.hp=100;medic.homeId=b.id;
        medic.job=Duty.Medic;medic.x=b.X;medic.z=b.Z;medic.hunger=medic.thirst=5;
    }
    [Test] public void RecoveryProgressReflectsActualSecurityResidentsSuppliesAndServices()
    {
        var g=Setup();Assert.AreEqual("Unknown",g.RecoveryLabel(5));Assert.AreEqual("Surveyed",g.RecoveryLabel(4));
        g.camp.claimed=true;Assert.AreEqual("Claimed",g.RecoveryLabel(4));
        g.boards=2;g.Open=false;var p=g.camp.people[0];p.joined=true;p.x=4.8f;p.z=0;
        Assert.AreEqual("Sheltered",g.RecoveryLabel(4));Assert.True(g.RecoveryNext(4).Contains("guard"));
        g.transmitted=true;Services(g,g.camp,0,2);
        Assert.AreEqual("Stabilized",g.RecoveryLabel(4));Assert.GreaterOrEqual(g.RecoveryDistrict(4).serviceCount,4);
        g.Open=true;Assert.AreEqual("Claimed",g.RecoveryLabel(4));g.Open=false;
        g.enemies.Add(new Infected(9912,7,0));Assert.AreEqual("Claimed",g.RecoveryLabel(4));g.enemies.Clear();
        g.camp.diesel=0;g.camp.water=0;g.locker.Take(Item.Food,2);
        Assert.AreEqual("Rebuilding",g.RecoveryLabel(4));
    }
    [Test] public void ThreeRealStableDistrictsAfterStoryEarnPersistentRebuildMilestone()
    {
        var g=Setup();g.camp.claimed=true;g.boards=2;g.Open=false;g.Kit=g.Done=g.rested=g.transmitted=g.pump=true;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        Services(g,g.camp,0,1);
        var hospital=g.ByKey(Parcel.Mercy);g.X=hospital.x;g.Z=hospital.z;g.Refresh(true);g.Establish();
        var b=g.Current;Assert.AreEqual(Parcel.Mercy,b.id);Services(g,b,2,3);
        var police=g.ByKey(Parcel.Police);g.X=police.x;g.Z=police.z;g.Refresh(true);g.Establish();var c=g.Current;
        Assert.AreEqual(Parcel.Police,c.id);Services(g,c,4,5);
        Assert.AreEqual(3,g.StabilizedDistricts);Assert.False(g.recoveryGoalAchieved);
        g.Advance(20);Assert.True(g.recoveryGoalAchieved);Assert.AreEqual(3,g.StabilizedDistricts);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);Assert.True(g.recoveryGoalAchieved);
            g.Open=true;Assert.Less(g.StabilizedDistricts,3);Assert.True(g.recoveryGoalAchieved,"earned goal remains recorded even if a district subsequently loses stability");
        }finally{File.Delete(f);}
    }
    [Test] public void ActualRecentDeliveryAddsLogisticsServiceWithoutFarmingFreeResources()
    {
        var g=Setup();g.camp.claimed=true;g.camp.nextRaid=99;
        var h=g.ByKey(Expedition.PumpGridSource);g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();var dest=g.Current;
        Assert.AreEqual(h.id,dest.id);dest.nextRaid=99;
        var resident=g.camp.people[2];resident.joined=true;resident.homeId=dest.id;resident.level=0;resident.hp=100;resident.x=dest.GateX;resident.z=dest.GateZ;resident.hunger=resident.thirst=5;
        g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);
        var courier=g.camp.people[0];courier.joined=true;courier.homeId=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
        g.locker.Add(Item.Parts,2);Assert.AreEqual("Courier dispatched",g.DispatchCourier(courier,dest.id,Item.Parts,2));
        g.Advance(90);Assert.AreEqual(2,dest.stores.Count(Item.Parts));Assert.AreEqual(1,dest.courierDeliveries);
        g.explored.Add(County.Zone(dest.X,dest.Z));
        Assert.True((g.RecoveryDistrict(County.Zone(dest.X,dest.Z)).services&RecoveryService.Logistics)!=0);
        g.day+=3;Assert.False((g.RecoveryDistrict(County.Zone(dest.X,dest.Z)).services&RecoveryService.Logistics)!=0);
    }
}
