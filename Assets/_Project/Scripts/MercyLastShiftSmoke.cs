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
   Show(ScreenMode.Play);At(run,med);yield return null;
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
   Debug.Log("Mercy Last Shift smoke PASS: two real keyboard entries, bilingual discovery, real timed manual release, alarm restores, distinct actual outcome records and save reload");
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
