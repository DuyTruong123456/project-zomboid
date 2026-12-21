using System;
namespace Greywood
{
    public static class ResidentHydrationHabitChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Hydration habits: "+why);}
        public static Expedition Worksite(out Resident early,out Resident late)
        {
            var g=ResidentWaterBreakChecks.Worksite();
            var old=g.camp.people[0];old.joined=old.seen=false;
            early=g.camp.people[2];late=g.camp.people[3];
            void Worker(Resident p,float x,float z,Duty job,int bay)
            {p.joined=p.seen=p.aided=true;p.homeId=g.camp.id;p.hp=100;p.level=0;p.job=job;p.bay=bay;p.x=x;p.z=z;p.thirst=50;p.hunger=24;p.wait=2;p.task=0;p.fatigue=10;p.morale=70;}
            Worker(early,-4.5f,-4.2f,Duty.Farmer,3);Worker(late,-4.4f,-5.3f,Duty.Builder,-1);
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            var e=early;var l=late;Need(!g.obstacles.Exists(b=>b.Overlaps(e.x,e.z)||b.Overlaps(l.x,l.z))&&early.HydrationThreshold==48&&late.HydrationThreshold==55,"actual two different civilian routines on free worksite");
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        public static void Run()
        {
            var g=Worksite(out var early,out var late);Tick(g);
            Need(early.waterBreakState==1&&late.waterBreakState==0&&g.camp.water==2,"same thirst, different actual local break choices");
            for(int i=0;i<260&&early.waterBreakState!=2;i++)
            {float x=early.x,z=early.z;Tick(g);Need(early.Gap(x,z)<.40f&&!g.obstacles.Exists(b=>b.Overlaps(early.x,early.z)),"actual reachable path: "+i+" from "+x+","+z+" to "+early.x+","+early.z+" gap "+early.Gap(x,z)+" state "+early.waterBreakState+" activity "+early.activity);}
            Need(early.waterBreakState==2&&early.activity=="Drinking water"&&early.thirst<10&&g.camp.water==1&&late.thirst>=50&&late.waterBreakState==0,"one finite litre after physical early arrival while later worker waits");
            late.thirst=55;g.camp.carry=4.99f;Tick(g);
            Need(late.waterBreakState==1&&g.camp.water==1,"later actual threshold queues travel without inventing water");
            for(int i=0;i<360&&late.waterBreakState!=2;i++)Tick(g);
            Need(late.waterBreakState==2&&g.camp.water==0&&late.thirst<12,"second worker drinks exactly last litre");
            g=Worksite(out early,out late);g.X=80;g.Z=60;g.Refresh(true);g.Travel(0);float ex=early.x,ez=early.z;
            g.Advance(5);
            Need(g.camp.water==1&&early.thirst<10&&late.thirst>=50&&early.Gap(ex,ez)<.01f,"remote same personal threshold and finite no teleport");
            g=Worksite(out early,out late);late.job=Duty.Guard;Need(late.HydrationThreshold==50,"guard timing unchanged");
            late.job=Duty.Builder;late.hp=70;Need(late.HydrationThreshold==50,"injured timing unchanged");
            late.hp=100;late.team=true;Need(late.HydrationThreshold==50,"explicit team order unchanged");
            g=Worksite(out early,out late);late.thirst=90;g.camp.carry=4.99f;Tick(g);
            Need(late.waterBreakState==0&&late.thirst<50&&g.camp.water==1,"urgent fallback uninterrupted; no waiting for physical route");
            g=Worksite(out early,out late);early.thirst=47;late.thirst=49;early.hunger=late.hunger=60;
            g.locker.AddMeal(g.MealNow+120,2);Tick(g);
            Need(early.waterBreakMeal&&late.waterBreakMeal,"actual below-personal-water threshold allows meal plans");
            early.thirst=48;g.camp.carry=4.99f;Tick(g);
            Need(!early.waterBreakMeal&&early.waterBreakState==1&&late.waterBreakMeal,"new early thirst interrupts meal, later threshold preserves other meal");
            Console.WriteLine("Hydration habits: actual Emily/Daniel different physical break timing and finite litres, identical remote threshold, urgent/guard/injured/team fallback and water-first meal priority passed");
        }
    }
}
