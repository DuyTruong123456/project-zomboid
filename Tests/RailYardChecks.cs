using System;
using Greywood;
public static class RailYardChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Rail freight: "+msg);}
    static Expedition Start(bool scares=false)
    {
        var g=new Expedition{scares=scares,silence=999,minutes=750,Done=true};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Travel(0);}
    static void Use(Expedition g,Fitting o,string action)
    {
        float x=o.X,z=o.Z-.65f;
        if(o.X>o.house.x+o.house.w-1.5f){x=o.X-.75f;z=o.Z;}
        if(o.X<o.house.x-o.house.w+1.5f){x=o.X+.75f;z=o.Z;}
        At(g,x,z);g.Act(o,action);
    }
    public static void Run()
    {
        var g=Start();Need(g.StartFieldLead(Expedition.RailLead),"fifth lead accepted at shelter");
        var h=g.ByKey(RailYard.Id);Need(h.name=="Rail workshop"&&h.x==RailYard.X&&h.z==RailYard.Z,"stable rail location");
        var signal=g.RailSignal;var cache=h.items.Find(o=>o.id==RailYard.Cache);var main=h.Find(Fixture.Panel);
        Need(signal!=null&&signal.state.broken&&cache.state.locked&&!h.Power,"unpowered, sealed reserve");
        g.bag.Add(Item.Parts);
        Use(g,signal,"Test freight signal");Need(!g.SignalReady&&g.bag.Count(Item.Parts)==1,"manifest required, no lost part");
        Use(g,h.Find(Fixture.Note),"Inspect");Need(g.freightManifestRead&&g.fieldLeadStep==1,"manifest advances lead");
        Use(g,signal,"Test freight signal");Need(!g.SignalReady&&g.bag.Count(Item.Parts)==1,"power prerequisite");
        Use(g,main,"Switch on");Use(g,signal,"Test freight signal");
        Need(g.SignalLive&&g.bag.Count(Item.Parts)==0&&g.fieldLeadStep==2&&g.SkillXP(PlayerSkill.Workshop)==1,"repair uses scrap once and earns skill");
        Use(g,cache,"Release");Need(!cache.state.locked&&cache.state.stock==2,"finite cache opens");
        Use(g,cache,"Search");g.Travel(4);Use(g,cache,"Take");Use(g,cache,"Take");
        Need(g.bag.Count(Item.Fuel)==2&&cache.state.stock==0,"actual fuel taken once");
        Use(g,cache,"Inspect");Need(g.FieldLeadReady&&!g.TurnInFieldLead(),"inspect then return");
        At(g,0,0);Need(g.TurnInFieldLead()&&g.locker.Count(Item.Fuel)==2&&!g.TurnInFieldLead(),"one report reward");
        g.day++;Need(g.StartFieldLead(Expedition.RailLead),"later replay available");
        Use(g,h.Find(Fixture.Note),"Inspect");Use(g,main,"Switch off");
        Use(g,signal,"Test freight signal");Need(!g.SignalLive&&g.fieldLeadStep==1,"no test while power cut");
        Use(g,main,"Switch on");Use(g,signal,"Test freight signal");Need(g.fieldLeadStep==2&&g.bag.Count(Item.Parts)==0,"repeat tests don't require another part");
        Use(g,cache,"Inspect");At(g,0,0);
        Need(g.TurnInFieldLead()&&g.locker.Count(Item.Fuel)==4&&cache.state.stock==0,"repeat report doesn't refill crate");
        g=Start(true);At(g,RailYard.X-17,RailYard.Z-17);
        Need(g.surveyed.Contains(RailYard.Encounter),"safe-distance yard encounter started");
        Need(g.enemies.FindAll(e=>e.id>=RailYard.First&&e.id<RailYard.First+3).Count==3,"bounded trio");
        foreach(var e in g.enemies)if(e.id>=RailYard.First&&e.id<RailYard.First+3)Need(g.Range(e.x,e.z)>=12,"distant spawn");
        g.enemies.RemoveAll(e=>e.id>=RailYard.First&&e.id<RailYard.First+3);g.Travel(0);
        Need(!g.enemies.Exists(e=>e.id>=RailYard.First&&e.id<RailYard.First+3),"no duplicate encounter");
        At(g,RailYard.TrackX-3,RailYard.WagonZ);
        Need(g.obstacles.Exists(b=>b.Overlaps(RailYard.TrackX,RailYard.WagonZ)),"boxcar is a physical obstacle");
        Console.WriteLine("Rail freight: powered manifest puzzle, paid signal repair, finite fuel, fifth lead replay, bounded trio and physical yard passed");
    }
}
