using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public class ForestWildlifeTests
{
    static Expedition Setup()
    {
        var g=new Expedition{scares=true,silence=999,minutes=740,X=-124,Z=73};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.Refresh(true);g.Travel(0);g.enemies.RemoveAll(e=>!e.wildDeer);
        Assert.AreEqual(3,g.enemies.Count);Assert.True(g.surveyed.Contains(Expedition.WildlifeEncounter));return g;
    }
    static void Stand(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static void Harvest(Expedition g)
    {g.Step(0,0,false,false,true,.016f);Assert.True(g.WildlifeHarvesting);for(int i=0;i<125;i++)g.Step(0,0,false,false,false,.05f);}
    [Test] public void ActualWetHoofTrailsAndSave()
    {
        FootstepSurfaceChecks.DeerTrackChecks();
        var g=FootstepSurfaceChecks.DeerTracks();int n=g.deerTracks.Count;
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(n,copy.deerTracks.Count);Assert.AreEqual(g.deerTracks[0].x,copy.deerTracks[0].x,.001f);}
        finally{if(File.Exists(path))File.Delete(path);}
    }
    [Test] public void CalmSeparatedDeerRegroupThroughRealWoodland(){FootstepSurfaceChecks.DeerHerdRegroupChecks();}
    [Test] public void HerdSpawnsOnceAndRealMovementRespondsToNoiseWithoutHuntingPlayer()
    {
        var g=Setup();var deer=g.enemies[0];float x=deer.x,z=deer.z;
        Stand(g,x+4,z);g.Noise(g.X,g.Z,28,"gun");
        for(int i=0;i<25;i++)g.Think(.05f,false);
        Assert.Greater(Expedition.Distance(x,z,deer.x,deer.z),2);
        Assert.Greater(deer.wildFear,0);Assert.True(g.enemies.FindAll(e=>e.wildFear>0).Count>=2);
        Assert.False(g.Combat);g.Travel(0);Assert.AreEqual(3,g.enemies.FindAll(e=>e.wildDeer).Count);
    }
    [Test] public void ExplicitHuntHarvestUsesBladeAndFinitePackCapacityAndCooking()
    {
        var g=Setup();var deer=g.enemies[0];
        Stand(g,deer.x+.7f,deer.z);int score=g.kills;
        g.Attack(true,-1,0);Assert.LessOrEqual(deer.hp,0);Assert.AreEqual(score,g.kills);Assert.Greater(deer.wildDeathTime,0);
        Stand(g,deer.x+.7f,deer.z);Assert.AreEqual("Knife or axe required",g.ForestPrompt);
        Assert.True(g.bag.Insert(Item.Knife,0));int blade=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Knife);
        g.bag.limit=g.bag.Load;Harvest(g);Assert.False(deer.wildHarvested);Assert.AreEqual(0,g.bag.Count(Item.Venison));Assert.AreEqual(0,g.bag.wear[blade]);
        g.bag.limit=45;Harvest(g);Assert.True(deer.wildHarvested);Assert.AreEqual(2,g.bag.Count(Item.Venison));Assert.AreEqual(3,g.bag.wear[blade]);
        int raw=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Venison);Assert.AreEqual(deer.wildDeathTime+Expedition.RawVenisonLifetime,g.bag.VenisonDeadline(raw));Assert.AreEqual(2,g.bag.FreshVenison(raw,g.MealNow));
        g.hunger=60;g.Consume(Item.Venison);Assert.AreEqual(60,g.hunger,.01f);Assert.AreEqual(2,g.bag.Count(Item.Venison));
        Assert.False(g.ForestPrompt.Contains("Harvest venison"));
        var oven=g.shelter.Find(Fixture.Microwave);Stand(g,oven.X,oven.Z+.67f);
        int meals=g.bag.Count(Item.Ration);g.Act(oven,"Cook game");
        Assert.AreEqual(1,g.bag.Count(Item.Venison));Assert.AreEqual(meals+1,g.bag.Count(Item.Ration));
    }
    [Test] public void CarcassAndHerdIdentityPersistAndSpoilagePreventsLateHarvest()
    {
        var g=Setup();var deer=g.enemies[0];Stand(g,deer.x+.7f,deer.z);g.Attack(true,-1,0);Assert.LessOrEqual(deer.hp,0);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);
            deer=g.enemies.Find(e=>e.id==Expedition.FirstWildDeer);Assert.NotNull(deer);Assert.LessOrEqual(deer.hp,0);
            g.Travel(0);Assert.AreEqual(3,g.enemies.FindAll(e=>e.wildDeer).Count);
            g.Advance(Expedition.RawVenisonLifetime);Assert.True(g.WildCarcassVisible(deer));
            Stand(g,deer.x+.7f,deer.z);Assert.AreEqual("Venison spoiled • cannot harvest",g.ForestPrompt);
            g.Advance(1440-Expedition.RawVenisonLifetime);Assert.True(g.WildCarcassExpired(deer));Assert.False(g.WildCarcassVisible(deer));
            Stand(g,deer.x+.7f,deer.z);Assert.False(g.ForestPrompt.Contains("Harvest"));
        }
        finally{File.Delete(f);}
    }
    [Test] public void VenisonDeadlinesSaveThroughChilledAndGroundStorage()
    {
        var g=new Expedition{minutes=750,scares=false};g.Refresh(true);
        float now=g.MealNow;Assert.True(g.bag.AddVenison(now-1));Assert.True(g.bag.AddVenison(now+90));
        var fridge=g.shelter.Find(Fixture.Fridge);Stand(g,fridge.X,fridge.Z+.67f);
        int raw=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Venison);
        g.Drop(raw);g.Act(fridge,"Open");g.Act(fridge,"Store chilled food",raw);g.Act(fridge,"Close");g.Advance(40);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);
            raw=System.Array.FindIndex(g.coldStorage.ids,i=>i==(int)Item.Venison);
            Assert.AreEqual(now+110,g.coldStorage.VenisonDeadline(raw));Assert.AreEqual(1,g.coldStorage.FreshVenisonCount(g.MealNow));
            var drop=g.drops.Find(o=>o.state.item==(int)Item.Venison);Assert.NotNull(drop);Assert.AreEqual(now-1,drop.state.mealDeadline);
            g.Act(drop,"Pick up");Assert.AreEqual(1,g.bag.Count(Item.Venison));Assert.Zero(g.bag.FreshVenisonCount(g.MealNow));
        }
        finally{File.Delete(f);}
    }
    [Test] public void VenisonHasRealIconPrefabAndCampStoveRecipe()
    {
        var catalog=Resources.Load<ItemCatalog>("Art/Catalog");
        Assert.NotNull(catalog);Assert.AreEqual(Pack.Labels.Length,catalog.icons.Length);Assert.NotNull(catalog.icons[(int)Item.Venison]);
        Assert.AreEqual(192,catalog.icons[(int)Item.Venison].width);Assert.NotNull(Resources.Load<GameObject>("Art/Models/Venison"));
        var g=new Expedition{scares=false,minutes=740};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        var s=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(s);g.camp.water=1;g.locker.AddVenison(g.MealNow+Expedition.RawVenisonLifetime);g.bag.Add(Item.Wood);
        Assert.AreEqual("Batch started",g.ProcessVenison(s));Assert.AreEqual(0,g.camp.water);Assert.AreEqual(0,g.locker.Count(Item.Venison));
        g.Advance(25);Assert.AreEqual(2,g.locker.Count(Item.Ration));
    }
}
