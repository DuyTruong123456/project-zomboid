using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class FishingTests
{
    [Test] public void FishingStateAndRawFishPersist()
    {
        var g=new Expedition{day=2,fishingRig=true,fishDay=2,fishCaught=1};g.bag.Add(Item.Fish);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.True(loaded.fishingRig);Assert.AreEqual(1,loaded.FishRemaining);Assert.AreEqual(1,loaded.bag.Count(Item.Fish));
            loaded.day++;Assert.AreEqual(2,loaded.FishRemaining);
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
