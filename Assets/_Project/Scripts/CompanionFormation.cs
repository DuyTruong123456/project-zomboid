using System;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class Resident
    {
        // Navigation goals are derived from actual player motion and roster order,
        // never persisted as a teleport location or a second copy of a resident.
        [NonSerialized] public bool formationGoal,formationOrbit;
        [NonSerialized] public int formationQueue=-1;
        [NonSerialized] public float formationX,formationZ,formationOrbitX,formationOrbitZ,formationOrbitLeaderX,formationOrbitLeaderZ;
    }
    public sealed partial class Expedition
    {
        const float FormationClearance=.90f;
        [NonSerialized] readonly List<(float x,float z)> formationTrail=new();
        [NonSerialized] bool formationReady;
        [NonSerialized] bool formationQuietInput;
        [NonSerialized] int formationLevel;
        [NonSerialized] float formationLastX,formationLastZ,formationHeadingX=1,formationHeadingZ,formationNarrowTime;
        public bool CompanionSingleFile=>formationNarrowTime>0;
        public int CompanionQueueRank(Resident p)=>CompanionSingleFile&&FormationPresent(p)?p.formationQueue:-1;
        bool FormationFollower(Resident p)=>p!=null&&p.hp>0&&p.joined&&p.team&&!p.escort&&!p.courier.Active&&
            p.order is Order.Follow or Order.Avoid or Order.Regroup or Order.Attack;
        bool FormationPresent(Resident p)=>FormationFollower(p)&&p.level==level&&!p.stair.Active&&!p.ride.Active;
        // Explicit Avoid + actual player crouch permits a nearby teammate
        // to move quietly; this is not blanket invisibility or an attack order.
        public bool QuietCompanion(Resident p)=>formationQuietInput&&health>0&&driver==0&&boarding==0&&!WalkingStairs&&
            FormationPresent(p)&&p.order==Order.Avoid&&p.hp>=45&&p.bleedRate<=0&&
            p.Gap(X,Z)<=7.5f&&p.swing<=0&&p.reload<=0&&
            p.activity is not ("Retreating" or "Retreating to protect wound" or "Defending" or "Reloading" or "Changing firing lane");
        public bool CriticalFollower(Resident p)=>FormationFollower(p)&&(p.hp<35||p.bleedRate>=1.2f||p.woundSeverity>=75);

        // Stable order is the actual roster, not id parity or proximity on a frame.
        // Reserve the same rank for a following member temporarily using stairs or a ride.
        public int CompanionSlot(Resident p)
        {
            if(!FormationFollower(p))return -1;
            int rank=0;foreach(var q in camp.people)if(FormationFollower(q)&&q.id<p.id)rank++;
            return rank;
        }
        public bool CompanionFormationGoal(Resident p,out float x,out float z)
        {
            x=z=0;
            if(!formationReady||driver!=0||boarding!=0||WalkingStairs||climb>0||!FormationPresent(p)||!p.formationGoal)return false;
            x=p.formationX;z=p.formationZ;return true;
        }
        void FormationHeading(float dx,float dz)
        {
            float length=Distance(0,0,dx,dz);
            if(length>0.001f){formationHeadingX=dx/length;formationHeadingZ=dz/length;}
        }
        void ResetFormationNavigation()
        {
            if(!formationReady)return;
            formationReady=false;formationTrail.Clear();formationNarrowTime=0;
            foreach(var p in camp.people){p.formationGoal=p.formationOrbit=false;p.formationQueue=-1;}
        }
        void UpdateFormation(float dt)
        {
            bool any=false;
            foreach(var p in camp.people){p.formationGoal=false;if(FormationFollower(p))any=true;if(!FormationPresent(p)){p.formationOrbit=false;p.formationQueue=-1;}}
            if(!any){formationReady=false;formationTrail.Clear();formationNarrowTime=0;return;}
            bool reversed=false,wasNarrow=CompanionSingleFile;
            float movement=formationReady?Distance(formationLastX,formationLastZ,X,Z):float.MaxValue;
            if(!formationReady||formationLevel!=level||movement>6.5f)
            {
                // Floor changes, boarding/exiting or reloading never use history from another location.
                formationTrail.Clear();formationTrail.Add((X,Z));foreach(var member in camp.people){member.formationOrbit=false;member.formationQueue=-1;}
                wasNarrow=false;
                formationReady=true;formationLevel=level;formationNarrowTime=0;
                FormationHeading(FaceX,FaceZ);
            }
            else if(movement>.010f)
            {
                float dx=(X-formationLastX)/movement,dz=(Z-formationLastZ)/movement;
                // Aim or camera direction while standing is not a movement command.
                float alpha=Math.Min(1,Math.Max(.10f,dt*11));
                if(formationHeadingX*dx+formationHeadingZ*dz<-.65f){FormationHeading(dx,dz);reversed=true;}
                else FormationHeading(formationHeadingX+(dx-formationHeadingX)*alpha,formationHeadingZ+(dz-formationHeadingZ)*alpha);
                var tail=formationTrail[formationTrail.Count-1];
                if(Distance(tail.x,tail.z,X,Z)>=.36f)
                {
                    formationTrail.Add((X,Z));
                    if(formationTrail.Count>41)formationTrail.RemoveAt(0);
                }
            }
            formationLastX=X;formationLastZ=Z;
            bool narrow=AtDoor||!FormationLeaderSpot(X+formationHeadingZ*1.34f,Z-formationHeadingX*1.34f)||
                !FormationLeaderSpot(X-formationHeadingZ*1.34f,Z+formationHeadingX*1.34f);
            if(!narrow)foreach(var o in local)
            {
                if((o.kind is Fixture.Door or Fixture.InnerDoor)&&Range(o.X,o.Z)<1.56f){narrow=true;break;}
            }
            if(!narrow)foreach(var p in camp.people)if(FormationPresent(p))
            {
                Wedge(CompanionSlot(p),false,out float x,out float z);
                if(!FormationLeaderSpot(x,z)){narrow=true;break;}
            }
            // Short hysteresis avoids oscillating sideways as the player clears a doorway.
            formationNarrowTime=narrow?.55f:Math.Max(0,formationNarrowTime-dt);
            // Plan in rank order before movement. A sharp U-turn can fold a trail
            // over itself; reserve distinct points and fall back instead of stacking.
            int count=0;
            if(CompanionSingleFile)
            {
                bool rebuild=!wasNarrow||reversed;int mask=0;
                foreach(var p in camp.people)if(FormationPresent(p))
                {
                    count++;if(p.formationQueue<0||p.formationQueue>=16||(mask&(1<<p.formationQueue))!=0)rebuild=true;
                    else mask|=1<<p.formationQueue;
                }
                if(mask!=(1<<count)-1)rebuild=true;
                if(rebuild)
                {
                    // At a doorway, the physical front member enters first. The
                    // resulting queue order is retained until the narrow section exits.
                    foreach(var p in camp.people)p.formationQueue=-1;
                    for(int rank=0;rank<count;rank++)
                    {
                        Resident best=null;float gap=float.MaxValue;
                        foreach(var p in camp.people)
                            if(FormationPresent(p)&&p.formationQueue<0&&(p.Gap(X,Z)<gap-.001f||
                               Math.Abs(p.Gap(X,Z)-gap)<.001f&&p.id<(best?.id??1000)))
                            {best=p;gap=p.Gap(X,Z);}
                        if(best!=null)best.formationQueue=rank;
                    }
                }
            }
            else foreach(var p in camp.people){p.formationQueue=-1;if(FormationFollower(p))count++;}
            for(int rank=0;rank<count;rank++)
            {
                var p=camp.people.Find(q=>FormationPresent(q)&&(CompanionSingleFile?q.formationQueue:CompanionSlot(q))==rank);
                if(p==null||!FindFormationGoal(p,rank,out float x,out float z))continue;
                p.formationX=x;p.formationZ=z;p.formationGoal=true;
            }
        }
        void Wedge(int rank,bool critical,out float x,out float z)
        {
            float depth=rank<2?1.78f:3.05f+(rank-2)*1.18f;
            float side=rank==0?1.16f:rank==1?-1.16f:rank%2==0?0:.86f;
            if(critical)depth+=.58f;
            FormationOffset(depth,side,out x,out z);
        }
        void FormationOffset(float depth,float side,out float x,out float z)
        {
            x=X-formationHeadingX*depth+formationHeadingZ*side;
            z=Z-formationHeadingZ*depth-formationHeadingX*side;
        }
        bool FormationLeaderSpot(float x,float z)=>Free(x,z)&&Clear(X,Z,x,z,movement:true,padding:.29f)&&
            (level!=0||!HeatOnRoute(X,Z,x,z,ResidentHeatPlan));
        // Sample distance along the player’s actual, bounded movement trail rather
        // than a line through a wall. At a bend, the farther rank stays before it.
        bool FormationTrailBack(float distance,out float x,out float z)
        {
            x=X;z=Z;
            for(int i=formationTrail.Count-1;i>=0;i--)
            {
                var b=formationTrail[i];float gap=Distance(x,z,b.x,b.z);
                if(gap<.001f)continue;
                if(distance<=gap)
                {float t=distance/gap;x+=(b.x-x)*t;z+=(b.z-z)*t;return true;}
                distance-=gap;x=b.x;z=b.z;
            }
            return false;
        }
        bool FormationSpot(Resident p,float x,float z,bool leaderClear,bool reserve=true)
        {
            if(Range(x,z)<.92f||!Free(x,z)||leaderClear&&!FormationLeaderSpot(x,z)||
                (Car?.Contains(x,z,.44f)??false)||level==0&&FireNear(x,z,ResidentHeatPlan))return false;
            foreach(var q in camp.people)
            {
                if(q==p||q.hp<=0||q.level!=level||q.stair.InFlight||q.ride.Seated)continue;
                if(reserve&&q.formationGoal&&Distance(x,z,q.formationX,q.formationZ)<FormationClearance)return false;
                if(!FormationFollower(q)&&(q.Active||q.seen)&&q.Gap(x,z)<.72f)return false;
            }
            float danger=CriticalFollower(p)?2.7f:1.0f;
            foreach(var e in enemies)
                if(e.hp>0&&e.level==level&&!e.zooHealthy&&!e.stair.InFlight&&Distance(x,z,e.x,e.z)<danger)return false;
            return !CriticalFollower(p)||CriticalFormationRoute(p,x,z);
        }
        bool CriticalFormationRoute(Resident p,float x,float z)
        {
            float dx=x-p.x,dz=z-p.z,span=dx*dx+dz*dz;
            if(span<.001f)return true;
            foreach(var e in enemies)
            {
                if(e.hp<=0||e.level!=p.level||e.zooHealthy||e.stair.InFlight||p.Gap(e.x,e.z)>9||
                    !VisualClear(p.x,p.z,e.x,e.z))continue;
                float t=Math.Max(0,Math.Min(1,((e.x-p.x)*dx+(e.z-p.z)*dz)/span));
                if(t>.06f&&Distance(p.x+t*dx,p.z+t*dz,e.x,e.z)<1.9f)return false;
            }
            return true;
        }
        bool FindFormationGoal(Resident p,int rank,out float x,out float z)
        {
            if(!CompanionSingleFile)
            {
                Wedge(rank,CriticalFollower(p),out x,out z);
                if(FormationSpot(p,x,z,true))return true;
            }
            float depth=1.42f+rank*1.23f;
            if(FormationTrailBack(depth,out x,out z)&&FormationSpot(p,x,z,false))return true;
            FormationOffset(depth,0,out x,out z);
            if(FormationSpot(p,x,z,true))return true;
            // A blocked recent trail or occupied flank is not a reason to push a
            // teammate through geometry. Try a finite set of actual clear anchors.
            float preferred=rank==0?1:rank==1?-1:0;
            for(int i=0;i<12;i++)
            {
                float side=i==0?preferred:i%2==1?1.15f+i/2*.22f:-1.15f-i/2*.22f;
                float rear=1.2f+rank*.55f+(i/4)*.65f;
                FormationOffset(rear,side,out x,out z);
                if(FormationSpot(p,x,z,true))return true;
            }
            x=p.x;z=p.z;return false;
        }
        void FollowFormation(Resident p,float dt)
        {
            if(!p.formationGoal){p.activity="Waiting for clear formation route";return;}
            float x=p.formationX,z=p.formationZ;
            // Open-field turnarounds can put a companion in front of the leader.
            // Orbit a clear shoulder rather than walk straight through the player.
            bool orbit=p.formationOrbit&&!CompanionSingleFile&&Range(p.formationOrbitLeaderX,p.formationOrbitLeaderZ)<.62f&&
                p.Gap(p.formationOrbitX,p.formationOrbitZ)>.30f&&FormationSpot(p,p.formationOrbitX,p.formationOrbitZ,true,false)&&
                Clear(p.x,p.z,p.formationOrbitX,p.formationOrbitZ,movement:true,padding:.29f);
            if(orbit){x=p.formationOrbitX;z=p.formationOrbitZ;}
            else p.formationOrbit=false;
            if(!orbit&&!CompanionSingleFile&&p.Gap(X,Z)<2.45f)
            {
                float dx=x-p.x,dz=z-p.z,v=dx*dx+dz*dz;
                float t=v<.0001f?0:Math.Max(0,Math.Min(1,((X-p.x)*dx+(Z-p.z)*dz)/v));
                if(t>.10f&&t<.93f&&Range(p.x+dx*t,p.z+dz*t)<.79f)
                {
                    float heading=(float)Math.Atan2(p.z-Z,p.x-X);
                    float front=(p.x-X)*formationHeadingX+(p.z-Z)*formationHeadingZ;
                    float best=float.MaxValue,bestX=x,bestZ=z;
                    for(int i=0;i<4;i++)
                    {
                        float turn=(i%2==0?1:-1)*(i<2?.78f:1.15f);
                        float radius=i<2?1.55f:1.96f;
                        float a=X+radius*(float)Math.Cos(heading+turn),b=Z+radius*(float)Math.Sin(heading+turn);
                        if(!FormationSpot(p,a,b,true,false)||!Clear(p.x,p.z,a,b,movement:true,padding:.29f))continue;
                        if(camp.people.Exists(q=>q!=p&&q.hp>0&&q.level==level&&q.Active&&q.Gap(a,b)<.72f))continue;
                        // On a turnaround the two members initially keep their current
                        // shoulders, orbiting toward the rear instead of crossing in front.
                        float along=(a-X)*formationHeadingX+(b-Z)*formationHeadingZ;
                        float score=Distance(a,b,x,z)+(front>-.18f?3.6f*along:0);
                        if(score<best){best=score;bestX=a;bestZ=b;}
                    }
                    if(best<float.MaxValue)
                    {
                        p.formationOrbit=true;p.formationOrbitX=bestX;p.formationOrbitZ=bestZ;
                        p.formationOrbitLeaderX=X;p.formationOrbitLeaderZ=Z;
                    }
                    x=bestX;z=bestZ;
                }
            }
            if(!CompanionSingleFile&&!p.formationOrbit)
            {
                // Two swapped shoulder slots can meet behind the leader. The
                // lower roster rank keeps its path; the other takes a clear side
                // detour and then resumes its own slot.
                float dx=x-p.x,dz=z-p.z,v=dx*dx+dz*dz;
                bool yield=false;
                foreach(var q in camp.people)
                {
                    if(q==p||!FormationPresent(q)||CompanionSlot(q)>=CompanionSlot(p)||p.Gap(q.x,q.z)>2.2f||v<.001f)continue;
                    float t=Math.Max(0,Math.Min(1,((q.x-p.x)*dx+(q.z-p.z)*dz)/v));
                    if(t>.01f&&Distance(p.x+t*dx,p.z+t*dz,q.x,q.z)<.80f){yield=true;break;}
                }
                if(yield)
                {
                    float len=(float)Math.Sqrt(v),best=float.MaxValue,bestX=x,bestZ=z;
                    for(int i=0;i<4;i++)
                    {
                        float shift=(i%2==0?1:-1)*(i<2?1.28f:1.85f);
                        float a=p.x+dz/len*shift,b=p.z-dx/len*shift;
                        if(!FormationSpot(p,a,b,true,false)||!Clear(p.x,p.z,a,b,movement:true,padding:.29f)||
                           camp.people.Exists(q=>q!=p&&q.hp>0&&q.level==level&&q.Active&&q.Gap(a,b)<.90f))continue;
                        float score=Distance(a,b,x,z)+Math.Max(0,2.2f-Range(a,b))*2;
                        if(score<best){best=score;bestX=a;bestZ=b;}
                    }
                    if(best<float.MaxValue)
                    {
                        p.formationOrbit=true;p.formationOrbitX=x=bestX;p.formationOrbitZ=z=bestZ;
                        p.formationOrbitLeaderX=X;p.formationOrbitLeaderZ=Z;
                    }
                }
            }
            p.activity=QuietCompanion(p)?"Moving quietly":CompanionSingleFile?"Following single file":CriticalFollower(p)?"Keeping back • needs aid":"Keeping formation";
            Walk(p,x,z,dt,.23f,true);
        }
        bool FormationStepFree(Resident p,float x,float z)
        {
            float next=Range(x,z),old=p.Gap(X,Z);
            if(next<.63f&&next<old-.0001f)return false;
            foreach(var q in camp.people)
            {
                if(q==p||q.hp<=0||q.level!=p.level||q.stair.InFlight||q.ride.Seated||(!q.Active&&!q.seen))continue;
                float gap=q.Gap(x,z),before=q.Gap(p.x,p.z);
                if(gap<.54f&&gap<before-.0001f)return false;
            }
            return true;
        }
    }
}
