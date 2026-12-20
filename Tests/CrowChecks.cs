using System;
using Greywood;
public static class CrowChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Crow roosts: "+msg);}
    static Expedition At(int i,float offset=8)
    {
        var a=CrowRoosts.All[i];var g=new Expedition{X=a.x+offset,Z=a.z,day=1,minutes=750,scares=false};
        for(int n=0;n<9;n++)g.explored.Add(n);
        g.enemies.Clear();g.Refresh(true);g.Travel(0);return g;
    }
    public static void Run()
    {
        for(int i=0;i<CrowRoosts.All.Length;i++)
        {
            var a=CrowRoosts.All[i];var g=At(i,0);
            Need(g.inside==null && !g.Raining && g.CrowPerched(i),"open daylight roost at "+a.name);
            g.Think(.05f,false);
            Need(g.CrowFlight(i)>0,"nearby survivor scatters "+a.name);
        }
        var q=At(0);var home=CrowRoosts.All[0];int calls=0;
        q.Sound=(key,x,z)=>{if(key=="crow")calls++;};
        q.obstacles.Clear();
        q.Noise(home.x+5,home.z,2,"step");
        Need(q.CrowPerched(0),"ordinary quiet movement doesn't scatter birds");
        q.Noise(home.x+5,home.z,13,"step");
        Need(q.CrowFlight(0)>2.5f && q.CrowHeading(0).x<-.9f && calls==1,"flight points away from strong noise");
        q.Noise(home.x+5,home.z,28,"gun");Need(calls==1,"one call per flight");
        q.X=home.x+4;
        for(int j=0;j<500;j++)q.Think(.05f,false);
        Need(!q.CrowPerched(0),"never respawns beside the player");
        q.X=home.x+9;
        for(int j=0;j<500;j++)q.Think(.05f,false);
        Need(q.CrowPerched(0),"returns after safe quiet interval");
        var e=new Infected(909,home.x-1.2f,home.z){stagger=50,cooldown=50};q.enemies.Add(e);
        q.Think(.05f,false);
        Need(q.CrowFlight(0)>2.5f && q.CrowHeading(0).x>.9f && calls==2,"approaching infected gives indirect warning");
        q=At(1);home=CrowRoosts.All[1];q.obstacles.Clear();
        q.obstacles.Add(new Block(home.x+2,home.z,.4f,4));
        q.Noise(home.x+4,home.z,13,"step");
        Need(q.CrowPerched(1),"wall blocks moderate stimulus");
        q.Noise(home.x+4,home.z,28,"gun");
        Need(q.CrowFlight(1)>2.5f,"big sound carries");
        q=At(0);q.minutes=450;q.Noise(q.X,q.Z,30,"gun");Need(q.CrowFlight(0)==0&&!q.CrowPerched(0),"birds shelter during rain");
        q.minutes=1185;q.Noise(q.X,q.Z,30,"gun");Need(!q.CrowPerched(0),"no birds at midnight");
        Console.WriteLine("Crow roosts: four locations, proximity, noise, wall cover, flock recovery and infected cues passed");
    }
}
