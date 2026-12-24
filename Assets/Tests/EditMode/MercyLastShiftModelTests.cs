using System.IO;
using Greywood;
using NUnit.Framework;
public class MercyLastShiftModelTests
{
 [Test] public void AdmissionsCirculationIsWalkableAndLegacyOverlapRecovers(){MercyLastShiftChecks.AdmissionsCirculation();}
 [Test] public void LegacyAdmissionsCabinetOverlapRoundTrip()
 {
  var g=new Expedition();g.enemies.Clear();
  var h=g.ByKey(Parcel.Mercy);var cabinet=h.Find(Fixture.Cupboard);
  g.X=g.CameraX=cabinet.X;g.Z=g.CameraZ=cabinet.Z;g.Refresh(true);
  cabinet.state.stock=1;cabinet.state.searched=true;g.changes.Add(cabinet.state);
  float x=g.X,z=g.Z,hp=g.health;string f=Path.GetTempFileName();
  try{
   Assert.True(SaveSlots.Write(f,g));string legacy=File.ReadAllText(f).Replace("\"mercyAdmissionsClearance\":true","\"mercyAdmissionsClearance\":false");
   Assert.True(legacy.Contains("\"mercyAdmissionsClearance\":false"));File.WriteAllText(f,legacy);
   var loaded=SaveSlots.Read(f);Assert.NotNull(loaded);var relocated=loaded.ByKey(Parcel.Mercy).Find(Fixture.Cupboard);
   Assert.False(relocated.Bounds.Overlaps(loaded.X,loaded.Z));Assert.LessOrEqual(Expedition.Distance(x,z,loaded.X,loaded.Z),2.01f);
   Assert.AreEqual(hp,loaded.health);Assert.AreEqual(1,relocated.state.stock);Assert.True(relocated.state.searched);
   Assert.True(SaveSlots.Write(f,loaded));var again=SaveSlots.Read(f);Assert.NotNull(again);
   Assert.AreEqual(loaded.X,again.X);Assert.AreEqual(loaded.Z,again.Z);
  }finally{File.Delete(f);}
 }
 [Test] public void PreviouslyAidedEscortCanReceiveFiniteLocalSafeFieldTreatment(){MercyLastShiftChecks.EscortFieldCare();}
 [Test] public void ActualEscortCasualtyCreatesPersistedFailureWithoutReward()
 {
  var g=MercyLastShiftChecks.FailedEscort();string f=Path.GetTempFileName();
  try{
   Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
   Assert.True(copy.LastShiftFailed);Assert.False(copy.LastShiftActive);
   Assert.AreEqual(0,copy.lastShiftOutcome);Assert.AreEqual(0,copy.tracking);
   Assert.False(copy.LastShiftReserveAvailable);Assert.False(copy.LastShiftCanFile);
  }finally{File.Delete(f);}
 }
 [Test] public void WardServiceStepsFollowRealSecurityAndStaffingBlockers(){MercyLastShiftChecks.WardServiceSteps();}
 [Test] public void WardPreparationUsesOnlyRealLocalUnpaidCosts(){MercyLastShiftChecks.WardPreparationBudget();}
 [Test] public void WardGuidanceUsesActualDoorPowerAndAlarmState(){MercyLastShiftChecks.WardRouteGuidance();}
 [Test] public void GroundTriageDividerKeepsOriginalOpenRouteAndCanBeClosed(){MercyLastShiftChecks.TriageDivider();}
 [Test] public void TimedManualAccessRequiresActualSuppliesAndLeavesAlarmArmed(){MercyLastShiftChecks.Manual();}
 [Test] public void ExistingPoweredReleaseStillWorksAndRecordsAlternative(){MercyLastShiftChecks.Powered();}
 [Test] public void RealEvacuationOutcomeKeepsOrAtomicallyReservesKit(){MercyLastShiftChecks.Evacuated(false);MercyLastShiftChecks.Evacuated(true);}
 [Test] public void LocalWardOutcomeRequiresRealPoweredMedicalBatch(){MercyLastShiftChecks.Ward();}
 [Test] public void CompletedMedicalBatchWaitsForActualDeliveryCapacity(){MercyLastShiftChecks.Ward(true);}
 [Test] public void ExplicitLocalShelterChoiceKeepsRealReservationAndGate(){MercyLastShiftChecks.ExplicitEscortDestination();}
 [Test] public void ActualEvacuationMayDifferFromInitialWardPlan()
 {
  MercyLastShiftChecks.WardPlanActuallyEvacuates();
  const string travel="Escort Emily to Greywood",meet="Meet Emily safely at Greywood";
  Assert.AreEqual(travel,FieldLocalization.Translate(travel,false));
  Assert.AreEqual(meet,FieldLocalization.Translate(meet,false));
  StringAssert.StartsWith("Hộ tống Emily tới ",FieldLocalization.Translate(travel,true));
  StringAssert.StartsWith("Gặp Emily an toàn tại ",FieldLocalization.Translate(meet,true));
  Assert.AreEqual("Mang băng gạc cho Emily",FieldLocalization.Translate("Bring a bandage to Emily",true));
  Assert.AreEqual("Đang sơ tán",FieldLocalization.Translate("Evacuation under way",true));
  Assert.AreEqual("Cư dân đã tới khoa",FieldLocalization.Translate("Ward resident settled",true));
  Assert.AreEqual("Đã đến nơi trú ẩn",FieldLocalization.Translate("Evacuation reached shelter",true));
  StringAssert.StartsWith("Bám sát Emily",FieldLocalization.Translate("Stay close to Emily. Open doors and walk stairs together. Stop somewhere safe to treat injuries before continuing to the reserved shelter gate.",true));
 }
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
