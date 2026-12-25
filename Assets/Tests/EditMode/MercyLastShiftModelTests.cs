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
 [Test] public void ClinicalAdmissionsCabinetPreservesRealStockAndInteraction(){MercyLastShiftChecks.AdmissionsCabinetStockCycle();}
 [Test] public void LocalWardChoiceSuggestionIsExplicitAndSafeToOffer()
 {
  MercyLastShiftChecks.HeldWardChoiceSuggestion();
  Assert.AreNotEqual("Local ward bed available. Choose Mercy below before scouting outside.",FieldLocalization.Translate("Local ward bed available. Choose Mercy below before scouting outside.",true));
  Assert.AreNotEqual("Emily's bed reserved",FieldLocalization.Translate("Emily's bed reserved",true));
 }
 [Test] public void LocalMercyAdmissionsUsesPhysicalInsideRouteAndExistingReservation()
 {
  MercyLastShiftChecks.LocalAdmissions();
  Assert.AreNotEqual("Escort Emily to Mercy admissions",FieldLocalization.Translate("Escort Emily to Mercy admissions",true));
 }
 [Test] public void RearMercyIntakeIsExplicitAndRequiresPhysicalClosedSafeWard()
 {
  MercyLastShiftChecks.RearWardIntake();
  Assert.AreNotEqual("Rear ward check-in",FieldLocalization.Translate("Rear ward check-in",true));
  Assert.AreEqual("Trinh sát • Khu điều trị phía sau",FieldLocalization.Translate("Scout • Rear treatment bay",true));
  Assert.AreEqual("Chỉ quan sát, chưa xác nhận an toàn",FieldLocalization.Translate("Observation only, not clearance",true));
  Assert.AreEqual("Kho thuốc: chưa ghi",FieldLocalization.Translate("Release: unrecorded",true));
  Assert.AreEqual("Về nhiệm vụ",FieldLocalization.Translate("Return to mission",true));
 }
 [Test] public void HeldDestinationChangeIsLocalAtomicAndRemainsPaused()
 {
  var g=MercyLastShiftChecks.HeldMercyDestinationChange();
  Assert.AreEqual("Giữ giường nơi đã chọn",FieldLocalization.Translate("Reserve selected shelter",true));
  Assert.AreEqual("Đã giữ giường mới; Emily vẫn đang chờ",FieldLocalization.Translate("New shelter reserved; Emily is still waiting",true));
  var p=g.camp.people[2];StringAssert.StartsWith("Emily will wait",g.Recruit(p,"Scout ahead"));
  Assert.AreEqual("New shelter reserved; Emily is still waiting",g.ChangeHeldMercyDestination(p,Parcel.Mercy));
  string f=Path.GetTempFileName();
  try{
   Assert.True(SaveSlots.Write(f,g));var restored=SaveSlots.Read(f);Assert.NotNull(restored);
   var q=restored.camp.people[2];Assert.True(q.EscortScouting);Assert.False(q.Following);
   Assert.AreEqual(Parcel.Mercy,q.homeId);Assert.AreEqual(0,restored.BedsUsed(restored.camp,true));
   Assert.AreEqual(1,restored.BedsUsed(restored.Base(Parcel.Mercy),true));Assert.AreEqual(0,restored.lastShiftOutcome);
   Assert.AreEqual("Return to Emily after scouting",restored.LastShiftTrackedObjective);
  }finally{File.Delete(f);}
 }
 [Test] public void PreviouslyAidedEscortCanReceiveFiniteLocalSafeFieldTreatment(){MercyLastShiftChecks.EscortFieldCare();}
 [Test] public void ScoutPauseKeepsActorAndReservationAndResumesAfterSave()
 {
  var g=MercyLastShiftChecks.ScoutEscort();string f=Path.GetTempFileName();
  try{
   Assert.True(SaveSlots.Write(f,g));var restored=SaveSlots.Read(f);Assert.NotNull(restored);
   var p=restored.camp.people[2];Assert.True(p.EscortScouting);Assert.True(p.Active);Assert.False(p.Following);
   Assert.AreEqual(1,restored.BedsUsed(restored.camp,true));
   Assert.AreEqual("Return to Emily after scouting",restored.LastShiftObjective);
   Assert.True(restored.LastShiftDestination(out float x,out float z));Assert.AreEqual(p.x,x);Assert.AreEqual(p.z,z);
   Assert.AreNotEqual("Scout ahead",FieldLocalization.Translate("Scout ahead",true));
   Assert.AreNotEqual("Resume escort",FieldLocalization.Translate("Resume escort",true));
   restored.enemies.Clear();restored.X=restored.CameraX=p.x;restored.Z=restored.CameraZ=p.z-.65f;restored.Plant();restored.Refresh(true);
   StringAssert.StartsWith("Escort to",restored.RecruitTo(p,0));Assert.True(p.Following);Assert.False(p.EscortScouting);
   Assert.AreEqual(1,restored.BedsUsed(restored.camp,true));
  }finally{File.Delete(f);}
 }
 [Test] public void OptionalScoutSelectionDoesNotReplaceSavedEscortReturn()
 {
  var g=MercyLastShiftChecks.ScoutCover(beforeMovement:true);
  Assert.True(g.MercyInspectionAvailable&&g.CycleMercyInspection()&&g.MercyInspectionActive);
  string f=Path.GetTempFileName();
  try{
   Assert.True(SaveSlots.Write(f,g));var restored=SaveSlots.Read(f);Assert.NotNull(restored);
   var patient=restored.camp.people[2];
   Assert.True(patient.EscortScouting);Assert.False(restored.MercyInspectionActive);
   Assert.AreEqual(1,restored.BedsUsed(restored.camp,true));
   Assert.AreEqual("Return to Emily after scouting",restored.LastShiftTrackedObjective);
   Assert.True(restored.LastShiftDestination(out float x,out float z));
   Assert.AreEqual(patient.x,x);Assert.AreEqual(patient.z,z);
  }finally{File.Delete(f);}
 }
 [Test] public void OptionalResupplySelectionResetsOnSaveWithoutMovingHeldPatient()
 {
  var g=MercyLastShiftChecks.ScoutEscort();var patient=g.camp.people[2];
  g.camp.claimed=false;Assert.False(g.MercyResupplyAvailable);Assert.False(g.TrackMercyResupply());
  g.camp.claimed=true;
  Assert.True(g.TrackMercyResupply());Assert.True(g.MercyResupplyActive);
  Assert.AreEqual("Về nhà lấy đồ",FieldLocalization.Translate("Return home for supplies",true));
  Assert.AreEqual("Về nhà tiếp tế",FieldLocalization.Translate("Resupply at home",true));
  Assert.AreEqual("Chưa chắc an toàn",FieldLocalization.Translate("No guarantee of safety",true));
  int water=g.bag.Count(Item.Water),bandages=g.bag.Count(Item.Bandage),bed=patient.homeId;
  float px=patient.x,pz=patient.z,hp=patient.hp;
  string f=Path.GetTempFileName();
  try{
   Assert.True(SaveSlots.Write(f,g));var restored=SaveSlots.Read(f);Assert.NotNull(restored);
   var q=restored.camp.people[2];Assert.True(q.EscortScouting);Assert.False(restored.MercyResupplyActive);
   Assert.AreEqual(px,q.x);Assert.AreEqual(pz,q.z);Assert.AreEqual(hp,q.hp);Assert.AreEqual(bed,q.homeId);
   Assert.AreEqual(1,restored.BedsUsed(restored.camp,true));Assert.AreEqual(water,restored.bag.Count(Item.Water));
   Assert.AreEqual(bandages,restored.bag.Count(Item.Bandage));Assert.AreEqual(0,restored.lastShiftOutcome);
   Assert.AreEqual("Return to Emily after scouting",restored.LastShiftTrackedObjective);
   Assert.True(restored.LastShiftDestination(out float x,out float z));Assert.AreEqual(q.x,x);Assert.AreEqual(q.z,z);
   Assert.True(restored.TrackMercyResupply());Assert.True(restored.MercyResupplyActive);
  }finally{File.Delete(f);}
 }
 [Test] public void HeldEmilySeeksPhysicalCoverWithoutCancellingHerReservation()
 {
  var g=MercyLastShiftChecks.ScoutCover();var p=g.camp.people[2];float x=p.x,z=p.z;
  string f=Path.GetTempFileName();
  try{
   Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
   var q=copy.camp.people[2];Assert.True(q.EscortScouting);Assert.AreEqual(x,q.x);Assert.AreEqual(z,q.z);
   Assert.AreEqual(1,copy.BedsUsed(copy.camp,true));Assert.False(q.civilianCover);
   g.enemies.Clear();g.X=g.CameraX=p.x;g.Z=g.CameraZ=p.z-.55f;g.Plant();g.Refresh(true);
   StringAssert.StartsWith("Escort to",g.RecruitTo(p,0));Assert.False(p.civilianCover);Assert.True(p.Following);
   Assert.AreNotEqual("Scout hold",FieldLocalization.Translate("Scout hold",true));
  }finally{File.Delete(f);}
 }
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
 [Test] public void WardStageHelpIsLocalizedInBothLanguages()
 {
  foreach(var text in new[]{
   "The ward has produced medical supplies. Meet Emily safely at Mercy to record the recovery and decide whether to reserve a kit.",
   "Use the east stairs and the ICU corridor door. Restore power or spend scrap on the manual release if offered.",
   "The pharmacy alarm is active. Return through the ICU door to the isolator before the ward can recover.",
   "Return to the ground floor. Secure the front entrance and claim Mercy from inside.",
   "Mercy is not secure yet. Follow the current security requirement before restoring the medical service.",
   "Find Emily in the rear ward. Give her the required aid and choose claimed Mercy as her shelter; walk to its gate together.",
   "The missing supplies will not all fit in your pack. Stage materials in the claimed Mercy locker over several trips.",
   "Use the carried or Mercy locker supplies to build and fuel the service. Pay only for the unfinished steps.",
   "Repair the existing aid station or rebuild it before resuming the ward service.",
   "The clinic needs a healthy available medic at the workbench. Let urgent resident care finish before production.",
   "The batch has been paid for. Keep Mercy secure and powered while the medic works.",
   "The paid medical batch is ready. Make space in Mercy storage for the whole batch; do not pay again.",
   "The paid medical batch is ready to be delivered to Mercy storage.",
   "The medical service has produced a batch. Find a safe moment to meet Emily at Mercy and record the recovery.",
   "Follow Mercy's current service requirement. Any completed steps stay recorded."
  })
  {Assert.AreEqual(text,FieldLocalization.Translate(text,false));Assert.AreNotEqual(text,FieldLocalization.Translate(text,true));}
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
