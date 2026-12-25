using System;
using System.Collections.Generic;

namespace Greywood
{
    // Environmental traces, not gameplay pickups. Keep all placements deterministic
    // and validate against the same authored parcel layout used by actual movement.
    public enum LandmarkTraceKind
    {
        PoliceFiles,PoliceEvidence,MedicalChart,MedicalWrap,SchoolNotebook,SchoolLunch,MallReceipts,MallDisplay
    }
    public readonly struct LandmarkTrace
    {
        public readonly LandmarkTraceKind kind;
        public readonly int fixture,room;
        public readonly float x,z;
        public LandmarkTrace(LandmarkTraceKind kind,int fixture,int room,float x,float z)
        {this.kind=kind;this.fixture=fixture;this.room=room;this.x=x;this.z=z;}
    }
    public static class LandmarkTracePlanner
    {
        // A square envelope contains the entire low-profile mesh and its torn edges.
        // Clearance below includes this envelope; never place around a doorway or
        // stair just because it happens to be open.
        public const float Radius=.47f;
        public const int FullCap=3,EconomyCap=2;
        const float Margin=.08f;
        static readonly float[] radii={1.25f,1.58f,1.92f,2.25f,2.5f};
        const int Angles=12;
        public static bool Supports(Parcel h)=>h!=null && (h.PoliceStation || h.id==Parcel.Mercy || h.id==Parcel.WardFloor ||
            h.Campus==Parcel.School || h.Campus==Parcel.Mall);
        public static bool TryKind(Parcel h,Fitting o,out LandmarkTraceKind kind)
        {
            kind=default;
            if(o==null || !Supports(h))return false;
            if(h.PoliceStation)
            {
                if(o.kind==Fixture.Desk || o.kind==Fixture.Table){kind=LandmarkTraceKind.PoliceFiles;return true;}
                if(o.kind==Fixture.Case || o.kind==Fixture.Box || o.kind==Fixture.Bed){kind=LandmarkTraceKind.PoliceEvidence;return true;}
            }
            else if(h.id==Parcel.Mercy || h.id==Parcel.WardFloor)
            {
                if(o.kind==Fixture.Desk || o.kind==Fixture.Table){kind=LandmarkTraceKind.MedicalChart;return true;}
                if(o.kind==Fixture.Bed || o.kind==Fixture.Medicine){kind=LandmarkTraceKind.MedicalWrap;return true;}
            }
            else if(h.Campus==Parcel.School)
            {
                if(o.kind==Fixture.Desk || o.kind==Fixture.Bookcase){kind=LandmarkTraceKind.SchoolNotebook;return true;}
                if(o.kind==Fixture.Table || o.kind==Fixture.Fridge){kind=LandmarkTraceKind.SchoolLunch;return true;}
            }
            else if(h.Campus==Parcel.Mall)
            {
                if(o.kind==Fixture.Desk || o.kind==Fixture.Table){kind=LandmarkTraceKind.MallReceipts;return true;}
                if(o.kind==Fixture.Wardrobe || o.kind==Fixture.Cupboard || o.kind==Fixture.Box){kind=LandmarkTraceKind.MallDisplay;return true;}
            }
            return false;
        }
        static bool Near(float x,float z,float a,float b,float range)
        {
            float dx=x-a,dz=z-b;return dx*dx+dz*dz<range*range;
        }
        static bool Touches(float x,float z,Block b,float clearance)
            =>Math.Abs(x-b.x)<b.w*.5f+clearance && Math.Abs(z-b.z)<b.d*.5f+clearance;
        public static bool Clear(Parcel h,float x,float z,int room)
        {
            if(!Supports(h))return false;
            float guard=Radius+Margin;
            // Room mask visibility is sampled at a mesh root; prove the full mesh
            // remains in that room so unrevealed corridors cannot leak details.
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
            {
                float px=x+a*guard,pz=z+b*guard;
                if(!h.Contains(px,pz) || h.Room(px,pz)!=room)return false;
            }
            foreach(var wall in h.walls)if(Touches(x,z,wall,guard))return false;
            foreach(var f in h.items)
            {
                // Even an open passage, moved fixture or temporarily unoccupied
                // fitting retains clear space. No visual prop resembles a blocker.
                if(Touches(x,z,f.Bounds,guard))return false;
                if(f.Passage && Near(x,z,f.X,f.Z,1.55f+Radius))return false;
                if(f.kind==Fixture.Stairs)
                {
                    if(Near(x,z,f.X,f.Z,1.8f+Radius))return false;
                    var other=(h.above??h.below)?.Find(Fixture.Stairs);
                    if(other!=null)
                    {
                        // Continuous stair travel and foundation cut-out connect
                        // both landings; protect the full projected flight envelope.
                        float left=Math.Min(f.X,other.X)-.9f-guard,right=Math.Max(f.X,other.X)+.9f+guard;
                        float back=Math.Min(f.Z,other.Z)-.9f-guard,front=Math.Max(f.Z,other.Z)+.9f+guard;
                        if(x>left && x<right && z>back && z<front)return false;
                    }
                }
            }
            return true;
        }
        static int StartAngle(int parcel,int id)
        {
            unchecked
            {
                uint n=(uint)parcel*0x9e3779b9u+(uint)id*0x85ebca6bu;n^=n>>16;n*=0x7feb352du;n^=n>>15;
                return (int)(n%Angles);
            }
        }
        static bool Place(Parcel h,Fitting f,LandmarkTraceKind kind,List<LandmarkTrace> placed)
        {
            int room=h.Room(f.X,f.Z),phase=StartAngle(h.id,f.id);
            foreach(float distance in radii)
            for(int i=0;i<Angles;i++)
            {
                double angle=(i+phase)*Math.PI*2/Angles;
                float x=f.X+distance*(float)Math.Cos(angle),z=f.Z+distance*(float)Math.Sin(angle);
                if(!Clear(h,x,z,room))continue;
                bool crowded=false;
                foreach(var existing in placed)if(Near(x,z,existing.x,existing.z,1.55f)){crowded=true;break;}
                if(crowded)continue;
                placed.Add(new LandmarkTrace(kind,f.id,room,x,z));return true;
            }
            return false;
        }
        public static List<LandmarkTrace> Layout(Parcel h,bool economy=false)
        {
            int cap=economy?EconomyCap:FullCap;
            var result=new List<LandmarkTrace>(cap);
            if(!Supports(h))return result;
            // Novel rooms and types first, then up to the global cap when space
            // permits. Economy mode never creates two traces in the same room.
            var usedRooms=new bool[3];var usedKinds=new bool[8];
            for(int pass=0;pass<(economy?2:3) && result.Count<cap;pass++)
            {
                foreach(var f in h.items)
                {
                    if(result.Count>=cap)break;
                    if(f.state.removed || !TryKind(h,f,out var kind))continue;
                    int room=h.Room(f.X,f.Z);
                    if(usedRooms[room] && pass<2 || usedKinds[(int)kind] && pass==0)continue;
                    bool used=false;
                    foreach(var trace in result)if(trace.fixture==f.id){used=true;break;}
                    if(used || !Place(h,f,kind,result))continue;
                    usedRooms[room]=true;usedKinds[(int)kind]=true;
                }
            }
            return result;
        }
    }
    // Permanent retracted cubicle infrastructure attached to the authored
    // hospital bed position, not a movable/lootable curtain or a sight barrier.
    // Exact existing central medical campus parcels; not every Ward or
    // Mercy-heights residential/airport building. No new locations or fixtures.
    public static class MedicalCampusAppearance
    {
        public const int Dispensary=50,WestClinic=51,Pharmacy=52,EmergencyWard=53,MedicalStores=54,OxygenLab=269;
        public const int OperatingTable=Parcel.WardFloor*100+7,SurgicalCase=Parcel.WardFloor*100+8;
        public static bool TheatreTable(Fitting f)=>f?.house?.id==Parcel.WardFloor&&f.id==OperatingTable&&f.kind==Fixture.Table;
        public static bool TheatreCase(Fitting f)=>f?.house?.id==Parcel.WardFloor&&f.id==SurgicalCase&&f.kind==Fixture.Case;

        // Clinical finish on the same fixed west admissions supplies
        // cabinet; no change to kind, footprint, inventory or save identity.
        public static bool AdmissionsSuppliesCabinet(Fitting f)=>f?.house?.id==Parcel.Mercy&&f.id==Parcel.Mercy*100+17&&f.kind==Fixture.Cupboard;
        public static bool SecuredWardMedicine(Fitting f)=>f?.house?.id==Parcel.WardFloor&&f.id==Parcel.WardFloor*100+13&&f.kind==Fixture.Medicine;
        public static bool Clinical(int id)=>id is Parcel.Mercy or Parcel.WardFloor or Dispensary or WestClinic or Pharmacy or EmergencyWard or OxygenLab;
        public static bool PatientBay(int id)=>id is Parcel.Mercy or Parcel.WardFloor or WestClinic or EmergencyWard;
        public static bool StaffFinish(int id)=>id is Dispensary or Pharmacy or OxygenLab;
        public static bool DispensingRack(Fitting f)=>f?.house!=null&&f.house.id is Dispensary or Pharmacy&&f.kind==Fixture.Bookcase;
        public static bool LabBench(Fitting f)=>f?.house?.id==OxygenLab&&f.id==OxygenLab*100+13&&f.kind==Fixture.Drawer;
        public static bool BedsideCabinet(Fitting f)=>f?.house!=null&&Clinical(f.house.id)&&f.kind==Fixture.Drawer&&!LabBench(f);
        // The authored back-wall ground medicine fixture has yaw zero, but
        // the new cabinet leaf opens forward (+Z). Face it into the actual
        // room instead of toward its wall. The physical footprint is unchanged.
        public static float DisplayYaw(Fitting f)=>f?.house!=null&&Clinical(f.house.id)&&f.kind==Fixture.Medicine&&f.yaw==0&&f.z>f.house.Divider?180:f?.yaw??0;
        public static string ExteriorName(int id)=>id switch {
            Parcel.Mercy=>"MERCY HOSPITAL",Dispensary=>"MERCY DISPENSARY",WestClinic=>"WEST CLINIC",
            Pharmacy=>"MERCY PHARMACY",EmergencyWard=>"EMERGENCY WARD",MedicalStores=>"MEDICAL STORES",OxygenLab=>"MERCY DIAGNOSTICS",_=>null};
        public static string FrontLabel(int id)=>id switch {
            Parcel.Mercy=>"ADMISSIONS",Parcel.WardFloor=>"SURGERY",Dispensary=>"PRESCRIPTIONS",
            WestClinic=>"CHECK-IN / TRIAGE",Pharmacy=>"DISPENSING",EmergencyWard=>"EMERGENCY TRIAGE",MedicalStores=>"RECEIVING",OxygenLab=>"RECORDS / INTAKE",_=>null};
        public static string RearLabel(int id)=>id switch {
            Parcel.Mercy=>"EMERGENCY WARD",Parcel.WardFloor=>"ICU / PHARMACY",Dispensary=>"CONSULT / STOCK",
            WestClinic=>"EXAMINATION",Pharmacy=>"STOCK / STAFF REST",EmergencyWard=>"ACUTE TREATMENT",MedicalStores=>"SUPPLY STORAGE",OxygenLab=>"OXYGEN LAB / ASSAY",_=>null};
    }
    public readonly struct HospitalCubicle
    {
        public readonly int Bed,Room;
        public readonly float X,Z;
        public HospitalCubicle(int bed,int room,float x,float z){Bed=bed;Room=room;X=x;Z=z;}
    }
    public static class HospitalCubicleAppearance
    {
        public const float XExtent=.96f,ZExtent=.43f,MinY=1.11f,MaxY=2.48f;
        public static bool Supports(Parcel h)=>h!=null&&MedicalCampusAppearance.PatientBay(h.id);
        public static bool Clear(Parcel h,Fitting bed)
        {
            if(!Supports(h)||bed==null||bed.kind!=Fixture.Bed||bed.yaw!=0||bed.house!=h)return false;
            int room=h.Room(bed.x,bed.z);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
            {
                float x=bed.x+a*XExtent,z=bed.z+b*ZExtent;
                if(!h.Contains(x,z)||h.Room(x,z)!=room)return false;
            }
            bool Touch(float x,float z,float w,float d)=>Math.Abs(x-bed.x)<w*.5f+XExtent+.025f&&Math.Abs(z-bed.z)<d*.5f+ZExtent+.025f;
            foreach(var wall in h.walls)if(Touch(wall.x,wall.z,wall.w,wall.d))return false;
            foreach(var other in h.items)
            {
                if(other==bed)continue;
                var box=other.Bounds;
                if(Touch(other.x,other.z,box.w,box.d))return false;
                if(other.kind==Fixture.Stairs&&Expedition.Distance(other.x,other.z,bed.x,bed.z)<2.5f)return false;
            }
            return true;
        }
        public static List<HospitalCubicle> Layout(Parcel h,bool economy)
        {
            var result=new List<HospitalCubicle>(2);
            if(!Supports(h))return result;
            foreach(var bed in h.items)
                if(Clear(h,bed))
                {
                    result.Add(new HospitalCubicle(bed.id,h.Room(bed.x,bed.z),bed.x,bed.z));
                    if(result.Count==(economy?1:2))break;
                }
            return result;
        }
    }
    public enum PoliceWallDetailKind { BookingScale, EvidenceCatalog }
    public readonly struct PoliceWallDetail
    {
        public readonly int Wall,Room;
        public readonly PoliceWallDetailKind Kind;
        public readonly float X,Z,Width,Bottom,Height;
        public PoliceWallDetail(int wall,int room,PoliceWallDetailKind kind,float x,float z,float width,float bottom,float height)
        {Wall=wall;Room=room;Kind=kind;X=x;Z=z;Width=width;Bottom=bottom;Height=height;}
    }
    public static class PoliceInteriorAppearance
    {
        public static bool Supports(Parcel h)=>h!=null&&h.PoliceStation;
        public static bool Upper(Parcel h)=>h!=null&&h.id==Parcel.PoliceFloor;
        public static string Finish(Parcel h)=>!Supports(h)?null:Upper(h)?"PoliceDetentionFloor":"PoliceReceptionFloor";
        public static float Repeat(bool upper)=>upper?4.5f:2.25f;
        public static bool PublicReception(Fitting f)=>f?.house?.id==Parcel.Police&&f.kind==Fixture.Desk&&f.label=="Public reception";
        public static bool Clear(Parcel h,PoliceWallDetail plan)
        {
            if(!Upper(h)||plan.Wall<0||plan.Wall>=h.walls.Count)return false;
            var b=h.walls[plan.Wall];
            if(Math.Abs(b.z-(h.z+h.d))>.025f||b.w<b.d||Math.Abs(plan.Z-b.z)>.025f||
                Math.Abs(plan.X-b.x)+plan.Width*.5f+.1f>b.w*.5f||plan.Bottom<.6f||plan.Bottom+plan.Height>2.5f)return false;
            // The legacy room bucket can be shared on a narrow Police floor;
            // the actual vertical dividing wall and west/east sides are
            // still physical. Do not alter the existing Room() semantics.
            if(plan.Kind==PoliceWallDetailKind.BookingScale?plan.X+plan.Width*.5f>=h.x:plan.X-plan.Width*.5f<=h.x)return false;
            // Board is on the existing wall surface and its full width stays
            // inside the actual holding/evidence room (not over gate or stair).
            for(int s=-1;s<=1;s+=2)
                if(h.Room(plan.X+s*plan.Width*.5f,plan.Z-.23f)!=plan.Room||!h.Contains(plan.X+s*plan.Width*.5f,plan.Z-.23f))return false;
            foreach(var f in h.items)
                if((f.Passage||f.kind==Fixture.Stairs)&&Expedition.Distance(f.x,f.z,plan.X,plan.Z)<1.5f)return false;
            return true;
        }
        public static List<PoliceWallDetail> Layout(Parcel h)
        {
            var plans=new List<PoliceWallDetail>(2);if(!Upper(h))return plans;
            int wall=-1;for(int i=0;i<h.walls.Count;i++)
                if(h.walls[i].w>h.walls[i].d&&Math.Abs(h.walls[i].z-(h.z+h.d))<.025f){wall=i;break;}
            if(wall<0)return plans;
            foreach(int side in new[]{-1,1})
            {
                float x=h.x+side*h.w*.55f,z=h.z+h.d;
                var plan=side<0?new PoliceWallDetail(wall,h.Room(x,z-.23f),PoliceWallDetailKind.BookingScale,x,z,.82f,.78f,1.45f):
                    new PoliceWallDetail(wall,h.Room(x,z-.23f),PoliceWallDetailKind.EvidenceCatalog,x,z,1.32f,1.25f,.92f);
                if(Clear(h,plan))plans.Add(plan);
            }
            return plans;
        }
    }
    public static class BlackridgeServiceAppearance
    {
        public const float HalfWidth=.31f, Projection=.115f, MinY=.30f, MaxY=1.63f;
        public static bool Supports(Parcel h)=>h!=null&&h.id==Parcel.Prison+400&&h.below?.id==Parcel.Prison;
        public static int RearWall(Parcel h)
        {
            if(!Supports(h))return -1;
            for(int i=0;i<h.walls.Count;i++)
            {
                var b=h.walls[i];
                if(b.w>b.d&&Math.Abs(b.z-(h.z+h.d))<.025f)return i;
            }
            return -1;
        }
        public static bool Clear(Parcel h,Fitting fixture,int wall)
        {
            if(fixture==null||fixture.kind!=Fixture.Toilet||fixture.house!=h||wall<0||RearWall(h)!=wall)return false;
            var b=h.walls[wall];
            if(Math.Abs(fixture.x-b.x)+HalfWidth+.12f>=b.w*.5f||Math.Abs(fixture.z-b.z)>.96f||
               b.z-fixture.z<.62f)return false;
            float z=b.z-.24f;int room=h.Room(fixture.x,fixture.z);
            for(int a=-1;a<=1;a+=2)
                if(!h.Contains(fixture.x+a*HalfWidth,z)||h.Room(fixture.x+a*HalfWidth,z)!=room)return false;
            foreach(var f in h.items)
            {
                var box=f.Bounds;
                if(Math.Abs(f.x-fixture.x)<box.w*.5f+HalfWidth+.02f&&
                    Math.Abs(f.z-z)<box.d*.5f+.15f)return false;
                if((f.Passage||f.kind==Fixture.Stairs)&&Expedition.Distance(f.x,f.z,fixture.x,z)<1.5f)return false;
            }
            return true;
        }
    }
    public enum PublicLightStyle { None, School, Shop, Utility, Theatre }
    public readonly struct PublicLightMount
    {
        public readonly PublicLightStyle style;
        public readonly int wall,room,seed;
        public readonly float x,z,yaw;
        public PublicLightMount(PublicLightStyle style,int wall,int room,int seed,float x,float z,float yaw)
        {this.style=style;this.wall=wall;this.room=room;this.seed=seed;this.x=x;this.z=z;this.yaw=yaw;}
    }
    public static class PublicLightingPlan
    {
        public static PublicLightStyle Style(Parcel h)
        {
            if(h==null)return PublicLightStyle.None;
            if(SchoolAppearance.Supports(h)||h.PoliceStation)return PublicLightStyle.School;
            if(MallAppearance.Supports(h)||h.id==Parcel.AirportTerminal)return PublicLightStyle.Shop;
            if(FireStationAppearance.Supports(h)||h.MilitarySite||BlackridgeAppearance.Supports(h))return PublicLightStyle.Utility;
            if(CinemaAppearance.Supports(h))return PublicLightStyle.Theatre;
            return PublicLightStyle.None;
        }
        public static string Model(PublicLightStyle style)=>style switch
        {
            PublicLightStyle.School=>"PublicSchoolStrip",PublicLightStyle.Shop=>"PublicShopPanel",
            PublicLightStyle.Utility=>"PublicUtilityLamp",PublicLightStyle.Theatre=>"PublicTheatreSconce",_=>null
        };
        public static List<PublicLightMount> Layout(Parcel h)
        {
            var result=new List<PublicLightMount>(3);var style=Style(h);
            if(style==PublicLightStyle.None)return result;
            void Mount(int side,float along,int room)
            {
                for(int index=0;index<h.walls.Count;index++)
                {
                    var b=h.walls[index];
                    if(Math.Abs(b.x-h.x-side*h.w)>.05f || b.d<=b.w ||
                        Math.Abs(along-b.z)+.57f>b.d*.5f)continue;
                    float x=b.x-side*Math.Max(.20f,b.w*.5f+.07f);
                    if(!h.Contains(x,along)||h.Room(x,along)!=room)continue;
                    result.Add(new PublicLightMount(style,index,room,h.id*4+result.Count,x,along,side<0?90:-90));return;
                }
            }
            if(!h.Split)
            {
                Mount(-1,h.z-h.d*.43f,0);Mount(1,h.z+h.d*.43f,0);
            }
            else
            {
                float front=(h.z-h.d+h.Divider)*.5f,rear=(h.z+h.d+h.Divider)*.5f;
                Mount(-1,front,0);Mount(-1,rear,1);
                if(h.w>5||h.Suite)Mount(1,rear,2);
            }
            return result;
        }
    }
    public static class PublicLightingChecks
    {
        public static int Run()
        {
            int count=0;
            foreach(var ground in County.Generate())
            for(var h=ground;h!=null;h=h.above)
            {
                var style=PublicLightingPlan.Style(h);var mounts=PublicLightingPlan.Layout(h);
                if(style==PublicLightStyle.None)
                {
                    if(mounts.Count!=0)throw new Exception("Unexpected public lighting "+h.id);
                    continue;
                }
                if(mounts.Count<2||mounts.Count>3)throw new Exception("Incomplete public lighting "+h.id);
                foreach(var m in mounts)
                {
                    var wall=h.walls[m.wall];
                    if(!h.Contains(m.x,m.z)||h.Room(m.x,m.z)!=m.room||
                        Math.Abs(m.z-wall.z)+.57f>wall.d*.5f||Math.Abs(m.x-wall.x)<wall.w*.5f||
                        m.style!=style||PublicLightingPlan.Model(m.style)==null)
                        throw new Exception("Invalid wall mounted fitting "+h.id);
                    count++;
                }
            }
            return count;
        }
    }
}
