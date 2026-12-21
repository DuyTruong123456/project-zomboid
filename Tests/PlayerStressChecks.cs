using System;
using Greywood;
public static class PlayerStressChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Player stress: "+why);}
    public static Expedition Fresh(float x=5.2f,float z=-1)
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,x,z);return g;
    }
    public static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
    public static Infected Pursuer(Expedition g)
    {
        var e=new Infected(9910,11,-1){intent=Intent.Hunt,quarry=-1,tx=g.X,tz=g.Z};
        g.enemies.Add(e);return e;
    }
    public static void Run()
    {
        var g=Fresh();var e=Pursuer(g);Need(g.VisibleAt(e.x,e.z)&&g.VisualClear(g.X,g.Z,e.x,e.z),"actual visible pursuit fixture");
        g.Advance(20);Need(g.playerStress>12&&g.stressPursuitMinutes==12,"visible known pursuit raises stress");
        float initial=g.playerStress;At(g,0,0);Need(!g.VisualClear(g.X,g.Z,e.x,e.z),"real shelter wall blocks pursuit");
        g.Advance(6);Need(g.playerStress<initial&&g.playerStress>initial-1&&g.stressPursuitMinutes==6,"known pursuit only lingers; no unseen gain");
        float hidden=g.playerStress;g.Advance(30);Need(g.playerStress<hidden-8&&g.stressPursuitMinutes==0,"calm recovery after known pursuit");
        g=Fresh();g.enemies.Add(new Infected(9911,6.5f,-1){injury=Affliction.Ambush});
        g.enemies.Add(new Infected(9912,6.7f,-1){level=449});
        g.enemies.Add(new Infected(9913,7,-1){zooHealthy=true});g.enemies.Add(new Infected(9914,7.2f,-1){hp=0});
        g.enemies.Add(new Infected(9915,60,60){intent=Intent.Hunt,quarry=-1});
        g.Advance(25);Need(g.playerStress==0&&g.stressPursuitMinutes==0,"hidden, other-floor, harmless, dead and distant threats do not affect stress");
        g=Fresh(0,0);e=Pursuer(g);g.Advance(25);Need(g.playerStress==0,"unseen pursuit behind actual closed shelter cannot cause fear");
        g=Fresh();g.minutes=1200;g.flashlight=false;Pursuer(g);g.Advance(5);Need(g.playerStress==0,"darkness-limited perception rejects distant invisible pursuit");
        g.flashlight=true;g.battery=60;g.FaceX=1;g.FaceZ=0;g.Advance(5);
        Need(g.playerStress>0,"actual directed flashlight reveals nearby threat");

        g=Fresh();var split=Fresh();Pursuer(g);Pursuer(split);g.Advance(25);for(int i=0;i<25;i++)split.Advance(1);
        Need(Math.Abs(g.playerStress-split.playerStress)<.02f,"time slice consistency for same perceived threats");
        g=Fresh(0,0);split=Fresh(0,0);g.playerStress=split.playerStress=80;g.stressPursuitMinutes=split.stressPursuitMinutes=12;
        g.Advance(30);for(int i=0;i<6;i++)split.Advance(5);
        Need(Math.Abs(g.playerStress-split.playerStress)<.02f&&g.stressPursuitMinutes==0,"exact known-pursuit and calm transition across time chunks");
        // Physical accepted bite, not a fabricated damage event or repeated cue.
        g=Fresh();g.Advance(.1f);e=new Infected(9910,g.X-.9f,g.Z){wind=.01f,aimX=1,aimZ=0};g.enemies.Add(e);
        g.Think(.03f,false);Need(g.health<100&&g.bleeding>0&&g.playerStress>5,"actual accepted infected bite raises stress immediately");
        float wounded=g.playerStress;g.Advance(.01f);Need(g.playerStress-wounded<.1f,"same bite not counted twice by sampler");
        g=Fresh(0,0);split=Fresh(0,0);g.playerStress=split.playerStress=60;
        var chair=g.shelter.Find(Fixture.Chair);At(g,chair.X,chair.Z-.8f);At(split,chair.X,chair.Z-.8f);
        g.Act(chair,"Rest");split.Advance(10);
        Need(g.playerStress<split.playerStress-2.5f&&g.Energy==1,"actual chair Rest faster calm recovery and original effect");
        g=Fresh();split=Fresh();g.playerStress=100;split.playerStress=0;g.Energy=split.Energy=.5f;
        g.Step(0,0,false,false,false,.05f);split.Step(0,0,false,false,false,.05f);
        Need(g.StressRecovery>=.8799f&&g.StressRecovery<1&&g.Energy>.5f&&g.Energy<split.Energy,"high stress modestly reduces actual passive stamina regeneration");
        g=Fresh();g.playerStress=float.NaN;g.stressPursuitMinutes=999;g.RestoreThreatStress();
        Need(g.playerStress==0&&g.stressPursuitMinutes==12,"safe clamp");
        Console.WriteLine("Player stress: actual visual pursuit, hidden/floor/harmless/distant exclusions, remembered calm decay, real bite, rest, time-slice invariance and modest stamina effect passed");
    }
}
