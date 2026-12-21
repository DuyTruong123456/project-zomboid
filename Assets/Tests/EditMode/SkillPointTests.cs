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
    [Test] public void OldThreeSlotTalentArrayAndNewSpecializationsRoundTrip()
    {
        var g=Clinic();g.skillPointTalents=new[]{1,0,0};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(5,loaded.skillPointTalents.Length);Assert.AreEqual(1,loaded.TalentRank(PlayerSkill.Trailcraft));
            Assert.AreEqual(1,loaded.SkillPointsAvailable);
            Assert.AreEqual(0,loaded.TalentRank(TalentPath.Endurance));Assert.AreEqual(0,loaded.TalentRank(TalentPath.Scavenging));
            // More genuine map discoveries fund both new paths on one ledger.
            for(int district=0;district<9;district++)
            {
                loaded.level=0;loaded.X=loaded.CameraX=(district%3-1)*60;loaded.Z=loaded.CameraZ=(district/3-1)*60;
                loaded.Refresh(true);loaded.Travel(0);loaded.enemies.Clear();loaded.Progress();
            }
            Assert.True(loaded.TrainTalent(TalentPath.Endurance));Assert.True(loaded.TrainTalent(TalentPath.Scavenging));
            int earned=loaded.SkillPointsEarned;
            Assert.True(SaveSlots.Write(file,loaded));loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(earned,loaded.SkillPointsEarned);Assert.AreEqual(9,loaded.SkillPointsSpent);
            Assert.AreEqual(1,loaded.TalentRank(TalentPath.Endurance));Assert.AreEqual(1,loaded.TalentRank(TalentPath.Scavenging));
            Assert.AreEqual(.95f,loaded.SprintStaminaMultiplier,.001f);Assert.AreEqual(.93f,loaded.SearchDurationMultiplier,.001f);
            Assert.AreEqual(3,loaded.skillExperience.Length);Assert.AreEqual(3,loaded.skillToday.Length);
        }
        finally{File.Delete(file);}
    }
    [Test] public void SpecializationLabelsAndDevelopNoticeAreVietnamese()
    {
        Assert.AreEqual("Sức bền",FieldLocalization.Translate(Expedition.TalentName(TalentPath.Endurance),true));
        Assert.AreEqual("Lục soát",FieldLocalization.Translate(Expedition.TalentName(TalentPath.Scavenging),true));
        Assert.AreEqual("Đã phát triển năng khiếu • Sức bền",FieldLocalization.Translate("Talent developed • Endurance",true));
        Assert.AreEqual("Talent developed • Endurance",FieldLocalization.Translate("Talent developed • Endurance",false));
        Assert.AreEqual("Chuyên môn",FieldLocalization.Translate("Specializations",true));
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
