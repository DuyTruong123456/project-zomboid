using System;
using System.Linq;
using Greywood;
public static class IrisExitChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Iris exit: "+why);}
    static void At(Expedition g,float x,float z)=>IrisAuditChecks.At(g,0,x,z);
    static void Walk(Expedition g,float x,float z)
    {
        for(int i=0;i<350&&Expedition.Distance(g.X,g.Z,x,z)>.15f;i++)
        {
            float dx=x-g.X,dz=z-g.Z,len=(float)Math.Sqrt(dx*dx+dz*dz),speed=Math.Min(1,len*4);
            dx=dx/len*speed;dz=dz/len*speed;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
        }
        Need(Expedition.Distance(g.X,g.Z,x,z)<.23f,"actual walk waypoint "+x+","+z+" from "+g.X+","+g.Z);
    }
    static void Idle(Expedition g,int n=100){for(int i=0;i<n;i++)g.Step(0,0,false,false,false,.05f);}
    public static Expedition Prepare()
    {
        var g=IrisDeliveryChecks.Deliver(true);Need(g.FileIrisDispatch(true)=="Relief delivery filed"&&!g.IrisExitDiscovered,"genuine second report only");
        var p=g.AuditIris;At(g,p.x+.7f,p.z);Need(g.IrisExitActive&&g.TrackIrisExit(),"actual safe third local meeting");
        Need(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.IrisExit&&r.Tracked&&r.Selection==g.IrisExitRow),"tracked actual Iris inbox");
        var h=g.ByKey(Parcel.Mall);var door=h.Find(Fixture.Door);var gate=h.items.Find(o=>o.label=="Outfitters shutter");
        if(!door.state.open)IrisAuditChecks.Use(g,door,"Open");
        if(!gate.state.open)IrisAuditChecks.Use(g,gate,"Open");
        var home=g.Base(p.homeId);g.selectedCamp=home.id;
        // Begin at the physical returned courier gate. From here both move via simulation.
        At(g,door.X,door.Z-4);
        Need(g.Command(p,Order.Follow)=="Iris • Follow","actual ordinary Follow order "+p.hunger+" "+p.thirst+" "+p.fatigue+" "+p.Gap(home.X,home.Z));
        Idle(g);return g;
    }
    public static void Route(Expedition g)
    {
        var p=g.AuditIris;var h=g.ByKey(Parcel.Mall);var door=h.Find(Fixture.Door);var gate=h.items.Find(o=>o.label=="Outfitters shutter");
        Walk(g,door.X,door.Z+2.7f);Walk(g,gate.X,gate.Z-2.5f);Walk(g,gate.X,gate.Z+2.8f);Idle(g);
        Need(g.IrisExitStep==1,"Iris physically reaches shop "+p.x+","+p.z+" "+p.activity);
        Need(g.Command(p,Order.Stay)=="Iris • Stay","actual order interrupts");Idle(g,5);Need(g.IrisExitStep==0,"interrupted joint walk resets");
        Need(g.Command(p,Order.Follow)=="Iris • Follow","actual order resumes");Idle(g,15);Need(g.IrisExitStep==1,"both near shop after explicit resume");
        Walk(g,gate.X,gate.Z-2.8f);Idle(g);
        Need(g.IrisExitStep==2,"resident physically crosses shutter "+p.x+","+p.z+" "+p.activity);
        Walk(g,door.X,door.Z+2.5f);Walk(g,door.X,door.Z-3.9f);Idle(g);
        Need(g.IrisExitStep==3&&g.IrisExitCanFile,"resident physically crosses public doors and meets "+p.x+","+p.z+" "+p.activity);
    }
    public static void Run()
    {
        var g=Prepare();Route(g);int pts=g.MissionSkillPoints,loads=g.AuditIris.loads;
        Need(g.FileIrisExit()=="Iris’s exit route filed"&&g.MissionSkillPoints==pts&&g.AuditIris.loads==loads&&g.tracking==0,"genuine local report no bonus");
        g.RestoreIrisExit();Need(g.irisExitStatus==Expedition.IrisExitFiled&&g.FileIrisExit()=="Iris’s exit route already filed","durable history");
        IrisHandoverChecks.Observe(g);pts=g.MissionSkillPoints;
        Need(g.IrisHandoverCanFile&&g.FileIrisHandover()=="Road handover filed"&&g.MissionSkillPoints==pts&&g.tracking==0,"actual local fourth report and no duplicate bonus");
        g.RestoreIrisHandover();Need(g.IrisHandoverDiscovered&&!g.IrisHandoverActive&&g.FileIrisHandover()=="Road handover already filed","durable historical fourth");
        IrisHandoverChecks.ObserveReturn(g);pts=g.MissionSkillPoints;
        Need(g.IrisReturnCanFile&&g.FileIrisReturn()=="Round trip filed"&&g.MissionSkillPoints==pts&&g.tracking==0,"actual fifth local completed personal round trip and no bonus");
        g.RestoreIrisReturn();Need(g.IrisReturnDiscovered&&!g.IrisReturnActive&&g.FileIrisReturn()=="Round trip already filed","durable fifth history");
        Console.WriteLine("Iris personal round trip: actual paid delivery, remote return excluded, locally witnessed completed safe return and fifth historical record passed");
        Console.WriteLine("Iris a road for everyone: actual remote delivery excluded, real local paid delivery observed, local Iris report and no extra stock passed");

        var lost=Prepare();lost.AuditIris.hp=0;lost.Progress();Need(lost.irisExitStatus==Expedition.IrisExitLost&&!lost.IrisExitActive&&lost.tracking==0,"death before filing records loss");
        Console.WriteLine("Iris exit walk: original audit and actual courier then genuine named Follow, real partner movement through Outfitters shutter and public doors, safe exterior report and no extra stock or reward passed");
    }
}
