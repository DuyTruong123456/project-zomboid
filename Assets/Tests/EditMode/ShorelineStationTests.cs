using Greywood;
using NUnit.Framework;
using UnityEngine;
using System.IO;
public sealed class ShorelineStationTests
{
    [Test] public void SeasonalManualAndStationShareActualHistoricalQuota()=>ShorelineStationChecks.Seasonal();
    [Test] public void ExistingWinterCaughtCountCannotRefundFishOnReload()
    {
        var g=ShorelineStationChecks.Built();g.day=137;g.fishDay=g.day;g.fishCaught=2;
        string file=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);Assert.NotNull(copy);
            Assert.AreEqual(2,copy.fishCaught);Assert.AreEqual(0,copy.FishRemaining);Assert.AreEqual(1,copy.FishDailyLimit(copy.day));
            Assert.AreNotEqual("Cast line • cold water",FieldLocalization.Translate("Cast line • cold water",true));
        }
        finally{System.IO.File.Delete(file);}
    }
    [Test] public void ActualBoardwalkAndSharedFinitePool(){ShorelineStationChecks.Run();}
    [Test] public void PendingAndCaughtStatesPersistWithoutResettingDeadline()
    {
        var g=ShorelineStationChecks.Built();ShorelineStationChecks.Set(g);float due=g.shorelineStationDue;
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.True(copy.shorelineStationBuilt);Assert.AreEqual(ShorelineStation.Waiting,copy.shorelineStationState);Assert.AreEqual(due,copy.shorelineStationDue);
            copy.Advance(due-copy.MealNow+.1f);Assert.AreEqual(ShorelineStation.Caught,copy.shorelineStationState);Assert.AreEqual(1,copy.FishRemaining);
            Assert.True(SaveSlots.Write(path,copy));copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(ShorelineStation.Caught,copy.shorelineStationState);Assert.AreEqual(1,copy.FishRemaining);Assert.AreEqual(due+Expedition.RawFishLifetime,copy.ShorelineCatchDeadline);
            Assert.AreNotEqual("Cancel set • 45 min left",FieldLocalization.Translate("Cancel set • 45 min left",true));
        }
        finally{File.Delete(path);}
    }
}
