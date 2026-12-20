using System;
using Greywood;
public static class NightProcessionChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Night procession: "+why);}
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static Expedition Start()
    {
        var g=new Expedition{scares=true,silence=999,minutes=1100};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);return g;
    }
    public static void Run()
    {
        var g=Start();g.minutes=780;At(g,60,51);Need(g.ProcessionAlive(0)==0,"no midday procession");
        g.minutes=1100;g.Travel(0);Need(g.ProcessionAlive(0)==5&&g.processionDay[0]==g.day,"Mercy group spawns at dusk");
        foreach(var e in g.enemies)if(NightProcession.Group(e.id)==0)
            Need(e.procession&&e.intent==Intent.Roam&&g.Range(e.x,e.z)>14&&g.Range(e.x,e.z)<30,"actual offscreen positions");
        var lead=g.enemies.Find(e=>e.id==NightProcession.Routes[0].first);
        var x=lead.x;var z=lead.z;
        for(int i=0;i<22;i++)g.Think(.05f,true);
        Need(lead.intent==Intent.Roam&&Expedition.Distance(x,z,lead.x,lead.z)>.6f,"group physically follows road");
        g.Noise(lead.x+1,lead.z,20,"alarm");Need(lead.intent==Intent.Investigate&&lead.procession,"sound interrupts route");
        lead.intent=Intent.Idle;lead.memory=0;g.Think(.05f,true);Need(lead.intent==Intent.Roam,"resumes after distraction");
        for(int i=0;i<15;i++)g.Travel(0);
        Need(g.ProcessionAlive(0)==5,"no same-day duplication");
        g.day++;g.Travel(0);Need(g.ProcessionAlive(0)==5,"living group prevents daily replacement");
        At(g,-15,-95);Need(g.ProcessionAlive(1)==5&&g.processionDay[1]==g.day,"separate police group");
        foreach(var e in g.enemies)if(NightProcession.Group(e.id)==0){e.hp=0;e.intent=Intent.Dead;e.x=-200;e.z=0;}
        g.day++;At(g,60,51);Need(g.ProcessionAlive(0)==5 && g.enemies.FindAll(e=>NightProcession.Group(e.id)==0).Count==5,"offscreen dead group replaced once on later day");
        Console.WriteLine("Night procession: safe spawn, actual roaming, interruption, resumption, both routes and bounded daily replacement passed");
    }
}

