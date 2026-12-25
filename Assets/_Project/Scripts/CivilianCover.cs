using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        // Short-lived response to an actually observed threat, not a new order.
        [NonSerialized] public bool civilianCover,civilianMercyStandOff;
        [NonSerialized] public float civilianX,civilianZ,civilianUntil,civilianRetry;
        [NonSerialized] public int civilianHome;
        [NonSerialized] public Duty civilianDuty;
    }
    public sealed partial class Expedition
    {
        // A patient asked to wait at Mercy can seek actual cover inside
        // the current hospital instead of blindly standing in an exposed
        // position. Her reserved settlement may be far away; it does not
        // define the local cover search. Nothing changes for ordinary escorts.
        Parcel ScoutCoverSite(Resident p)
        {
            if(!p.EscortScouting||p.level!=0||level!=0)return null;
            var h=ByKey(Parcel.Mercy);
            return h?.Contains(p.x,p.z)==true?h:null;
        }
        bool CivilianCoverEligible(Resident p,Settlement home)
        {
            if(ScoutCoverSite(p)!=null)
                return p.hp>0&&!p.ride.Active&&!p.stair.Active&&Range(p.x,p.z)<33&&
                    !FireNear(p.x,p.z,ResidentHeatPlan);
            return p.joined&&!p.team&&!p.escort&&!p.courier.Active&&!p.courier.HasCargo&&
                !p.ride.Active&&!p.stair.Active&&p.level==0&&level==0&&home!=null&&home.claimed&&
                p.job is Duty.Rest or Duty.Farmer or Duty.Builder or Duty.Cook&&
                p.salvageLoad==0&&p.Gap(home.X,home.Z)<17&&Range(p.x,p.z)<33&&
                p.hp>=85&&p.bleedRate==0&&p.woundSeverity<25&&CareReason(p)==null&&
                !FireNear(p.x,p.z,ResidentHeatPlan);
        }
        void EndCivilianCover(Resident p)
        {
            if(p.civilianCover)p.civilianRetry=MealNow+8;
            p.civilianCover=false;p.civilianMercyStandOff=false;
        }
        bool CivilianSpot(Resident p,Settlement home,float x,float z)
        {
            var scout=ScoutCoverSite(p);
            if(!Free(x,z)||(scout!=null?!scout.Contains(x,z):Distance(x,z,home.X,home.Z)>=17)||Range(x,z)<.86f||
               FireNear(x,z,ResidentHeatPlan)||HeatOnRoute(p.x,p.z,x,z,ResidentHeatPlan)||
               !Clear(p.x,p.z,x,z,movement:true,padding:.29f)||(Car?.Contains(x,z,.44f)??false))return false;
            foreach(var q in camp.people)
                if(q!=p&&q.Active&&q.level==p.level&&!q.ride.Seated&&!q.stair.Active&&
                   (q.Gap(x,z)<.9f||q.civilianCover&&Distance(q.civilianX,q.civilianZ,x,z)<.9f))return false;
            return true;
        }
        bool MercyStandOffVisibleThreat(Resident p)
        {
            foreach(var e in enemies)
                if(e.hp>0&&!e.zooHealthy&&!e.Hidden&&e.level==p.level&&p.Gap(e.x,e.z)<6&&
                    VisualClear(p.x,p.z,e.x,e.z))return true;
            return false;
        }
        // Proactive distance from a known exit while the patient is held.
        // Use actual geometry and sight, not a hidden enemy or safety flag.
        bool TryMercyStandOff(Resident p,Settlement home,float dt)
        {
            if(!p.EscortScouting||!MercyRearHoldScoutAdvice(p))return false;
            var h=ScoutCoverSite(p);var rear=h?.Find(Fixture.Window);
            if(rear==null||!rear.Solid||rear.state.broken||p.Gap(rear.X,rear.Z)>=4.0f||MercyStandOffVisibleThreat(p))return false;
            float gx=p.x,gz=p.z,best=float.MaxValue;
            for(int i=-3;i<=3;i++)for(int j=2;j<=5;j++)
            {
                float a=h.x+i*.95f,b=h.Divider+j*.78f;
                float gap=p.Gap(a,b),rearGap=Distance(rear.X,rear.Z,a,b);
                if(h.Room(a,b)<=0||gap<.8f||gap>4.5f||rearGap<4.0f||
                    rearGap<p.Gap(rear.X,rear.Z)+.75f||!CivilianSpot(p,home,a,b))continue;
                float score=gap+(VisualClear(rear.X,rear.Z-.55f,a,b)?2f:0f);
                if(score>=best)continue;
                best=score;gx=a;gz=b;
            }
            if(best==float.MaxValue)return false;
            p.civilianCover=true;p.civilianMercyStandOff=true;p.civilianHome=h.id;p.civilianDuty=p.job;
            p.civilianX=gx;p.civilianZ=gz;p.civilianUntil=MealNow+20;
            p.civilianRetry=MealNow+8;p.waitRoute=0;p.task=0;
            CancelWaterBreak(p);if(p.socialBuddy!=0)ClearSocial(p);
            p.activity="Moving away from the rear exit";Walk(p,gx,gz,dt,.58f);
            return true;
        }
        bool TryCivilianCover(Resident p,Settlement home,float dt)
        {
            if(!CivilianCoverEligible(p,home)){EndCivilianCover(p);return false;}
            int coverSite=ScoutCoverSite(p)?.id??home.id;
            if(p.civilianMercyStandOff&&MercyStandOffVisibleThreat(p))
            {EndCivilianCover(p);p.civilianRetry=0;}
            if(p.civilianCover)
            {
                if(p.civilianHome!=coverSite||p.civilianDuty!=p.job||MealNow>=p.civilianUntil||
                   !CivilianSpot(p,home,p.civilianX,p.civilianZ))
                {EndCivilianCover(p);return false;}
                if(p.Gap(p.civilianX,p.civilianZ)>.48f)
                {
                    p.activity=p.civilianMercyStandOff?"Moving away from the rear exit":"Moving behind cover";
                    Walk(p,p.civilianX,p.civilianZ,dt,p.civilianMercyStandOff?.58f:.38f);
                    if(p.activity=="Route blocked")EndCivilianCover(p);
                }
                else p.activity=p.civilianMercyStandOff?"Waiting away from the rear exit":"Waiting behind cover";
                return true;
            }
            if(MealNow<p.civilianRetry)return false;
            Infected cue=null;float nearest=6;
            foreach(var e in enemies)
            {
                if(e.hp<=0||e.zooHealthy||e.Hidden||e.level!=p.level||e.stair.Active)continue;
                float gap=p.Gap(e.x,e.z);
                if(gap>=nearest||gap<=2.6f||!VisualClear(p.x,p.z,e.x,e.z))continue;
                nearest=gap;cue=e;
            }
            if(cue==null)return TryMercyStandOff(p,home,dt);
            // Search a small local fan away from the observed actor. Only
            // accept real direct walkable cover that breaks sight from that
            // observed point. Never route toward a hidden actor.
            float a=(float)Math.Atan2(p.z-cue.z,p.x-cue.x),best=float.MaxValue;
            float gx=p.x,gz=p.z;
            for(int i=0;i<15;i++)
            {
                float angle=a+(i==0?0:((i+1)/2)*.23f*(i%2==0?1:-1));
                for(int j=0;j<3;j++)
                {
                    float radius=1.6f+j*1.2f;
                    float x=p.x+radius*(float)Math.Cos(angle),z=p.z+radius*(float)Math.Sin(angle);
                    if(radius>=best||Distance(cue.x,cue.z,x,z)<nearest+.2f||!CivilianSpot(p,home,x,z)||
                       VisualClear(cue.x,cue.z,x,z)||
                       VisualClear(cue.x,cue.z,x-.49f*(float)Math.Cos(angle),z-.49f*(float)Math.Sin(angle)))continue;
                    // The movement itself may not create an avoidably closer
                    // encounter with another currently visible infected.
                    bool unsafeSpot=false;
                    foreach(var e in enemies)
                        if(e.hp>0&&!e.zooHealthy&&!e.Hidden&&e.level==p.level&&!e.stair.Active&&
                           p.Gap(e.x,e.z)<6&&VisualClear(p.x,p.z,e.x,e.z)&&
                           Distance(e.x,e.z,x,z)<p.Gap(e.x,e.z)-.15f){unsafeSpot=true;break;}
                    if(unsafeSpot)continue;
                    best=radius;gx=x;gz=z;
                }
            }
            p.civilianRetry=MealNow+8;
            if(best==float.MaxValue)return false;
            p.civilianCover=true;p.civilianMercyStandOff=false;p.civilianHome=coverSite;p.civilianDuty=p.job;
            p.civilianX=gx;p.civilianZ=gz;p.civilianUntil=MealNow+12;
            p.waitRoute=0;p.task=0;
            CancelWaterBreak(p);
            if(p.socialBuddy!=0)ClearSocial(p);
            p.activity="Moving behind cover";Walk(p,gx,gz,dt,.38f);
            return true;
        }
    }
}
