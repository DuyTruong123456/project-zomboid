using System;
using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class ExpertMendingTests
{
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();}
    internal static void AtTable(Expedition g)
    {var table=g.shelter.Find(Fixture.Table);At(g,table.X,table.Z-.85f);}
    static Expedition Start()=>new Expedition{scares=false,silence=999,minutes=740};
    internal static Expedition TrainActualMastery()
    {
        var g=Start();g.camp.claimed=true;g.camp.nextRaid=99;
        At(g,-2,-6);Assert.True(g.locker.Add(Item.Wood,1));Assert.True(g.locker.Add(Item.Parts,22));
        var stove=new Installation{bay=1,kind=Facility.Hearth};
        Assert.AreEqual("Materials committed • work here or assign a builder",g.PlaceSite(stove));
        while(!stove.Ready)g.Construct(stove,"Work");
        Assert.AreEqual(2,g.SkillXP(PlayerSkill.Workshop));Assert.False(g.ExpertMendingUnlocked);
        // Each staged wear represents a damaged real built fixture, then each
        // actual repair consumes one unit of the legitimate locker scrap stock.
        while(g.SkillXP(PlayerSkill.Workshop)<20)
        {
            if(g.SkillDaily(PlayerSkill.Workshop)==5){g.day++;g.minutes=740;}
            stove.hp=stove.MaxHealth-20;
            int before=g.Stock(Item.Parts),previous=g.SkillXP(PlayerSkill.Workshop);
            Assert.AreEqual("Repaired",g.Construct(stove,"Repair"));
            Assert.AreEqual(before-1,g.Stock(Item.Parts));
            Assert.AreEqual(previous+1,g.SkillXP(PlayerSkill.Workshop));
            Assert.AreEqual(previous+1==20,g.ExpertMendingUnlocked);
        }
        Assert.AreEqual(3,g.SkillRank(PlayerSkill.Workshop));Assert.True(g.ExpertMendingUnlocked);
        return g;
    }

    [Test] public void ActualPracticeNotPurchasedTalentUnlocksExpertMending()
    {
        var g=TrainActualMastery();
        Assert.AreEqual(20,g.SkillXP(PlayerSkill.Workshop));Assert.AreEqual(0,g.TalentRank(PlayerSkill.Workshop));
        var purchased=Start();
        for(int district=0;district<9;district++)At(purchased,(district%3-1)*60,(district/3-1)*60);
        foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.School,Parcel.Prison,Parcel.Cinema,Parcel.Zoo,Parcel.FireStation,Parcel.Mall})
        {var site=purchased.ByKey(id);At(purchased,site.x,site.z-site.d-1.2f);}
        Assert.True(purchased.TrainTalent(TalentPath.Workshop));Assert.True(purchased.TrainTalent(TalentPath.Workshop));Assert.True(purchased.TrainTalent(TalentPath.Workshop));
        Assert.AreEqual(3,purchased.TalentRank(PlayerSkill.Workshop));Assert.AreEqual(0,purchased.SkillXP(PlayerSkill.Workshop));
        AtTable(purchased);purchased.gear[1]=(int)Item.Coat+1;purchased.damage[1]=80;
        Assert.True(purchased.bag.Add(Item.Cloth));float minute=purchased.minutes;
        Assert.AreEqual("Expert mending requires Workshop mastery",purchased.ExpertMendWornGarment(1));
        Assert.AreEqual(80,purchased.damage[1]);Assert.AreEqual(minute,purchased.minutes);Assert.AreEqual(1,purchased.bag.Count(Item.Cloth));
    }

    [Test] public void RealExpertMendRepairsWornAndPackedConditionsWithFiniteClothAndEightMinutes()
    {
        var g=TrainActualMastery();AtTable(g);
        g.gear[1]=(int)Item.Coat+1;g.damage[1]=80;g.coatExposureCarry=.6f;
        Assert.True(g.locker.Add(Item.Cloth,2));
        int earned=g.SkillPointsEarned,spent=g.SkillPointsSpent;float before=g.minutes;
        Assert.AreEqual("Expert mending complete",g.ExpertMendWornGarment(1));
        Assert.AreEqual(30,g.damage[1]);Assert.AreEqual(.7f,g.GarmentProtection(1),.001f);
        Assert.AreEqual(0,g.coatExposureCarry);Assert.AreEqual(8f,g.minutes-before,.01f);Assert.AreEqual(1,g.locker.Count(Item.Cloth));
        g.Unequip(1);int slot=Array.FindIndex(g.bag.ids,i=>i==(int)Item.Coat);Assert.GreaterOrEqual(slot,0);
        Assert.AreEqual(30,g.bag.wear[slot]);before=g.minutes;
        Assert.AreEqual("Expert mending complete",g.ExpertMendPackedGarment(slot));
        Assert.AreEqual(0,g.bag.wear[slot]);Assert.AreEqual(0,g.locker.Count(Item.Cloth));Assert.AreEqual(8f,g.minutes-before,.01f);
        g.Equip(slot);Assert.AreEqual(0,g.damage[1]);
        Assert.AreEqual(20,g.SkillXP(PlayerSkill.Workshop));Assert.AreEqual(spent,g.SkillPointsSpent);Assert.AreEqual(earned,g.SkillPointsEarned);
        // Existing standard action remains exactly 35 points / 12 minutes even at mastery.
        g.gear[3]=(int)Item.Boots+1;g.damage[3]=80;Assert.True(g.bag.Add(Item.Cloth));before=g.minutes;
        Assert.AreEqual("Clothing mended",g.MendWornGarment(3));Assert.AreEqual(45,g.damage[3]);Assert.AreEqual(12f,g.minutes-before,.01f);
    }

    [Test] public void ExpertMendRejectsRemoteDangerMissingClothAndPreviouslyPristineGear()
    {
        var g=TrainActualMastery();g.gear[1]=(int)Item.Coat+1;g.damage[1]=80;Assert.True(g.bag.Add(Item.Cloth));
        At(g,30,30);float minute=g.minutes;
        Assert.AreEqual("Return to a safe shelter table or camp workshop",g.ExpertMendWornGarment(1));
        Assert.AreEqual(minute,g.minutes);Assert.AreEqual(1,g.bag.Count(Item.Cloth));
        AtTable(g);g.enemies.Add(new Infected(999,g.X+.5f,g.Z));minute=g.minutes;
        Assert.AreEqual("Return to a safe shelter table or camp workshop",g.ExpertMendWornGarment(1));Assert.AreEqual(minute,g.minutes);
        g.enemies.Clear();Assert.True(g.bag.Take(Item.Cloth));
        Assert.AreEqual("Need one cloth to mend clothing",g.ExpertMendWornGarment(1));Assert.AreEqual(80,g.damage[1]);
        Assert.True(g.bag.Add(Item.Cloth));g.damage[1]=0;minute=g.minutes;
        Assert.AreEqual("Clothing already in good condition",g.ExpertMendWornGarment(1));
        Assert.AreEqual("Select a real worn garment",g.ExpertMendWornGarment(0));
        Assert.AreEqual(1,g.bag.Count(Item.Cloth));Assert.AreEqual(minute,g.minutes);
    }

    [Test] public void ActualWorkshopMasteryGuideAndActionLabelsAreBilingual()
    {
        Assert.AreEqual("",SkillPracticeGuide.MasteryUnlock(PlayerSkill.Care));
        foreach(string text in new[]{"Expert mend","Expert mend • 1 cloth","Expert mending requires Workshop mastery","Expert mending complete","Mastery unlocked","Rank 3 mastery unlock",SkillPracticeGuide.MasteryUnlock(PlayerSkill.Workshop)})
        {
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true),text);
            Assert.AreEqual(text,FieldLocalization.Translate(text,false));
        }
        Assert.AreEqual(80,Expedition.MaximumSkillPoints);
    }
}
