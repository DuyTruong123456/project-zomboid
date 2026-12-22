using System;
using System.Collections.Generic;

namespace Greywood
{
    // A route belongs to a living existing infected, never a replacement spawn.
    // Waypoints are world-road coordinates, persisted with the actor's ID/position.
    [Serializable]
    public sealed class RegionalTransit
    {
        public float[] points=Array.Empty<float>();
        public int index,destination=-1;
        public float blocked;
        public bool observed;
        public bool Active=>points!=null && points.Length>=2 && index>=0 && index<points.Length/2;
        public float X=>Active?points[index*2]:0;
        public float Z=>Active?points[index*2+1]:0;
        public void Clear(){points=Array.Empty<float>();index=0;destination=-1;blocked=0;observed=false;}
        public void Begin(float[] route,int dest)
        {points=route;index=0;destination=dest;blocked=0;observed=false;}
    }

    public sealed partial class Infected
    {
        public RegionalTransit regional=new RegionalTransit();
    }

    public sealed partial class Expedition
    {
        public float[] districtNoise=new float[9],districtNoiseX=new float[9],districtNoiseZ=new float[9];
        public int regionalPulse=-1;
        public float regionalClock;
        [NonSerialized] readonly List<Block> migrationBlocks=new List<Block>(400);
        public string DistrictNoiseLabel(int district)
        {
            float noise=district>=0&&district<9?districtNoise[district]:0;
            return noise>=45?"Heavy":noise>=18?"Elevated":noise>=7?"Stirring":"Quiet";
        }
        public int DistrictOutdoorInfected(int district)
        {
            int count=0;foreach(var e in enemies)if(e.hp>0 && e.level==0 && e.zooAnimal==0 && County.Zone(e.x,e.z)==district)count++;
            return count;
        }
        public int RegionalMoving(int district)
        {
            int count=0;foreach(var e in enemies)if(e.hp>0 && e.regional.Active && e.regional.destination==district)count++;
            return count;
        }
        void RegionalNoise(float x,float z,float radius,int soundFloor=-1)
        {
            if(!scares || radius<10)return;
            int sector=County.Zone(x,z);
            float gain=(radius-8)*.65f*((soundFloor<0?level:soundFloor)==0?1:.52f);
            float previous=districtNoise[sector],total=previous+gain;
            if(total<.01f)return;
            districtNoiseX[sector]=(districtNoiseX[sector]*previous+x*gain)/total;
            districtNoiseZ[sector]=(districtNoiseZ[sector]*previous+z*gain)/total;
            districtNoise[sector]=Math.Min(100,total);
        }
        // Conservative geometry for the coarse off-screen road simulation. Unlike
        // active-floor obstacles, this covers the entire county, including parked cars.
        void MigrationObstacles()
        {
            migrationBlocks.Clear();
            foreach(var h in parcels)
            {
                migrationBlocks.Add(new Block(h.x,h.z,h.w*2,h.d*2));
                migrationBlocks.AddRange(h.grounds);
            }
            migrationBlocks.Add(new Block(shelter.x,shelter.z,shelter.w*2,shelter.d*2));
            Neighborhood.Build(migrationBlocks);
            foreach(var site in camp.sites)migrationBlocks.Add(site.Bounds);
            foreach(var b in outposts)foreach(var site in b.sites)migrationBlocks.Add(site.Bounds);
            foreach(var v in fleet)if(v.id!=driver)
            {
                float l=v.Spec.length/5,w=v.Spec.width,co=Math.Abs(v.Cos),si=Math.Abs(v.Sin);
                for(int j=-2;j<=2;j++)migrationBlocks.Add(new Block(v.AtX(0,j*l),v.AtZ(0,j*l),w*co+l*si,w*si+l*co));
            }
            migrationBlocks.AddRange(Reedwater.Pool);migrationBlocks.AddRange(Foxglove.Blocks);migrationBlocks.AddRange(RailYard.Blocks);
            foreach(var tree in Reedwater.Trees)migrationBlocks.Add(new Block(tree.x,tree.z,tree.radius*2,tree.radius*2));
        }
        bool MigrationClear(float x,float z,float a,float b,float padding=.34f)
        {
            float edge=County.Edge-Math.Max(.4f,padding);
            if(Math.Abs(a)>edge || Math.Abs(b)>edge)return false;
            float minX=Math.Min(x,a),maxX=Math.Max(x,a),minZ=Math.Min(z,b),maxZ=Math.Max(z,b);
            foreach(var box in migrationBlocks)
            {
                float w=box.w*.5f+padding,d=box.d*.5f+padding;
                if(maxX<box.x-w || minX>box.x+w || maxZ<box.z-d || minZ>box.z+d)continue;
                float lo=0,hi=1;
                bool Axis(float delta,float from,float half)
                {
                    if(Math.Abs(delta)<.00001f)return Math.Abs(from)<half;
                    float p=(-half-from)/delta,q=(half-from)/delta;
                    lo=Math.Max(lo,Math.Min(p,q));hi=Math.Min(hi,Math.Max(p,q));return lo<=hi;
                }
                if(Axis(a-x,x-box.x,w) && Axis(b-z,z-box.z,d) && hi>.0001f)return false;
            }
            return true;
        }
        // Route search on the actual road intersection grid. Initial approach
        // is a short clear step onto a road; every subsequent edge is swept.
        float[] RegionalPath(Infected e,int destination)
        {
            var xx=County.RoadsX;var zz=County.RoadsZ;
            int w=xx.Length,h=zz.Length,n=w*h;
            var dist=new float[n];var prev=new int[n];var settled=new bool[n];
            var px=new float[n];var pz=new float[n];
            for(int i=0;i<n;i++){dist[i]=float.PositiveInfinity;prev[i]=-2;}
            void Seed(int index,float x,float z,float length)
            {
                float a=xx[index%w],b=zz[index/w];
                if(!MigrationClear(x,z,a,b))return;
                float cost=length+Distance(x,z,a,b);
                if(cost<dist[index]){dist[index]=cost;prev[index]=-1;px[index]=x;pz[index]=z;}
            }
            for(int i=0;i<w;i++)
            {
                float gap=Math.Abs(e.x-xx[i]);
                if(gap>7.5f || !MigrationClear(e.x,e.z,xx[i],e.z))continue;
                for(int j=0;j<h;j++)if(Math.Abs(e.z-zz[j])<=75)Seed(i+j*w,xx[i],e.z,gap);
            }
            for(int j=0;j<h;j++)
            {
                float gap=Math.Abs(e.z-zz[j]);
                if(gap>7.5f || !MigrationClear(e.x,e.z,e.x,zz[j]))continue;
                for(int i=0;i<w;i++)if(Math.Abs(e.x-xx[i])<=75)Seed(i+j*w,e.x,zz[j],gap);
            }
            float targetX=districtNoise[destination]>6?districtNoiseX[destination]:(destination%3-1)*60;
            float targetZ=districtNoise[destination]>6?districtNoiseZ[destination]:(destination/3-1)*60;
            int goal=-1;float best=float.PositiveInfinity,goalX=0,goalZ=0;
            while(true)
            {
                int k=-1;float smallest=float.PositiveInfinity;
                for(int i=0;i<n;i++)if(!settled[i] && dist[i]<smallest){k=i;smallest=dist[i];}
                if(k<0 || smallest>best || smallest>210)break;
                settled[k]=true;int ix=k%w,iz=k/w;float x=xx[ix],z=zz[iz];
                if(County.Zone(x,z)==destination && Range(x,z)>10)
                {
                    // The central row's roads are on district boundaries: step
                    // explicitly into the destination, not merely onto the seam.
                    float endZ=destination/3==1 && Math.Abs(Math.Abs(z)-30)<.01f?z-Math.Sign(z)*1.25f:z;
                    if(MigrationClear(x,z,x,endZ))
                    {
                        float score=smallest+Distance(x,z,targetX,targetZ)*.42f;
                        if(score<best){best=score;goal=k;goalX=x;goalZ=endZ;}
                    }
                }
                void Edge(int a,int b)
                {
                    if(a<0||a>=w||b<0||b>=h)return;
                    int v=a+b*w;if(settled[v])return;
                    float cost=smallest+Distance(x,z,xx[a],zz[b]);
                    if(cost>=dist[v] || !MigrationClear(x,z,xx[a],zz[b]))return;
                    dist[v]=cost;prev[v]=k;
                }
                Edge(ix+1,iz);Edge(ix-1,iz);Edge(ix,iz+1);Edge(ix,iz-1);
            }
            if(goal<0)return null;
            var reverse=new List<int>();
            int at=goal;
            while(at>=0 && reverse.Count<24){reverse.Add(at);at=prev[at];}
            if(at!=-1 || reverse.Count==0)return null;
            var route=new List<float>();
            int first=reverse[reverse.Count-1];
            float lastX=e.x,lastZ=e.z;
            void Point(float x,float z)
            {
                if(Distance(lastX,lastZ,x,z)<.22f)return;
                route.Add(x);route.Add(z);lastX=x;lastZ=z;
            }
            Point(px[first],pz[first]);
            for(int i=reverse.Count-1;i>=0;i--){int k=reverse[i];Point(xx[k%w],zz[k/w]);}
            Point(goalX,goalZ);
            return route.Count>=2?route.ToArray():null;
        }
        bool RegionalEligible(Infected e)
        {
            return e.hp>0 && e.level==0 && e.id>=1000 && e.id<2000 && e.zooAnimal==0 && e.raidHome==0 &&
                e.raidAssignment==0&&!e.regional.Active && !e.stair.Active && !e.procession && !e.Hidden && e.injury!=Affliction.Pinned &&
                (e.intent==Intent.Idle || e.intent==Intent.Search) && e.stagger<=0 && Range(e.x,e.z)>23;
        }
        void PlanRegionalMigration(int pulse)
        {
            int active=0;var density=new int[9];
            foreach(var e in enemies)
            {
                if(e.hp<=0 || e.level!=0 || e.id<1000 || e.id>=2000)continue;
                density[County.Zone(e.x,e.z)]++;
                if(e.regional.Active)active++;
            }
            if(active>=6)return;
            if(MobilizeAdjacentReserve())
            {
                Array.Clear(density,0,density.Length);
                foreach(var e in enemies)if(e.hp>0&&e.level==0&&e.id>=1000&&e.id<2000)density[County.Zone(e.x,e.z)]++;
            }
            var choices=new List<(Infected e,int dest,float weight)>();
            foreach(var e in enemies)
            {
                if(!RegionalEligible(e))continue;
                int source=County.Zone(e.x,e.z);
                for(int dest=0;dest<9;dest++)
                {
                    if(Math.Abs(source%3-dest%3)+Math.Abs(source/3-dest/3)!=1)continue;
                    float diff=districtNoise[dest]-districtNoise[source];
                    int localMinute=(pulse*20)%1440;
                    bool drift=(localMinute>=1080 || localMinute<330) && pulse%3==0 && dest!=4 &&
                        explored.Contains(dest) && explored.Contains(source) && density[source]-density[dest]>=3;
                    if(diff<8 && !drift)continue;
                    float score=Math.Max(diff,drift?6+density[source]-density[dest]:0);
                    choices.Add((e,dest,score-.012f*Distance(e.x,e.z,(dest%3-1)*60,(dest/3-1)*60)));
                }
            }
            if(choices.Count==0)return;
            choices.Sort((a,b)=>{int order=b.weight.CompareTo(a.weight);return order!=0?order:a.e.id.CompareTo(b.e.id);});
            // Bound work even if every candidate is stranded in an interior.
            MigrationObstacles();
            int attempts=0;
            foreach(var pick in choices)
            {
                if(attempts++>=10)break;
                var route=RegionalPath(pick.e,pick.dest);
                if(route==null)continue;
                pick.e.regional.Begin(route,pick.dest);pick.e.intent=Intent.Roam;
                pick.e.tx=pick.e.regional.X;pick.e.tz=pick.e.regional.Z;pick.e.pathDelay=0;pick.e.ResetSweep();
                break;
            }
        }
        void EndRegional(Infected e)
        {
            e.regional.Clear();
            if(e.intent==Intent.Roam){e.intent=Intent.Idle;e.memory=0;}
            if(e.raidAssignment>0)FinishPhysicalArrival(e);
        }
        bool NextRegionalPoint(Infected e)
        {
            while(e.regional.Active && Distance(e.x,e.z,e.regional.X,e.regional.Z)<.32f)
            {e.regional.index++;e.regional.blocked=0;e.pathDelay=0;}
            if(!e.regional.Active){EndRegional(e);return false;}
            e.tx=e.regional.X;e.tz=e.regional.Z;return true;
        }
        bool KeepRegional(Infected e)
        {
            if(!e.regional.Active)return false;
            if(!scares || e.hp<=0 || e.level!=0 || e.stair.Active){EndRegional(e);return false;}
            if(e.intent==Intent.Idle){e.intent=Intent.Roam;e.ResetSweep();e.pathDelay=0;}
            if(e.intent==Intent.Roam)NextRegionalPoint(e);
            return true;
        }
        void RegionalLocalStep(Infected e,float dx,float dz,float dt)
        {
            if(!e.regional.Active)return;
            if(e.hp<=0 || e.level!=0 || e.stair.Active){EndRegional(e);return;}
            if(e.intent==Intent.Roam)
            {
                if(Distance(dx,dz,0,0)<dt*.10f)e.regional.blocked+=dt;else e.regional.blocked=0;
                if(e.regional.blocked>4){EndRegional(e);return;}
                if(!e.regional.observed && Range(e.x,e.z)<19 && VisibleAt(e.x,e.z))
                {
                    e.regional.observed=true;
                    string warning="Infected drifting toward "+County.Names[e.regional.destination];
                    LogEntry(warning);if(noticeTime<.6f)Tell(warning);
                }
            }
        }
        void RegionalOffscreen(float seconds,ref bool ready,bool skipping)
        {
            foreach(var e in enemies)
            {
                if(!e.regional.Active)continue;
                if(e.hp<=0 || e.level!=0 || e.stair.Active){EndRegional(e);continue;}
                if(Range(e.x,e.z)<=24&&!(skipping&&e.raidAssignment>0))continue;
                if(e.intent!=Intent.Roam && e.intent!=Intent.Idle)
                {
                    e.memory=Math.Max(0,e.memory-seconds);
                    if(e.memory>0)continue;
                    e.intent=Intent.Idle;
                }
                if(!KeepRegional(e))continue;
                if(!e.regional.Active)continue;
                if(!ready){MigrationObstacles();ready=true;}
                float gap=Distance(e.x,e.z,e.regional.X,e.regional.Z);
                if(gap<.001f)continue;
                float speed=e.crawler?.64f:e.runner?1.6f:e.brute?.92f:1.12f;
                float f=Math.Min(1,seconds*speed/gap);
                float x=e.x+(e.regional.X-e.x)*f,z=e.z+(e.regional.Z-e.z)*f;
                bool occupied=enemies.Exists(other=>other!=e && other.hp>0 && other.level==0 && Distance(x,z,other.x,other.z)<.66f);
                if(occupied && e.regional.index==e.regional.points.Length/2-1 && County.Zone(e.x,e.z)==e.regional.destination && gap<2)
                {EndRegional(e);continue;}
                if(!occupied && MigrationClear(e.x,e.z,x,z))
                {e.x=x;e.z=z;e.regional.blocked=0;NextRegionalPoint(e);}
                else if((e.regional.blocked+=seconds)>4)EndRegional(e);
            }
        }
        void RegionalClock(float minutesPassed,bool skipping=false)
        {
            if(BabyMode||!scares || minutesPassed<=0)return;
            double end=day*1440d+minutes+clockResidual;
            double cursor=end-minutesPassed;
            if(regionalPulse<0)regionalPulse=(int)Math.Floor(cursor/20);
            bool ready=false;
            // Process up to one full overnight skip in five-minute slices. The
            // pressure is sampled at each historical pulse, not after a whole night
            // has decayed. Off-screen geometry is shared across the substeps.
            float left=Math.Min(minutesPassed,480);
            while(left>.0001f)
            {
                float slice=Math.Min(5,left);left-=slice;cursor+=slice;
                float decay=(float)Math.Exp(-slice*.00385f);
                for(int i=0;i<9;i++)districtNoise[i]*=decay;
                regionalClock+=slice;
                if(regionalClock>=4)
                {
                    float remainder=regionalClock%4,elapsed=regionalClock-remainder;
                    regionalClock=remainder;
                    for(float n=elapsed;n>.001f;n-=4)RegionalOffscreen(Math.Min(4,n)*(float)(DaySeconds/1440),ref ready,skipping);
                }
                int pulse=(int)Math.Floor(cursor/20);
                if(pulse>regionalPulse){regionalPulse=pulse;PlanRegionalMigration(pulse);ready=false;}
            }
            // Very large debug/legacy clock skips are bounded to avoid unbounded
            // work; decay the remaining pressure without teleporting any actors.
            if(minutesPassed>480)
            {
                float decay=(float)Math.Exp(-(minutesPassed-480)*.00385f);
                for(int i=0;i<9;i++)districtNoise[i]*=decay;
                regionalPulse=(int)Math.Floor(end/20);
            }
        }
        void RestoreRegional()
        {
            if(districtNoise==null || districtNoise.Length!=9)districtNoise=new float[9];
            if(districtNoiseX==null || districtNoiseX.Length!=9)districtNoiseX=new float[9];
            if(districtNoiseZ==null || districtNoiseZ.Length!=9)districtNoiseZ=new float[9];
            for(int i=0;i<9;i++)
            {
                districtNoise[i]=ValidPercent(districtNoise[i]);
                if(!(Math.Abs(districtNoiseX[i])<=County.Edge && Math.Abs(districtNoiseZ[i])<=County.Edge))
                {districtNoiseX[i]=(i%3-1)*60;districtNoiseZ[i]=(i/3-1)*60;}
            }
            if(!(regionalClock>=0&&regionalClock<4))regionalClock=0;
            if(regionalPulse< -1 || regionalPulse>(day*1440+(int)minutes)/20)regionalPulse=-1;
            foreach(var e in enemies)
            {
                e.regional??=new RegionalTransit();
                var state=e.regional;
                if(!state.Active || state.points.Length%2!=0 || state.points.Length>54 || state.destination<0 || state.destination>8 ||
                    e.hp<=0 || e.level!=0 || e.id<1000 || e.id>=2000 || e.stair.Active ||
                    !(state.blocked>=0 && state.blocked<=4))
                {state.Clear();continue;}
                foreach(float v in state.points)if(!(Math.Abs(v)<=County.Edge)){state.Clear();break;}
            }
        }
    }
}
