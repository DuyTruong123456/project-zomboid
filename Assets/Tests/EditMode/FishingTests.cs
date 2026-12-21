using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class FishingTests
{
    [Test] public void FishingStateAndRawFishPersist()
    {
        var g=new Expedition{day=2,fishingRig=true,fishDay=2,fishCaught=1};g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(g.MealNow+Expedition.RawFishLifetime,loaded.bag.FishDeadline(System.Array.FindIndex(loaded.bag.ids,i=>i==(int)Item.Fish)));
            Assert.True(loaded.fishingRig);Assert.AreEqual(1,loaded.FishRemaining);Assert.AreEqual(1,loaded.bag.Count(Item.Fish));
            loaded.day++;Assert.AreEqual(2,loaded.FishRemaining);Assert.Zero(loaded.bag.FreshFishCount(loaded.MealNow));
        }
        finally{File.Delete(file);}
    }
    [Test] public void MixedFreshnessSurvivesActualSaveAndGroundDrop()
    {
        var g=new Expedition{minutes=750,scares=false};g.Refresh(true);
        float now=g.MealNow;
        Assert.True(g.bag.AddFish(now-2));Assert.True(g.bag.AddFish(now+120));
        int slot=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Fish);
        Assert.AreEqual("Mixed freshness",g.MealStatus(g.bag,slot));
        Assert.True(g.bag.TransferOne(g.locker,slot));
        Assert.True(g.bag.TransferOne(g.fleet[0].trunk,slot));
        Assert.True(g.bag.AddFish(now+90));slot=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Fish);
        g.Drop(slot);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(now-2,loaded.locker.FishDeadline(System.Array.FindIndex(loaded.locker.ids,i=>i==(int)Item.Fish)));
            Assert.AreEqual(now+120,loaded.fleet[0].trunk.FishDeadline(System.Array.FindIndex(loaded.fleet[0].trunk.ids,i=>i==(int)Item.Fish)));
            var drop=loaded.drops.Find(o=>o.state.item==(int)Item.Fish);Assert.NotNull(drop);
            Assert.AreEqual(now+90,drop.state.mealDeadline);
            loaded.Advance(91);loaded.Act(drop,"Pick up");
            Assert.AreEqual(1,loaded.bag.Count(Item.Fish));Assert.Zero(loaded.bag.FreshFishCount(loaded.MealNow));
        }
        finally{File.Delete(file);}
    }
    [Test] public void RefrigeratorRealDoorPowerAndDeadlinesPersistThroughSaveSlots()
    {
        var g=new Expedition{minutes=750,scares=false};g.Refresh(true);
        var fridge=g.shelter.Find(Fixture.Fridge);
        g.X=g.CameraX=fridge.X;g.Z=g.CameraZ=fridge.Z+.67f;g.Refresh(true);
        float now=g.MealNow;
        Assert.True(g.bag.AddFish(now+60));Assert.True(g.bag.AddMeal(now+120));
        int fish=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Fish);
        g.Act(fridge,"Open");g.Act(fridge,"Store chilled food",fish);g.Act(fridge,"Store chilled food",g.bag.OldestMealSlot());
        g.Act(fridge,"Close");g.Advance(40);
        Assert.True(g.ColdStorageCooling);Assert.AreEqual(2,g.coldStorage.Load);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            var loadedFridge=loaded.shelter.Find(Fixture.Fridge);
            Assert.True(loaded.ColdStorageCooling);Assert.False(loadedFridge.state.open);
            Assert.AreEqual(2,loaded.coldStorage.Load);Assert.AreEqual(now+80,loaded.coldStorage.FishDeadline(System.Array.FindIndex(loaded.coldStorage.ids,i=>i==(int)Item.Fish)));
            Assert.AreEqual(now+140,loaded.coldStorage.MealDeadline(loaded.coldStorage.OldestMealSlot()));
            Assert.AreEqual(0,loaded.bag.Count(Item.Fish));Assert.AreEqual(0,loaded.bag.Count(Item.Ration));
            var panel=loaded.shelter.Find(Fixture.Panel);loaded.X=loaded.CameraX=panel.X+.67f;loaded.Z=loaded.CameraZ=panel.Z;loaded.Refresh(true);
            loaded.Act(panel,"Switch off");Assert.False(loaded.ColdStorageCooling);loaded.Advance(41);
            Assert.Zero(loaded.coldStorage.FreshFishCount(loaded.MealNow));Assert.AreEqual(1,loaded.coldStorage.Count(Item.Fish));
        }
        finally{File.Delete(file);}
    }
    [Test] public void FishPreservesOriginalItemIndicesAndHasLocalModelAndIcon()
    {
        Assert.AreEqual(25,(int)Item.Cell);Assert.AreEqual(26,(int)Item.Fish);
        Assert.AreEqual(Pack.Labels.Length,Pack.Weight.Length);Assert.AreEqual(Pack.Labels.Length,ItemCatalog.Models.Length);
        var c=Resources.Load<ItemCatalog>("Art/Catalog");Assert.NotNull(c);
        Assert.AreEqual(Pack.Labels.Length,c.icons.Length);Assert.AreEqual(192,c.icons[(int)Item.Fish].width);
        Assert.NotNull(Resources.Load<GameObject>("Art/Models/Fish"));
    }
}
