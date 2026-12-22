using System;
using System.Collections.Generic;
namespace Greywood
{
    [Serializable]
    public sealed class CourierRun
    {
        public int origin,destination,item,amount,index;
        public bool returning,lost;
        public float carry,dangerCooldown;
        public float[] route=Array.Empty<float>();
        public bool Active=>!lost&&route!=null&&route.Length>=4;
        public bool HasCargo=>amount>0;
        public float X=>Active?route[index*2]:0;
        public float Z=>Active?route[index*2+1]:0;
        public void Clear(){origin=destination=item=amount=index=0;returning=lost=false;carry=dangerCooldown=0;route=Array.Empty<float>();}
    }
    public sealed partial class Resident {public CourierRun courier=new CourierRun();}
    public sealed partial class Expedition
    {
        public static readonly Item[] CourierItems={Item.Water,Item.Food,Item.Bandage,Item.Parts,Item.Wood};
        Pack CourierStore(Settlement b)=>b==camp?locker:b.stores;
        public string CourierCargo(Resident p)=>p.courier.HasCargo?Pack.Labels[p.courier.item]+" × "+p.courier.amount:"";
        public string CourierLabel(Resident p)
        {
            var r=p.courier;
            if(p.hp<=0&&r.HasCargo)return "Lost courier cargo";
            if(!r.Active)return "Available";
            string destination=Base(r.returning?r.origin:r.destination)?.Name??"settlement";
            return (r.returning?"Returning to ":"Delivering to ")+destination+(r.HasCargo?" • "+CourierCargo(p):"");
        }
        // Find a swept path through the county's actual roads. Both endpoints
        // have explicit short connectors; no route is accepted across a wall.
        float[] CourierRoadPath(Settlement from,Settlement to)
        {
            float sx=from.GateX,sz=from.GateZ,tx=to.GateX,tz=to.GateZ;
            if(Distance(sx,sz,tx,tz)>125)return null;
            MigrationObstacles();
            if(MigrationClear(sx,sz,tx,tz))return new[]{sx,sz,tx,tz};
            var xx=County.RoadsX;var zz=County.RoadsZ;int w=xx.Length,h=zz.Length,n=w*h;
            float[] start=new float[n],end=new float[n],ax=new float[n],az=new float[n],bx=new float[n],bz=new float[n];
            for(int i=0;i<n;i++){start[i]=float.MaxValue;end[i]=float.MaxValue;}
            void Connect(float x,float z,float[] costs,float[] px,float[] pz)
            {
                void Seed(int i,float a,float b,float cost)
                {
                    float rx=xx[i%w],rz=zz[i/w];
                    if(!MigrationClear(x,z,a,b)||!MigrationClear(a,b,rx,rz))return;
                    cost+=Distance(a,b,rx,rz);
                    if(cost<costs[i]){costs[i]=cost;px[i]=a;pz[i]=b;}
                }
                for(int i=0;i<w;i++)
                {
                    float gap=Math.Abs(x-xx[i]);if(gap>18)continue;
                    for(int j=0;j<h;j++)if(Math.Abs(z-zz[j])<=70)Seed(i+j*w,xx[i],z,gap);
                }
                for(int j=0;j<h;j++)
                {
                    float gap=Math.Abs(z-zz[j]);if(gap>18)continue;
                    for(int i=0;i<w;i++)if(Math.Abs(x-xx[i])<=70)Seed(i+j*w,x,zz[j],gap);
                }
            }
            Connect(sx,sz,start,ax,az);Connect(tx,tz,end,bx,bz);
            var dist=(float[])start.Clone();var prev=new int[n];var seen=new bool[n];
            for(int i=0;i<n;i++)prev[i]=start[i]<float.MaxValue?-1:-2;
            int goal=-1;float best=float.MaxValue;
            for(int step=0;step<n;step++)
            {
                int k=-1;float cost=float.MaxValue;
                for(int i=0;i<n;i++)if(!seen[i]&&dist[i]<cost){k=i;cost=dist[i];}
                if(k<0||cost>best||cost>180)break;
                seen[k]=true;
                if(end[k]<float.MaxValue&&cost+end[k]<best){goal=k;best=cost+end[k];}
                int ix=k%w,iz=k/w;
                void Add(int a,int b)
                {
                    if(a<0||a>=w||b<0||b>=h)return;int v=a+b*w;
                    float c=cost+Distance(xx[ix],zz[iz],xx[a],zz[b]);
                    if(seen[v]||c>=dist[v]||!MigrationClear(xx[ix],zz[iz],xx[a],zz[b]))return;
                    dist[v]=c;prev[v]=k;
                }
                Add(ix-1,iz);Add(ix+1,iz);Add(ix,iz-1);Add(ix,iz+1);
            }
            if(goal<0||best>180)return null;
            var reverse=new List<int>();int at=goal;while(at>=0&&reverse.Count<24){reverse.Add(at);at=prev[at];}
            if(at!=-1||reverse.Count==0)return null;
            var result=new List<float>{sx,sz};
            void Point(float a,float b)
            {
                if(Distance(result[result.Count-2],result[result.Count-1],a,b)<.2f)return;
                result.Add(a);result.Add(b);
            }
            int first=reverse[reverse.Count-1];Point(ax[first],az[first]);
            for(int i=reverse.Count-1;i>=0;i--){int k=reverse[i];Point(xx[k%w],zz[k/w]);}
            Point(bx[goal],bz[goal]);Point(tx,tz);
            return result.Count>=4?result.ToArray():null;
        }
        // Some properties have a short, winding approach from the road. A
        // bounded fine grid fallback follows real swept gaps between buildings.
        float[] FineCourierPath(Settlement from,Settlement to)=>FineWorldPath(from.GateX,from.GateZ,to.GateX,to.GateZ);
        float[] FineWorldPath(float sx,float sz,float tx,float tz)
        {
            if(Distance(sx,sz,tx,tz)>125)return null;
            const float cell=.9f;
            int minX=(int)Math.Floor((Math.Min(sx,tx)-sx-14)/cell),maxX=(int)Math.Ceiling((Math.Max(sx,tx)-sx+14)/cell);
            int minZ=(int)Math.Floor((Math.Min(sz,tz)-sz-14)/cell),maxZ=(int)Math.Ceiling((Math.Max(sz,tz)-sz+14)/cell);
            int w=maxX-minX+1,h=maxZ-minZ+1,n=w*h;if(n>28000)return null;
            int start=-minX-minZ*w,goal=-1;var dist=new float[n];var prev=new int[n];var closed=new bool[n];
            for(int i=0;i<n;i++){dist[i]=float.MaxValue;prev[i]=-2;}
            float Xof(int i)=>sx+(i%w+minX)*cell;
            float Zof(int i)=>sz+(i/w+minZ)*cell;
            float Estimate(int i)=>Distance(Xof(i),Zof(i),tx,tz);
            var heap=new List<int>();var rank=new List<float>();
            void Push(int i,float cost)
            {
                int k=heap.Count;heap.Add(i);rank.Add(cost);
                while(k>0){int parent=(k-1)/2;if(rank[parent]<=cost)break;heap[k]=heap[parent];rank[k]=rank[parent];k=parent;}
                heap[k]=i;rank[k]=cost;
            }
            int Pop()
            {
                int result=heap[0],last=heap.Count-1,item=heap[last];float weight=rank[last];heap.RemoveAt(last);rank.RemoveAt(last);
                if(last==0)return result;
                int at=0;
                while(at*2+1<heap.Count)
                {
                    int child=at*2+1;if(child+1<heap.Count&&rank[child+1]<rank[child])child++;
                    if(rank[child]>=weight)break;
                    heap[at]=heap[child];rank[at]=rank[child];at=child;
                }
                heap[at]=item;rank[at]=weight;return result;
            }
            dist[start]=0;prev[start]=-1;Push(start,Estimate(start));
            int expanded=0;
            while(heap.Count>0&&expanded<12000)
            {
                int k=Pop();if(closed[k])continue;closed[k]=true;expanded++;
                float x=Xof(k),z=Zof(k);
                if(Estimate(k)<1.8f&&MigrationClear(x,z,tx,tz)){goal=k;break;}
                int ix=k%w,iz=k/w;
                for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++)
                {
                    if(dx==0&&dz==0||ix+dx<0||ix+dx>=w||iz+dz<0||iz+dz>=h)continue;
                    int v=k+dx+dz*w;if(closed[v])continue;
                    float a=Xof(v),b=Zof(v);
                    float cost=dist[k]+Distance(x,z,a,b)*(County.StreetDistance(a,b)>4?1.12f:1);
                    if(cost>=dist[v]||!MigrationClear(x,z,a,b))continue;
                    dist[v]=cost;prev[v]=k;Push(v,cost+Estimate(v));
                }
            }
            if(goal<0)return null;
            var reverse=new List<(float x,float z)>{(tx,tz)};
            int cursor=goal;while(cursor>=0&&reverse.Count<400){reverse.Add((Xof(cursor),Zof(cursor)));cursor=prev[cursor];}
            if(cursor!=-1)return null;
            reverse.Reverse();var route=new List<float>{sx,sz};int current=0;
            while(current<reverse.Count-1)
            {
                int next=current+1;
                for(int i=Math.Min(reverse.Count-1,current+24);i>next;i--)
                    if(MigrationClear(reverse[current].x,reverse[current].z,reverse[i].x,reverse[i].z)){next=i;break;}
                route.Add(reverse[next].x);route.Add(reverse[next].z);current=next;
                if(route.Count>64)return null;
            }
            return route.Count>=4?route.ToArray():null;
        }
        public string DispatchCourier(Resident p,int receiver,Item item,int amount)
        {
            var origin=Current;var dest=Base(receiver);
            if(!AtCamp||level!=0||!origin.claimed||Combat)return "Return to a safe claimed settlement";
            return BeginCourier(p,origin,dest,item,amount);
        }
        string BeginCourier(Resident p,Settlement origin,Settlement dest,Item item,int amount)
        {
            if(origin==null||!origin.claimed||dest==null||dest==origin||!dest.claimed)return "Select another claimed settlement";
            if(p==null||!p.joined||p.team||p.escort||p.ride.Active||p.courier.Active||p.courier.HasCargo||p.salvageLoad>0||
                p.hp<50||p.level!=0||p.homeId!=origin.id||p.fatigue>=75||p.hunger>=70||p.thirst>=70||p.bleedRate>0)
                return "Select a healthy available resident";
            if(p.Gap(origin.GateX,origin.GateZ)>5||origin==camp&&Math.Abs(p.x)<4&&Math.Abs(p.z)<4||origin.house?.Contains(p.x,p.z)==true)
                return "Bring the courier outside near the settlement gate";
            if(Array.IndexOf(CourierItems,item)<0||amount<1||amount>2)return "Select one or two supplies";
            var store=CourierStore(origin);if(store.Count(item)<amount)return "Need those supplies in the origin locker";
            var route=CourierRoadPath(origin,dest)??FineCourierPath(origin,dest);if(route==null)return "No clear connected road route";
            // Route and all prerequisites are validated before any supplies leave.
            if(!store.Take(item,amount))return "Supplies unavailable";
            ResetCourierIncident(p);
            var r=p.courier;r.origin=origin.id;r.destination=dest.id;r.item=(int)item;r.amount=amount;r.route=route;r.index=0;
            r.returning=r.lost=false;r.carry=r.dangerCooldown=0;
            p.salvageRun=0;p.task=p.wait=0;p.target=null;p.activity=CourierLabel(p);
            LogEntry(p.Name+" dispatched to "+dest.Name+" with "+CourierCargo(p));
            return "Courier dispatched";
        }
        void RecallRun(Resident p)
        {
            var r=p.courier;if(!r.Active||r.returning)return;
            r.returning=true;r.index=Math.Max(0,r.index-1);p.waitRoute=0;
        }
        public string RecallCourier(Resident p)
        {
            if(p==null||!p.courier.Active||p.hp<=0)return "No active courier";
            if(!(AtCamp&&Current.id==p.courier.origin)&&!transmitted)return "Return to origin or repair the radio";
            if(p.courier.returning)return "Courier already returning";
            RecallRun(p);LogEntry(p.Name+" recalled to the origin with any undelivered cargo");return "Courier recalled";
        }
        bool CourierThreat(float x,float z,float radius)=>enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&Distance(e.x,e.z,x,z)<radius);
        void CourierArrive(Resident p,bool local=false)
        {
            var r=p.courier;int last=r.route.Length/2-1;
            if(p.Gap(r.X,r.Z)>.75f)return;
            if(!r.returning&&r.index<last){r.index++;p.waitRoute=0;return;}
            if(r.returning&&r.index>0){r.index--;p.waitRoute=0;return;}
            var b=Base(r.returning?r.origin:r.destination);
            if(b==null||!b.claimed||CourierThreat(p.x,p.z,3))
            {p.activity="Courier waiting for a safe gate";return;}
            bool completedRoundTrip=r.returning&&!r.HasCargo;
            string cargo=CourierCargo(p);
            if(r.HasCargo&&!CourierStore(b).Add((Item)r.item,r.amount))
            {p.activity="Receiver locker full • holding "+cargo;return;}
            if(!r.returning&&r.HasCargo){CourierCommunityAidDelivered(b,(Item)r.item,r.amount);ObserveIrisDelivery(p,b,(Item)r.item,r.amount);if(local){ObserveIrisHandover(p,b,(Item)r.item,r.amount);ObserveMaraSupply(p,b,(Item)r.item,r.amount);}}
            r.amount=0;
            if(r.returning)
            {
                if(local&&completedRoundTrip)ObserveIrisReturn(p,b);CourierIncidentReturned(p);r.Clear();p.activity="Returned from delivery";p.waitRoute=0;LogEntry(p.Name+" returned to "+b.Name);return;
            }
            b.courierDeliveries=Math.Min(9999,b.courierDeliveries+1);b.courierDeliveryDay=day;
            Milestone(p.Name+" delivered "+cargo+" to "+b.Name);
            p.loads=Math.Min(99,p.loads+1);PracticeDuty(p,Duty.Scavenger);
            r.returning=true;r.index=Math.Max(0,last-1);p.waitRoute=0;p.activity="Returning from delivery";
        }
        void CourierLocal(Resident p,float dt)
        {
            var r=p.courier;if(!r.Active)return;
            if(!r.returning&&(p.hp<40||p.bleedRate>1||p.hunger>=85||p.thirst>=85||p.fatigue>=90))RecallRun(p);
            p.activity=CourierLabel(p);
            if(p.Gap(r.X,r.Z)>.65f)Walk(p,r.X,r.Z,dt,.42f);
            CourierArrive(p,true);
        }
        bool RejoinCourierSegment(Resident p,float budget,out float x,out float z)
        {
            x=p.x;z=p.z;var r=p.courier;
            int previous=r.returning?r.index+1:r.index-1;
            if(previous<0||previous>=r.route.Length/2)return false;
            float a=r.route[previous*2],b=r.route[previous*2+1],dx=r.X-a,dz=r.Z-b;
            float length=dx*dx+dz*dz;if(length<.0001f)return false;
            float t=Math.Max(0,Math.Min(1,((p.x-a)*dx+(p.z-b)*dz)/length));
            float best=float.MaxValue,goalX=p.x,goalZ=p.z;
            // Local steering may leave a courier slightly off the preplanned
            // segment at the moment a time skip/save takes over. Walk back to
            // a swept-valid point on that segment, never snap to it.
            for(int i=0;i<31;i++)
            {
                float delta=i==0?0:(i%2==0?-1:1)*((i+1)/2)*.045f;
                float f=Math.Max(0,Math.Min(1,t+delta)),cx=a+dx*f,cz=b+dz*f;
                float gap=p.Gap(cx,cz);
                if(gap<.015f||gap>=best||!MigrationClear(p.x,p.z,cx,cz)||!MigrationClear(cx,cz,r.X,r.Z))continue;
                best=gap;goalX=cx;goalZ=cz;
            }
            if(best==float.MaxValue)return false;
            float step=Math.Min(1,budget/best);
            x=p.x+(goalX-p.x)*step;z=p.z+(goalZ-p.z)*step;
            return MigrationClear(p.x,p.z,x,z);
        }
        void CourierClock(float minutesPassed,bool skipping)
        {
            if(minutesPassed<=0)return;bool geometry=false;
            foreach(var p in camp.people)
            {
                var r=p.courier;if(!r.Active)continue;
                if(p.hp<=0){if(r.HasCargo){r.lost=true;r.carry=0;}else r.Clear();continue;}
                if(!skipping&&level==0&&Range(p.x,p.z)<=33){r.carry=0;continue;}
                r.carry+=Math.Min(480,minutesPassed);
                while(r.Active&&p.hp>0&&r.carry>=4)
                {
                    r.carry-=4;float seconds=4*(float)(DaySeconds/1440);
                    if(!skipping&&level==0&&Range(p.x,p.z)<=33){r.carry=0;break;}
                    if(!geometry){MigrationObstacles();geometry=true;}
                    r.dangerCooldown=Math.Max(0,r.dangerCooldown-seconds);
                    if(CourierThreat(p.x,p.z,2.2f)&&r.dangerCooldown<=0)
                    {
                        r.dangerCooldown=3.5f;Injure(p,8,true);
                        if(p.hp<=0){r.lost=true;r.carry=0;break;}
                        if(!r.returning&&p.hp<60){RecallRun(p);LogEntry(p.Name+" is retreating from an infected road encounter");}
                    }
                    if(!r.returning&&(p.hp<40||p.bleedRate>1||p.hunger>=85||p.thirst>=85||p.fatigue>=90))RecallRun(p);
                    float distance=p.Gap(r.X,r.Z);
                    if(distance>.65f)
                    {
                        float budget=seconds*1.65f*p.FieldEndurance*(r.HasCargo?.90f:1);
                        float step=Math.Min(1,budget/Math.Max(.01f,distance));
                        float x=p.x+(r.X-p.x)*step,z=p.z+(r.Z-p.z)*step;
                        if(!MigrationClear(p.x,p.z,x,z)&&!RejoinCourierSegment(p,budget,out x,out z))
                        {p.activity="Courier route blocked • clear road";continue;}
                        p.x=x;p.z=z;p.activity=CourierLabel(p);
                    }
                    CourierArrive(p);
                }
            }
        }
        internal bool RestoreCouriers()
        {
            foreach(var p in camp.people)
            {
                p.courier??=new CourierRun();var r=p.courier;
                if(!r.Active&&!r.lost){r.Clear();continue;}
                var origin=Base(r.origin);var dest=Base(r.destination);
                if(p.hp<=0){r.lost=true;r.carry=0;}
                if(origin==null||dest==null||origin==dest||p.homeId!=origin.id||p.level!=0||p.team||p.escort||p.salvageLoad>0||
                    Array.IndexOf(CourierItems,(Item)r.item)<0||r.amount<0||r.amount>2||r.route==null||r.route.Length<4||r.route.Length>64||r.route.Length%2!=0||
                    r.index<0||r.index>=r.route.Length/2||!(r.carry>=0&&r.carry<4.01f&&r.dangerCooldown>=0&&r.dangerCooldown<=4))return false;
                foreach(float a in r.route)if(!(Math.Abs(a)<=County.Edge))return false;
                if(Distance(r.route[0],r.route[1],origin.GateX,origin.GateZ)>1||
                    Distance(r.route[r.route.Length-2],r.route[r.route.Length-1],dest.GateX,dest.GateZ)>1)return false;
                if(p.hp<=0)r.lost=true;
                if(r.lost&&!r.HasCargo)r.Clear();
                if(r.lost&&p.hp>0)return false;
            }
            return true;
        }
    }
}
