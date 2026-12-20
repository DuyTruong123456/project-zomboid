using System;
using Greywood;

public static class FieldLeadChecks
{
    static void Need(bool value,string what)
    {
        if(!value)throw new Exception("Field lead: "+what);
    }
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,Kit=true,Done=true,minutes=737};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z,int level=0)
    {
        g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
        g.Refresh(true);g.Travel(0);g.Progress();
    }
    static void Use(Expedition g,Fitting x,string verb)
    {
        Need(x!=null,"fixture exists");At(g,x.X,x.Z-.65f,x.house.Level);g.Act(x,verb);g.Progress();
    }
    public static void Run()
    {
        var g=Start();g.Done=false;Need(!g.StartFieldLead(1),"first supply run gate");g.Done=true;
        Need(g.StartFieldLead(Expedition.RangerLead),"take ranger lead from shelter");
        var note=g.ByKey(Reedwater.Cabin).Find(Fixture.Note);
        Use(g,note,"Inspect");Need(g.fieldLeadStep==0,"cabin note cannot skip survey");
        At(g,Reedwater.PierStart+.48f,Reedwater.Z);
        Need(g.fieldLeadStep==1,"reach the far boardwalk");
        Use(g,note,"Inspect");Need(g.FieldLeadReady && !g.TurnInFieldLead(),"report requires return to shelter");
        At(g,0,0);
        g.locker.limit=1;Need(!g.TurnInFieldLead() && g.FieldLeadReady,"no room leaves reward pending");g.locker.limit=90;
        Need(g.TurnInFieldLead() && g.locker.Count(Item.Wood)==2 && !g.TurnInFieldLead(),"single delivery to locker");
        Need(!g.StartFieldLead(1),"no repeat payout on same day");
        g.day++;Need(g.StartFieldLead(1) && g.LeaveFieldLead(),"available later with voluntary stop");
        Need(g.StartFieldLead(Expedition.MercyLead),"take Mercy lead");
        var floor=g.ByKey(Parcel.WardFloor);
        Use(g,floor.Find(Fixture.Note),"Inspect");Need(!g.FieldLeadReady,"ward note needs pharmacy opened");
        Use(g,g.ByKey(Parcel.Mercy).Find(Fixture.Note),"Inspect");
        Use(g,floor.Find(Fixture.Panel),"Switch on");
        Use(g,floor.Find(Fixture.Medicine),"Release");
        Need(g.pharmacyOpened&&!g.FieldLeadReady,"release needed but not a completed report");
        Use(g,floor.Find(Fixture.Note),"Inspect");Need(g.FieldLeadReady,"copy Mercy log");
        At(g,0,0);Need(g.TurnInFieldLead() && g.locker.Count(Item.Bandage)==2,"Mercy reward");
        Need(g.StartFieldLead(Expedition.DispatchLead),"take dispatch lead");
        Use(g,g.ByKey(Parcel.FireStation).Find(Fixture.Note),"Inspect");
        Need(g.fieldLeadStep==0,"cannot skip the dispatch broadcast");
        var police=g.ByKey(Parcel.PoliceFloor);
        Use(g,police.Find(Fixture.Radio),"Broadcast");
        Need(g.fieldLeadStep==0,"unpowered radio cannot complete the dispatch step");
        Use(g,police.Find(Fixture.Panel),"Switch on");
        Use(g,police.Find(Fixture.Radio),"Broadcast");
        Need(g.fieldLeadStep==1,"dispatch co-ordinates reported");
        Use(g,g.ByKey(Parcel.FireStation).Find(Fixture.Note),"Inspect");Need(g.FieldLeadReady,"fire crew log confirms dispatch");
        At(g,0,0);Need(g.TurnInFieldLead() && g.locker.Count(Item.Parts)==2,"dispatch reward");
        Console.WriteLine("All 3 field lead loops passed: boardwalk + ranger note, Mercy pharmacy + log, police broadcast + fire crew; rewards and replay guards");
    }
}

