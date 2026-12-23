using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum RegionalShoulderKind { PackedEarth, FineGravel }
    public readonly struct RegionalShoulderPatch
    {
        public readonly int Id,Lane,Tile,Side,Slot;
        public readonly bool Vertical;
        public readonly float X,Z,Across,Along;
        public readonly RegionalShoulderKind Kind;
        public RegionalShoulderPatch(int id,int lane,int tile,int side,int slot,bool vertical,float x,float z,float across,float along,RegionalShoulderKind kind)
        {Id=id;Lane=lane;Tile=tile;Side=side;Slot=slot;Vertical=vertical;X=x;Z=z;Across=across;Along=along;Kind=kind;}
        public float SurfaceY=>Vertical?.034f:.047f;
    }
    // Stable low-poly render-only drifts in the actual paved shoulder band.
    // No surface substitution in driving physics, no road/path/collision edits.
    public static class RegionalRoadShoulder
    {
        public const float Range=24f,MinOffset=2.87f,MaxOffset=3.72f;
        public const int FullCap=42,EconomyCap=20,VerticesPerPatch=9,MaxVertices=FullCap*VerticesPerPatch;
        public static int Cap(bool economy)=>economy?EconomyCap:FullCap;
        public static bool TryAt(bool vertical,int lane,int tile,int side,int slot,out RegionalShoulderPatch patch)
        {
            patch=default;
            var roads=vertical?County.RoadsX:County.RoadsZ;
            if(lane<0||lane>=roads.Length||tile< -27||tile>27||(side!=1&&side!=-1)||(uint)slot>1)return false;
            int key=StreetTracePlanner.Id(vertical,lane,tile,side)*4+slot;
            float R(int n)=>StreetTracePlanner.Sample(key,n);
            var palette=RegionalRoadAppearance.At(vertical,roads[lane],tile);
            if(palette.Dust<.26f&&palette.Industry<.30f)return false;
            // Dust drifting onto rural shoulders versus compacted small gravel
            // in freight approaches. Urban core has no broad dirt patches.
            float earth=Math.Clamp((palette.Dust-.26f)*1.14f,0,.84f);
            float gravel=Math.Clamp(.48f*palette.Industry+.13f*palette.Dust,0,.58f);
            float probability=Math.Min(.96f,earth+gravel);
            if(R(2)>=probability)return false;
            var kind=earth>0&&R(3)<earth/Math.Max(.01f,earth+gravel)?RegionalShoulderKind.PackedEarth:RegionalShoulderKind.FineGravel;
            float cross=roads[lane]+side*(3.22f+.12f*R(5));
            float along=tile*RegionalRoadAppearance.ModuleLength+(slot==0?-2.06f:2.06f)+(R(8)-.5f)*.48f;
            float width=.21f+.08f*R(11),length=.66f+.34f*R(13);
            patch=new RegionalShoulderPatch(key,lane,tile,side,slot,vertical,vertical?cross:along,vertical?along:cross,width,length,kind);
            return true;
        }
        public static bool Safe(RegionalShoulderPatch patch,IReadOnlyList<Parcel> parcels)
        {
            var roads=patch.Vertical?County.RoadsX:County.RoadsZ;
            if(patch.Lane<0||patch.Lane>=roads.Length||patch.Tile< -27||patch.Tile>27||
                (patch.Side!=1&&patch.Side!=-1)||(uint)patch.Slot>1||patch.Across<=0||patch.Along<=0)return false;
            float rx=patch.Vertical?patch.Across:patch.Along,rz=patch.Vertical?patch.Along:patch.Across;
            if(Math.Abs(patch.X)+rx>County.Edge-1||Math.Abs(patch.Z)+rz>County.Edge-1)return false;
            float lane=roads[patch.Lane],cross=patch.Vertical?patch.X:patch.Z,along=patch.Vertical?patch.Z:patch.X;
            float offset=Math.Abs(cross-lane);
            if(offset-patch.Across<MinOffset||offset+patch.Across>MaxOffset)return false;
            // Never render under the crossing tile, in front of the major
            // facility, on the creek/pond/trail apron, or over an actual door.
            foreach(int line in patch.Vertical?County.RoadsZ:County.RoadsX)
                if(Math.Abs(along-line)<4.6f+patch.Along)return false;
            if(patch.X+rx>=160&&patch.X-rx<=205&&patch.Z+rz>=30&&patch.Z-rz<=93)return false;
            return StreetTracePlanner.ClearFeatures(patch.X,patch.Z,rx,rz,parcels,true);
        }
        public static (float x,float z) Vertex(RegionalShoulderPatch p,int i)
        {
            if(i==0)return (p.X,p.Z);
            double angle=(i-1)*Math.PI*.25;
            float rad=.77f+.21f*StreetTracePlanner.Sample(p.Id,60+i);
            float cross=(float)Math.Cos(angle)*p.Across*rad,along=(float)Math.Sin(angle)*p.Along*rad;
            return p.Vertical?(p.X+cross,p.Z+along):(p.X+along,p.Z+cross);
        }
        static float Gap(RegionalShoulderPatch patch,float x,float z)
        {float dx=patch.X-x,dz=patch.Z-z;return dx*dx+dz*dz;}
        public static void Fill(List<RegionalShoulderPatch> result,IReadOnlyList<Parcel> parcels,float x,float z,bool economy)
        {
            result.Clear();int cap=Cap(economy);
            void Try(RegionalShoulderPatch patch)
            {
                float gap=Gap(patch,x,z);
                if(gap>=Range*Range||!Safe(patch,parcels))return;
                int i=0;
                for(;i<result.Count;i++)
                {
                    float before=Gap(result[i],x,z);
                    if(gap<before||gap==before&&patch.Id<result[i].Id)break;
                }
                if(i>=cap)return;
                if(result.Count==cap)result.RemoveAt(cap-1);
                result.Insert(i,patch);
            }
            for(int axis=0;axis<2;axis++)
            {
                bool vertical=axis==0;var roads=vertical?County.RoadsX:County.RoadsZ;
                float cross=vertical?x:z,along=vertical?z:x;
                int first=Math.Max(-27,(int)Math.Floor((along-Range-3)/9));
                int last=Math.Min(27,(int)Math.Ceiling((along+Range+3)/9));
                for(int lane=0;lane<roads.Length;lane++)
                {
                    if(Math.Abs(roads[lane]-cross)>Range+MaxOffset)continue;
                    for(int tile=first;tile<=last;tile++)for(int side=-1;side<=1;side+=2)for(int slot=0;slot<2;slot++)
                        if(TryAt(vertical,lane,tile,side,slot,out var patch))Try(patch);
                }
            }
        }
        public static float Shade(StreetSurfaceCondition condition)=>condition==StreetSurfaceCondition.RainWet?.74f:condition==StreetSurfaceCondition.Damp?.87f:1;
        public static float Gloss(StreetSurfaceCondition condition,bool gravel,bool subdued)=>condition switch{
            StreetSurfaceCondition.RainWet=>gravel?(subdued?.18f:.25f):(subdued?.14f:.20f),
            StreetSurfaceCondition.Damp=>gravel?.17f:.13f,_=>gravel?.10f:.08f};
    }
}
