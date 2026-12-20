using System;
using Greywood;
public static class MorningMistChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Morning mist: "+why);}
    public static void Run()
    {
        var g=new Expedition{X=-124,Z=63,Open=true,scares=false,minutes=385,silence=999};
        g.enemies.Clear();g.obstacles.Clear();
        Need(g.Mist>.85f&&g.MistAt(-45,-60)>.5f&&g.MistAt(0,0)==0,"local dawn mist");
        var e=new Infected(9941,-130,63);g.enemies.Add(e);g.Think(.05f,false);
        Need(e.intent==Intent.Idle,"mist reduces standing sight");
        g.Noise(g.X,g.Z,12,"alarm");Need(e.intent==Intent.Investigate,"sound still carries");
        g.minutes=780;e.intent=Intent.Idle;
        Need(g.Mist==0&&g.MistSight(e.x,e.z)==1,"midday clears mist");
        g.Think(.05f,false);Need(e.intent==Intent.Hunt,"clear air restores perception");
        g.minutes=385;g.level=1;Need(g.Mist==0,"no fog indoors upstairs");
        Console.WriteLine("Morning mist: local dawn weather, visual-perception range, clear-day recovery, sound and indoor rules passed");
    }
}

