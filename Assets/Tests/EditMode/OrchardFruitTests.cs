using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class OrchardFruitTests
{
    [Test] public void FruitAndRegrowthPersist()
    {
        var g=new Expedition{day=2};g.appleReady[0]=4;g.bag.AddApple(g.MealNow+Expedition.AppleLifetime,2);
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(2,copy.bag.Count(Item.Apple));Assert.AreEqual(g.MealNow+Expedition.AppleLifetime,copy.bag.AppleDeadline(System.Array.FindIndex(copy.bag.ids,i=>i==(int)Item.Apple)));Assert.False(copy.AppleAvailable(0));Assert.True(copy.AppleAvailable(1));
            copy.day=4;Assert.True(copy.AppleAvailable(0));
        } finally{File.Delete(f);}
    }
    [Test] public void RealRefrigeratedAndGroundAppleDeadlinesRoundTrip()
    {
        var g=new Expedition{minutes=750,scares=false};g.Refresh(true);float now=g.MealNow;
        Assert.True(g.bag.AddApple(now-1));Assert.True(g.bag.AddApple(now+120));
        var fridge=g.shelter.Find(Fixture.Fridge);g.X=g.CameraX=fridge.X;g.Z=g.CameraZ=fridge.Z+.67f;g.Refresh(true);
        int slot=System.Array.FindIndex(g.bag.ids,i=>i==(int)Item.Apple);
        g.Drop(slot);g.Act(fridge,"Open");g.Act(fridge,"Store chilled food",slot);g.Act(fridge,"Close");g.Advance(40);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));var loaded=SaveSlots.Read(f);Assert.NotNull(loaded);
            slot=System.Array.FindIndex(loaded.coldStorage.ids,i=>i==(int)Item.Apple);
            Assert.AreEqual(now+140,loaded.coldStorage.AppleDeadline(slot));Assert.AreEqual(1,loaded.coldStorage.FreshAppleCount(loaded.MealNow));
            var drop=loaded.drops.Find(o=>o.state.item==(int)Item.Apple);Assert.NotNull(drop);Assert.AreEqual(now-1,drop.state.mealDeadline);
            loaded.Act(drop,"Pick up");Assert.AreEqual(1,loaded.bag.Count(Item.Apple));Assert.Zero(loaded.bag.FreshAppleCount(loaded.MealNow));
            float hunger=loaded.hunger,thirst=loaded.thirst;loaded.Consume(Item.Apple);Assert.AreEqual(hunger,loaded.hunger);Assert.AreEqual(thirst,loaded.thirst);Assert.AreEqual(1,loaded.bag.Count(Item.Apple));
        }
        finally{File.Delete(f);}
    }
    [Test] public void AppleHasOwnIconAndPrefabAndStableId()
    {
        Assert.AreEqual(26,(int)Item.Fish);Assert.AreEqual(27,(int)Item.Apple);
        Assert.AreEqual(Pack.Labels.Length,Pack.Weight.Length);Assert.AreEqual(Pack.Labels.Length,ItemCatalog.Models.Length);
        Assert.AreEqual(Pack.Labels.Length,ItemCatalog.Notes.Length);
        var c=Resources.Load<ItemCatalog>("Art/Catalog");Assert.NotNull(c);
        Assert.AreEqual(Pack.Labels.Length,c.icons.Length);Assert.AreEqual(192,c.icons[(int)Item.Apple].width);
        Assert.NotNull(Resources.Load<GameObject>("Art/Models/Apple"));
    }
}
