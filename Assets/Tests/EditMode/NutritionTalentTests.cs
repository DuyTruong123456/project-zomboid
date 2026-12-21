using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class NutritionTalentTests
{
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();}
    static Expedition Discover()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};
        for(int district=0;district<9;district++)At(g,(district%3-1)*60,(district/3-1)*60);
        foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.School,Parcel.Prison,Parcel.Cinema,Parcel.Zoo,Parcel.FireStation,Parcel.Mall})
        {var site=g.ByKey(id);At(g,site.x,site.z-site.d-1.2f);}
        Assert.GreaterOrEqual(g.SkillPointsEarned,18);return g;
    }
    [Test] public void EveryNutritionRankConsumesActualPreparedServingAndNoOtherResource()
    {
        var g=Discover();
        Assert.AreEqual(0,g.TalentRank(TalentPath.Nutrition));
        for(int rank=0;rank<=3;rank++)
        {
            if(rank>0)
            {
                int cost=new[]{3,5,7}[rank-1],before=g.SkillPointsAvailable;
                int[] xp=(int[])g.skillExperience.Clone();
                Assert.AreEqual(cost,g.SkillPointCost(TalentPath.Nutrition));Assert.True(g.TrainTalent(TalentPath.Nutrition));
                Assert.AreEqual(before-cost,g.SkillPointsAvailable);Assert.True(xp.SequenceEqual(g.skillExperience));
            }
            At(g,0,0);Assert.True(g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime));
            var oven=g.shelter.Find(Fixture.Microwave);At(g,oven.X,oven.Z+.67f);
            g.Act(oven,"Cook fish");
            Assert.AreEqual(0,g.bag.Count(Item.Fish));Assert.AreEqual(1,g.bag.Count(Item.Ration));
            int slot=g.bag.OldestMealSlot();Assert.True(g.bag.MealFresh(slot,g.MealNow));
            Assert.AreEqual(68+rank*3,g.FreshMealHungerRelief);
            int spent=g.SkillPointsSpent;
            g.hunger=95;g.Consume(Item.Ration,slot);
            Assert.AreEqual(95-(68+rank*3),g.hunger);
            Assert.AreEqual(0,g.bag.Count(Item.Ration));Assert.AreEqual(spent,g.SkillPointsSpent);
        }
        Assert.AreEqual(15,g.TalentSpent(TalentPath.Nutrition));Assert.AreEqual(0,g.SkillPointCost(TalentPath.Nutrition));
        Assert.False(g.TrainTalent(TalentPath.Nutrition));
        Assert.True(g.bag.AddMeal(g.MealNow+1));g.Advance(2);g.hunger=95;g.Consume(Item.Ration);
        Assert.AreEqual(76,g.hunger);Assert.AreEqual(0,g.bag.Count(Item.Ration));
        g.hunger=95;g.Consume(Item.Food);Assert.AreEqual(51,g.hunger);
        Assert.True(g.bag.AddMeal(g.MealNow+60));g.hunger=5;g.Consume(Item.Ration);Assert.AreEqual(0,g.hunger);
    }

    [Test] public void LegacyFiveRanksExpandAndNewRankNeverCreatesOverspendOrReward()
    {
        var g=Discover();g.skillPointTalents=new[]{1,1,1,1,1};
        int earned=g.SkillPointsEarned,available=g.SkillPointsAvailable;
        Assert.True(g.RestoreCounty());Assert.AreEqual(Expedition.TalentPathCount,g.skillPointTalents.Length);
        Assert.AreEqual(0,g.TalentRank(TalentPath.Nutrition));Assert.AreEqual(15,g.SkillPointsSpent);
        for(int i=0;i<5;i++)Assert.AreEqual(1,g.TalentRank((TalentPath)i));
        Assert.AreEqual(earned,g.SkillPointsEarned);Assert.AreEqual(available,g.SkillPointsAvailable);
        Assert.True(g.TrainTalent(TalentPath.Nutrition));Assert.AreEqual(18,g.SkillPointsSpent);
        Assert.True(g.RestoreCounty());Assert.AreEqual(71,g.FreshMealHungerRelief);
        Assert.AreEqual(earned,g.SkillPointsEarned);Assert.AreEqual(available-3,g.SkillPointsAvailable);
        g.skillPointTalents[5]=99;Assert.True(g.RestoreCounty());
        Assert.LessOrEqual(g.SkillPointsSpent,g.SkillPointsEarned);
        for(int i=0;i<5;i++)Assert.AreEqual(1,g.TalentRank((TalentPath)i));
        Assert.AreEqual(g.SkillPointsSpent,g.SpentSkillLedger().Sum(r=>r.Points));
        Assert.AreEqual(Expedition.TalentPathCount,g.SpentSkillLedger().Count);
    }

    [Test] public void PaginatedScreenLayoutAndBilingualNutritionTextRemainExact()
    {
        Assert.AreEqual(5,(int)TalentPath.Nutrition);
        for(int i=3;i<Expedition.TalentPathCount;i++)
        {
            Assert.LessOrEqual(TalentScreenLayout.SpecializationY(i)+TalentScreenLayout.SpecializationCardHeight,645);
            if(i+1<Expedition.TalentPathCount&&TalentScreenLayout.SpecializationPage(i)==TalentScreenLayout.SpecializationPage(i+1))
                Assert.Less(TalentScreenLayout.SpecializationY(i)+TalentScreenLayout.SpecializationCardHeight,TalentScreenLayout.SpecializationY(i+1));
        }
        for(int i=0;i<Expedition.TalentPathCount;i++)Assert.Less(TalentScreenLayout.SpentY(i)+TalentScreenLayout.SpentRowHeight,640);
        Assert.AreEqual("Dinh dưỡng",FieldLocalization.Translate(Expedition.TalentName(TalentPath.Nutrition),true));
        Assert.AreEqual("Đã phát triển năng khiếu • Dinh dưỡng",FieldLocalization.Translate("Talent developed • Nutrition",true));
        foreach(string text in new[]{"Nutrition","Fresh meal hunger relief","Fresh prepared meals satisfy more hunger. Stale meals and other foods are unchanged."})
        {
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true));
            Assert.AreEqual(text,FieldLocalization.Translate(text,false));
        }
    }
}
