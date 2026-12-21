using System;
using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class WeatherwiseTalentTests
{
    static void At(Expedition g,float x,float z)
    {g.level=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();}
    static Expedition Discover()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};
        for(int district=0;district<9;district++)At(g,(district%3-1)*60,(district/3-1)*60);
        foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.School,Parcel.Prison,Parcel.Cinema,Parcel.Zoo,Parcel.FireStation,Parcel.Mall,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.TestZone,RailYard.Id})
        {var site=g.ByKey(id);At(g,site.x,site.z-site.d-1.2f);}
        Assert.GreaterOrEqual(g.SkillPointsEarned,21);return g;
    }
    [Test] public void EveryRankShortensActualStoveAndCampfireRecoveryWithRealCosts()
    {
        var g=Discover();
        for(int rank=0;rank<=3;rank++)
        {
            if(rank>0)
            {
                int before=g.SkillPointsAvailable,cost=new[]{3,5,7}[rank-1];int[] xp=(int[])g.skillExperience.Clone();
                Assert.True(g.TrainTalent(TalentPath.Weatherwise));Assert.AreEqual(before-cost,g.SkillPointsAvailable);
                Assert.True(xp.SequenceEqual(g.skillExperience));
            }
            int duration=15-rank*2;Assert.AreEqual(duration,g.WeatherCareMinutes);
            At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;
            var stove=g.camp.sites.Find(s=>s.kind==Facility.Hearth);
            if(stove==null){stove=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(stove);}
            g.wetness=85;g.chill=75;
            float minute=g.minutes;
            Assert.AreEqual("Need one plank to light the stove",g.DryAtHearth(stove));
            Assert.AreEqual(minute,g.minutes);Assert.AreEqual(85,g.wetness);
            Assert.True(g.locker.Add(Item.Wood));int stock=g.Stock(Item.Wood);
            Assert.AreEqual("Dried and warmed up",g.DryAtHearth(stove));
            Assert.AreEqual(duration,g.minutes-minute,.01f);Assert.AreEqual(stock-1,g.Stock(Item.Wood));
            Assert.LessOrEqual(g.wetness,28);Assert.LessOrEqual(g.chill,20);
            At(g,Foxglove.RingX,Foxglove.RingZ+1.2f);
            g.fieldFireFuel=0;g.minutes=750;
            Assert.True(g.bag.Add(Item.Wood));
            Assert.AreEqual("Campfire lit",g.TendFieldFire("Add fuel"));Assert.False(g.Raining);
            g.wetness=70;g.chill=75;minute=g.minutes;
            Assert.AreEqual("Warmed by campfire",g.TendFieldFire("Warm up"));
            Assert.AreEqual(duration,g.minutes-minute,.01f);
            Assert.AreEqual(120-duration,g.fieldFireFuel,.01f);
            Assert.LessOrEqual(g.wetness,48);Assert.LessOrEqual(g.chill,52);
            g.enemies.Add(new Infected(999,g.X+.5f,g.Z));minute=g.minutes;
            Assert.AreEqual("Campfire unsafe • clear infected",g.TendFieldFire("Warm up"));Assert.AreEqual(minute,g.minutes);
            g.enemies.Clear();
        }
        Assert.AreEqual(15,g.TalentSpent(TalentPath.Weatherwise));Assert.AreEqual(0,g.SkillPointCost(TalentPath.Weatherwise));
        Assert.False(g.TrainTalent(TalentPath.Weatherwise));Assert.AreEqual(80,Expedition.MaximumSkillPoints);
    }

    [Test] public void SixLegacyRanksAndNewPurchasePreserveCurrencyAndDoNotAlterOtherTalents()
    {
        var g=Discover();g.skillPointTalents=new[]{1,1,1,1,1,1};
        int earned=g.SkillPointsEarned,available=g.SkillPointsAvailable;
        Assert.True(g.RestoreCounty());Assert.AreEqual(7,g.skillPointTalents.Length);
        Assert.AreEqual(18,g.SkillPointsSpent);Assert.AreEqual(available,g.SkillPointsAvailable);
        Assert.AreEqual(0,g.TalentRank(TalentPath.Weatherwise));
        Assert.True(g.TrainTalent(TalentPath.Weatherwise));Assert.True(g.RestoreCounty());
        Assert.AreEqual(earned,g.SkillPointsEarned);Assert.AreEqual(available-3,g.SkillPointsAvailable);
        Assert.AreEqual(21,g.SkillPointsSpent);Assert.AreEqual(13,g.WeatherCareMinutes);
        for(int i=0;i<6;i++)Assert.AreEqual(1,g.TalentRank((TalentPath)i));
        Assert.AreEqual(.95f,g.SprintStaminaMultiplier,.001f);Assert.AreEqual(.93f,g.SearchDurationMultiplier,.001f);
        Assert.AreEqual(71,g.FreshMealHungerRelief);Assert.AreEqual(7,g.SpentSkillLedger().Count);
        Assert.AreEqual(g.SkillPointsSpent,g.SpentSkillLedger().Sum(r=>r.Points));
    }

    [Test] public void SevenPathLayoutPagesEverySpecializationAndAllSpentRowsAndTranslates()
    {
        Assert.AreEqual(6,(int)TalentPath.Weatherwise);Assert.AreEqual(2,TalentScreenLayout.SpecializationPageCount);
        int next=3;
        for(int page=0;page<TalentScreenLayout.SpecializationPageCount;page++)
        {
            Assert.AreEqual(next,TalentScreenLayout.SpecializationFirst(page));
            for(;next<TalentScreenLayout.SpecializationEnd(page);next++)
            {
                Assert.AreEqual(page,TalentScreenLayout.SpecializationPage(next));
                Assert.GreaterOrEqual(TalentScreenLayout.SpecializationY(next),251);
                Assert.Less(TalentScreenLayout.SpecializationY(next)+TalentScreenLayout.SpecializationCardHeight,645);
            }
        }
        Assert.AreEqual(Expedition.TalentPathCount,next);
        for(int i=0;i<Expedition.TalentPathCount;i++)
            Assert.Less(TalentScreenLayout.SpentY(i)+TalentScreenLayout.SpentRowHeight,640);
        Assert.AreEqual("Ứng phó thời tiết",FieldLocalization.Translate("Weatherwise",true));
        Assert.AreEqual("Đã phát triển năng khiếu • Ứng phó thời tiết",FieldLocalization.Translate("Talent developed • Weatherwise",true));
        foreach(string text in new[]{"Weatherwise","Drying and warming time","Dry clothes at a stove or warm by a lit campfire in less time. Fixed recovery and plank cost stay the same.","min"})
        {Assert.AreNotEqual(text,FieldLocalization.Translate(text,true));Assert.AreEqual(text,FieldLocalization.Translate(text,false));}
    }
}
