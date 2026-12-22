using System;
using System.Collections.Generic;
namespace Greywood
{
    public readonly struct CompoundFencePiece
    {
        public readonly float X,Y,Z,W,H,D;
        public readonly bool Frame;
        public CompoundFencePiece(float x,float y,float z,float w,float h,float d,bool frame)
        {X=x;Y=y;Z=z;W=w;H=h;D=d;Frame=frame;}
    }
    public static class MilitaryCompoundAppearance
    {
        // Stable parcel identities authored independently by county site data.
        public static bool Supports(int id)=>id is 75 or 76 or 77;
        public static bool BarracksBunk(Fitting f)=>f?.house?.id==Parcel.MilitaryBarracks&&f.kind==Fixture.Bed&&f.label=="Barracks bunk";
        public static bool AidCot(Fitting f)=>f?.house?.id==Parcel.MilitaryAidStore&&f.kind==Fixture.Bed&&f.label=="Aid cot";
        public static bool WorkDesk(Fitting f)=>f?.house?.MilitarySite==true&&f.kind==Fixture.Desk;
        public static bool AidCabinet(Fitting f)=>f?.house?.id==Parcel.MilitaryAidStore&&f.kind==Fixture.Medicine;
        public static string Sign(int id)=>id switch {75=>"FORT ASHFALL / EVACUATION",76=>"FORT ASHFALL / BARRACKS",77=>"FORT ASHFALL / AID STORE",_=>""};
        public static int FixtureColor(Fitting fitting)=>fitting!=null&&fitting.house!=null&&Supports(fitting.house.id)?
            fitting.kind switch{Fixture.Bed or Fixture.Case or Fixture.Box or Fixture.Laundry=>0xa7af91,Fixture.Medicine=>0xe0dbca,_=>0xffffff}:0xffffff;
        public static int WallColor(int id)=>id switch{75=>0x7f826d,76=>0x7a8573,77=>0x969580,_=>0xffffff};
        public static int MaxPosts(bool economy)=>economy?5:8;
        // Render exactly the model's existing collision segments without
        // bridging openings. The compact old fencing matches the game block
        // thickness; there are no extra navigational barriers.
        public static List<CompoundFencePiece> Fence(Block b,bool economy)
        {
            var parts=new List<CompoundFencePiece>();if(b.w<=0||b.d<=0)return parts;
            bool horizontal=b.w>=b.d;float span=horizontal?b.w:b.d,thick=horizontal?b.d:b.w;
            float frame=Math.Min(.13f,thick),post=Math.Min(.13f,span);
            int posts=Math.Max(1,Math.Min(MaxPosts(economy),1+(int)Math.Ceiling(span/3f)));
            void Add(float u,float y,float len,float h,float depth,bool rigid)
            {
                parts.Add(horizontal?new CompoundFencePiece(b.x+u,y,b.z,len,h,depth,rigid):
                    new CompoundFencePiece(b.x,y,b.z+u,depth,h,len,rigid));
            }
            // Two continuous aged rails, exact existing collision length.
            Add(0,.34f,span,.11f,frame,true);Add(0,1.42f,span,.11f,frame,true);
            Add(0,.9f,span,.94f,Math.Min(.025f,thick),false);
            for(int i=0;i<posts;i++)
            {
                float u=posts==1?0:(i/(float)(posts-1)-.5f)*(span-post);
                Add(u,.88f,post,1.76f,frame,true);
            }
            return parts;
        }
        public static bool Inside(Block b,CompoundFencePiece p)=>Math.Abs(b.x-p.X)+p.W*.5f<=b.w*.5f+.001f&&Math.Abs(b.z-p.Z)+p.D*.5f<=b.d*.5f+.001f;
    }
}
