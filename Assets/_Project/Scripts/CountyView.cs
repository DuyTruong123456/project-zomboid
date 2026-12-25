using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Greywood
{
    public sealed partial class GameBootstrapper
    {
        sealed class Chunk
        {
            public Parcel parcel;
            public Transform roof;
            public List<RoofMaterialBinding> roofFinish;
            public ResidentialDrainRig roofDrain;
            public Transform storefrontLip;
            public Renderer stageScreen;
            public readonly List<(Renderer renderer,int index)> cinemaMarquee=new();
            public bool? cinemaMarqueeOn;
            public readonly List<(Renderer renderer,int index,bool light)> mallDisplays=new();
            public bool? mallDisplayPower;
            public TextMesh airportBoardText;public Renderer airportBoardScreen;public int airportBoardSlot;public bool? airportBoardPower;
            public Light rainLamp,watchLamp,railLamp;
            public Transform railLens;
            public Transform[] tradeStock;
            public Transform[][] appleFruits;
            public HenPenRig henPen;
            public Transform chime;
            public readonly List<Transform> facade=new(),indoor=new(),steps=new(),trim=new();
            public readonly List<(Transform mask,int room)> covers=new();
            public List<Transform> models=new();
            public List<Transform> walls=new();
            public List<Prop> props=new();
            public readonly List<(Renderer renderer,int index)> clinicalDisplays=new();
            public bool? clinicalPower;
            public MercyEntryRig mercyEntry;
            public readonly List<ClinicalLampRig> clinicalLamps=new();
            public bool detailed;
            public bool? mercyExteriorMaskStyle;
            public Transform tiles,details,grounds,deck,stairDetails,residenceInterior,regionalArchitecture,regionalIndoor,regionalGround;
            public readonly List<Mesh> residenceFloorMeshes=new();
            public Mesh tileOpening,regionalCylinder;
            public DecayDecor decay;
            public List<ResidentialFloorRig> residentialFloor;
            public FacadeSignRig facadeSign;
            public RecoveryMarkerRig recoveryMarker;
            public Transform militarySign;
            public List<Renderer> militaryPainted;
        }
        sealed class RoofMaterialBinding
        {
            public Renderer renderer;
            public Material[] original;
        }
        // Reuse the actual imported pitched roof and its two authored
        // surface slots. Only the material pointers change; not a single
        // added mesh, fixture, collider, reveal or walkable surface.
        void DressResidentialRoof(Chunk c)
        {
            int key=ResidentialRoofAppearance.Key(c.parcel);
            if(key<0||!c.roof)return;
            foreach(var renderer in c.roof.GetComponentsInChildren<MeshRenderer>(true))
            {
                var original=renderer.sharedMaterials;
                Material[] chosen=null;
                for(int i=0;i<original.Length;i++)
                {
                    var m=original[i];if(!m||m.name is not ("Trim" or "rusty_painted_metal"))continue;
                    chosen??=(Material[])original.Clone();
                    chosen[i]=art.ResidentialRoofFinish(key,m.name=="rusty_painted_metal");
                }
                if(chosen==null)continue;
                c.roofFinish??=new List<RoofMaterialBinding>();
                c.roofFinish.Add(new RoofMaterialBinding{renderer=renderer,original=original});
                renderer.sharedMaterials=chosen;
            }
        }
        static void ReleaseResidentialRoof(Chunk c)
        {
            if(c.roofFinish==null)return;
            foreach(var binding in c.roofFinish)if(binding.renderer)binding.renderer.sharedMaterials=binding.original;
            c.roofFinish=null;
        }
        sealed class Prop
        {
            public Fitting o;
            public Transform trunkLid;
            public Transform model,moving,board,content,gate,alarmLens;
            public float progress;
            // Per borrowed Prop (not the pooled Transform): hidden fixtures
            // have already relinquished their visual and light presentation.
            public bool presentationHidden;
            public Light bulb;
            public int shown=-1;
            public FixtureWearRig wear;
            public PassageConditionRig passageCondition;
            public InteriorLampRig interiorLamp;
            public GeneratorServiceRig generatorService;
            public BasinFlowRig basinFlow;
            public Transform bathWater,washerCloth,clockHour,clockMinute;
            public int clockMinuteShown=-1;
            public Transform fortDressing,schoolDressing,alderPaper,cotPadding,residentialDressing;
            public Renderer cinemaLens;
            public int cinemaLensIndex;
            public bool? cinemaLensPower;
            public Renderer airportScreen;public int airportScreenIndex;public bool? airportScreenPower;
            public Renderer wardStatus;public int wardStatusIndex,wardStatusState=-1;
            public Transform wardLabelLeft,wardLabelRight;
        }
        readonly Dictionary<int,Chunk> chunks=new();
        readonly Dictionary<string,Stack<Transform>> pool=new();
        readonly Dictionary<int,Transform> pickups=new();
        readonly List<int> unload=new();
        readonly List<Fitting> choices=new();
        Fitting focus;
        int choice,placeSlot=-1;
        bool context;
        ItemCatalog catalog;
        Light highlight;
        int seenRevision=-1;
        Vector3 streamingCenter=new(900,0,900);
        Transform Rent(string name,Vector3 pos,float yaw=0,float size=1,int variant=0)
        {
            string key=name+"."+variant;
            Transform t;
            if(pool.TryGetValue(key,out var stack) && stack.Count>0)
            {
                t=stack.Pop();t.gameObject.SetActive(true);t.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
            }
            else
            {
                t=name=="CountyTrunk"?BuildCountyTrunk(variant):art.Place(name,pos,yaw,1,variant);
                t.name=key;
                if(name=="CountyTrunk")t.SetPositionAndRotation(pos,Quaternion.Euler(0,yaw,0));
                if(name is "Couch" or "Chest" && variant>=100 && variant<106)DressSeatOrChest(t,name,variant-100);
            }
            t.localScale=Vector3.one*size;
            return t;
        }
        void Return(Transform t)
        {
            if(!t)return;
            if(!pool.TryGetValue(t.name,out var stack)) pool[t.name]=stack=new();
            if(stack.Count>24) Destroy(t.gameObject);
            else {t.gameObject.SetActive(false);stack.Push(t);}
        }
        void ReleaseChunk(Chunk c)
        {
            ReleaseMercyEntry(c);ReleaseRecoveryMarker(c);ReleaseDecay(c);ReleaseMilitaryCompound(c);ReleaseResidentialDrainage(c);ReleaseResidentialRoof(c);ReleaseResidentialIdentity(c);
            foreach(var cover in c.covers)foreach(var r in cover.mask.GetComponentsInChildren<Renderer>())r.SetPropertyBlock(null);
            foreach(var binding in c.clinicalDisplays)if(binding.renderer)binding.renderer.SetPropertyBlock(null,binding.index);
            foreach(var binding in c.cinemaMarquee)if(binding.renderer)binding.renderer.SetPropertyBlock(null,binding.index);
            foreach(var binding in c.mallDisplays)if(binding.renderer)binding.renderer.SetPropertyBlock(null,binding.index);
            if(c.airportBoardScreen)c.airportBoardScreen.SetPropertyBlock(null,c.airportBoardSlot);
            foreach(var lamp in c.clinicalLamps)
            {
                if(lamp.renderer)lamp.renderer.SetPropertyBlock(null,lamp.index);
                if(lamp.light)Destroy(lamp.light.gameObject);
            }
            if(c.grounds)Destroy(c.grounds.gameObject);
            if(c.stairDetails)Destroy(c.stairDetails.gameObject);
            if(c.regionalArchitecture)Destroy(c.regionalArchitecture.gameObject);
            if(c.regionalIndoor)Destroy(c.regionalIndoor.gameObject);
            if(c.regionalGround)Destroy(c.regionalGround.gameObject);
            if(c.regionalCylinder)Destroy(c.regionalCylinder);
            if(c.tileOpening)Destroy(c.tileOpening);
            if(c.details)Destroy(c.details.gameObject);else if(c.tiles)Destroy(c.tiles.gameObject);
            foreach(var t in c.models) Return(t);
            foreach(var p in c.props)
            {
                ReleaseFortInterior(p);FortInteriorDressing.Dispose(p.residentialDressing);p.residentialDressing=null;ReleaseInteriorLamp(p);ReleasePassageCondition(p);ReleaseFixtureWear(p);ReleaseGeneratorService(p.generatorService);p.generatorService=null;ReleaseBasinFlow(p);ReleaseBathWater(p);
                if(p.washerCloth){p.washerCloth.SetParent(null,true);Return(p.washerCloth);p.washerCloth=null;}
                if(p.clockHour){p.clockHour.SetParent(null,true);Return(p.clockHour);p.clockHour=null;}
                if(p.clockMinute){p.clockMinute.SetParent(null,true);Return(p.clockMinute);p.clockMinute=null;}
                if(p.cinemaLens)p.cinemaLens.SetPropertyBlock(null,p.cinemaLensIndex);
                if(p.airportScreen)p.airportScreen.SetPropertyBlock(null,p.airportScreenIndex);
                if(p.wardStatus)p.wardStatus.SetPropertyBlock(null,p.wardStatusIndex);
                if(p.wardLabelLeft)Destroy(p.wardLabelLeft.gameObject);
                if(p.wardLabelRight)Destroy(p.wardLabelRight.gameObject);
                if(p.alderPaper)Destroy(p.alderPaper.gameObject);if(p.gate)Destroy(p.gate.gameObject);if(p.alarmLens)Destroy(p.alarmLens.gameObject);Return(p.model);Return(p.moving);Return(p.board);Return(p.content);
                if(p.bulb) Destroy(p.bulb.gameObject);
            }
        }
        void ClearCounty()
        {
            FreeBlazeAftermath();FreeStreetTraces();ClearVergeGrowth();FreeRegionalRoadShoulders();ReleaseMilitaryPerimeter();lastRoadCenter=new Vector2(999,999);
            foreach(var c in chunks.Values) ReleaseChunk(c);
            foreach(var t in pickups.Values) Return(t);
            chunks.Clear();pickups.Clear();context=false;focus=null;choice=0;seenRevision=-1;
        }
        Chunk LoadChunk(Parcel h,bool detailed)
        {
            var c=new Chunk{parcel=h,detailed=detailed};
            if(h==game.shelter || h.id==88)
            {
                foreach(var o in h.items)c.props.Add(MakeProp(o));
                DressFixtureWear(c);DressPassageCondition(c);return c;
            }
            int v=h.zone+2+h.id%3;bool medical=MedicalCampusAppearance.Clinical(h.id),police=h.PoliceStation,firehouse=FireStationAppearance.Supports(h),cinema=CinemaAppearance.Supports(h),aircraft=h.id==Parcel.AirportCabin,airterminal=h.id is Parcel.AirportTerminal or Parcel.AirportCargo,school=SchoolAppearance.Supports(h),mall=MallAppearance.Supports(h),blackridge=BlackridgeAppearance.Supports(h),fort=h.MilitarySite;
            float baseY=h.Elevation;
            Transform Add(string name,float x,float z,float y=.05f,float yaw=0,float size=1,int variant=0)
            {
                var t=Rent(name,new Vector3(x,y+baseY,z),yaw,size,variant);c.models.Add(t);return t;
            }
            var other=h.above??h.below;
            var hereStair=h.Find(Fixture.Stairs);
            var thereStair=other?.Find(Fixture.Stairs);
            void Slab(float left,float right,float back,float front)
            {
                if(right-left<.025f || front-back<.025f)return;
                Add("Foundation",(left+right)/2,(back+front)/2,0,0,1,v).localScale=new Vector3((right-left)/8,1,(front-back)/8);
            }
            Rect? stairwell=null;
            // The high floor needs an actual opening rather than a slab covering the flight.
            if(detailed && hereStair!=null && thereStair!=null && h.Elevation>other.Elevation)
            {
                float left=h.x-h.w,right=h.x+h.w,back=h.z-h.d,front=h.z+h.d;
                float a=Mathf.Clamp(Mathf.Min(hereStair.X,thereStair.X)-.70f,left,right);
                float b=Mathf.Clamp(Mathf.Max(hereStair.X,thereStair.X)+.70f,left,right);
                float c0=Mathf.Clamp(Mathf.Min(hereStair.Z,thereStair.Z)+.32f,back,front);
                float d0=Mathf.Clamp(Mathf.Max(hereStair.Z,thereStair.Z)-.32f,back,front);
                stairwell=Rect.MinMaxRect(a,c0,b,d0);
                Slab(left,a,back,front);Slab(b,right,back,front);
                Slab(a,b,back,c0);Slab(a,b,d0,front);
            }
            else Slab(h.x-h.w,h.x+h.w,h.z-h.d,h.z+h.d);
            if(detailed&&(medical||h.id==Parcel.Market))DressLandmark(c);
            if(detailed&&h.id==MedicalCampusAppearance.MedicalStores)DressMedicalStores(c);
            if(h.Institution && detailed)CampusDesign(c);
            if(h.PoliceStation && detailed)PoliceDesign(c);
            if(h.id==Rainbreak.Lodge && detailed)RainbreakDesign(c);
            if(h.id==DuskWatch.Cottage && detailed)DuskWatchDesign(c);
            if(h.id==RailYard.Id)RailYardDesign(c);
            if(h.id==OrchardTrade.House)OrchardDesign(c);
            if((h.id==Parcel.FireStation || h.id==Parcel.FireTower) && detailed)FireDesign(c);
            if(h.Institution && h.below==null)Exterior(c);
            if(h.id==GasStopAppearance.ParcelId)DressGasStation(c);
            if(detailed && (h.LocalExpansion || h.id is Parcel.AirportCargo or Parcel.AirportTerminal or Parcel.AirportCabin or Parcel.Zoo or Parcel.ZooAnnex))ExpansionDesign(c);
            if(stairwell.HasValue && c.tiles)CutTileOpening(c,stairwell.Value);
            DressResidentialIdentity(c,stairwell);
            bool regionalStructure=RegionalFacilityArchitecture.Supports(h),regionalSchool=RegionalFacilityArchitecture.SchoolExterior(h),regionalFlat=RegionalFacilityArchitecture.FlatRoof(h);
            bool parapet=!aircraft&&!fort&&(firehouse||regionalFlat||h.plan is Plan.Flat or Plan.Ward or Plan.Office);
            float cornice=h.above==null || h.above.Elevation<0?2.84f:5.64f;
            c.roof=aircraft?Add("AirportCabinRoof",h.x,h.z,cornice-.12f):fort?Add("FortPrefabRoof",h.x,h.z,cornice-.12f):(medical||police||firehouse||cinema||airterminal||school||mall||regionalFlat)?Add("MedicalRoof",h.x,h.z,cornice-.12f):parapet?Add("Foundation",h.x,h.z,cornice,0,1,1):Add("Roof",h.x,h.z,h.above==null?0:2.8f,0,1,v);
            if(parapet&&!regionalFlat)
            {
                foreach(int sign in new[]{-1,1})
                {
                    var ledge=Add(medical?"MedicalParapet":police?"PoliceParapet":firehouse?"FireParapet":cinema?"CinemaParapet":airterminal?"AirportTerminalParapet":school?"SchoolParapet":mall?"MallParapet":"Sill",h.x,h.z+sign*h.d,cornice,0,1,medical||police||firehouse||cinema||airterminal||school||mall?0:v);
                    ledge.localScale=new Vector3(h.w/4,1,1);c.facade.Add(ledge);
                    ledge=Add(medical?"MedicalParapet":police?"PoliceParapet":firehouse?"FireParapet":cinema?"CinemaParapet":airterminal?"AirportTerminalParapet":school?"SchoolParapet":mall?"MallParapet":"Sill",h.x+sign*h.w,h.z,cornice,90,1,medical||police||firehouse||cinema||airterminal||school||mall?0:v);
                    ledge.localScale=new Vector3(h.d/4,1,1);c.facade.Add(ledge);
                }
                if(medical||police||firehouse||cinema||airterminal||school||mall)
                {
                    c.facade.Add(Add("MedicalRoofPlant",h.x-h.w*.45f,h.z+1.2f,cornice+.075f));
                    if(h.id is Parcel.Mercy or Parcel.WardFloor)c.facade.Add(Add("MedicalRoofPlant",h.x+h.w*.41f,h.z+1.4f,cornice+.075f,90,1.10f));
                }
                else
                {
                    c.facade.Add(Add("Shipping",h.x-h.w*.52f,h.z+1.4f,cornice+.05f,0,1.35f));
                    c.facade.Add(Add("Barrel_01",h.x-h.w*.52f+1.15f,h.z+1.4f,cornice+.05f));
                }
            }
            if(medical&&h.below==null)
            {
                bool main=h.id==Parcel.Mercy;
                var canopy=Add(main?"MercyEntryCanopy":"MedicalCanopy",h.x,h.z-h.d-.75f,2.16f,main?180:0);
                c.facade.Add(canopy);
                if(main&&detailed)DressMercyEntry(c,canopy);
            }
            else if(police&&h.below==null)c.facade.Add(Add("PoliceCanopy",h.x,h.z-h.d-.54f,2.30f));
            else if(firehouse&&h.below==null)c.facade.Add(Add("FireCanopy",h.x,h.z-h.d-.32f,2.35f));
            else if(airterminal)c.facade.Add(Add("AirportTerminalCanopy",h.x,h.z-h.d-.79f,2.23f));
            else if(school&&h.below==null)c.facade.Add(Add("SchoolCanopy",h.x,h.z-h.d-.76f,2.30f));
            else if(mall&&h.below==null)c.facade.Add(Add("MallCanopy",h.x,h.z-h.d-.82f,2.30f));
            else if(h.below==null && h.plan is Plan.Diner or Plan.Shop or Plan.Ward)
            {
                var canopy=Add("Foundation",h.x,h.z-h.d-.68f,2.46f,0,1,1);
                canopy.localScale=new Vector3(.73f,.63f,.19f);c.facade.Add(canopy);
                var lip=Add("Sill",h.x,h.z-h.d-1.36f,2.18f);
                lip.localScale=new Vector3(.74f,.73f,.84f);c.facade.Add(lip);c.storefrontLip=lip;
            }
            if(h.plan==Plan.Depot)
            {
                foreach(int side in new[]{-1,1})
                    for(int i=0;i<3;i++)c.facade.Add(Add("Barrel_01",h.x+side*2.64f,h.z+.64f,3.65f+i*.79f));
            }
            if(h.above!=null && h.above.Elevation>0)
            {
                foreach(int sign in new[]{-1,1})
                {
                    var front=Add(medical?"MedicalExteriorWindow":police?"PoliceExteriorWindow":firehouse?"FireExteriorWindow":cinema?"CinemaExteriorWindow":school?"SchoolExteriorWindow":mall?"MallExteriorWindow":"Sash",h.x,h.z+sign*h.d,2.84f,(school||mall)&&sign<0?180:0,1,medical||police||firehouse||cinema||airterminal||school||mall?0:v);
                    front.localScale=new Vector3(h.w/4,1,1);c.facade.Add(front);
                    var side=Add(medical?"MedicalExteriorWindow":police?"PoliceExteriorWall":firehouse?"FireExteriorWall":cinema?"CinemaExteriorWall":school?"SchoolExteriorWindow":mall?"MallExteriorWall":h.plan==Plan.Flat?"Sash":"Wall",h.x+sign*h.w,h.z,2.84f,school||mall?sign*90:90,1,medical||police||firehouse||cinema||airterminal||school||mall?0:v);
                    side.localScale=new Vector3(h.d/4,1,1);c.facade.Add(side);
                }
            }
            if(h.Split && detailed)
            {
                void Cover(int room,float x,float z,float width,float depth)
                {
                    var tile=Add("Foundation",x,z,.086f);
                    tile.localScale=new Vector3(width/8,.5f,depth/8);
                    var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",new Color(.002f,.003f,.006f));
                    foreach(var renderer in tile.GetComponentsInChildren<Renderer>())renderer.SetPropertyBlock(block);
                    c.covers.Add((tile,room));
                }
                float rear=h.z+h.d-h.Divider;
                Cover(0,h.x,h.Divider-(2*h.d-rear)/2,h.w*2,2*h.d-rear);
                if(h.Suite || h.w>5)
                    for(int i=1;i<=2;i++)Cover(i,h.x+(i==1?-.5f:.5f)*h.w,h.Divider+rear/2,h.w,rear);
                else Cover(1,h.x,h.Divider+rear/2,h.w*2,rear);
            }
            if(hereStair!=null && thereStair!=null && detailed)
            {
                // Both cutaway floors render the very same flight in world space.
                var low=h.Elevation<other.Elevation?hereStair:thereStair;
                var high=low==hereStair?thereStair:hereStair;
                float span=Vector2.Distance(new Vector2(low.X,low.Z),new Vector2(high.X,high.Z));
                for(int i=0;i<14;i++)
                {
                    float t=i/13f;
                    float y=Mathf.Lerp(low.house.Elevation,high.house.Elevation,t)-h.Elevation;
                    var tread=Add(school?"SchoolStairTread":mall?"MallEscalatorTread":"Foundation",Mathf.Lerp(low.X,high.X,t),Mathf.Lerp(low.Z,high.Z,t),school||mall?y-.17f:y);
                    tread.localScale=school||mall?new Vector3(1,1,span/13):new Vector3(.175f,1.2f,span/104);
                    c.steps.Add(tread);
                }
                // A single sloped handrail, supported by vertical posts.
                c.stairDetails=new GameObject("Stair rail").transform;
                Vector3 RailPoint(float t,float lift)
                {
                    float x=Mathf.Lerp(low.X,high.X,t);
                    return new Vector3(Mathf.MoveTowards(x,h.x,.69f),Mathf.Lerp(low.house.Elevation,high.house.Elevation,t)+lift,Mathf.Lerp(low.Z,high.Z,t));
                }
                void Beam(Vector3 a,Vector3 b,float thickness)
                {
                    var beam=VisualMesh("Cube");
                    beam.transform.SetParent(c.stairDetails,false);
                    beam.transform.position=(a+b)*.5f;
                    beam.transform.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
                    beam.transform.localScale=new Vector3(thickness,Vector3.Distance(a,b),thickness);
                    beam.GetComponent<Renderer>().sharedMaterial=Enamel(0x4b514b);
                    c.steps.Add(beam.transform);
                }
                Beam(RailPoint(.06f,.92f),RailPoint(.94f,.92f),.075f);
                foreach(float t in new[]{.06f,.30f,.54f,.77f,.94f})Beam(RailPoint(t,.05f),RailPoint(t,.92f),.048f);
            }
            c.roof.localScale=new Vector3(h.w/4,1,h.d/4);
            if(!parapet && ResidentialRoofAppearance.Supports(h) && ResidentialIdentity.ArtEligible(h))
            {
                int shape=ResidentialIdentity.Mix(h.below?.id??h.id,33,6);
                float pitch=(shape%3) switch {0=>.62f,1=>1f,_=>1.58f};
                // Scale about the eaves, keeping the roof seated on both storeys.
                c.roof.position+=Vector3.up*(2.73f*(1-pitch));
                bool cross=shape>=3;
                c.roof.rotation=Quaternion.Euler(0,cross?90:0,0);
                c.roof.localScale=new Vector3((cross?h.d:h.w)/4,pitch,(cross?h.w:h.d)/4);
            }
            DressResidentialRoof(c);
            if(regionalStructure)DressRegionalFacility(c);
            foreach(var b in h.walls)
            {
                bool perimeter=Mathf.Abs(b.x-h.x)>h.w-.05f||Mathf.Abs(b.z-h.z)>h.d-.05f;
                float wallYaw=(school||regionalSchool||mall||fort||blackridge)&&perimeter?(Mathf.Abs(b.x-h.x)>h.w-.05f?(b.x>h.x?90:-90):(b.z>h.z?0:180)):(b.d>b.w?90:0);
                var wall=Add(medical?(perimeter?"MedicalExteriorWall":"MedicalInteriorWall"):
                    police?(perimeter?"PoliceExteriorWall":"PoliceInteriorWall"):
                    firehouse?(perimeter?"FireExteriorWall":"FireInteriorWall"):
                    cinema?(perimeter?"CinemaExteriorWall":"CinemaInteriorWall"):
                    aircraft?(perimeter&&Mathf.Abs(b.x-h.x)>h.w-.05f?"AirportCabinSide":"AirportCabinWall"):
                    airterminal?(perimeter?(Mathf.Abs(b.z-h.z)>h.d-.05f?"AirportTerminalFacade":"AirportTerminalWall"):"AirportTerminalInterior"):
                    (school||regionalSchool)?(perimeter?"SchoolExteriorWall":"SchoolInteriorWall"):
                    mall?(perimeter?"MallExteriorWall":"MallInteriorWall"):
                    blackridge?(perimeter?"BlackridgeExteriorWall":"BlackridgeInteriorWall"):
                    fort?"FortPrefabWall":
                    h.Suite && Mathf.Abs(b.x-h.x)>h.w-.05f?"Sash":"Wall",b.x,b.z,.05f,wallYaw,1,medical||police||firehouse||cinema||aircraft||airterminal||school||regionalSchool||mall||fort||blackridge?0:(ResidentialIdentity.ArtEligible(h)?
                        (perimeter?110+ResidentialIdentity.Mix(h.below?.id??h.id,17,6):ResidentialIdentity.WallVariant(h)):v));
                wall.localScale=new Vector3(Mathf.Max(b.d,b.w)/8,1,1);c.walls.Add(wall);
            }
            DressResidentialDrainage(c);DressPublicLighting(c);
            if(h.below!=null)
            {
                foreach(var o in h.items)if(o.kind!=Fixture.Stairs)
                {
                    c.props.Add(MakeProp(o));
                    if(medical&&o.kind==Fixture.InnerDoor)c.indoor.Add(Add("MedicalJamb",o.X,o.Z,.05f,o.yaw));
                }
                DressApocalypse(c);DressFixtureWear(c);DressPassageCondition(c);DressFortInteriors(c);DressResidentialFurnishings(c);return c;
            }
            int firstTrim=c.models.Count;
            Add(medical||police||firehouse||cinema||aircraft||airterminal||school||mall||fort?"MedicalJamb":"Jamb",h.x,h.z-h.d);
            if(fort)
            {
                Add("FortWindowSill",h.x,h.z+h.d,.053f);
                Add("FortWindowHeader",h.x,h.z+h.d,2.19f);
            }
            else if(!school&&!mall){Add("Sill",h.x,h.z+h.d).localScale=new Vector3(.20f,3.1f,1);
                Add("Sill",h.x,h.z+h.d,2.25f).localScale=new Vector3(.21f,1.65f,1);}
            for(int i=firstTrim;i<c.models.Count;i++)c.trim.Add(c.models[i]);
            // This is an exterior wall sign, not doorway trim. Keep it with
            // the facade so an interior/peek/obstruction cut never leaves a
            // floating red cross in the revealed admissions aisle.
            if(h.plan==Plan.Ward)c.facade.Add(Add("Cross",h.x-2.36f,h.z-h.d-.15f,1.64f,0,1.78f));
            if(h.Suite || h.id>=150)
            {
                var path=Add("Foundation",h.x,h.z-h.d-1.46f,-.085f,0,1,1);
                path.localScale=new Vector3(.26f,.59f,.35f);
                if(h.Suite)for(int j=0;j<3;j++)Add("fern_02",h.x-1.51f-j*.62f,h.z-h.d-.54f,-.09f,j*52,1.64f);
            }
            if(h.plan==Plan.Depot || h.plan==Plan.Garage)
            {
                Add("Barrel_01",h.x-h.w-1,h.z-2);
                Add("wooden_crate_01",h.x-h.w-1,h.z-1);
            }
            int fittingsStart=c.models.Count;
            if(h.plan==Plan.Depot)
            {
                for(int j=0;j<3;j++)
                {
                    Add("Shipping",h.x+h.w-1.12f,h.z+1.2f*j,.06f,j*6);
                    if(j!=1)Add("Shipping",h.x+h.w-1.12f,h.z+1.2f*j,.81f,j*9);
                }
            }
            for(int j=fittingsStart;j<c.models.Count;j++)c.indoor.Add(c.models[j]);
            if(h.plan==Plan.Cabin || h.zone==0)
                for(int j=0;j<6;j++) Add("pine_sapling_small",h.x+h.w+2+j%2,h.z+j-2,-.12f,j*63,2+j%3);
            if(h.plan<=Plan.Flat)
            {
                for(int j=0;j<3;j++)Add("Fence",h.x-h.w-1,h.z+3*j-3,0,90);
                if(!regionalStructure)c.indoor.Add(Add("Carpet",h.x+1.82f,h.z-1.89f,.055f,0,.69f));
                for(int j=0;j<5;j++)Add("fern_02",h.x-h.w-.52f,h.z+j-2,-.09f,j*47,1.6f);
            }
            if(h.Parking) Add("covered_car",h.x+h.w+1.68f,h.z-1,-.08f,h.id%2==0?4:176,.94f);
            if(detailed && !aircraft && !airterminal)
            {
                // An overgrown strip at the rear, clear of the window and doorway.
                for(int j=0;j<(economy?3:7);j++)
                {
                    float side=j%2==0?1:-1;
                    Add(j%3==0?"fern_02":"weed_plant_02",h.x+side*(1.3f+.44f*j),h.z+h.d+.46f+.18f*(j%3),-.105f,j*83+h.id,1.4f+.35f*(j%3));
                }
            }
            if(h.id%3==1&&!AirportAppearance.Airfield(h))Add("street_lamp_01",h.x+2.87f,h.z-h.d-1.31f,-.086f);
            if(h.zone==2)Add("old_military_crate",h.x-2.15f,h.z-h.d-1,-.08f);
            foreach(var o in h.items) if(o.kind!=Fixture.Stairs && (detailed || o.Passage))
            {
                c.props.Add(MakeProp(o));
                if(o.id==Parcel.MercyTriageDoor&&h.id==Parcel.Mercy)
                {
                    var jamb=Add("MedicalJamb",o.X,o.Z,.05f);
                    jamb.localScale=new Vector3(1.25f,1,1);c.indoor.Add(jamb);
                }
            }
            foreach(var prop in c.props)
                if(MedicalCampusAppearance.LabBench(prop.o))
                    foreach(var renderer in prop.model.GetComponentsInChildren<Renderer>(true))
                    {
                        var mats=renderer.sharedMaterials;
                        for(int index=0;index<mats.Length;index++)
                            if(mats[index].name=="MedicalDisplay")c.clinicalDisplays.Add((renderer,index));
                    }
            DressMilitaryCompound(c);DressApocalypse(c);DressFixtureWear(c);DressPassageCondition(c);DressRecoveryMarker(c);DressFortInteriors(c);DressResidentialFurnishings(c);return c;
        }
        // Tile overlays use the same opening as the foundation. Preserve their UVs
        // so tiled landmarks don't visually cover the stairs with a floating floor.
        void CutTileOpening(Chunk c,Rect hole)
        {
            Vector3 a=c.tiles.InverseTransformPoint(new Vector3(hole.xMin,c.tiles.position.y,hole.yMin));
            Vector3 b=c.tiles.InverseTransformPoint(new Vector3(hole.xMax,c.tiles.position.y,hole.yMax));
            float l=Mathf.Clamp(Mathf.Min(a.x,b.x),-.5f,.5f),r=Mathf.Clamp(Mathf.Max(a.x,b.x),-.5f,.5f);
            float d=Mathf.Clamp(Mathf.Min(a.y,b.y),-.5f,.5f),u=Mathf.Clamp(Mathf.Max(a.y,b.y),-.5f,.5f);
            var vertices=new List<Vector3>();var uv=new List<Vector2>();var indices=new List<int>();
            void Panel(float x0,float x1,float y0,float y1)
            {
                if(x1-x0<.0001f || y1-y0<.0001f)return;
                int n=vertices.Count;
                foreach(var v in new[]{new Vector3(x0,y0,0),new Vector3(x0,y1,0),new Vector3(x1,y1,0),new Vector3(x1,y0,0)})
                {vertices.Add(v);uv.Add(new Vector2(v.x+.5f,v.y+.5f));}
                indices.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
            }
            Panel(-.5f,l,-.5f,.5f);Panel(r,.5f,-.5f,.5f);Panel(l,r,-.5f,d);Panel(l,r,u,.5f);
            var mesh=new Mesh{name="Stairwell tile cutout"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
            c.tiles.GetComponent<MeshFilter>().sharedMesh=mesh;c.tileOpening=mesh;
        }
        static string Model(Fixture f)=>f switch {
            Fixture.Door or Fixture.InnerDoor=>"Entry",Fixture.Window=>"Pane",Fixture.Fridge or Fixture.Freezer=>"Chiller",
            Fixture.Cupboard or Fixture.Medicine=>"Cupboard",Fixture.Oven=>"Range",Fixture.Microwave=>"Micro",
            Fixture.Sink=>"Basin",Fixture.Table=>"wooden_table_02",Fixture.Chair=>"Chair",Fixture.Bin=>"metal_trash_can",
            Fixture.Sofa=>"Couch",Fixture.Bed=>"vintage_day_bed",Fixture.TV or Fixture.Computer=>"Monitor",
            Fixture.Bookcase=>"wooden_bookshelf_worn",Fixture.Curtain=>"Drape",Fixture.Lamp=>"Lamp",Fixture.Radio=>"vintage_radio_transceiver",
            Fixture.Phone=>"Telephone",Fixture.Clock=>"Timepiece",Fixture.Wardrobe=>"Armoire",Fixture.Case=>"vintage_suitcase",Fixture.Mirror=>"Mirror",
            Fixture.Bath=>"Bath",Fixture.Shower=>"Shower",Fixture.Toilet=>"Porcelain",Fixture.Laundry=>"wooden_crate_01",Fixture.Tools=>"metal_toolbox",
            Fixture.Workbench=>"Bench",Fixture.Fuel=>"Fuel",Fixture.Generator=>"portable_generator",Fixture.Panel=>"Fusebox",Fixture.Washer=>"Washer",
            Fixture.Note=>"Journal",Fixture.FoodTin=>"Beans",Fixture.Box=>"old_military_crate",_=>"Chest"};
        Prop MakeProp(Fitting o)
        {
            // Only real Mercy bed fixtures use the clinical variants. Their
            // stable IDs, interaction, collision and original room remain intact.
            bool medical=MedicalCampusAppearance.Clinical(o.house.id);
            string name=o.kind==Fixture.Bed&&o.house.id==Parcel.WardFloor?"MedicalBedICU":
                o.kind==Fixture.Bed&&MedicalCampusAppearance.PatientBay(o.house.id)?"MedicalBed":
                o.kind==Fixture.Bed&&MedicalCampusAppearance.StaffFinish(o.house.id)?"MedicalStaffCot":
                o.kind==Fixture.Bed&&o.house.id==Parcel.PoliceFloor?"PoliceRestCot":
                BlackridgeAppearance.RestBed(o)?"BlackridgeRestBed":
                BlackridgeAppearance.InfirmaryBed(o)?"MedicalStaffCot":
                BlackridgeAppearance.InfirmaryCabinet(o)?"MedicalCabinet":
                BlackridgeAppearance.IntakeDesk(o)?"BlackridgeIntakeDesk":
                MilitaryCompoundAppearance.BarracksBunk(o)?"FortBarracksBunk":
                MilitaryCompoundAppearance.AidCot(o)?"FortAidCot":
                MilitaryCompoundAppearance.WorkDesk(o)?"FortWorkDesk":
                MilitaryCompoundAppearance.AidCabinet(o)?"MedicalCabinet":
                o.kind==Fixture.Table&&o.house.id==Parcel.Police?"PoliceWritingTable":
                o.kind==Fixture.Chair&&o.house.id==Parcel.Police?"PolicePublicChair":
                medical&&o.kind is Fixture.Door or Fixture.InnerDoor?"MedicalDoor":
                game.LastShiftNote(o)&&o.id==Parcel.Mercy*100+5?"MercyAdmissionsLedger":
                MedicalCampusAppearance.SecuredWardMedicine(o)?"MercyWardCabinet":
                (medical&&o.kind==Fixture.Medicine||MedicalCampusAppearance.AdmissionsSuppliesCabinet(o))?"MedicalCabinet":
                MedicalCampusAppearance.DispensingRack(o)?"MedicalDispensingRack":
                MedicalCampusAppearance.LabBench(o)?"MedicalLabBench":
                MedicalCampusAppearance.BedsideCabinet(o)?"MedicalBedsideCabinet":
                PoliceInteriorAppearance.PublicReception(o)?"PoliceReceptionDesk":
                SchoolAppearance.StudentDesk(o)?"SchoolStudentDesk":
                SchoolAppearance.StudentChair(o)?"SchoolClassroomChair":
                SchoolAppearance.Library(o)?"SchoolLibraryShelf":
                MallAppearance.Electronics(o)?"MallElectronicsCounter":
                MallAppearance.Outfitters(o)?"MallOutfittersCabinet":
                MallAppearance.Housewares(o)?"MallHousewaresCabinet":
                MallAppearance.Receiving(o)?"MallReceivingCarton":
                FireStationAppearance.TurnoutLocker(o)?"FireTurnoutLocker":
                FireStationAppearance.HoseRack(o)?"FireHoseRack":
                CinemaAppearance.Seat(o)?"CinemaAuditoriumSeat":
                CinemaAppearance.Projector(o)?"CinemaProjector":
                AirportAppearance.Checkin(o)?"AirportCheckinDesk":
                AirportAppearance.BaggageTransfer(o)?"AirportBaggageTransfer":
                AirportAppearance.DepartureSeat(o)?"AirportDepartureSeat":
                AirportAppearance.CabinSeat(o)?"AirportCabinSeat":
                o.house.id==Parcel.AirportCabin&&o.kind is Fixture.Door or Fixture.InnerDoor?"AirportCabinDoor":
                (o.house.id is Parcel.AirportTerminal or Parcel.AirportCargo)&&o.kind==Fixture.Door?"AirportTerminalDoor":
                o.house.id==Parcel.Police&&o.kind==Fixture.Door?"PolicePublicDoor":
                SchoolAppearance.Supports(o.house)&&o.kind==Fixture.Door?"SchoolPublicDoor":
                MallAppearance.Supports(o.house)&&o.kind==Fixture.Door?"MallPublicDoor":
                o.house.MilitarySite&&o.kind==Fixture.Door?"FortPublicDoor":
                o.house.MilitarySite&&o.kind==Fixture.Window?"FortOrdinaryWindow":
                SchoolAppearance.Supports(o.house)&&o.kind==Fixture.InnerDoor?"SchoolClassroomDoor":
                o.house.id==Parcel.FireStation&&o.kind==Fixture.Door?"FirePublicDoor":
                o.house.id==Parcel.Cinema&&o.kind==Fixture.Door?"CinemaPublicDoor":
                medical&&o.kind==Fixture.Desk?"MedicalReceptionDesk":
                medical&&o.kind==Fixture.Chair?"MedicalWaitingChair":
                medical&&o.kind==Fixture.Sink?"MedicalWashBasin":
                MedicalCampusAppearance.TheatreTable(o)?"MedicalOperatingTable":
                MedicalCampusAppearance.TheatreCase(o)?"medical_box":Model(o.kind);
            name=RegionalFacilityArchitecture.WarehouseModel(o)??ResidentialIdentity.FurnitureModel(o,name);
            int trunk=ResidentialIdentity.Trunk(o);
            int finish=RegionalFacilityArchitecture.WarehouseModel(o)!=null?0:ResidentialIdentity.FurnitureVariant(o);
            if(finish!=0 && name is "Chest" or "Couch")finish=100+ResidentialIdentity.Mix(o.id,9,6);
            if(trunk!=0){name="CountyTrunk";finish=trunk;}
            var p=new Prop{o=o,model=Rent(name,Vector3.zero,o.yaw,1,finish)};
            if(trunk!=0)p.trunkLid=p.model.Find("Lid");
            if(o.id==AlderbreakPaperMap.Paper)p.alderPaper=BuildAlderPaperProp();
            if(CinemaAppearance.Projector(o))
                foreach(var rr in p.model.GetComponentsInChildren<Renderer>(true))
                {
                    var mats=rr.sharedMaterials;
                    for(int j=0;j<mats.Length;j++)
                        if(mats[j].name=="CinemaLens"){p.cinemaLens=rr;p.cinemaLensIndex=j;}
                }
            if(name is "Cupboard" or "Chiller" or "ResidenceChiller" or "Range" or "ResidenceRange" or "Micro" or "Armoire" or "ResidenceWardrobe" or "MedicalCabinet" or "MercyWardCabinet") p.moving=Rent(name+"Door",Vector3.zero,0,1,ResidentialIdentity.FurnitureVariant(o));
            if(name=="MercyWardCabinet")
            {
                foreach(var rr in p.moving.GetComponentsInChildren<Renderer>(true))
                {
                    var mats=rr.sharedMaterials;
                    for(int j=0;j<mats.Length;j++)if(mats[j].name=="MedicalWardStatus"){p.wardStatus=rr;p.wardStatusIndex=j;}
                }
                p.wardLabelLeft=WardMedicineLabel(p.model,-1);
                p.wardLabelRight=WardMedicineLabel(p.model,1);
                UpdateWardMedicineStatus(p);
            }
            if(name=="ResidenceHamper")p.moving=Rent("ResidenceHamperLid",Vector3.zero,0,1,ResidentialIdentity.FurnitureVariant(o));
            if(name=="ResidenceClock")
            {
                p.clockHour=Rent("ResidenceClockHand",Vector3.zero);p.clockMinute=Rent("ResidenceClockHand",Vector3.zero);
                p.clockHour.SetParent(p.model,false);p.clockHour.localScale=new Vector3(1.38f,.72f,1);
                p.clockMinute.SetParent(p.model,false);p.clockMinute.localScale=Vector3.one;
            }
            if(name=="ResidenceWasher")
            {
                p.moving=Rent("ResidenceWasherDoor",Vector3.zero,0,1,ResidentialIdentity.FurnitureVariant(o));
                p.washerCloth=Rent("ResidenceWasherCloth",Vector3.zero);
                p.washerCloth.SetParent(p.model,false);p.washerCloth.localPosition=new Vector3(0,.271f,.10f);
                p.washerCloth.localRotation=Quaternion.identity;p.washerCloth.localScale=Vector3.one;
                p.washerCloth.gameObject.SetActive(!o.state.spent);
            }
            if(name=="Chest")p.moving=Rent("Drawer",Vector3.zero,0,1,ResidentialIdentity.FurnitureVariant(o));
            if(name is "MedicalReceptionDesk" or "MedicalLabBench" or "MedicalBedsideCabinet")p.moving=Rent("DrawerMedicalReception",Vector3.zero);
            if(name=="PoliceReceptionDesk")p.moving=Rent("DrawerPoliceReception",Vector3.zero);
            if(name=="SchoolStudentDesk")p.moving=Rent("DrawerSchoolDesk",Vector3.zero);
            if(name=="MallElectronicsCounter")p.moving=Rent("DrawerMallElectronics",Vector3.zero);
            if(name=="BlackridgeIntakeDesk")p.moving=Rent("DrawerBlackridgeIntake",Vector3.zero);
            if(name=="FortWorkDesk")p.moving=Rent("DrawerFortDesk",Vector3.zero);
            if(name=="MallOutfittersCabinet")p.moving=Rent("MallOutfittersDoor",Vector3.zero);
            if(name=="MallHousewaresCabinet")p.moving=Rent("MallHousewaresDoor",Vector3.zero);
            if(name=="MallReceivingCarton")p.moving=Rent("MallReceivingLid",Vector3.zero);
            if(name=="FireTurnoutLocker")p.moving=Rent("FireTurnoutDoor",Vector3.zero);
            if(name=="AirportBaggageTransfer")p.moving=Rent("AirportBaggageServiceDoor",Vector3.zero);
            if(name=="AirportCheckinDesk")
            {
                p.moving=Rent("DrawerAirportCheckin",Vector3.zero);
                foreach(var rr in p.model.GetComponentsInChildren<Renderer>(true))
                {
                    var mats=rr.sharedMaterials;
                    for(int j=0;j<mats.Length;j++)
                        if(mats[j].name=="AirportScreen"){p.airportScreen=rr;p.airportScreenIndex=j;}
                }
            }
            if((o.house.Institution || o.house.id==Parcel.PoliceFloor || o.label==Parcel.BayShutter) && o.kind==Fixture.InnerDoor)Gate(p);
            if(o.Passage)p.board=Rent("Boards",Vector3.zero);
            if(o.kind is Fixture.Lamp or Fixture.TV or Fixture.Radio or Fixture.Generator or Fixture.Sink)
                p.bulb=Bulb(o.Title,Vector3.zero,o.kind==Fixture.Lamp?Tint(0xffbc73):Tint(0x8ccfea),o.kind==Fixture.Lamp?6:2,2.3f);
            if(SecurityAlarms.Is(o))
            {
                p.bulb=Bulb("Security alarm beacon",Vector3.zero,Tint(0xff3931),5.8f,0);
                var beacon=GameObject.CreatePrimitive(PrimitiveType.Sphere);beacon.name="Red alarm lens";
                var hit=beacon.GetComponent<Collider>();hit.enabled=false;Destroy(hit);
                p.alarmLens=beacon.transform;p.alarmLens.SetParent(p.model,true);
            }
            CacheInteriorLamp(p);
            p.progress=o.state.open?1:0;
            return p;
        }
        void Animate(Prop p,float dt)
        {
            var o=p.o;var s=o.state;var f=o.kind;
            var pos=new Vector3(o.X,.053f+o.height+o.house.Elevation,o.Z);
            var q=Quaternion.Euler(0,MallAppearance.DisplayYaw(o),0);
            bool open=s.open || s.broken && o.Passage;
            p.progress=Mathf.MoveTowards(p.progress,open?1:0,dt*4.3f);
            float t=Mathf.SmoothStep(0,1,p.progress);
            if(p.trunkLid)p.trunkLid.localRotation=Quaternion.Euler(-87*t,0,0);
            var hinge=Quaternion.Euler(0,-102*t,0);
            var m=p.model;
            m.gameObject.SetActive(!s.removed && !(s.broken && o.Passage));
            if(p.alderPaper){m.gameObject.SetActive(false);p.alderPaper.gameObject.SetActive(!s.removed);p.alderPaper.SetPositionAndRotation(pos+Vector3.back*.075f,Quaternion.identity);}
            if(f is Fixture.Door or Fixture.InnerDoor)
            {
                bool triage=o.id==Parcel.MercyTriageDoor&&o.house.id==Parcel.Mercy;
                float width=triage?1.25f:1;
                if(triage)m.localScale=new Vector3(width,1,1);
                float pivot=.9f*width;pos+=Vector3.left*pivot+hinge*Vector3.right*pivot;q=hinge;
                // The new divider must visibly communicate that it blocks
                // the rear room; the standard below-floor cutaway made it
                // look like an empty threshold from Emily's side.
                if(!triage&&o.house.Contains(game.X,game.Z) && game.Z>o.Z && game.Z<o.Z+2.8f)pos.y-=1.75f;
            }
            if(p.gate)
            {
                bool barrier=o.house.Campus==Parcel.School;
                p.gate.gameObject.SetActive(!barrier || s.locked);
                if(!barrier)m.gameObject.SetActive(false);
                p.gate.position=new Vector3(o.X,pos.y+(barrier?0:t*2.18f),o.Z-.11f);
                if(!barrier)p.gate.localScale=new Vector3(1,1-t,1);
            }
            if(f==Fixture.Window)pos.y+=.91f+t*1.22f;
            float impact=game.struckPassage==o?game.passageImpact:0;
            if(impact>0)
            {
                float shake=.095f*impact/.4f*Mathf.Sin(impact*67);
                if(o.Bounds.w<o.Bounds.d)pos.x+=shake;else pos.z+=shake;
            }
            if(game.scare==o && game.scareTime>0 && (f==Fixture.Window || f==Fixture.InnerDoor))
                pos.z+=.042f*game.scareTime*Mathf.Sin(game.scareTime*56);
            if(f==Fixture.Curtain)
            {
                m.localScale=new Vector3(1.57f-1.34f*t,1,1);
                pos.x+=.66f*t+(game.scare?.house==o.house && game.scareTime>0?.1f*Mathf.Sin(clock*31):0);
            }
            if(f==Fixture.Note)
            {
                // Exact wall clipboard: front (+Z) follows the existing west
                // wall yaw90, not the tabletop journal's horizontal rotation.
                if(game.LastShiftNote(o)&&o.id==Parcel.Mercy*100+5)m.localScale=Vector3.one;
                else{q*=Quaternion.Euler(-90,0,0);m.localScale=Vector3.one*1.85f;}
            }
            if(f==Fixture.Radio)pos.y+=.05f;
            if(f==Fixture.Bin)m.localScale=Vector3.one*.55f;

            if(CinemaAppearance.Projector(o))
            {
                q=Quaternion.Euler(0,CinemaAppearance.ProjectorYaw(o),0);m.localScale=Vector3.one*.85f;
                bool live=o.house.Power&&game.cinemaProjection;
                if(p.cinemaLens&&p.cinemaLensPower!=live)
                {
                    p.cinemaLensPower=live;var block=new MaterialPropertyBlock();
                    p.cinemaLens.GetPropertyBlock(block,p.cinemaLensIndex);
                    block.SetColor("_BaseColor",live?Tint(0xabcfd0):Tint(0x32464c));
                    block.SetColor("_EmissionColor",live?new Color(.22f,.38f,.42f):Color.black);
                    p.cinemaLens.SetPropertyBlock(block,p.cinemaLensIndex);
                }
            }
            else if(f==Fixture.Computer)m.localScale=Vector3.one*.62f;
            if(f==Fixture.Freezer)m.localScale=new Vector3(1,.6f,1);
            if(f==Fixture.Clock)
            {
                m.localScale=Vector3.one*.85f;
                int minute=Mathf.FloorToInt(game.minutes);
                if(p.clockHour&&p.clockMinute&&p.clockMinuteShown!=minute)
                {
                    p.clockMinuteShown=minute;
                    // Hand mesh is grounded; rotate about its small tail
                    // rather than its geometry origin, with distinct face depth.
                    void SetHand(Transform hand,float angle,float face)
                    {
                        var rot=Quaternion.Euler(0,0,-angle);
                        hand.localRotation=rot;
                        hand.localPosition=new Vector3(0,.222f,face)-rot*new Vector3(0,.018f*hand.localScale.y,0);
                    }
                    SetHand(p.clockHour,ResidentialIdentity.ClockHourAngle(minute),.067f);
                    SetHand(p.clockMinute,ResidentialIdentity.ClockMinuteAngle(minute),.074f);
                }
            }

            if(s.searched && o.Container && !p.moving && !MedicalCampusAppearance.DispensingRack(o) && !SchoolAppearance.Library(o) && !RegionalFacilityArchitecture.WarehouseRack(o) && !FireStationAppearance.HoseRack(o)) q*=Quaternion.Euler(0,12,0);
            if(o.Container && !p.moving && f!=Fixture.Bookcase && !FireStationAppearance.HoseRack(o))pos.y+=t*.077f;
            m.SetPositionAndRotation(pos,q);
            if(p.moving&&m.name.StartsWith("ResidenceHamper."))
            {
                // Actual persisted container state, rear hinge stays within
                // the original footprint through the 82-degree opening arc.
                var lift=Quaternion.Euler(-82*t,0,0);
                p.moving.SetPositionAndRotation(pos+q*(new Vector3(0,.634f,-.290f)+lift*Vector3.forward*.290f),q*lift);
                p.moving.localScale=m.localScale;
            }
            else if(p.moving&&m.name.StartsWith("ResidenceRange."))
            {
                // Actual downward hinge on the original oven's persisted
                // open flag; the fixed control panel and racks do not move.
                p.moving.SetPositionAndRotation(pos+q*new Vector3(0,.10f,.345f),q*Quaternion.Euler(95f*t,0,0));
                p.moving.localScale=m.localScale;
            }
            else if(p.moving&&m.name.StartsWith("ResidenceWasher."))
            {
                const float width=.245f;
                p.moving.SetPositionAndRotation(pos+q*(new Vector3(-width,.173f,.345f)+hinge*Vector3.right*width),q*hinge);
                p.moving.localScale=m.localScale;
                if(p.washerCloth)p.washerCloth.gameObject.SetActive(!s.spent&&!s.removed);
            }
            else if(p.moving&&MallAppearance.Receiving(o))
            {
                var lift=Quaternion.Euler(-100*t,0,0);
                p.moving.SetPositionAndRotation(pos+q*(new Vector3(0,.438f,-.30f)+lift*Vector3.forward*.30f),q*lift);
                p.moving.localScale=m.localScale;
            }
            else if(p.moving)
            {
                bool drawer=p.moving.name.StartsWith("Drawer");
                float width=MallAppearance.Outfitters(o)||MallAppearance.Housewares(o)?.422f:AirportAppearance.BaggageTransfer(o)?.345f:m.name.StartsWith("MedicalCabinet.")||m.name.StartsWith("MercyWardCabinet.")||m.name.StartsWith("FireTurnoutLocker.")?.44f:f==Fixture.Wardrobe?.575f:f==Fixture.Microwave?.345f:.45f;
                Vector3 offset=drawer?(SchoolAppearance.StudentDesk(o)?new Vector3(0,.50f,.055f+t*.19f):MallAppearance.Electronics(o)?new Vector3(0,.447f,.02f+t*.24f):(MilitaryCompoundAppearance.WorkDesk(o)||BlackridgeAppearance.IntakeDesk(o))?new Vector3(0,.42f,.05f+t*.27f):new Vector3(AirportAppearance.Checkin(o)?-.29f:0,.42f,.16f+t*.39f)):
                    new Vector3(AirportAppearance.BaggageTransfer(o)?.72f-width:-width,0,AirportAppearance.BaggageTransfer(o)?.38f:MallAppearance.Outfitters(o)||MallAppearance.Housewares(o)?.30f:.345f)+hinge*Vector3.right*width;
                p.moving.SetPositionAndRotation(pos+q*offset,drawer?q:q*hinge);
                p.moving.localScale=m.localScale;
                if(game.scare==o && game.scareTime>0)p.moving.Rotate(Vector3.up,Mathf.Sin(clock*43)*8);
            }
            if(p.airportScreen&&p.airportScreenPower!=o.house.Power)
            {
                bool live=o.house.Power;p.airportScreenPower=live;var block=new MaterialPropertyBlock();
                p.airportScreen.GetPropertyBlock(block,p.airportScreenIndex);
                block.SetColor("_BaseColor",live?Tint(0x62868a):Tint(0x344849));
                block.SetColor("_EmissionColor",live?new Color(.05f,.14f,.15f):Color.black);
                p.airportScreen.SetPropertyBlock(block,p.airportScreenIndex);
            }
            if(p.board)
            {
                p.board.gameObject.SetActive(s.boarded);
                p.board.position=new Vector3(o.X,pos.y+1.1f,o.Z+(f==Fixture.Door?-.18f:.18f));
                if(impact>0)p.board.position+=Vector3.forward*(.08f*impact/.4f*Mathf.Sin(impact*67));
            }
            if(p.bulb && SecurityAlarms.Is(o))
            {
                bool live=game.AlarmLive(o);float pulse=.32f+.68f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(clock*8)),2);
                p.bulb.enabled=live;p.bulb.intensity=pulse*6.2f;
                p.bulb.transform.position=pos+Vector3.up*.54f+q*Vector3.forward*.18f;
                p.alarmLens.SetPositionAndRotation(pos+Vector3.up*.49f+q*Vector3.forward*.14f,q);
                p.alarmLens.localScale=new Vector3(.20f,.18f,.15f);
                p.alarmLens.GetComponent<Renderer>().sharedMaterial=Enamel(live?0xed382f:0x643a37,live);
            }
            else if(p.interiorLamp!=null)UpdateInteriorLamp(p,pos,q);
            else if(p.bulb)
            {
                p.bulb.enabled=f==Fixture.Generator?GeneratorServiceAppearance.Running(GeneratorServiceAppearance.FixtureLook(o)):
                    f==Fixture.Sink?BasinFlowAppearance.Flowing(o,game):game.RadioLureActive(o)||s.on && o.house.Power;
                p.bulb.transform.position=pos+Vector3.up*(f==Fixture.Lamp?1.62f:.62f)+q*Vector3.forward*.31f;
                if(f==Fixture.Sink&&m.name.StartsWith("MedicalWashBasin."))
                    p.bulb.transform.position=pos+Vector3.up*.93f+q*Vector3.forward*BasinFlowAppearance.ClinicalZ;
                p.bulb.intensity=f==Fixture.Lamp?(game.Night?7.2f:4):f==Fixture.Sink?.25f:.8f+.2f*Mathf.Sin(clock*17);
                p.bulb.range=f==Fixture.Lamp?(game.Night?8.5f:6):p.bulb.range;
                // Interactive lamps remain functional when switched on: only a
                // damaged house lamp dips visually, never becomes a silent gameplay trap.
                if(f==Fixture.Lamp && o.house.zone==3 && p.bulb.enabled && ApocalypseLook.LampCondition(o.id)==1)
                {
                    float wear=ApocalypseLook.LampLevel(o.id,clock,true,true,prefs.flash);
                    p.bulb.intensity*=.45f+.55f*wear;
                }
            }
            int show=!s.removed && s.stock>0 && (f==Fixture.Table || o.Container && s.searched && s.open)?
                (f==Fixture.Table?s.item:(int)o.loot):-1;
            if(p.shown!=show)
            {
                ClearWearContent(p);Return(p.content);p.content=show<0?null:Rent(ItemCatalog.Models[show],pos,0,.78f);p.shown=show;
                CaptureWearContent(p);
            }
            if(p.content)p.content.position=pos+q*(MedicalCampusAppearance.SecuredWardMedicine(o)?new Vector3(0,.44f,.05f):ResidentialIdentity.DetailedHamper(o)?new Vector3(0,.36f,0):f==Fixture.Table?new Vector3(.26f,.81f,0):AirportAppearance.BaggageTransfer(o)?new Vector3(.72f,.49f,.40f):SchoolAppearance.StudentDesk(o)?new Vector3(0,.55f,.055f+t*.19f):SchoolAppearance.Library(o)?new Vector3(0,.51f,.13f):RegionalFacilityArchitecture.WarehouseRack(o)?new Vector3(0,.684f,.06f):MallAppearance.Electronics(o)?new Vector3(0,.50f,.02f+t*.24f):MallAppearance.Outfitters(o)?new Vector3(0,.405f,.13f):MallAppearance.Housewares(o)?new Vector3(0,.69f,.13f):MallAppearance.Receiving(o)?new Vector3(0,.18f,0):(MilitaryCompoundAppearance.WorkDesk(o)||BlackridgeAppearance.IntakeDesk(o))?new Vector3(0,.48f,.05f+t*.27f):new Vector3(0,.42f,.45f));
            UpdateWardMedicineStatus(p);UpdateFortCotPadding(p);AnimateFixtureWear(p);AnimatePassageCondition(p);
            if(f==Fixture.Sink)UpdateBasinFlow(p);
            if(f==Fixture.Bath)UpdateBathWater(p);
            if(f==Fixture.Generator)
            {
                if(p.generatorService==null&&!s.removed)p.generatorService=BuildGeneratorService(m,m,o.id);
                UpdateGeneratorService(p.generatorService,GeneratorServiceAppearance.FixtureLook(o),true);
            }
        }
        int hiddenFixtureTransitions,hiddenFixtureSkips;
        void StreamCounty(float dt)
        {
            hiddenFixtureTransitions=hiddenFixtureSkips=0;
            UpdateMilitaryPerimeter();
            var here=new Vector3(game.X,0,game.Z);
            if((here-streamingCenter).sqrMagnitude>2.25f || seenRevision!=game.revision)
            {
                streamingCenter=here;seenRevision=game.revision;
                if(game.Range(0,0)<20 && !chunks.ContainsKey(80))chunks[80]=LoadChunk(game.shelter,true);
                if(game.Range(0,0)>24 && chunks.TryGetValue(80,out var town)){ReleaseChunk(town);chunks.Remove(80);}
                foreach(var parcel in game.parcels)
                {
                    var h=game.Active(parcel);
                    float dist=Elevation<0 && h.id!=game.level?9999:game.Range(h.x,h.z);
                    bool detail=dist<(economy?14:19);
                    if(chunks.TryGetValue(parcel.id,out var old))
                    {
                        if(dist<34 && old.detailed==detail && old.parcel==h)continue;
                        ReleaseChunk(old);chunks.Remove(parcel.id);
                    }
                    if(dist<31)chunks[parcel.id]=LoadChunk(h,detail);
                }
                unload.Clear();
                foreach(var kv in pickups) if(!game.drops.Exists(o=>o.id==kv.Key && o.state.level==game.level && game.Range(o.X,o.Z)<20))unload.Add(kv.Key);
                foreach(int id in unload){Return(pickups[id]);pickups.Remove(id);}
                foreach(var o in game.drops)
                    if(o.state.level==game.level && game.Range(o.X,o.Z)<18 && !pickups.ContainsKey(o.id))
                        pickups.Add(o.id,Rent(ItemCatalog.Models[o.state.item],Footing(o.X,o.Z)+Vector3.up*.028f,o.id*47));
            }
            foreach(var o in game.drops)if(pickups.TryGetValue(o.id,out var obj))
                obj.gameObject.SetActive(game.VisibleAt(o.X,o.Z));
            foreach(var c in chunks.Values)
            {
                var h=c.parcel;
                bool inside=h.Contains(game.X,game.Z);
                RainbreakLamp(c);DuskWatchScene(c);RailYardScene(c);OrchardScene(c);
                bool obstructs=!inside && h.x+h.w>game.X && h.z-h.d<game.Z &&
                    Mathf.Abs(h.x+h.z-game.X-game.Z)<h.w+h.d+.6f &&
                    game.X<h.x+h.w+.15f && game.Z>h.z-h.d-.15f &&
                    game.Range(h.x,h.z)<h.w+(h.above!=null?7:4);
                // The camera looks northwest. Cut the foreground roof when it hides
                // an exterior crewmate or their work, without revealing interior contents.
                if(!inside && !obstructs && game.camp.claimed)
                {
                    bool Behind(float a,float b)=>!h.Contains(a,b) && a<h.x+h.w && b>h.z-h.d &&
                        Mathf.Abs(h.x+h.z-a-b)<h.w+h.d+1 && Expedition.Distance(h.x,h.z,a,b)<h.w+5;
                    foreach(var worker in game.camp.people)
                    {
                        if(!worker.Active || worker.level!=game.level || game.Range(worker.x,worker.z)>8)continue;
                        if(Behind(worker.x,worker.z) || worker.task>0 && worker.target!=null && Behind(worker.target.X,worker.target.Z))
                        {obstructs=true;break;}
                    }
                }
                bool peek=false;
                foreach(var o in h.items)if(o.kind is Fixture.Door or Fixture.Window && !o.Solid && game.Range(o.X,o.Z)<3)peek=true;
                bool cut=inside || obstructs || peek;
                bool occluded=obstructs && !peek;
                if(c.roof)c.roof.gameObject.SetActive(!cut);
                if(c.deck)c.deck.gameObject.SetActive(Mathf.Abs(game.X-h.x)>9 || game.Z<h.z+h.d-2 || game.Z>h.z+h.d+12);
                foreach(var part in c.trim)part.gameObject.SetActive(!occluded);
                foreach(var part in c.facade)part.gameObject.SetActive(!cut);
                if(c.tiles)c.tiles.gameObject.SetActive(inside);
                if(c.residenceInterior)c.residenceInterior.gameObject.SetActive(inside);
                if(c.stageScreen)
                    c.stageScreen.sharedMaterial=game.cinemaProjection && h.Power?Enamel(0xdebf99,true):Enamel(0x928473);
                foreach(var part in c.indoor)part.gameObject.SetActive(inside && game.Revealed(h,part.position.x,part.position.z));
                foreach(var part in c.steps)part.gameObject.SetActive(inside && h.Room(game.X,game.Z)==0);
                int current=inside?h.Room(game.X,game.Z):-1;
                // Outside-only opaque mask style: preserve all visibility
                // and hidden-room state. Transition-only property updates.
                if(h.id==Parcel.Mercy)
                {
                    bool exterior=occluded&&!inside&&!peek;
                    if(c.mercyExteriorMaskStyle!=exterior)
                    {
                        c.mercyExteriorMaskStyle=exterior;
                        var block=new MaterialPropertyBlock();
                        block.SetColor("_BaseColor",exterior?Tint(0x263039):new Color(.002f,.003f,.006f));
                        foreach(var cover in c.covers)
                            foreach(var renderer in cover.mask.GetComponentsInChildren<Renderer>())
                                renderer.SetPropertyBlock(block);
                    }
                }
                foreach(var cover in c.covers)
                {
                    bool see=current==cover.room;
                    if(!see && (inside || peek))see=game.Revealed(h,cover.mask.position.x,cover.mask.position.z);
                    cover.mask.gameObject.SetActive(cut && !see);
                }
                for(int i=0;i<c.walls.Count;i++)
                {
                    var m=c.walls[i];var b=h.walls[i];
                    bool low=occluded || cut && (b.w>b.d?b.z<game.Z:b.x>game.X);
                    if(!inside && !((Mathf.Abs(b.x-h.x)>h.w-.1f)||(Mathf.Abs(b.z-h.z)>h.d-.1f)))
                    {m.gameObject.SetActive(false);continue;}
                    m.gameObject.SetActive(true);
                    var p=m.position;p.y=Mathf.MoveTowards(p.y,h.Elevation+(low?-2.32f:.05f),dt*18);m.position=p;
                }
                UpdateAirportBoard(c,inside);UpdateCinemaMarquee(c);UpdateMallDisplays(c);UpdateClinicalDisplays(c);UpdateClinicalLighting(c,inside);UpdateMercyEntry(c);UpdateDecayLighting(c,inside);UpdateFacadeStory(c);UpdateRecoveryMarker(c);UpdateResidentialFloor(c,inside);
                foreach(var p in c.props)
                {
                    var o=p.o;
                    bool show=o.kind is Fixture.Door or Fixture.Window || o.kind==Fixture.InnerDoor && inside ||
                        (inside || peek) && game.Revealed(h,o.X,o.Z);
                    if(show && !occluded)
                    {
                        p.presentationHidden=false;
                        Animate(p,dt);if(p.moving)p.moving.gameObject.SetActive(!o.state.removed);if(p.content)p.content.gameObject.SetActive(true);
                    }
                    else if(!p.presentationHidden)
                    {
                        // The same hidden fixture can remain behind a roof
                        // for hundreds of frames. Hide exactly on transition;
                        // its actual state is still animated immediately on reveal.
                        p.presentationHidden=true;hiddenFixtureTransitions++;
                        HideInteriorLamp(p);HidePassageCondition(p);
                        if(p.alderPaper)p.alderPaper.gameObject.SetActive(false);if(p.gate)p.gate.gameObject.SetActive(false);p.model.gameObject.SetActive(false);
                        if(p.moving)p.moving.gameObject.SetActive(false);
                        if(p.content)p.content.gameObject.SetActive(false);
                        if(p.board)p.board.gameObject.SetActive(false);
                        if(p.bulb)p.bulb.enabled=false;
                    }
                    else hiddenFixtureSkips++;
                }
            }
            UpdateGutterRunoff();
            choices.Clear();
            foreach(var o in game.local)
            {
                if(o.kind==Fixture.InnerDoor && !o.house.Contains(game.X,game.Z))continue;
                if(o.state.removed || game.Range(o.X,o.Z)>1.95f)continue;
                if(o.kind==Fixture.Drop && !game.VisibleAt(o.X,o.Z))continue;
                if(!o.Passage && o.house!=null && (!o.house.Contains(game.X,game.Z) || !game.Revealed(o.house,o.X,o.Z)))continue;
                bool blocked=false;
                if(o.house!=null)foreach(var b in o.house.walls)
                {
                    if(o.Passage)break;
                    for(int k=1;k<9;k++) if(Mathf.Abs(Mathf.Lerp(game.X,o.X,k*.1f)-b.x)<b.w/2 && Mathf.Abs(Mathf.Lerp(game.Z,o.Z,k*.1f)-b.z)<b.d/2)blocked=true;
                }
                if(!blocked) choices.Add(o);
            }
            choices.Sort(CompareDistance);
            if(focus==null || !choices.Contains(focus)){context=false;choice=0;placeSlot=-1;}
            if(!context)choice=0;
            focus=choices.Count==0?null:choices[choice%choices.Count];
            highlight.enabled=focus!=null;
            if(focus!=null)
            {
                highlight.transform.position=new Vector3(focus.X,FloorHeight+focus.height+1.25f,focus.Z);
                // Subtle interaction accent, still visible during the night.
                highlight.intensity=game.Night?.48f:.34f;
            }
        }
        int CompareDistance(Fitting a,Fitting b)=>game.Range(a.X,a.Z).CompareTo(game.Range(b.X,b.Z));
    }
}
