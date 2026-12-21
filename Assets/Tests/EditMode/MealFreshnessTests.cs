using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MealFreshnessTests
{
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.Refresh(true);return g;
    }
    static Expedition RoundTrip(string path,Expedition g)
    {Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void ServingDeadlinesPersistAcrossInventoryAndGround()
    {
        var g=Start();float old=g.MealNow+4,young=g.MealNow+720;
        Assert.True(g.bag.AddMeal(old,2));Assert.True(g.bag.AddMeal(young));
        int slot=g.bag.OldestMealSlot();g.bag.Move(slot,11,true);
        Assert.True(g.bag.TransferOne(g.locker,11));g.Drop(11);
        var car=g.fleet[0];Assert.True(g.bag.TransferOne(car.trunk,g.bag.OldestMealSlot()));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.AreEqual(old,g.locker.MealDeadline(g.locker.OldestMealSlot()));
            car=g.fleet[0];Assert.AreEqual(young,car.trunk.MealDeadline(car.trunk.OldestMealSlot()));
            var drop=g.drops.Find(d=>d.state.item==(int)Item.Ration);Assert.NotNull(drop);Assert.AreEqual(old,drop.state.mealDeadline);
            g.Advance(5);g.Act(drop,"Pick up");Assert.False(g.bag.MealFresh(g.bag.OldestMealSlot(),g.MealNow));
            Assert.True(g.locker.TransferOne(g.bag,g.locker.OldestMealSlot()));
            Assert.True(car.trunk.TransferOne(g.bag,car.trunk.OldestMealSlot()));
            Assert.AreEqual(3,g.bag.Count(Item.Ration));Assert.AreEqual(1,g.bag.FreshMeals(g.bag.OldestMealSlot(),g.MealNow));
            g.hunger=90;g.Consume(Item.Ration);Assert.AreEqual(71,g.hunger);
            g.hunger=90;g.Consume(Item.Ration);Assert.AreEqual(71,g.hunger);
            g.hunger=90;g.Consume(Item.Ration);Assert.AreEqual(22,g.hunger);
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord{public int version=1;public string data;public bool ended;}
    [Test] public void RealLegacyJsonMissingExpiryMetadataCannotRefreshMeals()
    {
        var g=Start();g.bag.Add(Item.Ration,2);g.locker.Add(Item.Ration);g.fleet[0].trunk.Add(Item.Ration);
        g.mealExpiry=g.MealNow+720;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"mealDeadlines\\\":\\[[^\\]]*\\]","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            foreach(var pack in new[]{g.bag,g.locker,g.fleet[0].trunk})
            {Assert.Greater(pack.Count(Item.Ration),0);Assert.AreEqual(48,pack.mealDeadlines.Length);Assert.False(pack.MealFresh(pack.OldestMealSlot(),g.MealNow));}
        }
        finally{File.Delete(path);}
    }
    [Test] public void KnownExpiredServingUpsetPersistsAndActuallyRecovers()
    {
        var g=Start();g.bag.AddMeal(g.MealNow-600);
        Assert.True(g.MealUpsetRisk(g.bag,g.bag.OldestMealSlot()));g.Consume(Item.Ration);
        Assert.AreEqual(32,g.mealUpset);Assert.AreEqual(0,g.bag.Count(Item.Ration));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var copy=RoundTrip(path,g);Assert.AreEqual(32,copy.mealUpset);
            copy.hungerPerHour=copy.thirstPerHour=copy.fatiguePerHour=0;copy.thirst=20;copy.Advance(60);
            Assert.AreEqual(23,copy.mealUpset,.001f);Assert.Greater(copy.thirst,20);
            copy.Advance(200);Assert.AreEqual(0,copy.mealUpset,.001f);
        } finally {File.Delete(path);}
        foreach(string key in new[]{"Stale meal • stomach upset","Stomach upset","Stomach upset risk","Extra thirst and fatigue, temporary"})
            Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));
    }
    [Test] public void EnglishAndVietnameseMealStatus()
    {
        Assert.AreEqual("Mixed freshness",FieldLocalization.Translate("Mixed freshness",false));
        Assert.AreNotEqual("Mixed freshness",FieldLocalization.Translate("Mixed freshness",true));
        Assert.AreNotEqual("Fresh servings",FieldLocalization.Translate("Fresh servings",true));
    }
}
