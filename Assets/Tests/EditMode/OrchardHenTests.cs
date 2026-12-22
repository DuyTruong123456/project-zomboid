using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class OrchardHenTests
{
    [Test] public void ActualCareAndMeal()=>OrchardHenChecks.Run();
    [Test] public void SeasonalAnimalBehavior()=>OrchardHenChecks.SeasonalRoost();
    [Test] public void PaidHusbandryPracticeAndSave()
    {
        OrchardHenChecks.Husbandry();
        var g=new Expedition{husbandryExperience=7,husbandryToday=2,husbandryDay=1};
        string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(7,copy.SkillXP(PlayerSkill.Husbandry));Assert.AreEqual(2,copy.SkillDaily(PlayerSkill.Husbandry));Assert.AreEqual(0,copy.TalentRank(PlayerSkill.Husbandry));
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
        var legacy=JsonUtility.FromJson<Expedition>("{\"day\":1}");Assert.Zero(legacy.SkillXP(PlayerSkill.Husbandry));
    }
    [Test] public void ActualAmbientAndThreatCalls()=>OrchardHenChecks.HenAlarmChecks();
    [Test] public void ExistingSaveAndPaidCare()
    {
        var g=new Expedition{henFeed=700,henWater=600,henProgress=450,henEggs=1,henX=OrchardHen.X+.2f};
        var r=JsonUtility.FromJson<Expedition>(JsonUtility.ToJson(g));r.RestoreHen();
        Assert.AreEqual(700,r.henFeed);Assert.AreEqual(600,r.henWater);Assert.AreEqual(450,r.henProgress);Assert.AreEqual(1,r.henEggs);
        var legacy=JsonUtility.FromJson<Expedition>("{\"day\":1}");legacy.RestoreHen();
        Assert.AreEqual(0,legacy.henEggs);Assert.AreEqual(OrchardHen.X,legacy.henX);
    }
}
