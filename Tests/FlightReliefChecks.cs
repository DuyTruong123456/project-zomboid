using System;
using Greywood;
public static class FlightReliefChecks
{
    static void Need(bool v,string why){if(!v)throw new Exception("Grounded flight: "+why);}
    static Expedition Setup()
    {
        var g=new Expedition{scares=false,silence=999,minutes=720};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;g.Refresh(true);return g;
    }
    static Fitting Find(Parcel h,string name)=>h.items.Find(o=>o.label==name);
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static void Use(Expedition g,Fitting o,string action)
    {Need(o!=null,"actual fixture "+action);At(g,o.X,o.Z-.65f);g.Act(o,action);}
    static void Target(Expedition g,Fitting f)
    {Need(g.Destination(out float x,out float z)&&x==f.X&&z==f.Z,"actual target "+f.label);}
    static void Search(Expedition g,Fitting f)
    {
        Use(g,f,"Open");Use(g,f,"Search");g.Travel(4);
        Need(f.state.open&&f.state.searched,"actual opened and searched "+f.label);
    }
    public static Expedition Recover()
    {
        var g=Setup();var term=g.ByKey(Parcel.AirportTerminal);var cabin=g.ByKey(Parcel.AirportCabin);
        var radio=Find(term,Parcel.AirportDispatch);var manifest=Find(cabin,Parcel.CabinManifest);
        var pouch=Find(cabin,"Cabin first-aid pouch");var bulkhead=Find(cabin,Parcel.CockpitDoor);
        var notes=Find(cabin,Parcel.PilotLog);var kit=Find(cabin,"Cockpit emergency kit");
        Need(!g.TrackFlightRelief()&&!g.FlightReliefActive&&g.FlightReliefStep==0,"not activated before broadcast");
        Need(!ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.Flight),"no hidden flight objective in inbox");
        Use(g,radio,Parcel.AirportBroadcast);Need(!g.airportBroadcast&&!g.FlightReliefActive,"unpowered radio blocked");
        Use(g,bulkhead,"Release");Need(bulkhead.Solid,"original physical lock before radio");
        Use(g,term.Find(Fixture.Panel),"Switch on");int marks=g.marks.Count;Use(g,radio,Parcel.AirportBroadcast);Use(g,radio,Parcel.AirportBroadcast);
        Need(g.FlightReliefActive&&g.FlightReliefStep==1&&g.marks.Count==marks+1&&g.TrackFlightRelief(),"actual powered call and original unique mark");
        Need(ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.Flight&&row.Tracked&&row.Selection==10),"real known tracked flight in objective inbox");
        Need(g.entries.FindAll(e=>e.EndsWith("Grounded flight relief • Recover the crew records and emergency stock")).Count==1,"one story alert");
        Target(g,manifest);Use(g,manifest,"Inspect");Need(g.FlightReliefStep==2,"actual manifest");
        Target(g,pouch);Search(g,pouch);g.bag.limit=g.bag.Load;
        Use(g,pouch,"Take");Need(pouch.state.stock==2&&g.FlightReliefStep==2,"failed full-pack recovery no progress");
        g.bag.limit=24;int bandages=g.bag.Count(Item.Bandage);Use(g,pouch,"Take");
        Need(pouch.state.stock==1&&g.bag.Count(Item.Bandage)==bandages+1&&g.FlightRecoveredBandages==1&&g.FlightReliefStep==3,"actual finite pouch recovery");
        Target(g,bulkhead);Use(g,bulkhead,"Release");Need(!bulkhead.Solid&&g.FlightReliefStep==4,"actual cockpit door release");
        Target(g,notes);Use(g,notes,"Inspect");Need(g.FlightReliefStep==5,"actual recorder");
        Target(g,kit);Search(g,kit);int kits=g.bag.Count(Item.Kit);Use(g,kit,"Take");
        Need(kit.state.stock==1&&g.bag.Count(Item.Kit)==kits+1&&g.FlightRecoveredKits==1&&g.FlightReliefReady,"actual finite kit recovery");
        Need(g.Destination(out float x,out float z)&&x==g.camp.GateX&&z==g.camp.GateZ,"map returns to real claimed depot gate");
        Need(ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.Flight&&row.Status=="RETURN"),"real return-ready flight in objective inbox");
        return g;
    }
    public static void Run()
    {
        var g=Recover();int bandages=g.bag.Count(Item.Bandage),kits=g.bag.Count(Item.Kit),points=g.MissionSkillPoints;
        Need(g.FileFlightRelief(true)=="Return to a safe claimed settlement depot"&&g.bag.Count(Item.Bandage)==bandages,"remote filing blocked");
        At(g,0,0);g.selectedCamp=0;g.enemies.Add(new Infected(999,1,0));
        Need(g.FileFlightRelief(true)=="Return to a safe claimed settlement depot","unsafe depot blocked");g.enemies.Clear();
        g.locker.limit=g.locker.Load;Need(g.FileFlightRelief(true)=="Free local locker space before donating"&&g.bag.Count(Item.Bandage)==bandages&&g.flightReliefResolution==0,"full locker preserves finite stock");
        g.locker.limit=90;int locker=g.locker.Count(Item.Bandage);
        Need(g.FileFlightRelief(true)=="Flight report filed • Bandage donated"&&g.flightReliefResolution==Expedition.FlightReportDonated,
            "physical report and real donation");
        Need(g.bag.Count(Item.Bandage)==bandages-1&&g.locker.Count(Item.Bandage)==locker+1&&g.bag.Count(Item.Kit)==kits&&g.flightReliefReportBase==0&&g.tracking==0,"exact material transfer, no free reward");
        Need(g.FileFlightRelief(true)=="Flight report already filed"&&g.locker.Count(Item.Bandage)==locker+1&&g.MissionSkillPoints==points,"one-time choice no skill or repeat farm");
        Need(g.RestoreCounty()&&g.flightReliefResolution==Expedition.FlightReportDonated&&!g.FlightReliefActive,"restoration preserves terminal result");
        g=Recover();At(g,0,0);while(g.bag.Take(Item.Bandage)){} while(g.bag.Take(Item.Kit)){}
        Need(g.FileFlightRelief(true)=="Need one bandage in your pack","previous use doesn't manufacture donation");
        Need(g.FileFlightRelief(false)=="Flight report filed without donation"&&g.flightReliefResolution==Expedition.FlightReportFiled&&g.locker.Count(Item.Bandage)==0,"no-donation path legal when supplies used");
        Need(g.RestoreCounty()&&g.flightReliefResolution==Expedition.FlightReportFiled,"second choice persisted");
        g=Recover();var house=g.ByKey(87);At(g,house.x,house.z);g.Establish();var outpost=g.Current;outpost.nextRaid=99;
        Need(outpost.id==87&&outpost.claimed&&g.Depot,"actual second settlement depot");
        Need(g.Destination(out float nearX,out float nearZ)&&nearX==outpost.GateX&&nearZ==outpost.GateZ,"nearest claimed settlement marker");
        Need(g.FileFlightRelief(true)=="Flight report filed • Bandage donated"&&g.flightReliefReportBase==87&&outpost.stores.Count(Item.Bandage)==1&&g.locker.Count(Item.Bandage)==0,"real donation goes only to selected outpost locker");
        Console.WriteLine("Grounded flight: real powered radio, original lock, actual finite pouch/cockpit, staged markers, safe depot, finite donation/no donation and one-time restore passed");
    }
}
