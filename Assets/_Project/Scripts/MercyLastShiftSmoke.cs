#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Greywood {
 public sealed partial class GameBootstrapper {
  IEnumerator MercyLastShiftSmoke(){
   Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;smoke=true;
   string output=Path.Combine(Application.temporaryCachePath,"FieldSmoke");Directory.CreateDirectory(output);Debug.Log("Field captures "+output);
   var kb=InputSystem.AddDevice<Keyboard>();smokeKeyboard=kb;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;
   void Need(bool ok,string what){if(ok)return;Debug.LogError("Mercy Last Shift smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
   void State(params Key[] a){kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(a));}
   IEnumerator Tap(Key k){State();yield return null;State(k);yield return null;State();yield return null;}
   IEnumerator Shot(string n){yield return new WaitForSecondsRealtime(.15f);yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,n+".png"),tex.EncodeToPNG());Destroy(tex);Debug.Log("Field check "+n+" "+mode+" "+game.Drawn+" magazine "+game.rounds);}
   // Inspect actual rendered pixels in the text area (exclude artwork,
   // icon, control border and the rest of the journal). This catches a
   // missing label that model/UI-action assertions alone cannot observe.
   IEnumerator MapFooterPixels(string tag){
    yield return new WaitForEndOfFrame();
    var tex=ScreenCapture.CaptureScreenshotAsTexture();
    int left=Mathf.Clamp(Mathf.RoundToInt((inset+(w/2-490+211+48)*scale)*tex.width/Screen.width),0,tex.width-1);
    int right=Mathf.Clamp(Mathf.RoundToInt((inset+(w/2-490+211+197)*scale)*tex.width/Screen.width),left+1,tex.width);
    int bottom=Mathf.Clamp(Mathf.RoundToInt((Screen.height-topInset-(FieldJournalLayout.FooterTop+40)*scale)*tex.height/Screen.height),0,tex.height-1);
    int top=Mathf.Clamp(Mathf.RoundToInt((Screen.height-topInset-(FieldJournalLayout.FooterTop+8)*scale)*tex.height/Screen.height),bottom+1,tex.height);
    var pixels=tex.GetPixels32();int bright=0;
    for(int y=bottom;y<top;y++)for(int x=left;x<right;x++){
     var c=pixels[y*tex.width+x];if(c.r>165&&c.g>160&&c.b>145)bright++;
    }
    File.WriteAllBytes(Path.Combine(output,tag+".png"),tex.EncodeToPNG());Destroy(tex);
    Debug.Log("Field check "+tag+" "+mode+" map_label_bright="+bright);
    Need(bright>=Mathf.Max(10,Mathf.RoundToInt(22*scale*scale)),"actual rendered journal footer label "+tag+" pixels="+bright);
   }
   void At(Expedition g,Fitting f){g.level=f.house.Level;g.X=g.CameraX=f.X+(f.X>f.house.x?-.7f:.7f);g.Z=g.CameraZ=f.Z;g.Plant();g.Refresh(true);g.Travel(0);Present();}
   // Actual physical crossing of the two existing authored openings in
   // independent geometry/smoke setups; no claim of a continuous expedition.
   foreach(bool rear in new[]{false,true}){
    var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
    var h=g.ByKey(Parcel.Mercy);var f=h.Find(rear?Fixture.Window:Fixture.Door);int sign=rear?1:-1;
    g.X=g.CameraX=f.X;g.Z=g.CameraZ=f.Z+sign*1.25f;g.Refresh(true);g.Travel(0);Enter(g);
    zoom=6.1f;yield return null;yield return null;
    Need(!h.Contains(g.X,g.Z)&&choices.Contains(f),"actual outside opening "+f.id);
    for(int i=0;i<choices.Count+1&&focus!=f;i++)yield return Tap(Key.Q);
    Need(focus==f,"actual opening focused");
    yield return Tap(Key.E);Need(f.state.open&&!f.Solid,"actual E opened original "+f.kind);
    yield return Shot(rear?"LastShiftRearOutside":"LastShiftFrontOutside");
    State(rear?Key.A:Key.D,rear?Key.S:Key.W);
    float deadline=Time.realtimeSinceStartup+12;
    while(!h.Contains(g.X,g.Z)&&Time.realtimeSinceStartup<deadline)yield return null;
    State();yield return null;
    Need(h.Contains(g.X,g.Z),"actual keyboard walk crosses "+f.kind);
    yield return Shot(rear?"LastShiftRearEntry":"LastShiftFrontEntry");
   }
   var run=new Expedition{scares=false,silence=999,minutes=740};run.enemies.Clear();run.bag.Add(Item.Parts,2);
   var hospital=run.ByKey(Parcel.Mercy);var note=hospital.Find(Fixture.Note);var ward=run.ByKey(Parcel.WardFloor);var med=ward.Find(Fixture.Medicine);
   Enter(run);At(run,note);yield return null;
   Need(choices.Contains(note)&&note.Actions(run).Contains(Expedition.LastShiftRead),"actual context offers local discovery");
   run.Act(note,Expedition.LastShiftRead);run.Act(note,Expedition.LastShiftWard);
   Need(run.LastShiftActive&&run.staffPass&&run.lastShiftPlan==2,"actual discovered local ledger and plan");
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=run.LastShiftRow;yield return null;
   Need(ObjectiveInbox.Build(run).Any(q=>q.Kind==ObjectiveInboxKind.LastShift&&q.Selection==run.LastShiftRow),"actual inbox row");
   bool old=prefs.vi;prefs.vi=false;yield return Shot("LastShiftJournalEN");prefs.vi=true;yield return Shot("LastShiftJournalVI");prefs.vi=old;
   // Real physical upper-floor approach from the corridor. V6 reached
   // the breaker/stairs but walked into a wall rather than the existing door.
   Show(ScreenMode.Play);
   var partition=ward.Find(Fixture.InnerDoor);
   run.level=ward.Level;run.X=run.CameraX=partition.X;run.Z=run.CameraZ=partition.Z-1.15f;run.Plant();run.Refresh(true);run.Travel(0);Present();yield return null;
   Need(!partition.state.open&&partition.Solid&&choices.Contains(partition),"existing closed ICU corridor door is reachable");
   for(int i=0;i<choices.Count+1&&focus!=partition;i++)yield return Tap(Key.Q);
   Need(focus==partition,"actual ICU divider focused");
   yield return Tap(Key.E);Need(partition.state.open&&!partition.Solid,"actual E opens original ICU divider");
   yield return Shot("MercyUpperDividerOpened");
   State(Key.D,Key.W);float reach=Time.realtimeSinceStartup+12;
   while(run.Z<med.Z-.10f&&Time.realtimeSinceStartup<reach)yield return null;
   State();yield return null;
   Need(run.level==ward.Level&&run.Z>partition.Z+.65f&&Mathf.Abs(run.Z-med.Z)<.3f,"physical crossing into ICU");
   State(Key.D,Key.S);reach=Time.realtimeSinceStartup+12;
   while(run.X<med.X-.85f&&Time.realtimeSinceStartup<reach)yield return null;
   State();yield return null;yield return null;
   Need(run.Range(med.X,med.Z)<1.2f&&choices.Contains(med)&&ward.Room(run.X,run.Z)==ward.Room(med.X,med.Z),"physical approach to secured cabinet from ICU door");
   yield return Shot("MercyCabinetReachedOnFoot");
   Need(med.Actions(run).Contains(Expedition.LastShiftManual)&&!ward.Power,"genuine manual action on locked unpowered pharmacy");
   int stock=med.state.stock,parts=run.bag.Count(Item.Parts);
   run.Act(med,Expedition.LastShiftManual);Need(run.LastShiftManualWorking&&run.bag.Count(Item.Parts)==parts,"timed actual manual attempt");
   yield return Shot("LastShiftManualWorking");
   State(Key.W);yield return new WaitForSecondsRealtime(.3f);State();yield return null;
   Need(!run.LastShiftManualWorking&&med.state.locked&&run.bag.Count(Item.Parts)==parts,"real movement cancellation no debit");
   At(run,med);run.Act(med,Expedition.LastShiftManual);
   float end=Time.realtimeSinceStartup+30;
   while(run.searching!=null&&Time.realtimeSinceStartup<end)yield return null;
   Need(!run.LastShiftManualWorking&&run.pharmacyOpened&&!med.state.locked&&med.state.stock==stock&&run.bag.Count(Item.Parts)==parts-1&&run.lastShiftReleasePath==2,"actual rendered timed release, exact finite cost, stock intact");
   Need(!run.AlarmLive(run.AlarmAt(ward.id))&&run.AlarmAt(ward.id).state.on,"actual alarm armed but silent power off");
   yield return Shot("LastShiftManualComplete");
   At(run,ward.Find(Fixture.Panel));run.Act(ward.Find(Fixture.Panel),"Switch on");
   Need(run.AlarmLive(run.AlarmAt(ward.id)),"actual alarm on restored current");
   yield return Shot("LastShiftAlarmLive");
   // Real E opens the previously helped, injured survivor's own roster
   // context. Disposable controlled wounds; direct Supply action is the exact
   // UI handler, not an asserted hardware mouse click.
   var aid=new Expedition{scares=false,silence=999,minutes=740};aid.enemies.Clear();
   var patient=aid.camp.people[2];aid.camp.claimed=true;
   aid.level=patient.level;aid.X=aid.CameraX=patient.x;aid.Z=aid.CameraZ=patient.z-.65f;
   aid.Refresh(true);aid.Travel(0);Enter(aid);yield return null;
   Need(aid.TalkNear()==patient,"actual local Emily contact");
   aid.Recruit(patient,"Talk");Need(aid.Recruit(patient,"Help")=="Ready to travel","real paid initial rescue");
   aid.selectedCamp=0;Need(aid.Recruit(patient,"Follow").StartsWith("Escort to"),"real escort accepted");
   patient.hp=40;patient.woundSeverity=55;patient.bleedRate=1.5f;
   yield return Tap(Key.E);Need(mode==ScreenMode.Camp,"actual E opened unjoined survivor roster");
   bool beforeLanguage=prefs.vi;prefs.vi=false;yield return Shot("MercyEscortFieldCareEN");
   prefs.vi=true;yield return Shot("MercyEscortFieldCareVI");prefs.vi=beforeLanguage;
   int bandages=aid.bag.Count(Item.Bandage);
   response=aid.Supply(patient,Item.Bandage);
   Need(patient.escort&&!patient.joined&&patient.hp>40&&patient.bleedRate==0&&aid.bag.Count(Item.Bandage)==bandages-1,"actual UI action handler pays for finite rescue field care");
   yield return Shot("MercyEscortFieldCarePaid");
   // Physical local intake in controlled native fixture: the rear ward
   // occupant and player actually walk to the original inside desk; no
   // coordinate placement after the genuine escort starts.
   var intake=new Expedition{scares=false,silence=999,minutes=740};intake.enemies.Clear();intake.camp.claimed=true;
   var ih=intake.ByKey(Parcel.Mercy);var il=ih.Find(Fixture.Note);
   intake.X=intake.CameraX=ih.x;intake.Z=intake.CameraZ=ih.z;intake.Plant();intake.Refresh(true);intake.Travel(0);
   Need(intake.Establish().Contains("claimed"),"actual Mercy claim for local intake");
   Enter(intake);At(intake,il);intake.Act(il,Expedition.LastShiftRead);intake.Act(il,Expedition.LastShiftWard);
   var resident=intake.camp.people[2];
   intake.level=resident.level;intake.X=intake.CameraX=resident.x;intake.Z=intake.CameraZ=resident.z-.65f;
   intake.Plant();intake.Refresh(true);intake.Travel(0);Present();yield return null;
   Need(intake.TalkNear()==resident,"actual local admissions survivor contact");
   int intakeBandages=intake.bag.Count(Item.Bandage);
   intake.Recruit(resident,"Talk");Need(intake.Recruit(resident,"Help")=="Ready to travel","paid local admissions aid");
   yield return Tap(Key.E);Need(mode==ScreenMode.Camp,"real local admissions roster opened");
   SelectMember(resident.id);
   Need(intake.RecruitTo(resident,Parcel.Mercy)=="Escort to Mercy admissions"&&intake.BedsUsed(intake.Current,true)==1,"real local destination action preserves bed");
   bool intakeLanguage=prefs.vi;prefs.vi=false;yield return Shot("MercyLocalIntakeRosterEN");prefs.vi=true;yield return Shot("MercyLocalIntakeRosterVI");
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=intake.LastShiftRow;yield return null;
   bool intakePosition=intake.MercyAdmissionsPosition(out float intakeX,out float intakeZ);
   Need(intake.LastShiftObjective=="Escort Emily to Mercy admissions"&&intakePosition&&
    intake.LastShiftDestination(out float intakeDestX,out float intakeDestZ)&&Mathf.Abs(intakeDestX-intakeX)<.001f&&Mathf.Abs(intakeDestZ-intakeZ)<.001f,"actual authored indoor destination");
   prefs.vi=false;yield return Shot("MercyLocalIntakeJournalEN");prefs.vi=true;yield return Shot("MercyLocalIntakeJournalVI");
   Show(ScreenMode.Play);zoom=6.1f;yield return null;
   IEnumerator IntakeWalk(float tx,float tz)
   {
    float limitTime=Time.realtimeSinceStartup+16;
    while(intake.Range(tx,tz)>.40f&&Time.realtimeSinceStartup<limitTime)
    {
     float a=tx-intake.X,b=tz-intake.Z;
     if(Mathf.Abs(a)>Mathf.Abs(b)) {if(a>0)State(Key.D,Key.S,Key.C);else State(Key.A,Key.W,Key.C);}
     else {if(b>0)State(Key.D,Key.W,Key.C);else State(Key.A,Key.S,Key.C);}
     yield return null;
     Need(ih.Contains(intake.X,intake.Z)&&ih.Contains(resident.x,resident.z),"actual intake stays inside");
    }
    State();yield return null;Need(intake.Range(tx,tz)<.75f,"actual inside aisle keyboard segment");
   }
   yield return IntakeWalk(ih.x,intake.Z);
   yield return IntakeWalk(ih.x,intakeZ);
   yield return IntakeWalk(intakeX,intakeZ);
   float intakeUntil=Time.realtimeSinceStartup+8;
   while(!resident.joined&&Time.realtimeSinceStartup<intakeUntil)yield return null;
   Need(resident.joined&&!resident.escort&&resident.homeId==Parcel.Mercy&&resident.hp>0&&
    intake.BedsUsed(intake.Base(Parcel.Mercy),true)==1&&intake.bag.Count(Item.Bandage)==intakeBandages-1&&
    intake.lastShiftOutcome==0&&!intake.LastShiftCanFile,"actual keyboard indoor arrival without exterior gate or extra reward");
   yield return Shot("MercyLocalIntakeArrival");
   Show(ScreenMode.Camp);SelectMember(resident.id);yield return null;
   prefs.vi=false;yield return Shot("MercyLocalIntakeArrivedEN");prefs.vi=true;yield return Shot("MercyLocalIntakeArrivedVI");prefs.vi=intakeLanguage;
   // Distinct actual rear-ward protocol; the front approach is dangerous
   // in this controlled fixture and Emily must not be dragged toward it.
   var rearIntake=new Expedition{scares=false,silence=999,minutes=740};rearIntake.enemies.Clear();rearIntake.camp.claimed=true;
   var rh=rearIntake.ByKey(Parcel.Mercy);var rl=rh.Find(Fixture.Note);var rd=rh.items.Find(o=>o.id==Parcel.MercyTriageDoor);
   rearIntake.X=rearIntake.CameraX=rh.x;rearIntake.Z=rearIntake.CameraZ=rh.z;rearIntake.Plant();rearIntake.Refresh(true);rearIntake.Travel(0);
   Need(rearIntake.Establish().Contains("claimed"),"actual Mercy claim for rear intake");
   Enter(rearIntake);At(rearIntake,rl);rearIntake.Act(rl,Expedition.LastShiftRead);rearIntake.Act(rl,Expedition.LastShiftWard);
   rearIntake.X=rearIntake.CameraX=rd.X;rearIntake.Z=rearIntake.CameraZ=rd.Z+.65f;rearIntake.Plant();rearIntake.Refresh(true);
   rearIntake.Act(rd,"Close");Need(rd.Solid,"actual local triage divider closed");
   var rearPatient=rearIntake.camp.people[2];rearIntake.level=rearPatient.level;rearIntake.X=rearIntake.CameraX=rearPatient.x;rearIntake.Z=rearIntake.CameraZ=rearPatient.z-.65f;
   rearIntake.Plant();rearIntake.Refresh(true);rearIntake.Travel(0);Present();yield return null;
   Need(rearIntake.TalkNear()==rearPatient,"rear physical local contact");
   int rearBandages=rearIntake.bag.Count(Item.Bandage);rearIntake.Recruit(rearPatient,"Talk");Need(rearIntake.Recruit(rearPatient,"Help")=="Ready to travel","paid rear aid");
   yield return Tap(Key.E);Need(mode==ScreenMode.Camp,"actual rear roster");
   SelectMember(rearPatient.id);Need(rearIntake.RecruitTo(rearPatient,Parcel.Mercy)=="Escort to Mercy admissions","rear choice reserved bed");
   rearIntake.enemies.Add(new Infected(996,rh.x-rh.w-.45f,rh.z-rh.d+.55f){level=0});
   Need(rearIntake.MercyRearIntakeBlocker(rearPatient)=="","rear safe at actual bay despite exterior threat");
   // Controlled local out-of-position actor: show the real objective and
   // original bay marker until the player returns to the intake stance.
   float approachOldX=rearIntake.X,approachOldZ=rearIntake.Z;
   rearIntake.X=rearIntake.CameraX=rh.x+2f;rearIntake.Z=rearIntake.CameraZ=rh.z+2.58f;rearIntake.Plant();rearIntake.Refresh(true);rearIntake.Travel(0);Present();
   Need(rearIntake.MercyRearIntakeApproach(rearPatient)&&!rearIntake.MercyRearIntakeReady(rearPatient),"genuine local rear approach, not premature check-in");
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=rearIntake.LastShiftRow;yield return null;
   prefs.vi=false;yield return Shot("MercyRearApproachJournalEN");prefs.vi=true;yield return Shot("MercyRearApproachJournalVI");
   rearIntake.X=rearIntake.CameraX=approachOldX;rearIntake.Z=rearIntake.CameraZ=approachOldZ;rearIntake.Plant();rearIntake.Refresh(true);rearIntake.Travel(0);Present();
   Show(ScreenMode.Camp);SelectMember(rearPatient.id);yield return null;
   Need(rearIntake.MercyRearIntakeReady(rearPatient),"return to exact original valid intake stance");
   prefs.vi=false;yield return Shot("MercyRearIntakeChoiceEN");prefs.vi=true;yield return Shot("MercyRearIntakeChoiceVI");
   Need(rearIntake.LastShiftObjective=="Check Emily in at the rear ward"&&rearIntake.LastShiftDestination(out float rearX,out float rearZ)&&
     Mathf.Abs(rearX-(rh.x-1.3f))<.001f&&Mathf.Abs(rearZ-(rh.z+2.58f))<.001f,"actual ready rear target, not front");

   rearPatient.activity="Escorting to "+rearIntake.Base(Parcel.Mercy).Name;
   response=rearIntake.Recruit(rearPatient,"Rear ward check-in");
   Need(response=="Emily checked in at the rear ward"&&rearPatient.joined&&!rearPatient.escort&&rearPatient.activity==null&&rearPatient.job==Duty.Rest&&rearIntake.BedsUsed(rearIntake.Base(Parcel.Mercy),true)==1&&rearIntake.bag.Count(Item.Bandage)==rearBandages-1&&
     rearIntake.lastShiftOutcome==0&&!rearIntake.LastShiftCanFile&&rd.Solid,"actual local rear action reuses existing arrival without bonus or premature service");
   yield return Shot("MercyRearIntakeArrivedVI");
   prefs.vi=false;yield return Shot("MercyRearIntakeArrivedEN");prefs.vi=intakeLanguage;
   // Real post-intake supply overview. This controlled fixture stages only
   // its own test stock; screenshots retain the exact ordinary UI state.
   section=0;yield return null;
   Need(rearIntake.LastShiftShowWardSupplyOverview,"local claimed ward supplies visible after intake");
   int missingBefore=rearIntake.LastShiftMissingSupplyWeight,packBeforeBoard=rearIntake.bag.Load;
   var boardStore=rearIntake.Base(Parcel.Mercy).stores;
   int oldStore=boardStore.Load;var oldBoardStock=boardStore.Copy();
   prefs.vi=false;yield return Shot("MercySupplyOverviewMissingEN");prefs.vi=true;yield return Shot("MercySupplyOverviewMissingVI");
   Need(boardStore.Add(Item.Wood)&&boardStore.Add(Item.Parts),"controlled finite locker staging");
   Need(rearIntake.LastShiftMissingSupplyWeight<missingBefore&&rearIntake.bag.Load==packBeforeBoard,"supply board reflects real staged stock without charging");
   prefs.vi=false;yield return Shot("MercySupplyOverviewStagedEN");prefs.vi=true;yield return Shot("MercySupplyOverviewStagedVI");
   boardStore.Apply(oldBoardStock);Need(boardStore.Load==oldStore&&rearIntake.LastShiftMissingSupplyWeight==missingBefore,"restore exact test locker stock");
   prefs.vi=intakeLanguage;
   // Controlled native presentation of the real two-shelter choice. Use
   // ordinary E, actual local/paid model handlers and UI-only preview. No
   // claim of a complete natural expedition or simulated mouse click.
   var chosen=new Expedition{scares=false,silence=999,minutes=740};chosen.enemies.Clear();chosen.camp.claimed=true;
   var ch=chosen.ByKey(Parcel.Mercy);var ledger=ch.Find(Fixture.Note);
   chosen.X=chosen.CameraX=ch.x;chosen.Z=chosen.CameraZ=ch.z;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);
   Need(chosen.Establish().Contains("claimed")&&chosen.Current.id==Parcel.Mercy,"real second available shelter");
   Enter(chosen);At(chosen,ledger);chosen.Act(ledger,Expedition.LastShiftRead);chosen.Act(ledger,Expedition.LastShiftWard);
   var evacuee=chosen.camp.people[2];
   chosen.level=evacuee.level;chosen.X=chosen.CameraX=evacuee.x;chosen.Z=chosen.CameraZ=evacuee.z-.65f;
   chosen.Plant();chosen.Refresh(true);chosen.Travel(0);Present();yield return null;
   Need(chosen.TalkNear()==evacuee,"real local shelter choice contact");
   chosen.Recruit(evacuee,"Talk");Need(chosen.Recruit(evacuee,"Help")=="Ready to travel","real paid rescue before choice");
   yield return Tap(Key.E);Need(mode==ScreenMode.Camp,"real E opens destination choice");
   SelectMember(evacuee.id);escortDestinationPreview=0;
   bool choiceLanguage=prefs.vi;prefs.vi=false;yield return Shot("MercyEvacDestinationGreywoodEN");
   prefs.vi=true;yield return Shot("MercyEvacDestinationGreywoodVI");
   escortDestinationPreview=Parcel.Mercy;yield return Shot("MercyEvacDestinationMercyVI");
   Need(!evacuee.escort&&chosen.BedsUsed(chosen.camp,true)==0&&chosen.BedsUsed(chosen.Base(Parcel.Mercy),true)==0,"preview never reserves either bed");
   escortDestinationPreview=0;response=chosen.RecruitTo(evacuee,0);
   Need(evacuee.escort&&evacuee.homeId==0&&chosen.BedsUsed(chosen.camp,true)==1&&chosen.Current.id==Parcel.Mercy,"real exact local destination action");
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=chosen.LastShiftRow;yield return null;
   Need(chosen.LastShiftInboxStatus=="Evacuation under way"&&!chosen.LastShiftShowPreparation&&chosen.LastShiftInstruction.StartsWith("Stay close to Emily."),"actual changed route stage avoids ward redirect");
   prefs.vi=false;yield return Shot("MercyActualEscortingEN");prefs.vi=true;yield return Shot("MercyActualEscortingVI");
   Show(ScreenMode.Camp);SelectMember(evacuee.id);yield return null;
   prefs.vi=false;yield return Shot("MercyScoutOfferedEN");prefs.vi=true;yield return Shot("MercyScoutOfferedVI");
   response=chosen.Recruit(evacuee,"Scout ahead");
   Need(evacuee.EscortScouting&&evacuee.Active&&!evacuee.Following&&chosen.BedsUsed(chosen.camp,true)==1,"actual local scout handler preserves real bed and vulnerability");
   prefs.vi=false;yield return Shot("MercyScoutPausedEN");prefs.vi=true;yield return Shot("MercyScoutPausedVI");
   // V20 actual rear preparation claimed a local vacant ward but missed
   // the choice before opening an unsafe exit. Observe the advisory UI with
   // that exact physical closed-divider state, without auto-reserving.
   var hintDivider=ch.items.Find(f=>f.id==Parcel.MercyTriageDoor);
   Need(!chosen.HeldMercyWardBedAvailable(evacuee),"open divider does not suggest local ward");
   Show(ScreenMode.Play);chosen.X=chosen.CameraX=hintDivider.X;chosen.Z=chosen.CameraZ=hintDivider.Z+1.05f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);
   chosen.Act(hintDivider,"Close");Need(hintDivider.Solid,"real ordinary divider closed for advisory");
   chosen.X=chosen.CameraX=evacuee.x;chosen.Z=chosen.CameraZ=evacuee.z-.65f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);Present();yield return null;
   Show(ScreenMode.Camp);SelectMember(evacuee.id);Need(chosen.HeldMercyWardBedAvailable(evacuee)&&evacuee.homeId==0&&chosen.BedsUsed(chosen.Base(Parcel.Mercy),true)==0,"advisory only no reservation");
   prefs.vi=false;yield return Shot("MercyHeldLocalWardHintEN");prefs.vi=true;yield return Shot("MercyHeldLocalWardHintVI");
   Show(ScreenMode.Play);chosen.X=chosen.CameraX=hintDivider.X;chosen.Z=chosen.CameraZ=hintDivider.Z+1.05f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);chosen.Act(hintDivider,"Open");
   Need(!hintDivider.Solid,"restore original divider before old fixture");
   chosen.X=chosen.CameraX=evacuee.x;chosen.Z=chosen.CameraZ=evacuee.z-.65f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);Present();yield return null;
   Show(ScreenMode.Camp);SelectMember(evacuee.id);
   // Preview only; no transfer until explicit local model action.
   Need(chosen.HeldMercyDestinationBlocker(evacuee,0)=="Reserved shelter unchanged","current reservation is visibly non-actionable");
   prefs.vi=false;yield return Shot("MercyHeldShelterCurrentEN");prefs.vi=true;yield return Shot("MercyHeldShelterCurrentVI");
   escortDestinationPreview=Parcel.Mercy;
   var capA=chosen.camp.people[0];var capB=chosen.camp.people[1];bool capAJoined=capA.joined,capBJoined=capB.joined;int capAHome=capA.homeId,capBHome=capB.homeId;
   capA.joined=capB.joined=true;capA.homeId=capB.homeId=Parcel.Mercy;
   Need(chosen.HeldMercyDestinationBlocker(evacuee,Parcel.Mercy)=="Claim the house or add a bunk","full alternative is visibly non-actionable");
   prefs.vi=false;yield return Shot("MercyHeldShelterFullEN");prefs.vi=true;yield return Shot("MercyHeldShelterFullVI");
   capA.joined=capAJoined;capB.joined=capBJoined;capA.homeId=capAHome;capB.homeId=capBHome;
   Need(chosen.HeldMercyDestinationBlocker(evacuee,Parcel.Mercy)=="","available local alternative action");
   prefs.vi=false;yield return Shot("MercyHeldShelterPreviewEN");prefs.vi=true;yield return Shot("MercyHeldShelterPreviewVI");
   Need(evacuee.homeId==0&&chosen.BedsUsed(chosen.camp,true)==1&&chosen.BedsUsed(chosen.Base(Parcel.Mercy),true)==0,
        "held alternative preview does not transfer actual bed");
   response=chosen.ChangeHeldMercyDestination(evacuee,Parcel.Mercy);
   Need(response=="New shelter reserved; Emily is still waiting"&&evacuee.EscortScouting&&!evacuee.Following&&
        chosen.BedsUsed(chosen.camp,true)==0&&chosen.BedsUsed(chosen.Base(Parcel.Mercy),true)==1&&chosen.lastShiftOutcome==0,"held destination transfer is one real reservation");
   yield return Shot("MercyHeldShelterChangedVI");prefs.vi=false;yield return Shot("MercyHeldShelterChangedEN");prefs.vi=true;
   // The genuinely reserved local ward is now held behind a real closed
   // divider. Offer a meaningful solitary rear scouting choice.
   Show(ScreenMode.Play);chosen.X=chosen.CameraX=hintDivider.X;chosen.Z=chosen.CameraZ=hintDivider.Z+1.05f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);
   chosen.Act(hintDivider,"Close");
   chosen.X=chosen.CameraX=evacuee.x;chosen.Z=chosen.CameraZ=evacuee.z-.65f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);Present();yield return null;
   Need(chosen.MercyRearHoldScoutAdvice(evacuee)&&chosen.LastShiftInstruction==Expedition.MercyRearScoutAdvice&&chosen.BedsUsed(chosen.Base(Parcel.Mercy),true)==1,"actual held-local scouting guidance with original finite reservation");
   Show(ScreenMode.Camp);SelectMember(evacuee.id);prefs.vi=false;yield return Shot("MercyProtectedHoldEN");prefs.vi=true;yield return Shot("MercyProtectedHoldVI");
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=chosen.LastShiftRow;
   prefs.vi=false;yield return Shot("MercyProtectedScoutJournalEN");prefs.vi=true;yield return Shot("MercyProtectedScoutJournalVI");
   Show(ScreenMode.Play);chosen.X=chosen.CameraX=hintDivider.X;chosen.Z=chosen.CameraZ=hintDivider.Z+1.05f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);chosen.Act(hintDivider,"Open");
   chosen.X=chosen.CameraX=evacuee.x;chosen.Z=chosen.CameraZ=evacuee.z-.65f;chosen.Plant();chosen.Refresh(true);chosen.Travel(0);Present();yield return null;
   Show(ScreenMode.Camp);SelectMember(evacuee.id);
   escortDestinationPreview=0;Need(chosen.ChangeHeldMercyDestination(evacuee,0)=="New shelter reserved; Emily is still waiting"&&
        chosen.BedsUsed(chosen.camp,true)==1&&chosen.BedsUsed(chosen.Base(Parcel.Mercy),true)==0,"explicit return to original destination");

   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=chosen.LastShiftRow;yield return null;
   Need(chosen.LastShiftObjective=="Return to Emily after scouting"&&chosen.LastShiftDestination(out float sx,out float sz)&&System.Math.Abs(sx-evacuee.x)<.01f&&System.Math.Abs(sz-evacuee.z)<.01f,"real held survivor tracking");
   prefs.vi=false;yield return Shot("MercyScoutJournalEN");yield return Shot("MercyResupplyOfferedEN");
   prefs.vi=true;yield return Shot("MercyScoutJournalVI");yield return Shot("MercyResupplyOfferedVI");
   Need(!chosen.LastShiftShowPreparation&&!chosen.LastShiftCanFile,"held resupply action row is not occupied by preparation or historical choice");
   Need(chosen.MercyResupplyAvailable&&chosen.TrackMercyResupply()&&chosen.MercyResupplyActive&&
       chosen.LastShiftTrackedObjective=="Return home for supplies"&&chosen.LastShiftDestination(out float rx,out float rz)&&
       System.Math.Abs(rx-chosen.camp.GateX)<.01f&&System.Math.Abs(rz-chosen.camp.GateZ)<.01f,
       "real journal resupply action selects actual home gate while Emily waits");
   prefs.vi=false;yield return Shot("MercyResupplyChoiceEN");prefs.vi=true;yield return Shot("MercyResupplyChoiceVI");
   Need(chosen.TrackLastShift()&&!chosen.MercyResupplyActive&&chosen.LastShiftDestination(out rx,out rz)&&
       System.Math.Abs(rx-evacuee.x)<.01f&&System.Math.Abs(rz-evacuee.z)<.01f&&
       evacuee.EscortScouting&&chosen.BedsUsed(chosen.camp,true)==1&&chosen.lastShiftOutcome==0,
       "resupply toggle returns to real patient without arrival or reservation change");
   yield return Shot("MercyResupplyReturnedVI");
   Need(chosen.MercyInspectionAvailable&&chosen.CycleMercyInspection()&&!chosen.MercyInspectionCanRecord&&
       chosen.CycleMercyInspection()&&chosen.MercyInspectionName=="Rear treatment bay"&&chosen.MercyInspectionCanRecord,
       "actual held local optional inspection target, no remote record");
   prefs.vi=false;yield return Shot("MercyObservationChoiceEN");prefs.vi=true;yield return Shot("MercyObservationChoiceVI");
   response=chosen.RecordMercyInspection();Need(response=="Observation recorded; return to the mission"&&!chosen.MercyInspectionActive&&
       evacuee.EscortScouting&&chosen.BedsUsed(chosen.camp,true)==1&&chosen.lastShiftOutcome==0,"observation is not safety clearance or reward");
   yield return Shot("MercyObservationRecordedVI");
   response=chosen.RecruitTo(evacuee,0);Need(evacuee.Following&&!evacuee.EscortScouting&&chosen.BedsUsed(chosen.camp,true)==1,"actual local resume handler keeps bed");
   prefs.vi=choiceLanguage;
   // Native movement through the actual hospital interior. Isolated setup
   // creates a visible game actor and a legitimately paused evacuee, then
   // the ordinary native frame loop performs her bounded physical retreat.
   var coverRun=MercyLastShiftChecks.ScoutCover(beforeMovement:true);
   var held=coverRun.camp.people[2];var danger=coverRun.enemies.Single(e=>e.id==996);
   float hx=held.x,hz=held.z;Enter(coverRun);zoom=6.1f;yield return null;
   float coverDeadline=Time.realtimeSinceStartup+8f;
   while(held.activity!="Waiting behind cover"&&Time.realtimeSinceStartup<coverDeadline)yield return null;
   Need(held.activity=="Waiting behind cover"&&held.EscortScouting&&held.Active&&!held.Following&&held.Gap(hx,hz)>.70f&&
       !coverRun.VisualClear(held.x,held.z,danger.x,danger.z)&&coverRun.BedsUsed(coverRun.camp,true)==1,
       "actual native held Emily physically finds hospital cover and keeps reservation");
   bool coverLanguage=prefs.vi;prefs.vi=false;yield return Shot("MercyScoutCoverWorldEN");
   prefs.vi=true;yield return Shot("MercyScoutCoverWorldVI");
   Show(ScreenMode.Camp);SelectMember(held.id);yield return null;
   prefs.vi=false;yield return Shot("MercyScoutCoverRosterEN");prefs.vi=true;yield return Shot("MercyScoutCoverRosterVI");prefs.vi=coverLanguage;
   // Actual paid work from the shared controlled model fixture. Finite
   // output remains pending at capacity, even when part of it could fit.
   var batchRun=MercyLastShiftChecks.Ward(holdPaidBatch:true);var deliverySite=batchRun.MercyClinicSource;
   Need(batchRun.mercyClinicPending&&batchRun.mercyClinicBatches==0&&deliverySite.stores.Add(Item.Wood),"actual queued medical batch and occupied storage");
   int limit=deliverySite.stores.limit;deliverySite.stores.limit=deliverySite.stores.Load+2;batchRun.Advance(60);
   Need(batchRun.MercyClinicAwaitingDelivery&&batchRun.MercyClinicDeliveryBlocker=="Make room for 2 bandages and 1 salve"&&deliverySite.stores.Count(Item.Bandage)==0&&deliverySite.stores.Count(Item.Antiseptic)==0,"actual paid output blocked atomically");
   Enter(batchRun);Show(ScreenMode.Camp);section=2;bay=batchRun.MercyClinicStation.bay;yield return null;
   bool stockLanguage=prefs.vi;prefs.vi=false;yield return Shot("MercyPaidBatchBlockedEN");prefs.vi=true;yield return Shot("MercyPaidBatchBlockedVI");
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=batchRun.LastShiftRow;yield return null;
   yield return Shot("MercyPaidBatchObjectiveVI");
   Need(deliverySite.stores.Take(Item.Wood),"real supply capacity released");
   batchRun.Advance(1);deliverySite.stores.limit=limit;
   Need(batchRun.mercyClinicBatches==1&&!batchRun.mercyClinicPending&&deliverySite.stores.Count(Item.Bandage)==2&&deliverySite.stores.Count(Item.Antiseptic)==1,"actual finite delivery completed once");
   // Actual UI had the second historical choice covered by the generic
   // Map footer. Capture the ready two-choice journal in both languages
   // at its real responsive layout; invoke the exact existing menu handler,
   // distinct from claiming a physical mouse click.
   Need(batchRun.LastShiftCanFile,"actual completed batch exposes both historical choices");
   prefs.vi=false;yield return Shot("MercyPaidBatchReceivedEN");
   prefs.vi=true;yield return Shot("MercyPaidBatchReceivedVI");
   // Multiple real language switches at the exact ready decision screen.
   // Both the original transitional frame and following frames must render.
   for(int probe=0;probe<6;probe++){
    prefs.vi=(probe%2==0);yield return null;
    yield return MapFooterPixels("MercyMapFooter"+probe+"A");
    yield return null;yield return MapFooterPixels("MercyMapFooter"+probe+"B");
   }
   prefs.vi=true;
   int reserveBefore=deliverySite.stores.Count(Item.Kit),packBefore=batchRun.bag.Count(Item.Kit);
   Need(packBefore>0&&batchRun.FileLastShift(true)=="Last shift recorded • medical kit reserved"&&
    batchRun.lastShiftOutcome==2&&batchRun.lastShiftReservedKit&&deliverySite.stores.Count(Item.Kit)==reserveBefore+1&&batchRun.bag.Count(Item.Kit)==packBefore-1,
    "actual paid historical reserve via the same visible action handler once");
   yield return Shot("MercyPaidBatchFiledVI");prefs.vi=stockLanguage;
   // The controlled casualty helper uses the real infected strike. The
   // resulting closed mission remains readable in the actual journal.
   var lost=MercyLastShiftChecks.FailedEscort();
   Enter(lost);Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=lost.LastShiftRow;yield return null;
   Need(lost.LastShiftFailed&&!lost.LastShiftActive&&!lost.LastShiftCanFile,"actual lost rescue has no file or tracking action");
   bool failedLanguage=prefs.vi;prefs.vi=false;yield return Shot("MercyEscortLossEN");
   prefs.vi=true;yield return Shot("MercyEscortLossVI");prefs.vi=failedLanguage;
   // Existing valid settlement simulations exercise the two outcomes with
   // documented controlled arrival setups, not fictitious full player paths.
   foreach(bool local in new[]{false,true}){
    var g=local?MercyLastShiftChecks.Ward():MercyLastShiftChecks.Evacuated(true);
    Enter(g);Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=g.LastShiftRow;yield return null;
    Need(g.lastShiftOutcome==(local?2:1)&&g.lastShiftReservedKit,"actual paid outcome record");
    yield return Shot(local?"LastShiftWardOutcome":"LastShiftEvacOutcome");
    string file=Path.Combine(output,"last-shift-disposable-"+(local?"ward":"evac")+".json");
    try{
     Need(SaveSlots.Write(file,g),"actual disposable save");
     var copy=SaveSlots.Read(file);Need(copy!=null&&copy.lastShiftOutcome==g.lastShiftOutcome&&copy.lastShiftBase==g.lastShiftBase&&copy.lastShiftReservedKit&&!copy.LastShiftActive,"actual restored outcome");
     int count=copy.lastShiftBase==0?copy.locker.Count(Item.Kit):copy.Base(copy.lastShiftBase).stores.Count(Item.Kit);
     Need(copy.FileLastShift(true)=="Last shift already recorded"&&count==(copy.lastShiftBase==0?copy.locker.Count(Item.Kit):copy.Base(copy.lastShiftBase).stores.Count(Item.Kit)),"no repeat debit after actual load");
    }finally{if(File.Exists(file))File.Delete(file);}
   }
   // Actual AI front breach while a living joined patient is in rear ward.
   // Controlled starting fixture, then ordinary native frames and keyboard.
   var breachRun=MercyLastShiftChecks.BreachWarningFixture();
   var breachHouse=breachRun.ByKey(Parcel.Mercy);
   var breachEntry=breachHouse.Find(Fixture.Door);
   var breachDivider=breachHouse.items.Single(o=>o.id==Parcel.MercyTriageDoor);
   Enter(breachRun);zoom=5.5f;yield return null;
   float breachUntil=Time.realtimeSinceStartup+12;
   while(!breachEntry.state.broken&&Time.realtimeSinceStartup<breachUntil)yield return null;
   Need(breachEntry.state.broken&&breachRun.MercyDividerBreachWarning(breachDivider)&&breachDivider.Solid,"actual front breach and local protected partition");
   var breachedRear=breachHouse.Find(Fixture.Window);
   Need(breachRun.TrackLastShift()&&breachRun.LastShiftTrackedObjective==Expedition.MercyInspectRearObjective&&
        breachRun.LastShiftDestination(out float guideX,out float guideZ)&&
        Mathf.Abs(guideX-breachedRear.X)<.01f&&Mathf.Abs(guideZ-(breachedRear.Z-1.15f))<.01f&&
        breachHouse.Contains(guideX,guideZ),"actual local guide targets rear interior, not unsafe east stairs");
   prefs.vi=false;yield return Shot("MercyBreachLocalGuideEN");prefs.vi=true;yield return Shot("MercyBreachLocalGuideVI");
   // Game clock is paused for the local journal capture, then real keyboard
   // quick-use opens decision context rather than exposing the patient.
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=breachRun.LastShiftRow;
   prefs.vi=false;yield return Shot("MercyBreachJournalEN");prefs.vi=true;yield return Shot("MercyBreachJournalVI");
   Show(ScreenMode.Play);yield return null;
   if(!context)yield return Tap(Key.Q);
   for(int i=0;i<choices.Count+1&&focus!=breachDivider;i++)yield return Tap(Key.Q);
   Need(focus==breachDivider&&context,"actual closed divider selected via keyboard");
   yield return Tap(Key.E);
   Need(context&&breachDivider.Solid&&breachRun.MercyRearBreachRisk,"actual E does not blindly open the divider after heard breach");
   prefs.vi=false;yield return Shot("MercyBreachChoiceEN");prefs.vi=true;yield return Shot("MercyBreachChoiceVI");
   // Exact button handler, not a physical mouse click; explicit open stays
   // possible and changes real geometry, without making patient invulnerable.
   ActOn(breachDivider,"Open");yield return null;
   Need(breachDivider.state.open&&!breachDivider.Solid,"explicit actual Open action remains legal");
   yield return Shot("MercyBreachExplicitOpenVI");
   // Actual held rear patient moves physically while both exits stay closed.
   var rearRun=MercyLastShiftChecks.RearScoutStandOffFixture();
   var rearHospital=rearRun.ByKey(Parcel.Mercy);var riskRearPatient=rearRun.camp.people[2];var rearWindow=rearHospital.Find(Fixture.Window);
   rearRun.bag.Add(Item.Wood);rearRun.Act(rearWindow,"Board");Need(rearWindow.state.boarded,"native controlled finite board");
   float rearStartX=riskRearPatient.x,rearStartZ=riskRearPatient.z;Enter(rearRun);zoom=5.5f;yield return null;
   Need(rearRun.MercyRearExitChoice(rearWindow),"actual rear patient and local window risk");
   if(!context)yield return Tap(Key.Q);
   for(int i=0;i<choices.Count+1&&focus!=rearWindow;i++)yield return Tap(Key.Q);
   Need(focus==rearWindow&&context,"actual rear window selected via keyboard");
   yield return Tap(Key.E);
   Need(context&&rearWindow.state.boarded&&rearWindow.Solid,"actual E does not unboard protected rear window");
   prefs.vi=false;yield return Shot("MercyRearWindowBoardedRiskEN");prefs.vi=true;yield return Shot("MercyRearWindowBoardedRiskVI");
   ActOn(rearWindow,"Unboard");yield return null;
   Need(!rearWindow.state.boarded&&rearWindow.Solid&&rearRun.MercyRearExitChoice(rearWindow),"explicit ordinary Unboard leaves real rear closed");
   yield return Tap(Key.E);Need(context&&rearWindow.Solid,"actual E does not open protected rear window");
   prefs.vi=false;yield return Shot("MercyRearWindowClosedRiskEN");prefs.vi=true;yield return Shot("MercyRearWindowClosedRiskVI");
   context=false;float retreatUntil=Time.realtimeSinceStartup+12;
   while(riskRearPatient.Gap(rearWindow.X,rearWindow.Z)<3.6f&&Time.realtimeSinceStartup<retreatUntil)yield return null;
   Need(riskRearPatient.Gap(rearStartX,rearStartZ)>.7f&&riskRearPatient.Gap(rearWindow.X,rearWindow.Z)>=3.6f&&riskRearPatient.EscortScouting&&rearWindow.Solid,
      "native actual patient moved away while rear closed, no auto intake");
   prefs.vi=false;yield return Shot("MercyRearPatientStandOffEN");prefs.vi=true;yield return Shot("MercyRearPatientStandOffVI");
   ActOn(rearWindow,"Open");yield return null;Need(rearWindow.state.open&&!rearWindow.Solid,"explicit rear open remains ordinary legal action");
   yield return Shot("MercyRearWindowExplicitOpenVI");
   var reviewRun=MercyLastShiftChecks.HeldRearReviewFixture();var reviewPatient=reviewRun.camp.people[2];var reviewHouse=reviewRun.ByKey(Parcel.Mercy);
   Enter(reviewRun);zoom=5.5f;yield return null;
   Show(ScreenMode.Camp);section=3;SelectMember(2);yield return null;
   prefs.vi=false;yield return Shot("MercyHeldRecheckEN");prefs.vi=true;yield return Shot("MercyHeldRecheckVI");
   reviewRun.enemies.Add(new Infected(9974,reviewHouse.x,reviewHouse.z+1.5f){level=0});
   response=reviewRun.Recruit(reviewPatient,"Recheck rear intake");
   Need(response=="Check-in paused: danger nearby"&&reviewPatient.EscortScouting&&!reviewPatient.joined,"native review refusal retains held state");
   prefs.vi=false;yield return Shot("MercyHeldRecheckBlockedEN");prefs.vi=true;yield return Shot("MercyHeldRecheckBlockedVI");
   reviewRun.enemies.Clear();response=reviewRun.Recruit(reviewPatient,"Recheck rear intake");
   Need(reviewPatient.joined&&!reviewPatient.escort&&reviewRun.lastShiftOutcome==0,"native explicit safe recheck admitted, no fabricated mission finish");
   yield return Shot("MercyHeldRecheckArrivedVI");
   var joinedRear=reviewHouse.Find(Fixture.Window);
   Show(ScreenMode.Play);
   reviewRun.X=reviewRun.CameraX=joinedRear.X-.8f;reviewRun.Z=reviewRun.CameraZ=joinedRear.Z-1.15f;
   reviewRun.Plant();reviewRun.Refresh(true);reviewRun.Travel(0);Present();yield return null;
   if(!context)yield return Tap(Key.Q);
   for(int i=0;i<choices.Count+1&&focus!=joinedRear;i++)yield return Tap(Key.Q);
   Need(focus==joinedRear&&context&&reviewRun.MercyRearExitChoice(joinedRear),"native joined local rear risk context");
   yield return Tap(Key.E);Need(joinedRear.Solid&&context,"actual E keeps joined patient rear closed");
   prefs.vi=false;yield return Shot("MercyJoinedRearRiskEN");prefs.vi=true;yield return Shot("MercyJoinedRearRiskVI");
   // Actual local siege sound, in a separate controlled held-patient run.
   var impactRun=MercyLastShiftChecks.RearScoutStandOffFixture();var impactHouse=impactRun.ByKey(Parcel.Mercy);
   var impactRear=impactHouse.Find(Fixture.Window);impactRun.bag.Add(Item.Wood);impactRun.Act(impactRear,"Board");
   Enter(impactRun);zoom=5.5f;yield return null;
   impactRun.enemies.Add(new Infected(9973,impactRear.X,impactRear.Z+1.15f){intent=Intent.Investigate,tx=impactRun.X,tz=impactRun.Z,memory=12,level=0});
   impactRun.Refresh(true);float impactUntil=Time.realtimeSinceStartup+10;
   while(!impactRun.MercyRearImpactRecent&&Time.realtimeSinceStartup<impactUntil)yield return null;
   Need(impactRun.MercyRearImpactRecent&&impactRear.Solid&&impactRear.state.boarded,"actual nearby rear impact produces audible memory without exposure");
   if(!context)yield return Tap(Key.Q);
   for(int i=0;i<choices.Count+1&&focus!=impactRear;i++)yield return Tap(Key.Q);
   Need(focus==impactRear&&context,"native impacted rear window context");
   yield return Tap(Key.E);Need(impactRear.state.boarded&&impactRear.Solid,"native E does not remove impacted board");
   prefs.vi=false;yield return Shot("MercyRearHeardImpactEN");prefs.vi=true;yield return Shot("MercyRearHeardImpactVI");
   // Actual finite trade-off: existing original lamp is lost, one carried scrap.
   var lampRun=MercyLastShiftChecks.MercyLampSalvageFixture();var lampHouse=lampRun.ByKey(Parcel.Mercy);var lamp=lampHouse.Find(Fixture.Lamp);
   int beforeLamp=lampRun.bag.Count(Item.Parts);Enter(lampRun);zoom=5.5f;yield return null;
   if(!context)yield return Tap(Key.Q);
   for(int i=0;i<choices.Count+1&&focus!=lamp;i++)yield return Tap(Key.Q);
   Need(focus==lamp&&context&&lampRun.MercyLampSalvageOffered(lamp),"actual finite lamp context");
   if(lamp.state.on)ActOn(lamp,"Switch off");
   prefs.vi=false;yield return Shot("MercyLampTradeoffEN");prefs.vi=true;yield return Shot("MercyLampTradeoffVI");
   ActOn(lamp,Expedition.MercyLampSalvageAction);yield return null;
   Need(lamp.state.removed&&lampRun.bag.Count(Item.Parts)==beforeLamp+1,"actual lamp lost and one scrap paid into pack");
   context=false;yield return Shot("MercyLampAfterSalvageVI");
   string lampSave=Path.Combine(output,"mercy-lamp-disposable.json");
   try{
    Need(SaveSlots.Write(lampSave,lampRun),"actual disposable save after lamp removal");
    var restoredLampRun=SaveSlots.Read(lampSave);Need(restoredLampRun!=null,"actual loaded lamp fixture save");
    var restoredLamp=restoredLampRun.ByKey(Parcel.Mercy).Find(Fixture.Lamp);
    Need(restoredLamp.state.removed&&restoredLamp.state.spent&&!restoredLampRun.MercyLampSalvageOffered(restoredLamp)&&
      restoredLampRun.bag.Count(Item.Parts)==beforeLamp+1,"persisted loss and finite scrap, no repeat after actual reload");
   }finally{if(File.Exists(lampSave))File.Delete(lampSave);}
   // Real local seat versus carried plank; no new stock or duplicate reward.
   var chairRun=MercyLastShiftChecks.MercyChairTradeoffFixture();
   var chair=chairRun.ByKey(Parcel.Mercy).Find(Fixture.Chair);int chairWood=chairRun.bag.Count(Item.Wood);
   Enter(chairRun);zoom=5.5f;yield return null;
   if(!context)yield return Tap(Key.Q);
   for(int i=0;i<choices.Count+1&&focus!=chair;i++)yield return Tap(Key.Q);
   Need(focus==chair&&context&&chair.Actions(chairRun).Contains("Rest")&&chair.Actions(chairRun).Contains("Dismantle"),"actual local chair context and rest retained");
   prefs.vi=false;yield return Shot("MercyChairTradeoffEN");prefs.vi=true;yield return Shot("MercyChairTradeoffVI");
   int packLimit=chairRun.bag.limit;chairRun.bag.limit=chairRun.bag.Load;
   ActOn(chair,"Dismantle");yield return null;Need(!chair.state.removed&&chairRun.bag.Count(Item.Wood)==chairWood&&chairRun.notice=="Pack full","actual full pack preserves seat and explains refusal");
   chairRun.bag.limit=packLimit;ActOn(chair,"Dismantle");yield return null;
   Need(chair.state.removed&&chairRun.bag.Count(Item.Wood)==chairWood+1&&chairRun.notice=="Recovered one plank • object dismantled","one existing plank and lost real chair, success replaces stale failure");
   context=false;yield return Shot("MercyChairAfterDismantleVI");
   string chairSave=Path.Combine(output,"mercy-chair-disposable.json");
   try{
    Need(SaveSlots.Write(chairSave,chairRun),"actual disposable chair save");
    var restored=SaveSlots.Read(chairSave);
    Need(restored!=null&&restored.ByKey(Parcel.Mercy).Find(Fixture.Chair).state.removed&&restored.bag.Count(Item.Wood)==chairWood+1,"real destroyed seat and finite plank persisted");
   }finally{if(File.Exists(chairSave))File.Delete(chairSave);}
   // Real three-spear crate in the existing Ash barn. Both independent
   // actions are captured before handling; invoke the exact GUI action
   // method in controlled fixtures (not a claim of physical mouse input).
   foreach(bool equipLoot in new[]{false,true}){
    var lootRun=new Expedition{scares=false,silence=999,minutes=740};lootRun.enemies.Clear();
    var ash=lootRun.ByKey(1);var crate=ash?.items.Find(f=>f.id==111);
    Need(ash!=null&&crate!=null&&crate.kind==Fixture.Box&&crate.loot==Item.Spear&&crate.state.stock==3,"genuine authored three-spear crate");
    Enter(lootRun);At(lootRun,crate);yield return null;
    lootRun.Act(crate,"Open");lootRun.Act(crate,"Search");
    float searchEnd=Time.realtimeSinceStartup+20;while(lootRun.searching!=null&&Time.realtimeSinceStartup<searchEnd)yield return null;
    Need(crate.state.searched&&crate.state.stock==3&&mode==ScreenMode.Loot&&lootSource==crate,"actual ordinary timed search opens three-weapon loot panel");
    int beforeSpears=lootRun.bag.Count(Item.Spear),beforeDraw=lootRun.Drawn;
    if(!equipLoot){prefs.vi=false;yield return Shot("LootThreeSpearsEN");prefs.vi=true;yield return Shot("LootThreeSpearsVI");}
    TakeLootSelection(crate,Item.Spear,false,3,equipLoot,false,!equipLoot);yield return null;
    Need(crate.state.stock==2,"exact one from three for each independent action");
    if(equipLoot){yield return new WaitForSecondsRealtime(.8f);Need(lootRun.Drawn==(int)Item.Spear+1&&mode==ScreenMode.Play,"take and equip switches real weapon after finite take");}
    else {Need(lootRun.bag.Count(Item.Spear)==beforeSpears+1&&lootRun.Drawn==beforeDraw&&mode==ScreenMode.Loot,"take half stays in loot without switching");yield return Shot("LootTwoSpearsVI");}
   }
   prefs.vi=failedLanguage;
   Debug.Log("Mercy Last Shift smoke PASS: two real keyboard entries, bilingual discovery, real timed manual release, alarm restores, distinct actual outcome records and save reload");
   inRun=false;RequestOrderlyExit();
  }
  IEnumerator MercyWardArtSmoke()
  {
   Application.runInBackground=true;smoke=true;
   string output=Path.Combine(Application.temporaryCachePath,"FieldSmoke");Directory.CreateDirectory(output);Debug.Log("Field captures "+output);
   void Need(bool ok,string what){if(ok)return;Debug.LogError("Mercy ward art smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
   IEnumerator Shot(string n){yield return new WaitForSecondsRealtime(.25f);yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,n+".png"),tex.EncodeToPNG());Destroy(tex);Debug.Log("Field check "+n+" "+mode+" "+game.Drawn);}
   // Controlled, disposable presentation and actual original fixture actions.
   var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
   var ground=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);var med=ward.Find(Fixture.Medicine);
   var panel=ward.Find(Fixture.Panel);var note=ground.Find(Fixture.Note);int original=med.state.stock;
   void At(Fitting f){g.level=f.house.Level;g.X=g.CameraX=f.X+(f.X>f.house.x?-.85f:.85f);g.Z=g.CameraZ=f.Z;g.Refresh(true);g.Travel(0);g.Plant();Present();}
   Enter(g);
   var door=ground.Find(Fixture.Door);var window=ground.Find(Fixture.Window);
   foreach(var f in new[]{door,window}){
    g.level=0;g.X=g.CameraX=f==door?f.X:ground.x+ground.w+1.6f;g.Z=g.CameraZ=f.Z+(f==door?-2.1f:.7f);g.Refresh(true);g.Travel(0);g.Plant();zoom=6.1f;g.noticeTime=0;Present();yield return null;
    Need(chunks[Parcel.Mercy].facade.Any(t=>t&&t.name==(f==door?"WALK-IN":"WARD WINDOWS")),"original route has dedicated plaque");
    yield return Shot(f==door?"MercyWalkInApproach":"MercyWardWindowsApproach");
   }
   At(note);g.Act(note,Expedition.LastShiftRead);Need(g.staffPass,"admissions preserves staff access");
   At(med);zoom=4.6f;Present();yield return null;yield return null;
   Prop Find()=>chunks[Parcel.Mercy].props.Find(p=>p.o==med);
   var prop=Find();
   Need(prop!=null&&prop.model.name=="MercyWardCabinet.0"&&prop.moving.name=="MercyWardCabinetDoor.0"&&prop.wardStatus&&prop.wardLabelLeft&&prop.wardLabelRight,"original secured fixture, unique asset, moving door and markers");
   Color Emission(Prop p){var b=new MaterialPropertyBlock();p.wardStatus.GetPropertyBlock(b,p.wardStatusIndex);return b.GetColor("_EmissionColor");}
   yield return Shot("MercyWardCabinetUnpowered");
   var emission=Emission(prop);
   Debug.Log("Ward art state power="+ward.Power+" locked="+med.state.locked+" state="+prop.wardStatusState+" emission="+emission+" content="+(bool)prop.content+" visible="+prop.model.gameObject.activeInHierarchy+" hidden="+prop.presentationHidden+" revealed="+g.Revealed(ward,med.X,med.Z)+" level="+g.level+" stock="+med.state.stock);
   Need(!ward.Power&&med.state.locked&&prop.wardStatusState==0&&emission.maxColorComponent<.0001f&&prop.content==null&&prop.model.gameObject.activeInHierarchy&&!prop.presentationHidden,"unpowered locked visible, no phantom stock");
   Need(prop.model.GetComponentsInChildren<Collider>(true).Length==0&&prop.moving.GetComponentsInChildren<Collider>(true).Length==0&&med.Solid,"unchanged gameplay collision");
   var closed=prop.moving.rotation;
   At(panel);g.Act(panel,"Switch on");Need(ward.Power,"actual breaker restored");At(med);yield return null;prop=Find();
   Need(prop.wardStatusState==1&&Emission(prop).r>Emission(prop).g&&prop.content==null,"powered locked amber, finite stock still concealed");
   yield return Shot("MercyWardCabinetLocked");
   g.Act(med,"Release");Need(med.state.open&&!med.state.locked&&g.pharmacyOpened&&g.AlarmLive(g.AlarmAt(ward.id))&&med.state.stock==original,"actual powered release, original alarm and no debit");
   yield return new WaitForSecondsRealtime(.65f);prop=Find();
   Need(prop.wardStatusState==2&&Emission(prop).g>0&&Quaternion.Angle(closed,prop.moving.rotation)>45&&prop.content==null,"actual moving door and released lens, stock not yet inspected");
   yield return Shot("MercyWardCabinetReleased");
   g.Act(med,"Search");Need(g.searching==med,"actual timed search");
   float end=Time.realtimeSinceStartup+25;while(g.searching!=null&&Time.realtimeSinceStartup<end)yield return null;
   prop=Find();Need(med.state.searched&&med.state.stock==original&&prop.content&&prop.content.gameObject.activeInHierarchy,"actual searched finite supply appears");
   var offset=prop.model.InverseTransformPoint(prop.content.position);
   Need(Mathf.Abs(offset.x)<.1f&&Mathf.Abs(offset.y-.44f)<.06f&&Mathf.Abs(offset.z-.05f)<.08f,"searched medicine positioned inside real shelf");
   yield return Shot("MercyWardCabinetSearchMenu");
   Need(mode==ScreenMode.Loot&&lootSource==med,"actual loot UI opened for this cabinet");
   Show(ScreenMode.Play);Present();yield return null;
   yield return Shot("MercyWardCabinetSearched");
   int bag=g.bag.Count(Item.Kit);
   for(int n=0;n<original;n++){g.Act(med,"Take");yield return null;Need(med.state.stock==original-n-1,"actual one-stock debit "+n);}
   Present();yield return null;prop=Find();
   Debug.Log("Ward art empty stock="+med.state.stock+" bag="+g.bag.Count(Item.Kit)+" before="+bag+" content="+(bool)prop.content+" shown="+prop.shown+" mode="+mode);
   Need(g.bag.Count(Item.Kit)==bag+original&&med.state.stock==0&&prop.content==null,"empty cabinet hides stock after returning to play");
   yield return Shot("MercyWardCabinetEmpty");
   // Actual chunk retirement/re-entry, without changing player save files.
   var oldLens=prop.wardStatus;var oldSlot=prop.wardStatusIndex;
   g.level=0;g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);Present();yield return null;
   Need(!chunks.ContainsKey(Parcel.Mercy),"ward chunk retired");
   if(oldLens){var block=new MaterialPropertyBlock();oldLens.GetPropertyBlock(block,oldSlot);Need(block.isEmpty,"retired pooled lens property block cleared");}
   At(med);yield return null;prop=Find();
   Need(prop.wardStatusState==2&&prop.content==null&&med.state.stock==0&&prop.model.GetComponentsInChildren<TextMesh>(true).Count(t=>t.name=="Ward Rx identity")==2,"streamed state preserved, no duplicate labels or stock");
   g.minutes=1300;Present();yield return Shot("MercyWardCabinetNight");
   Debug.Log("Mercy ward art smoke PASS: actual entrances, cabinet lock/power/door, timed search, finite stock, pooled retirement and night rendering");
   inRun=false;RequestOrderlyExit();
  }
  IEnumerator MercyEntryArtSmoke()
  {
   Application.runInBackground=true;smoke=true;
   string output=Path.Combine(Application.temporaryCachePath,"FieldSmoke");Directory.CreateDirectory(output);Debug.Log("Field captures "+output);
   void Need(bool ok,string what){if(ok)return;Debug.LogError("Mercy entry art smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
   IEnumerator Shot(string n){yield return new WaitForSecondsRealtime(.25f);yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,n+".png"),tex.EncodeToPNG());Destroy(tex);Debug.Log("Field check "+n+" "+mode+" "+game.Drawn);}
   var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
   var ground=g.ByKey(Parcel.Mercy);var entry=ground.Find(Fixture.Door);var panel=ground.Find(Fixture.Panel);
   Enter(g);
   void Outside(){g.level=0;g.X=g.CameraX=entry.X;g.Z=g.CameraZ=entry.Z-2.1f;g.Refresh(true);g.Travel(0);g.Plant();g.noticeTime=0;zoom=6.1f;Present();}
   void Panel(){g.level=0;g.X=g.CameraX=panel.X+(panel.X>ground.x?-.85f:.85f);g.Z=g.CameraZ=panel.Z;g.Refresh(true);g.Travel(0);g.Plant();Present();}
   MercyEntryRig Rig()=>chunks[Parcel.Mercy].mercyEntry;
   Transform Sign(Chunk c)=>c.facade.Find(t=>t&&t.name=="Cross.0");
   Color Emission(MercyEntryRig rig){var b=new MaterialPropertyBlock();rig.diffuser.GetPropertyBlock(b,rig.index);return b.GetColor("_EmissionColor");}
   Outside();yield return null;
   var r=Rig();Need(r!=null&&r.canopy.name=="MercyEntryCanopy.0"&&r.diffuser&&r.light&&r.canopy.gameObject.activeInHierarchy,"actual dedicated main canopy, physical fixture and material binding");
   Need(r.canopy.GetComponentsInChildren<Collider>(true).Length==0&&entry.Solid&&chunks[Parcel.Mercy].facade.Count(t=>t&&t.name=="WALK-IN")==1,"original closed door collision preserved and exactly one actual sign");
   Need(r.active==false&&!r.light.enabled&&Emission(r).maxColorComponent<.0001f,"actual daylight no fake exterior glow");
   Need(r.apron&&r.apronMesh&&r.apronMesh.subMeshCount==3&&r.apron.GetComponentsInChildren<Collider>(true).Length==0&&
     r.apron.GetComponent<MeshRenderer>().sharedMaterials.Length==3,"actual distinct worn approach is one noncolliding three-material mesh");
   foreach(var v in r.apronMesh.vertices){var world=r.apron.TransformPoint(v);Need(County.StreetDistance(world.x,world.z)>=County.StreetHalfWidth-.001f&&world.y<.02f&&world.y>-.12f,"actual apron vertices outside street and on grade");}
   Need(chunks[Parcel.Mercy].facade.Count(t=>t&&t.name=="SERVICE WINDOW")==1,"one actual rear service window sign");
   var cross=Sign(chunks[Parcel.Mercy]);
   Need(cross&&cross.gameObject.activeInHierarchy&&!chunks[Parcel.Mercy].trim.Contains(cross)&&
        chunks[Parcel.Mercy].models.Count(t=>t==cross)==1&&cross.GetComponentsInChildren<Collider>(true).Length==0,
        "actual original exterior cross is visible once, facade scoped and noncolliding");
   yield return Shot("MercyEntryDay");
   var rear=ground.Find(Fixture.Window);g.X=g.CameraX=rear.X;g.Z=g.CameraZ=rear.Z+2.1f;
   g.Refresh(true);g.Travel(0);g.Plant();Present();yield return null;
   Need(r.apronMesh.vertices.Any(v=>{var vWorld=r.apron.TransformPoint(v);return vWorld.z>rear.Z+1.5f&&Mathf.Abs(vWorld.x-rear.X)<1.3f;}),
       "actual rear maintenance landing exists on authored window ground");
   var exteriorChunk=chunks[Parcel.Mercy];
   Color CoverTint((Transform mask,int room) cover){var block=new MaterialPropertyBlock();cover.mask.GetComponentInChildren<Renderer>(true).GetPropertyBlock(block);return block.GetColor("_BaseColor");}
   Need(exteriorChunk.mercyExteriorMaskStyle==true&&exteriorChunk.covers.All(c=>c.mask.gameObject.activeInHierarchy&&CoverTint(c).b>.15f)&&
      exteriorChunk.props.Where(p=>p.o.kind is not (Fixture.Door or Fixture.Window)).All(p=>p.presentationHidden),
      "exterior cutaway remains opaque, hidden fixtures remain hidden with restrained slate tint");
   float side=ground.x+ground.w+1.32f;
   Need(r.apronMesh.vertices.Any(v=>{var p=r.apron.TransformPoint(v);return Mathf.Abs(p.x-side)<.68f&&p.z>rear.Z+1.3f;})&&
       r.apronMesh.vertices.Any(v=>{var p=r.apron.TransformPoint(v);return Mathf.Abs(p.x-side)<.68f&&p.z<entry.Z-1.5f;}),
       "actual connected service path reaches rear landing and public sidewalk");
   yield return Shot("MercyEntryRearService");
   g.X=g.CameraX=side;g.Z=g.CameraZ=ground.z;g.Refresh(true);g.Travel(0);g.Plant();Present();yield return null;
   Need(g.inside==null&&g.level==0,"actual public flank remains exterior and walkable");
   yield return Shot("MercyEntryServiceFlank");
   Panel();yield return null;
   Need(chunks[Parcel.Mercy].mercyExteriorMaskStyle==false&&chunks[Parcel.Mercy].covers.All(c=>CoverTint(c).b<.01f),
      "interior restores original dark unseen room mask");
   Need(ground.Contains(g.X,g.Z)&&cross&&!cross.gameObject.activeInHierarchy,"interior cut hides outer facade cross");
   yield return Shot("MercyEntryInteriorCrossHidden");
   Outside();yield return null;
   Need(cross&&cross.gameObject.activeInHierarchy,"return outside restores original cross");
   // Controlled illumination scenario changes clock through test setup only.
   g.minutes=1300;Panel();if(ground.Power)g.Act(panel,"Switch off");Need(!ground.Power,"real ground floor breaker off");
   Outside();yield return null;r=Rig();Need(r.active==false&&!r.light.enabled&&Emission(r).maxColorComponent<.0001f,"actual night blackout dark lens and no light");
   yield return Shot("MercyEntryNightBlackout");
   Panel();g.Act(panel,"Switch on");Need(ground.Power,"real ground floor breaker restored");
   Outside();yield return null;r=Rig();Need(r.active==true&&r.light.enabled&&r.light.type==LightType.Spot&&Vector3.Dot(r.light.transform.forward,Vector3.down)>.95f&&Emission(r).g>.1f,"actual night powered lens and bounded entrance light");
   yield return Shot("MercyEntryNightPowered");
   var oldRenderer=r.diffuser;int oldSlot=r.index;var oldLight=r.light;var oldApron=r.apron;var oldApronMesh=r.apronMesh;
   g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);Present();yield return null;
   Need(!chunks.ContainsKey(Parcel.Mercy),"original main chunk retired");
   if(oldRenderer){var block=new MaterialPropertyBlock();oldRenderer.GetPropertyBlock(block,oldSlot);Need(block.isEmpty,"actual retired lens property block cleared");}
   Need(!oldLight&&!oldApron&&!oldApronMesh,"old exterior light and original apron mesh destroyed on retirement");
   Outside();yield return null;r=Rig();Need(r.active==true&&r.light.enabled&&chunks[Parcel.Mercy].facade.Count(t=>t&&t.name=="WALK-IN")==1&&
      r.apron&&r.apronMesh&&chunks[Parcel.Mercy].facade.Count(t=>t&&t.name=="SERVICE WINDOW")==1,"real restored circuit, apron and no duplicate sign after streaming");
   yield return Shot("MercyEntryApproachRestream");
   var returnedCross=Sign(chunks[Parcel.Mercy]);
   Need(returnedCross&&returnedCross.gameObject.activeInHierarchy&&chunks[Parcel.Mercy].facade.Count(t=>t&&t.name=="Cross.0")==1,"exterior cross restored exactly once after streamed return");
   var other=g.ByKey(MedicalCampusAppearance.WestClinic);g.X=g.CameraX=other.x;g.Z=g.CameraZ=other.z-other.d-2;g.Refresh(true);g.Travel(0);g.Plant();Present();yield return null;
   Need(chunks.TryGetValue(other.id,out var oc)&&oc.mercyEntry==null&&oc.facade.Exists(t=>t&&t.name.StartsWith("MedicalCanopy.")),"other real medical site retains original generic canopy");
   if(other.plan==Plan.Ward)
   {
    var otherCross=Sign(oc);
    Need(otherCross&&otherCross.gameObject.activeInHierarchy&&!oc.trim.Contains(otherCross),"other ward retains visible actual exterior sign");
    var interior=other.Find(Fixture.Door);Need(interior!=null,"other real door");
    g.X=g.CameraX=interior.X;g.Z=g.CameraZ=interior.Z+1.5f;g.Refresh(true);g.Travel(0);Present();yield return null;
    Need(other.Contains(g.X,g.Z)&&otherCross&&!otherCross.gameObject.activeInHierarchy,"other ward cut hides facade cross");
   }
   Debug.Log("Mercy entry art smoke PASS: actual main-only canopy, original door collision, daylight/night power, streamed cleanup and unchanged other site");
   inRun=false;RequestOrderlyExit();
  }
  IEnumerator MercyAdmissionsArtSmoke()
  {
   Application.runInBackground=true;smoke=true;
   string output=Path.Combine(Application.temporaryCachePath,"FieldSmoke");Directory.CreateDirectory(output);Debug.Log("Field captures "+output);
   void Need(bool ok,string what){if(ok)return;Debug.LogError("Mercy admissions art smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
   IEnumerator Shot(string n){yield return new WaitForSecondsRealtime(.25f);yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,n+".png"),tex.EncodeToPNG());Destroy(tex);Debug.Log("Field check "+n+" "+mode+" "+game.Drawn);}
   var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
   var hospital=g.ByKey(Parcel.Mercy);var note=hospital.Find(Fixture.Note);
   InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
   var kb=InputSystem.AddDevice<Keyboard>();smokeKeyboard=kb;
   InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;
   void State(params Key[] a){kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(a));}
   IEnumerator Tap(Key k){State();yield return null;State(k);yield return null;State();yield return null;}
   Enter(g);
   void At(Fitting f){g.level=f.house.Level;g.X=g.CameraX=f.X+(f.X>f.house.x?-.82f:.82f);g.Z=g.CameraZ=f.Z;g.Plant();g.Refresh(true);g.Travel(0);zoom=5.1f;Present();}
   At(note);yield return null;
   Prop Find()=>chunks[Parcel.Mercy].props.Find(p=>p.o==note);
   var prop=Find();Need(prop!=null&&prop.model.name=="MercyAdmissionsLedger.0"&&prop.model.gameObject.activeInHierarchy&&note.id==Parcel.Mercy*100+5,"original actual note and clipped wall document visible");
   Need(Vector3.Dot(prop.model.forward,Vector3.right)>.99f&&Vector3.Dot(prop.model.up,Vector3.up)>.99f&&prop.model.localScale==Vector3.one&&prop.model.GetComponentsInChildren<Collider>(true).Length==0,"actual upright interior-facing document, no artificial collider");
   Need(!g.LastShiftDiscovered&&!g.staffPass&&!ObjectiveInbox.Build(g).Any(x=>x.Kind==ObjectiveInboxKind.LastShift),"no premature objective or discovery before interaction");
   Need(choices.Contains(note)&&note.Actions(g).First()==Expedition.LastShiftRead&&note.Title=="Admissions ledger","normal local context defaults to reading real ledger");
   for(int i=0;i<choices.Count+1&&focus!=note;i++)yield return Tap(Key.Q);
   Need(focus==note,"actual local admissions note focused");
   yield return Shot("MercyAdmissionsUndiscovered");
   // Controlled local placement only; actual virtual E must discover the
   // real ledger and present the two genuine, unselected options.
   yield return Tap(Key.E);
   Need(g.LastShiftDiscovered&&g.staffPass&&g.LastShiftActive&&g.lastShiftPlan==0&&context&&focus==note&&ObjectiveInbox.Build(g).Any(x=>x.Kind==ObjectiveInboxKind.LastShift),"actual E reads local ledger and presents response choices without choosing");
   Need(note.Actions(g).Contains(Expedition.LastShiftEvacuate)&&note.Actions(g).Contains(Expedition.LastShiftWard),"both actual existing responses available");
   bool old=prefs.vi;prefs.vi=false;yield return Shot("MercyAdmissionsResponseEN");
   prefs.vi=true;yield return Shot("MercyAdmissionsResponseVI");prefs.vi=old;
   yield return Tap(Key.Escape);Need(!context&&mode==ScreenMode.Play,"actual close leaves choice undecided");
   Present();yield return Shot("MercyAdmissionsDiscovered");
   float startZ=g.Z;float aisle=hospital.x;
   State(Key.D,Key.S,Key.C);float walkUntil=Time.realtimeSinceStartup+18;
   while(g.X<aisle-.25f&&Time.realtimeSinceStartup<walkUntil)yield return null;
   State();yield return null;
   Need(g.X>=aisle-.35f&&Mathf.Abs(g.Z-startZ)<.25f&&hospital.Contains(g.X,g.Z),"actual keyboard departure from formerly trapped note corner to aisle");
   yield return Shot("MercyAdmissionsClearAisle");
   State(Key.A,Key.W,Key.C);walkUntil=Time.realtimeSinceStartup+18;
   while(g.X>note.X+.95f&&Time.realtimeSinceStartup<walkUntil)yield return null;
   State();yield return null;
   Need(g.X<=note.X+1.05f&&choices.Contains(note),"actual keyboard return to same readable ledger");

   g.minutes=1300;Present();yield return Shot("MercyAdmissionsNight");
   var other=g.ByKey(Parcel.Police).Find(Fixture.Note);At(other);yield return null;
   var otherProp=chunks[Parcel.Police].props.Find(p=>p.o==other);
   Need(otherProp!=null&&otherProp.model.name.StartsWith("Journal.")&&otherProp.model.localScale==Vector3.one*1.85f,"other original note keeps ordinary presentation");
   g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);Present();yield return null;
   Need(!chunks.ContainsKey(Parcel.Mercy),"actual chunk retirement");
   At(note);yield return null;prop=Find();
   Need(prop!=null&&prop.model.name=="MercyAdmissionsLedger.0"&&g.LastShiftDiscovered&&g.staffPass&&chunks[Parcel.Mercy].props.Count(p=>p.o==note)==1,"real discovery persists and one original document after streaming");
   Debug.Log("Mercy admissions art smoke PASS: exact original note, natural local discovery, unchanged other journal, day/night and streamed persistent history");
   inRun=false;RequestOrderlyExit();
  }
  IEnumerator MercyTriageDoorSmoke()
  {
   Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;smoke=true;
   string output=Path.Combine(Application.temporaryCachePath,"FieldSmoke");Directory.CreateDirectory(output);Debug.Log("Field captures "+output);
   var kb=InputSystem.AddDevice<Keyboard>();smokeKeyboard=kb;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;
   void Need(bool ok,string what){if(ok)return;Debug.LogError("Mercy triage door smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
   void State(params Key[] a){kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(a));}
   IEnumerator Tap(Key k){State();yield return null;State(k);yield return null;State();yield return null;}
   IEnumerator Shot(string n){yield return new WaitForSecondsRealtime(.25f);yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,n+".png"),tex.EncodeToPNG());Destroy(tex);Debug.Log("Field check "+n+" "+mode+" "+game.Drawn);}
   var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
   var h=g.ByKey(Parcel.Mercy);var door=h.items.Single(x=>x.id==Parcel.MercyTriageDoor);
   Enter(g);
   void At(float z){g.level=0;g.X=g.CameraX=door.X;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);zoom=5.5f;Present();}
   At(door.Z-1.25f);yield return null;
   var prop=chunks[h.id].props.Find(p=>p.o==door);
   Need(door.state.open&&!door.Solid&&prop!=null&&prop.model.name.StartsWith("MedicalDoor.")&&g.Clear(door.X,door.Z-1.25f,door.X,door.Z+1.25f,movement:true),"original divider gap remains open by default, actual fitted frame");
   yield return Shot("MercyTriageDoorOpen");
   for(int i=0;i<choices.Count+1&&focus!=door;i++)yield return Tap(Key.Q);
   Need(focus==door,"actual divider door context");
   yield return Tap(Key.E);Need(door.Solid&&!door.state.open&&!g.Clear(door.X,door.Z-1.25f,door.X,door.Z+1.25f,movement:true),"ordinary E actually blocks existing corridor");
   yield return Shot("MercyTriageDoorClosed");
   // Isolated controlled pressure fixture: actual AI and door damage run,
   // not an invented natural continuous encounter or direct condition write.
   At(door.Z+1.3f);
   var pursuer=new Infected(15976,door.X,door.Z-1.15f){intent=Intent.Hunt,tx=g.X,tz=g.Z,memory=10};
   g.enemies.Add(pursuer);g.Refresh(true);Present();
   int before=door.state.condition;float end=Time.realtimeSinceStartup+14;
   while(door.state.condition==before&&g.health>0&&Time.realtimeSinceStartup<end)yield return null;
   Need(door.state.condition<before&&door.Solid&&pursuer.z<door.Z,"real infected attack damages closed divider from other side");
   yield return Shot("MercyTriageDoorSiege");
   // Exact closed state is saved/reloaded separately; do not write user saves.
   string file=Path.Combine(output,"triage-door-disposable.json");
   try{
    var older=new Expedition();Need(SaveSlots.Write(file,older),"untouched open-default disposable save");
    var original=SaveSlots.Read(file);
    Need(original!=null&&original.mercyTriageDoorVersion==0&&original.ByKey(h.id).items.Single(x=>x.id==Parcel.MercyTriageDoor).state.open,"untouched/legacy shape keeps freely open corridor");
    Need(SaveSlots.Write(file,g),"disposable closed door save");var copy=SaveSlots.Read(file);
    Need(copy!=null&&copy.ByKey(h.id).items.Single(x=>x.id==Parcel.MercyTriageDoor).Solid&&copy.ByKey(h.id).items.Single(x=>x.id==Parcel.MercyTriageDoor).state.condition==door.state.condition&&!copy.changes.Any(x=>x.id==Parcel.MercyTriageDoor),"actual damaged closed state persists in optional field, old changes list remains compatible");
   }finally{if(File.Exists(file))File.Delete(file);}
   // Independent safe geometry control reopens the door, and the original
   // actual keyboard crossing uses its preexisting passage.
   g.enemies.Clear();At(door.Z+1.25f);yield return null;
   // Emily is actually in conversational range from this side; explicitly
   // choose the nearby door context so E does not start an NPC conversation.
   Need(g.TalkNear()?.id==2,"real Emily nearby from rear side of divider");
   Need(prop.model.position.y>-.10f,"closed divider remains visibly above the floor from rear side");
   if(!context)yield return Tap(Key.Q);
   for(int i=0;i<choices.Count+1&&focus!=door;i++)yield return Tap(Key.Q);
   Need(context&&focus==door,"actual reopening context even beside Emily");
   yield return Shot("MercyTriageDoorRearContext");
   yield return Tap(Key.E);Need(door.state.open&&!door.Solid,"actual ordinary opening restores passage");
   State(Key.A,Key.S);float deadline=Time.realtimeSinceStartup+13;
   while(g.Z>=door.Z-.45f&&Time.realtimeSinceStartup<deadline)yield return null;
   State();yield return null;Need(g.Z<door.Z-.45f,"actual keyboard fully crosses reopened divider");
   yield return Shot("MercyTriageDoorReopened");
   Debug.Log("Mercy triage door smoke PASS: original open geometry, actual E closure and sight/movement, real infected siege, saved damage and original keyboard crossing");
   inRun=false;RequestOrderlyExit();
  }
  IEnumerator MercyReserveSmoke()
  {
   Application.runInBackground=true;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;smoke=true;
   string output=Path.Combine(Application.temporaryCachePath,"FieldSmoke");Directory.CreateDirectory(output);Debug.Log("Field captures "+output);
   var kb=InputSystem.AddDevice<Keyboard>();smokeKeyboard=kb;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;yield return null;
   void Need(bool ok,string what){if(ok)return;Debug.LogError("Mercy reserve smoke failed: "+what);inRun=false;RequestOrderlyExit(1);throw new System.InvalidOperationException(what);}
   IEnumerator Shot(string n){yield return new WaitForSecondsRealtime(.15f);yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,n+".png"),tex.EncodeToPNG());Destroy(tex);Debug.Log("Field check "+n+" "+mode+" "+game.Drawn);}
   // Fixture setup derives from original paid outcomes and an actual infected
   // strike at the primary shelter, plus real sustained-injury appeal timing.
   var g=MercyLastShiftChecks.ReserveAppeal(false);var patient=g.MedicalPatient;int stock=g.locker.Count(Item.Kit);
   Enter(g);g.TrackMedicalAppeal();kb.MakeCurrent();InputSystem.QueueStateEvent(kb,new KeyboardState(Key.J));yield return null;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return null;
   Need(mode==ScreenMode.Journal,"real keyboard opens journal");chroniclePage=true;personalPage=false;chronicleChoice=9;
   bool old=prefs.vi;prefs.vi=false;yield return Shot("MercyReserveRemoteEN");
   Need(g.UseLastShiftReserve()=="Return to the settlement to use its reserve"&&g.locker.Count(Item.Kit)==stock,"remote no debit");
   Show(ScreenMode.Play);g.X=g.CameraX=patient.x+.8f;g.Z=g.CameraZ=patient.z;g.level=0;g.selectedCamp=0;g.Refresh(true);g.Travel(0);g.Progress();Present();
   yield return Shot("MercyReservePatient");
   Show(ScreenMode.Journal);chroniclePage=true;personalPage=false;chronicleChoice=9;prefs.vi=true;
   yield return Shot("MercyReserveBeforeVI");
   Need(g.LastShiftReserveAvailable,"genuine contextual action in the rendered notebook");
   // Select the same model action as the visible IMGUI button. This is a
   // test-owned selection, not a claim of a physical mouse click.
   float hp=patient.hp;int pack=g.bag.Count(Item.Kit);
   Need(g.UseLastShiftReserve()=="Last Shift reserve used"&&patient.hp>hp&&g.locker.Count(Item.Kit)==stock-1&&g.bag.Count(Item.Kit)==pack&&g.LastShiftReserveUsed,"actual paid treatment and historical consequence");
   yield return Shot("MercyReserveAfterVI");
   chronicleChoice=g.LastShiftRow;yield return Shot("MercyReserveHistoryVI");prefs.vi=false;yield return Shot("MercyReserveHistoryEN");prefs.vi=old;
   string path=Path.Combine(output,"mercy-reserve-disposable.json");
   try {
    Need(SaveSlots.Write(path,g),"actual disposable save");var copy=SaveSlots.Read(path);
    Need(copy!=null&&copy.LastShiftReserveUsed&&copy.lastShiftReservePatient==patient.id&&!copy.LastShiftReserveAvailable&&copy.locker.Count(Item.Kit)==stock-1,"actual history and debit persists");
    Need(copy.UseLastShiftReserve()=="Last Shift reserve unavailable"&&copy.locker.Count(Item.Kit)==stock-1,"no replay after reload");
   }finally{if(File.Exists(path))File.Delete(path);}
   var ward=MercyLastShiftChecks.ReserveCare(true);
   Need(ward.LastShiftReserveUsed&&ward.lastShiftBase==Parcel.Mercy,"secondary store and same historical outcome");
   MercyLastShiftChecks.ReserveRetained();
   Debug.Log("Mercy reserve smoke PASS: actual infected injury and threshold, contextual bilingual notebook and one real store debit, no remote or repeat use, restored historical consequence and outpost/retain checks");
   inRun=false;RequestOrderlyExit();
  }
 }
}
#endif
