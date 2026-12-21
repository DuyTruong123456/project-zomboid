using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class MaraLivingWardModelTests
{
    static void At(Expedition g,float x,float z,int level=0)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
    static void Use(Expedition g,Fitting o,string action)
    {
        float x=o.X,z=o.Z+(SecurityAlarms.Is(o)?.72f:-.65f);
        if(!o.house.Contains(x,z)){x=o.X+(o.X>o.house.x?-.65f:.65f);z=o.Z;}
        At(g,x,z,o.house.Level);g.Act(o,action);g.Progress();
    }
    static Expedition FirstArc(SurvivorOrigin origin=SurvivorOrigin.ClinicAide)
    {
        var g=new Expedition{scares=false,silence=999,minutes=700,hunger=0,thirst=0};g.enemies.Clear();
        Assert.True(g.ChooseOrigin(origin));var h=g.ByKey(Parcel.Mercy);var ward=h.above;var meds=ward.Find(Fixture.Medicine);
        Use(g,h.Find(Fixture.Note),"Inspect");Assert.Zero(g.maraWardStatus);
        if(origin!=SurvivorOrigin.ClinicAide)return g;
        Use(g,ward.Find(Fixture.Panel),"Switch on");Use(g,meds,"Release");
        if(!meds.state.open)Use(g,meds,"Open");Use(g,meds,"Search");
        for(int i=0;i<100&&!meds.state.searched;i++)g.Step(0,0,false,false,false,.05f);
        Assert.True(meds.state.searched);Use(g,meds,"Take");Assert.AreEqual(3,g.PersonalStoryStage);
        At(g,0,0);Assert.True(g.FilePersonalStory());Assert.True(g.PersonalStoryCompleted);Assert.Zero(g.maraWardStatus);
        g.Claim();g.Claim();Assert.True(g.camp.claimed);g.camp.nextRaid=99;return g;
    }
    public static Expedition Prepare(bool openChapter=true)
    {
        var g=FirstArc();var h=g.ByKey(Parcel.Mercy);var ward=h.above;
        if(openChapter){Use(g,h.Find(Fixture.Note),"Inspect");Assert.AreEqual(Expedition.MaraWardOpen,g.maraWardStatus);}
        Use(g,g.AlarmAt(ward.id),"Isolate alarm");
        At(g,h.x,h.z);g.Establish();var source=g.Current;Assert.AreEqual(Parcel.Mercy,source.id);source.nextRaid=99;
        g.bag=new Pack{limit=90};Assert.True(g.bag.Add(Item.Parts,9));Assert.True(g.bag.Add(Item.Wood,8));Assert.True(g.bag.Add(Item.Cloth,4));Assert.True(g.bag.Add(Item.Herbs,2));Assert.True(g.bag.Add(Item.Fuel));Assert.True(g.bag.Add(Item.Water,3));Assert.True(g.bag.Add(Item.Bandage,2));
        var station=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=34,worldZ=35};
        var generator=new Installation{kind=Facility.Generator,bay=1,placed=true,worldX=34,worldZ=49};
        foreach(var s in new[]{station,generator})
        {
            Assert.AreEqual("",g.CheckSite(s));StringAssert.StartsWith("Materials committed",g.PlaceSite(s));
            while(!s.Ready)g.Construct(s,"Work");
        }
        Assert.AreEqual("Medical workbench installed",g.InstallMercyClinic(station));
        Assert.AreEqual("Generator fueled",g.WaterAction("Fuel"));Assert.AreEqual("Stored 1 L",g.WaterAction("Deposit"));Assert.AreEqual("Stored 1 L",g.WaterAction("Deposit"));
        var p=g.camp.people[2];At(g,p.x,p.z-.5f,p.level);g.selectedCamp=source.id;
        g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));g.Recruit(p,"Follow");Assert.True(p.escort);
        p.level=0;p.x=source.GateX;p.z=source.GateZ;At(g,p.x,p.z);
        for(int i=0;i<100&&!p.joined;i++)g.Step(0,0,false,false,false,.05f);
        Assert.True(p.joined);Assert.AreEqual(source.id,p.homeId);
        p.hunger=p.thirst=5;p.x=35.5f;p.z=35;At(g,source.X,source.Z);g.selectedCamp=source.id;
        Assert.AreEqual("Emily • Medic",g.Assign(p,Duty.Medic,station.bay));
        Assert.AreEqual("",g.MercyClinicBlocker);return g;
    }
    public static void Batch(Expedition g)
    {
        var source=g.MercyClinicSource;var station=g.MercyClinicStation;
        int cloth=g.Stock(Item.Cloth),herbs=g.Stock(Item.Herbs),water=source.water;
        StringAssert.StartsWith("Medical supply batch queued",g.QueueMercyClinic(station));
        Assert.AreEqual(cloth-2,g.Stock(Item.Cloth));Assert.AreEqual(herbs-1,g.Stock(Item.Herbs));Assert.AreEqual(water-1,source.water);
        g.Advance(60);Assert.False(g.mercyClinicPending);
    }
    public static void NearStation(Expedition g)
    {var station=g.MercyClinicStation;At(g,station.X+1.4f,station.Z);g.selectedCamp=Parcel.Mercy;Assert.True(g.MaraWardNearStation);}
    [Test] public void ActualFirstArcNewPaidMercyBatchAndStoredReport()
    {
        var g=Prepare();Assert.True(g.MaraWardActive);Assert.True(ObjectiveInbox.Build(g).Any(x=>x.Kind==ObjectiveInboxKind.MaraWard));
        Assert.True(g.TrackMaraWard());Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(g.MercyClinicStation.X,x);Assert.AreEqual(g.MercyClinicStation.Z,z);
        Assert.AreEqual("Return to Mercy's workbench with verified evidence",g.FileMaraWard(false));
        Batch(g);Assert.AreEqual(Expedition.MaraWardBatch,g.maraWardStatus);Assert.AreEqual(1,g.maraWardBatchNumber);
        var source=g.MercyClinicSource;Assert.AreEqual(2,source.stores.Count(Item.Bandage));Assert.AreEqual(1,source.stores.Count(Item.Antiseptic));
        NearStation(g);Assert.True(g.MaraWardCanFileStocked);Assert.False(g.MaraWardCanFileTreated);
        int points=g.SkillPointsEarned;Assert.AreEqual("Ward supplies recorded",g.FileMaraWard(false));Assert.AreEqual(Expedition.MaraWardStocked,g.maraWardStatus);
        Assert.AreEqual(2,source.stores.Count(Item.Bandage));Assert.AreEqual(1,source.stores.Count(Item.Antiseptic));Assert.AreEqual(points,g.SkillPointsEarned);
        Assert.Zero(g.tracking);Assert.True(g.PersonalStoryCompleted);Assert.AreEqual("Living ward report already filed",g.FileMaraWard(false));
    }
    [Test] public void OldBatchCannotQualifyAndPaidLocalTreatmentSupportsDistinctReport()
    {
        var g=Prepare(false);Assert.Zero(g.maraWardStatus);
        StringAssert.StartsWith("Medical supply batch queued",g.QueueMercyClinic(g.MercyClinicStation));
        Use(g,g.ByKey(Parcel.Mercy).Find(Fixture.Note),"Inspect");g.selectedCamp=Parcel.Mercy;
        Assert.AreEqual(Expedition.MaraWardOpen,g.maraWardStatus);g.Advance(60);
        Assert.AreEqual(1,g.mercyClinicBatches);Assert.AreEqual(Expedition.MaraWardOpen,g.maraWardStatus);Assert.Zero(g.maraWardBatchNumber);
        Batch(g);Assert.AreEqual(2,g.maraWardBatchNumber);
        var source=g.MercyClinicSource;var patient=g.camp.people[2];
        At(g,source.X,source.Z);patient.x=g.MercyClinicStation.X+1.5f;patient.z=g.MercyClinicStation.Z;patient.hp=55;patient.woundSeverity=30;
        // The normal settlement menu permits remote supply, but the second
        // chapter must not treat it as Mara's physically witnessed care.
        g.Supply(patient,Item.Bandage);Assert.AreEqual(-1,g.maraWardPatient);
        NearStation(g);patient.x=g.X+.8f;patient.z=g.Z;patient.hp=55;patient.woundSeverity=30;
        int n=source.stores.Count(Item.Bandage);g.Supply(patient,Item.Bandage);
        Assert.AreEqual(n-1,source.stores.Count(Item.Bandage));Assert.Greater(patient.hp,55);Assert.AreEqual(patient.id,g.maraWardPatient);
        Assert.True(g.MaraWardCanFileTreated);int points=g.SkillPointsEarned;int bandages=source.stores.Count(Item.Bandage);
        Assert.AreEqual("Ward treatment recorded",g.FileMaraWard(true));Assert.AreEqual(Expedition.MaraWardTreated,g.maraWardStatus);
        Assert.AreEqual(points,g.SkillPointsEarned);Assert.AreEqual(bandages,source.stores.Count(Item.Bandage));
        Assert.AreEqual("Living ward report already filed",g.FileMaraWard(false));
        var other=FirstArc(SurvivorOrigin.Morgan);Assert.False(other.MaraWardActive);Assert.False(other.TrackMaraWard());
    }
}
