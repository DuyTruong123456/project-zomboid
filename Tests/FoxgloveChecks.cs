using System;
using Greywood;
public static class FoxgloveChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Foxglove campsite: "+msg);}
    static Expedition Start(bool scares=false)
    {
        var g=new Expedition{scares=scares,silence=999,minutes=450,Done=true};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Travel(0);}
    static void Use(Expedition g,Fitting o,string action)
    {
        float x=o.X,z=o.Z-.68f;
        if(o.X>o.house.x+o.house.w-1.5f){x=o.X-.75f;z=o.Z;}
        if(o.X<o.house.x-o.house.w+1.5f){x=o.X+.70f;z=o.Z;}
        At(g,x,z);g.Act(o,action);
    }
    public static void Run()
    {
        var g=Start();Need(g.StartFieldLead(Expedition.FoxgloveLead),"fourth lead at shelter");
        var h=g.ByKey(Foxglove.Hut);var cache=h.items.Find(o=>o.id==Foxglove.Cache);
        var ranger=g.ByKey(Reedwater.Cabin).Find(Fixture.Note);
        Need(h.name=="Foxglove campsite"&&cache.state.locked,"new hut and secured finite cache");
        Use(g,ranger,"Inspect");Need(g.fieldLeadStep==0,"must start at campground");
        Use(g,cache,"Release");Need(cache.state.locked,"log required for cache access");
        Use(g,h.Find(Fixture.Note),"Inspect");Need(g.foxgloveBriefed&&g.fieldLeadStep==1,"local note advances report and provides cache code");
        Use(g,cache,"Release");Need(!cache.state.locked&&cache.state.stock==2,"valid release, finite stock");
        Use(g,cache,"Search");g.Travel(4);Use(g,cache,"Take");Use(g,cache,"Take");Need(g.bag.Count(Item.Kit)==2&&cache.state.stock==0,"first-aid cache taken once");
        Use(g,ranger,"Inspect");Need(g.FieldLeadReady&&!g.TurnInFieldLead(),"compare ranger note, must return");
        At(g,0,0);Need(g.TurnInFieldLead()&&g.locker.Count(Item.Cell)==2&&!g.TurnInFieldLead(),"daily one-time reward");
        g.day++;Need(g.StartFieldLead(Expedition.FoxgloveLead),"lead renews later");
        Use(g,h.Find(Fixture.Note),"Inspect");Use(g,ranger,"Inspect");At(g,0,0);
        Need(g.TurnInFieldLead()&&g.locker.Count(Item.Cell)==4&&cache.state.stock==0,"report repeat never restocks finite cache");
        g=Start();At(g,Foxglove.TentX,Foxglove.TentZ);
        Need(g.RainCover&&g.inside==null&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)),"actual open tent shelter accessible");
        g.wetness=75;g.Advance(20);Need(g.wetness<68,"tent keeps rain out");
        At(g,Foxglove.TarpX,Foxglove.TarpZ);Need(g.RainCover&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)),"walkable rainfly shelter");
        g=Start(true);At(g,Foxglove.X+18,Foxglove.Z-17);
        Need(g.surveyed.Contains(Foxglove.Encounter),"safely distant encounter activation");
        Need(g.enemies.FindAll(e=>e.id==Foxglove.First||e.id==Foxglove.First+1).Count==2,"only bounded local pair");
        g.enemies.RemoveAll(e=>e.id==Foxglove.First||e.id==Foxglove.First+1);
        g.Travel(0);Need(!g.enemies.Exists(e=>e.id==Foxglove.First||e.id==Foxglove.First+1),"no duplicate on revisit");
        Console.WriteLine("Foxglove campsite: secured finite supplies, fourth field lead, tent cover, distant encounter and no respawn passed");
    }
}
