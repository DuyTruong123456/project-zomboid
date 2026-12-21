using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        const float StairQueueReach=1.55f;
        bool PlayerIncoming(Fitting b)=>WalkingStairs&&stairSource==b.house.id;
        float StairWaitReach(Fitting b)=>PlayerIncoming(b)?1.84f:StairQueueReach;
        // A flight belongs to a physical pair of parcel landings, not just the
        // source floor ID. Existing in-flight saves keep their actual progress.
        bool OpposingStairFlight(int source,int dest)
        {
            if(WalkingStairs&&stairSource==dest)return true;
            bool Blocks(StairTransit s)=>s.InFlight&&(s.source==dest||s.source==source&&s.returning);
            foreach(var e in enemies)if(e.hp>0&&Blocks(e.stair))return true;
            foreach(var p in camp.people)if(p.Active&&Blocks(p.stair))return true;
            return false;
        }
        bool StairTrafficWait(StairTransit state,Fitting a,Fitting b)
        {
            int source=a.house.id,dest=b.house.id;
            if(OpposingStairFlight(source,dest))return true;
            bool occupied=WalkingStairs&&stairSource==source;
            float oldestOpposing=0;
            void Consider(StairTransit other)
            {
                if(other==state||!other.Active)return;
                if(other.source==source&&other.InFlight)occupied=true;
                if(other.source==dest&&!other.InFlight)oldestOpposing=Math.Max(oldestOpposing,other.trafficWait);
            }
            foreach(var e in enemies)if(e.hp>0)Consider(e.stair);
            foreach(var p in camp.people)if(p.Active&&p.Following)Consider(p.stair);
            // Drain existing traffic when the other landing has a queue;
            // with a clear flight the earlier arrival may board first.
            return oldestOpposing>0&&(occupied||oldestOpposing>state.trafficWait+.001f);
        }
        bool StairYieldWaypoint(Fitting landing,float x,float z,out float tx,out float tz)
        {
            const int side=21,mid=10,count=side*side;const float grid=.24f;
            tx=x;tz=z;
            int sx=Math.Max(0,Math.Min(side-1,(int)Math.Round((x-landing.X)/grid)+mid));
            int sz=Math.Max(0,Math.Min(side-1,(int)Math.Round((z-landing.Z)/grid)+mid));
            int start=sx+sz*side,head=0,tail=1,found=-1;
            var parent=new int[count];var queue=new int[count];queue[0]=start;parent[start]=-1;
            float XAt(int k)=>landing.X+(k%side-mid)*grid;
            float ZAt(int k)=>landing.Z+(k/side-mid)*grid;
            while(head<tail)
            {
                int k=queue[head++];float a=k==start?x:XAt(k),b=k==start?z:ZAt(k);
                if(k!=start&&Distance(a,b,landing.X,landing.Z)>1.51f){found=k;break;}
                for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++)
                {
                    if(dx==0&&dz==0)continue;int ix=k%side+dx,iz=k/side+dz;
                    if(ix<0||ix>=side||iz<0||iz>=side)continue;
                    int n=ix+iz*side;
                    if(parent[n]!=0||!StairFloorClear(landing.house,a,b,XAt(n),ZAt(n),landing))continue;
                    parent[n]=k+1;queue[tail++]=n;
                }
            }
            if(found<0)return false;
            while(parent[found]!=start+1)found=parent[found]-1;
            tx=XAt(found);tz=ZAt(found);return true;
        }
        void YieldStairLanding(StairTransit state,Fitting a,Fitting b,ref float x,ref float z,float dt,float speed)
        {
            // A player must already clear a larger hostile landing radius.
            // Reserve that existing safety margin too while they're incoming.
            bool incomingPlayer=PlayerIncoming(b);
            float clearance=incomingPlayer?1.49f:.98f;
            float radius=incomingPlayer?1.73f:1.24f;
            float fromGap=Distance(x,z,a.X,a.Z);
            if(fromGap>clearance)return;
            float best=float.PositiveInfinity,tx=x,tz=z;
            for(int ring=0;ring<(incomingPlayer?8:1);ring++)
            for(int i=0;i<(incomingPlayer?24:12);i++)
            {
                float angle=i*(float)Math.PI/(incomingPlayer?12:6);
                float sample=incomingPlayer?(ring<4?1.52f+ring*.11f:1.42f-(ring-4)*.13f):radius;
                if(sample<fromGap+.09f)continue;
                float u=a.X+sample*(float)Math.Cos(angle),v=a.Z+sample*(float)Math.Sin(angle);
                if(!StairFloorClear(a.house,x,z,u,v,a))continue;
                if(level==a.house.Level&&Range(u,v)<.76f)continue;
                bool occupied=false;
                foreach(var e in enemies)if(e.hp>0&&e.level==a.house.Level&&!e.stair.InFlight&&e.stair!=state&&Distance(e.x,e.z,u,v)<.72f)occupied=true;
                foreach(var p in camp.people)if(p.hp>0&&p.level==a.house.Level&&!p.stair.InFlight&&p.stair!=state&&p.Gap(u,v)<.72f)occupied=true;
                if(occupied)continue;
                float gap=Distance(x,z,u,v);
                float score=gap+(sample<=clearance?5:0);
                if(score<best){best=score;tx=u;tz=v;}
            }
            if(incomingPlayer&&best>=5&&StairYieldWaypoint(a,x,z,out float wx,out float wz))
            {tx=wx;tz=wz;best=Distance(x,z,tx,tz);}
            if(float.IsPositiveInfinity(best))return;
            float distance=Distance(x,z,tx,tz);
            if(distance<.001f)return;
            float k=Math.Min(1,dt*speed/distance);
            float nx=x+(tx-x)*k,nz=z+(tz-z)*k;
            if(StairFloorClear(a.house,x,z,nx,nz,a)){x=nx;z=nz;state.hasWaypoint=false;state.repath=0;}
        }
    }
}
