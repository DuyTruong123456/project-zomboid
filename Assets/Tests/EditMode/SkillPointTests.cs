using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class SkillPointTests
{
    [System.Serializable] sealed class OldRecord {public int version=1;public string data;public bool ended=false;}
    static Expedition Clinic()
    {
        var g=new Expedition{scares=false,silence=999,Open=true};
        g.enemies.Clear();g.X=g.CameraX=14;g.Z=g.CameraZ=0;
        g.Refresh(true);g.Travel(0);g.Step(0,0,false,false,true,.016f);g.Progress();
        Assert.True(g.Kit);Assert.AreEqual(4,g.SkillPointsAvailable);
        return g;
    }
    [Test] public void TalentPurchasesAndClaimLedgerPersistThroughRealSave()
    {
        var g=Clinic();Assert.True(g.TrainTalent(PlayerSkill.Trailcraft));
        Assert.AreEqual(1,g.SkillPointsAvailable);Assert.AreEqual(1,g.TalentRank(PlayerSkill.Trailcraft));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(4,loaded.SkillPointsEarned);Assert.AreEqual(3,loaded.SkillPointsSpent);
            Assert.AreEqual(.96f,loaded.GatherMultiplier,.001f);Assert.AreEqual(g.SkillXP(PlayerSkill.Trailcraft),loaded.SkillXP(PlayerSkill.Trailcraft));
            loaded.Travel(0);loaded.Progress();Assert.AreEqual(1,loaded.SkillPointsAvailable);
        }
        finally{File.Delete(file);}
    }
    [Test] public void LegacySaveReceivesCreditForAlreadyCompletedObjectivesOnlyOnce()
    {
        var g=Clinic();
        string data=JsonUtility.ToJson(g);
        data=Regex.Replace(data,",\\\"skillPoint(?:Districts|Landmarks|Missions|Leads)\\\":[^,}]+","");
        data=Regex.Replace(data,",\\\"skillPersonalStoryRewarded\\\":[^,}]+","");
        data=Regex.Replace(data,",\\\"skillPointTalents\\\":\\[[^\\]]*\\]","");
        Assert.False(data.Contains("skillPointDistricts"));Assert.False(data.Contains("skillPointTalents"));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            File.WriteAllText(file,JsonUtility.ToJson(new OldRecord{data=data}));
            var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);Assert.AreEqual(4,loaded.SkillPointsAvailable);
            Assert.True(SaveSlots.Write(file,loaded));loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(4,loaded.SkillPointsEarned);loaded.Progress();Assert.AreEqual(4,loaded.SkillPointsAvailable);
        }
        finally{File.Delete(file);}
    }
    [Test] public void SpendingIsBoundedAndXpUnchanged()
    {
        var g=Clinic();
        Assert.False(g.TrainTalent((PlayerSkill)99));
        Assert.True(g.AwardPersonalStoryOnce());Assert.False(g.AwardPersonalStoryOnce());
        Assert.True(g.TrainTalent(PlayerSkill.Workshop));Assert.AreEqual(5,g.SkillPointCost(PlayerSkill.Workshop));
        Assert.False(g.TrainTalent(PlayerSkill.Workshop));Assert.AreEqual(1,g.TalentRank(PlayerSkill.Workshop));
        Assert.AreEqual(0,g.SkillXP(PlayerSkill.Workshop));Assert.AreEqual(1.05f,g.WorkshopMultiplier,.001f);
    }
}
