using System;
using Greywood;

public static class CompanionFormationChecks
{
    static void Need(bool ok,string message){if(!ok)throw new Exception("Companion formation: "+message);}
    static Expedition Lane(float x=8,float z=20)
    {
        var g=new Expedition{X=x,Z=z,CameraX=x,CameraZ=z,FaceX=1,FaceZ=0,Open=true,scares=false,silence=999,minutes=746};
        g.enemies.Clear();g.Refresh(true);g.obstacles.Clear();g.local.Clear();g.nearby.Clear();return g;
    }
    static Resident Ally(Expedition g,int id,float x,float z,Order order=Order.Follow)
    {
        var p=g.camp.people[id];p.joined=p.seen=p.armed=p.team=true;p.escort=false;p.homeId=0;p.level=0;
        p.x=x;p.z=z;p.order=order;p.hunger=p.thirst=5;return p;
    }
    static void Step(Expedition g,int count,float right=0,float up=0)
    {for(int i=0;i<count;i++)g.Step(right,up,false,false,false,.05f);}
    static void FreeOfGeometry(Expedition g,Resident p)
    {foreach(var b in g.obstacles)Need(!b.Overlaps(p.x,p.z),"teammate never crosses wall or prop");}
    public static void Run()
    {
        // Two real roster slots with the same id parity used to share the same flank.
        var g=Lane();var a=Ally(g,0,9.1f,21.8f);var b=Ally(g,2,9.1f,18.2f);
        Step(g,100);
        Need(!g.CompanionSingleFile&&g.CompanionSlot(a)==0&&g.CompanionSlot(b)==1,"actual roster rank, not parity");
        float ax=0,az=0,bx=0,bz=0;Need(g.CompanionFormationGoal(a,out ax,out az)&&g.CompanionFormationGoal(b,out bx,out bz),"two distinct targets");
        Need(Expedition.Distance(ax,az,bx,bz)>2&&a.Gap(ax,az)<.60f&&b.Gap(bx,bz)<.60f&&a.Gap(b.x,b.z)>1.5f,"physical open-field wedge: a="+a.x+","+a.z+" goal="+ax+","+az+" b="+b.x+","+b.z+" goal="+bx+","+bz+" gap="+a.Gap(b.x,b.z)+" activities="+a.activity+"/"+b.activity);
        a.stair.Begin(Parcel.Police,55);Need(!g.CompanionFormationGoal(a,out _,out _),"active stair actor has no ground formation goal");a.stair.Clear();
        float oldX=ax,oldZ=az;g.FaceX=-1;g.FaceZ=0;Step(g,2);
        Need(g.CompanionFormationGoal(a,out ax,out az)&&Math.Abs(ax-oldX)<.02f&&Math.Abs(az-oldZ)<.02f,"stationary aim turn does not shuffle squad");
        Step(g,15,1,-1);g.Plant();Step(g,12,-1,1);g.Plant();Step(g,3);
        Need(g.CompanionFormationGoal(a,out ax,out az)&&ax>g.X,"real reverse movement turns formation around");
        // At the actual starting shelter doorway, keep one behind the other.
        var door=new Expedition{X=2.8f,Z=0,CameraX=2.8f,Open=false,FaceX=1,scares=false,silence=999,minutes=746};
        door.enemies.Clear();door.Refresh(true);var p=Ally(door,0,1.32f,0);var q=Ally(door,2,.10f,0);
        Step(door,3);
        Need(door.CompanionSingleFile&&door.CompanionFormationGoal(p,out ax,out az)&&door.CompanionFormationGoal(q,out bx,out bz)&&Math.Abs(az)<.10f&&Math.Abs(bz)<.10f&&ax>bx,
             "closed door forms genuine single-file queue");
        door.Step(0,0,false,false,true,.05f);Need(door.Open,"player actually opens door");
        bool firstCrossed=false,secondCrossed=false;
        for(int i=0;i<40;i++)
        {
            float x=p.x,z=p.z,rx=q.x,rz=q.z;
            door.Step(1,-1,false,false,false,.05f);
            Need(p.Gap(x,z)<.36f&&q.Gap(rx,rz)<.36f,"bounded locomotion");
            FreeOfGeometry(door,p);FreeOfGeometry(door,q);
            if(p.x>4.45f)firstCrossed=true;
            if(q.x>4.45f){Need(firstCrossed,"single file preserves crossing order");secondCrossed=true;}
        }
        door.Plant();Step(door,45);FreeOfGeometry(door,p);FreeOfGeometry(door,q);
        Need(firstCrossed&&secondCrossed&&p.x>4.45f&&q.x>4.45f,"both team members physically exit shelter");
        // An outside leader cannot pull teammates through a shut gate, and
        // the physical front member gets priority even when its id is higher.
        var shut=new Expedition{X=5.3f,Z=0,CameraX=5.3f,Open=false,FaceX=1,scares=false,silence=999,minutes=746};
        shut.enemies.Clear();shut.Refresh(true);p=Ally(shut,0,1.25f,0);q=Ally(shut,2,2.5f,0);
        for(int i=0;i<45;i++){Step(shut,1);FreeOfGeometry(shut,p);FreeOfGeometry(shut,q);Need(p.x<3.65f&&q.x<3.65f,"closed door does not allow a teammate through");}
        Need(shut.CompanionQueueRank(q)==0&&shut.CompanionQueueRank(p)==1,"entrance queue uses actual first arrival, not id");
        shut.Step(0,0,false,false,true,.05f);Need(shut.Open,"open blocked route normally");
        Step(shut,25,1,-1);shut.Plant();Step(shut,30);Need(p.x>4.45f&&q.x>4.45f,"both resume following when door opens");
        // A synthetic narrow right-angle corridor exercises the player's trail without
        // teaching a fictional actor to cut a corner through a wall.
        var bend=Lane(20,20);bend.obstacles.Add(new Block(19.15f,20.95f,4.5f,.24f));bend.obstacles.Add(new Block(20,19.05f,6,.24f));
        bend.obstacles.Add(new Block(22.95f,21.3f,.24f,4.5f));bend.obstacles.Add(new Block(21.05f,22.55f,.24f,3.0f));
        a=Ally(bend,0,18.55f,20);b=Ally(bend,2,17.3f,20);Step(bend,2);
        Need(bend.CompanionSingleFile,"narrow corridor detected");
        for(int i=0;i<13;i++){Step(bend,1,1,-1);FreeOfGeometry(bend,a);FreeOfGeometry(bend,b);}
        bend.Plant();for(int i=0;i<14;i++){Step(bend,1,1,1);FreeOfGeometry(bend,a);FreeOfGeometry(bend,b);}
        bend.Plant();Step(bend,12);
        Need(bend.CompanionSingleFile&&bend.CompanionFormationGoal(a,out ax,out az)&&bend.CompanionFormationGoal(b,out bx,out bz),"bounded actual trail targets around bend");
        Need(Expedition.Distance(ax,az,bx,bz)>.9f&&az>bz&&Math.Abs(bz-20)<.45f,"farther teammate stays before bend");
        FreeOfGeometry(bend,a);FreeOfGeometry(bend,b);
        // Critical followers evade even Attack rather than spend nonexistent medicine or chase a threat.
        g=Lane();a=Ally(g,0,8,18,Order.Attack);a.hp=30;a.bleedRate=1.35f;a.pistol=true;a.ammo=5;
        g.enemies.Add(new Infected(7991,8,25));int bandages=g.bag.Count(Item.Bandage);
        Step(g,8);
        Need(a.order==Order.Attack&&g.CriticalFollower(a)&&a.ammo==5&&g.bag.Count(Item.Bandage)==bandages&&a.bleedRate>0,"critical follower declines pursuit and spends no supplies");
        g.enemies.Clear();g.enemies.Add(new Infected(7992,a.x+1.4f,a.z));float before=a.Gap(g.enemies[0].x,g.enemies[0].z);
        Step(g,1);Need(a.activity=="Retreating to protect wound"&&a.ammo==5&&a.Gap(g.enemies[0].x,g.enemies[0].z)>before,"immediate danger causes physical evasive step");
        g.enemies.Clear();a.order=Order.Stay;float sx=a.x,sz=a.z;Step(g,10);
        Need(!g.CriticalFollower(a)&&g.CompanionSlot(a)==-1&&a.Gap(sx,sz)<.001f&&a.order==Order.Stay,"explicit Stay not overwritten");
        a.order=Order.Hold;Step(g,10);Need(a.order==Order.Hold&&a.Gap(sx,sz)<.001f,"explicit Hold stays put");
        a.order=Order.Return;Step(g,3);Need(a.order==Order.Return&&a.Gap(sx,sz)>.02f&&g.CompanionSlot(a)==-1,"explicit Return keeps ordinary home route");
        foreach(int rate in new[]{30,60,120})
        {
            var field=Lane();var left=Ally(field,0,9.1f,21.8f);var right=Ally(field,2,9.1f,18.2f);
            for(int i=0;i<rate*6;i++)field.Step(0,0,false,false,false,1f/rate);
            Need(field.CompanionFormationGoal(left,out var lx,out var lz)&&left.Gap(lx,lz)<.6f,"left formation at "+rate+" fps");
            Need(field.CompanionFormationGoal(right,out var rx,out var rz)&&right.Gap(rx,rz)<.6f,"right formation at "+rate+" fps");
        }
        Console.WriteLine("Companion formation passed: actual roster wedge at 30/60/120 fps, stationary aim and reversal, physical doorway queue, curved trail, wounded self-preservation and unchanged explicit orders.");
    }
}
