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
            Assert.AreEqual(Expedition.TalentPathCount,loaded.skillPointTalents.Length);Assert.AreEqual(1,loaded.TalentRank(PlayerSkill.Trailcraft));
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
    [Test] public void FiveSlotSavePreservesEveryPriorRankThenNutritionRoundTrips()
    {
        var g=Clinic();
        for(int district=0;district<9;district++)
        {
            g.X=g.CameraX=(district%3-1)*60;g.Z=g.CameraZ=(district/3-1)*60;
            g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Progress();
        }
        foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.School,Parcel.Prison,Parcel.Cinema,Parcel.Zoo})
        {
            var site=g.ByKey(id);g.X=g.CameraX=site.x;g.Z=g.CameraZ=site.z-site.d-1.2f;
            g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Progress();
        }
        Assert.GreaterOrEqual(g.SkillPointsEarned,18);
        g.skillPointTalents=new[]{1,1,1,1,1};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            int earned=g.SkillPointsEarned,available=g.SkillPointsAvailable;
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(Expedition.TalentPathCount,loaded.skillPointTalents.Length);Assert.AreEqual(15,loaded.SkillPointsSpent);
            Assert.AreEqual(available,loaded.SkillPointsAvailable);Assert.AreEqual(0,loaded.TalentRank(TalentPath.Nutrition));
            for(int i=0;i<5;i++)Assert.AreEqual(1,loaded.TalentRank((TalentPath)i));
            Assert.True(loaded.TrainTalent(TalentPath.Nutrition));
            Assert.True(SaveSlots.Write(file,loaded));loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(earned,loaded.SkillPointsEarned);Assert.AreEqual(18,loaded.SkillPointsSpent);
            Assert.AreEqual(1,loaded.TalentRank(TalentPath.Nutrition));Assert.AreEqual(71,loaded.FreshMealHungerRelief);
            Assert.AreEqual(available-3,loaded.SkillPointsAvailable);
            for(int i=0;i<5;i++)Assert.AreEqual(1,loaded.TalentRank((TalentPath)i));
        }
        finally{File.Delete(file);}
    }
    [Test] public void SixSlotLegacySavePreservesRanksThenWeatherwisePurchaseRoundTrips()
    {
        var g=Clinic();
        for(int district=0;district<9;district++)
        {
            g.X=g.CameraX=(district%3-1)*60;g.Z=g.CameraZ=(district/3-1)*60;
            g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Progress();
        }
        foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.School,Parcel.Prison,Parcel.Cinema,Parcel.Zoo,Parcel.FireStation,Parcel.Mall,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.TestZone,RailYard.Id})
        {
            var site=g.ByKey(id);g.X=g.CameraX=site.x;g.Z=g.CameraZ=site.z-site.d-1.2f;
            g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Progress();
        }
        Assert.GreaterOrEqual(g.SkillPointsEarned,21);
        g.skillPointTalents=new[]{1,1,1,1,1,1};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            int earned=g.SkillPointsEarned,available=g.SkillPointsAvailable;
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(7,loaded.skillPointTalents.Length);Assert.AreEqual(18,loaded.SkillPointsSpent);
            Assert.AreEqual(available,loaded.SkillPointsAvailable);Assert.AreEqual(0,loaded.TalentRank(TalentPath.Weatherwise));
            for(int i=0;i<6;i++)Assert.AreEqual(1,loaded.TalentRank((TalentPath)i));
            Assert.True(loaded.TrainTalent(TalentPath.Weatherwise));
            Assert.True(SaveSlots.Write(file,loaded));loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(earned,loaded.SkillPointsEarned);Assert.AreEqual(21,loaded.SkillPointsSpent);
            Assert.AreEqual(1,loaded.TalentRank(TalentPath.Weatherwise));Assert.AreEqual(13,loaded.WeatherCareMinutes);
            Assert.AreEqual(available-3,loaded.SkillPointsAvailable);
            for(int i=0;i<6;i++)Assert.AreEqual(1,loaded.TalentRank((TalentPath)i));
        }
        finally{File.Delete(file);}
    }
    [Test] public void SpecializationLabelsAndDevelopNoticeAreVietnamese()
    {
        Assert.AreEqual("Sức bền",FieldLocalization.Translate(Expedition.TalentName(TalentPath.Endurance),true));
        Assert.AreEqual("Lục soát",FieldLocalization.Translate(Expedition.TalentName(TalentPath.Scavenging),true));
        Assert.AreEqual("Dinh dưỡng",FieldLocalization.Translate(Expedition.TalentName(TalentPath.Nutrition),true));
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
