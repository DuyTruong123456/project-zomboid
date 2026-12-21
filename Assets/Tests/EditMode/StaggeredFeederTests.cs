using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class StaggeredFeederTests
{
    static Expedition Fresh(int day,float minute){var g=new Expedition{day=day,minutes=minute,scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=999;return g;}
    static void At(Expedition g,float x,float z,int level=0){g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Plant();g.Travel(0);}
    static void At(Expedition g,Fitting o)=>At(g,o.X+1.1f,o.Z,o.house.Level);
    [Test] public void ExactlySixOrdinaryHomesHaveStaggeredFeedersAfterMonthOne()
    {
        var g=Fresh(30,420);int[] ids={19,21,23,43,45,47};
        var homes=g.parcels.Where(h=>ResidentialMains.Feeder(h.id)!=ResidentialMains.Unrestricted).ToArray();
        CollectionAssert.AreEquivalent(ids,homes.Select(h=>h.id));Assert.True(homes.All(h=>h.Power&&h.Find(Fixture.Oven)!=null&&h.Find(Fixture.Lamp)!=null));
        var ash=g.ByKey(19);var willow=g.ByKey(43);var p=ash.Find(Fixture.Panel);var q=willow.Find(Fixture.Panel);
        Assert.AreEqual(31,g.LocalMainsNextDay(p));Assert.AreEqual("07:00",g.LocalMainsNextTime(p));Assert.AreEqual("13:00",g.LocalMainsNextTime(q));
        g.day=31;g.minutes=420;Assert.False(ash.Power);Assert.True(willow.Power);Assert.True(p.state.on);Assert.AreEqual("09:00",g.LocalMainsNextTime(p));
        g.minutes=780;Assert.True(ash.Power);Assert.False(willow.Power);Assert.AreEqual("15:00",g.LocalMainsNextTime(q));
        g.day=45;Assert.AreEqual("17:00",g.LocalMainsNextTime(q));Assert.True(g.parcels.Where(h=>!ids.Contains(h.id)).All(h=>h.MainsAvailable));
        foreach(string key in new[]{"Mains available • next outage","Rolling outage • power returns","Rolling mains outage","Power will fail before cooking finishes"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
    [Test] public void ActualOvenAndLedgerRequireUninterruptedPowerAndDoNotConsumeInputs()
    {
        var g=Fresh(31,400);At(g,0,-6);g.DrawWater();var oven=g.ByKey(19).Find(Fixture.Oven);At(g,oven);
        g.minutes=415;g.bag.AddFish(g.MealNow+300);g.bag.AddVenison(g.MealNow+300);
        int food=g.bag.Count(Item.Food);float now=g.MealNow;
        foreach(string action in new[]{"Cook","Cook fish","Cook game"})g.Act(oven,action);
        Assert.AreEqual(now,g.MealNow);Assert.AreEqual(food,g.bag.Count(Item.Food));Assert.AreEqual(1,g.bag.Count(Item.Fish));Assert.AreEqual(1,g.bag.Count(Item.Venison));
        Assert.AreEqual("Oven needs continuous power",g.ExecuteCraft(CraftRecipeId.TravelWater));Assert.AreEqual(4,g.camp.jug);
        g.minutes=410;Assert.True(g.PreviewCraft(CraftRecipeId.TravelWater).Ready);g.Act(oven,"Cook");
        Assert.AreEqual(420,g.minutes);Assert.False(oven.house.Power);Assert.AreEqual(1,g.bag.Count(Item.Ration));
        g.Advance(120);Assert.True(oven.house.Power);Assert.AreEqual("Travel water boiled",g.ExecuteCraft(CraftRecipeId.TravelWater));Assert.AreEqual(3,g.camp.jug);
    }
    [Test] public void RealSaveRebindsStaggeredFeederAndKeepsClaimedHomeSwitchIndependent()
    {
        var g=Fresh(31,420);At(g,0,0);g.Claim();g.Claim();var home=g.ByKey(19);At(g,home.x,home.z);Assert.True(g.Establish().Contains("claimed"));
        Assert.False(home.Power);var panel=home.Find(Fixture.Panel);At(g,panel);g.Act(panel,"Switch off");Assert.False(panel.state.on);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try{
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.AreEqual(19,g.Current.id);
            home=g.ByKey(19);panel=home.Find(Fixture.Panel);Assert.False(home.MainsAvailable);Assert.False(panel.state.on);
            g.Advance(120);Assert.True(home.MainsAvailable);Assert.False(home.Power);At(g,panel);g.Act(panel,"Switch on");Assert.True(home.Power);
            Assert.True(g.ByKey(43).Power);
        }finally{File.Delete(path);}
    }
}
