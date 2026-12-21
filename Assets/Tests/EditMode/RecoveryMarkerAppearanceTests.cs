using Greywood;
using NUnit.Framework;
public sealed class RecoveryMarkerAppearanceTests
{
    static void Use(Expedition g,Fitting o,string action)
    {
        float x=o.X,z=o.Z+(SecurityAlarms.Is(o)?.72f:-.65f);
        if(!o.house.Contains(x,z)){x=o.X+(o.X>o.house.x?-.65f:.65f);z=o.Z;}
        g.level=o.house.Level;g.X=x;g.Z=z;g.Refresh(true);g.Travel(0);g.Plant();g.Act(o,action);
    }
    [Test] public void ClinicMarkerRequiresRealMedicalRecoveryAndSecurity()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.camp.claimed=true;
        var h=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);
        Assert.GreaterOrEqual(RecoveryMarkerAppearance.WallIndex(h),0);
        Assert.AreEqual(RecoveryMarkerState.Absent,RecoveryMarkerAppearance.Status(g,h));
        Use(g,h.Find(Fixture.Note),"Inspect");Use(g,ward.Find(Fixture.Panel),"Switch on");Use(g,ward.Find(Fixture.Medicine),"Release");
        Use(g,g.AlarmAt(ward.id),"Isolate alarm");
        g.level=0;g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();var source=g.Current;
        Assert.AreEqual(RecoveryMarkerState.Claimed,RecoveryMarkerAppearance.Status(g,h));
        g.bag=new Pack{limit=90};g.bag.Add(Item.Parts,6);g.bag.Add(Item.Wood,6);
        var site=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=34,worldZ=35};source.sites.Add(site);
        source.sites.Add(new Installation{kind=Facility.Generator,bay=1,placed=true,worldX=34,worldZ=49});
        source.diesel=180;Assert.AreEqual(RecoveryMarkerState.PoweredWaiting,RecoveryMarkerAppearance.Status(g,h));
        Assert.AreEqual("Medical workbench installed",g.InstallMercyClinic(site));
        var medic=g.camp.people[2];medic.joined=medic.seen=true;medic.level=0;medic.hp=100;medic.homeId=h.id;medic.hunger=medic.thirst=5;medic.job=Duty.Medic;medic.x=35.5f;medic.z=35;
        Assert.AreEqual("",g.MercyClinicBlocker);
        Assert.AreEqual(RecoveryMarkerState.ServiceReady,RecoveryMarkerAppearance.Status(g,h));
        Use(g,ward.Find(Fixture.Panel),"Switch off");
        Assert.AreEqual(RecoveryMarkerState.PoweredWaiting,RecoveryMarkerAppearance.Status(g,h));
        Use(g,ward.Find(Fixture.Panel),"Switch on");
        Assert.AreEqual(RecoveryMarkerState.ServiceReady,RecoveryMarkerAppearance.Status(g,h));
        source.diesel=0;Assert.AreEqual(RecoveryMarkerState.Claimed,RecoveryMarkerAppearance.Status(g,h));
    }
    [Test] public void ActualClaimPumpWorkerAndPowerControlReadyMarker()
    {
        var g=new Expedition{scares=true,silence=999,minutes=740,transmitted=true,pump=true};
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        g.enemies.Clear();g.camp.claimed=true;var h=g.ByKey(Expedition.PumpGridSource);
        Assert.GreaterOrEqual(RecoveryMarkerAppearance.WallIndex(h),0);
        Assert.AreEqual(RecoveryMarkerState.Absent,RecoveryMarkerAppearance.Status(g,h));
        g.X=h.x;g.Z=h.z;g.Refresh(true);g.Travel(0);g.Establish();var source=g.Current;
        Assert.AreEqual(h.id,source.id);
        Assert.AreEqual(RecoveryMarkerState.Claimed,RecoveryMarkerAppearance.Status(g,h));
        source.sites.Add(new Installation{kind=Facility.Generator,bay=0,placed=true,worldX=source.X+5,worldZ=source.Z+4});source.diesel=180;
        Assert.AreEqual(RecoveryMarkerState.PoweredWaiting,RecoveryMarkerAppearance.Status(g,h));
        var worker=g.camp.people[3];worker.joined=true;worker.homeId=h.id;worker.level=0;
        var sink=h.Find(Fixture.Sink);worker.x=sink.X+1.25f;worker.z=sink.Z;g.Assign(worker,Duty.Water);
        Assert.True(g.WaterGridReady,g.WaterGridBlocker);
        Assert.AreEqual(RecoveryMarkerState.ServiceReady,RecoveryMarkerAppearance.Status(g,h));
        h.Find(Fixture.Door).state.open=true;
        Assert.AreEqual(RecoveryMarkerState.PoweredWaiting,RecoveryMarkerAppearance.Status(g,h));
        h.Find(Fixture.Door).state.open=false;
        source.diesel=0;Assert.AreEqual(RecoveryMarkerState.Claimed,RecoveryMarkerAppearance.Status(g,h));
        Assert.AreEqual(-1,RecoveryMarkerAppearance.WallIndex(g.ByKey(Parcel.WardFloor)));
    }
}
