using System;
using Greywood;
public static class NightShadeChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Night Shade: "+why);}
    static (Expedition g,Infected e) Setup()
    {
        var g=new Expedition{X=30,Z=25,Open=true,scares=false,minutes=1230,silence=999,FaceX=1,FaceZ=0,flashlight=true,battery=100};
        g.enemies.Clear();g.obstacles.Clear();
        var e=Infected.Wild(16470,34,25,InfectedVariant.Shade);g.enemies.Add(e);return(g,e);
    }
    public static void Run()
    {
        var (g,e)=Setup();g.Think(.05f,false);
        Need(e.ShadeShield&&e.x>34&&e.shadeCooldown>4&&e.intent==Intent.Hunt,"direct light causes actual brief retreat");
        for(int i=0;i<17;i++)g.Think(.05f,false);
        Need(!e.ShadeShield&&e.shadeCooldown>3,"no stun lock");
        g.flashlight=false;g.FaceX=-1;e.x=34;e.z=25;e.intent=Intent.Hunt;g.Think(.05f,false);
        Need(e.shadeProwl&&e.WildSpeed>2.5f&&e.x<34,"dark pursuer rushes when player looks away");
        (g,e)=Setup();g.obstacles.Add(new Block(32,25,.2f,3));g.Think(.05f,false);
        Need(!e.ShadeShield,"beam cannot pass wall");
        (g,e)=Setup();g.minutes=780;g.Think(.05f,false);Need(!e.ShadeShield&&!e.shadeProwl,"daylight behavior distinct");
        g=new Expedition{X=-98,Z=72,scares=true,silence=999,minutes=1230};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.Refresh(true);g.Travel(0);
        e=g.enemies.Find(a=>a.id==16470);
        Need(e!=null&&e.variant==InfectedVariant.Shade&&g.Range(e.x,e.z)>13,"woodland Shade starts offscreen: "+(g.inside?.name??"outside")+" range "+g.Range(Reedwater.CabinX,Reedwater.CabinZ)+" events "+g.surveyed.Count);
        g.Travel(0);Need(g.enemies.FindAll(a=>a.id==16470).Count==1,"one-time night encounter");
        Console.WriteLine("Night Shade: directional light recoil, cooldown, dark pursuit, walls, daylight and bounded woodland encounter passed");
    }
}

