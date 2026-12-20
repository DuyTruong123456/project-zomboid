using System;
using Greywood;
public static class MireCrawlerChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Mire crawler: "+why);}
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static (Expedition g,Infected e) Pad(float x,float z)
    {
        var g=new Expedition{X=x+3,Z=z,scares=false,minutes=750,silence=999};g.enemies.Clear();g.obstacles.Clear();
        var e=Infected.Wild(16036,x,z,InfectedVariant.MireCrawler);e.injury=Affliction.Normal;e.intent=Intent.Hunt;
        g.enemies.Add(e);return(g,e);
    }
    public static void Run()
    {
        var g=new Expedition{scares=true,minutes=750,silence=999};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,-120,63);var m=g.enemies.Find(e=>e.id==16036);
        Need(m!=null&&m.variant==InfectedVariant.MireCrawler&&m.crawler&&m.Hidden&&m.MireInShallows&&g.Range(m.x,m.z)>13,"actual safe reed-bed spawn");
        Need(Reedwater.Shore(m.x,m.z)>Reedwater.DeepEdge,"not deep water");
        g.Travel(0);Need(g.enemies.FindAll(e=>e.id==16036).Count==1,"no second spawn");
        float wx=Reedwater.X,wz=Reedwater.Z-6.25f;
        var (wet,e)=Pad(wx,wz);Need(e.MireInShallows,"test shallow location");float old=e.x;wet.Think(.05f,false);float shallow=e.x-old;
        var (dry,d)=Pad(-120,63);Need(!d.MireInShallows,"test dry location");old=d.x;dry.Think(.05f,false);float land=d.x-old;
        Need(shallow>land*2&&land>0,"actual faster crawling in shallows");
        wet.X=wx;wet.Z=wz;wet.Energy=1;e.x=wx+.8f;e.z=wz;e.wind=.03f;e.aimX=-1;e.aimZ=0;e.cooldown=0;
        wet.Think(.05f,false);Need(wet.ShoreWading&&wet.Energy<.9f&&wet.health<100,"water bite has actual stamina cost");
        var pool=new Expedition{X=-120,Z=63,scares=false,minutes=750,silence=999};pool.enemies.Clear();pool.Refresh(true);
        var deep=Infected.Wild(16036,wx,wz,InfectedVariant.MireCrawler);deep.injury=Affliction.Normal;deep.intent=Intent.Investigate;deep.tx=Reedwater.X;deep.tz=Reedwater.Z;deep.memory=8;pool.enemies.Add(deep);
        for(int n=0;n<120;n++){pool.Think(.05f,true);Need(Reedwater.Shore(deep.x,deep.z)>=Reedwater.DeepEdge-.05f||Reedwater.Pier(deep.x,deep.z),"deep water still blocks crawler");}
        Console.WriteLine("Mire crawler: bounded reed-bed spawn, real water/land movement and shallow-water bite passed");
    }
}

