using System;
using Greywood;
public static class InfectedGazeChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Infected gaze: "+why);}
    static (Expedition g,Infected e) Setup(float dx,float dz)
    {
        var g=new Expedition{X=30+dx,Z=25+dz,Open=true,scares=false,minutes=780};
        g.enemies.Clear();g.obstacles.Clear();
        var e=new Infected(9105,30,25){gazeX=1,gazeZ=0};g.enemies.Add(e);
        return (g,e);
    }
    public static void Run()
    {
        var (g,e)=Setup(-2.9f,0);g.Think(.05f,true);
        Need(e.intent==Intent.Idle,"quiet rear approach not detected at full sight range");
        e.FaceCue(-1,0);g.Think(.05f,true);Need(e.intent==Intent.Hunt,"front-facing silhouette detected");
        (g,e)=Setup(-2.9f,0);g.Think(.05f,false);Need(e.intent==Intent.Hunt,"standing exposure retains normal threat");
        (g,e)=Setup(-1.4f,0);g.Think(.05f,true);Need(e.intent==Intent.Hunt,"close rear approach still dangerous");
        (g,e)=Setup(0,2.3f);g.Think(.05f,true);Need(e.intent==Intent.Hunt,"peripheral motion noticed nearby");
        (g,e)=Setup(0,3.0f);g.Think(.05f,true);Need(e.intent==Intent.Idle,"far peripheral crouch not magically seen");
        (g,e)=Setup(-3,0);g.Noise(32,25,18,"alarm");Need(e.gazeX>.9f&&e.intent==Intent.Investigate,"accepted sound turns gaze to source");
        g.Noise(29,25,30,"gun");Need(e.gazeX<-.9f,"stronger cue changes attention direction");
        g.Think(.05f,true);Need(e.intent==Intent.Hunt,"turn toward sound exposes crouched player");
        (g,e)=Setup(-3,0);g.flashlight=true;g.Think(.05f,true);Need(e.intent==Intent.Hunt,"flashlight defeats rear stealth");
        Console.WriteLine("Infected gaze: front, rear, peripheral, proximity, standing exposure, sound and light passed");
    }
}

