using System;
using System.Collections.Generic;

namespace Greywood
{
    public static class Reedwater
    {
        public const int Cabin=73, ForestVisit=-903, PondVisit=-904, Encounter=16031;
        public const float X=-135, Z=63, RX=9.1f, RZ=7.05f, CabinX=-124.8f, CabinZ=80.2f;
        public const float PierStart=X+2.6f, PierEnd=X+10.2f, PierHalf=1.14f;
        public const float DeepEdge=.735f;
        public static readonly (float x,float z)[][] Trails=
        {
            new (float,float)[]{(-98,71.6f),(-109,71.6f),(-115.7f,69.9f),(-120.8f,66f),(-124.9f,63)},
            new (float,float)[]{(-120.8f,66f),(-121.4f,71.1f),(-124.8f,73.6f),(-124.8f,74.05f)},
            new (float,float)[]{(-132.6f,71.5f),(-136f,74.1f),(-142.2f,77.9f),(-147.1f,78.8f)},
            new (float,float)[]{(-124.8f,72.9f),(-129.2f,72.7f),(-132.6f,71.5f)}
        };
        public readonly struct Tree
        {
            public readonly float x,z,height,radius,yaw;
            public readonly int type,seed;
            public Tree(float x,float z,float height,float radius,float yaw,int type,int seed)
            {this.x=x;this.z=z;this.height=height;this.radius=radius;this.yaw=yaw;this.type=type;this.seed=seed;}
        }
        public static readonly Tree[] Trees=Array.FindAll(BuildTrees(),t=>!Foxglove.Clearing(t.x,t.z));
        public static readonly Block[] Pool=PoolBlocks();
        public static bool InForest(float x,float z)=>x>=-148 && x<=-114 && z>=40 && z<=89;
        public static bool Pier(float x,float z)=>x>=PierStart-.06f && x<=PierEnd+.06f && Math.Abs(z-Z)<=PierHalf;
        public static float ShoreShape(double a)=>(float)(1+.055*Math.Sin(3*a+.55)+.065*Math.Cos(5*a-.82)+.042*Math.Sin(2*a-1));
        public static float Shore(float x,float z)
        {
            float dx=(x-X)/RX,dz=(z-Z)/RZ;
            return (float)Math.Sqrt(dx*dx+dz*dz)/ShoreShape(Math.Atan2(dz,dx));
        }
        public static bool Wet(float x,float z)=>Math.Abs(x-X)<RX+1.3f && Math.Abs(z-Z)<RZ+1.1f && Shore(x,z)<.993f && !Pier(x,z);
        public static float TrailGap(float x,float z)
        {
            float best=100;
            foreach(var path in Trails)for(int j=1;j<path.Length;j++)
            {
                var a=path[j-1];var b=path[j];float dx=b.x-a.x,dz=b.z-a.z;
                float f=Math.Max(0,Math.Min(1,((x-a.x)*dx+(z-a.z)*dz)/(dx*dx+dz*dz)));
                float ex=x-(a.x+dx*f),ez=z-(a.z+dz*f),ds=ex*ex+ez*ez;
                if(ds<best)best=ds;
            }
            return (float)Math.Sqrt(best);
        }
        public static void AddCabin(List<Parcel> parcels)
        {
            var h=Parcel.Residence(Cabin,"Reedwater ranger cabin",CabinX,CabinZ,Plan.Cottage);
            h.clue="The boardwalk crosses the deep stretch. From the cabin, take the south fork. If you hear a call from the woods, don't answer.";
            var supplies=h.items.Find(v=>v.kind==Fixture.Cupboard && v.state.stock>0);
            if(supplies!=null){supplies.label="Ranger emergency cache";supplies.loot=Item.Bandage;supplies.state.stock=4;}
            AlderbreakPaperMap.InstallPaper(h);
            parcels.Add(h);
        }
        static Tree[] BuildTrees()
        {
            var rng=new Random(254613);var trees=new List<Tree>(96);
            float Draw(double a,double b)=>(float)(a+(b-a)*rng.NextDouble());
            for(int i=0;i<820 && trees.Count<88;i++)
            {
                float x=Draw(-146,-116),z=Draw(40,89),radius=Draw(.19,.34);
                if(County.StreetDistance(x,z)<4.6f || TrailGap(x,z)<1.88f || Shore(x,z)<1.25f ||
                   (Math.Abs(x-CabinX)<6.65f && Math.Abs(z-CabinZ)<8.35f) ||
                   trees.Exists(t=>Expedition.Distance(x,z,t.x,t.z)<2.35f))continue;
                int type=rng.Next(6);type=type<3?0:type<5?1:2;
                trees.Add(new Tree(x,z,type==0?Draw(3.8,6.6):type==1?Draw(3.3,5.65):Draw(3.1,5.75),
                    radius,Draw(0,360),type,rng.Next(9000)));
            }
            return trees.ToArray();
        }
        static Block[] PoolBlocks()
        {
            const float step=.50f;
            var blocks=new List<Block>();
            for(int row=-17;row<=17;row++)
            {
                float z=Z+row*step;
                int first=99;
                for(int col=-22;col<=23;col++)
                {
                    float x=X+col*step;
                    bool deep=col<23 && Shore(x,z)<DeepEdge && !(x>=PierStart-.31f && Math.Abs(z-Z)<=PierHalf+.22f);
                    if(deep && first==99)first=col;
                    if(deep || first==99)continue;
                    blocks.Add(new Block(X+(first+col-1)*step*.5f,z,(col-first)*step,step+.035f,true));first=99;
                }
            }
            return blocks.ToArray();
        }
    }

    public sealed partial class Expedition
    {
        public bool ShoreWading=>level==0 && inside==null && PondWet(X,Z);
        public string WoodlandName=>level==0 && Reedwater.InForest(X,Z)
            ?Reedwater.Shore(X,Z)<1.64f?"Reedwater Pond":"Alderbreak Forest":null;
        void ReedwaterBlocks()
        {
            if(level!=0 || X< -178 || X> -85 || Z<12 || Z>117)return;
            foreach(var t in Reedwater.Trees)
                if(Math.Abs(t.x-X)<29 && Math.Abs(t.z-Z)<29)obstacles.Add(new Block(t.x,t.z,t.radius*2,t.radius*2));
            if(Math.Abs(X-Reedwater.X)<34 && Math.Abs(Z-Reedwater.Z)<29)obstacles.AddRange(Reedwater.Pool);
            if(Range(Foxglove.X,Foxglove.Z)<32)obstacles.AddRange(Foxglove.Blocks);
        }
        // Version-one saves could be standing on what is now a new tree or deep water.
        void ReedwaterRestore()
        {
            if(level!=0 || !Reedwater.InForest(X,Z))return;
            bool NewBlock(float x,float z)
            {
                foreach(var b in Reedwater.Pool)if(b.Overlaps(x,z))return true;
                foreach(var b in Foxglove.Blocks)if(b.Overlaps(x,z))return true;
                if(Foxglove.HutZone(x,z)&&!Free(x,z))return true;
                foreach(var t in Reedwater.Trees)
                    if(Math.Abs(x-t.x)<t.radius+.29f && Math.Abs(z-t.z)<t.radius+.29f)return true;
                return false;
            }
            var car=Car;
            if(!NewBlock(X,Z) && (car==null || !NewBlock(car.x,car.z)))return;
            float sx=X,sz=Z;
            for(float r=.55f;r<22;r+=.25f)
                for(int i=0;i<20;i++)
                {
                    double a=i*Math.PI*.10;float x=sx+r*(float)Math.Cos(a),z=sz+r*(float)Math.Sin(a);
                    if(NewBlock(x,z) || !Free(x,z) || car!=null && (PondWet(x,z) || Reedwater.Pier(x,z)))continue;
                    X=CameraX=x;Z=CameraZ=z;
                    if(car!=null){car.x=x;car.z=z;car.speed=0;}
                    Plant();Refresh(true);return;
                }
        }
        void ReedwaterTravel()
        {
            if(level!=0 || !Reedwater.InForest(X,Z))return;
            if(!visited.Contains(Reedwater.ForestVisit))
            {
                visited.Add(Reedwater.ForestVisit);
                LogEntry("Alderbreak Forest • Follow the blazed trail to the ranger cabin and pond.");
                Tell("Alderbreak Forest • Follow the trail");
            }
            if(Reedwater.Shore(X,Z)<1.6f && !visited.Contains(Reedwater.PondVisit))
            {
                visited.Add(Reedwater.PondVisit);
                LogEntry("Reedwater Pond • The shallow fringe is noisy. Stay on the boardwalk in deep water.");
                Tell("Reedwater Pond • "+PondLevelLabel+" • use the boardwalk");
            }
            if(!scares || Range(Reedwater.X,Reedwater.Z)>20 || surveyed.Contains(Reedwater.Encounter))return;
            surveyed.Add(Reedwater.Encounter);
            void Spawn(int id,float x,float z,InfectedVariant type)
            {
                if(enemies.Exists(e=>e.id==id))return;
                for(int i=0;i<25;i++)
                {
                    double a=i*2.399963;float dist=i==0?0:.28f+i*.058f;
                    float px=x+dist*(float)Math.Cos(a),pz=z+dist*(float)Math.Sin(a);
                    if(Range(px,pz)<2.6f || !Free(px,pz) || enemies.Exists(e=>e.level==0 && Distance(e.x,e.z,px,pz)<.9f))continue;
                    enemies.Add(Infected.Wild(id,px,pz,type));return;
                }
            }
            Spawn(16031,-133.5f,56.1f,InfectedVariant.Wader);
            Spawn(16032,-140.3f,67.8f,InfectedVariant.Wader);
            Spawn(16033,-125.7f,55.7f,InfectedVariant.Bramble);
            Spawn(16034,-140.3f,74.6f,InfectedVariant.Bramble);
            Spawn(16035,-118.8f,69.5f,InfectedVariant.Caller);
        }
    }
}

