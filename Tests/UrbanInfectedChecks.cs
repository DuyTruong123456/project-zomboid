using System;
using Greywood;
public static class UrbanInfectedChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Urban infected: "+msg);}
    static Expedition Arena()
    {
        var g=new Expedition{X=0,Z=0,Open=true,minutes=750,scares=false};
        g.enemies.Clear();g.obstacles.Clear();return g;
    }
    static void Tick(Expedition g,int n){for(int i=0;i<n;i++)g.Think(.05f,false);}
    public static void Run()
    {
        var g=Arena();var patient=Infected.Wild(901,6,0,InfectedVariant.WardDrifter);g.enemies.Add(patient);
        g.Think(.05f,false);
        Need(patient.Rushing&&patient.WildSpeed>2.5f&&patient.intent==Intent.Hunt&&patient.x<5.90f,"clear first sight causes short rush");
        g.X=-10;Tick(g,27);
        Need(!patient.Rushing&&patient.WildSpeed<1&&patient.rushDelay>4,"burst naturally expires");
        g.X=patient.x-4;g.Z=patient.z;patient.intent=Intent.Idle;g.Think(.05f,false);
        Need(!patient.Rushing&&patient.intent==Intent.Hunt,"no immediate repeat rush");
        patient.stagger=8;Tick(g,140);patient.stagger=0;patient.intent=Intent.Idle;
        g.X=patient.x-4;g.Z=patient.z;g.Think(.05f,false);
        Need(patient.Rushing,"can rush again after cooldown and fresh sighting");
        g=Arena();var listener=Infected.Wild(902,5.2f,0,InfectedVariant.Listener);
        var classic=new Infected(903,5.2f,1);g.enemies.Add(listener);g.enemies.Add(classic);
        g.Noise(0,0,4,"step");
        Need(listener.intent==Intent.Investigate&&classic.intent==Intent.Idle,"listener notices quieter distant step");
        listener.intent=Intent.Idle;g.obstacles.Add(new Block(2.5f,0,.3f,3));
        g.Noise(0,0,4,"step");Need(listener.intent==Intent.Idle,"a solid wall reduces even enhanced hearing");
        g=Arena();listener=Infected.Wild(904,6,0,InfectedVariant.Listener);g.enemies.Add(listener);
        g.Think(.05f,false);Need(listener.intent==Intent.Idle,"reduced visual range");
        listener.x=3.5f;g.Think(.05f,false);Need(listener.intent==Intent.Hunt,"close clear sight still triggers pursuit");
        g=new Expedition{minutes=750,scares=true,silence=999};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);
        var ward=g.ByKey(Parcel.WardFloor);g.level=ward.id;g.X=ward.x;g.Z=ward.z-ward.d+1.2f;
        g.Refresh(true);g.Travel(0);
        var occupant=g.enemies.Find(e=>e.id==3000+ward.id);
        Need(occupant!=null&&occupant.variant==InfectedVariant.WardDrifter&&g.Range(occupant.x,occupant.z)>3.6f,"real ward occupant safely replaced");
        var p=g.ByKey(Parcel.PoliceFloor);g.level=p.id;g.X=p.x;g.Z=p.z-2;
        g.Refresh(true);g.Travel(0);
        Need(g.enemies.Exists(e=>e.id==Parcel.PolicePrisoner&&e.variant==InfectedVariant.Listener),"actual holding detainee is listener");
        Need(g.enemies.Exists(e=>e.id==Parcel.PoliceOfficer&&e.armored&&e.brute),"existing officer remains");
        Console.WriteLine("Urban infected: bounded rush, cooldown, hearing versus sight, wall attenuation, contextual ward and police variants passed");
    }
}
