using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        // Derived, transient rest preference; saved Follow remains Follow.
        [NonSerialized] public int fieldPause;
        [NonSerialized] public float fieldPauseIdle,fieldPauseUntil,fieldPauseRetry,
            fieldPauseX,fieldPauseZ,fieldPauseLeaderX,fieldPauseLeaderZ;
        [NonSerialized] public int fieldPauseLevel;
    }
    public sealed partial class Expedition
    {
        bool FieldCoverAt(float x,float z)
        {
            if(level!=0)return inside!=null&&inside.Contains(x,z);
            if(Foxglove.Cover(x,z)||Math.Abs(x)<3.7f&&Math.Abs(z)<3.7f)return true;
            foreach(var h in nearby)if(h.Contains(x,z))return true;
            if(Math.Abs(x-Rainbreak.X)<2.18f&&Math.Abs(z-Rainbreak.Z)<5&&ByKey(Rainbreak.Lodge) is Parcel lodge)
            {
                float dz=lodge.z-lodge.d-z;return dz>.08f&&dz<2.51f;
            }
            return false;
        }
        bool FollowerBreakEligible(Resident p)
        {
            if(!FormationPresent(p)||p.order!=Order.Follow||driver!=0||boarding!=0||WalkingStairs||climb>0||
               health<=0||p.hp<40||p.bleedRate>0||p.woundSeverity>=50||p.thirst>=72||p.hunger>=72||
               p.fatigue<72||p.swing>0||p.hurt>0||p.reload>0||Combat||
               Range(p.x,p.z)>4.8f||Distance(0,0,vx,vz)>.16f||!Clear(X,Z,p.x,p.z)||
               !FieldCoverAt(X,Z)||level==0&&FireNear(p.x,p.z,ResidentHeatPlan))return false;
            // A visible nearby threat interrupts a voluntary, local rest.
            foreach(var e in enemies)
                if(e.hp>0&&!e.zooHealthy&&!e.Hidden&&e.level==level&&!e.stair.Active&&
                   p.Gap(e.x,e.z)<7&&VisualClear(p.x,p.z,e.x,e.z))return false;
            return true;
        }
        bool FollowerBreakValid(Resident p)
           =>p.fieldPause!=0&&p.fieldPauseLevel==level&&MealNow<p.fieldPauseUntil&&
             Range(p.fieldPauseLeaderX,p.fieldPauseLeaderZ)<.32f&&FollowerBreakEligible(p);
        bool FollowerBreakSpot(Resident p,float x,float z)
        {
            if(!FieldCoverAt(x,z)||Range(x,z)<1.05f||Range(x,z)>2.45f||!Free(x,z)||
               !Clear(p.x,p.z,x,z,movement:true,padding:.29f)||!Clear(X,Z,x,z)||
               level==0&&(FireNear(x,z,ResidentHeatPlan)||HeatOnRoute(p.x,p.z,x,z,ResidentHeatPlan))||
               (Car?.Contains(x,z,.44f)??false))return false;
            foreach(var q in camp.people)
                if(q!=p&&q.Active&&q.level==level&&!q.stair.Active&&!q.ride.Seated&&
                   (q.Gap(x,z)<.9f||q.fieldPause!=0&&Distance(q.fieldPauseX,q.fieldPauseZ,x,z)<.9f))return false;
            return true;
        }
        void EndFollowerBreak(Resident p)
        {
            if(p.fieldPause!=0)p.fieldPauseRetry=MealNow+18;
            p.fieldPause=0;p.fieldPauseIdle=0;
        }
        bool TryFollowerBreak(Resident p,float dt)
        {
            if(p.fieldPause!=0)
            {
                if(!FollowerBreakValid(p)||!FollowerBreakSpot(p,p.fieldPauseX,p.fieldPauseZ))
                {EndFollowerBreak(p);return false;}
                if(p.fieldPause==1&&p.Gap(p.fieldPauseX,p.fieldPauseZ)>.34f)
                {
                    p.activity="Finding a rest spot";Walk(p,p.fieldPauseX,p.fieldPauseZ,dt,.22f,true);
                    if(p.activity=="Route blocked")EndFollowerBreak(p);
                    return true;
                }
                if(!FieldCoverAt(p.x,p.z)){EndFollowerBreak(p);return false;}
                p.fieldPause=2;p.activity="Resting under cover";return true;
            }
            if(p.fatigue<78||MealNow<p.fieldPauseRetry||!FollowerBreakEligible(p))
            {p.fieldPauseIdle=0;return false;}
            p.fieldPauseIdle+=dt;
            if(p.fieldPauseIdle<2f)return false;
            float best=float.MaxValue,gx=p.x,gz=p.z;
            for(int i=0;i<16;i++)
            {
                float a=(i+p.id*3)*(float)Math.PI/8;
                for(int j=0;j<2;j++)
                {
                    float r=1.50f+j*.66f,x=X+r*(float)Math.Cos(a),z=Z+r*(float)Math.Sin(a);
                    float d=p.Gap(x,z);
                    if(d>=best||!FollowerBreakSpot(p,x,z))continue;
                    best=d;gx=x;gz=z;
                }
            }
            p.fieldPauseRetry=MealNow+18;
            if(best==float.MaxValue){p.fieldPauseIdle=0;return false;}
            p.fieldPause=1;p.fieldPauseX=gx;p.fieldPauseZ=gz;p.fieldPauseLevel=level;
            p.fieldPauseLeaderX=X;p.fieldPauseLeaderZ=Z;p.fieldPauseUntil=MealNow+18;
            p.waitRoute=0;p.activity="Finding a rest spot";
            return true;
        }
    }
}
