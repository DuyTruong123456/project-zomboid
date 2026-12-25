using System;
using System.Linq;
namespace Greywood
{
 public static class MercyLastShiftChecks
 {
  static void Need(bool b,string why){if(!b)throw new Exception("Last shift: "+why);}
  static Expedition New()=>new Expedition{minutes=740,scares=false,silence=999};
  static void At(Expedition g,float x,float z,int floor=0){g.level=floor;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
  static void Use(Expedition g,Fitting f,string action){At(g,f.X+(f.X>f.house.x?-.7f:.7f),f.Z,f.house.Level);g.Act(f,action);}
  static Expedition Discover(int plan){
    var g=New();g.enemies.Clear();
    var note=g.ByKey(Parcel.Mercy).Find(Fixture.Note);var med=g.ByKey(Parcel.WardFloor).Find(Fixture.Medicine);
    Need(!g.LastShiftActive&&!med.Actions(g).Contains(Expedition.LastShiftManual),"hidden objective and old secured action unchanged");
    Need(note.Title=="Admissions ledger"&&System.Linq.Enumerable.First(note.Actions(g))==Expedition.LastShiftRead,"actual authored note is direct local discovery");
    var other=g.ByKey(Parcel.Police).Find(Fixture.Note);
    Need(other.Title==Parcel.DispatchLog&&!other.Actions(g).Contains(Expedition.LastShiftRead),"original authored police dispatch note keeps identity");
    var home=g.shelter.Find(Fixture.Note);
    Need(home.Title=="Handwritten note"&&!home.Actions(g).Contains(Expedition.LastShiftRead),"ordinary shelter note keeps original identity");
    g.Act(note,Expedition.LastShiftRead);Need(!g.LastShiftDiscovered,"no remote discovery");
    At(g,note.X-.85f,note.Z,note.house.Level);g.Act(note,Expedition.LastShiftRead);
    Need(g.Range(note.X,note.Z)<2&&!note.house.Contains(g.X,g.Z)&&!g.LastShiftDiscovered&&!g.staffPass,"no reading through exterior wall despite nearby coordinates");
    Use(g,note,Expedition.LastShiftRead);Need(g.staffPass&&g.LastShiftDiscovered&&g.LastShiftActive,"actual original local admissions note discovers event");
    Use(g,note,plan==1?Expedition.LastShiftEvacuate:Expedition.LastShiftWard);Need(g.lastShiftPlan==plan,"actual local choice");
    Need(g.TrackLastShift()&&ObjectiveInbox.Build(g).Any(q=>q.Kind==ObjectiveInboxKind.LastShift&&q.Tracked&&q.Selection==g.LastShiftRow),"separate journal objective tracking");
    return g;
  }
  public static void TriageDivider()
  {
    var g=New();g.enemies.Clear();var h=g.ByKey(Parcel.Mercy);var d=h.items.Single(x=>x.id==Parcel.MercyTriageDoor);
    Need(d.kind==Fixture.InnerDoor&&d.state.open&&!d.Solid&&d.id==4996,"legacy/default existing divider stays freely traversable");
    At(g,d.X,d.Z-1.20f);Need(g.Clear(d.X,d.Z-1.20f,d.X,d.Z+1.20f,movement:true),"open divider physical route");
    g.Act(d,"Close");Need(d.Solid&&!g.Clear(d.X,d.Z-1.20f,d.X,d.Z+1.20f,movement:true),"real ordinary closure blocks existing opening");
    Need(!h.Sight(d.X,d.Z-1.20f,d.X,d.Z+1.20f),"actual divider interrupts line of sight");
    Need(g.mercyTriageDoorVersion==1&&g.mercyTriageDoorState==d.state&&!g.changes.Exists(x=>x.id==d.id),"new field preserves old changes list for rollback");
    g.Act(d,"Open");Need(d.state.open&&!d.Solid&&g.Clear(d.X,d.Z-1.20f,d.X,d.Z+1.20f,movement:true),"ordinary reopening preserves original route");
    Need(g.ByKey(Parcel.WardFloor).Find(Fixture.InnerDoor).id!=d.id,"original upper ward door unchanged");
  }
  public static void AdmissionsCirculation()
  {
    var g=New();g.enemies.Clear();var h=g.ByKey(Parcel.Mercy);var note=h.Find(Fixture.Note);
    var cupboard=h.Find(Fixture.Cupboard);int stock=cupboard.state.stock;
    float x=note.X+.64f,z=note.Z-.15f;
    At(g,x,z);
    Need(g.Clear(x,z,h.x,z,movement:true,padding:.29f),"full body-width circulation from actual ledger stance to entrance aisle");
    Need(note.id==4905&&cupboard.state.stock==stock&&g.lastShiftPlan==0,"original note and fixed stock retained");
    g.Act(note,Expedition.LastShiftRead);Need(g.LastShiftDiscovered&&g.staffPass,"actual local read from untrapped stance");
    for(int i=0;i<110&&g.X<h.x-.20f;i++)g.Step(1,-1,false,true,false,.05f);
    Need(g.X>h.x-.25f&&Math.Abs(g.Z-z)<.20f&&g.level==0,"actual physical crouch walk leaves west desk");
    for(int i=0;i<110&&g.X>x+.20f;i++)g.Step(-1,1,false,true,false,.05f);
    Need(g.X<x+.35f&&Math.Abs(g.Z-z)<.20f&&g.lastShiftPlan==0&&cupboard.state.stock==stock,"actual return to real note without altered stock");
    // Explicit isolated old-save-overlap setup; only restore may move the
    // affected player, never a live expedition or unrelated floor.
    At(g,cupboard.X,cupboard.Z);float a=g.X,b=g.Z,energy=g.Energy,time=g.minutes,hp=g.health;
    Need(g.RecoverMercyAdmissionsClearance()&&!cupboard.Bounds.Overlaps(g.X,g.Z)&&Expedition.Distance(a,b,g.X,g.Z)<=2.01f,"legacy overlap moves minimally inside admissions");
    Need(g.Energy==energy&&g.minutes==time&&g.health==hp&&cupboard.state.stock==stock&&h.Contains(g.X,g.Z),"legacy recovery preserves gameplay and stock");
  }
  public static void AdmissionsCabinetStockCycle()
  {
    var g=New();g.enemies.Clear();var h=g.ByKey(Parcel.Mercy);var f=h.Find(Fixture.Cupboard);
    Need(MedicalCampusAppearance.AdmissionsSuppliesCabinet(f)&&f.id==4917&&f.loot==Item.Bandage&&f.state.stock==2,"same actual stocked cabinet");
    At(g,f.X+1.1f,f.Z);Need(h.Contains(g.X,g.Z)&&!f.Bounds.Overlaps(g.X,g.Z),"local room-side cabinet stance");
    int stock=g.bag.Count(Item.Bandage);g.Act(f,"Open");Need(f.state.open,"ordinary open");
    g.Act(f,"Search");Need(g.searching==f,"ordinary local search starts");
    for(int i=0;i<400&&g.searching!=null;i++)g.Step(0,0,false,false,false,.05f);
    Need(f.state.searched&&f.state.stock==2,"search does not create or take stock");
    g.Act(f,"Take");Need(f.state.stock==1&&g.bag.Count(Item.Bandage)==stock+1,"one real finite cabinet bandage");
    g.Act(f,"Close");Need(!f.state.open&&f.Solid&&f.state.stock==1,"original closed stock and collision");
  }
  public static void HeldWardChoiceSuggestion()
  {
    var g=Discover(1);g.camp.claimed=true;var h=g.ByKey(Parcel.Mercy);
    At(g,h.x,h.z);Need(g.Establish().Contains("claimed"),"claimed local ward");
    var p=g.camp.people[2];At(g,p.x,p.z-.65f);g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","paid aid");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&!g.HeldMercyWardBedAvailable(p),"not suggested while following");
    Need(g.Recruit(p,"Scout ahead").StartsWith("Emily will wait")&&!g.HeldMercyWardBedAvailable(p),"open divider means no suggestion");
    var d=h.items.Find(f=>f.id==Parcel.MercyTriageDoor);
    At(g,d.X,d.Z+1.05f);g.Act(d,"Close");Need(d.Solid,"ordinary local divider closure");
    At(g,p.x,p.z-.65f);Need(g.HeldMercyWardBedAvailable(p)&&p.homeId==0&&g.BedsUsed(g.camp,true)==1&&g.BedsUsed(g.Base(h.id),true)==0,"local available choice is advisory only");
    At(g,80,80);Need(!g.HeldMercyWardBedAvailable(p),"remote suggestion refused");
    At(g,p.x,p.z-.65f);var a=g.camp.people[0];var b=g.camp.people[1];a.joined=b.joined=true;a.homeId=b.homeId=h.id;
    Need(!g.HeldMercyWardBedAvailable(p),"no suggestion for full ward");a.joined=b.joined=false;
    Need(g.ChangeHeldMercyDestination(p,h.id)=="New shelter reserved; Emily is still waiting"&&!g.HeldMercyWardBedAvailable(p)&&p.EscortScouting&&g.BedsUsed(g.Base(h.id),true)==1,"only explicit reserve changes bed, no intake or false rescue");
  }
  public static void LocalAdmissions()
  {
    var g=Discover(2);g.camp.claimed=true;var h=g.ByKey(Parcel.Mercy);var door=h.Find(Fixture.Door);
    At(g,h.x,h.z);Need(g.Establish().Contains("claimed"),"ordinary claimed Mercy before intake");
    var b=g.Base(Parcel.Mercy);var p=g.camp.people[2];At(g,p.x,p.z-.65f);
    int stock=g.bag.Count(Item.Bandage);g.Recruit(p,"Talk");
    Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Bandage)==stock-1,"finite local aid");
    Need(g.RecruitTo(p,b.id)=="Escort to Mercy admissions"&&g.BedsUsed(b,true)==1&&g.MercyLocalAdmissions(p),"real local intake route and reserved bed");
    Need(g.MercyAdmissionsPosition(out float ax,out float az)&&h.Contains(ax,az)&&ResidentialIdentity.Free(h,ax,az),"authored admissions aisle reachable");
    Need(g.LastShiftObjective=="Escort Emily to Mercy admissions"&&g.LastShiftDestination(out float x,out float z)&&Math.Abs(x-ax)<.001f&&Math.Abs(z-az)<.001f,"visible local intake marker, no outside gate");
    // Actual ordinary movement from the rear ward, via centre aisle, never
    // place the player or resident at admissions for successful arrival.
    void Walk(float tx,float tz){
      for(int i=0;i<350&&g.Range(tx,tz)>.22f;i++){
        float dx=tx-g.X,dz=tz-g.Z,d=(float)Math.Sqrt(dx*dx+dz*dz);
        g.Step((dx+dz)/d*.707107f,(dz-dx)/d*.707107f,false,true,false,.05f);
        Need(h.Contains(g.X,g.Z)&&h.Contains(p.x,p.z),"real inside route");
      }
      Need(g.Range(tx,tz)<.6f,"physical aisle segment reached");
    }
    Walk(h.x,g.Z);Walk(h.x,az);Walk(ax,az);
    for(int i=0;i<140&&!p.joined;i++)g.Step(0,0,false,false,false,.05f);
    Need(p.joined&&!p.escort&&p.homeId==b.id&&g.BedsUsed(b,true)==1&&p.hp>0,"physical inside arrival without exterior gate");
    Need(g.bag.Count(Item.Bandage)==stock-1&&!g.LastShiftCanFile&&g.lastShiftOutcome==0,"no extra reward or service completion");
    // Isolated adversarial test fixtures: same coordinates, never let an
    // opened entrance, threat or explicit hold claim the bed remotely.
    var q=Discover(2);q.camp.claimed=true;var h2=q.ByKey(Parcel.Mercy);At(q,h2.x,h2.z);q.Establish();
    var p2=q.camp.people[2];At(q,p2.x,p2.z-.65f);q.Recruit(p2,"Talk");q.Recruit(p2,"Help");q.RecruitTo(p2,Parcel.Mercy);
    var d2=h2.Find(Fixture.Door);d2.state.open=true;q.Refresh(true);
    q.MercyAdmissionsPosition(out float px,out float pz);p2.x=px+.55f;p2.z=pz;At(q,px,pz);
    Need(q.LastShiftDestination(out x,out z)&&x==d2.X&&z==d2.Z,"open entrance guides to actual closure");
    q.Step(0,0,false,false,false,.05f);Need(!p2.joined&&q.BedsUsed(q.Base(Parcel.Mercy),true)==1,"open entrance blocks intake");
    d2.state.open=false;q.Refresh(true);
    q.enemies.Add(new Infected(998,h2.x,h2.z){level=0});
    q.Step(0,0,false,false,false,.05f);Need(!p2.joined,"real inside infected blocks intake");
    q.enemies.Clear();p2.x=px+.55f;p2.z=pz;At(q,px,pz);
    Need(q.Recruit(p2,"Scout ahead").StartsWith("Emily will wait"),"real explicit hold");
    q.Step(0,0,false,false,false,.05f);Need(!p2.joined&&p2.EscortScouting,"hold cannot settle automatically");
    At(q,px,pz,Parcel.WardFloor);q.Step(0,0,false,false,false,.05f);Need(!p2.joined,"no arrival across floors");
    At(q,px,pz);Need(q.RecruitTo(p2,Parcel.Mercy)=="Escort to Mercy admissions","local resume");
    q.Step(0,0,false,false,false,.05f);Need(p2.joined&&q.BedsUsed(q.Base(Parcel.Mercy),true)==1,"only real safe local resumed arrival");
  }
  public static void RearWardIntake()
  {
    var g=Discover(2);var h=g.ByKey(Parcel.Mercy);g.camp.claimed=true;
    At(g,h.x,h.z);Need(g.Establish().Contains("claimed"),"ordinary claim before rear intake");
    var home=g.Base(Parcel.Mercy);var p=g.camp.people[2];var divider=h.items.Single(o=>o.id==Parcel.MercyTriageDoor);
    var entrance=h.Find(Fixture.Door);
    At(g,p.x,p.z-.65f);int stock=g.bag.Count(Item.Bandage);
    g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel"&&stock-g.bag.Count(Item.Bandage)==1,"paid ordinary rear aid");
    Need(g.RecruitTo(p,h.id)=="Escort to Mercy admissions","actual shelter reservation before choice");
    Need(g.Recruit(p,"Rear ward check-in")=="Close the triage divider for rear intake"&&!p.joined,"open divider does not allow alternate");
    // Ordinary local door interaction; test fixture places player nearby
    // and returns to the original physical treatment bay.
    At(g,divider.X,divider.Z+.65f);g.Act(divider,"Close");Need(divider.Solid,"actual local rear divider closure");
    At(g,p.x,p.z-.65f);
    entrance.state.open=true;g.Refresh(true);
    Need(g.Recruit(p,"Rear ward check-in")=="Secure the hospital entrance"&&!p.joined,"front cannot be left open");
    entrance.state.open=false;g.Refresh(true);
    g.enemies.Add(new Infected(997,h.x,h.z+1.5f){level=0});
    Need(g.Recruit(p,"Rear ward check-in")=="Check-in paused: danger nearby"&&!p.joined,"inside threat preserves genuine safety gate");
    g.enemies.Clear();At(g,p.x,p.z-.65f);
    Need(g.Recruit(p,"Scout ahead").StartsWith("Emily will wait"),"explicit pause retains reservation");
    Need(g.MercyRearHoldScoutAdvice(p)&&g.LastShiftInstruction==Expedition.MercyRearScoutAdvice,
      "held local patient remains protected by real partition; scout alternate exit alone, not instant clearance");
    Need(g.Recruit(p,"Rear ward check-in")=="Resume the local escort first"&&!p.joined,"cannot settle while on hold");
    // Optional real local observation, separate from the clinic guard and
    // original held actor marker. Explicit selection only, no safety flag.
    Need(g.MercyInspectionAvailable&&g.LastShiftObjective=="Return to Emily after scouting"&&
      g.LastShiftDestination(out float ex,out float ez)&&ex==p.x&&ez==p.z,"ordinary hold target before optional scout selection");
    float sx=0,sz=0;
    Need(g.CycleMercyInspection()&&g.MercyInspectionName=="Admissions aisle"&&g.LastShiftTrackedObjective=="Scout • Admissions aisle"&&
      g.MercyAdmissionsPosition(out float ax,out float az)&&g.LastShiftDestination(out sx,out sz)&&sx==ax&&sz==az,"optional known admissions target");
    Need(!g.MercyInspectionCanRecord&&g.RecordMercyInspection()=="Observe this location on foot when safe","remote observation cannot record");
    Need(g.CycleMercyInspection()&&g.MercyInspectionName=="Rear treatment bay"&&g.LastShiftDestination(out sx,out sz)&&
      Math.Abs(sx-(h.x-1.3f))<.001f&&Math.Abs(sz-(h.z+2.58f))<.001f,"actual known rear bay");
    At(g,sx,sz,Parcel.WardFloor);Need(!g.MercyInspectionCanRecord,"same coordinates on other floor cannot record");
    At(g,sx,sz);Need(g.MercyInspectionCanRecord&&g.RecordMercyInspection()=="Observation recorded; return to the mission"&&
      g.entries.Any(line=>line.EndsWith("Mercy scout observation • Rear treatment bay • Observation only, not clearance")),"actual local timestamped observation");
    Need(!g.MercyInspectionActive&&g.LastShiftObjective=="Return to Emily after scouting"&&p.EscortScouting&&
      g.BedsUsed(home,true)==1&&g.bag.Count(Item.Bandage)==stock-1&&!g.mercyClinicInstalled&&!g.LastShiftCanFile,"observation returns to ordinary objective without clearance, resource, or reward");
    // Cycle other real authored places; crossing floors still goes via
    // ordinary stairs. Cancel returns to the held patient rather than a pin.
    Need(g.CycleMercyInspection()&&g.CycleMercyInspection()&&g.CycleMercyInspection()&&g.MercyInspectionName=="Front courtyard"&&
      g.LastShiftDestination(out sx,out sz)&&Math.Abs(sx-entrance.X)<.001f&&Math.Abs(sz-(entrance.Z-1.45f))<.001f,"actual front exterior point "+g.MercyInspectionName+" actual "+sx+","+sz+" target "+entrance.X+","+(entrance.Z-1.45f));
    var window=h.Find(Fixture.Window);
    Need(g.CycleMercyInspection()&&g.MercyInspectionName=="Rear service yard"&&g.LastShiftDestination(out sx,out sz)&&Math.Abs(sx-window.X)<.001f&&Math.Abs(sz-(window.Z+1.45f))<.001f,"actual rear exterior point "+g.MercyInspectionName+" actual "+sx+","+sz);
    var stairs=h.Find(Fixture.Stairs);
    Need(g.CycleMercyInspection()&&g.MercyInspectionName=="Upper ICU corridor"&&g.LastShiftDestination(out sx,out sz)&&sx==stairs.X&&sz==stairs.Z,"upper observation goes by actual stairs from ground");
    Need(g.TrackLastShift()&&!g.MercyInspectionActive&&g.LastShiftDestination(out sx,out sz)&&sx==p.x&&sz==p.z,"explicit return to mission");
    At(g,p.x,p.z-.65f);
    Need(g.RecruitTo(p,h.id)=="Escort to Mercy admissions","local resume");
    // Exact controlled local geometry: the closed divider is behind them,
    // Emily is near the treatment bay but the player is still several
    // steps away. The ordinary rear guard refuses check-in, yet navigation
    // must point at the real bay, not send them across a closed divider.
    float playerX=g.X,playerZ=g.Z;
    At(g,h.x+2.0f,h.z+2.58f);
    Need(g.MercyRearIntakeApproach(p)&&!g.MercyRearIntakeReady(p)&&g.LastShiftObjective=="Approach the rear treatment bay together"&&
      g.LastShiftDestination(out float approachX,out float approachZ)&&Math.Abs(approachX-(h.x-1.3f))<.001f&&Math.Abs(approachZ-(h.z+2.58f))<.001f,"local approach marker without early arrival");
    Need(!p.joined&&g.BedsUsed(home,true)==1&&g.bag.Count(Item.Bandage)==stock-1,"advisory preserves bed and paid aid");
    At(g,playerX,playerZ);
    // Exterior threat near the front, but not near either actor in
    // the rear treatment bay. Local check-in is not whole-clinic security.
    g.enemies.Add(new Infected(996,h.x-h.w-.45f,h.z-h.d+.55f){level=0});
    Need(g.MercyRearIntakeBlocker(p)=="","safe rear choice without approaching front danger");
    Need(g.LastShiftObjective=="Check Emily in at the rear ward"&&g.LastShiftDestination(out float bx,out float bz)&&
      Math.Abs(bx-(h.x-1.3f))<.001f&&Math.Abs(bz-(h.z+2.58f))<.001f&&g.LastShiftInstruction.Contains("resident panel"),"ready rear marker and actual panel guidance, not the front desk");
    g.enemies.Add(new Infected(998,h.x,h.z+1.5f){level=0});
    Need(!g.MercyRearIntakeReady(p)&&g.LastShiftObjective=="Escort Emily to Mercy admissions","new threat revokes ready rear guidance without weakening local guard");
    g.enemies.RemoveAll(e=>e.id==998);
    p.activity="Escorting to "+home.Name;
    Need(g.Recruit(p,"Rear ward check-in")=="Emily checked in at the rear ward"&&p.joined&&!p.escort&&p.activity==null&&p.job==Duty.Rest&&p.homeId==h.id&&g.BedsUsed(home,true)==1,"ordinary existing arrival through explicit rear choice clears previous escort activity immediately");
    Need(g.Recruit(p,"Rear ward check-in")=="Walk up to this survivor"&&g.BedsUsed(home,true)==1,"no duplicated arrival");
    Need(g.bag.Count(Item.Bandage)==stock-1&&g.lastShiftOutcome==0&&!g.LastShiftCanFile&&!g.mercyClinicInstalled,"no extra aid, reward or premature clinical completion");
  }
  // Controlled setup, but the breach itself must be caused by real infected
  // movement/impact. Preserve actual patient, bed, resource and door state.
  public static Expedition BreachWarningFixture()
  {
    var g=Discover(2);var h=g.ByKey(Parcel.Mercy);g.camp.claimed=true;
    At(g,h.x,h.z);Need(g.Establish().Contains("claimed"),"actual ward claim for breach fixture");
    var p=g.camp.people[2];var d=h.items.Single(o=>o.id==Parcel.MercyTriageDoor);
    At(g,p.x,p.z-.65f);g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","finite patient aid");
    Need(g.RecruitTo(p,h.id)=="Escort to Mercy admissions","reserve actual ward bed");
    At(g,d.X,d.Z+1.25f);g.Act(d,"Close");Need(d.Solid,"actual divider closes");
    At(g,p.x,p.z-.65f);Need(g.Recruit(p,"Rear ward check-in")=="Emily checked in at the rear ward","ordinary actual rear arrival");
    At(g,d.X,d.Z+1.25f);
    var entrance=h.Find(Fixture.Door);entrance.state.condition=1;
    Need(entrance.Solid&&!entrance.state.broken&&!g.MercyDividerBreachWarning(d),"no warning from intact front or hidden fixture setup");
    var e=new Infected(9971,entrance.X,entrance.Z-1.14f){intent=Intent.Investigate,tx=g.X,tz=g.Z,memory=12,level=0};
    g.enemies.Add(e);g.Refresh(true);return g;
  }
  public static void BreachChoice()
  {
    var g=BreachWarningFixture();var h=g.ByKey(Parcel.Mercy);var p=g.camp.people[2];
    var entrance=h.Find(Fixture.Door);var d=h.items.Single(o=>o.id==Parcel.MercyTriageDoor);
    int stock=g.bag.Count(Item.Bandage),beds=g.BedsUsed(g.Base(h.id),true);
    for(int i=0;i<60&&!entrance.state.broken;i++)g.Step(0,0,false,false,false,.05f);
    Need(entrance.state.broken&&g.MercyRearBreachRisk&&g.MercyDividerBreachWarning(d)&&d.Solid,
       "actual nearby infected breaches front and warns before opening divider");
    Need(g.LastShiftInstruction==Expedition.MercyBreachJournalAdvice&&d.Actions(g).Contains("Open"),"clear local notice, explicit legal open remains");
    var rear=h.Find(Fixture.Window);
    Need(g.LastShiftObjective==Expedition.MercyInspectRearObjective&&g.TrackLastShift()&&
       g.LastShiftTrackedObjective==Expedition.MercyInspectRearObjective&&g.LastShiftDestination(out float gx,out float gz)&&
       Math.Abs(gx-rear.X)<.01f&&Math.Abs(gz-(rear.Z-1.15f))<.01f&&h.Contains(gx,gz)&&h.Room(gx,gz)>0,
       "heard breach changes actual mission waypoint to interior rear inspection, never automatic crossing");
    Need(p.hp>0&&p.joined&&g.BedsUsed(g.Base(h.id),true)==beds&&g.bag.Count(Item.Bandage)==stock&&g.lastShiftOutcome==0,"no automatic outcome, damage immunity, items or bed changes");
    At(g,h.x,h.z-1.5f);Need(!g.MercyDividerBreachWarning(d)&&g.LastShiftObjective!=Expedition.MercyInspectRearObjective,
       "no local rear risk guidance on front side of divider");
    At(g,rear.X,rear.Z+1.45f);Need(g.LastShiftObjective!=Expedition.MercyInspectRearObjective,"outside no automatic rear inspection guidance");
    At(g,d.X,d.Z+1.25f);Need(g.MercyDividerBreachWarning(d),"real previous audible breach remembered on rear return");
    g.enemies.Clear();g.Act(d,"Open");Need(d.state.open&&!d.Solid&&!g.MercyDividerBreachWarning(d),"explicit normal choice opens without bypass");
    g.Act(d,"Close");Need(d.Solid&&g.MercyDividerBreachWarning(d),"closing restores contextual caution");
    // Actual front repair and actual closure clear remembered breach.
    g.bag.Add(Item.Parts);At(g,entrance.X,entrance.Z+1.2f);g.Act(entrance,"Repair");g.Act(entrance,"Close");
    Need(!entrance.state.broken&&entrance.Solid,"actual front repaired and closed");
    At(g,d.X,d.Z+1.25f);Need(!g.MercyDividerBreachWarning(d)&&g.LastShiftObjective!=Expedition.MercyInspectRearObjective,
       "no stale warning or waypoint after repair/closure");
  }
  public static Expedition MercyLampSalvageFixture()
  {
    var g=Discover(2);var lamp=g.ByKey(Parcel.Mercy).Find(Fixture.Lamp);
    At(g,lamp.X+.55f,lamp.Z);return g;
  }
  public static void FiniteMercyLampSalvage()
  {
    var g=MercyLampSalvageFixture();var h=g.ByKey(Parcel.Mercy);var lamp=h.Find(Fixture.Lamp);
    int before=g.bag.Count(Item.Parts);float t=g.MealNow;
    Need(lamp!=null&&lamp.Actions(g).Contains(Expedition.MercyLampSalvageAction),"actual admissions standing lamp offers material/light trade-off");
    At(g,h.x,h.z+h.d+2);
    Need(g.SalvageMercyLamp(lamp)=="Approach the lamp safely"&&g.bag.Count(Item.Parts)==before&&!lamp.state.removed&&g.MealNow==t,
       "no remote salvage or time debit");
    At(g,lamp.X+.55f,lamp.Z);
    lamp.state.on=true;
    Need(g.SalvageMercyLamp(lamp)=="Switch the lamp off first"&&!lamp.state.removed&&g.bag.Count(Item.Parts)==before,"lit lamp not dismantled");
    g.Act(lamp,"Switch off");Need(!lamp.state.on,"ordinary lamp switch");
    var oldLimit=g.bag.limit;g.bag.limit=g.bag.Load;
    Need(g.SalvageMercyLamp(lamp)=="Pack full"&&!lamp.state.removed&&g.bag.Count(Item.Parts)==before,"full pack preserves original light");
    g.bag.limit=oldLimit;
    g.Act(lamp,Expedition.MercyLampSalvageAction);
    Need(lamp.state.removed&&lamp.state.spent&&!lamp.state.on&&g.bag.Count(Item.Parts)==before+1&&g.changes.Contains(lamp.state),
       "one finite scrap from real persisted removal, no extra materials");
    Need(g.SalvageMercyLamp(lamp)=="No salvageable Mercy lamp"&&g.bag.Count(Item.Parts)==before+1,"no repeated salvage");
    var ward=g.ByKey(Parcel.WardFloor);var other=ward.Find(Fixture.Lamp);
    Need(g.MercyLampSalvageOffered(other)&&!other.state.removed,"separate existing upper lamp remains");
    Need(!g.MercyLampSalvageOffered(g.shelter.Find(Fixture.Lamp)),"ordinary home lights unchanged");
  }
  public static Expedition MercyChairTradeoffFixture()
  {
    var g=Discover(2);var h=g.ByKey(Parcel.Mercy);var chair=h.Find(Fixture.Chair);
    Need(chair!=null&&chair.Actions(g).Contains("Rest")&&chair.Actions(g).Contains("Dismantle"),"actual existing chair offers rest or dismantle");
    At(g,chair.X,chair.Z-.85f);return g;
  }
  public static void MercyChairTradeoff()
  {
    var g=MercyChairTradeoffFixture();var chair=g.ByKey(Parcel.Mercy).Find(Fixture.Chair);
    int wood=g.bag.Count(Item.Wood);
    int limit=g.bag.limit;g.bag.limit=g.bag.Load;
    g.Act(chair,"Dismantle");Need(!chair.state.removed&&g.bag.Count(Item.Wood)==wood&&g.notice=="Pack full","full pack preserves the real chair and explains why");
    g.bag.limit=limit;g.Act(chair,"Dismantle");
    Need(chair.state.removed&&g.changes.Contains(chair.state)&&g.bag.Count(Item.Wood)==wood+1&&g.notice=="Recovered one plank • object dismantled","existing finite one plank and lost seat, successful notice replaces earlier error");
    g.Act(chair,"Dismantle");Need(g.bag.Count(Item.Wood)==wood+1,"no repeat dismantle");
    g.Refresh(true);Need(chair.state.removed,"existing change persists");
  }
  public static void EscortFieldCare()
  {
    var g=New();g.enemies.Clear();var p=g.camp.people[2];At(g,p.x,p.z-.65f,p.level);
    int stock=g.bag.Count(Item.Bandage);
    Need(g.Supply(p,Item.Bandage)=="Help them first"&&g.bag.Count(Item.Bandage)==stock,"ordinary first-help gate unchanged");
    g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","actual initial finite help");
    g.camp.claimed=true;g.selectedCamp=0;
    Need(g.Recruit(p,"Follow").StartsWith("Escort to"),"actual initial follow");
    p.hp=42;p.woundSeverity=55;p.bleedRate=1.5f;
    int home=p.homeId;int available=g.bag.Count(Item.Bandage);
    At(g,p.x+6,p.z,p.level);Need(g.Supply(p,Item.Bandage)=="Walk up to this survivor"&&g.bag.Count(Item.Bandage)==available,"no remote aid");
    At(g,p.x,p.z-.65f,p.level);
    g.enemies.Add(new Infected(998,p.x+.75f,p.z){level=p.level});
    Need(g.Supply(p,Item.Bandage)=="Clear the threats before treating the survivor"&&p.hp==42&&g.bag.Count(Item.Bandage)==available,"no aid in unsafe combat");
    g.enemies.Clear();Need(g.Supply(p,Item.Food)=="Help them first","no remote roster supplies before joining");
    Need(g.Supply(p,Item.Bandage).StartsWith(p.Name)&&g.bag.Count(Item.Bandage)==available-1&&p.hp>42&&p.bleedRate==0&&p.woundSeverity<55,"paid ordinary field aid stops actual wound");
    Need(p.escort&&!p.joined&&p.homeId==home,"treatment does not resolve escort or change destination");
    Need(g.Supply(p,Item.Bandage).StartsWith("Need ")&&p.escort,"finite pack debit cannot repeat without supplies");
  }
  public static Expedition ScoutEscort()
  {
    var g=Discover(1);g.camp.claimed=true;var p=g.camp.people[2];At(g,p.x,p.z-.65f);
    g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","actual first help");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&g.BedsUsed(g.camp,true)==1,"existing bed reservation");
    int stock=g.bag.Count(Item.Bandage);float x=p.x,z=p.z;
    Need(g.CanScoutMercyEscort(p)&&g.Recruit(p,"Scout ahead")=="Emily will wait here; her bed is reserved","local safe scouting request");
    Need(p.EscortScouting&&p.Active&&!p.Following&&g.BedsUsed(g.camp,true)==1,"hold is active, not cancelled, no duplicate bed");
    Need(g.LastShiftObjective=="Return to Emily after scouting"&&g.LastShiftInboxStatus=="Escort paused for scouting"&&
      g.LastShiftDestination(out float a,out float b)&&Math.Abs(a-x)<.01f&&Math.Abs(b-z)<.01f,"journal and map point to actual waiting survivor");
    // Separate optional resupply navigation; no actor, inventory or bed mutation.
    int beds=g.BedsUsed(g.camp,true),water=g.bag.Count(Item.Water),home=p.homeId;
    float hp=p.hp;
    Need(g.MercyResupplyAvailable&&g.TrackMercyResupply()&&g.MercyResupplyActive&&!g.MercyInspectionActive,
      "explicit home resupply tracker while held");
    Need(g.LastShiftTrackedObjective=="Return home for supplies"&&g.LastShiftDestination(out float rx,out float rz)&&
      Math.Abs(rx-g.camp.GateX)<.01f&&Math.Abs(rz-g.camp.GateZ)<.01f,"actual claimed home gate, no fabricated destination");
    Need(p.EscortScouting&&p.homeId==home&&p.hp==hp&&g.BedsUsed(g.camp,true)==beds&&
      g.bag.Count(Item.Water)==water&&g.bag.Count(Item.Bandage)==stock&&g.lastShiftOutcome==0,
      "navigation cannot grant supplies, safety or completion");
    Need(g.TrackLastShift()&&!g.MercyResupplyActive&&g.LastShiftDestination(out rx,out rz)&&
      Math.Abs(rx-x)<.01f&&Math.Abs(rz-z)<.01f,"return to exact held survivor");
    // Disposable isolated model positioning: ordinary simulation must not
    // follow the departing player or grant resources.
    At(g,x,z-4);for(int i=0;i<50;i++)g.Step(0,0,false,false,false,.05f);
    Need(p.Gap(x,z)<.05f&&p.EscortScouting&&g.bag.Count(Item.Bandage)==stock,"real waiting motion without unrelated debit");
    Need(g.RecruitTo(p,0)=="Walk up to this survivor"&&p.EscortScouting,"no remote resume");
    At(g,x,z-.65f);Need(g.RecruitTo(p,0).StartsWith("Escort to")&&p.Following&&!p.EscortScouting&&g.BedsUsed(g.camp,true)==1,"same reserved bed resumes actual follow");
    Need(!g.MercyResupplyAvailable&&!g.TrackMercyResupply(),"no solo resupply route while Emily follows");
    Need(g.Recruit(p,"Scout ahead").StartsWith("Emily will wait")&&p.EscortScouting,"can pause again");
    // Held evacuee remains vulnerable to genuine ordinary infected contact.
    p.x=8;p.z=24;p.hp=95;At(g,8,20);g.obstacles.Clear();
    g.enemies.Add(new Infected(999,8,24.6f){brute=true});g.Think(.05f,false);
    Need(p.hp<95&&p.hp>0&&p.EscortScouting&&g.BedsUsed(g.camp,true)==1,"scouting does not grant immunity");
    g.enemies.Clear();At(g,p.x,p.z-.65f);
    Need(g.Recruit(p,"Wait")=="Waiting here"&&!p.escort&&!p.EscortScouting&&g.BedsUsed(g.camp,true)==0,"existing cancellation releases bed");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&p.Following,"cancelled then local recruitment resets hold");
    Need(g.Recruit(p,"Scout ahead").StartsWith("Emily will wait"),"persistible actual hold");
    return g;
  }
  public static Expedition ScoutCover(bool beforeMovement=false)
  {
    var g=Discover(1);g.camp.claimed=true;var p=g.camp.people[2];At(g,p.x,p.z-.65f);
    g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","actual paid preparation for cover");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&g.Recruit(p,"Scout ahead").StartsWith("Emily will wait"),"real bed and hold");
    var h=g.ByKey(Parcel.Mercy);var divider=h.items.Single(o=>o.id==Parcel.MercyTriageDoor);
    Need(divider.state.open,"actual original open triage passage");
    // Disposable controlled positions in the authored Mercy corridor,
    // only for testing whether a physically reachable cover spot exists.
    // No movement is injected once the observed threat has been added.
    p.x=h.x;p.z=h.z+1.55f;At(g,h.x+.9f,h.z+2.0f);g.enemies.Clear();
    var e=new Infected(996,h.x,h.z-2.60f){stagger=999};
    Need(h.Contains(p.x,p.z)&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(e.x,e.z))&&g.VisualClear(p.x,p.z,e.x,e.z),"actual observed threat through open divider");
    // A hidden infected at identical coordinates must not activate
    // cover. Reveal only in this isolated model test setup.
    var concealed=new Infected(995,e.x,e.z){stagger=999,injury=Affliction.Ambush};g.enemies.Add(concealed);
    g.Step(0,0,false,false,false,.05f);
    Need(!p.civilianCover&&p.activity=="Waiting while you scout","no held-cover response to a concealed actor");
    g.enemies.Remove(concealed);g.enemies.Add(e);
    if(beforeMovement)return g;
    int beds=g.BedsUsed(g.camp,true);float sx=p.x,sz=p.z;
    g.Step(0,0,false,false,false,.05f);
    Need(p.civilianCover&&p.civilianHome==h.id&&p.EscortScouting&&p.Active,"held Emily chooses cover in actual hospital, not distant shelter");
    bool reached=false;
    for(int i=0;i<100;i++){
      float a=p.x,b=p.z;g.Step(0,0,false,false,false,.05f);
      Need(p.Gap(a,b)<.30f&&h.Contains(p.x,p.z)&&!g.obstacles.Exists(o=>o.Overlaps(p.x,p.z)),"bounded physical interior movement");
      if(p.activity=="Waiting behind cover"){reached=true;break;}
    }
    Need(reached&&p.Gap(sx,sz)>.70f&&!g.VisualClear(p.x,p.z,e.x,e.z),"actual physical cover breaks sight reached="+reached+" gap="+p.Gap(sx,sz)+" los="+g.VisualClear(p.x,p.z,e.x,e.z)+" activity="+p.activity+" at="+p.x+","+p.z+" target="+p.civilianX+","+p.civilianZ);
    Need(p.EscortScouting&&!p.Following&&p.homeId==0&&g.BedsUsed(g.camp,true)==beds,"moving behind cover never settles, cancels or changes bed");
    Need(g.LastShiftDestination(out float x,out float z)&&Math.Abs(x-p.x)<.01f&&Math.Abs(z-p.z)<.01f,"tracking follows actual changed waiting position");
    return g;
  }
  public static Expedition RearScoutStandOffFixture()
  {
    var g=Discover(1);g.camp.claimed=true;var p=g.camp.people[2];At(g,p.x,p.z-.65f);
    g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","real paid aid before hold");
    var h=g.ByKey(Parcel.Mercy);At(g,h.x,h.z);Need(g.Establish().Contains("claimed"),"actual Mercy claim");
    At(g,p.x,p.z-.65f);Need(g.RecruitTo(p,h.id).StartsWith("Escort to")&&g.Recruit(p,"Scout ahead").StartsWith("Emily will wait"),
       "real held patient and bed");
    var d=h.items.Single(f=>f.id==Parcel.MercyTriageDoor);var rear=h.Find(Fixture.Window);
    At(g,d.X,d.Z+1.25f);g.Act(d,"Close");Need(d.Solid&&rear.Solid,"actual closed exits");
    // Controlled starting position only; no injected movement after.
    p.x=rear.X;p.z=rear.Z-1.9f;
    At(g,rear.X-.9f,rear.Z-1.1f);g.enemies.Clear();
    return g;
  }
  public static void RearScoutStandOff()
  {
    var g=RearScoutStandOffFixture();var h=g.ByKey(Parcel.Mercy);var p=g.camp.people[2];
    var rear=h.Find(Fixture.Window);var d=h.items.Single(f=>f.id==Parcel.MercyTriageDoor);
    Need(g.MercyRearExitChoice(rear)&&!g.MercyRearExitChoice(h.Find(Fixture.Door))&&rear.Actions(g).Contains("Open"),
       "only real local held-rear window warns, ordinary open legal");
    g.bag.Add(Item.Wood);int plank=g.bag.Count(Item.Wood);
    g.Act(rear,"Board");Need(rear.state.boarded&&g.MercyRearExitChoice(rear)&&g.bag.Count(Item.Wood)==plank-1,
       "actual finite board retains rear warning");
    g.Act(rear,"Inspect");Need(g.notice.Contains("Barricade blocks")&&rear.state.boarded,"actual state inspection without unboarding");
    g.Act(rear,"Unboard");Need(!rear.state.boarded&&g.MercyRearExitChoice(rear)&&g.bag.Count(Item.Wood)==plank,
       "explicit ordinary unboard returns plank, no automatic opening");
    g.Act(rear,"Open");Need(rear.state.open&&!g.MercyRearExitChoice(rear),"explicit open remains legal");
    g.Act(rear,"Close");Need(rear.Solid&&g.MercyRearExitChoice(rear),"real closure restores local risk choice");
    float sx=p.x,sz=p.z,hp=p.hp;int beds=g.BedsUsed(g.Base(h.id),true);
    for(int i=0;i<200;i++)
    {
      float a=p.x,b=p.z;g.Step(0,0,false,false,false,.05f);
      Need(p.Gap(a,b)<.35f&&h.Contains(p.x,p.z)&&h.Room(p.x,p.z)>0,"bounded physical movement in same rear room");
      if(p.activity=="Waiting away from the rear exit")break;
    }
    Need(p.Gap(sx,sz)>.70f&&p.Gap(rear.X,rear.Z)>=3.6f&&p.hp==hp&&p.EscortScouting&&
       g.BedsUsed(g.Base(h.id),true)==beds&&!p.joined&&g.lastShiftOutcome==0&&d.Solid&&rear.Solid,
       "patient moved away physically, reservation/safety and outcome unchanged");
  }
  public static void RearImpactMemory()
  {
    var g=RearScoutStandOffFixture();var h=g.ByKey(Parcel.Mercy);var rear=h.Find(Fixture.Window);
    g.bag.Add(Item.Wood);g.Act(rear,"Board");Need(rear.state.boarded&&!g.MercyRearImpactRecent,"ordinary closed barrier, no fabricated sound");
    var e=new Infected(9973,rear.X,rear.Z+1.15f){intent=Intent.Investigate,tx=g.X,tz=g.Z,memory=12,level=0};
    g.enemies.Add(e);g.Refresh(true);
    for(int i=0;i<80&&!g.MercyRearImpactRecent;i++)g.Step(0,0,false,false,false,.05f);
    Need(g.MercyRearImpactRecent&&rear.state.boarded&&rear.state.barricadeIntegrity<100&&g.MercyRearExitStatus.Contains("Rear impacts heard"),
      "actual nearby siege impact produces temporary hearing warning, no automatic opening");
    g.Act(rear,"Inspect");Need(g.notice.Contains("Recent impacts heard"),"inspection reports actual remembered impact only");
    g.enemies.Clear();g.Advance(19);Need(!g.MercyRearImpactRecent&&g.MercyRearExitStatus==Expedition.MercyRearExitCue,"old cue expires without claiming safety");
  }
  public static void JoinedRearRiskChoice()
  {
    var g=BreachWarningFixture();var h=g.ByKey(Parcel.Mercy);var p=g.camp.people[2];var rear=h.Find(Fixture.Window);
    g.enemies.Clear();At(g,rear.X,rear.Z-1.15f);
    Need(p.joined&&g.MercyRearExitChoice(rear)&&rear.Solid&&rear.Actions(g).Contains("Open"),
      "admitted patient remains exposed to deliberate rear-opening risk even before any breach");
    g.Act(rear,"Inspect");Need(g.notice.Contains("not clearance")&&rear.Solid,"ordinary local inspection keeps window intact");
    g.Act(rear,"Open");Need(rear.state.open,"explicit ordinary open remains legal");
    At(g,rear.X,rear.Z);g.Act(rear,"Close");
    Need(rear.state.open&&g.notice=="Step clear of the opening first","real player overlap prevents closure and explains how to clear it");
    At(g,rear.X,rear.Z-1.15f);g.Act(rear,"Close");
    Need(rear.Solid&&g.MercyRearExitChoice(rear)&&p.joined&&g.lastShiftOutcome==0,"ordinary closure preserves admitted patient and quest");
    At(g,rear.X,rear.Z+1.45f);
    Need(!g.MercyRearExitChoice(rear),"external approach does not pretend patient is beside player");
  }
  public static Expedition HeldRearReviewFixture()
  {
    var g=RearScoutStandOffFixture(); var h=g.ByKey(Parcel.Mercy);var p=g.camp.people[2];
    // Controlled actual local coordinates at the authored bay. No safety
    // state or reserve is fabricated; existing ordinary hold and bed remain.
    p.x=h.x-1.3f;p.z=h.z+2.58f;At(g,p.x+.5f,p.z-.55f);
    Need(g.MercyHeldReviewAvailable(p)&&g.MercyHeldReviewBlocker(p)=="","same held bay and actual safety gate");
    return g;
  }
  public static void HeldRearReview()
  {
    var g=HeldRearReviewFixture();var h=g.ByKey(Parcel.Mercy);var p=g.camp.people[2];var rear=h.Find(Fixture.Window);
    int beds=g.BedsUsed(g.Base(h.id),true),stock=g.bag.Count(Item.Bandage);
    g.enemies.Add(new Infected(9974,h.x,h.z+1.5f){level=0});
    Need(g.Recruit(p,"Recheck rear intake")=="Check-in paused: danger nearby"&&p.EscortScouting&&!p.joined&&g.BedsUsed(g.Base(h.id),true)==beds,
      "explicit review never resumes held patient into real danger");
    g.enemies.Clear();rear.state.open=true;g.Refresh(true);
    Need(g.Recruit(p,"Recheck rear intake")=="Secure the rear window before check-in"&&p.EscortScouting&&!p.joined,
      "open rear window blocks held review");
    rear.state.open=false;g.Refresh(true);
    Need(g.Recruit(p,"Rear ward check-in")=="Resume the local escort first"&&!p.joined,"legacy action remains unchanged");
    Need(g.Recruit(p,"Recheck rear intake")=="Emily checked in at the rear ward"&&p.joined&&!p.escort&&!p.civilianCover&&
      g.BedsUsed(g.Base(h.id),true)==beds&&g.bag.Count(Item.Bandage)==stock&&g.lastShiftOutcome==0&&!g.mercyClinicInstalled,
      "actual safe explicit review completes ordinary local arrival, no batch, reward or double bed");
    Need(g.Recruit(p,"Recheck rear intake")=="Walk up to this survivor","no repeat");
  }
  public static Expedition FailedEscort()
  {
    var g=Discover(1);var p=g.camp.people[2];
    g.camp.claimed=true;At(g,p.x,p.z-.65f);g.Recruit(p,"Talk");
    Need(g.Recruit(p,"Help")=="Ready to travel","ordinary finite rescue help");
    g.selectedCamp=0;Need(g.Recruit(p,"Follow").StartsWith("Escort to"),"ordinary real escort");
    // Disposable isolated adversarial test setup. The actual game Think
    // strike below—not an assigned zero value—causes the terminal loss.
    p.x=8;p.z=24;p.hp=1;At(g,8,20);g.obstacles.Clear();
    g.enemies.Add(new Infected(999,8,24.6f){brute=true});
    g.Think(.05f,false);
    Need(p.hp==0&&g.LastShiftFailed&&!g.LastShiftActive&&g.lastShiftOutcome==0,"real casualty ends rescue, never records false success");
    Need(g.tracking==0&&!g.TrackLastShift()&&!g.LastShiftDestination(out _,out _)&&!ObjectiveInbox.Build(g).Any(q=>q.Kind==ObjectiveInboxKind.LastShift),"closed rescue no longer occupies tracker or active inbox");
    int pack=g.bag.Count(Item.Kit),store=g.locker.Count(Item.Kit);
    Need(g.FileLastShift(true)==g.LastShiftLabel&&g.bag.Count(Item.Kit)==pack&&g.locker.Count(Item.Kit)==store&&!g.LastShiftReserveAvailable,"failed rescue gives no reward or fabricated reserve");
    var med=g.ByKey(Parcel.WardFloor).Find(Fixture.Medicine);
    Need(g.LastShiftManualOffered(med),"ordinary pharmacy exploration remains available after rescue loss");
    g.enemies.Clear();return g;
  }
  public static void WardPreparationBudget()
  {
    var g=Discover(2);
    var baseline=g.LastShiftPreparation;
    Need(g.LastShiftShowPreparation&&baseline.plank==Math.Max(0,5-g.bag.Count(Item.Wood))&&
      baseline.scrap==Math.Max(0,8-g.bag.Count(Item.Parts)),"actual blueprint plus workbench costs");
    Need(g.locker.Add(Item.Wood,2)&&g.locker.Add(Item.Parts,2),"controlled remote stock");
    Need(g.LastShiftPreparation==baseline,"remote locker is not treated as available carried stock");
    Need(g.LastShiftMissingSupplyWeight==baseline.plank*Pack.Weight[(int)Item.Wood]+baseline.scrap*Pack.Weight[(int)Item.Parts]+
      baseline.fuel*Pack.Weight[(int)Item.Fuel]+baseline.cloth*Pack.Weight[(int)Item.Cloth]+baseline.herbs*Pack.Weight[(int)Item.Herbs]+baseline.water*Pack.Weight[(int)Item.Water],"weight matches actual remaining costs");
    var h=g.ByKey(Parcel.Mercy);
    var site=new Settlement{id=h.id,house=h,claimed=true};
    site.people.Clear();g.outposts.Add(site);
    site.sites.Add(new Installation{bay=0,kind=Facility.Infirmary,work=20});
    var partly=g.LastShiftPreparation;
    Need(partly.plank==Math.Max(0,3-g.bag.Count(Item.Wood))&&partly.scrap==Math.Max(0,6-g.bag.Count(Item.Parts)),"already placed aid station is not charged again");
    Need(site.stores.Add(Item.Parts,2),"controlled local stock");
    Need(g.LastShiftPreparation.scrap==Math.Max(0,partly.scrap-2),"local settlement inventory counts");
    Need(g.LastShiftMissingSupplyWeight<baseline.plank*Pack.Weight[(int)Item.Wood]+baseline.scrap*Pack.Weight[(int)Item.Parts]+
      baseline.fuel*Pack.Weight[(int)Item.Fuel]+baseline.cloth*Pack.Weight[(int)Item.Cloth]+baseline.herbs*Pack.Weight[(int)Item.Herbs]+baseline.water*Pack.Weight[(int)Item.Water],"already paid and locally stocked costs reduce missing weight");
    int prior=g.bag.Count(Item.Parts);g.mercyClinicPending=true;
    var pending=g.LastShiftPreparation;
    Need(pending.cloth==0&&pending.herbs==0&&pending.water==0,"already paid batch not charged twice");
    Need(g.bag.Count(Item.Parts)==prior&&site.stores.Count(Item.Parts)==2,"pure preparation never debits or grants");
    g.lastShiftPlan=1;
    Need(!g.LastShiftShowPreparation&&g.LastShiftPreparation==(0,0,0,0,0,0)&&g.LastShiftMissingSupplyWeight==0,"evacuation not given unrelated ward checklist");
  }
  public static void WardRouteGuidance()
  {
    var g=Discover(2);g.enemies.Clear();var h=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);
    var door=ward.Find(Fixture.InnerDoor);var panel=ward.Find(Fixture.Panel);var med=ward.Find(Fixture.Medicine);
    var alarm=g.AlarmAt(ward.id);int stock=med.state.stock;
    void Target(Fitting f,string label)
    {
      Need(g.LastShiftDestination(out float x,out float z)&&Math.Abs(x-f.X)<.001f&&Math.Abs(z-f.Z)<.001f&&g.LastShiftObjective==label,"actual stage guidance "+label);
    }
    At(g,h.x,h.z-h.d-1.4f);Target(h.Find(Fixture.Door),"Enter Mercy Hospital");
    At(g,h.x,h.z-h.d+1.4f);Target(h.Find(Fixture.Stairs),"Take the east stairs");
    while(g.bag.Take(Item.Parts)){}
    At(g,door.X,door.Z-1.15f,ward.Level);Target(panel,"Restore the ICU breaker upstairs");
    Need(g.bag.Add(Item.Parts),"finite optional manual route");
    Target(door,"Open the ICU corridor door");
    g.Act(door,"Open");Target(door,"Cross the ICU corridor door");
    At(g,med.X-.85f,med.Z,ward.Level);Target(med,"Manual release or restore power");
    Need(med.state.locked&&med.state.stock==stock&&g.bag.Count(Item.Parts)==1,"guidance never releases or debits");
    Use(g,panel,"Switch on");At(g,door.X,door.Z-1.1f,ward.Level);Target(door,"Cross the ICU corridor door");
    At(g,med.X-.85f,med.Z,ward.Level);Target(med,"Release the pharmacy lock");
    g.Act(med,"Release");Need(g.AlarmLive(alarm),"actual powered release");
    Target(door,"Cross the ICU corridor door");
    At(g,alarm.X,alarm.Z+.85f,ward.Level);Target(alarm,"Isolate the pharmacy security alarm");
    g.Act(alarm,"Isolate alarm");
    Need(!g.AlarmLive(alarm)&&g.LastShiftObjective=="Claim Mercy Hospital ground floor","next real ward security step follows original isolation");
    Need(med.state.stock==stock&&g.bag.Count(Item.Parts)==1&&g.lastShiftOutcome==0,"no fake recovery or reward");
  }
  public static void WardServiceSteps()
  {
    var g=Discover(2);g.enemies.Clear();var h=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);
    var med=ward.Find(Fixture.Medicine);var breaker=ward.Find(Fixture.Panel);var divider=ward.Find(Fixture.InnerDoor);
    Use(g,breaker,"Switch on");Use(g,med,"Release");Use(g,g.AlarmAt(ward.id),"Isolate alarm");
    At(g,h.x,h.z-h.d+1.3f);
    Need(g.LastShiftObjective=="Claim Mercy Hospital ground floor"&&g.LastShiftInstruction.StartsWith("Return to the ground floor."),"no fabricated local claim or repeated upstairs instruction");
    g.camp.claimed=true;
    var door=h.Find(Fixture.Door);
    if(door.state.open)g.Act(door,"Close");
    Need(g.Establish().Contains("claimed"),"actual ordinary claim");
    if(!divider.state.open)Use(g,divider,"Open");
    At(g,h.x,h.z-h.d+1.3f);
    Need(g.LastShiftObjective=="Close the upper ward door"&&g.LastShiftDestination(out float x,out float z)&&Math.Abs(x-h.Find(Fixture.Stairs).X)<.001f&&Math.Abs(z-h.Find(Fixture.Stairs).Z)<.001f,"physical upper threshold stage, not a remote actor");
    // From the real south corridor rather than standing in the swept door opening.
    At(g,divider.X,divider.Z-1.10f,ward.Level);g.Act(divider,"Close");
    Need(divider.Solid,"actual upper door closed from clear stance");
    At(g,h.x,h.z-h.d+1.3f);
    Need(g.LastShiftObjective=="Settle Emily at claimed Mercy"&&g.LastShiftInstruction.StartsWith("Find Emily in the rear ward."),"real settlement needed before staffed ward, actual "+g.LastShiftObjective);
    var p=g.camp.people[2];p.joined=true;p.homeId=h.id;p.escort=false; // controlled settled actor fixture
    Need(g.LastShiftObjective=="Install the medical workbench at an aid station","actual existing clinical blocker after settlement");
    var b=g.Base(h.id);
    Need(g.LastShiftShowWardSupplyOverview&&g.LastShiftFreePackWeight==Math.Max(0,g.bag.limit-g.bag.Load),"local claimed Mercy overview shares real supply and pack budget");
    int overviewCamp=g.selectedCamp;g.selectedCamp=0;
    Need(!g.LastShiftShowWardSupplyOverview,"overview hidden at unrelated settlement");g.selectedCamp=overviewCamp;
    Need(g.LastShiftMissingSupplyWeight>Math.Max(0,g.bag.limit-g.bag.Load)&&g.LastShiftInstruction.StartsWith("The missing supplies will not all fit"),"actual mixed load requires staged supply trips");
    Need(b.stores.Add(Item.Wood,3)&&b.stores.Add(Item.Parts,3),"controlled local staged supplies");
    int load=g.bag.Load,stored=b.stores.Load;
    Need(g.LastShiftMissingSupplyWeight<=Math.Max(0,g.bag.limit-g.bag.Load)&&g.LastShiftInstruction.StartsWith("Use the carried or Mercy locker supplies"),"local staging narrows the missing load without charging");
    Need(g.bag.Load==load&&b.stores.Load==stored,"reading stage never moves or pays stock");
    g.enemies.Add(new Infected(999,h.x,h.z));
    Need(g.LastShiftObjective=="Clear infected from Mercy and the ward"&&g.LastShiftInstruction.StartsWith("Mercy is not secure yet."),"actual security blocker overrides supply staging");
    g.enemies.Clear();
    Need(g.lastShiftOutcome==0&&!g.LastShiftCanFile,"guidance does not manufacture production or a historical outcome");
  }
  public static void Manual()
  {
    var g=Discover(1);var ward=g.ByKey(Parcel.WardFloor);var med=ward.Find(Fixture.Medicine);int stock=med.state.stock;
    Need(!ward.Power&&med.state.locked&&med.Actions(g).Contains(Expedition.LastShiftManual),"actual unpowered secured pharmacy option");
    Use(g,med,Expedition.LastShiftManual);Need(g.searching==null&&med.state.locked,"missing scrap denied");
    Need(g.bag.Add(Item.Parts,2),"test supplies");
    Use(g,med,Expedition.LastShiftManual);Need(g.LastShiftManualWorking&&g.bag.Count(Item.Parts)==2&&med.state.locked,"paid only at completed work");
    g.Travel(2);Need(med.state.locked,"timed work still locked");
    // Interrupt by physical displacement in isolated model test; no cost.
    At(g,ward.x-3,ward.z,ward.Level);Need(!g.LastShiftManualWorking&&g.bag.Count(Item.Parts)==2&&med.state.locked,"interruption no debit");
    Use(g,med,Expedition.LastShiftManual);g.Travel(4.6f);
    Need(g.pharmacyOpened&&g.lastShiftReleasePath==2&&!med.state.locked&&med.state.open&&!med.state.searched&&med.state.stock==stock,"completed manual release preserves real original stock and subsequent search");
    Need(g.bag.Count(Item.Parts)==1&&g.AlarmAt(ward.id).state.on&&!g.AlarmLive(g.AlarmAt(ward.id)),"one real scrap spent, actual armed alarm dormant without power");
    Use(g,med,Expedition.LastShiftManual);Need(g.bag.Count(Item.Parts)==1,"no repeated release debit");
    Use(g,ward.Find(Fixture.Panel),"Switch on");Need(g.AlarmLive(g.AlarmAt(ward.id)),"later real power activates armed alarm");
    Use(g,g.AlarmAt(ward.id),"Isolate alarm");Need(g.AlarmIsolated(ward.id),"existing isolator works");
  }
  public static void Powered()
  {
    var g=Discover(2);var ward=g.ByKey(Parcel.WardFloor);var med=ward.Find(Fixture.Medicine);int stock=med.state.stock;
    Need(g.bag.Add(Item.Parts),"test scrap");
    Use(g,ward.Find(Fixture.Panel),"Switch on");Need(!med.Actions(g).Contains(Expedition.LastShiftManual),"manual not offered on powered circuit");
    Use(g,med,"Release");Need(g.pharmacyOpened&&g.lastShiftReleasePath==1&&g.bag.Count(Item.Parts)==1&&med.state.stock==stock&&g.AlarmLive(g.AlarmAt(ward.id)),"original powered release records route without changing old logic");
  }
  public static Expedition Evacuated(bool reserve)
  {
    var g=Discover(1);g.camp.claimed=true;
    var p=g.camp.people[2];
    At(g,p.x,p.z-.65f);g.Recruit(p,"Talk");
    Need(g.Recruit(p,"Help")=="Ready to travel","ordinary original paid bandage rescue");
    g.selectedCamp=0;Need(g.Recruit(p,"Follow").StartsWith("Escort to"),"real escort accepted");
    // Isolated arrival fixture setup, then actual simulation joins the escort.
    // Physical crossing tested separately in native scenario; no claim of walking here.
    p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g,p.x,p.z);
    for(int i=0;i<100&&!p.joined;i++)g.Step(0,0,false,false,false,.05f);
    Need(p.joined&&p.homeId==0,"actual settlement arrival state");
    At(g,p.x,p.z-.45f);
    Need(g.LastShiftCanFile,"local actual Emily only");
    int before=g.locker.Count(Item.Kit),pack=g.bag.Count(Item.Kit);
    if(reserve){
     if(pack==0){Need(g.FileLastShift(true)=="Need a medical kit to reserve","missing kit no completion");Need(g.bag.Add(Item.Kit),"test one finite kit");pack++;}
     int lim=g.locker.limit;g.locker.limit=0;
     Need(g.FileLastShift(true)=="Make room in the settlement locker"&&g.bag.Count(Item.Kit)==pack&&g.LastShiftActive,"full store atomic rejection");
     g.locker.limit=lim;
    }
    Need(g.FileLastShift(reserve)==(reserve?"Last shift recorded • medical kit reserved":"Last shift recorded • supplies kept"),"actual local file");
    Need(g.lastShiftOutcome==1&&g.lastShiftBase==0&&g.lastShiftReservedKit==reserve&&!g.LastShiftActive&&g.tracking==0,"historical route and actual base persisted");
    Need(g.bag.Count(Item.Kit)==pack-(reserve?1:0)&&g.locker.Count(Item.Kit)==before+(reserve?1:0),"exact real finite transfer or retain");
    Need(g.FileLastShift(true)=="Last shift already recorded"&&g.locker.Count(Item.Kit)==before+(reserve?1:0),"no repeated debit or reward");
    return g;
  }
  public static void ExplicitEscortDestination()
  {
    var g=Discover(1);g.camp.claimed=true;var h=g.ByKey(Parcel.Mercy);
    Need(g.LastShiftObjective=="Speak with Emily in the rear ward","evacuation begins at real local conversation");
    At(g,h.x,h.z);g.Establish();var b=g.Current;Need(b.id==Parcel.Mercy,"actual alternate claimed settlement");
    var p=g.camp.people[2];At(g,p.x,p.z-.65f);
    int aid=g.bag.Count(Item.Bandage);g.Recruit(p,"Talk");
    Need(g.LastShiftObjective=="Bring a bandage to Emily","actual first-help requirement");
    Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Bandage)==aid-1,"first real paid aid unchanged");
    g.selectedCamp=b.id;
    Need(g.LastShiftObjective=="Choose a claimed evacuation shelter","actual next step after paid aid");
    int spare=g.EscortVacancies(p,g.camp);
    Need(spare>0&&g.RecruitTo(p,99999)=="Claim the house or add a bunk"&&!p.escort,"invalid base rejected");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&p.homeId==0&&p.escort&&g.selectedCamp==b.id,"explicit home instead of current camp without changing selection");
    Need(g.BedsUsed(g.camp,true)==1&&g.EscortVacancies(p,g.camp)==spare,"own held bed not counted twice");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&g.BedsUsed(g.camp,true)==1&&g.bag.Count(Item.Bandage)==aid-1,"reconfirm same destination is idempotent");
    At(g,80,80);Need(g.RecruitTo(p,b.id)=="Walk up to this survivor"&&p.homeId==0,"no remote reroute");
    At(g,p.x,p.z-.65f);
    // Fill the exact two ordinary beds in the alternative settlement and
    // ensure a rejected local change leaves the original reservation intact.
    var a=g.camp.people[0];var c=g.camp.people[1];
    a.joined=c.joined=true;a.homeId=c.homeId=b.id;
    Need(g.EscortVacancies(p,b)==0&&g.RecruitTo(p,b.id)=="Claim the house or add a bunk"&&p.escort&&p.homeId==0,"full shelter cannot steal an existing reservation");
    a.joined=c.joined=false;a.homeId=c.homeId=0;
    Need(g.Recruit(p,"Wait")=="Waiting here"&&!p.escort&&g.BedsUsed(g.camp,true)==0,"wait releases the real reservation");
    Need(g.RecruitTo(p,b.id).StartsWith("Escort to")&&p.homeId==b.id&&g.BedsUsed(b,true)==1,"local alternate reserve");
    Need(!g.LastShiftShowPreparation&&g.LastShiftInboxStatus=="Evacuation under way"&&g.LastShiftInstruction.StartsWith("Stay close to Emily.")&&ObjectiveInbox.Build(g).Any(q=>q.Kind==ObjectiveInboxKind.LastShift&&q.Status=="Evacuation under way"),"escort journal and inbox stay on actual gate, no unrelated service instruction");
    Need(g.EscortVacancies(p,b)>0&&g.bag.Count(Item.Bandage)==aid-1,"no extra payment for choosing destination");
    // Actual arrival logic will only record the chosen home, not a nearby
    // other settlement. Controlled isolated fixture position, ordinary Step.
    p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g,p.x,p.z);
    g.Step(0,0,false,false,false,.05f);Need(!p.joined&&p.escort&&p.homeId==b.id,"other gate does not settle survivor");
    p.x=b.GateX;p.z=b.GateZ;At(g,p.x,p.z);
    for(int i=0;i<100&&!p.joined;i++)g.Step(0,0,false,false,false,.05f);
    Need(p.joined&&p.homeId==b.id&&g.BedsUsed(b,true)==1,"actual chosen gate settles exactly once");
    Need(g.lastShiftPlan==1&&g.LastShiftShowPreparation&&!g.LastShiftCanFile&&g.LastShiftObjective!="Escort Emily to a safe claimed settlement"&&g.LastShiftInboxStatus=="Ward resident settled","actual Mercy arrival switches guidance to genuine ward requirements, never edits initial plan or files early");
  }
  public static Expedition HeldMercyDestinationChange()
  {
    var g=Discover(2);g.camp.claimed=true;var h=g.ByKey(Parcel.Mercy);
    At(g,h.x,h.z);g.Establish();var ward=g.Base(Parcel.Mercy);Need(ward!=null,"actual claimed Mercy");
    var p=g.camp.people[2];At(g,p.x,p.z-.65f);
    int stock=g.bag.Count(Item.Bandage);g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","paid aid");
    Need(g.RecruitTo(p,ward.id)=="Escort to Mercy admissions","first bed at Mercy");
    Need(g.ChangeHeldMercyDestination(p,0)=="Only change shelter while Emily is waiting","cannot change while following");
    Need(g.Recruit(p,"Scout ahead").StartsWith("Emily will wait")&&p.EscortScouting,"explicit local hold");
    int campBed=g.BedsUsed(g.camp,true),wardBed=g.BedsUsed(ward,true);
    float px=p.x,pz=p.z,hp=p.hp;
    At(g,80,80);
    Need(g.ChangeHeldMercyDestination(p,0)=="Walk up to this survivor"&&p.homeId==ward.id,"remote change refused, bed retained");
    At(g,p.x,p.z-.65f);
    Need(g.ChangeHeldMercyDestination(p,99999)=="Claim the house or add a bunk"&&g.BedsUsed(ward,true)==wardBed,"unknown shelter no lost bed");
    var a=g.camp.people[0];var b=g.camp.people[1];a.joined=b.joined=true;a.homeId=b.homeId=0;
    Need(g.EscortVacancies(p,g.camp)==0&&g.ChangeHeldMercyDestination(p,0)=="Claim the house or add a bunk"&&p.homeId==ward.id&&g.BedsUsed(ward,true)==wardBed,"full alternative preserves old reservation");
    a.joined=b.joined=false;
    Need(g.TrackMercyResupply()&&g.MercyResupplyActive,"real home tracking selected while held");
    Need(g.ChangeHeldMercyDestination(p,0)=="New shelter reserved; Emily is still waiting"&&
      p.homeId==0&&p.EscortScouting&&!p.Following&&g.BedsUsed(ward,true)==wardBed-1&&g.BedsUsed(g.camp,true)==campBed+1,"one atomic local change, no follow");
    Need(g.ChangeHeldMercyDestination(p,0)=="Reserved shelter unchanged"&&g.BedsUsed(g.camp,true)==campBed+1,"same choice idempotent");
    Need(p.x==px&&p.z==pz&&p.hp==hp&&g.bag.Count(Item.Bandage)==stock-1&&g.lastShiftPlan==2&&g.lastShiftOutcome==0,"no movement/healing/payment or false outcome");
    Need(g.MercyResupplyActive&&g.LastShiftDestination(out float sx,out float sz)&&Math.Abs(sx-g.camp.GateX)<.01f&&Math.Abs(sz-g.camp.GateZ)<.01f,"changing reservation preserves explicit home tracking");
    Need(g.TrackLastShift()&&!g.MercyResupplyActive,"player chooses return to patient");
    Need(g.LastShiftDestination(out float x,out float z)&&Math.Abs(x-p.x)<.01f&&Math.Abs(z-p.z)<.01f,"held objective still actual patient");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&p.Following&&!p.EscortScouting&&g.LastShiftDestination(out x,out z)&&
      Math.Abs(x-g.camp.GateX)<.01f&&Math.Abs(z-g.camp.GateZ)<.01f,"real resumed destination only after player command");return g;
  }
  public static void WardPlanActuallyEvacuates()
  {
    var g=Discover(2);g.camp.claimed=true;var p=g.camp.people[2];
    At(g,p.x,p.z-.65f);g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","actual local aid");
    Need(g.RecruitTo(p,0).StartsWith("Escort to")&&!g.LastShiftShowPreparation&&g.LastShiftObjective=="Escort Emily to "+g.camp.Name,"actual chosen destination overrides old ward navigation, no unrelated material demand");
    Need(g.LastShiftDestination(out float x,out float z)&&x==g.camp.GateX&&z==g.camp.GateZ,"actual reserved destination even before pharmacy");
    p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g,p.x,p.z);
    for(int i=0;i<100&&!p.joined;i++)g.Step(0,0,false,false,false,.05f);
    Need(p.joined&&p.homeId==0&&g.lastShiftPlan==2&&!g.LastShiftShowPreparation,"actual different route retains initial intent");
    At(g,80,80);
    Need(g.LastShiftObjective=="Meet Emily safely at "+g.camp.Name&&!g.LastShiftCanFile&&!g.pharmacyOpened&&g.LastShiftInboxStatus=="Evacuation reached shelter"&&g.LastShiftInstruction.StartsWith("Emily has reached her shelter."),"real alternate outcome requires safe local record, not unrelated ICU work");
    At(g,p.x,p.z-.45f);
    Need(g.LastShiftCanFile&&g.FileLastShift(false)=="Last shift recorded • supplies kept"&&g.lastShiftOutcome==1,"genuine changed plan, actual evacuation outcome");
  }
  public static Expedition Ward(bool blockedDelivery=false,bool holdPaidBatch=false)
  {
    var g=Discover(2);var h=g.ByKey(Parcel.Mercy);var ward=g.ByKey(Parcel.WardFloor);
    g.camp.claimed=true;Use(g,ward.Find(Fixture.Panel),"Switch on");Use(g,ward.Find(Fixture.Medicine),"Release");Use(g,g.AlarmAt(ward.id),"Isolate alarm");
    At(g,h.x,h.z);g.Establish();var b=g.Current;Need(b.id==Parcel.Mercy,"actual claimed hospital");
    g.bag=new Pack{limit=90};g.bag.Add(Item.Parts,6);g.bag.Add(Item.Wood,6);g.bag.Add(Item.Cloth,2);g.bag.Add(Item.Herbs);g.bag.Add(Item.Bandage);g.bag.Add(Item.Kit);
    var station=new Installation{kind=Facility.Infirmary,bay=0,placed=true,worldX=34,worldZ=35};
    var generator=new Installation{kind=Facility.Generator,bay=1,placed=true,worldX=34,worldZ=49};
    Need(g.CheckSite(station)==""&&g.CheckSite(generator)=="","valid actual facility locations");
    // Existing model tests stage real installed ready fixtures, not free gameplay.
    b.sites.Add(station);b.sites.Add(generator);b.diesel=180;b.water=2;b.nextRaid=99;
    var p=g.camp.people[2];At(g,p.x,p.z-.65f);g.Recruit(p,"Talk");Need(g.Recruit(p,"Help")=="Ready to travel","ordinary local rescue");
    g.selectedCamp=b.id;Need(g.Recruit(p,"Follow").StartsWith("Escort to"),"actual destination");
    p.x=b.GateX;p.z=b.GateZ;At(g,p.x,p.z);for(int i=0;i<100&&!p.joined;i++)g.Step(0,0,false,false,false,.05f);
    Need(p.joined&&p.homeId==b.id,"actual local arrival");
    p.x=35.5f;p.z=35;p.hunger=p.thirst=5;At(g,p.x,p.z-.55f);g.selectedCamp=b.id;
    Need(!g.LastShiftCanFile,"no premature service outcome");
    Need(g.InstallMercyClinic(station)=="Medical workbench installed","real paid workbench");
    Need(g.Assign(p,Duty.Medic,station.bay)=="Emily • Medic"&&g.MercyClinicBlocker=="","actual Emily in service");
    Need(g.QueueMercyClinic(station).StartsWith("Medical supply batch queued")&&!g.LastShiftCanFile&&g.LastShiftInstruction.StartsWith("The batch has been paid for."),"genuine pending batch with no repeated payment instruction");
    if(holdPaidBatch)return g; // Native controlled fixture: real paid queue, no completed output.
    if(blockedDelivery)
    {
      // The finite stock can fit the two bandages but not the complete
      // output. Actual clock must hold the paid batch atomically.
      Need(b.stores.Add(Item.Wood),"controlled occupied storage");
      int capacity=b.stores.limit;b.stores.limit=b.stores.Load+2;
      int cloth=g.bag.Count(Item.Cloth),herbs=g.bag.Count(Item.Herbs);
      g.Advance(60);
      Need(g.MercyClinicAwaitingDelivery&&g.mercyClinicBatches==0&&
        b.stores.Count(Item.Bandage)==0&&b.stores.Count(Item.Antiseptic)==0&&!g.LastShiftCanFile,"completed paid batch does not emit partial stock");
      Need(g.MercyClinicDeliveryBlocker=="Make room for 2 bandages and 1 salve"&&
        g.LastShiftObjective==g.MercyClinicDeliveryBlocker&&g.LastShiftInstruction.StartsWith("The paid medical batch is ready. Make space"),"real full storage reason in ward objective");
      // Warding off a new threat takes precedence over the storage issue.
      g.enemies.Add(new Infected(999,h.x,h.z));Need(g.MercyClinicDeliveryBlocker=="Clear infected from Mercy and the ward","actual new threat blocks delivery");
      g.enemies.Clear();
      Need(b.stores.Take(Item.Wood),"release actual occupied stock");
      Need(g.MercyClinicDeliveryBlocker==""&&g.LastShiftObjective=="Receive the completed medical batch","eligible output no longer reports full storage");
      g.Advance(1);b.stores.limit=capacity;
      Need(g.bag.Count(Item.Cloth)==cloth&&g.bag.Count(Item.Herbs)==herbs,"delivery does not charge the batch again");
    }
    else g.Advance(60);
    Need(g.mercyClinicBatches==1&&b.stores.Count(Item.Bandage)==2&&b.stores.Count(Item.Antiseptic)==1&&g.LastShiftCanFile&&g.LastShiftInstruction.StartsWith("The ward has produced medical supplies."),"real production qualifies with ward-specific historical instruction");
    int before=b.stores.Count(Item.Kit);
    Need(g.FileLastShift(true)=="Last shift recorded • medical kit reserved"&&g.lastShiftOutcome==2&&g.lastShiftBase==b.id&&b.stores.Count(Item.Kit)==before+1&&g.bag.Count(Item.Kit)==0,"real local service outcome and finite delivery");
    return g;
  }
  // Controlled QA setup starts from genuine filed Last Shift outcomes. The
  // main-shelter case gets its wound from an actual infected sim strike, and
  // the outpost fixture uses the real saved wound fields (not a spawned event).
  public static Expedition ReserveAppeal(bool ward,bool reserve=true,bool realHit=true)
  {
    var g=ward?Ward():Evacuated(reserve);var p=g.camp.people[2];var b=g.Base(p.homeId);
    b.nextRaid=99;g.transmitted=true;p.job=Duty.Rest;p.hunger=p.thirst=5;b.water=0;
    g.enemies.Clear();g.selectedCamp=b.id;
    Need(!g.MedicalAppealActive&&!g.LastShiftReserveAvailable,"no invented later appeal after filing");
    if(realHit&&!ward)
    {
      p.team=true;p.order=Order.Stay;p.x=8;p.z=24;At(g,8,20);g.obstacles.Clear();
      g.enemies.Add(new Infected(999,8,24.6f){brute=true});g.Think(.05f,false);
      Need(p.hp<100&&p.bleedRate>=.75f,"actual infected strike creates persistent injury");
      g.enemies.Clear();p.team=false;
    }
    else {p.hp=50;p.woundSeverity=75;p.bleedRate=1.2f;}
    p.x=ward?35.5f:5.5f;p.z=ward?35:1;
    At(g,80,80);g.Advance(5);Need(!g.MedicalAppealActive,"real ten-minute threshold not yet met");
    g.Advance(5);Need(g.MedicalAppealActive&&g.MedicalPatient==p&&g.medicalAppealOpenedAt>g.lastShiftFiledAt,"actual later appeal at historical settlement");
    Need(g.LastShiftReserveAvailable==(ward||reserve),"true historical contribution gates reserve action");
    return g;
  }
  public static Expedition ReserveCare(bool ward)
  {
    var g=ReserveAppeal(ward);var p=g.MedicalPatient;var b=g.MedicalAppealBase;
    var store=b==g.camp?g.locker:b.stores;
    int stock=store.Count(Item.Kit);Need(stock>=1,"existing donated kit");
    Need(g.bag.Add(Item.Kit),"separate test pack kit to detect wrong debit");
    int pack=g.bag.Count(Item.Kit);float stamp=g.medicalAppealOpenedAt;
    Need(g.UseLastShiftReserve()=="Return to the settlement to use its reserve"&&store.Count(Item.Kit)==stock,"remote contribution cannot be spent");
    At(g,p.x+.8f,p.z);g.selectedCamp=b.id;
    // Unknown legacy opening and a known pre-filing event must both be
    // ineligible without breaking the existing medical appeal.
    g.medicalAppealOpenedAt=0;
    Need(!g.LastShiftReserveAvailable&&g.MedicalAppealActive&&g.UseLastShiftReserve()=="Last Shift reserve unavailable","legacy active appeal remains ordinary");
    g.medicalAppealOpenedAt=g.lastShiftFiledAt;
    Need(!g.LastShiftReserveAvailable&&g.MedicalAppealActive,"pre-existing appeal not a later consequence");
    g.medicalAppealOpenedAt=stamp;
    if(ward){g.selectedCamp=0;Need(g.UseLastShiftReserve()=="Return to the settlement to use its reserve"&&store.Count(Item.Kit)==stock,"wrong selected base");g.selectedCamp=b.id;}
    g.enemies.Add(new Infected(998,p.x,p.z+.6f));
    Need(g.UseLastShiftReserve()=="Clear threats before treating the resident"&&store.Count(Item.Kit)==stock,"unsafe care no debit");
    g.enemies.Clear();
    while(store.Take(Item.Kit)){}
    Need(!g.LastShiftReserveAvailable&&g.UseLastShiftReserve()=="Last Shift reserve unavailable"&&g.bag.Count(Item.Kit)==pack,"no pack substitution or replenishment");
    Need(store.Add(Item.Kit,stock),"restore test fixture stock");
    float hp=p.hp,wound=p.woundSeverity,bleed=p.bleedRate;
    int xp=g.SkillXP(PlayerSkill.Care),points=g.MissionSkillPoints;
    Need(g.UseLastShiftReserve()=="Last Shift reserve used","actual paid contextual reserve");
    Need(store.Count(Item.Kit)==stock-1&&g.bag.Count(Item.Kit)==pack&&(p.hp>hp||p.woundSeverity<wound||p.bleedRate<bleed),"actual store-first debit and injury improvement");
    Need(g.LastShiftReserveUsed&&g.lastShiftReservePatient==p.id&&g.lastShiftReserveUsedAt>=stamp&&g.medicalAppealStatus==Expedition.MedicalStabilized&&g.medicalAppealCompleted==1,"both actual treatment and historical record");
    Need(g.SkillXP(PlayerSkill.Care)==xp+1&&g.MissionSkillPoints==points,"ordinary care XP only; no extra mission points");
    Need(g.UseLastShiftReserve()=="Last Shift reserve unavailable"&&store.Count(Item.Kit)==stock-1,"no repeated debit");
    p.medicalAppealCooldown=0;p.hp=55;p.woundSeverity=75;p.bleedRate=1.2f;
    g.Advance(10);Need(g.MedicalAppealActive&&!g.LastShiftReserveAvailable&&g.LastShiftReserveUsed,"later independent appeal cannot duplicate old contribution");
    return g;
  }
  public static void ReserveRetained()
  {
    var g=ReserveAppeal(false,false,false);var p=g.MedicalPatient;
    Need(!g.LastShiftReserveAvailable&&g.UseLastShiftReserve()=="Last Shift reserve unavailable","kept kit never becomes claimed contribution");
    At(g,p.x+.8f,p.z);Need(g.bag.Add(Item.Kit),"ordinary pack kit");int before=g.bag.Count(Item.Kit);
    Need(g.TreatMedicalAppeal(Item.Kit).Contains(p.Name)&&g.bag.Count(Item.Kit)==before-1&&!g.LastShiftReserveUsed,"retained supplies preserve ordinary paid care");
  }
  public static void Run(){AdmissionsCirculation();AdmissionsCabinetStockCycle();HeldWardChoiceSuggestion();LocalAdmissions();RearWardIntake();BreachChoice();FiniteMercyLampSalvage();MercyChairTradeoff();EscortFieldCare();ScoutEscort();ScoutCover();RearScoutStandOff();RearImpactMemory();JoinedRearRiskChoice();HeldRearReview();FailedEscort();TriageDivider();WardRouteGuidance();WardPreparationBudget();WardServiceSteps();Manual();Powered();Evacuated(false);Evacuated(true);Ward();Ward(true);ExplicitEscortDestination();HeldMercyDestinationChange();WardPlanActuallyEvacuates();ReserveCare(false);ReserveCare(true);ReserveRetained();Console.WriteLine("Mercy Last Shift: actual discovery, powered/manual alternative, paid timed cancel/complete, real escort arrival and two outcomes, atomic finite reservation and later one-time paid reserve use at both settlements, retained and stale/remote/safety guards passed");}
 }
}
