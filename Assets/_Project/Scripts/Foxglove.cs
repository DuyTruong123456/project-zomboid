using System;
using System.Collections.Generic;

namespace Greywood
{
    public static class Foxglove
    {
        public const int Hut=74,Cache=7495,Encounter=16320,First=16321;
        public const float X=-142.55f,Z=85,W=3.15f,D=2.70f;
        public const float TentX=-146.0f,TentZ=80.25f,Tent2X=-138.6f,Tent2Z=87.2f,TarpX=-138.6f,TarpZ=80.65f;
        public const float RingX=-140.65f,RingZ=80.25f;
        public static bool Clearing(float x,float z)=>x>-149 && x< -136 && z>77.4f && z<89.7f;
        public static bool Cover(float x,float z)=>Math.Abs(x-TentX)<.91f && Math.Abs(z-TentZ)<1.12f ||
            Math.Abs(x-Tent2X)<.91f && Math.Abs(z-Tent2Z)<1.12f ||
            Math.Abs(x-TarpX)<1.22f && Math.Abs(z-TarpZ)<1.04f;
        public static readonly Block[] Blocks=MakeBlocks();
        static Block[] MakeBlocks()
        {
            var list=new List<Block>();
            foreach(var (x,z) in new[]{(TentX,TentZ),(Tent2X,Tent2Z)})
            {
                list.Add(new Block(x-1.08f,z,.14f,2.34f,true));
                list.Add(new Block(x+1.08f,z,.14f,2.34f,true));
                list.Add(new Block(x,z+1.12f,2.16f,.13f,true));
            }
            foreach(int side in new[]{-1,1})foreach(int back in new[]{-1,1})
                list.Add(new Block(TarpX+side*1.24f,TarpZ+back*1.03f,.17f,.17f,true));
            list.Add(new Block(RingX,RingZ,.76f,.76f,true));
            return list.ToArray();
        }
        public static bool HutZone(float x,float z)=>Math.Abs(x-X)<W+.7f&&Math.Abs(z-Z)<D+.7f;
        public static void Install(List<Parcel> parcels)
        {
            var h=new Parcel{id=Hut,name="Foxglove campsite",x=X,z=Z,w=W,d=D,zone=County.Zone(X,Z),plan=Plan.Cabin,
                clue="The volunteer trail crew left a log beside the table. The first-aid chest uses the code written in it."};
            float l=X-W,r=X+W,b=Z-D,t=Z+D;
            h.walls.Add(new Block(l,Z,.20f,D*2));h.walls.Add(new Block(r,Z,.20f,D*2));
            foreach(int side in new[]{-1,1})
            {
                h.walls.Add(new Block(X+side*(W+1)*.5f,b,W-1,.2f));
                h.walls.Add(new Block(X+side*(W+.78f)*.5f,t,W-.78f,.2f));
            }
            void Add(Fixture kind,float x,float z,int yaw=0,Item loot=Item.Food,int stock=0,float height=0,string label=null)
            {
                int id=Hut*100+h.items.Count+1;
                h.items.Add(new Fitting{id=id,house=h,kind=kind,x=x,z=z,yaw=yaw,loot=loot,height=height,label=label,
                    state=new Change{id=id,stock=stock,on=kind==Fixture.Panel}});
            }
            Add(Fixture.Door,X,b);Add(Fixture.Window,X,t);
            Add(Fixture.Panel,r-.2f,b+1.0f,-90,Item.Parts,0,1.09f);
            Add(Fixture.Table,l+.78f,b+1.15f);
            Add(Fixture.Note,l+.79f,b+1.14f,0,Item.Journal,0,.86f,"Foxglove crew log");
            Add(Fixture.Bed,l+1.13f,t-1.09f,90);
            Add(Fixture.Chair,l+.78f,b+2.05f,180);
            Add(Fixture.Lamp,r-.61f,b+1.57f);
            Add(Fixture.Case,r-.61f,t-1.02f,-90,Item.Cloth,1);
            h.items.Add(new Fitting{id=Cache,house=h,kind=Fixture.Box,label="Trail crew first-aid chest",x=r-.66f,z=Z+.78f,
                yaw=-90,loot=Item.Kit,state=new Change{id=Cache,stock=2,locked=true}});
            parcels.Add(h);
        }
    }
    public sealed partial class Expedition
    {
        public bool foxgloveBriefed;
        bool ReadFoxglove(Fitting o)
        {
            if(o.house?.id!=Foxglove.Hut || o.kind!=Fixture.Note)return false;
            foxgloveBriefed=true;
            Tell("Trail crew log • First-aid chest code recovered. Cross-check the ranger cabin notes.");
            LogEntry(notice);return true;
        }
        void ReleaseFoxglove(Fitting o)
        {
            if(!foxgloveBriefed){Tell("Read the campsite crew log first");return;}
            o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
            Tell("First-aid chest unlocked");Noise(o.X,o.Z,6,"clatter");
        }
        void FoxgloveTravel()
        {
            if(level!=0 || inside!=null || !scares || Combat || surveyed.Contains(Foxglove.Encounter) ||
               Range(Foxglove.X,Foxglove.Z)<13 || Range(Foxglove.X,Foxglove.Z)>26 || enemies.Count>506)return;
            var hut=ByKey(Foxglove.Hut);if(hut==null)return;
            var offsets=new (float x,float z)[]{(-146.9f,85.8f),(-136.6f,86.75f)};
            var start=new (float x,float z)[2];
            for(int i=0;i<2;i++)
            {
                bool found=false;
                for(int n=0;n<36;n++)
                {
                    float a=n*2.399963f,r=n==0?0:.2f+n*.07f;
                    float x=offsets[i].x+r*(float)Math.Cos(a),z=offsets[i].z+r*(float)Math.Sin(a);
                    if(hut.Contains(x,z)||Range(x,z)<12||!Free(x,z)||enemies.Exists(e=>e.level==0&&e.hp>0&&Distance(e.x,e.z,x,z)<1.25f) ||
                       i>0&&Distance(x,z,start[0].x,start[0].z)<1.2f)continue;
                    start[i]=(x,z);found=true;break;
                }
                if(!found)return;
            }
            surveyed.Add(Foxglove.Encounter);
            enemies.Add(Infected.Wild(Foxglove.First,start[0].x,start[0].z,InfectedVariant.Bramble));
            enemies.Add(Infected.Wild(Foxglove.First+1,start[1].x,start[1].z,InfectedVariant.Listener));
        }
    }
}
