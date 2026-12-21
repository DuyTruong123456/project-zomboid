using System;
namespace Greywood
{
    public static class CivilianCoverChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Civilian cover: "+why);}
        public static Expedition Worksite()
        {
            var g=ResidentRainRestChecks.ExposedBunk();
            g.minutes=600;var p=g.camp.people[0];p.job=Duty.Farmer;p.x=-8;p.z=-8;
            var e=new Infected(9924,-3.6f,-8){stagger=999};g.enemies.Add(e);
            Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(e.x,e.z))&&g.VisualClear(p.x,p.z,e.x,e.z),"actual separated visible outdoor actors");
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        public static void Run()
        {
            var g=Worksite();var p=g.camp.people[0];var e=g.enemies[0];float load=g.locker.Load;
            Tick(g);Need(p.civilianCover&&p.activity=="Moving behind cover"&&p.job==Duty.Farmer,"visible actual threat interrupts ordinary local duty");
            bool waiting=false;
            for(int i=0;i<60;i++)
            {
                float x=p.x,z=p.z;Tick(g);
                Need(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"physical bounded movement, no clipping");
                if(p.activity=="Waiting behind cover"){waiting=true;Need(!g.VisualClear(p.x,p.z,e.x,e.z),"actual gaze blocked at reached location");}
            }
            Need(waiting&&p.Gap(-8,-8)>.9f&&g.locker.Load==load,"physical cover with no reward or inventory change");
            g.enemies.Clear();
            for(int i=0;i<160;i++)Tick(g);
            Need(!p.civilianCover&&p.job==Duty.Farmer&&p.activity=="Waiting for supplies or task","bounded pause ends and original work schedule resumes");
            g=Worksite();p=g.camp.people[0];p.job=Duty.Guard;Tick(g);Need(!p.civilianCover,"guard stays in actual defense role");
            g=Worksite();p=g.camp.people[0];p.team=true;p.order=Order.Stay;Tick(g);Need(!p.civilianCover&&p.order==Order.Stay,"explicit command not overwritten");
            g=Worksite();p=g.camp.people[0];p.bleedRate=.5f;p.woundSeverity=55;Tick(g);
            Need(!p.civilianCover&&p.activity.StartsWith("Awaiting medical care"),"urgent medical care retains precedence");
            g=Worksite();p=g.camp.people[0];g.enemies[0].injury=Affliction.Ambush;Tick(g);Need(!p.civilianCover,"hidden actor not sensed through clairvoyance");
            g=Worksite();p=g.camp.people[0];p.x=-8.87f;p.z=-7.28f;
            Need(!g.VisualClear(p.x,p.z,g.enemies[0].x,g.enemies[0].z),"actual occlusion");
            Tick(g);Need(!p.civilianCover,"unseen exterior actor doesn't interrupt duty");
            g=Worksite();p=g.camp.people[0];Tick(g);Need(p.civilianCover,"active planned cover");
            p.team=true;p.order=Order.Stay;Tick(g);Need(!p.civilianCover&&p.order==Order.Stay,"new explicit order cancels existing transient response");
            Console.WriteLine("Civilian cover: real visible encounter, physically occluded corner, finite wait, original job resume, no fabricated reward, guard/order/care/hidden/occluded priorities passed");
        }
    }
}
