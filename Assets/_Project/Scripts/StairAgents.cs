using System;
using System.Collections.Generic;

namespace Greywood
{
    // One physical link per existing two-floor parcel pair. Approach, flight,
    // arrival and abandonment are explicit states; movement never changes level
    // until an actor reaches a clear destination landing.
    [Serializable]
    public sealed class StairTransit
    {
        public int source;
        public float progress=-1,remaining;
        public bool returning;
        [NonSerialized] public float navX,navZ,repath,trafficWait;
        [NonSerialized] public bool hasWaypoint;
        public bool Active=>source!=0;
        public bool InFlight=>Active && progress>=0;
        public void Begin(int id,float lifetime)
        {source=id;progress=-1;remaining=lifetime;returning=false;repath=trafficWait=0;hasWaypoint=false;}
        public void Clear()
        {source=0;progress=-1;remaining=0;returning=false;repath=trafficWait=0;hasWaypoint=false;}
    }

    public sealed partial class Infected {public StairTransit stair=new StairTransit();}
    public sealed partial class Resident {public StairTransit stair=new StairTransit();}

    public sealed partial class Expedition
    {
        const float StairGrid=.36f;
        bool StairLink(int id,out Fitting a,out Fitting b)
        {
            var h=ByKey(id);a=h?.Find(Fixture.Stairs);b=(h?.above??h?.below)?.Find(Fixture.Stairs);
            return a!=null && b!=null && Distance(a.X,a.Z,b.X,b.Z)>=.3f;
        }
        public float AgentStairHeight(StairTransit state)
        {
            if(state==null || !state.InFlight || !StairLink(state.source,out var a,out var b))return 0;
            return a.house.Elevation+(b.house.Elevation-a.house.Elevation)*state.progress;
        }
        public (float x,float z) StairAgentHeading(StairTransit state,float x,float z)
        {
            if(state==null || !state.Active || !StairLink(state.source,out var a,out var b))return (0,0);
            if(state.InFlight)return state.returning?(a.X-b.X,a.Z-b.Z):(b.X-a.X,b.Z-a.Z);
            return state.hasWaypoint?(state.navX-x,state.navZ-z):(a.X-x,a.Z-z);
        }
        public bool SeeStairAgent(StairTransit state)
        {
            return state!=null && state.InFlight && inside!=null && StairLink(state.source,out var a,out var b) &&
                (inside==a.house || inside==b.house) && inside.Room(X,Z)==0;
        }
        void QueueStairFollowers(Fitting a)
        {
            var source=a.house;
            int queuedEnemies=0;
            foreach(var e in enemies)
            {
                if(e.hp<=0 || e.level!=source.Level || e.stair.Active || e.Hidden || e.zooAnimal!=0 ||
                    e.injury==Affliction.Pinned || e.intent!=Intent.Hunt || e.memory<=0 ||
                    !source.Contains(e.x,e.z) || Distance(e.x,e.z,a.X,a.Z)>15)continue;
                if(queuedEnemies++>=8)break;
                e.stair.Begin(source.id,22);e.wind=0;
            }
            foreach(var p in camp.people)
            {
                if(!p.Active || !p.Following || p.level!=source.Level || p.stair.Active ||
                    !source.Contains(p.x,p.z))continue;
                p.stair.Begin(source.id,55);p.activity="Following to stairs";
            }
        }
        void CancelStairFollowers(int source)
        {
            void Cancel(StairTransit state)
            {
                if(state==null || state.source!=source)return;
                if(state.InFlight)state.returning=true;else state.Clear();
            }
            foreach(var e in enemies)Cancel(e.stair);
            foreach(var p in camp.people)Cancel(p.stair);
        }
        // Strong sound on another floor can draw a nearby, awake infected to
        // the connecting stairs, but never identifies the survivor through walls.
        void QueueHeardStair(Infected e,float x,float z,float radius)
        {
            if(inside==null || e.stair.Active || e.Hidden || e.zooAnimal!=0 || e.injury==Affliction.Pinned || radius<10 ||
                e.level==level || !inside.Contains(x,z))return;
            var other=inside.above??inside.below;
            var a=other?.Find(Fixture.Stairs);
            if(a==null || other.Level!=e.level || !other.Contains(e.x,e.z) ||
                Distance(e.x,e.z,a.X,a.Z)>Math.Min(9,radius*.32f))return;
            int queued=0;foreach(var q in enemies)if(q.stair.source==other.id)queued++;
            if(queued>=8)return;
            e.stair.Begin(other.id,19);e.wind=0;
        }
        // This geometry is independent of the player's active floor. Respect
        // locked/closed doors and furniture on the actual source floor.
        bool StairFloorFree(Parcel h,float x,float z,Fitting landing)
        {
            if(x<h.x-h.w+.29f || x>h.x+h.w-.29f || z<h.z-h.d+.29f || z>h.z+h.d-.29f)return false;
            foreach(var wall in h.walls)if(wall.Overlaps(x,z))return false;
            foreach(var ground in h.grounds)if(ground.Overlaps(x,z))return false;
            foreach(var o in h.items)if(o.Solid && o.Bounds.Overlaps(x,z))return false;
            if(landing!=null)
            {
                float start=h.z-h.d+1.06f,end=h.Divider-1.13f;
                if(end-start>.86f && new Block(landing.X,(start+end)*.5f,1.35f,end-start-.86f).Overlaps(x,z))return false;
            }
            return true;
        }
        bool StairFloorClear(Parcel h,float x,float z,float a,float b,Fitting landing)
        {
            if(!StairFloorFree(h,a,b,landing))return false;
            bool Hit(Block block)
            {
                float lo=0,hi=1;
                bool Axis(float delta,float start,float half)
                {
                    if(Math.Abs(delta)<.00001f)return Math.Abs(start)<half;
                    float p=(-half-start)/delta,q=(half-start)/delta;
                    lo=Math.Max(lo,Math.Min(p,q));hi=Math.Min(hi,Math.Max(p,q));return lo<=hi;
                }
                return Axis(a-x,x-block.x,block.w*.5f+.2901f) &&
                    Axis(b-z,z-block.z,block.d*.5f+.2901f) && hi>.0001f;
            }
            foreach(var wall in h.walls)if(Hit(wall))return false;
            foreach(var ground in h.grounds)if(Hit(ground))return false;
            foreach(var o in h.items)if(o.Solid && Hit(o.Bounds))return false;
            if(landing!=null)
            {
                float start=h.z-h.d+1.06f,end=h.Divider-1.13f;
                if(end-start>.86f && Hit(new Block(landing.X,(start+end)*.5f,1.35f,end-start-.86f)))return false;
            }
            return true;
        }
        // Small bounded breadth-first search of only the current building.
        // Replan at most a few times per second per actor, never the whole county.
        bool StairWaypoint(Fitting landing,float x,float z,out float a,out float b)
        {
            var h=landing.house;
            a=x;b=z;
            if(StairFloorClear(h,x,z,landing.X,landing.Z,landing)){a=landing.X;b=landing.Z;return true;}
            float left=h.x-h.w+.29f,back=h.z-h.d+.29f;
            int w=Math.Max(1,(int)((2*h.w-.58f)/StairGrid)+1),d=Math.Max(1,(int)((2*h.d-.58f)/StairGrid)+1);
            int sx=Math.Max(0,Math.Min(w-1,(int)Math.Round((x-left)/StairGrid))),sz=Math.Max(0,Math.Min(d-1,(int)Math.Round((z-back)/StairGrid)));
            int count=w*d;if(count>9000)return false;
            var parent=new int[count];var queue=new int[count];
            int start=sx+sz*w;int tail=1,head=0,best=start;
            queue[0]=start;parent[start]=-1;
            float score=Distance(x,z,landing.X,landing.Z);
            while(head<tail)
            {
                int k=queue[head++],ix=k%w,iz=k/w;
                float gx=left+ix*StairGrid,gz=back+iz*StairGrid;
                float gap=Distance(gx,gz,landing.X,landing.Z);
                if(gap<score){best=k;score=gap;}
                if(gap<.44f)break;
                void Add(int nx,int nz)
                {
                    if(nx<0 || nx>=w || nz<0 || nz>=d)return;
                    int j=nx+nz*w;if(parent[j]!=0)return;
                    float tx=left+nx*StairGrid,tz=back+nz*StairGrid;
                    if(!StairFloorClear(h,k==start?x:gx,k==start?z:gz,tx,tz,landing))return;
                    parent[j]=k+1;queue[tail++]=j;
                }
                Add(ix+1,iz);Add(ix-1,iz);Add(ix,iz+1);Add(ix,iz-1);
            }
            if(best==start || score>.68f)return false;
            while(parent[best]!=start+1)
            {
                if(parent[best]<=0)return false;
                best=parent[best]-1;
            }
            a=left+(best%w)*StairGrid;b=back+(best/w)*StairGrid;return true;
        }
        bool ApproachStair(StairTransit state,Fitting a,ref float x,ref float z,float dt,float speed)
        {
            if(Distance(x,z,a.X,a.Z)<.46f && a.house.Sight(x,z,a.X,a.Z))
            {x=a.X;z=a.Z;state.progress=0;return true;}
            state.repath-=dt;
            if(state.repath<=0 || state.hasWaypoint && Distance(x,z,state.navX,state.navZ)<.07f)
            {
                state.hasWaypoint=StairWaypoint(a,x,z,out state.navX,out state.navZ);
                state.repath=state.hasWaypoint?.30f:.45f;
            }
            if(!state.hasWaypoint)return false;
            float gap=Distance(x,z,state.navX,state.navZ);
            if(gap<.001f)return false;
            float scale=Math.Min(1,dt*speed/gap);
            float tx=x+(state.navX-x)*scale,tz=z+(state.navZ-z)*scale;
            if(StairFloorClear(a.house,x,z,tx,tz,a)){x=tx;z=tz;}
            else {state.repath=.15f;state.hasWaypoint=false;}
            return false;
        }
        bool StairExitClear(Fitting landing,StairTransit state)
        {
            if(level==landing.house.Level && Range(landing.X,landing.Z)<.83f)return false;
            foreach(var e in enemies)
                if(e.hp>0 && e.level==landing.house.Level && e.stair!=state && !e.stair.InFlight && Distance(e.x,e.z,landing.X,landing.Z)<.66f)return false;
            foreach(var p in camp.people)
                if(p.hp>0 && p.level==landing.house.Level && p.stair!=state && !p.stair.InFlight && p.Gap(landing.X,landing.Z)<.66f)return false;
            return true;
        }
        // Return values: 0 = approach/flight, 1 = arrived, -1 = returned/cancelled.
        int MoveStairAgent(StairTransit state,ref float x,ref float z,ref int actorLevel,float dt,float speed)
        {
            if(!StairLink(state.source,out var a,out var b) || actorLevel!=a.house.Level){state.Clear();return -1;}
            state.remaining-=dt;
            if(state.remaining<=0)
            {
                if(!state.InFlight){state.Clear();return -1;}
                state.returning=true;
            }
            if(!state.InFlight)
            {
                float gap=Distance(x,z,a.X,a.Z);
                float waitReach=StairWaitReach(b);
                if(gap<waitReach&&StairTrafficWait(state,a,b))
                {
                    state.trafficWait=Math.Min(60,state.trafficWait+dt);
                    YieldStairLanding(state,a,b,ref x,ref z,dt,speed);
                    return 0;
                }
                if(gap>=waitReach)state.trafficWait=0;
                // Don't enter while the player is standing on the source tread.
                if(Distance(x,z,a.X,a.Z)<.46f && level==a.house.Level && Range(a.X,a.Z)<.72f && !WalkingStairs)return 0;
                // Keep the entry tread free until the preceding actor has left it.
                if(Distance(x,z,a.X,a.Z)<.46f)
                {
                    bool occupied=false;
                    foreach(var e in enemies)if(e.hp>0 && e.stair!=state && e.stair.source==state.source && e.stair.InFlight && e.stair.progress<.13f)occupied=true;
                    foreach(var p in camp.people)if(p.hp>0 && p.stair!=state && p.stair.source==state.source && p.stair.InFlight && p.stair.progress<.13f)occupied=true;
                    if(occupied){state.trafficWait=Math.Min(60,state.trafficWait+dt);return 0;}
                }
                if(ApproachStair(state,a,ref x,ref z,dt,speed))state.trafficWait=0;return 0;
            }
            float dx=b.X-a.X,dz=b.Z-a.Z,dy=b.house.Elevation-a.house.Elevation;
            float length=(float)Math.Sqrt(dx*dx+dz*dz+dy*dy);
            float limit=1;
            if(WalkingStairs && stairSource==state.source)limit=Math.Max(0,stairProgress-.13f);
            // Queue behind another physical actor rather than stacking everyone on one tread.
            void QueueBehind(StairTransit other)
            {
                if(other!=state && other.source==state.source && other.InFlight && other.progress>state.progress+.0001f)
                    limit=Math.Min(limit,Math.Max(0,other.progress-.66f/length));
            }
            foreach(var e in enemies)if(e.hp>0)QueueBehind(e.stair);
            foreach(var p in camp.people)if(p.hp>0)QueueBehind(p.stair);
            float next=state.returning?Math.Max(0,state.progress-dt*speed/length):Math.Min(limit,state.progress+dt*speed/length);
            // If the leader stops, wait rather than sliding backwards.
            if(!state.returning)next=Math.Max(state.progress,next);
            if(next>=1 && !StairExitClear(b,state))next=.995f;
            x=a.X+dx*next;z=a.Z+dz*next;state.progress=next;
            if(state.returning && next<=0){state.Clear();return -1;}
            if(next>=1){actorLevel=b.house.Level;state.Clear();return 1;}
            return 0;
        }
        void StairBite(Infected e,float dt)
        {
            if(!WalkingStairs || !e.stair.InFlight || e.stair.returning || !StairLink(e.stair.source,out var a,out var b) ||
                (stairSource!=a.house.id && stairSource!=b.house.id))return;
            float dy=AgentStairHeight(e.stair)-StairHeight;
            float gap=(float)Math.Sqrt(Distance(e.x,e.z,X,Z)*Distance(e.x,e.z,X,Z)+dy*dy);
            if(gap>1.05f){e.wind=0;return;}
            if(e.wind<=0){if(e.cooldown<=0){e.wind=e.BiteWind;Sound?.Invoke("growl",e.x,e.z);}return;}
            e.wind=Math.Max(0,e.wind-dt);if(e.wind>0)return;
            int armor=Armor;health=Math.Max(0,health-pressure*((e.brute?22:12)-armor));
            bleeding=Math.Min(3,bleeding+1);MarkWound(e,armor);GarmentBiteWear(e);damageFlash=.32f;
            injuryX=X-e.x;injuryZ=Z-e.z;
            RecordCombatImpact(-1,level,X,Z,injuryX,injuryZ,e.crawler?ZoneHit.Leg:ZoneHit.Torso,CombatImpactKind.PlayerBite,true);
            e.cooldown=1.45f;Sound?.Invoke("bite",e.x,e.z);Tell("Infected on the stairs");
        }
        void TickStairAgents(float dt)
        {
            if(dt<=0)return;
            foreach(var e in enemies)
            {
                if(BabyPassive(e)){FreezeBabyInfected(e);continue;}
                if(!e.stair.Active)continue;
                if(e.hp<=0){e.stair.Clear();continue;}
                if(e.stagger>0){e.stagger=Math.Max(0,e.stagger-dt);continue;}
                e.cooldown-=dt;
                int result=MoveStairAgent(e.stair,ref e.x,ref e.z,ref e.level,dt,e.crawler?.58f:e.runner?1.55f:e.brute?.91f:1.12f);
                if(result==1){e.intent=Intent.Investigate;e.tx=e.x;e.tz=e.z;e.memory=4;e.wind=0;e.pathDelay=0;}
                else if(result==-1){e.intent=Intent.Search;e.memory=2;e.tx=e.x;e.tz=e.z;e.wind=0;}
                else StairBite(e,dt);
            }
            foreach(var p in camp.people)
            {
                if(!p.stair.Active)continue;
                if(!p.Active){p.stair.Clear();continue;}
                if(!p.Following && !p.stair.InFlight){p.stair.Clear();continue;}
                if(!p.Following && p.stair.InFlight)p.stair.returning=true;
                float oldX=p.x,oldZ=p.z;
                int result=MoveStairAgent(p.stair,ref p.x,ref p.z,ref p.level,dt,1.65f*p.FieldEndurance);
                p.faceX=p.x-oldX;p.faceZ=p.z-oldZ;
                p.activity=result==1?"Following":result==-1?"Waiting at landing":p.stair.InFlight?"On the stairs":"Walking to stairs";
                if(result!=0)p.waitRoute=0;
            }
        }
        bool RestoreAgentStairs()
        {
            bool Valid(StairTransit state,ref float x,ref float z,int actorLevel)
            {
                if(state==null)return false;
                if(!state.Active){state.Clear();return true;}
                if(!StairLink(state.source,out var a,out var b) || actorLevel!=a.house.Level ||
                    !(state.progress>=-1 && state.progress<1 && state.remaining>=-30 && state.remaining<=60))return false;
                if(state.InFlight){x=a.X+(b.X-a.X)*state.progress;z=a.Z+(b.Z-a.Z)*state.progress;}
                else if(!a.house.Contains(x,z))return false;
                state.repath=0;state.hasWaypoint=false;return true;
            }
            foreach(var e in enemies){e.stair??=new StairTransit();if(!Valid(e.stair,ref e.x,ref e.z,e.level))return false;}
            foreach(var p in camp.people){p.stair??=new StairTransit();if(!Valid(p.stair,ref p.x,ref p.z,p.level))return false;}
            return true;
        }
    }
}
