using System;
using Greywood;

public static class FieldBehaviorChecks
{
    static void Need(bool valid,string why){if(!valid)throw new Exception("Field behavior: "+why);}
    static Expedition Empty()
    {
        var g=new Expedition{X=30,Z=25,Open=true,scares=false,minutes=780};
        g.enemies.Clear();g.obstacles.Clear();return g;
    }
    public static void Run()
    {
        var g=Empty();
        var e=new Infected(9100,42,25);g.enemies.Add(e);
        g.Noise(44,25,30,"gun");
        Need(e.intent==Intent.Investigate&&e.tx==44,"loud cue followed");
        g.Noise(42.6f,25,4,"step");
        Need(e.tx==44,"quiet cue cannot replace a fresh loud cue");
        g.Noise(41.9f,25,32,"gun");
        Need(e.tx==41.9f,"a substantially clearer cue redirects the search");
        g=Empty();e=new Infected(9101,32,25);g.enemies.Add(e);
        g.Think(.05f,false);
        Need(e.intent==Intent.Hunt&&e.tx==30,"first sighting recorded");
        g.Z=38;
        g.Think(.05f,false);
        Need(e.sweeping&&e.intent==Intent.Search&&e.sweepX==30&&e.sweepZ==25,"search goes to last seen position, not hidden player");
        bool listened=false,probed=false;
        for(int i=0;i<110;i++)
        {
            g.Think(.05f,false);listened|=e.listenTime>0;probed|=e.sweepProbe>0;
            Need(!(e.tx==g.X&&e.tz==g.Z),"no tracking through cover");
        }
        Need(listened&&probed&&e.intent==Intent.Idle,"investigates with a pause and local sweep, then disengages");

        g=Empty();g.day=1;g.minutes=450;
        var indoors=new Infected(9102,38,25);
        g.enemies.Add(indoors);g.Noise(34.3f,25,4,"step");
        Need(indoors.intent==Intent.Idle,"rain masks marginal outdoor footsteps");
        g.Noise(34.3f,25,18,"alarm");Need(indoors.intent==Intent.Investigate,"rain does not mask a strong noise nearby");
        Console.WriteLine("Field behavior: priority hearing, bounded local search and rain masking passed");
    }
}

