using System;
using Greywood;
public static class NightWatchChecks
{
    static void Need(bool ok,string what){if(!ok)throw new Exception("Night watch: "+what);}
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static void Step(Expedition g,int n,bool crouch=true){for(int i=0;i<n;i++)g.Step(0,0,false,crouch,false,.05f);}
    public static void Run()
    {
        var g=new Expedition{scares=false,Done=true,silence=999,minutes=1100};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        Need(g.StartFieldLead(Expedition.ReconLead),"sixth lead");
        Need(g.FieldLeadDestination(out float x,out float z)&&x==60&&z==51,"expected Mercy crossing");
        At(g,60,51);
        var a=new Infected(16450,59,57){stagger=999};var b=new Infected(16451,61,58){stagger=999};
        g.enemies.Add(a);g.enemies.Add(b);
        Step(g,65,false);Need(!g.FieldLeadReady&&g.WatchProgress==0,"standing cannot survey");
        Step(g,20);Need(g.WatchProgress>.2f,"actual continuous crouch sighting");
        g.flashlight=true;Step(g,1);Need(g.WatchProgress==0,"flashlight interrupts");
        g.flashlight=false;Step(g,20);g.Step(1,0,false,true,false,.05f);Need(g.WatchProgress==0,"movement interrupts");
        At(g,60,51);b.intent=Intent.Hunt;Step(g,65);Need(!g.FieldLeadReady,"hunting member not a quiet observation");
        b.intent=Intent.Idle;b.hp=0;Step(g,65);Need(!g.FieldLeadReady,"one living member not enough");
        b.hp=65;b.intent=Intent.Idle;Step(g,63);Need(g.FieldLeadReady&&!g.TurnInFieldLead(),"both observed, return needed");
        At(g,0,0);int ammo=g.locker.Count(Item.Ammo);
        Need(g.TurnInFieldLead()&&g.locker.Count(Item.Ammo)==ammo+6&&!g.StartFieldLead(Expedition.ReconLead),"actual daily reward only once");
        g.day++;Need(g.StartFieldLead(Expedition.ReconLead),"later report");
        g.enemies.Clear();At(g,-15,-95);
        g.enemies.Add(new Infected(16460,-9,-96){stagger=999});g.enemies.Add(new Infected(16461,-8,-94){stagger=999});
        Step(g,63);Need(g.FieldLeadReady,"police route eligible too");
        Console.WriteLine("Night watch: both routes, continuous crouch observation, interruptions, shelter report and daily reward passed");
    }
}
