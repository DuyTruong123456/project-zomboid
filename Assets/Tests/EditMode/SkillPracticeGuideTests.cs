using System;
using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class SkillPracticeGuideTests
{
    static Expedition Start()=>new Expedition{scares=false,silence=999,minutes=750};
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();}
    [Test] public void EveryThresholdAndDailyAllowanceIsExactIncludingMastery()
    {
        var g=Start();
        for(int skill=0;skill<3;skill++)
        for(int xp=0;xp<=20;xp++)
        for(int daily=0;daily<=5;daily++)
        {
            g.skillExperience[skill]=xp;g.skillToday[skill]=daily;g.skillDay=g.day;
            var p=SkillPracticeGuide.Progress(g,(PlayerSkill)skill);
            int rank=xp>=20?3:xp>=10?2:xp>=4?1:0;
            int target=xp<4?4:xp<10?10:20;
            Assert.AreEqual(rank,p.Rank);Assert.AreEqual(xp,p.XP);Assert.AreEqual(daily,p.Today);
            Assert.AreEqual(target,p.NextRankXP);Assert.AreEqual(target-xp,p.XPToNext);
            Assert.AreEqual(Math.Min(5-daily,20-xp),p.CanEarnToday);
            Assert.AreEqual(xp==20,p.Mastered);
            Assert.AreEqual(xp<20&&p.CanEarnToday>=p.XPToNext,p.CanRankToday);
        }
        g.skillExperience[0]=19;g.skillToday[0]=5;g.skillDay=g.day;g.day++;
        var next=SkillPracticeGuide.Progress(g,PlayerSkill.Trailcraft);
        Assert.AreEqual(0,next.Today);Assert.AreEqual(1,next.CanEarnToday);Assert.True(next.CanRankToday);
        Assert.AreEqual(5,g.skillToday[0],"reading tomorrow does not mutate old daily counters");
    }

    [Test] public void ActualExplorationAndMeaningfulCareChangeOnlyTheirOwnProgress()
    {
        var g=Start();
        for(int i=0;i<6;i++)At(g,(i%3-1)*60,(i/3-1)*60);
        var trail=SkillPracticeGuide.Progress(g,PlayerSkill.Trailcraft);
        Assert.AreEqual(5,trail.XP);Assert.AreEqual(5,trail.Today);Assert.AreEqual(0,trail.CanEarnToday);
        Assert.AreEqual(5,trail.XPToNext);Assert.False(trail.CanRankToday);
        At(g,0,0);Assert.AreEqual(5,SkillPracticeGuide.Progress(g,PlayerSkill.Trailcraft).XP);
        g.Consume(Item.Bandage);Assert.AreEqual(0,SkillPracticeGuide.Progress(g,PlayerSkill.Care).XP);
        g.health=70;g.bleeding=1;g.woundLoad=40;g.bag.Add(Item.Bandage);g.Consume(Item.Bandage);
        Assert.AreEqual(1,SkillPracticeGuide.Progress(g,PlayerSkill.Care).XP);
        g.camp.claimed=true;g.camp.nextRaid=99;g.camp.water=1;g.locker.Add(Item.Bandage);
        var infirmary=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=-6,worldZ=-7};
        g.camp.sites.Add(infirmary);g.woundLoad=50;g.health=70;g.enemies.Clear();
        Assert.AreEqual("Infirmary treatment complete",g.InfirmaryCare(infirmary));
        var care=SkillPracticeGuide.Progress(g,PlayerSkill.Care);
        Assert.AreEqual(3,care.XP);Assert.AreEqual(1,care.XPToNext);Assert.True(care.CanRankToday);
        Assert.AreEqual(0,SkillPracticeGuide.Progress(g,PlayerSkill.Workshop).XP);
    }

    [Test] public void ActualCraftAndManualConstructionGuideMatchesNominalAmountsAndCap()
    {
        var g=Start();g.camp.claimed=true;g.camp.nextRaid=99;
        g.bag.Add(Item.Wood);g.bag.Add(Item.Cloth);g.bag.Add(Item.Parts);
        g.Craft(3);
        Assert.True(g.fishingRig);Assert.AreEqual(1,SkillPracticeGuide.Progress(g,PlayerSkill.Workshop).XP);
        g.Craft(3);Assert.AreEqual(1,SkillPracticeGuide.Progress(g,PlayerSkill.Workshop).XP,"repeat without new success is not XP");
        var a=new Installation{kind=Facility.Hearth,bay=0,work=4};
        g.camp.sites.Add(a);Assert.AreEqual("Construction complete",g.Construct(a,"Work"));
        Assert.AreEqual(3,SkillPracticeGuide.Progress(g,PlayerSkill.Workshop).XP);
        g.Construct(a,"Work");Assert.AreEqual(3,SkillPracticeGuide.Progress(g,PlayerSkill.Workshop).XP);
        var b=new Installation{kind=Facility.Bunk,bay=1,work=4};g.camp.sites.Add(b);
        Assert.AreEqual("Construction complete",g.Construct(b,"Work"));
        var workshop=SkillPracticeGuide.Progress(g,PlayerSkill.Workshop);
        Assert.AreEqual(5,workshop.XP);Assert.AreEqual(0,workshop.CanEarnToday);
        Assert.AreEqual(1.08f,g.WorkshopMultiplier,.001f);
        int balance=g.SkillPointsAvailable,entries=g.entries.Count;
        foreach(PlayerSkill skill in Enum.GetValues(typeof(PlayerSkill)))
        {
            SkillPracticeGuide.Progress(g,skill);SkillPracticeGuide.Actions(skill);SkillPracticeGuide.RankEffect(skill);
        }
        Assert.AreEqual(balance,g.SkillPointsAvailable);Assert.AreEqual(entries,g.entries.Count);
    }

    [Test] public void PracticeActionRowsAndRealRankEffectsAreBoundedAndTranslated()
    {
        var g=Start();
        foreach(PlayerSkill skill in Enum.GetValues(typeof(PlayerSkill)))
        {
            var actions=SkillPracticeGuide.Actions(skill);if(skill==PlayerSkill.Fitness)Assert.AreEqual(1,actions.Count);else if(skill is PlayerSkill.Gardening or PlayerSkill.Mechanics or PlayerSkill.Husbandry)Assert.AreEqual(2,actions.Count);else Assert.That(actions.Count,Is.InRange(4,5));
            for(int i=0;i<actions.Count;i++)
            {
                Assert.Less(SkillPracticeGuide.ActionRowY(i)+1+SkillPracticeGuide.ActionRowHeight,SkillPracticeGuide.RequirementY);
                if(i+1<actions.Count)Assert.Less(SkillPracticeGuide.ActionRowY(i)+1+SkillPracticeGuide.ActionRowHeight,SkillPracticeGuide.ActionRowY(i+1));
            }
            foreach(var action in actions)
            {
                Assert.That(action.NominalXP,Is.InRange(1,3));
                Assert.AreNotEqual(action.Description,FieldLocalization.Translate(action.Description,true));
                Assert.AreEqual(action.Description,FieldLocalization.Translate(action.Description,false));
            }
            foreach(string source in new[]{SkillPracticeGuide.RankEffect(skill),SkillPracticeGuide.Requirement(skill)})
                Assert.AreNotEqual(source,FieldLocalization.Translate(source,true),source);
        }
        g.skillExperience=new[]{4,4,4};
        Assert.AreEqual(.94f,g.GatherMultiplier,.001f);Assert.AreEqual(.93f,g.QuietFootMultiplier,.001f);
        Assert.AreEqual(1,g.CareBonus);Assert.AreEqual(1.08f,g.WorkshopMultiplier,.001f);
        foreach(string text in new[]{"Practice guide","Back to skills","XP to next rank","Daily cap reached","XP still earnable today","Reachable today","More than today's allowance","Practice XP and permanent talent points are separate.","Actions that earn practice XP","Listed XP is before daily and mastery limits."})
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true),text);
    }
}
