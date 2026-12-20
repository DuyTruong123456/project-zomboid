using System;
using Greywood;
public static class DistractionChecks
{
    static void Need(bool v,string s){if(!v)throw new Exception("Distraction: "+s);}
    static Expedition OpenPad()
    {
        var g=new Expedition{X=31,Z=21,Open=true,scares=false,minutes=780};
        g.obstacles.Clear();g.enemies.Clear();g.bag.Add(Item.Parts,3);return g;
    }
    public static void Run()
    {
        var g=OpenPad();
        var walker=new Infected(9900,45,21);
        g.enemies.Add(walker);string heard="";float soundX=0;
        g.Sound=(name,x,z)=>{if(name=="clatter" || name=="splash"){heard=name;soundX=x;}};
        Need(g.TossScrap(88,21)&&g.bag.Count(Item.Parts)==2,"clamped throw consumes exactly one scrap");
        Need(!g.TossScrap(88,21)&&walker.intent==Intent.Idle,"no double throw or instant target change");
        for(int i=0;i<33;i++)g.TickClock(1.0/60);
        Need(heard=="clatter"&&soundX>39&&soundX<40&&walker.intent==Intent.Investigate&&walker.tx==soundX,
            "sound came from actual reachable landing, not player");
        g=OpenPad();g.obstacles.Add(new Block(31.8f,21,.23f,2.7f));
        Need(!g.TossScrap(36,21)&&g.bag.Count(Item.Parts)==3,"a blocked close landing does not spend scrap");
        g=OpenPad();g.X=Reedwater.PierEnd+.5f;g.Z=Reedwater.Z-2.5f;
        heard="";g.Sound=(name,x,z)=>{heard=name;};
        Need(g.TossScrap(Reedwater.X+5,Reedwater.Z-2.5f),"can use water as a quieter target");
        for(int i=0;i<33;i++)g.TickClock(1.0/60);
        Need(heard=="splash","water landing produces a splash");
        Console.WriteLine("Distraction: one scrap, delayed landing-area cue, walls and quiet water passed");
    }
}

