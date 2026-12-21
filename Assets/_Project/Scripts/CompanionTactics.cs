using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        const float WatchLeash=11.4f;

        bool ClearFriendlyLane(Resident shooter,Infected target,float x,float z)
        {
            float dx=target.x-x,dz=target.z-z,len=Distance(x,z,target.x,target.z);
            if(len<.4f)return true;
            dx/=len;dz/=len;
            bool Between(float px,float pz,float radius)
            {
                float a=px-x,b=pz-z,along=a*dx+b*dz;
                return along>.20f && along<len-.18f && Math.Abs(a*dz-b*dx)<radius;
            }
            if(shooter.level==level && health>0 && Between(X,Z,.42f))return false;
            foreach(var other in camp.people)
                if(other!=shooter && other.level==shooter.level && other.hp>0 && (other.Active || other.seen) &&
                   Between(other.x,other.z,.38f))return false;
            return true;
        }

        bool ClearWatch(Resident p,float x,float z)
        {
            var home=Base(p.homeId);
            return Distance(x,z,home.GateX,home.GateZ)<=WatchLeash;
        }

        bool ResetWatch(Resident p,float nearest,float dt)
        {
            if(nearest<=2.15f || ClearWatch(p,p.x,p.z))return false;
            var home=Base(p.homeId);
            Walk(p,home.GateX,home.GateZ,dt,1.2f);
            p.activity="Returning to the watch post";
            return true;
        }

        bool FindFiringLane(Resident p,Infected target,bool guard,float dt)
        {
            if(!guard && (!p.team || p.order is Order.Stay or Order.Hold or Order.Avoid or Order.Return))return false;
            float dx=target.x-p.x,dz=target.z-p.z,len=Math.Max(.01f,p.Gap(target.x,target.z));
            dx/=len;dz/=len;
            for(int i=0;i<4;i++)
            {
                float shift=(i%2==p.id%2?1:-1)*(i<2?1.26f:1.82f);
                float a=p.x+dz*shift-dx*.27f,b=p.z-dx*shift-dz*.27f;
                if(guard&&!ClearWatch(p,a,b) || !Free(a,b) || !Clear(p.x,p.z,a,b,movement:true,padding:.29f) ||
                    !VisualClear(a,b,target.x,target.z) || !ClearFriendlyLane(p,target,a,b))continue;
                if(p.team && Distance(a,b,X,Z)>8f && Distance(a,b,X,Z)>p.Gap(X,Z))continue;
                Walk(p,a,b,dt,.18f);return true;
            }
            return false;
        }

        void FallBack(Resident p,Infected target,bool guard,float dt)
        {
            float heading=(float)Math.Atan2(p.z-target.z,p.x-target.x);
            const float stride=1.75f;
            float best=-100,pa=p.x,pb=p.z;
            for(int i=0;i<9;i++)
            {
                float offset=i==0?0:((i+1)/2)*.44f*(i%2==p.id%2?1:-1);
                float angle=heading+offset;
                float a=p.x+stride*(float)Math.Cos(angle),b=p.z+stride*(float)Math.Sin(angle);
                if(!Free(a,b) || !Clear(p.x,p.z,a,b,movement:true,padding:.29f))continue;
                float safe=8;
                foreach(var e in enemies)
                    if(e.hp>0 && e.level==p.level && !e.zooHealthy)
                        safe=Math.Min(safe,Distance(a,b,e.x,e.z));
                float score=safe-.22f*Math.Abs(offset);
                if(guard && !ClearWatch(p,a,b))score-=.95f;
                if(p.team && Distance(a,b,X,Z)>p.Gap(X,Z)+1.5f)score-=.35f;
                if(score<=best)continue;
                best=score;pa=a;pb=b;
            }
            if(best>-100)Walk(p,pa,pb,dt,.16f);
        }
    }
}
