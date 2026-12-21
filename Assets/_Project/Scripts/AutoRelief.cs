using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int AutoReliefInterval=30;
        public int autoReliefCheckAt,autoReliefSentDeadline;
        public const string ReliefPolicyOn="Automatic relief: ON",ReliefPolicyOff="Automatic relief: OFF";
        public string ToggleAutoRelief()
        {
            var b=Current;
            if(!b.claimed||!AtCamp||level!=0||driver!=0||boarding!=0||WalkingStairs||climb>0||Combat)
                return "Visit a safe claimed settlement to change its relief policy";
            b.autoRelief=!b.autoRelief;
            LogEntry((b.autoRelief?"Automatic relief enabled":"Automatic relief disabled")+" • "+b.Name);
            return b.autoRelief?ReliefPolicyOn:ReliefPolicyOff;
        }
        public string AutoReliefStatus(Settlement b)
        {
            if(b==null||!b.autoRelief)return "No new automatic deliveries from this locker";
            if(!transmitted)return "Automatic relief needs a working radio";
            if(!CommunityAidActive)return "Waiting for a real community appeal";
            if(autoReliefSentDeadline==communityDeadline)return "Automatic shipment already assigned for this appeal";
            if(b==CommunityAidBase)return "This settlement is the relief recipient";
            if(MatchingReliefInTransit(CommunityAidBase))return "Matching courier cargo is already on the road";
            if(AutoReliefAmount(b,CommunityAidItem)==0)return "No spare supplies above the local reserve";
            if(!AutoReliefSafe(b)||!AutoReliefSafe(CommunityAidBase))return "Relief waits until both gates are safe";
            return "Relief checks for a healthy helper at the gate every 30 minutes";
        }
        public int AutoReliefReserve(Settlement b)
        {
            if(b==null)return 0;
            int people=camp.people.FindAll(p=>p.joined&&p.hp>0&&p.homeId==b.id).Count;
            // Reserve two full canned-food/bottled-water servings per assigned
            // survivor (including absent teammates) and one extra for the player.
            return Math.Max(2,people*2+(b==camp?1:0));
        }
        int AutoReliefAmount(Settlement b,Item item)=>
            Math.Max(0,Math.Min(CommunityAidRemaining,CourierStore(b).Count(item)-AutoReliefReserve(b)));
        bool AutoReliefSafe(Settlement b)=>b!=null&&b.claimed&&!b.physicalRaid&&b.warning<=0&&
            !CourierThreat(b.GateX,b.GateZ,8)&&!(b.watchCount>0&&WatchRecent(b));
        bool AutoReliefLocal(Resident p,Settlement b)=>p.joined&&p.hp>0&&p.homeId==b.id&&p.level==0&&
            !p.team&&!p.escort&&!p.stair.Active&&!p.ride.Active&&!p.courier.Active&&p.Gap(b.X,b.Z)<17;
        bool AutoReliefHelper(Resident p,Settlement b)=>AutoReliefLocal(p,b)&&p.hp>=75&&p.woundSeverity<25&&p.bleedRate<=0&&
            p.hunger<60&&p.thirst<60&&p.fatigue<55&&p.morale>=45&&!p.resting&&p.salvageRun==0&&p.salvageLoad==0&&
            !p.courier.HasCargo&&!CourierIncidentOpen(p)&&p.job is Duty.Rest or Duty.Scavenger&&
            p.Gap(b.GateX,b.GateZ)<=5&&(b!=camp||Math.Abs(p.x)>=4||Math.Abs(p.z)>=4)&&b.house?.Contains(p.x,p.z)!=true;
        bool MatchingReliefInTransit(Settlement target)=>target!=null&&camp.people.Exists(p=>
            p.courier.HasCargo&&p.courier.destination==target.id&&p.courier.item==(int)CommunityAidItem&&p.courier.Active);
        void AutoReliefTick()
        {
            if(!transmitted||!CommunityAidActive||!camp.claimed||health<=0||autoReliefSentDeadline==communityDeadline||
                CommunityNow<autoReliefCheckAt)return;
            if(!camp.autoRelief&&!outposts.Exists(b=>b.autoRelief))return;
            autoReliefCheckAt=CommunityNow+AutoReliefInterval;
            var target=CommunityAidBase;
            if(!AutoReliefSafe(target)||!CommunityEmpty(target,CommunityAidItem))return;
            // A manually arranged matching delivery already on the road takes
            // precedence. A recalled courier still carrying goods also blocks.
            if(MatchingReliefInTransit(target))return;
            var candidates=new List<(Settlement origin,Resident courier,int amount,float distance)>(5);
            MigrationObstacles();
            void Consider(Settlement b)
            {
                if(b==target||!b.autoRelief||!AutoReliefSafe(b))return;
                int spare=AutoReliefAmount(b,CommunityAidItem);
                if(spare<=0)return;
                // Do not ship out of a locally struggling, nearly abandoned camp.
                if(camp.people.Exists(p=>AutoReliefLocal(p,b)&&(p.hunger>=70||p.thirst>=70)))return;
                foreach(var p in camp.people)
                {
                    if(!AutoReliefHelper(p,b)||!camp.people.Exists(q=>q!=p&&AutoReliefLocal(q,b)&&q.hp>=50)||
                        !MigrationClear(p.x,p.z,b.GateX,b.GateZ))continue;
                    candidates.Add((b,p,spare,Distance(b.GateX,b.GateZ,target.GateX,target.GateZ)));
                    break;
                }
            }
            Consider(camp);foreach(var b in outposts)Consider(b);
            candidates.Sort((a,b)=>a.amount==b.amount?a.distance.CompareTo(b.distance):b.amount.CompareTo(a.amount));
            // Exact same physical route/cargo transaction as manual dispatch;
            // try at most five claimed origin gates, no teleport or player pack.
            foreach(var candidate in candidates)
            {
                if(BeginCourier(candidate.courier,candidate.origin,target,CommunityAidItem,candidate.amount)!="Courier dispatched")continue;
                autoReliefSentDeadline=communityDeadline;
                LogEntry("Automatic relief dispatched • "+candidate.origin.Name);return;
            }
        }
        void RestoreAutoRelief()
        {
            if(autoReliefCheckAt<0||autoReliefCheckAt>CommunityNow+AutoReliefInterval+1)autoReliefCheckAt=0;
            if(autoReliefSentDeadline<0||autoReliefSentDeadline>CommunityNow+CommunityAidWindow+1)autoReliefSentDeadline=0;
        }
    }
}
