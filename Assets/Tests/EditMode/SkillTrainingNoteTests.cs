using System;
using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class SkillTrainingNoteTests
{
    static Expedition Start()=>new Expedition{scares=false,silence=999,minutes=740};
    internal static Fitting[] Notes(Expedition g)=>new[]{
        g.ByKey(Parcel.Market).items.Find(o=>o.label==Expedition.ColdStoreTrainingNote),
        g.ByKey(Parcel.Mall+400).items.Find(o=>o.label==Expedition.MaintenanceTrainingNote),
        g.ByKey(Parcel.ObservationPost).items.Find(o=>o.label=="Observation log"),
        g.ByKey(Parcel.School+400).items.Find(o=>o.label==Expedition.SchoolTrainingNote)};
    static void At(Expedition g,float x,float z,int level)
    {g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();}
    internal static void Reach(Expedition g,Fitting note)
    {
        Assert.NotNull(note);
        foreach(float radius in new[]{.55f,.88f,1.15f,1.45f,1.75f,1.95f})
        for(int i=0;i<24;i++)
        {
            float angle=i*.2617994f;float x=note.X+radius*(float)Math.Cos(angle),z=note.Z+radius*(float)Math.Sin(angle);
            if(!note.house.Contains(x,z)||!note.house.Sight(x,z,note.X,note.Z))continue;
            At(g,x,z,note.house.Level);
            if(g.inside==note.house&&!g.obstacles.Exists(b=>b.Overlaps(x,z)))return;
        }
        Assert.Fail("No actual reachable position at "+note.Title);
    }

    [Test] public void FourAuthoredNotesAwardOnePointOnExplicitSafeStudyOnlyOnce()
    {
        var g=Start();
        foreach(var note in Notes(g))
        {
            Reach(g,note);
            Assert.AreEqual(Fixture.Note,note.kind);
            Assert.True(note.Actions(g).Contains("Study training notes"));
            int before=g.TrainingSkillPoints,earned=g.SkillPointsEarned,stock=note.state.stock,load=g.bag.Load,xp=g.SkillXP(PlayerSkill.Workshop);
            float minute=g.minutes;
            g.Act(note,"Inspect");
            Assert.AreEqual(note.house.clue,g.notice,"ordinary authored clue is unchanged");
            Assert.AreEqual(before,g.TrainingSkillPoints,"normal authored inspection never pays training");
            g.Act(note,"Study training notes");
            Assert.AreEqual(before+1,g.TrainingSkillPoints);Assert.AreEqual(earned+1,g.SkillPointsEarned);
            Assert.AreEqual(8f,g.minutes-minute,.01f);Assert.AreEqual(stock,note.state.stock);Assert.AreEqual(load,g.bag.Load);
            Assert.AreEqual(xp,g.SkillXP(PlayerSkill.Workshop));
            Assert.False(note.Actions(g).Contains("Study training notes"));
            minute=g.minutes;g.Act(note,"Study training notes");
            Assert.AreEqual(minute,g.minutes);Assert.AreEqual(before+1,g.TrainingSkillPoints);
        }
        Assert.AreEqual(4,g.TrainingSkillPoints);
        Assert.AreEqual(81,Expedition.MaximumSkillPoints);
        Assert.AreEqual(g.SkillPointsEarned,g.EarnedSkillLedger().Sum(r=>r.Points));
        Assert.AreEqual(4,g.EarnedSkillLedger().Count(r=>r.Kind==SkillLedgerKind.Training));
    }

    [Test] public void WrongFloorDangerRemoteFakeAndSchoolLibraryDoNotAwardOrSpendTime()
    {
        var g=Start();var note=Notes(g)[1];
        Reach(g,note);float minute=g.minutes;
        g.level=0;g.Act(note,"Study training notes");Assert.AreEqual(0,g.TrainingSkillPoints);Assert.AreEqual(minute,g.minutes);
        Reach(g,note);minute=g.minutes;g.enemies.Add(new Infected(999,g.X+.5f,g.Z){level=g.level,intent=Intent.Hunt});
        g.Act(note,"Study training notes");Assert.AreEqual(0,g.TrainingSkillPoints);Assert.AreEqual(minute,g.minutes);g.enemies.Clear();
        g.Act(new Fitting{house=note.house,kind=Fixture.Note,label=note.label,id=note.id,state=new Change()}, "Study training notes");
        Assert.AreEqual(0,g.TrainingSkillPoints);
        At(g,note.house.x+20,note.house.z,0);g.Act(note,"Study training notes");Assert.AreEqual(0,g.TrainingSkillPoints);
        var library=g.ByKey(Parcel.School).items.Find(o=>o.label=="Library");
        Assert.NotNull(library);Assert.False(library.Actions(g).Contains("Study training notes"));
        Assert.AreEqual(0,g.TrainingSkillPoints);
    }

    [Test] public void RestoreKeepsExistingClaimsNoRetroactiveCreditAndMasksInvalidBits()
    {
        var g=Start();
        foreach(var note in Notes(g))Reach(g,note);
        int oldEarned=g.SkillPointsEarned;
        Assert.True(g.RestoreCounty());Assert.AreEqual(0,g.TrainingSkillPoints);Assert.AreEqual(oldEarned,g.SkillPointsEarned);
        var first=Notes(g)[0];Reach(g,first);g.Act(first,"Study training notes");int earned=g.SkillPointsEarned;
        g.skillPointTraining|=int.MinValue;
        Assert.True(g.RestoreCounty());Assert.AreEqual(1,g.TrainingSkillPoints);Assert.AreEqual(earned,g.SkillPointsEarned);
        Assert.AreEqual(1,g.skillPointTraining);
        first=Notes(g)[0];Reach(g,first);float before=g.minutes;g.Act(first,"Study training notes");
        Assert.AreEqual(before,g.minutes);Assert.AreEqual(1,g.TrainingSkillPoints);
        Assert.AreEqual(earned,g.SkillPointsEarned);
    }

    [Test] public void MaximumLedgerAndBilingualAuthoredTrainingTitlesAreExact()
    {
        var g=Start();g.skillPointDistricts=511;g.skillPointLandmarks=(1<<20)-1;g.skillPointMissions=(1<<20)-1;
        g.skillPointLeads=(1<<6)-1;g.skillPersonalStoryRewarded=true;g.skillPointTraining=7;
        Assert.AreEqual(80,g.SkillPointsEarned,"old three claims retain their exact point total");
        g.skillPointTraining=15;Assert.AreEqual(81,g.SkillPointsEarned);Assert.AreEqual(81,g.EarnedSkillLedger().Sum(r=>r.Points));
        Assert.True(g.EarnedSkillLedger().Where(r=>r.Kind==SkillLedgerKind.Training).All(r=>r.Title=="Previously recorded training"));
        foreach(var note in Notes(g))Reach(g,note);
        foreach(var row in g.EarnedSkillLedger().Where(r=>r.Kind==SkillLedgerKind.Training))
        {
            Assert.AreNotEqual("Previously recorded training",row.Title);
            Assert.AreNotEqual(row.Title,FieldLocalization.Translate(row.Title,true));
            Assert.AreEqual(row.Title,FieldLocalization.Translate(row.Title,false));
            Assert.AreNotEqual(row.Category,FieldLocalization.Translate(row.Category,true));
        }
        foreach(string text in new[]{"Study training notes","Training","Previously recorded training","Approach the training notes","Clear threats before studying","Unique training notes earn one point each.",
            "Training notes studied • Cold-store training notes","Training notes studied • Maintenance training log","Training notes studied • Observation training notes","Training notes studied • Willow preparedness notes"})
        {Assert.AreNotEqual(text,FieldLocalization.Translate(text,true));Assert.AreEqual(text,FieldLocalization.Translate(text,false));}
    }
}
