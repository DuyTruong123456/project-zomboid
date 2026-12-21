using Greywood;
using NUnit.Framework;
using UnityEngine;
using System.IO;
public sealed class InventorySortTests
{
    [Test] public void WholeStackTransfersRespectActualCapacityAndIndividualMetadata(){InventorySortChecks.StackTransfers();}

    [Test] public void ActualContainersAndSlotIdentity(){InventorySortChecks.Run();}
    [Test] public void SortedOrderAndServingDeadlinesPersist()
    {
        var g=InventorySortChecks.Home();
        g.SortInventory(false,PackSortMode.OldestFood);g.SortInventory(true,PackSortMode.Category);
        var v=InventorySortChecks.AtCar(g);v.trunk=InventorySortChecks.Mixed(g.MealNow,v.Spec.storage);g.SortVehicleInventory(v,true,PackSortMode.OldestFood);
        string a=InventorySortChecks.Sequence(g.bag),b=InventorySortChecks.Sequence(g.locker),c=InventorySortChecks.Sequence(v.trunk);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.AreEqual(a,InventorySortChecks.Sequence(copy.bag));Assert.AreEqual(b,InventorySortChecks.Sequence(copy.locker));Assert.AreEqual(c,InventorySortChecks.Sequence(copy.fleet[0].trunk));
        }
        finally{File.Delete(path);}
    }
}
