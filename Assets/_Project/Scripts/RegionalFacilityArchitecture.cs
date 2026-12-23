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
        public readonly bool Detail,Indoor,GroundPaint;
        public FacilityArchitecturePart(string name,FacilityPartShape shape,float x,float y,float z,float w,float h,float d,int tone,
            bool detail=false,float endX=0,float endY=0,float endZ=0,bool indoor=false,bool groundPaint=false)
        {
            Name=name;Shape=shape;X=x;Y=y;Z=z;W=w;H=h;D=d;Tone=tone;Detail=detail;Indoor=indoor;GroundPaint=groundPaint;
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
        public const int RidgeWaterTower=91,MarketWarehouse=96,EastSchoolAnnex=97,AshPlayground=104,SouthTerraceShops=105;
        public const float FlatRoofHeight=2.84f;
        public static bool Supports(Parcel p)=>p!=null&&p.below==null&&p.above==null&&
            p.id is RidgeWaterTower or MarketWarehouse or EastSchoolAnnex or AshPlayground or SouthTerraceShops;
        public static bool FlatRoof(Parcel p)=>Supports(p)&&p.id is not (AshPlayground or SouthTerraceShops);
        public static bool Playground(Parcel p)=>Supports(p)&&p.id==AshPlayground;
        public static bool TerraceShop(Parcel p)=>Supports(p)&&p.id==SouthTerraceShops;
        public static bool SchoolExterior(Parcel p)=>Supports(p)&&p.id==EastSchoolAnnex;
        public static bool ServiceFloor(Parcel p,ResidenceFloorPatch patch)=>
            Supports(p)&&patch.front<=p.Divider+.01f;
        // Parcel 96 front room is the old wholesale receiving hall. Use real
        // existing interactive fixtures, never duplicate stock or alter save IDs.
        public static bool WarehouseFront(Fitting f)=>f?.house!=null&&f.house.id==MarketWarehouse&&Supports(f.house)&&f.z<f.house.Divider;
        public static bool WarehouseRack(Fitting f)=>WarehouseFront(f)&&f.kind==Fixture.Bookcase;
        public static string WarehouseModel(Fitting f)=>!WarehouseFront(f)?null:f.kind switch{
            Fixture.Table=>"WarehousePackingTable",Fixture.Bookcase=>"WarehouseReceivingRack",Fixture.Sofa=>"WarehouseStaffBench",_=>null};
        public static string WarehouseTitle(Fitting f)=>!WarehouseFront(f)?null:f.kind switch{
            Fixture.Table=>"Packing table",Fixture.Bookcase=>"Receiving stock rack",Fixture.Sofa=>"Staff break bench",
            Fixture.TV=>"Dispatch monitor",Fixture.Drawer=>"Dispatch records drawer",Fixture.Cupboard=>"Packing supplies cabinet",_=>null};
        public static string Sign(Parcel p)=>p.id==RidgeWaterTower?"RIDGE / WATER SERVICE":p.id==EastSchoolAnnex?"EAST SCHOOL / ANNEX":p.id==AshPlayground?"ASH / PLAYGROUND CLUB":p.id==SouthTerraceShops?"SOUTH TERRACE / LOCAL STORES":"MARKET / STORAGE DEPOT";
        public static float SignWidth(Parcel p)=>p.id==RidgeWaterTower?3.52f:4.30f;

        public static List<FacilityArchitecturePart> Parts(Parcel p)
        {
            var parts=new List<FacilityArchitecturePart>();
            if(!Supports(p))return parts;
            void Box(string name,float x,float y,float z,float w,float h,float d,int color,bool detail=false,bool indoor=false)
                =>parts.Add(new FacilityArchitecturePart(name,FacilityPartShape.Box,x,y,z,w,h,d,color,detail,indoor:indoor));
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
            else if(p.id==MarketWarehouse)
            {
                // Old small wholesale depot, with caretaker quarters in the
                // original rear rooms. Real existing door is the loading
                // personnel entry; do not draw false operable cargo shutters.
                const int cladding=0x716c62,edge=0x555953,oxidized=0x937759;
                float panelWidth=Math.Min(3.52f,p.w-1.88f),panelCenter=1.30f+panelWidth*.5f;
                foreach(int side in new[]{-1,1})
                {
                    Box("Corrugated metal facade panel",side*panelCenter,1.37f,front-.067f,panelWidth,2.05f,.065f,cladding);
                    Box("Cladding kick flashing",side*panelCenter,.33f,front-.106f,panelWidth,.10f,.032f,edge);
                    Box("Cladding head flashing",side*panelCenter,2.42f,front-.107f,panelWidth,.10f,.032f,edge);
                    for(int j=0;j<11;j++)
                    {
                        float x=side*panelCenter+(j/10f-.5f)*(panelWidth-.18f);
                        Box("Oxidized cladding rib",x,1.37f,front-.112f,.044f,1.92f,.025f,j%3==0?oxidized:edge,true);
                    }
                    Box("Existing personnel door steel jamb",side*1.13f,1.15f,front-.095f,.10f,2.30f,.08f,edge);
                    Beam("Cantilever awning bracket",side*1.79f,2.39f,front-.09f,side*1.79f,2.70f,front-.67f,.067f,steel,true);
                }
                Box("Personnel entry canopy",0,2.77f,front-.36f,4.08f,.13f,.72f,steel);
                Box("Canopy front trim",0,2.73f,front-.76f,4.12f,.14f,.066f,edge);
                for(int side=-1;side<=1;side+=2)
                {
                    Box("Warehouse roof perimeter flashing",0,2.91f,side*(p.d-.055f),p.w*2-.025f,.15f,.11f,edge);
                    Box("Warehouse roof side flashing",side*(p.w-.055f),2.91f,0,.11f,.15f,p.d*2-.025f,edge);
                }
                for(int i=0;i<2;i++)
                {
                    float x=-1.26f+i*2.52f;
                    Box("Roof passive vent plinth",x,3.04f,.72f,1.04f,.29f,.89f,cladding);
                    Box("Roof vent cap",x,3.25f,.72f,1.16f,.12f,1.02f,edge);
                    for(int j=0;j<5;j++)Box("Vent grille",x-.37f+j*.185f,3.07f,.25f,.07f,.14f,.025f,trim,true);
                }
            }
            else if(p.id==EastSchoolAnnex)
            {
                // A scale-appropriate village school annex, retaining real
                // classroom/caretaker-room fixtures and the original door.
                // Use the actual school's masonry wall asset in CountyView.
                const int brick=0x8b7a67,blue=0x516a73,cream=0xb9b5a1,board=0x32473f;
                foreach(int side in new[]{-1,1})
                {
                    Box("Annex painted lower facade band",side*3.21f,.55f,front-.072f,3.80f,.16f,.051f,blue);
                    Box("Annex masonry entrance pilaster",side*1.14f,1.10f,front-.082f,.12f,2.20f,.09f,cream);
                    Box("Annex overhead canopy support",side*1.68f,2.52f,front-.18f,.11f,.24f,.30f,steel);
                    Beam("Annex cantilever brace",side*1.68f,2.40f,front-.08f,side*1.68f,2.68f,front-.66f,.055f,steel,true);
                    Box("Annex roof front parapet",side*p.w*.5f,2.91f,front+.07f,p.w-.04f,.16f,.14f,brick);
                    Box("Annex roof-side coping",side*(p.w-.07f),2.91f,0,.14f,.16f,p.d*2-.04f,brick);
                }
                Box("School blue canopy",0,2.77f,front-.34f,3.86f,.14f,.68f,blue);
                Box("School canopy weathered lip",0,2.71f,front-.70f,3.91f,.14f,.054f,cream);
                // Board belongs on the ACTUAL classroom front divider, not
                // across a door or on an invented room. Wall mounted, no loot.
                Block? mount=null;
                foreach(var wall in p.walls)
                    if(wall.w>wall.d&&Math.Abs(wall.z-p.Divider)<.08f&&wall.x<p.x&&
                       (!mount.HasValue||wall.w>mount.Value.w))mount=wall;
                if(mount.HasValue)
                {
                    var wall=mount.Value;float x=wall.x-p.x,z=wall.z-p.z-wall.d*.5f-.05f;
                    float w=Math.Min(2.72f,wall.w-.38f);
                    Box("Classroom chalk board backing",x,1.57f,z,w,1.08f,.063f,cream,true,true);
                    Box("Classroom worn chalk board",x,1.57f,z-.042f,w-.14f,.94f,.025f,board,true,true);
                    Box("Classroom chalk tray",x,1.035f,z-.105f,w*.86f,.059f,.15f,brick,true,true);
                    for(int i=0;i<5;i++)
                    {
                        float line=w*.50f-i*.12f;
                        Box("Faded chalk marks",x-w*.22f+line*.5f,1.83f-i*.108f,z-.06f,line,.013f,.008f,cream,true,true);
                    }
                }
            }
            else if(p.id==AshPlayground)
            {
                // A former public play-yard clubhouse with original family/
                // caretaker layout. Do not add fake swings that characters
                // could traverse, nor move saved enemies or path geometry.
                // A real flat paint-only game court uses the rear lawn clear
                // of the existing middle window/door and vehicular roads.
                const int ochre=0xab956e,red=0x866457,blue=0x617f82,cream=0xb1ae8d;
                foreach(int side in new[]{-1,1})
                {
                    for(int i=0;i<4;i++)
                    {
                        int tone=i%3==0?ochre:i%3==1?red:blue;
                        Box("Faded clubhouse mural segment",side*(1.74f+i*.75f),.77f+((i+side+3)%3)*.21f,front-.071f,.53f,.54f,.035f,tone,i%2==1);
                    }
                }
                // Chalk fragments on an existing rear lawn, no raised asphalt
                // or collision. Each mark is projected onto actual terrain.
                void Paint(string title,float x,float z,float w,float d,int color,bool detail=false)
                    =>parts.Add(new FacilityArchitecturePart(title,FacilityPartShape.Box,x,.008f,z,w,.008f,d,color,detail,groundPaint:true));
                float center=-3.24f,first=p.d+1.80f,cell=.67f,thick=.036f;
                void Square(float x,float z,int row)
                {
                    int c=row%2==0?cream:ochre;
                    Paint("Faded hopscotch side",x-cell*.5f,z,thick,cell*.78f,c);
                    Paint("Faded hopscotch side",x+cell*.5f,z+.025f,thick,cell*.79f,c,true);
                    Paint("Faded hopscotch cross line",x,z-cell*.5f,cell*.77f,thick,c);
                    Paint("Faded hopscotch cross line",x+.023f,z+cell*.5f,cell*.78f,thick,c,true);
                }
                Square(center,first,0);Square(center,first+cell,1);
                Square(center-cell*.5f,first+2*cell,2);Square(center+cell*.5f,first+2*cell,2);
                Square(center,first+3*cell,3);
                Square(center-cell*.5f,first+4*cell,4);Square(center+cell*.5f,first+4*cell,4);
                Paint("Faded starting mark",center,first-.52f,.42f,.041f,red);
            }
            else
            {
                // Small local terrace stores, not a new urban shopping mall.
                // Existing pitched caretaker shell and single true door stay.
                // Opaque closed display panels are mounted on actual masonry;
                // no fake door/window passage or new stock is implied.
                const int burgundy=0x79574e,ivory=0xb2aa92,green=0x53685f,wood=0x746856;
                foreach(int side in new[]{-1,1})
                {
                    float x=side*3.12f;
                    Box("Old closed display panel",x,1.36f,front-.067f,2.93f,1.77f,.061f,green);
                    Box("Display lower timber rail",x,.43f,front-.112f,3.01f,.12f,.046f,wood);
                    Box("Display upper timber rail",x,2.29f,front-.112f,3.01f,.13f,.046f,wood);
                    for(int j=0;j<7;j++)
                        Box("Weathered display shutter slat",x, .66f+j*.214f,front-.113f,2.73f,.049f,.032f,j%2==0?wood:ivory,true);
                    Box("True door painted side jamb",side*1.14f,1.12f,front-.093f,.11f,2.24f,.08f,wood);
                    Beam("Terrace awning bracket",side*1.72f,2.40f,front-.09f,side*1.72f,2.62f,front-.60f,.055f,steel,true);
                }
                // Striped high awning on real public entrance only.
                for(int i=0;i<9;i++)
                {
                    float x=(i-4)*.44f;
                    Box("Weathered local-store awning strip",x,2.70f,front-.34f,.45f,.10f,.68f,i%2==0?burgundy:ivory);
                }
                Box("Awning valance",0,2.63f,front-.71f,4.03f,.14f,.059f,burgundy);
                // Inert faded price board on the actual inner divider wall:
                // original cupboard/case/table interactions remain unchanged.
                Block? mount=null;
                foreach(var wall in p.walls)
                    if(wall.w>wall.d&&Math.Abs(wall.z-p.Divider)<.08f&&wall.x<p.x&&
                       (!mount.HasValue||wall.w>mount.Value.w))mount=wall;
                if(mount.HasValue)
                {
                    var wall=mount.Value;float x=wall.x-p.x,z=wall.z-p.z-wall.d*.5f-.045f;
                    float w=Math.Min(1.95f,wall.w-.39f);
                    Box("Former store price board backing",x,1.62f,z,w,.91f,.06f,wood,true,true);
                    Box("Faded paper price board",x,1.62f,z-.039f,w-.12f,.80f,.021f,ivory,true,true);
                    for(int j=0;j<5;j++)
                        Box("Illegible price-list mark",x-.18f,1.88f-j*.12f,z-.056f,w*.61f,.018f,.006f,j%2==0?green:wood,true,true);
                }
            }
            return parts;
        }
    }
}
