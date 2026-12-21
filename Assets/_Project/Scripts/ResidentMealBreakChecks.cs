using System;
namespace Greywood
{
    public static class ResidentMealBreakChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Resident meal break: "+why);}
        public static Expedition MealWorksite(bool pair=false)
        {
            var g=ResidentWaterBreakChecks.Worksite();var p=g.camp.people[0];p.hunger=60;p.thirst=25;
            g.locker.AddMeal(g.MealNow+120,pair?2:1);
            if(pair)
            {
                var q=g.camp.people[1];q.joined=q.seen=true;q.job=Duty.Builder;q.x=-4.4f;q.z=-5.3f;q.hunger=60;q.thirst=25;q.wait=2;
                Need(!g.obstacles.Exists(b=>b.Overlaps(q.x,q.z)),"second actual worker on free road");
            }
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        static void UntilEating(Expedition g,Resident p)
        {
            for(int i=0;i<300&&!(p.waterBreakState==2&&p.waterBreakMeal);i++)
            {
                float x=p.x,z=p.z;Tick(g);
                Need(p.Gap(x,z)<.25f&&!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)),"collision-respecting actual work break movement");
            }
            Need(p.waterBreakState==2&&p.waterBreakMeal,"actual meal arrival");
        }
        public static void Run()
        {
            var g=MealWorksite();var p=g.camp.people[0];var chest=g.camp.sites[0];
            g.locker.Add(Item.Food,1);float x=p.x,z=p.z;
            Tick(g);Need(p.waterBreakState==1&&p.waterBreakMeal&&p.activity=="Going for food"&&g.locker.Count(Item.Ration)==1&&g.locker.Count(Item.Food)==1,"real meal plan defers clock, oldest prepared stock stays untouched");
            UntilEating(g,p);
            Need(g.locker.Count(Item.Ration)==0&&g.locker.Count(Item.Food)==1&&p.hunger<5&&p.Gap(chest.X,chest.Z)<1.8f&&p.Gap(x,z)>1.4f,"actual arrival consumes one fresh serving before beans");
            for(int i=0;i<200;i++)Tick(g);
            Need(p.waterBreakState==0&&p.job==Duty.Farmer&&p.bay==3&&p.Gap(g.camp.sites[1].X,g.camp.sites[1].Z)<1.7f&&g.locker.Count(Item.Food)>=1&&p.hunger<50,"same worksite resumes after finite meal without extra clock consumption: state "+p.waterBreakState+" job "+p.job+" bay "+p.bay+" gap "+p.Gap(g.camp.sites[1].X,g.camp.sites[1].Z)+" food "+g.locker.Count(Item.Food)+" activity "+p.activity);

            g=MealWorksite();p=g.camp.people[0];p.hunger=75;g.locker.AddMeal(g.MealNow-1);
            UntilEating(g,p);Need(g.locker.Count(Item.Ration)==1&&g.locker.MealFresh(g.locker.OldestMealSlot(),g.MealNow)&&p.hunger>=54&&p.hunger<58,"oldest stale serving consumed with existing reduced nutrition");
            for(int i=0;i<60&&p.waterBreakState==2;i++)
            {
                Tick(g);if(p.waterBreakState==2)Need(g.locker.Count(Item.Ration)==1,"same visible eating pause cannot trigger an extra automatic meal");
            }

            g=MealWorksite(true);p=g.camp.people[0];var q=g.camp.people[1];bool together=false,distinct=false;
            for(int i=0;i<280;i++)
            {
                float ax=p.x,az=p.z,bx=q.x,bz=q.z;Tick(g);
                Need(p.Gap(ax,az)<.28f&&q.Gap(bx,bz)<.28f,"both workers move physically");
                Need(!g.obstacles.Exists(b=>b.Overlaps(p.x,p.z)||b.Overlaps(q.x,q.z)),"shared meal respects actual storage geometry");
                if(p.waterBreakState==1&&q.waterBreakState==1&&p.waterBreakMeal&&q.waterBreakMeal)
                    distinct|=Expedition.Distance(p.waterBreakX,p.waterBreakZ,q.waterBreakX,q.waterBreakZ)>=.9f;
                if(p.activity=="Eating together"&&q.activity=="Eating together")
                {
                    together=true;Need(p.Gap(q.x,q.z)>=.95f&&p.Gap(q.x,q.z)<=2.7f&&g.VisualClear(p.x,p.z,q.x,q.z),"both physically nearby and see each other");
                    Need(p.faceX*(q.x-p.x)+p.faceZ*(q.z-p.z)>0&&q.faceX*(p.x-q.x)+q.faceZ*(p.z-q.z)>0,"shared meal actual reciprocal facing");
                }
            }
            Need(together&&distinct&&g.locker.Count(Item.Ration)==0&&p.hunger<15&&q.hunger<15,"two real workers each eat their own serving at distinct nearby anchors");

            g=MealWorksite(true);p=g.camp.people[0];q=g.camp.people[1];g.locker.Take(Item.Ration);
            for(int i=0;i<250&&g.locker.Count(Item.Ration)>0;i++)Tick(g);
            for(int i=0;i<15;i++)Tick(g);
            Need(g.locker.Count(Item.Ration)==0&&((p.hunger<50)!=(q.hunger<50)),"last finite meal cannot be duplicated before any subsequent real harvest");
            g=MealWorksite();p=g.camp.people[0];g.locker.Take(Item.Ration);g.locker.AddApple(g.MealNow+Expedition.AppleLifetime,1);
            float thirst=p.thirst;UntilEating(g,p);
            Need(g.locker.Count(Item.Apple)==0&&p.hunger>40&&p.hunger<45&&p.thirst<thirst-5,"apple retains existing hunger and thirst relief");

            g=MealWorksite();p=g.camp.people[0];p.thirst=50;Tick(g);
            Need(!p.waterBreakMeal&&p.waterBreakState==1&&g.locker.Count(Item.Ration)==0&&g.camp.water==2,"water break wins when both needs arise, original food clock applies");
            for(int i=0;i<250&&p.waterBreakState!=2;i++)Tick(g);
            Need(p.waterBreakState==2&&!p.waterBreakMeal&&g.camp.water==1,"one actual prioritized water use");

            g=MealWorksite();p=g.camp.people[0];Tick(g);Need(p.waterBreakMeal,"queued meal for interruption");
            p.thirst=50;g.camp.carry=4.99f;Tick(g);
            Need(!p.waterBreakMeal&&p.waterBreakState==1&&g.locker.Count(Item.Ration)==0&&g.camp.water==2,"new thirst cancels meal and prioritizes actual water plan");
            g=MealWorksite();p=g.camp.people[0];Tick(g);g.Command(p,Order.Stay);Tick(g);
            Need(!p.waterBreakMeal&&p.waterBreakState==0&&p.order==Order.Stay&&g.locker.Count(Item.Ration)==1,"explicit team order cancels before food use");
            g=MealWorksite();p=g.camp.people[0];Tick(g);int food=g.bag.Count(Item.Food);
            g.Supply(p,Item.Food);Tick(g);
            Need(!p.waterBreakMeal&&p.waterBreakState==0&&p.hunger<50&&g.bag.Count(Item.Food)==food-1&&g.locker.Count(Item.Ration)==1,
                "player's real supplied food cancels pending stored meal");
            g=MealWorksite();p=g.camp.people[0];Tick(g);p.bleedRate=.5f;p.woundSeverity=55;Tick(g);
            Need(!p.waterBreakMeal&&p.waterBreakState==0&&p.activity.StartsWith("Awaiting medical care")&&g.locker.Count(Item.Ration)==1,"real urgent medical need cancels before food use");
            g=MealWorksite();p=g.camp.people[0];Tick(g);g.minutes=450;Tick(g);
            Need(g.Raining&&!p.waterBreakMeal&&p.waterBreakState==0&&g.locker.Count(Item.Ration)==1,"real rain cancels outdoor meal trip");

            g=MealWorksite();p=g.camp.people[0];g.X=80;g.Z=60;g.Refresh(true);g.Travel(0);x=p.x;z=p.z;g.Advance(5);
            Need(p.waterBreakState==0&&g.locker.Count(Item.Ration)==0&&p.hunger<5&&p.Gap(x,z)<.01f,"remote original finite consumption, no teleport");
            g=MealWorksite();p=g.camp.people[0];p.x=8;p.z=-9;g.Refresh(true);Tick(g);
            Need(!p.waterBreakMeal&&p.waterBreakState==0&&p.activity=="Escaping heat"&&g.locker.Count(Item.Ration)==0,
                "existing actual burning wreck emergency overrides meal trip and clock remains finite");
            g=MealWorksite();p=g.camp.people[0];p.task=1;Tick(g);
            Need(!p.waterBreakMeal&&p.waterBreakState==0&&g.locker.Count(Item.Ration)==0&&p.job==Duty.Farmer,"active work uses established clock fallback");
            Console.WriteLine("Resident meal break: actual fresh/stale/apple consumption, two physical shared diners, finite last meal, no duplicate pause, thirst/medical/rain/order/remote/work safeguards and prior water checks passed");
        }
    }
}
