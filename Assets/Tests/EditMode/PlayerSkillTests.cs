using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class PlayerSkillTests
{
    [System.Serializable] sealed class OldRecord { public int version=1;public string data;public bool ended=false; }
    [Test] public void RealElapsedFatiguePoseWeights()=>FatiguePoseChecks.Run();
    [Test] public void FitnessPracticeActualSprintAndSavedProgress()
    {
        FitnessPracticeChecks.Run();var g=FitnessPracticeChecks.Trained();
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(g.fitnessExperience,copy.fitnessExperience);Assert.AreEqual(g.fitnessToday,copy.fitnessToday);
            Assert.AreEqual(g.FitnessPracticeDistance,copy.FitnessPracticeDistance,.001f);
            Assert.AreEqual(0,copy.TalentRank(PlayerSkill.Fitness));
            Assert.AreEqual(3,copy.skillExperience.Length);Assert.AreEqual(1,copy.FitnessRecovery,.001f);
        }
        finally{File.Delete(path);}
    }
    [Test] public void GardeningPracticeFeedsActualSoilAndPersists()
    {
        GardeningPracticeChecks.Run();var g=GardeningPracticeChecks.Trained();
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(2,copy.SkillXP(PlayerSkill.Gardening));Assert.AreEqual(g.SkillDaily(PlayerSkill.Gardening),copy.SkillDaily(PlayerSkill.Gardening));Assert.AreEqual(3,copy.skillExperience.Length);Assert.AreEqual(0,copy.TalentRank(PlayerSkill.Gardening));}
        finally{if(File.Exists(path))File.Delete(path);}
    }
    [Test] public void OldAppleCompostPersistsRealSoilAndPreservesFreshFruit()
    {
        GardeningPracticeChecks.Compost();
        var g=GardeningPracticeChecks.Ready(out var plot);plot.soil=60;
        g.locker.AddApple(g.MealNow-1);g.bag.AddApple(g.MealNow-10);g.bag.AddApple(g.MealNow+1000);
        Assert.AreEqual("Old apples composted • soil restored",g.Tend(plot,0,Expedition.CompostAppleAction));
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(78,copy.camp.At(0).soil);Assert.AreEqual(0,copy.locker.Count(Item.Apple));
            Assert.AreEqual(1,copy.bag.Count(Item.Apple));Assert.AreEqual(1,copy.bag.FreshAppleCount(copy.MealNow));
            Assert.AreEqual(0,copy.SkillXP(PlayerSkill.Gardening));
        }
        finally{if(File.Exists(path))File.Delete(path);}
    }
    [Test] public void MechanicsPracticeRealRepairsAndSeparateSavedRank()
    {
        MechanicsPracticeChecks.Run();var g=MechanicsPracticeChecks.Trained(out var car);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(2,copy.SkillXP(PlayerSkill.Mechanics));Assert.AreEqual(3,copy.skillExperience.Length);Assert.AreEqual(0,copy.TalentRank(PlayerSkill.Mechanics));Assert.AreEqual(car.parts[(int)CarPart.Tires],copy.fleet[0].parts[(int)CarPart.Tires]);}
        finally{if(File.Exists(path))File.Delete(path);}
    }
    [Test] public void NearbyCompanionFirstAidPracticePersistsAndRejectsRemoteCare()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999,X=8,Z=20,CameraX=8,CameraZ=20};
        g.Refresh(true);g.enemies.Clear();g.obstacles.Clear();
        var p=g.camp.people[0];p.joined=p.seen=p.team=true;p.order=Order.Stay;p.x=9;p.z=20;p.level=0;
        p.hp=60;p.bleedRate=1;p.woundSeverity=42;g.bag.Add(Item.Bandage);
        int n=g.bag.Count(Item.Bandage);g.Supply(p,Item.Bandage);
        Assert.AreEqual(1,g.SkillXP(PlayerSkill.Care));Assert.AreEqual(0,p.bleedRate);Assert.AreEqual(n-1,g.bag.Count(Item.Bandage));
        g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.camp.claimed=true;
        p.team=false;p.homeId=g.camp.id;p.x=-10;p.z=-9;p.hp=60;p.bleedRate=1;p.woundSeverity=42;
        g.locker.Add(Item.Bandage);g.Supply(p,Item.Bandage);
        Assert.AreEqual(0,p.bleedRate);Assert.AreEqual(1,g.SkillXP(PlayerSkill.Care));
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(1,copy.SkillXP(PlayerSkill.Care));Assert.AreEqual(1,copy.SkillDaily(PlayerSkill.Care));}
        finally{if(File.Exists(path))File.Delete(path);}
    }
    [Test] public void SkillsAndDailyCapsPersistThroughReload()
    {
        var g=new Expedition{day=2};
        g.skillExperience=new[]{11,4,20};g.skillToday=new[]{3,4,5};g.skillDay=2;
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(2,loaded.SkillRank(PlayerSkill.Trailcraft));Assert.AreEqual(1,loaded.SkillRank(PlayerSkill.Care));Assert.AreEqual(3,loaded.SkillRank(PlayerSkill.Workshop));
            Assert.AreEqual(4,loaded.SkillDaily(PlayerSkill.Care));Assert.AreEqual(0.88f,loaded.GatherMultiplier,.001f);
        }
        finally{File.Delete(file);}
    }
    [Test] public void OldSaveWithNoSkillsStartsAtRankZero()
    {
        var g=new Expedition();
        var data=Regex.Replace(JsonUtility.ToJson(g),",\"(?:skillExperience|skillToday)\":\\[[^\\]]*\\]","");
        data=Regex.Replace(data,",\"skillDay\":[^,}]+","");
        Assert.False(data.Contains("skillExperience"));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            File.WriteAllText(file,JsonUtility.ToJson(new OldRecord{data=data}));
            var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(0,loaded.SkillRank(PlayerSkill.Trailcraft));Assert.AreEqual(1,loaded.GatherMultiplier);
        }
        finally{File.Delete(file);}
    }
}
