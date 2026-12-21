using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum StreetTraceKind { ShoulderLitter, RubberScuff, EvacuationRemnant }
    public readonly struct StreetTrace
    {
        public readonly int id,lane,tile,side;
        public readonly bool vertical;
        public readonly float x,z;
        public readonly StreetTraceKind kind;
        public StreetTrace(int id,int lane,int tile,int side,bool vertical,float x,float z,StreetTraceKind kind)
        {this.id=id;this.lane=lane;this.tile=tile;this.side=side;this.vertical=vertical;this.x=x;this.z=z;this.kind=kind;}
    }
    // A pure bounded selection over real County road tiles. Stable identities
    // and shoulder-only geometry survive unloading without save data.
    public static class StreetTracePlanner
    {
        public const int FullCap=16,EconomyCap=8;
        public const float Range=22f,ShoulderOffset=3.17f,Across=.35f,Along=.91f;
        public static int Cap(bool economy)=>economy?EconomyCap:FullCap;
        static uint Seed(int id,int channel)
        {
            unchecked
            {
                uint n=(uint)id*0x9e3779b9u+(uint)channel*0x85ebca6bu;
                n^=n>>16;n*=0x7feb352du;n^=n>>15;n*=0x846ca68bu;return n^(n>>16);
            }
        }
        public static float Sample(int id,int channel)=>(Seed(id,channel)&0xffffu)/65535f;
        public static int Id(bool vertical,int lane,int tile,int side)
            =>(vertical?100000:200000)+(lane+1)*1000+(tile+27)*2+(side>0?1:0);
        public static StreetTrace At(bool vertical,int lane,int tile,int side)
        {
            int key=Id(vertical,lane,tile,side);
            float cross=(vertical?County.RoadsX[lane]:County.RoadsZ[lane])+side*ShoulderOffset;
            float along=tile*9+(Sample(key,17)-.5f)*3.5f;
            return new StreetTrace(key,lane,tile,side,vertical,vertical?cross:along,vertical?along:cross,(StreetTraceKind)(Seed(key,31)%3u));
        }
        static float GapSquared(StreetTrace t,float x,float z)
        {
            float dx=t.x-x,dz=t.z-z;return dx*dx+dz*dz;
        }
        static bool Hit(float x,float z,float rx,float rz,float px,float pz,float pw,float pd)
            =>Math.Abs(x-px)<rx+pw && Math.Abs(z-pz)<rz+pd;
        public static bool Safe(StreetTrace t,IReadOnlyList<Parcel> parcels)
        {
            float rx=t.vertical?Across:Along,rz=t.vertical?Along:Across;
            if(Math.Abs(t.x)+rx>County.Edge-1 || Math.Abs(t.z)+rz>County.Edge-1)return false;
            if(t.side!=1 && t.side!=-1 || t.tile< -27 || t.tile>27 || t.lane<0 ||
                t.lane>=(t.vertical?County.RoadsX.Length:County.RoadsZ.Length))return false;
            float lane=t.vertical?County.RoadsX[t.lane]:County.RoadsZ[t.lane];
            float cross=t.vertical?t.x:t.z,along=t.vertical?t.z:t.x;
            // The existing road has a 2.5m running lane and 3.91m outer pavement.
            float offset=Math.Abs(cross-lane);
            if(offset-Across<2.59f || offset+Across>3.70f)return false;
            foreach(int crossing in t.vertical?County.RoadsZ:County.RoadsX)
                if(Math.Abs(along-crossing)<4.6f+Along)return false;
            // Protect the entire scenic forest rectangle plus its trail edge,
            // not just the current shoreline (water changes with weather).
            if(Hit(t.x,t.z,rx+.65f,rz+.65f,-131,64.5f,17,24.5f))return false;
            // Shelter is maintained separately from the county's parcel list.
            if(Hit(t.x,t.z,rx+.85f,rz+.85f,0,0,4,4))return false;
            for(int i=0;i<parcels.Count;i++)
            {
                var h=parcels[i];
                // Pedestrian approaches, parking, landmark grounds and service
                // aprons stay visually clean so existing prompts remain readable.
                bool important=h.Institution || h.PoliceStation || h.id==Parcel.Mercy || h.id==Parcel.Market ||
                    h.LocalExpansion || h.id==Parcel.AirportTerminal || h.id==Parcel.Zoo || h.id==Parcel.FireStation;
                float margin=important?3.5f:h.Parking?2.5f:.85f;
                if(Hit(t.x,t.z,rx+margin,rz+margin,h.x,h.z,h.w,h.d))return false;
                if(h.Institution && Hit(t.x,t.z,rx+.85f,rz+.85f,h.x,h.z+h.d+4,Math.Max(8,h.w),4.7f))return false;
                foreach(var b in h.grounds)if(Hit(t.x,t.z,rx+.9f,rz+.9f,b.x,b.z,b.w*.5f,b.d*.5f))return false;
            }
            return true;
        }
        // The caller owns/reuses the bounded output list. Insertion only occurs
        // when a candidate is selected; no deferred queries or per-frame lists.
        public static void Fill(List<StreetTrace> result,IReadOnlyList<Parcel> parcels,float x,float z,bool economy)
        {
            result.Clear();int cap=Cap(economy);
            void Try(StreetTrace t)
            {
                float gap=GapSquared(t,x,z);
                if(gap>=Range*Range)return;
                int district=County.Zone(t.x,t.z);
                uint density=district is 0 or 7?15u:district==3?47u:34u;
                if(Seed(t.id,19)%100u>=density || !Safe(t,parcels))return;
                int i=0;
                for(;i<result.Count;i++)
                {
                    float previous=GapSquared(result[i],x,z);
                    if(gap<previous || gap==previous && t.id<result[i].id)break;
                }
                if(i>=cap)return;
                if(result.Count==cap)result.RemoveAt(cap-1);
                result.Insert(i,t);
            }
            for(int axis=0;axis<2;axis++)
            {
                bool vertical=axis==0;
                var roads=vertical?County.RoadsX:County.RoadsZ;
                float cross=vertical?x:z,along=vertical?z:x;
                int first=Math.Max(-27,(int)Math.Floor((along-Range-2)/9));
                int last=Math.Min(27,(int)Math.Ceiling((along+Range+2)/9));
                for(int lane=0;lane<roads.Length;lane++)
                {
                    if(Math.Abs(roads[lane]-cross)>Range+ShoulderOffset)continue;
                    for(int tile=first;tile<=last;tile++)
                        for(int side=-1;side<=1;side+=2)Try(At(vertical,lane,tile,side));
                }
            }
        }
    }
}
