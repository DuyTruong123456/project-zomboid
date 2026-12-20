using Greywood;
using System;
public static class MotorChecks
{
    static void Check(bool ok,string why){if(!ok)throw new Exception(why);}
    public static void Run()
    {
        var g=new Expedition{scares=false,X=5.1f,Z=6};g.enemies.Clear();g.Refresh(true);
        var v=g.fleet[0];
        Check(g.Board(v) && g.Car==v && !g.Disembark(),"Seat transition");
        g.boarding=0;Check(g.Disembark() && !v.Contains(g.X,g.Z,.3f),"Safe exit");
        g.boarding=0;Check(g.Board(v),"Reenter");g.boarding=0;g.Ignition();
        void Drive(int n,int pedal,int steer=0,bool hand=false){for(int i=0;i<n;i++)g.Drive(pedal,steer,hand,.05f);}
        Drive(42,1);Check(v.speed>5 && v.z>11 && !g.Disembark(),"Accelerate");
        Drive(12,1,1);Check(v.yaw>.1f,"Turning");
        Drive(40,0,0,true);Check(v.speed==0,"Handbrake");
        Drive(12,-1);Check(v.speed<0,"Reverse");
        v.x=g.X=8;v.z=g.Z=0;v.yaw=0;v.speed=18;g.Refresh(true);
        g.obstacles.Add(new Block(8,4,6,.1f));Drive(4,1);
        Check(v.z<2 && v.parts[6]<84 && v.speed<=0,"Wall collision");
        g.obstacles.Clear();g.enemies.Clear();v.z=g.Z=0;v.speed=14;
        for(int i=0;i<10;i++)g.enemies.Add(new Infected(901+i,8+(i%2==0?-.45f:.45f),3+i/2));
        Drive(14,1);Check(g.kills>=5 && v.speed>0 && v.parts[6]<66,"Horde");
        g.enemies.Clear();v.speed=0;v.running=false;v.parts[7]=10;
        var attacker=new Infected(907,v.x+1,v.z);g.enemies.Add(attacker);
        float health=g.health;Drive(1,0);
        Check(v.parts[7]==0 && g.health==health,"Window absorption");
        Drive(34,0);Check(g.health<health,"Window breach");
        attacker.x=v.x;attacker.z=v.z+2.3f;v.speed=2;
        Drive(3,0);Check(attacker.hp>=58 && attacker.hp<65 && attacker.stagger>0,"Single low speed impact");
        g.enemies.Clear();v.speed=0;v.fuel=.001f;v.parts[0]=75;v.parts[1]=60;
        g.Ignition();Drive(1,1);Check(!v.running && v.fuel==0,"Fuel exhaustion");
        Check(g.Disembark(),"Exit after stall");g.boarding=0;
        g.bag.Add(Item.Fuel);g.Service(v,"Fill");Check(v.fuel==4,"Refill");
        g.Service(v,"Siphon");Check(v.fuel==0 && g.bag.Count(Item.Fuel)==1,"Siphon");
        g.Cargo(v,true,0);g.Cargo(v,true,0);
        Check(g.bag.Count(Item.Parts)==2 && v.trunk.Load==0,"Unload");
        g.bag.Add(Item.Hammer);g.Service(v,"Fix",0);
        Check(v.parts[0]==100 && g.bag.Count(Item.Parts)==0,"Repair");
        g.Cargo(v,false,Array.IndexOf(g.bag.ids,(int)Item.Fuel));Check(v.trunk.Count(Item.Fuel)==1,"Cargo");
        foreach(var shell in g.fleet.FindAll(q=>q.Ruined))
        {
            g.X=shell.AtX(1.7f,0);g.Z=shell.AtZ(1.7f,0);g.Refresh(true);
            Check(g.NearCar()==shell && !g.Board(shell),"Wreck access "+shell.id);
        }
        var suv=g.fleet[1];g.X=suv.AtX(1.65f,0);g.Z=suv.AtZ(1.65f,0);g.Refresh(true);
        Check(g.Board(suv),"SUV seat");g.boarding=0;g.Ignition();Check(!suv.running,"SUV empty");
        g.Disembark();g.boarding=0;g.bag.Add(Item.Fuel);g.Service(suv,"Fill");
        Check(g.Board(suv),"SUV restart");g.boarding=0;g.Ignition();Drive(40,1);
        Check(suv.speed>4 && suv.z< -21 && suv.trunk.limit>v.trunk.limit,$"SUV handling {suv.z} {suv.speed} {suv.fuel}");
        g.enemies.Clear();suv.speed=5;
        var body=new Infected(999,suv.AtX(-.85f,3),suv.AtZ(-.85f,3)){hp=0,axisX=suv.Cos,axisZ=-suv.Sin};
        g.enemies.Add(body);
        int[] TravelOver(int direction)
        {
            int first=-1,last=-1;
            for(int i=0;i<90;i++)
            {
                suv.speed=5*direction;g.Drive(0,0,false,.016f);
                if(suv.rise[0]>.09f){if(first<0)first=0;last=0;}
                if(suv.rise[2]>.09f){if(first<0)first=2;last=2;}
            }
            return new[]{first,last};
        }
        var f=TravelOver(1);var b=TravelOver(-1);
        Check(f[0]==0 && f[1]==2 && b[0]==2 && b[1]==0,"Axle order over body");
        g.enemies.Clear();
        float nose=suv.Spec.length*.5f+.12f;
        var slow=new Infected(1000,suv.AtX(0,nose),suv.AtZ(0,nose));
        g.enemies.Add(slow);
        suv.speed=.5f;g.Drive(0,0,false,.016f);
        Check(slow.stagger>0,"Walking pace bumper");
        for(int i=0;i<85 && slow.prone<=0;i++){suv.speed=.5f;g.Drive(0,0,false,.016f);}
        Check(slow.prone>0,"Pinned before axle contact");
        Console.WriteLine("Motor checks passed");
    }
}
