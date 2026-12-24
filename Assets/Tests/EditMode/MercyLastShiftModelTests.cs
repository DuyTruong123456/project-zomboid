using System.IO;
using Greywood;
using NUnit.Framework;
public class MercyLastShiftModelTests
{
 [Test] public void GroundTriageDividerKeepsOriginalOpenRouteAndCanBeClosed(){MercyLastShiftChecks.TriageDivider();}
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
 [Test] public void LaterInfectedInjuryUsesOnlyMatchingHistoricalReserve(){MercyLastShiftChecks.ReserveCare(false);}
 [Test] public void OutpostReserveAndKeptSuppliesStayDistinct(){MercyLastShiftChecks.ReserveCare(true);MercyLastShiftChecks.ReserveRetained();}
 [Test] public void LegacyAndHistoricalReserveSaveRoundTrip()
 {
  var g=MercyLastShiftChecks.ReserveAppeal(false);string f=Path.GetTempFileName();
  try
  {
   float stamp=g.medicalAppealOpenedAt;int stock=g.locker.Count(Item.Kit);
   Assert.True(SaveSlots.Write(f,g));var pending=SaveSlots.Read(f);
   Assert.NotNull(pending);Assert.True(pending.LastShiftReserveAvailable);Assert.AreEqual(stamp,pending.medicalAppealOpenedAt);
   g.medicalAppealOpenedAt=0;Assert.True(SaveSlots.Write(f,g));var legacy=SaveSlots.Read(f);
   Assert.NotNull(legacy);Assert.True(legacy.MedicalAppealActive);Assert.False(legacy.LastShiftReserveAvailable);Assert.AreEqual(stock,legacy.locker.Count(Item.Kit));
   var paid=MercyLastShiftChecks.ReserveCare(false);Assert.True(SaveSlots.Write(f,paid));var restored=SaveSlots.Read(f);
   Assert.NotNull(restored);Assert.True(restored.LastShiftReserveUsed);Assert.False(restored.LastShiftReserveAvailable);
   Assert.AreEqual(paid.lastShiftReservePatient,restored.lastShiftReservePatient);
   Assert.AreEqual(paid.lastShiftReserveUsedAt,restored.lastShiftReserveUsedAt);
   Assert.AreEqual(paid.locker.Count(Item.Kit),restored.locker.Count(Item.Kit));
  }finally{File.Delete(f);}
 }
}
