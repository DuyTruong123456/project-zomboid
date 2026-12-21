using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Resident
    {
        // A transient local work break, never a saved job or extra water stock.
        [NonSerialized] public int waterBreakState,waterBreakHome,waterBreakBay,waterBreakDutyBay;
        [NonSerialized] public Duty waterBreakJob;
        [NonSerialized] public float waterBreakX,waterBreakZ,waterBreakUntil,waterBreakRetry;
    }
    public sealed partial class Expedition
    {
        const float WaterBreakMinutes=36,WaterDrinkMinutes=1.8f;
        bool WaterStockHere=>Current.water>0||Stores.Count(Item.Water)>0;
        // One shared finite consumption operation for both the original clock
        // abstraction and an actual completed local journey.
        bool DrinkCommunityWater(Resident p)
        {
            if(Current.water>0)Current.water--;
            else if(!Stores.Take(Item.Water))return false;
            p.thirst=Math.Max(0,p.thirst-48);return true;
        }
        bool WaterBreakEligible(Resident p)
        {
            if(!Current.claimed||Current.warning>0||Current.physicalRaid||level!=0||p.level!=0||
               p.homeId!=Current.id||p.Gap(Current.X,Current.Z)>=17||Range(p.x,p.z)>33||
               !p.joined||p.team||p.escort||p.courier.Active||p.courier.HasCargo||p.salvageLoad>0||p.stair.Active||p.ride.Active||
               p.job is not (Duty.Farmer or Duty.Builder or Duty.Mechanic or Duty.Water or Duty.Cook)||
               p.thirst<50||p.thirst>=83||p.hp<85||p.bleedRate>0||p.woundSeverity>=25||
               p.resting||p.fatigue>=85||p.hunger>=83||p.morale<15||p.hurt>0||p.swing>0||p.reload>0||
               p.task>.05f||FireNear(p.x,p.z,ResidentHeatRadius)||
               Current==WaterGridSource&&p==GridOperator()&&pump&&transmitted)return false;
            foreach(var e in enemies)
                if(e.hp>0&&e.level==p.level&&!e.zooHealthy&&!e.stair.InFlight&&!e.Hidden&&
                   p.Gap(e.x,e.z)<6&&VisualClear(p.x,p.z,e.x,e.z))return false;
            return true;
        }
        void CancelWaterBreak(Resident p)
        {
            if(p.waterBreakState!=0)p.waterBreakRetry=MealNow+9.6f;
            p.waterBreakState=0;p.waterBreakUntil=0;p.waterBreakHome=0;p.waterBreakBay=-1;
        }
        void UpdateWaterBreaks()
        {
            foreach(var p in camp.people)if(p.waterBreakState!=0&&
                (p.hp<85||p.bleedRate>0||p.woundSeverity>=25||p.team||p.escort||p.courier.Active||
                 p.ride.Active||p.stair.Active||p.homeId!=p.waterBreakHome||p.job!=p.waterBreakJob||p.bay!=p.waterBreakDutyBay||
                 p.waterBreakUntil<=MealNow||p.level!=level))CancelWaterBreak(p);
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
        bool PlanWaterBreak(Resident p)
        {
            var candidates=new List<(float x,float z,int bay,float gap)>();
            void Add(float x,float z,int bay)
            {
                if(WaterBreakSpot(p,x,z))candidates.Add((x,z,bay,p.Gap(x,z)));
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
            candidates.Sort((a,b)=>a.gap.CompareTo(b.gap));
            for(int i=0;i<Math.Min(8,candidates.Count);i++)
            {
                var goal=candidates[i];
                // Reuse the same bounded collision/fire-aware local path probe
                // used by sheltered rest, then normal actual resident walking.
                if(!RainRestReachable(p,goal.x,goal.z))continue;
                p.waterBreakState=1;p.waterBreakHome=Current.id;p.waterBreakBay=goal.bay;p.waterBreakJob=p.job;p.waterBreakDutyBay=p.bay;
                p.waterBreakX=goal.x;p.waterBreakZ=goal.z;p.waterBreakUntil=MealNow+WaterBreakMinutes;p.waitRoute=0;
                return true;
            }
            p.waterBreakRetry=MealNow+9.6f;return false;
        }
        bool DeferLocalWater(Resident p,bool remote)
        {
            // Remote, urgent, inaccessible, or active-step situations retain
            // the established clock behavior rather than risking starvation.
            if(remote||!WaterBreakEligible(p)||!WaterStockHere)
            {CancelWaterBreak(p);return false;}
            if(p.waterBreakState!=0)
            {
                if(p.waterBreakUntil>MealNow&&WaterBreakSourceValid(p))return true;
                CancelWaterBreak(p);return false;
            }
            return p.waterBreakRetry<=MealNow&&PlanWaterBreak(p);
        }
        bool TryWaterBreak(Resident p,float dt,bool remote)
        {
            if(p.waterBreakState==0)return false;
            if(remote||p.waterBreakHome!=Current.id||p.job!=p.waterBreakJob||p.bay!=p.waterBreakDutyBay||p.waterBreakUntil<=MealNow)
            {CancelWaterBreak(p);return false;}
            if(p.waterBreakState==2)
            {p.activity="Drinking water";return true;}
            if(!WaterBreakEligible(p)||!WaterStockHere||!WaterBreakSourceValid(p))
            {CancelWaterBreak(p);return false;}
            if(p.Gap(p.waterBreakX,p.waterBreakZ)>.40f)
            {
                p.activity="Going for water";Walk(p,p.waterBreakX,p.waterBreakZ,dt,.24f);
                if(p.activity=="Route blocked")CancelWaterBreak(p);
                return true;
            }
            if(DrinkCommunityWater(p))
            {
                p.waterBreakState=2;p.waterBreakUntil=MealNow+WaterDrinkMinutes;p.activity="Drinking water";
                return true;
            }
            CancelWaterBreak(p);return false;
        }
    }
}
