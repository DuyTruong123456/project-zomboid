using System.IO;
using Greywood;
using NUnit.Framework;
public class MercyClinicTests
{
    static void Use(Expedition g,Fitting o,string action)
    {
        float x=o.X,z=o.Z+(SecurityAlarms.Is(o)?.72f:-.65f);
        if(!o.house.Contains(x,z)){x=o.X+(o.X>o.house.x?-.65f:.65f);z=o.Z;}
        g.level=o.house.Level;g.X=x;g.Z=z;g.Refresh(true);g.Travel(0);g.Plant();g.Act(o,action);
    }
    static Expedition Setup(out Settlement source,out Installation station,bool isolate=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.camp.claimed=true;
        var h=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);
        Use(g,h.Find(Fixture.Note),"Inspect");Use(g,ward.Find(Fixture.Panel),"Switch on");Use(g,ward.Find(Fixture.Medicine),"Release");
        if(isolate)Use(g,g.AlarmAt(ward.id),"Isolate alarm");
        Assert.True(g.staffPass&&g.pharmacyOpened&&ward.Power);
        g.level=0;g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();source=g.Current;
        Assert.AreEqual(Parcel.Mercy,source.id);
        g.bag=new Pack{limit=90};g.bag.Add(Item.Parts,6);g.bag.Add(Item.Wood,6);g.bag.Add(Item.Cloth,2);g.bag.Add(Item.Herbs);
        station=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=34,worldZ=35};
        Assert.AreEqual("",g.CheckSite(station));source.sites.Add(station);
        var generator=new Installation{kind=Facility.Generator,bay=1,placed=true,worldX=34,worldZ=49};
        Assert.AreEqual("",g.CheckSite(generator));source.sites.Add(generator);source.diesel=180;source.water=2;source.nextRaid=99;
        var p=g.camp.people[2];p.joined=p.seen=true;p.level=0;p.hp=100;p.homeId=source.id;p.hunger=p.thirst=5;p.job=Duty.Medic;p.x=35.5f;p.z=35;
        return g;
    }
    [Test] public void ActualHospitalProgressionPoweredBatchPausesAndResumesFromSave()
    {
        var g=Setup(out var source,out var station);
        int parts=g.bag.Count(Item.Parts),wood=g.bag.Count(Item.Wood);
        Assert.AreEqual("Medical workbench installed",g.InstallMercyClinic(station));
        Assert.AreEqual(parts-2,g.bag.Count(Item.Parts));Assert.AreEqual(wood-1,g.bag.Count(Item.Wood));
        Assert.AreEqual("",g.MercyClinicBlocker);Assert.True(g.QueueMercyClinic(station).StartsWith("Medical supply"));
        Assert.AreEqual(0,g.bag.Count(Item.Cloth));Assert.AreEqual(0,g.bag.Count(Item.Herbs));Assert.AreEqual(1,source.water);
        g.Advance(30);Assert.AreEqual(30,g.mercyClinicWork,.05f);Assert.AreEqual(0,source.stores.Count(Item.Bandage));
        var breaker=g.ByKey(Parcel.WardFloor).Find(Fixture.Panel);
        Use(g,breaker,"Switch off");g.Advance(30);Assert.AreEqual(30,g.mercyClinicWork,.05f);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);source=g.MercyClinicSource;
            Assert.True(g.mercyClinicInstalled&&g.mercyClinicPending);Assert.AreEqual(30,g.mercyClinicWork,.05f);
            Assert.AreEqual("Restore the ICU breaker upstairs",g.MercyClinicBlocker);
            Use(g,g.ByKey(Parcel.WardFloor).Find(Fixture.Panel),"Switch on");g.Advance(30);
            Assert.False(g.mercyClinicPending);Assert.AreEqual(1,g.mercyClinicBatches);
            Assert.AreEqual(2,source.stores.Count(Item.Bandage));Assert.AreEqual(1,source.stores.Count(Item.Antiseptic));
            g.Advance(60);Assert.AreEqual(2,source.stores.Count(Item.Bandage));Assert.AreEqual(1,g.mercyClinicBatches);
        }
        finally{File.Delete(f);}
    }
    [Test] public void AlarmAndUnstaffedStationBlockInstallationOrProduction()
    {
        var g=Setup(out var source,out var station,false);int scrap=g.bag.Count(Item.Parts);
        Assert.AreEqual("Isolate the pharmacy security alarm",g.InstallMercyClinic(station));Assert.AreEqual(scrap,g.bag.Count(Item.Parts));
        Use(g,g.AlarmAt(Parcel.WardFloor),"Isolate alarm");
        g.level=0;g.X=source.X;g.Z=source.Z;g.Refresh(true);
        Assert.AreEqual("Medical workbench installed",g.InstallMercyClinic(station));
        var p=g.camp.people[2];p.x=source.X;p.z=source.Z;
        Assert.AreEqual("Wait for medic to reach the workbench",g.MercyClinicBlocker);
        Assert.AreEqual("Wait for medic to reach the workbench",g.QueueMercyClinic(station));
        Assert.AreEqual(2,g.bag.Count(Item.Cloth));Assert.AreEqual(2,source.water);
        p.x=35.5f;p.z=35;source.diesel=0;
        Assert.AreEqual("Build and fuel a hospital generator",g.QueueMercyClinic(station));
    }
    [Test] public void FullStorageHoldsCompletedBatchWithNoPartialOrDuplicatedOutput()
    {
        var g=Setup(out var source,out var station);g.InstallMercyClinic(station);g.QueueMercyClinic(station);
        source.stores.limit=2;Assert.True(source.stores.Add(Item.Wood));
        g.Advance(60);Assert.True(g.mercyClinicPending);Assert.AreEqual(60,g.mercyClinicWork,.05f);
        Assert.AreEqual(0,source.stores.Count(Item.Bandage));Assert.AreEqual(0,source.stores.Count(Item.Antiseptic));
        source.stores.Take(Item.Wood);source.stores.limit=90;g.Advance(1);
        Assert.False(g.mercyClinicPending);Assert.AreEqual(1,g.mercyClinicBatches);
        g.Advance(3);Assert.AreEqual(2,source.stores.Count(Item.Bandage));Assert.AreEqual(1,source.stores.Count(Item.Antiseptic));
    }
    [Test] public void TreatmentTakesPriorityAndNearbyHostilesPauseProduction()
    {
        var g=Setup(out var source,out var station);g.InstallMercyClinic(station);g.QueueMercyClinic(station);
        source.stores.Add(Item.Bandage);source.water=2;
        var p=g.camp.people[0];p.joined=true;p.homeId=source.id;p.hp=60;p.x=34;p.z=36.7f;p.bleedRate=.6f;p.woundSeverity=60;p.hunger=p.thirst=5;
        Assert.AreEqual("Medic is treating wounded residents first",g.MercyClinicBlocker);
        g.Advance(5);Assert.AreEqual(0,g.mercyClinicWork);
        g.Advance(10);Assert.AreEqual(0,p.bleedRate);Assert.AreEqual(0,source.stores.Count(Item.Bandage));
        g.enemies.Add(new Infected(9911,source.X+3,source.Z+3));
        float progress=g.mercyClinicWork;g.Advance(20);Assert.AreEqual(progress,g.mercyClinicWork,.01f);
        Assert.AreEqual("Clear infected from Mercy and the ward",g.MercyClinicBlocker);
    }
}
