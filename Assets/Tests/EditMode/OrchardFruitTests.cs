using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class OrchardFruitTests
{
    [Test] public void FruitAndRegrowthPersist()
    {
        var g=new Expedition{day=2};g.appleReady[0]=4;g.bag.Add(Item.Apple,2);
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(2,copy.bag.Count(Item.Apple));Assert.False(copy.AppleAvailable(0));Assert.True(copy.AppleAvailable(1));
            copy.day=4;Assert.True(copy.AppleAvailable(0));
        } finally{File.Delete(f);}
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
