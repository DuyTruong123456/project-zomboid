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
    g.Act(note,Expedition.LastShiftRead);Need(!g.LastShiftDiscovered,"no remote discovery");
    Use(g,note,Expedition.LastShiftRead);Need(g.staffPass&&g.LastShiftDiscovered&&g.LastShiftActive,"actual original local admissions note discovers event");
    Use(g,note,plan==1?Expedition.LastShiftEvacuate:Expedition.LastShiftWard);Need(g.lastShiftPlan==plan,"actual local choice");
    Need(g.TrackLastShift()&&ObjectiveInbox.Build(g).Any(q=>q.Kind==ObjectiveInboxKind.LastShift&&q.Tracked&&q.Selection==g.LastShiftRow),"separate journal objective tracking");
    return g;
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
  public static Expedition Ward()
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
    Need(g.QueueMercyClinic(station).StartsWith("Medical supply batch queued")&&!g.LastShiftCanFile,"genuine pending batch");
    g.Advance(60);Need(g.mercyClinicBatches==1&&b.stores.Count(Item.Bandage)==2&&g.LastShiftCanFile,"real production qualifies");
    int before=b.stores.Count(Item.Kit);
    Need(g.FileLastShift(true)=="Last shift recorded • medical kit reserved"&&g.lastShiftOutcome==2&&g.lastShiftBase==b.id&&b.stores.Count(Item.Kit)==before+1&&g.bag.Count(Item.Kit)==0,"real local service outcome and finite delivery");
    return g;
  }
  public static void Run(){Manual();Powered();Evacuated(false);Evacuated(true);Ward();Console.WriteLine("Mercy Last Shift: actual discovery, powered/manual alternative, paid timed cancel/complete, real escort arrival and two outcomes, atomic finite reservation passed");}
 }
}
