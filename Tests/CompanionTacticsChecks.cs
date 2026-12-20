using System;
using Greywood;
public static class CompanionTacticsChecks
{
    static void Need(bool v,string message){if(!v)throw new Exception("Companion tactics: "+message);}
    static Expedition Lane(float x,float z)
    {
        var g=new Expedition{X=x,Z=z,Open=true,scares=false,minutes=746};
        g.enemies.Clear();g.Refresh(true);g.obstacles.Clear();return g;
    }
    static Resident Setup(Expedition g,float x,float z,bool team,Order order=Order.Follow)
    {
        var p=g.camp.people[1];p.x=x;p.z=z;p.level=0;p.joined=p.seen=p.armed=true;
        p.team=team;p.order=order;p.pistol=true;p.ammo=5;p.job=Duty.Guard;
        return p;
    }
    public static void Run()
    {
        var g=Lane(8,20);
        var p=Setup(g,8,18,true,Order.Hold);
        g.enemies.Add(new Infected(100,8,23.5f));
        g.Step(0,0,false,false,false,.03f);
        Need(p.ammo==5 && p.activity.StartsWith("Holding fire"),"hold-position shooter does not fire through the player");
        g.X=9.64f;
        g.Step(0,0,false,false,false,.03f);
        Need(p.ammo==4,"shooter fires after the lane clears");
        g=Lane(8,20);
        p=Setup(g,8,18,true,Order.Follow);
        g.enemies.Add(new Infected(100,8,23.5f));
        g.Step(0,0,false,false,false,.03f);
        Need(p.ammo==5 && p.activity=="Changing firing lane" && Math.Abs(p.x-8)>.01f,"companion flanks by a safe step instead of shooting through ally");
        g=Lane(8,20);
        p=Setup(g,8.7f,20,true,Order.Avoid);
        g.enemies.Add(new Infected(100,10.1f,20));
        g.obstacles.Add(new Block(8.02f,20,.45f,1.2f));
        g.Step(0,0,false,false,false,.05f);
        Need(p.activity=="Retreating" && Math.Abs(p.z-20)>.009f,"cornered companion finds a clear diagonal escape");
        g=Lane(17,2);
        p=Setup(g,19,2,false);
        g.enemies.Add(new Infected(100,24.2f,2));
        g.Step(0,0,false,false,false,.04f);
        Need(p.activity=="Returning to the watch post" && p.x<18.99f && p.ammo==5,"guard returns to the watch line instead of chasing away from base");
        Console.WriteLine("Companion tactics: friendly lanes, flanking, corner retreat, and watch post discipline passed");
    }
}
