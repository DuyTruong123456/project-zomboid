using Greywood;
using NUnit.Framework;
using System.IO;
using UnityEngine;
using System.Linq;
public sealed class FoodPreservationTests
{
    [Test] public void ActualRecipeAndSafeguards(){FoodPreservationChecks.Run();}
    [Test] public void TwoPreservedServingsAtFractionalClockRetainExactIndividualDeadlines()
    {
        var g=FoodPreservationChecks.Fire();g.minutes=750.037f;g.clockResidual=.000023;
        g.bag.AddFish(g.MealNow+120);g.bag.Add(Item.Cloth);
        Assert.AreEqual("Preserved meal ready",g.ExecuteCraft(CraftRecipeId.PreserveFish));
        g.bag.Add(Item.Wood);g.TendFieldFire("Add fuel");g.bag.AddVenison(g.MealNow+120);g.bag.Add(Item.Cloth);
        Assert.AreEqual("Preserved meal ready",g.ExecuteCraft(CraftRecipeId.PreserveVenison));
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(2,copy.bag.Count(Item.Ration));
            Assert.AreEqual(InventorySortChecks.Sequence(g.bag),InventorySortChecks.Sequence(copy.bag),"Actual fractional clock and individual deadlines before and after reload");
        }
        finally{File.Delete(path);}
    }
    [Test] public void PreservedServingPersistsAndVietnameseSearchWorks()
    {
        var g=FoodPreservationChecks.Fire();g.bag.AddFish(g.MealNow+120);g.bag.Add(Item.Cloth);
        Assert.AreEqual("Preserved meal ready",g.ExecuteCraft(CraftRecipeId.PreserveFish));
        float expiry=g.bag.MealDeadline(g.bag.OldestMealSlot());
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(expiry,copy.bag.MealDeadline(copy.bag.OldestMealSlot()));
            Assert.AreEqual(Pack.PreservedMealLifetime,expiry-copy.MealNow,.01f);
            Assert.AreEqual(CraftRecipeId.PreserveFish,CraftingLedger.Search("suat ca bao quan",s=>FieldLocalization.Translate(s,true)).Single().Id);
            Assert.AreEqual(CraftRecipeId.PreserveVenison,CraftingLedger.Search("suat thit nai bao quan",s=>FieldLocalization.Translate(s,true)).Single().Id);
        }
        finally{File.Delete(path);}
    }
}
