using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        // Fleeting social behavior only; no durable partner, reward or order.
        [NonSerialized] public int socialBuddy;
        [NonSerialized] public bool socialTalking;
        [NonSerialized] public float socialIdle,socialUntil,socialCooldown,socialX,socialZ;
    }
    public sealed partial class Expedition
    {
        const float SocialApproachMinutes=12,SocialChatMinutes=14.4f,SocialCooldownMinutes=90;
        bool SocialRestArea(Settlement home,float x,float z)
        {
            if(Distance(x,z,home.X,home.Z)<7||UnderHomeRoof(home==camp?shelter:home.house,x,z))return true;
            foreach(var s in home.sites)
                if(s.kind==Facility.Bunk&&s.Ready&&Distance(x,z,s.X,s.Z)<2)return true;
            return false;
        }
        bool SocialEligible(Resident p,Settlement home)
        {
            if(home==null||!home.claimed||home.warning>0||home.physicalRaid||Raining||Night||
               p==null||p.homeId!=home.id||!p.joined||p.job!=Duty.Rest||p.team||p.escort||p.courier.Active||p.courier.HasCargo||
               p.salvageLoad>0||p.stair.Active||p.ride.Active||p.level!=0||p.level!=level||p.hp<85||p.bleedRate>0||
               p.woundSeverity>=25||p.resting||p.fatigue>=70||p.thirst>=65||p.hunger>=65||p.morale<15||
               p.hurt>0||p.swing>0||p.reload>0||!SocialRestArea(home,p.x,p.z)||FireNear(p.x,p.z,ResidentHeatPlan))return false;
            foreach(var e in enemies)
                if(e.hp>0&&e.level==p.level&&!e.zooHealthy&&!e.stair.InFlight&&!e.Hidden&&
                   p.Gap(e.x,e.z)<6&&VisualClear(p.x,p.z,e.x,e.z))return false;
            return true;
        }
        Resident ChatPartner(Resident p)=>p.socialBuddy>0&&p.socialBuddy<=camp.people.Count?camp.people[p.socialBuddy-1]:null;
        void ClearSocial(Resident p)
        {
            var q=ChatPartner(p);
            void Clear(Resident r)
            {
                r.socialBuddy=0;r.socialTalking=false;r.socialUntil=0;r.socialIdle=0;
                r.socialCooldown=MealNow+SocialCooldownMinutes;
            }
            Clear(p);if(q!=null&&q.socialBuddy==p.id+1)Clear(q);
        }
        bool SpeakingRange(Resident p,Resident q)
        {
            float gap=p.Gap(q.x,q.z);
            return gap>=1.0f&&gap<=2.15f&&VisualClear(p.x,p.z,q.x,q.z);
        }
        bool SocialPairValid(Resident p,Resident q,Settlement home)
            =>q!=null&&q.socialBuddy==p.id+1&&p.socialUntil>MealNow&&q.socialUntil>MealNow&&
              SocialEligible(p,home)&&SocialEligible(q,home)&&p.Gap(q.x,q.z)<=5.25f&&
              VisualClear(p.x,p.z,q.x,q.z)&&(!p.socialTalking||SpeakingRange(p,q));
        void UpdateResidentSocial()
        {
            foreach(var p in camp.people)if(p.socialBuddy!=0)
            {
                var q=ChatPartner(p);
                if(!SocialPairValid(p,q,Base(p.homeId)))ClearSocial(p);
            }
        }
        bool SocialSpot(Resident p,Resident q,Settlement home,float x,float z)
        {
            if(!SocialRestArea(home,x,z)||!Free(x,z)||Range(x,z)<.85f||FireNear(x,z,ResidentHeatPlan)||
               (Car?.Contains(x,z,.44f)??false)||!Clear(p.x,p.z,x,z,movement:true,padding:.29f)||
               HeatOnRoute(p.x,p.z,x,z,ResidentHeatPlan)||!VisualClear(x,z,q.x,q.z))return false;
            if(q.Gap(x,z)<1.10f||q.Gap(x,z)>1.85f)return false;
            foreach(var r in camp.people)
                if(r!=p&&r!=q&&r.Active&&r.level==p.level&&!r.stair.InFlight&&!r.ride.Seated&&r.Gap(x,z)<.86f)return false;
            return true;
        }
        bool FindChatSpot(Resident p,Resident q,Settlement home,out float x,out float z)
        {
            x=p.x;z=p.z;
            if(SpeakingRange(p,q))return true;
            float angle=(float)Math.Atan2(p.z-q.z,p.x-q.x);
            for(int i=0;i<9;i++)
            {
                float offset=i==0?0:((i+1)/2)*.47f*(i%2==0?1:-1);
                float a=q.x+1.45f*(float)Math.Cos(angle+offset),b=q.z+1.45f*(float)Math.Sin(angle+offset);
                if(!SocialSpot(p,q,home,a,b))continue;
                x=a;z=b;return true;
            }
            return false;
        }
        void BeginChat(Resident p,Resident q)
        {
            p.socialTalking=q.socialTalking=true;p.socialUntil=q.socialUntil=MealNow+SocialChatMinutes;
        }
        bool TrySocialRest(Resident p,float dt,string reason,bool wasResting)
        {
            var home=Current;
            if(reason!="Resting"||!SocialEligible(p,home))
            {if(p.socialBuddy!=0)ClearSocial(p);p.socialIdle=0;return false;}
            if(p.socialBuddy==0)
            {
                p.socialIdle=wasResting?Math.Min(3,p.socialIdle+dt):0;
                if(p.socialIdle<3||p.socialCooldown>MealNow||
                   camp.people.Exists(r=>r.homeId==home.id&&r.socialBuddy!=0))return false;
                foreach(var q in camp.people)
                {
                    if(q.id<=p.id||q.activity!="Resting"||q.socialIdle<3||q.socialCooldown>MealNow||
                       !SocialEligible(q,home)||p.Gap(q.x,q.z)>5||!VisualClear(p.x,p.z,q.x,q.z)||
                       !FindChatSpot(p,q,home,out float x,out float z))continue;
                    p.socialBuddy=q.id+1;q.socialBuddy=p.id+1;
                    p.socialTalking=q.socialTalking=false;p.socialUntil=q.socialUntil=MealNow+SocialApproachMinutes;
                    p.socialX=x;p.socialZ=z;p.waitRoute=0;
                    if(SpeakingRange(p,q))BeginChat(p,q);
                    break;
                }
                if(p.socialBuddy==0)return false;
            }
            var buddy=ChatPartner(p);
            if(!SocialPairValid(p,buddy,home)){ClearSocial(p);return false;}
            p.faceX=buddy.x-p.x;p.faceZ=buddy.z-p.z;
            if(p.socialTalking)
            {p.activity="Chatting • "+buddy.Name;return true;}
            if(p.id>buddy.id)
            {p.activity="Waiting to chat • "+buddy.Name;return true;}
            if(SpeakingRange(p,buddy)){BeginChat(p,buddy);p.activity="Chatting • "+buddy.Name;return true;}
            if(!SocialSpot(p,buddy,home,p.socialX,p.socialZ)){ClearSocial(p);return false;}
            p.activity="Going to chat • "+buddy.Name;
            Walk(p,p.socialX,p.socialZ,dt,.20f);
            if(p.activity=="Route blocked")ClearSocial(p);
            return true;
        }
    }
}
