using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MorganRefugeTests
{
    static void At(Expedition g,float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.climb=0;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,act);g.Progress();}
    static Fitting Note(Expedition g)=>g.ByKey(Parcel.School).items.Find(o=>o.label=="Principal's key file");
    static Expedition FirstAndClaim()
    {
        var g=new Expedition{scares=false,silence=999,minutes=450};Assert.True(g.ChooseOrigin(SurvivorOrigin.Morgan));g.enemies.Clear();
        var school=g.ByKey(Parcel.School);var gate=school.above.items.Find(o=>o.label=="Class 2B barricade");var desk=school.above.items.Find(o=>o.label=="Student desk");
        Use(g,Note(g),"Inspect");Assert.False(g.MorganRefugeDiscovered);Use(g,gate,"Release");
        if(!desk.state.open)Use(g,desk,"Open");Use(g,desk,"Search");for(int i=0;i<100&&!desk.state.searched;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
        Assert.True(desk.state.searched);Assert.AreEqual(3,g.PersonalStoryStage);At(g,0,0);Assert.True(g.FilePersonalStory());
        g.Claim();g.Claim();Assert.True(g.camp.claimed);g.camp.nextRaid=99;
        At(g,-2,-6);g.Salvage();At(g,5,-4);g.Salvage();Assert.AreEqual(6,g.bag.Count(Item.Wood));Assert.AreEqual(5,g.bag.Count(Item.Parts));
        At(g,school.x,school.z);Assert.True(g.Establish().Contains("claimed"));g.Current.nextRaid=99;return g;
    }
    static Installation PutBunk(Expedition g)
    {
        var school=g.ByKey(Parcel.School);At(g,school.x,school.z);
        var s=new Installation{kind=Facility.Bunk,bay=0,placed=true,worldX=-36,worldZ=-64};
        Assert.AreEqual("",g.CheckSite(s));Assert.True(g.PlaceSite(s).StartsWith("Materials committed"));return s;
    }
    static void Complete(Expedition g,Installation s)
    {for(int i=0;i<8&&s.work>0;i++)g.Construct(s,"Work");Assert.True(s.Ready);}
    [Test] public void PaidPhysicalBunkCancellationAndActualHistoricalReportSurviveSave()
    {
        var g=FirstAndClaim();Use(g,Note(g),"Inspect");Assert.True(g.MorganRefugeActive);Assert.True(g.TrackMorganRefuge());
        var s=PutBunk(g);Assert.AreEqual(3,g.bag.Count(Item.Wood));Assert.AreEqual(4,g.bag.Count(Item.Parts));
        Assert.AreSame(s,g.MorganRefugeBunk);Assert.False(g.MorganRefugeReady);
        Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(s.X,x);Assert.AreEqual(s.Z,z);
        Assert.True(g.Construct(s,"Cancel").StartsWith("Cancelled"));Assert.Null(g.MorganRefugeBunk);Assert.Zero(g.morganRefugePaidAt);
        s=PutBunk(g);Complete(g,s);Use(g,Note(g),"Inspect");Assert.True(g.MorganCanFilePrepared);Assert.False(g.MorganCanFileOccupied);
        Assert.True(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.MorganRefuge&&r.Status=="RETURN"&&r.Tracked));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try{
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.True(g.MorganRefugeReady);Assert.True(g.MorganCanFilePrepared);
            Assert.AreEqual(Expedition.MorganRefugeTracking,g.tracking);int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);
            Assert.AreEqual("Refuge prepared report filed",g.FileMorganRefuge(false));Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual(xp,g.SkillXP(PlayerSkill.Workshop));
            g.MorganRefugeBunk.hp=0;Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.AreEqual(Expedition.MorganRefugePrepared,g.morganRefugeStatus);Assert.False(g.MorganRefugeActive);Assert.AreEqual("Willow refuge report already filed",g.FileMorganRefuge(false));
        }finally{File.Delete(path);}
    }
    [Test] public void OlderExistingBunkRequiresPaidNewUpgradeOrRestoration()
    {
        var g=FirstAndClaim();var s=PutBunk(g);Complete(g,s);
        Assert.False(g.MorganRefugeDiscovered);Use(g,Note(g),"Inspect");
        Assert.True(g.MorganRefugeActive);Assert.Null(g.MorganRefugeBunk);Assert.False(g.MorganRefugeReady);
        // The existing destroyed facility is a fixture, not a new free bed.
        s.hp=0;int parts=g.bag.Count(Item.Parts);
        Assert.AreEqual("Repaired",g.Construct(s,"Repair"));Assert.AreEqual(parts-1,g.bag.Count(Item.Parts));
        Assert.True(g.MorganRefugeReady);Assert.AreSame(s,g.MorganRefugeBunk);
        var school=g.ByKey(Parcel.School);g.enemies.Add(new Infected(1890,school.x,school.z){level=school.above.Level});
        Assert.False(g.MorganCanFilePrepared);g.enemies.Clear();Assert.True(g.MorganCanFilePrepared);
    }
    [Test] public void MorganRefugeLabelsAreBilingual()
    {
        foreach(string key in new[]{"A classroom refuge","Claim Willow Academy as a settlement","Build or restore a paid bunk at Willow","Finish the paid Willow bunk","Secure both floors of Willow refuge","File prepared refuge report","File occupied refuge report","Refuge prepared report filed","Refuge occupied report filed"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
