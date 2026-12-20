using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum RideStage { None,Approach,Entering,Seated,Exiting }
    [Serializable]
    public sealed class PassengerRide
    {
        public int vehicle,seat;
        public RideStage stage;
        public float progress,fromX,fromZ,toX,toZ;
        public bool Active=>stage!=RideStage.None;
        public bool Seated=>stage==RideStage.Seated;
        public void Clear(){vehicle=seat=0;stage=RideStage.None;progress=fromX=fromZ=toX=toZ=0;}
    }
    public sealed partial class Resident {public PassengerRide ride=new PassengerRide();}
    public sealed partial class Expedition
    {
        public int PassengerCount=>Car is Vehicle v?camp.people.FindAll(p=>p.hp>0&&p.ride.vehicle==v.id&&p.ride.Seated).Count:0;
        public int WaitingPassengers=>Car is Vehicle v?camp.people.FindAll(p=>p.hp>0&&p.ride.vehicle==v.id&&p.ride.Active&&!p.ride.Seated).Count:0;
        public int PassengerCapacity=>Car is Vehicle v?Math.Max(0,v.Spec.seats-1):0;
        public string RideLabel(Resident p)=>p.ride.stage switch
        {RideStage.Approach=>"Approaching car",RideStage.Entering=>"Getting in",RideStage.Seated=>"Passenger",RideStage.Exiting=>"Getting out",_=>""};
        public float RideLift(Resident p)=>p.ride.stage switch
        {RideStage.Entering=>.25f*p.ride.progress,RideStage.Exiting=>.25f*(1-p.ride.progress),_=>0};
        static float RideSide(int seat)=>seat==2?-1:1;
        static float RideFront(int seat)=>seat==1?.36f:seat==4?-1.30f:-.78f;
        static (float x,float z) RideDoor(Vehicle v,int seat)
        {
            float s=RideSide(seat)*(v.Spec.width*.5f+.88f),f=RideFront(seat);
            return (v.AtX(s,f),v.AtZ(s,f));
        }
        static (float x,float z) RideSeat(Vehicle v,int seat)
        {
            float s=RideSide(seat)*v.Spec.width*.23f,f=RideFront(seat);
            return (v.AtX(s,f),v.AtZ(s,f));
        }
        bool PreparePassengers(Vehicle v)
        {
            var group=new List<Resident>();
            foreach(var p in camp.people)
            {
                if(!p.Active || !p.Following)continue;
                if(p.ride.Active || p.stair.Active || p.level!=0 || p.Gap(v.x,v.z)>13)
                {Tell("Wait for "+p.Name+" before driving • or ask them to stay");return false;}
                group.Add(p);
            }
            if(group.Count>v.Spec.seats-1)
            {Tell("Not enough passenger seats • ask someone to wait");return false;}
            var used=new bool[Math.Max(1,v.Spec.seats)];
            // Assign the closest vacant door, with deterministic ID tie-breaking.
            foreach(var p in group)
            {
                int seat=0;float best=float.MaxValue;
                for(int i=1;i<v.Spec.seats;i++)
                {
                    if(used[i])continue;
                    var d=RideDoor(v,i);float gap=p.Gap(d.x,d.z);
                    if(gap<best){best=gap;seat=i;}
                }
                if(seat==0)continue;
                used[seat]=true;p.ride.vehicle=v.id;p.ride.seat=seat;p.ride.stage=RideStage.Approach;
                p.activity="Approaching car";p.waitRoute=0;
            }
            return true;
        }
        // Approaching followers may need to walk around the vehicle. Its
        // footprint is excluded while the player drives, so route its four
        // corners explicitly rather than allowing boarding through the chassis.
        static bool ClearCarWalk(Vehicle v,float x,float z,float a,float b)
        {
            int n=Math.Max(1,(int)Math.Ceiling(Distance(x,z,a,b)/.16f));
            for(int i=1;i<=n;i++)
            {float t=i/(float)n;if(v.Contains(x+(a-x)*t,z+(b-z)*t,.44f))return false;}
            return true;
        }
        (float x,float z) PassengerApproach(Vehicle v,Resident p,float x,float z)
        {
            if(ClearCarWalk(v,p.x,p.z,x,z))return (x,z);
            float w=v.Spec.width*.5f+1.06f,l=v.Spec.length*.5f+1.02f;
            var nodes=new (float x,float z)[]{(p.x,p.z),(v.AtX(-w,-l),v.AtZ(-w,-l)),(v.AtX(w,-l),v.AtZ(w,-l)),
                (v.AtX(-w,l),v.AtZ(-w,l)),(v.AtX(w,l),v.AtZ(w,l)),(x,z)};
            var dist=new float[6];var prev=new int[6];var used=new bool[6];
            for(int i=0;i<6;i++){dist[i]=float.MaxValue;prev[i]=-1;}dist[0]=0;
            for(int n=0;n<6;n++)
            {
                int at=-1;float best=float.MaxValue;
                for(int i=0;i<6;i++)if(!used[i]&&dist[i]<best){best=dist[i];at=i;}
                if(at<0||at==5)break;used[at]=true;
                for(int i=1;i<6;i++)
                {
                    if(used[i]||!Free(nodes[i].x,nodes[i].z)||!ClearCarWalk(v,nodes[at].x,nodes[at].z,nodes[i].x,nodes[i].z)||
                        !Clear(nodes[at].x,nodes[at].z,nodes[i].x,nodes[i].z,movement:true,padding:.29f))continue;
                    float cost=dist[at]+Distance(nodes[at].x,nodes[at].z,nodes[i].x,nodes[i].z);
                    if(cost<dist[i]){dist[i]=cost;prev[i]=at;}
                }
            }
            if(prev[5]<0)return (p.x,p.z);
            int first=5;while(prev[first]>0)first=prev[first];
            return nodes[first];
        }
        public void LeaveWaitingPassengers()
        {
            var v=Car;if(v==null||Math.Abs(v.speed)>.35f)return;
            foreach(var p in camp.people)
            {
                if(p.ride.vehicle!=v.id||p.ride.stage!=RideStage.Approach)continue;
                p.ride.Clear();
                if(p.escort)p.escort=false;
                if(p.team)p.order=Order.Stay;
                p.activity="Waiting by the roadside";
                LogEntry(p.Name+" was asked to wait at the roadside.");
            }
            Tell("Waiting survivors will stay here");
        }
        void CancelPassengerApproach(Vehicle v)
        {
            foreach(var p in camp.people)
            {
                if(p.ride.vehicle!=v.id)continue;
                if(p.ride.stage==RideStage.Approach){p.ride.Clear();p.waitRoute=0;continue;}
                if(p.ride.stage==RideStage.Entering)
                {
                    var d=RideDoor(v,p.ride.seat);
                    p.ride.fromX=p.x;p.ride.fromZ=p.z;p.ride.toX=d.x;p.ride.toZ=d.z;p.ride.progress=0;p.ride.stage=RideStage.Exiting;
                }
                // Seated passengers choose a real safe exit after the parked
                // vehicle footprint is refreshed; blocked exits remain inside.
            }
        }
        bool PassengerExitClear(Vehicle v,Resident p,float x,float z)
        {
            if(!Free(x,z) || !Clear(v.x,v.z,x,z,v.footprint,movement:true,padding:.05f))return false;
            if(level==0 && Range(x,z)<.82f)return false;
            foreach(var e in enemies)if(e.hp>0 && e.level==0 && !e.stair.InFlight && Distance(e.x,e.z,x,z)<1.05f)return false;
            foreach(var q in camp.people)
            {
                if(q==p||q.hp<=0||q.level!=0)continue;
                if(!q.ride.Seated&&q.Gap(x,z)<.75f)return false;
                if(q.ride.stage==RideStage.Exiting&&Distance(q.ride.toX,q.ride.toZ,x,z)<.85f)return false;
            }
            return true;
        }
        bool BeginPassengerExit(Vehicle v,Resident p)
        {
            if(level!=0 || Range(v.x,v.z)>24)return false;
            float side=RideSide(p.ride.seat),front=RideFront(p.ride.seat);
            for(int i=0;i<12;i++)
            {
                float s=i%2==0?side:-side;
                float f=i<2?front:i<4?.36f:i<6?-.78f:i<8?-1.4f:(i<10?1.1f:-1.85f);
                float offset=v.Spec.width*.5f+(i<8?.95f:1.28f);
                float a=v.AtX(s*offset,f),b=v.AtZ(s*offset,f);
                if(!PassengerExitClear(v,p,a,b))continue;
                p.ride.fromX=p.x;p.ride.fromZ=p.z;p.ride.toX=a;p.ride.toZ=b;p.ride.progress=0;
                p.ride.stage=RideStage.Exiting;p.activity="Getting out";return true;
            }
            p.activity="Waiting for safe exit";return false;
        }
        void TickPassengerRides(float dt)
        {
            if(dt<=0)return;
            foreach(var p in camp.people)
            {
                var ride=p.ride;if(!ride.Active)continue;
                var v=fleet.Find(q=>q.id==ride.vehicle);
                if(v==null || p.hp<=0){ride.Clear();continue;}
                switch(ride.stage)
                {
                    case RideStage.Approach:
                        if(driver!=v.id||!p.Following){ride.Clear();break;}
                        var door=RideDoor(v,ride.seat);
                        p.activity="Approaching car";
                        if(p.Gap(door.x,door.z)<.44f)
                        {
                            ride.fromX=p.x;ride.fromZ=p.z;ride.progress=0;ride.stage=RideStage.Entering;
                            Sound?.Invoke("door",p.x,p.z);
                        }
                        else
                        {
                            var next=PassengerApproach(v,p,door.x,door.z);
                            Walk(p,next.x,next.z,dt,.22f);
                        }
                        break;
                    case RideStage.Entering:
                        if(driver!=v.id)
                        {var d=RideDoor(v,ride.seat);ride.fromX=p.x;ride.fromZ=p.z;ride.toX=d.x;ride.toZ=d.z;ride.progress=0;ride.stage=RideStage.Exiting;break;}
                        ride.progress=Math.Min(1,ride.progress+dt/.65f);
                        var seat=RideSeat(v,ride.seat);
                        p.x=ride.fromX+(seat.x-ride.fromX)*ride.progress;
                        p.z=ride.fromZ+(seat.z-ride.fromZ)*ride.progress;
                        p.faceX=seat.x-ride.fromX;p.faceZ=seat.z-ride.fromZ;p.activity="Getting in";
                        if(ride.progress>=1){ride.stage=RideStage.Seated;p.activity="Passenger";}
                        break;
                    case RideStage.Seated:
                        var at=RideSeat(v,ride.seat);p.x=at.x;p.z=at.z;p.level=0;p.activity="Passenger";
                        if(driver!=v.id)BeginPassengerExit(v,p);
                        break;
                    case RideStage.Exiting:
                        // Stay just inside the door until the landing is clear.
                        if(level!=0||Range(v.x,v.z)>24)break;
                        float nextProgress=Math.Min(1,ride.progress+dt/.65f);
                        if(nextProgress>=1&&!PassengerExitClear(v,p,ride.toX,ride.toZ))
                        {
                            // Seek an alternate real door if another person or infected
                            // moved into the reserved exit during the animation.
                            if(BeginPassengerExit(v,p))break;
                            nextProgress=.97f;
                        }
                        ride.progress=Math.Max(ride.progress,nextProgress);
                        p.x=ride.fromX+(ride.toX-ride.fromX)*ride.progress;
                        p.z=ride.fromZ+(ride.toZ-ride.fromZ)*ride.progress;
                        p.faceX=ride.toX-ride.fromX;p.faceZ=ride.toZ-ride.fromZ;p.activity="Getting out";
                        if(ride.progress>=1){ride.Clear();p.waitRoute=0;p.activity="Following";}
                        break;
                }
            }
        }
        void SyncPassengers(Vehicle v)
        {
            foreach(var p in camp.people)if(p.hp>0&&p.ride.vehicle==v.id&&p.ride.Seated)
            {var at=RideSeat(v,p.ride.seat);p.x=at.x;p.z=at.z;}
        }
        bool RestorePassengerRides()
        {
            var occupied=new HashSet<int>();
            foreach(var p in camp.people)
            {
                p.ride??=new PassengerRide();var r=p.ride;
                if(!r.Active){r.Clear();continue;}
                var v=fleet.Find(q=>q.id==r.vehicle);
                if(v==null||p.level!=0||r.seat<1||r.seat>=v.Spec.seats||(uint)r.stage>4||
                    !(r.progress>=0&&r.progress<=1&&Math.Abs(r.fromX)<=County.Edge&&Math.Abs(r.fromZ)<=County.Edge&&Math.Abs(r.toX)<=County.Edge&&Math.Abs(r.toZ)<=County.Edge)||
                    !occupied.Add(v.id*8+r.seat))return false;
                if(p.hp<=0||r.stage==RideStage.Approach&&driver!=v.id){r.Clear();continue;}
                if(r.Seated){var at=RideSeat(v,r.seat);p.x=at.x;p.z=at.z;}
            }
            return true;
        }
    }
}
