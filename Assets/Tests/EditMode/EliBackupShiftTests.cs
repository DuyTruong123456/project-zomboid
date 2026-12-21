using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class EliBackupShiftTests
{
    static void At(Expedition g,float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,act);g.Progress();}
    static Expedition FirstReport()
    {
        var g=new Expedition{scares=false,silence=999};Assert.True(g.ChooseOrigin(SurvivorOrigin.RailTechnician));g.enemies.Clear();
        var yard=g.ByKey(RailYard.Id);var cache=yard.items.Find(o=>o.id==RailYard.Cache);
        Use(g,yard.Find(Fixture.Note),"Inspect");Assert.False(g.EliShiftDiscovered);
        Use(g,yard.Find(Fixture.Panel),"Switch on");Use(g,g.RailSignal,"Test freight signal");
        Use(g,cache,"Release");Use(g,cache,"Search");
        for(int i=0;i<80;i++){g.Step(0,0,false,false,false,.05f);g.Progress();}
        Assert.True(cache.state.searched);Use(g,cache,"Take");Assert.AreEqual(1,cache.state.stock);
        At(g,0,0);Assert.True(g.FilePersonalStory());Assert.False(g.EliShiftDiscovered);return g;
    }
    [Test] public void ActualSecondChapterPaidBackupTrialAndHistoricalGridChoicePersist()
    {
        var g=FirstReport();var yard=g.ByKey(RailYard.Id);var gen=yard.Find(Fixture.Generator);var panel=yard.Find(Fixture.Panel);
        int points=g.MissionSkillPoints;Use(g,yard.Find(Fixture.Note),"Inspect");Assert.True(g.EliShiftActive);
        Assert.True(g.TrackEliShift());Assert.True(g.Destination(out float tx,out float tz));Assert.AreEqual(gen.X,tx);Assert.AreEqual(gen.Z,tz);
        Assert.True(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.EliShift&&r.Tracked&&!ObjectiveInbox.IsChronicle(r,g.CampaignChapter)));
        Use(g,gen,"Repair");int afterRepair=g.SkillXP(PlayerSkill.Workshop);int cycles=gen.state.fuel;
        Use(g,gen,"Refuel");Assert.AreEqual(0,g.bag.Count(Item.Fuel));Assert.AreEqual(cycles+3,gen.state.fuel);
        Use(g,g.RailSignal,Expedition.EliTrialAction);Assert.AreEqual("Turn off the rail workshop breaker",g.notice);
        Use(g,panel,"Switch off");Use(g,gen,"Switch on");Assert.True(g.SignalLive);Assert.False(panel.state.on);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.True(g.EliShiftActive);Assert.AreEqual(Expedition.EliShiftTracking,g.tracking);Assert.Greater(g.eliShiftFuelAt,0);
            yard=g.ByKey(RailYard.Id);gen=yard.Find(Fixture.Generator);panel=yard.Find(Fixture.Panel);
            float now=g.MealNow;Use(g,g.RailSignal,Expedition.EliTrialAction);
            Assert.AreEqual(now+15,g.MealNow,.01f);Assert.AreEqual(Expedition.EliShiftTested,g.eliShiftStatus);
            Assert.True(g.EliCanFileBackup);Assert.False(g.EliCanFileMains);
            Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual(afterRepair,g.SkillXP(PlayerSkill.Workshop));
            Use(g,panel,"Switch on");Use(g,gen,"Switch off");At(g,g.RailSignal.X,g.RailSignal.Z-.65f);
            Assert.False(g.EliCanFileBackup);Assert.True(g.EliCanFileMains);Assert.AreEqual("Grid shift recorded",g.FileEliShift(false));
            Assert.True(g.SignalLive);Assert.False(gen.state.on);Assert.Zero(g.tracking);
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.AreEqual(Expedition.EliShiftMains,g.eliShiftStatus);Assert.False(g.EliShiftActive);
            Assert.AreEqual("Backup shift report already filed",g.FileEliShift(false));
            Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.EliShift));
        } finally {File.Delete(path);}
    }
    [Test] public void OlderSaveAndUnrelatedOriginsCannotInventASecondReport()
    {
        var g=FirstReport();g.RestoreEliShift();Assert.False(g.EliShiftDiscovered);
        g.eliShiftStatus=Expedition.EliShiftMains;g.tracking=Expedition.EliShiftTracking;g.RestoreEliShift();
        Assert.False(g.EliShiftDiscovered);Assert.Zero(g.tracking);
        var other=new Expedition{scares=false,silence=999};other.ChooseOrigin(SurvivorOrigin.Morgan);
        other.personalStoryStage=Expedition.PersonalStoryEnd;Use(other,other.ByKey(RailYard.Id).Find(Fixture.Note),"Inspect");
        Assert.False(other.EliShiftDiscovered);
    }
    [Test] public void ChapterLabelsAreBilingual()
    {
        foreach(string key in new[]{"The backup shift","Run backup signal trial","Refuel the rail workshop generator","Turn off the rail workshop breaker","Backup signal trial completed","File working backup report","File fuel conservation report","Backup shift recorded","Grid shift recorded"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
