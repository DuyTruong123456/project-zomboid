using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class InfectedCrowdChecks
    {
        static void Need(bool ok,string detail){if(!ok)throw new Exception("Infected crowd: "+detail);}
        static Expedition OpenScene()
        {
            var g=new Expedition{X=40,Z=35,Open=true,minutes=780,scares=false};g.enemies.Clear();g.obstacles.Clear();return g;
        }
        static Infected Walker(int id,float x,float z,float tx,float tz)=>new Infected(id,x,z){tx=tx,tz=tz,intent=Intent.Investigate,memory=8};
        static void StepBounded(Expedition g,int frames,float budget=.0716f,bool requireCollision=false)
        {
            var x=new float[g.enemies.Count];var z=new float[g.enemies.Count];
            for(int i=0;i<frames;i++)
            {
                int count=g.enemies.Count;
                for(int j=0;j<count;j++){x[j]=g.enemies[j].x;z[j]=g.enemies[j].z;}
                g.Think(.05f,true);
                Need(g.enemies.Count==count,"no added or removed actors");
                for(int j=0;j<count;j++)
                {
                    var e=g.enemies[j];float displacement=Expedition.Distance(x[j],z[j],e.x,e.z);
                    Need(displacement<=budget,"crowd step exceeds original locomotion budget: "+displacement);
                    if(requireCollision)Need(!g.obstacles.Exists(o=>o.Overlaps(e.x,e.z)),"crowd walked through solid geometry");
                }
            }
        }
        public static Expedition ShelterCrowd()
        {
            var g=new Expedition{X=16,Z=14,Open=true,minutes=780,scares=false};
            g.Refresh(true);g.enemies.Clear();
            for(int i=0;i<6;i++)g.enemies.Add(Walker(19910+i,5.8f,0,1,0));
            return g;
        }
        public static void Run()
        {
            var g=OpenScene();var a=Walker(9811,30,25,36,25);var b=Walker(9812,30,25,36,25);
            g.enemies.Add(a);g.enemies.Add(b);StepBounded(g,30);
            Need(Expedition.Distance(a.x,a.z,b.x,b.z)>.24f,"moving exact-overlap pair separates");
            Need(a.x>30.4f&&b.x>30.4f&&a.tx==36&&b.tx==36,"both retain physical forward intent and original cue");

            g=OpenScene();
            for(int i=0;i<24;i++)g.enemies.Add(Walker(9900+i,30,25,37,25));
            StepBounded(g,30);
            float minX=float.MaxValue,maxZ=float.NegativeInfinity,minZ=float.PositiveInfinity;
            foreach(var e in g.enemies)
            {
                minX=Math.Min(minX,e.x);minZ=Math.Min(minZ,e.z);maxZ=Math.Max(maxZ,e.z);
                Need(e.tx==37&&e.tz==25,"crowd steering does not replace individual targets");
            }
            Need(minX>30.2f&&maxZ-minZ>.6f,"dense exact stack advances and fans out without overspeed");

            g=OpenScene();a=Walker(9811,30,25,36,25);b=Walker(9812,30,25,36,25);
            g.enemies.Add(a);g.enemies.Add(b);
            g.obstacles.Add(new Block(33,24.4f,8,.18f));g.obstacles.Add(new Block(33,25.6f,8,.18f));
            StepBounded(g,40,requireCollision:true);
            Need(a.x>30.4f&&b.x>30.4f&&Math.Abs(a.z-25)<.24f&&Math.Abs(b.z-25)<.24f,
                "narrow corridor retains pressure without clipping walls");

            g=ShelterCrowd();StepBounded(g,110,requireCollision:true);
            int entered=0;foreach(var e in g.enemies)if(e.x<3.65f)entered++;
            Need(entered>=2,"real open shelter entrance admits multiple originally overlapped walkers");

            // A dead body, distant floor, or actor already in physical stair
            // flight must not become an invisible obstacle to a walking peer.
            var single=OpenScene();var baseline=Walker(9820,30,25,36,25);single.enemies.Add(baseline);single.Think(.05f,true);
            g=OpenScene();a=Walker(9820,30,25,36,25);g.enemies.Add(a);
            g.enemies.Add(new Infected(9821,30,25){hp=0});
            g.enemies.Add(new Infected(9822,30,25){level=Parcel.PoliceFloor});
            var stair=new Infected(9823,30,25);stair.stair.Begin(Parcel.Police,10);stair.stair.progress=.5f;g.enemies.Add(stair);
            g.Think(.05f,true);
            Need(Expedition.Distance(a.x,a.z,baseline.x,baseline.z)<.0001f,"dead/off-floor/in-flight actors don't repel active walkers");

            g=OpenScene();a=new Infected(9831,30,25);b=new Infected(9832,30,25);g.enemies.Add(a);g.enemies.Add(b);
            g.Think(.05f,true);Need(a.x==30&&b.x==30&&a.z==25&&b.z==25,"idle overlap does not generate phantom movement");

            g=OpenScene();g.X=30;g.Z=25;
            a=new Infected(9841,30.8f,25);b=new Infected(9842,30.8f,25);
            g.enemies.Add(a);g.enemies.Add(b);g.Think(.05f,false);
            Need(a.wind>0&&b.wind>0&&a.x==30.8f&&b.x==30.8f,"attack wind-up stays planted and unaffected by crowd steering");
            for(int i=0;i<9;i++)g.Think(.05f,false);Need(g.health<100,"real overlapping attackers still complete bite threat");
            Console.WriteLine("Infected crowd: exact pair, dense bounded movement, narrow and authored doorway, absent neighbors, idle and attack preservation passed");
        }
    }
}
