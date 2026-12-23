using System;
using System.Collections.Generic;

namespace Greywood
{
    public enum FacilityPartShape { Box, Cylinder, Beam }
    public readonly struct FacilityArchitecturePart
    {
        public readonly string Name;
        public readonly FacilityPartShape Shape;
        public readonly float X,Y,Z,W,H,D,EndX,EndY,EndZ;
        public readonly int Tone;
        public readonly bool Detail;
        public FacilityArchitecturePart(string name,FacilityPartShape shape,float x,float y,float z,float w,float h,float d,int tone,
            bool detail=false,float endX=0,float endY=0,float endZ=0)
        {
            Name=name;Shape=shape;X=x;Y=y;Z=z;W=w;H=h;D=d;Tone=tone;Detail=detail;
            EndX=endX;EndY=endY;EndZ=endZ;
        }
        public float MinX=>Shape==FacilityPartShape.Beam?Math.Min(X,EndX)-W*.5f:X-W*.5f;
        public float MaxX=>Shape==FacilityPartShape.Beam?Math.Max(X,EndX)+W*.5f:X+W*.5f;
        public float MinZ=>Shape==FacilityPartShape.Beam?Math.Min(Z,EndZ)-W*.5f:Z-D*.5f;
        public float MaxZ=>Shape==FacilityPartShape.Beam?Math.Max(Z,EndZ)+W*.5f:Z+D*.5f;
        public float MinY=>Shape==FacilityPartShape.Beam?Math.Min(Y,EndY)-W*.5f:Y-H*.5f;
        public float MaxY=>Shape==FacilityPartShape.Beam?Math.Max(Y,EndY)+W*.5f:Y+H*.5f;
    }

    // Early architecture conversions preserve the real legacy floor layouts,
    // collision, IDs, fixtures, actions and stock. A fixed visual-only service
    // structure never creates a new climb, tank resource, door or loot cache.
    public static class RegionalFacilityArchitecture
    {
        public const int RidgeWaterTower=91,MarketWarehouse=96;
        public const float FlatRoofHeight=2.84f;
        public static bool Supports(Parcel p)=>p!=null&&p.below==null&&p.above==null&&
            p.id==RidgeWaterTower;
        public static bool ServiceFloor(Parcel p,ResidenceFloorPatch patch)=>
            Supports(p)&&patch.front<=p.Divider+.01f;
        public static string Sign(Parcel p)=>"RIDGE / WATER SERVICE";
        public static float SignWidth(Parcel p)=>3.52f;

        public static List<FacilityArchitecturePart> Parts(Parcel p)
        {
            var parts=new List<FacilityArchitecturePart>();
            if(!Supports(p))return parts;
            void Box(string name,float x,float y,float z,float w,float h,float d,int color,bool detail=false)
                =>parts.Add(new FacilityArchitecturePart(name,FacilityPartShape.Box,x,y,z,w,h,d,color,detail));
            void Cylinder(string name,float x,float y,float z,float diameter,float height,int color,bool detail=false)
                =>parts.Add(new FacilityArchitecturePart(name,FacilityPartShape.Cylinder,x,y,z,diameter,height,diameter,color,detail));
            void Beam(string name,float x,float y,float z,float u,float v,float t,float thickness,int color,bool detail=false)
                =>parts.Add(new FacilityArchitecturePart(name,FacilityPartShape.Beam,x,y,z,thickness,0,0,color,detail,u,v,t));
            const int steel=0x555f59,rust=0x785c47,trim=0x343b38,tank=0x718584,light=0xa4a7a0;
            float width=SignWidth(p),front=-p.d;
            // Above the existing 2m passage opening, shallow wall-mounted sign.
            Box("Purpose-specific sign plate",0,2.59f,front-.095f,width,.38f,.06f,trim);
            Box("Weathered sign lip",0,2.375f,front-.13f,width-.06f,.027f,.026f,rust,true);
            if(p.id==RidgeWaterTower)
            {
                // Small municipal service cabin below a raised steel cistern.
                // Feet/legs sit on the flat roof inside the actual parcel;
                // tank, braces and fixed maintenance ladder never occupy the
                // ground-floor doorway, paths, or an invented new storeroom.
                float foot=1.53f,platform=4.96f;
                for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)
                {
                    Box("Steel bearing pad",x*foot,2.91f,z*foot,.43f,.14f,.43f,trim);
                    Box("Cistern steel column",x*foot,(2.98f+platform)*.5f,z*foot,.17f,platform-2.98f,.17f,steel);
                    Box("Column cap",x*foot,platform-.1f,z*foot,.31f,.13f,.31f,rust,true);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    Beam("Side cross bracing",side*foot,3.24f,-foot,side*foot,4.71f,foot,.073f,steel);
                    Beam("Side reverse bracing",side*foot,4.71f,-foot,side*foot,3.24f,foot,.055f,rust,true);
                    Beam("End cross bracing",-foot,3.24f,side*foot,foot,4.71f,side*foot,.073f,steel);
                    Beam("End reverse bracing",-foot,4.71f,side*foot,foot,3.24f,side*foot,.055f,rust,true);
                    Box("Platform longitudinal saddle",side*foot,4.92f,0,.22f,.21f,3.57f,trim);
                }
                Box("Cistern service platform",0,5.06f,0,4.06f,.18f,4.06f,steel);
                Cylinder("Raised municipal storage tank",0,6.13f,0,3.58f,1.97f,tank);
                Cylinder("Lower tank flange",0,5.18f,0,3.66f,.16f,trim);
                Cylinder("Upper tank flange",0,7.08f,0,3.66f,.13f,rust);
                Cylinder("Tank roof cap",0,7.21f,0,3.78f,.16f,trim);
                Cylinder("Roof access hatch",.28f,7.37f,-.38f,.72f,.15f,light,true);
                for(int i=0;i<10;i++)
                {
                    double angle=i*Math.PI/5;
                    float x=1.78f*(float)Math.Cos(angle),z=1.78f*(float)Math.Sin(angle);
                    Box("Tank seam/weather strip",x,6.09f,z,.035f,1.73f,.035f,rust,true);
                }
                // Fixed above-roof maintenance ladder, not a new climb action.
                for(int side=-1;side<=1;side+=2)Box("Roof-only ladder rail",side*.24f,4.01f,1.91f,.046f,2.22f,.046f,trim,true);
                for(int i=0;i<8;i++)Box("Roof-only ladder tread",0,3.02f+i*.28f,1.91f,.48f,.041f,.047f,light,true);
                // Recessed pipe stays against rear wall, clear of centred window.
                float pipeX=p.w-.69f;
                Cylinder("Inert rear downpipe",pipeX,1.54f,p.d+.058f,.10f,2.79f,rust);
                for(int i=0;i<3;i++)Box("Pipe wall clamp",pipeX,.57f+i*.89f,p.d+.058f,.17f,.055f,.10f,trim,true);
            }
            return parts;
        }
    }
}
