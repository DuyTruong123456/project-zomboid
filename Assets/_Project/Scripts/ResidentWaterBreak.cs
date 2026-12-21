using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Resident
    {
        // One transient local provision break (water or food), never a saved
        // job, invented stock or two simultaneous consumption plans.
        [NonSerialized] public int waterBreakState,waterBreakHome,waterBreakBay,waterBreakDutyBay;
        [NonSerialized] public Duty waterBreakJob;
        [NonSerialized] public bool waterBreakMeal;
        [NonSerialized] public float waterBreakX,waterBreakZ,waterBreakUntil,waterBreakRetry;
    }
    public sealed partial class Expedition
    {
        const float WaterBreakMinutes=36,WaterDrinkMinutes=1.8f,MealEatMinutes=6;
        bool WaterStockHere=>Current.water>0||Stores.Count(Item.Water)>0;
        bool MealStockHere=>Stores.OldestMealSlot()>=0||Stores.Count(Item.Food)>0||Stores.FreshAppleCount(MealNow)>0;
        // The same established oldest-serving/freshness and fallback rules
        // apply whether a local actor arrives or the remote clock supplies them.
        bool EatCommunityFood(Resident p)
        {
            int meal=Stores.OldestMealSlot();
            if(meal>=0)
            {
                float relief=Stores.MealFresh(meal,MealNow)?60:20;
                if(!Stores.RemoveAt(meal))return false;
                p.hunger=Math.Max(0,p.hunger-relief);return true;
            }
            if(Stores.Take(Item.Food)){p.hunger=Math.Max(0,p.hunger-40);return true;}
            if(Stores.TakeFreshApple(MealNow)){p.hunger=Math.Max(0,p.hunger-18);p.thirst=Math.Max(0,p.thirst-7);return true;}
            return false;
        }
        // One shared finite consumption operation for both the original clock
        // abstraction and an actual completed local journey.
        bool DrinkCommunityWater(Resident p)
        {
            if(Current.water>0)Current.water--;
            else if(!Stores.Take(Item.Water))return false;
            p.thirst=Math.Max(0,p.thirst-48);return true;
        }
        bool ProvisionBreakEligible(Resident p,bool meal)
        {
            if(meal?(p.hunger<50||p.hunger>=83||p.thirst>=p.HydrationThreshold||Raining||Night):(p.thirst<p.HydrationThreshold||p.thirst>=83||p.hunger>=83))return false;
            if(!Current.claimed||Current.warning>0||Current.physicalRaid||level!=0||p.level!=0||
               p.homeId!=Current.id||p.Gap(Current.X,Current.Z)>=17||Range(p.x,p.z)>33||
               !p.joined||p.team||p.escort||p.courier.Active||p.courier.HasCargo||p.salvageLoad>0||p.stair.Active||p.ride.Active||
               p.job is not (Duty.Farmer or Duty.Builder or Duty.Mechanic or Duty.Water or Duty.Cook)||
               p.hp<85||p.bleedRate>0||p.woundSeverity>=25||
               p.resting||p.fatigue>=85||p.morale<15||p.hurt>0||p.swing>0||p.reload>0||
               p.task>.05f||FireNear(p.x,p.z,ResidentHeatRadius)||
               Current==WaterGridSource&&p==GridOperator()&&pump&&transmitted)return false;
            return !ProvisionThreat(p);
        }
        bool ProvisionThreat(Resident p)
        {
            foreach(var e in enemies)
                if(e.hp>0&&e.level==p.level&&!e.zooHealthy&&!e.stair.InFlight&&!e.Hidden&&
                   p.Gap(e.x,e.z)<6&&VisualClear(p.x,p.z,e.x,e.z))return true;
            return false;
        }
        void CancelWaterBreak(Resident p)
        {
            if(p.waterBreakState!=0)p.waterBreakRetry=MealNow+9.6f;
            p.waterBreakState=0;p.waterBreakUntil=0;p.waterBreakHome=0;p.waterBreakBay=-1;p.waterBreakMeal=false;
        }
        void UpdateWaterBreaks()
        {
            foreach(var p in camp.people)if(p.waterBreakState!=0&&
                (p.hp<85||p.bleedRate>0||p.woundSeverity>=25||p.team||p.escort||p.courier.Active||
                 p.ride.Active||p.stair.Active||p.homeId!=p.waterBreakHome||p.job!=p.waterBreakJob||p.bay!=p.waterBreakDutyBay||
                 p.waterBreakUntil<=MealNow||p.level!=level||p.waterBreakMeal&&(p.thirst>=p.HydrationThreshold||Raining||Night||FireNear(p.x,p.z,ResidentHeatRadius)||ProvisionThreat(p))))
            {
                bool waterFirst=p.waterBreakMeal&&p.thirst>=p.HydrationThreshold;
                CancelWaterBreak(p);if(waterFirst)p.waterBreakRetry=0;
            }
        }
        bool WaterBreakSpot(Resident p,float x,float z)
        {
            if(!Free(x,z)||FireNear(x,z,ResidentHeatPlan)||Range(x,z)<.82f||
               Distance(x,z,Current.X,Current.Z)>=17||(Car?.Contains(x,z,.44f)??false))return false;
            foreach(var q in camp.people)
            {
                if(q==p||!q.Active||q.level!=p.level||q.stair.InFlight||q.ride.Seated)continue;
                if(q.Gap(x,z)<.82f||q.waterBreakState!=0&&q.waterBreakHome==Current.id&&
                   Distance(x,z,q.waterBreakX,q.waterBreakZ)<.90f)return false;
            }
            return true;
        }
        bool WaterHomeAccess(Resident p,Parcel house)
        {
            if(UnderHomeRoof(house,p.x,p.z))return true;
            return Current==camp?Open:house?.Find(Fixture.Door) is Fitting gate&&!gate.Solid;
        }
        bool WaterBreakSourceValid(Resident p)
        {
            if(p.waterBreakHome!=Current.id||!WaterBreakSpot(p,p.waterBreakX,p.waterBreakZ))return false;
            if(p.waterBreakBay>=0)
            {
                var site=Current.At(p.waterBreakBay);
                return site!=null&&site.kind==Facility.Store&&site.Ready&&
                    Distance(site.X,site.Z,p.waterBreakX,p.waterBreakZ)<=1.60f;
            }
            var h=Current==camp?shelter:Current.house;
            return UnderHomeRoof(h,p.waterBreakX,p.waterBreakZ)&&WaterHomeAccess(p,h);
        }
        bool PlanWaterBreak(Resident p,bool meal=false)
        {
            var candidates=new List<(float x,float z,int bay,float score)>();
            void Add(float x,float z,int bay)
            {
                if(!WaterBreakSpot(p,x,z))return;
                float score=p.Gap(x,z);
                // A nearby visible coworker heading to the same supplies can
                // be joined at a distinct safe anchor, never their exact tile.
                if(meal)foreach(var q in camp.people)
                    if(q!=p&&q.waterBreakState!=0&&q.waterBreakMeal&&q.waterBreakHome==Current.id&&
                       q.waterBreakBay==bay&&q.level==p.level&&p.Gap(q.x,q.z)<6&&VisualClear(p.x,p.z,q.x,q.z)&&
                       Distance(x,z,q.waterBreakX,q.waterBreakZ)<2.6f&&VisualClear(x,z,q.waterBreakX,q.waterBreakZ))
                    {score-=2;break;}
                candidates.Add((x,z,bay,score));
            }
            foreach(var s in Current.sites)
            {
                if(s.kind!=Facility.Store||!s.Ready)continue;
                float angle=(float)Math.Atan2(p.z-s.Z,p.x-s.X);
                for(int i=0;i<8;i++)
                {
                    float a=angle+i*(float)Math.PI/4;
                    Add(s.X+1.38f*(float)Math.Cos(a),s.Z+1.38f*(float)Math.Sin(a),s.bay);
                }
            }
            // Base locker access already exists inside the actual home
            // (Depot). Do not manufacture a new tank, prop, or supply.
            var house=Current==camp?shelter:Current.house;
            if(house!=null&&WaterHomeAccess(p,house))
            {
                if(UnderHomeRoof(house,p.x,p.z))Add(p.x,p.z,-1);
                var gate=Current==camp?null:house.Find(Fixture.Door);
                if(Current==camp||gate!=null)
                    for(int n=0;n<9;n++)
                    {
                        int i=(p.id*4+n)%9;
                        float depth=1.8f+(i/3)*.48f,side=(i%3-1)*1.04f;
                        float x=Current==camp?shelter.x+shelter.w-depth:gate.X+side;
                        float z=Current==camp?shelter.z+side:gate.Z+depth;
                        if(UnderHomeRoof(house,x,z))Add(x,z,-1);
                    }
            }
            candidates.Sort((a,b)=>a.score.CompareTo(b.score));
            for(int i=0;i<Math.Min(8,candidates.Count);i++)
            {
                var goal=candidates[i];
                // Reuse the same bounded collision/fire-aware local path probe
                // used by sheltered rest, then normal actual resident walking.
                if(!RainRestReachable(p,goal.x,goal.z))continue;
                p.waterBreakState=1;p.waterBreakHome=Current.id;p.waterBreakBay=goal.bay;p.waterBreakJob=p.job;p.waterBreakDutyBay=p.bay;p.waterBreakMeal=meal;
                p.waterBreakX=goal.x;p.waterBreakZ=goal.z;p.waterBreakUntil=MealNow+WaterBreakMinutes;p.waitRoute=0;
                return true;
            }
            p.waterBreakRetry=MealNow+9.6f;return false;
        }
        bool DeferLocalWater(Resident p,bool remote)
        {
            // Remote, urgent, inaccessible, or active-step situations retain
            // the established clock behavior rather than risking starvation.
            // Thirst never waits behind a meal.
            if(p.waterBreakState!=0&&p.waterBreakMeal){CancelWaterBreak(p);p.waterBreakRetry=0;}
            if(remote||!ProvisionBreakEligible(p,false)||!WaterStockHere)
            {CancelWaterBreak(p);return false;}
            if(p.waterBreakState!=0)
            {
                if(p.waterBreakUntil>MealNow&&WaterBreakSourceValid(p))return true;
                CancelWaterBreak(p);return false;
            }
            return p.waterBreakRetry<=MealNow&&PlanWaterBreak(p);
        }
        bool DeferLocalMeal(Resident p,bool remote)
        {
            // Existing water break wins priority; the original clock can
            // still meet the other need while no meal trip is scheduled.
            if(p.waterBreakState!=0&&!p.waterBreakMeal)return false;
            bool eating=p.waterBreakMeal&&p.waterBreakState==2&&p.waterBreakUntil>MealNow;
            if(p.waterBreakMeal&&p.thirst>=p.HydrationThreshold){CancelWaterBreak(p);p.waterBreakRetry=0;return eating;}
            if(remote||Raining||Night)
            {if(p.waterBreakMeal)CancelWaterBreak(p);return eating;}
            // A very hungry worker may still be above the threshold after
            // an actual stale serving. Do not charge a second meal during
            // the same visible eating pause.
            if(p.waterBreakMeal&&p.waterBreakState==2&&p.waterBreakUntil>MealNow)return true;
            if(!ProvisionBreakEligible(p,true)||!MealStockHere)
            {if(p.waterBreakMeal)CancelWaterBreak(p);return false;}
            if(p.waterBreakState!=0)
            {
                if(p.waterBreakUntil>MealNow&&WaterBreakSourceValid(p))return true;
                CancelWaterBreak(p);return false;
            }
            return p.waterBreakRetry<=MealNow&&PlanWaterBreak(p,true);
        }
        void MealBreakActivity(Resident p)
        {
            p.activity="Eating meal";
            foreach(var q in camp.people)
            {
                if(q==p||q.waterBreakState!=2||!q.waterBreakMeal||q.waterBreakHome!=p.waterBreakHome||
                   q.waterBreakBay!=p.waterBreakBay||q.waterBreakUntil<=MealNow||q.level!=p.level||
                   q.hp<=0||q.team||q.escort||q.stair.InFlight||q.ride.Active||
                   q.activity is not ("Eating meal" or "Eating together")||
                   p.Gap(q.x,q.z)<.95f||p.Gap(q.x,q.z)>2.7f||!VisualClear(p.x,p.z,q.x,q.z))continue;
                p.faceX=q.x-p.x;p.faceZ=q.z-p.z;p.activity="Eating together";break;
            }
        }
        bool TryWaterBreak(Resident p,float dt,bool remote)
        {
            if(p.waterBreakState==0)return false;
            if(remote||p.waterBreakHome!=Current.id||p.job!=p.waterBreakJob||p.bay!=p.waterBreakDutyBay||p.waterBreakUntil<=MealNow)
            {CancelWaterBreak(p);return false;}
            bool meal=p.waterBreakMeal;
            if(meal&&(Raining||Night||p.thirst>=p.HydrationThreshold||Current.warning>0||Current.physicalRaid)){CancelWaterBreak(p);return false;}
            if(p.waterBreakState==2)
            {if(meal)MealBreakActivity(p);else p.activity="Drinking water";return true;}
            if(!ProvisionBreakEligible(p,meal)||!(meal?MealStockHere:WaterStockHere)||!WaterBreakSourceValid(p))
            {CancelWaterBreak(p);return false;}
            if(p.Gap(p.waterBreakX,p.waterBreakZ)>.40f)
            {
                p.activity=meal?"Going for food":"Going for water";Walk(p,p.waterBreakX,p.waterBreakZ,dt,.24f);
                if(p.activity=="Route blocked")CancelWaterBreak(p);
                return true;
            }
            int servingSlot=meal?Stores.OldestMealSlot():-1;
            float observedDeadline=servingSlot>=0?Stores.MealDeadline(servingSlot):0,priorHunger=p.hunger;
            if(meal?EatCommunityFood(p):DrinkCommunityWater(p))
            {
                p.waterBreakState=2;p.waterBreakUntil=MealNow+(meal?MealEatMinutes:WaterDrinkMinutes);
                if(meal)ObserveMorganLunchDiner(p,observedDeadline,priorHunger);
                if(meal)MealBreakActivity(p);else p.activity="Drinking water";
                return true;
            }
            CancelWaterBreak(p);return false;
        }
    }
}
