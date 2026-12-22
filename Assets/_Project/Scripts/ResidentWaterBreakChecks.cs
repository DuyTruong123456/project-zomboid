using System;
namespace Greywood
{
    public static class ResidentWaterBreakChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Resident water break: "+why);}
        public static Expedition Worksite()
        {
            var g=new Expedition{X=1,Z=0,CameraX=1,CameraZ=0,minutes=600,Open=true,scares=false,silence=999};
            g.camp.claimed=true;g.camp.nextRaid=99;g.camp.water=2;g.camp.carry=4.99f;
            g.camp.sites.Add(new Installation{kind=Facility.Store,bay=0});
            g.camp.sites.Add(new Installation{kind=Facility.Garden,bay=3,crop=0,growth=Seed.All[0].hours,wet=60});
            var p=g.camp.people[0];p.joined=p.seen=true;p.job=Duty.Farmer;p.bay=3;p.x=-4.5f;p.z=-4.2f;p.thirst=50;p.wait=2;p.task=0;
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z))&&p.Gap(g.camp.sites[1].X,g.camp.sites[1].Z)<1.6f,"actual free worksite position");
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        static void WaitDrink(Expedition g,Resident p)
        {
            for(int i=0;i<260&&p.waterBreakState!=2;i++)
            {
                float x=p.x,z=p.z;Tick(g);
                Need(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"actual collision-respecting worker path");
            }
            Need(p.waterBreakState==2&&p.activity=="Drinking water","physical arrival drinks");
        }
        public static Expedition HygieneHome(out Resident p,int water=4)
        {
            var g=Worksite();p=g.camp.people[0];p.job=Duty.Rest;p.bay=-1;p.clothingGrime=74;
            p.hunger=18;p.thirst=24;p.fatigue=10;p.morale=70;p.wait=p.task=0;
            while(g.locker.Take(Item.Water)){}g.camp.water=water;
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();return g;
        }
        public static void Hygiene()
        {
            var rain=FootstepSurfaceChecks.At(-90,49,450);var traveler=rain.camp.people[0];
            Need(rain.Raining,"actual wet weather");
            rain.enemies.Clear();traveler.joined=traveler.seen=traveler.team=true;traveler.order=Order.Follow;
            traveler.level=0;traveler.x=rain.X+4;traveler.z=rain.Z;float startX=traveler.x,startZ=traveler.z;
            for(int i=0;i<180&&traveler.clothingGrime<=.2f;i++)Tick(rain);
            Need(traveler.clothingGrime>0&&traveler.Gap(startX,startZ)>.1f,"actual accepted wet-ground follower movement soils clothing");
            var g=HygieneHome(out var p);var sink=g.shelter.Find(Fixture.Sink);float x=p.x,z=p.z;
            Tick(g);Need(p.washState==1&&g.camp.water==4&&p.clothingGrime==74,"actual local safe wash plan with no early water charge");
            for(int i=0;i<400&&p.washState!=2;i++)
            {
                float oldX=p.x,oldZ=p.z;Tick(g);Need(p.Gap(oldX,oldZ)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"physical collision-respecting washing route");
            }
            Need(p.washState==2&&p.activity=="Washing clothes"&&p.Gap(sink.X,sink.Z)<1.95f&&p.Gap(x,z)>1&&g.camp.water==4,"actual safe reachable sink before paid completion");
            for(int i=0;i<300&&p.washState!=0;i++)Tick(g);
            Need(p.washState==0&&p.clothingGrime<20&&g.camp.water==3&&p.job==Duty.Rest,"one surplus water consumed, dirt reduced");
            for(int i=0;i<100;i++)Tick(g);Need(g.camp.water==3,"no duplicate wash");
            g=HygieneHome(out p,2);for(int i=0;i<100;i++)Tick(g);
            Need(p.washState==0&&p.clothingGrime==74&&g.camp.water==2,"drinking reserve protected");
            g=HygieneHome(out p);Tick(g);Need(p.washState==1,"actual pending wash before command");
            g.Command(p,Order.Stay);Tick(g);Need(p.washState==0&&p.team&&g.camp.water==4&&p.clothingGrime==74,"explicit field command interrupts before payment");
            g=HygieneHome(out p);Tick(g);g.X=80;g.Z=60;g.Refresh(true);g.Travel(0);x=p.x;z=p.z;g.Advance(40);
            Need(p.washState==0&&g.camp.water==4&&p.Gap(x,z)<.01f&&p.clothingGrime==74,"no remote invisible clothes wash or teleport");
            g=HygieneHome(out p);g.Open=false;Tick(g);Need(p.washState==0&&g.camp.water==4,"closed home refuses inaccessible fixture");
            Console.WriteLine("Resident clothing hygiene: actual wet movement, physical safe local wash, one surplus litre, original job, protected reserve, remote and command/door guards passed");
        }
        public static void Run()
        {
            Hygiene();
            var g=Worksite();var p=g.camp.people[0];var store=g.camp.sites[0];float x=p.x,z=p.z;
            Tick(g);
            Need(p.waterBreakState==1&&p.waterBreakBay==store.bay&&p.activity=="Going for water"&&g.camp.water==2&&p.thirst>=50,
                "clock defers only after real storage plan; no early water use");
            WaitDrink(g,p);
            Need(g.camp.water==1&&p.thirst<10&&p.Gap(store.X,store.Z)<1.8f&&p.Gap(x,z)>1.4f,"one actual safe litre consumed near real chest after walking");
            for(int i=0;i<180;i++)Tick(g);
            Need(p.waterBreakState==0&&p.job==Duty.Farmer&&p.bay==3&&g.camp.water==1&&p.Gap(g.camp.sites[1].X,g.camp.sites[1].Z)<1.7f,"job resumes and clock cannot double-consume");

            g=Worksite();p=g.camp.people[0];g.camp.sites.RemoveAt(0);g.Refresh(true);Tick(g);
            Need(p.waterBreakState==1&&p.waterBreakBay==-1&&g.camp.water==2,"actual open home locker access is a physical fallback to built chest");
            WaitDrink(g,p);Need(g.shelter.Contains(p.x,p.z)&&g.camp.water==1,"worker physically reaches real home before consumption");
            g=Worksite();p=g.camp.people[0];g.camp.water=0;g.locker.Add(Item.Water,2);
            Tick(g);Need(g.locker.Count(Item.Water)==2&&p.waterBreakState==1,"bottle remains in real locker until arrival");
            WaitDrink(g,p);Need(g.locker.Count(Item.Water)==1&&g.camp.water==0&&p.thirst<10,"existing bottled-water fallback consumes exactly one");
            g=Worksite();p=g.camp.people[0];g.camp.water=1;
            var q=g.camp.people[1];q.joined=q.seen=true;q.job=Duty.Builder;q.x=-4.4f;q.z=-5.3f;q.thirst=50;q.wait=2;
            Need(!g.obstacles.Exists(b=>b.Overlaps(q.x,q.z)),"second actual local worker");
            for(int i=0;i<250;i++)Tick(g);
            Need(g.camp.water==0&&((p.thirst<50)!=(q.thirst<50)),"two workers competing for last finite litre cannot duplicate it");

            g=Worksite();p=g.camp.people[0];Tick(g);Need(p.waterBreakState==1,"interruption fixture");
            g.Command(p,Order.Stay);Tick(g);
            Need(p.team&&p.order==Order.Stay&&p.waterBreakState==0&&g.camp.water==2,"actual explicit Stay cancels break before consumption");
            g=Worksite();p=g.camp.people[0];Tick(g);int bottle=g.bag.Count(Item.Water);
            g.Supply(p,Item.Water);Tick(g);
            Need(p.waterBreakState==0&&p.thirst<10&&g.bag.Count(Item.Water)==bottle-1&&g.camp.water==2,"player's real bottle satisfies need and cancels pending tank consumption");
            g=Worksite();p=g.camp.people[0];Tick(g);p.bleedRate=.5f;p.woundSeverity=55;Tick(g);
            Need(p.waterBreakState==0&&p.activity.StartsWith("Awaiting medical care")&&g.camp.water==2,"urgent wound interrupts before stored water is spent");

            g=Worksite();p=g.camp.people[0];Tick(g);
            Need(p.waterBreakState==1&&g.camp.water==2,"local plan started before departure");
            g.X=80;g.Z=60;g.Refresh(true);g.Travel(0);x=p.x;z=p.z;g.Advance(5);
            Need(g.camp.water==1&&p.thirst<10&&p.waterBreakState==0&&p.Gap(x,z)<.01f,"remote clock behavior remains finite and does not teleport a worker");
            g=Worksite();p=g.camp.people[0];g.camp.sites.RemoveAt(0);g.Open=false;g.Refresh(true);Tick(g);
            Need(g.camp.water==1&&p.waterBreakState==0&&p.thirst<10,"inaccessible locker retains established safe fallback (no fake physical route)");
            g=Worksite();p=g.camp.people[0];p.x=8;p.z=-9;g.Refresh(true);
            Tick(g);Need(p.waterBreakState==0&&g.camp.water==1&&p.activity=="Escaping heat","existing real burning wreck emergency takes priority");
            g=Worksite();p=g.camp.people[0];p.job=Duty.Guard;Tick(g);
            Need(p.waterBreakState==0&&g.camp.water==1&&p.activity=="Front patrol","guard patrol and original clock drink continue");
            g=Worksite();p=g.camp.people[0];p.task=1;Tick(g);
            Need(p.waterBreakState==0&&g.camp.water==1&&p.job==Duty.Farmer,"already active work step not abandoned");
            g=Worksite();p=g.camp.people[0];Tick(g);Need(p.waterBreakState==1,"same-job reassignment fixture");
            p.bay=4;Tick(g);Need(p.waterBreakState==0&&p.bay==4&&g.camp.water==2,"changing assigned worksite cancels queued hydration without duplicated consumption");
            Console.WriteLine("Resident water break: actual storage walk, finite tank/bottle, last-litre contention, original job resume and command/medical/remote/blocked/active-work safeguards passed");
        }
    }
}
