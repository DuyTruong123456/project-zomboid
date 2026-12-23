using System.IO;
using Greywood;
using NUnit.Framework;
public class MercyLastShiftModelTests
{
 [Test] public void TimedManualAccessRequiresActualSuppliesAndLeavesAlarmArmed(){MercyLastShiftChecks.Manual();}
 [Test] public void ExistingPoweredReleaseStillWorksAndRecordsAlternative(){MercyLastShiftChecks.Powered();}
 [Test] public void RealEvacuationOutcomeKeepsOrAtomicallyReservesKit(){MercyLastShiftChecks.Evacuated(false);MercyLastShiftChecks.Evacuated(true);}
 [Test] public void LocalWardOutcomeRequiresRealPoweredMedicalBatch(){MercyLastShiftChecks.Ward();}
 [Test] public void BothRecordedOutcomesPersistWithoutDuplicatingSupplies()
 {
  foreach(var g in new[]{MercyLastShiftChecks.Evacuated(true),MercyLastShiftChecks.Ward()})
  {
   string f=Path.GetTempFileName();
   try{
    int count=g.lastShiftBase==0?g.locker.Count(Item.Kit):g.Base(g.lastShiftBase).stores.Count(Item.Kit);
    Assert.True(SaveSlots.Write(f,g));var restored=SaveSlots.Read(f);Assert.NotNull(restored);
    Assert.AreEqual(g.lastShiftOutcome,restored.lastShiftOutcome);Assert.AreEqual(g.lastShiftBase,restored.lastShiftBase);
    Assert.True(restored.lastShiftReservedKit);Assert.False(restored.LastShiftActive);
    Assert.AreEqual("Last shift already recorded",restored.FileLastShift(true));
    Assert.AreEqual(count,restored.lastShiftBase==0?restored.locker.Count(Item.Kit):restored.Base(restored.lastShiftBase).stores.Count(Item.Kit));
   }finally{File.Delete(f);}
  }
 }
}
