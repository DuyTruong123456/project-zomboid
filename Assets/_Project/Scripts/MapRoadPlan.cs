using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed class MapRoadPlan
    {
        public readonly float[] Points;
        public readonly string Status;
        public readonly bool OutsideTarget;
        public bool Ready=>Points!=null&&Points.Length>=4;
        public float Length
        {
            get
            {
                float sum=0;if(Points==null)return sum;
                for(int i=2;i<Points.Length;i+=2)sum+=Expedition.Distance(Points[i-2],Points[i-1],Points[i],Points[i+1]);
                return sum;
            }
        }
        public MapRoadPlan(float[] points,string status,bool outside=false)
        {Points=points;Status=status;OutsideTarget=outside;}
    }
    public sealed partial class Expedition
    {
        // The map is a survey of explored sectors, not an omniscient navigator.
        // Test all intervals split by actual district boundaries, not only ends.
        public bool MapRouteKnown(float x,float z,float a,float b)
        {
            if(!explored.Contains(County.Zone(x,z))||!explored.Contains(County.Zone(a,b)))return false;
            var split=new List<float>(6){0,1};
            void Cut(float p,float q)
            {
                if(Math.Abs(q-p)<.0001f)return;
                foreach(float edge in new[]{-30f,30f})
                {float t=(edge-p)/(q-p);if(t>0&&t<1)split.Add(t);}
            }
            Cut(x,a);Cut(z,b);split.Sort();
            for(int i=1;i<split.Count;i++)
            {
                float t=(split[i-1]+split[i])*.5f;
                if(!explored.Contains(County.Zone(x+(a-x)*t,z+(b-z)*t)))return false;
            }
            return true;
        }
        public MapRoadPlan PlanKnownRoute()
        {
            if(Car is Vehicle car)return PlanKnownDriveRoute(car);
            MapRoadPlan No(string why)=>new(null,why);
            if(level!=0||inside!=null||shelter.Contains(X,Z))return No("Step outside to plan");
            if(!Destination(out float tx,out float tz)||float.IsNaN(tx)||float.IsNaN(tz)||
               float.IsInfinity(tx)||float.IsInfinity(tz)||Math.Abs(tx)>County.Edge-.4f||Math.Abs(tz)>County.Edge-.4f)
                return No("Track a valid destination first");
            if(!explored.Contains(County.Zone(tx,tz))||!explored.Contains(County.Zone(X,Z)))return No("Destination is not surveyed");
            // A tracked target can be inside a real building. End only at its
            // authored exterior approach, never imply a path through a wall.
            bool outside=false;
            if(shelter.Contains(tx,tz)){tx=camp.GateX;tz=camp.GateZ;outside=true;}
            else foreach(var h in parcels)
            {
                if(!h.Contains(tx,tz))continue;
                var d=h.Find(Fixture.Door);if(d==null)return No("No known exterior approach");
                float dx=d.X-h.x,dz=d.Z-h.z,m=Distance(dx,dz,0,0);
                if(m<.1f)return No("No known exterior approach");
                tx=d.X+dx/m*1.15f;tz=d.Z+dz/m*1.15f;outside=true;break;
            }
            if(Distance(X,Z,tx,tz)<.7f)return No("Already at the approach");
            MigrationObstacles();
            bool ClearKnown(float x,float z,float a,float b)=>MapRouteKnown(x,z,a,b)&&MigrationClear(x,z,a,b);
            MapRoadPlan Yes(float[] path)=>new(path,outside?"Estimated route to exterior":"Estimated route",outside);
            float sx=X,sz=Z;
            if(ClearKnown(sx,sz,tx,tz))return Yes(new[]{sx,sz,tx,tz});
            var xx=County.RoadsX;var zz=County.RoadsZ;int w=xx.Length,hz=zz.Length,n=w*hz;
            float[] start=new float[n],end=new float[n],ax=new float[n],az=new float[n],bx=new float[n],bz=new float[n];
            for(int i=0;i<n;i++){start[i]=float.MaxValue;end[i]=float.MaxValue;}
            void Connect(float x,float z,float[] costs,float[] px,float[] pz)
            {
                void Seed(int i,float a,float b,float cost)
                {
                    float rx=xx[i%w],rz=zz[i/w];
                    if(!ClearKnown(x,z,a,b)||!ClearKnown(a,b,rx,rz))return;
                    cost+=Distance(a,b,rx,rz);
                    if(cost<costs[i]){costs[i]=cost;px[i]=a;pz[i]=b;}
                }
                for(int i=0;i<w;i++)
                {
                    float gap=Math.Abs(x-xx[i]);if(gap>28)continue;
                    for(int j=0;j<hz;j++)if(Math.Abs(z-zz[j])<=90)Seed(i+j*w,xx[i],z,gap);
                }
                for(int j=0;j<hz;j++)
                {
                    float gap=Math.Abs(z-zz[j]);if(gap>28)continue;
                    for(int i=0;i<w;i++)if(Math.Abs(x-xx[i])<=90)Seed(i+j*w,x,zz[j],gap);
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
                if(k<0||cost>best||cost>900)break;
                seen[k]=true;
                if(end[k]<float.MaxValue&&cost+end[k]<best){goal=k;best=cost+end[k];}
                int ix=k%w,iz=k/w;
                void Add(int a,int b)
                {
                    if(a<0||a>=w||b<0||b>=hz)return;int v=a+b*w;
                    float c=cost+Distance(xx[ix],zz[iz],xx[a],zz[b]);
                    if(seen[v]||c>=dist[v]||!ClearKnown(xx[ix],zz[iz],xx[a],zz[b]))return;
                    dist[v]=c;prev[v]=k;
                }
                Add(ix-1,iz);Add(ix+1,iz);Add(ix,iz-1);Add(ix,iz+1);
            }
            if(goal>=0&&best<=900)
            {
                var reverse=new List<int>();int at=goal;
                while(at>=0&&reverse.Count<n){reverse.Add(at);at=prev[at];}
                if(at==-1&&reverse.Count>0)
                {
                    var result=new List<float>{sx,sz};
                    void Point(float a,float b){if(Distance(result[result.Count-2],result[result.Count-1],a,b)<.05f)return;result.Add(a);result.Add(b);}
                    int first=reverse[reverse.Count-1];Point(ax[first],az[first]);
                    for(int i=reverse.Count-1;i>=0;i--){int k=reverse[i];Point(xx[k%w],zz[k/w]);}
                    Point(bx[goal],bz[goal]);Point(tx,tz);
                    if(result.Count>=4)return Yes(result.ToArray());
                }
            }
            // A short winding approach can lack a straight road connector.
            // Reuse the existing swept local geometry, then reject any section
            // in an unvisited district (never draw an unrevealed route).
            if(Distance(sx,sz,tx,tz)<=125)
            {
                var local=FineWorldPath(sx,sz,tx,tz);
                if(local!=null)
                {
                    for(int i=2;i<local.Length;i+=2)if(!ClearKnown(local[i-2],local[i-1],local[i],local[i+1]))return No("No surveyed route found");
                    return Yes(local);
                }
            }
            return No("No surveyed route found");
        }
        MapRoadPlan PlanKnownDriveRoute(Vehicle car)
        {
            MapRoadPlan No(string why)=>new(null,why);
            if(Math.Abs(car.speed)>.35f||boarding!=0)return No("Stop the vehicle to plan");
            if(!Destination(out float tx,out float tz)||!(Math.Abs(tx)<=County.Edge-.4f&&Math.Abs(tz)<=County.Edge-.4f))return No("Track a valid destination first");
            if(!explored.Contains(County.Zone(X,Z))||!explored.Contains(County.Zone(tx,tz)))return No("Destination is not surveyed");
            MigrationObstacles();
            float padding=car.Spec.width*.5f+.22f,turn=(float)Math.Sqrt(car.Spec.width*car.Spec.width+car.Spec.length*car.Spec.length)*.5f+.12f;
            bool Clear(float x,float z,float a,float b)=>MapRouteKnown(x,z,a,b)&&MigrationClear(x,z,a,b,padding);
            bool Junction(float x,float z)=>MigrationClear(x,z,x,z,turn);
            var roadX=County.RoadsX;var roadZ=County.RoadsZ;int w=roadX.Length,h=roadZ.Length,n=w*h;
            var starts=new List<(float x,float z,float cost)>();var finishes=new List<(float x,float z,float cost)>();
            void Project(float x,float z,float limit,bool start,List<(float x,float z,float cost)> result)
            {
                void Try(float a,float b)
                {
                    float distance=Distance(x,z,a,b);if(distance>limit||!MapRouteKnown(x,z,a,b)||!MigrationClear(a,b,a,b,padding))return;
                    if(start&&!Clear(x,z,a,b))return;
                    if(!result.Exists(p=>Distance(p.x,p.z,a,b)<.05f))result.Add((a,b,distance));
                }
                foreach(int lane in roadX)Try(lane,z);foreach(int lane in roadZ)Try(x,lane);
            }
            Project(X,Z,10,true,starts);Project(tx,tz,32,false,finishes);
            if(starts.Count==0||finishes.Count==0)return No("No surveyed vehicle approach");
            float best=float.MaxValue;float[] chosen=null;
            void Candidate(float distance,List<float> points)
            {
                if(distance<best&&points.Count>=4){best=distance;chosen=points.ToArray();}
            }
            void Point(List<float> points,float x,float z)
            {if(points.Count==0||Distance(points[points.Count-2],points[points.Count-1],x,z)>.05f){points.Add(x);points.Add(z);}}
            // Same-road short trip avoids a needless distant intersection.
            foreach(var a in starts)foreach(var b in finishes)
                if((Math.Abs(a.x-b.x)<.05f||Math.Abs(a.z-b.z)<.05f)&&Clear(a.x,a.z,b.x,b.z))
                {var path=new List<float>();Point(path,X,Z);Point(path,a.x,a.z);Point(path,b.x,b.z);Candidate(a.cost+Distance(a.x,a.z,b.x,b.z)+b.cost*3,path);}
            var dist=new float[n];var prev=new int[n];var visited=new bool[n];var seeds=new int[n];var endCost=new float[n];var endSeed=new int[n];
            for(int i=0;i<n;i++){dist[i]=endCost[i]=float.MaxValue;prev[i]=-2;seeds[i]=endSeed[i]=-1;}
            void Connect(List<(float x,float z,float cost)> projections,bool start)
            {
                for(int p=0;p<projections.Count;p++)
                {
                    var a=projections[p];for(int i=0;i<n;i++)
                    {
                        float x=roadX[i%w],z=roadZ[i/w];
                        if(!(Math.Abs(a.x-x)<.05f||Math.Abs(a.z-z)<.05f)||Distance(a.x,a.z,x,z)>110||!Junction(x,z)||!Clear(a.x,a.z,x,z))continue;
                        float cost=Distance(a.x,a.z,x,z)+a.cost*(start?1:3);
                        if(start&&cost<dist[i]){dist[i]=cost;prev[i]=-1;seeds[i]=p;}
                        if(!start&&cost<endCost[i]){endCost[i]=cost;endSeed[i]=p;}
                    }
                }
            }
            Connect(starts,true);Connect(finishes,false);
            for(int pass=0;pass<n;pass++)
            {
                float cost=float.MaxValue;int current=-1;for(int k=0;k<n;k++)if(!visited[k]&&dist[k]<cost){cost=dist[k];current=k;}
                if(current<0||cost>best||cost>900)break;visited[current]=true;
                if(endSeed[current]>=0&&cost+endCost[current]<best)
                {
                    var backward=new List<int>();int k=current;while(k>=0&&backward.Count<n){backward.Add(k);k=prev[k];}
                    if(k==-1&&seeds[backward[backward.Count-1]]>=0)
                    {
                        var a=starts[seeds[backward[backward.Count-1]]];var b=finishes[endSeed[current]];var path=new List<float>();Point(path,X,Z);Point(path,a.x,a.z);
                        for(int j=backward.Count-1;j>=0;j--){int node=backward[j];Point(path,roadX[node%w],roadZ[node/w]);}Point(path,b.x,b.z);Candidate(cost+endCost[current],path);
                    }
                }
                int ix=current%w,iz=current/w;float cx=roadX[ix],cz=roadZ[iz];
                void Neighbor(int x,int z)
                {
                    if(x<0||x>=w||z<0||z>=h)return;int k=x+z*w;float nx=roadX[x],nz=roadZ[z],c=cost+Distance(cx,cz,nx,nz);
                    if(visited[k]||c>=dist[k]||!Junction(nx,nz)||!Clear(cx,cz,nx,nz))return;dist[k]=c;prev[k]=current;
                }
                Neighbor(ix-1,iz);Neighbor(ix+1,iz);Neighbor(ix,iz-1);Neighbor(ix,iz+1);
            }
            return chosen==null?No("No surveyed vehicle approach"):new MapRoadPlan(chosen,"Estimated road route to approach",true);
        }

    }
}
