using System;
using System.Collections.Generic;

namespace Greywood
{
    // Geographic land use is deliberately independent of County.Zone.
    // Zone is an established simulation/save key (supplies, migration, weather,
    // district discovery); this continuous field is a planning/art layer.
    public enum GeoRegion { DeepForest, Farmland, Village, Suburban, UrbanResidential, CityCentre, Industrial, SpecialInfrastructure }
    public enum GeoFacility { None, Airport, WildlifePark, Medical, Research, Military, Prison }
    public enum GeoRoad { RuralTrack, VillageLocal, ResidentialLocal, UrbanLocal, Arterial, Freight, FacilityAccess }

    public readonly struct GeoSample
    {
        readonly float[] weights;
        public readonly GeoFacility Facility;
        public readonly float FacilityInfluence,FacilityCanopy,FacilityPineRetention;
        internal GeoSample(float[] weights,GeoFacility facility,float facilityInfluence,float facilityCanopy,float facilityPineRetention)
        {this.weights=weights;Facility=facility;FacilityInfluence=facilityInfluence;FacilityCanopy=facilityCanopy;FacilityPineRetention=facilityPineRetention;}
        public float Weight(GeoRegion region)=>weights==null?0:weights[(int)region];
        public GeoRegion Dominant
        {
            get
            {
                int best=0;
                if(weights!=null)for(int i=1;i<weights.Length;i++)if(weights[i]>weights[best])best=i;
                return (GeoRegion)best;
            }
        }
        public float Development=>Weight(GeoRegion.Village)*.27f+Weight(GeoRegion.Suburban)*.55f+
            Weight(GeoRegion.UrbanResidential)*.79f+Weight(GeoRegion.CityCentre)*.98f+
            Weight(GeoRegion.Industrial)*.66f+Weight(GeoRegion.SpecialInfrastructure)*.62f;
        public float Canopy=>Math.Clamp(Weight(GeoRegion.DeepForest)*.94f+Weight(GeoRegion.Farmland)*.33f+
            Weight(GeoRegion.Village)*.24f+Weight(GeoRegion.Suburban)*.19f+Weight(GeoRegion.UrbanResidential)*.10f+
            Weight(GeoRegion.CityCentre)*.06f+Weight(GeoRegion.Industrial)*.08f+
            Weight(GeoRegion.SpecialInfrastructure)*FacilityCanopy,0,1);
    }

    public static class WorldGeography
    {
        // Coordinate anchors refer to real caea28e places, not replacement tiles.
        static readonly (float x,float z)[] WestFreight={(-60,60),(-65,107),(-116,106),(-174,124),(-174,176),(-221,160),(-225,197)};
        static readonly (float x,float z)[] NorthFreight={(-174,176),(-126,176),(-132,226),(-115,222)};
        static readonly (float x,float z)[] EastFreight={(126,-18),(174,-18),(174,18),(165,64)};
        static readonly (float x,float z)[] EastHealth={(145,106),(182,106),(225,121),(223,171),(225,197)};
        static readonly (float x,float z)[] NorthHealth={(150,176),(174,176),(191,226),(121,226)};
        static readonly (float x,float z)[] CordonPerimeter={(138,-138),(174,-124),(221,-115),(223,-168),(221,-197),(191,-224),(121,-221)};
        static readonly (float x,float z)[] HealthCorridor={(60,60),(82,106),(145,106),(150,176),(155,222)};
        static readonly (float x,float z)[] CordonCorridor={(60,-60),(85,-106),(138,-138),(161,-165),(155,-222)};
        static readonly (float x,float z)[] ZooGreenway={(-109,127),(-74,130)};
        static float Smooth(float a,float b,float x)
        {float t=Math.Clamp((x-a)/(b-a),0,1);return t*t*(3-2*t);}
        static float Ellipse(float x,float z,float cx,float cz,float rx,float rz)
        {
            float dx=(x-cx)/rx,dz=(z-cz)/rz;
            return 1-Smooth(.48f,1.15f,(float)Math.Sqrt(dx*dx+dz*dz));
        }
        static float Corridor(float x,float z,(float x,float z)[] points,float inner,float outer)
        {
            float distance=float.MaxValue;
            for(int i=1;i<points.Length;i++)
            {
                var a=points[i-1];var b=points[i];float dx=b.x-a.x,dz=b.z-a.z;
                float t=Math.Clamp(((x-a.x)*dx+(z-a.z)*dz)/(dx*dx+dz*dz),0,1);
                float u=x-a.x-t*dx,v=z-a.z-t*dz;
                distance=Math.Min(distance,(float)Math.Sqrt(u*u+v*v));
            }
            return 1-Smooth(inner,outer,distance);
        }
        static void Blend(float[] weights,GeoRegion target,float influence)
        {
            influence=Math.Clamp(influence,0,1);
            for(int i=0;i<weights.Length;i++)weights[i]*=1-influence;
            weights[(int)target]+=influence;
        }
        public static GeoSample Sample(float x,float z)
        {
            if(float.IsNaN(x)||float.IsNaN(z)||float.IsInfinity(x)||float.IsInfinity(z))
                throw new ArgumentOutOfRangeException("World coordinates must be finite");
            // Old core left of the commercial arterial, surrounded by gradually
            // less developed belts. Local corridor/anchor blends override these
            // bands softly rather than dividing the map into rectangular cells.
            float dx=(x-24)/1.12f,dz=z/1.04f;
            float d=(float)Math.Sqrt(dx*dx+dz*dz);
            float s0=Smooth(30,54,d),s1=Smooth(62,88,d),s2=Smooth(98,128,d),s3=Smooth(144,174,d);
            var w=new float[8];
            w[(int)GeoRegion.CityCentre]=1-s0;
            w[(int)GeoRegion.UrbanResidential]=s0-s1;
            w[(int)GeoRegion.Suburban]=s1-s2;
            w[(int)GeoRegion.Village]=s2-s3;
            w[(int)GeoRegion.Farmland]=s3;
            Blend(w,GeoRegion.UrbanResidential,.84f*Ellipse(x,z,-65,0,52,37));
            Blend(w,GeoRegion.CityCentre,.84f*Ellipse(x,z,55,0,40,32));
            // Genuine rural settlement bands and regional woodland reserve.
            Blend(w,GeoRegion.Farmland,.72f*Ellipse(x,z,-72,-73,56,48));
            Blend(w,GeoRegion.Village,.80f*Ellipse(x,z,-72,-106,73,27));
            // Existing isolated rim hamlets are planned as low-density village
            // clusters, separated by open farm/forest rather than a second city.
            Blend(w,GeoRegion.Village,.85f*Ellipse(x,z,-221,-158,24,62));
            Blend(w,GeoRegion.Village,.77f*Ellipse(x,z,223,0,24,56));
            Blend(w,GeoRegion.Village,.86f*Ellipse(x,z,-6,-220,65,24));
            Blend(w,GeoRegion.Village,.74f*Ellipse(x,z,-10,-175,61,20));
            Blend(w,GeoRegion.Village,.78f*Ellipse(x,z,9,223,64,23));
            float forest=Math.Max(Ellipse(x,z,Reedwater.X,Reedwater.Z+7,42,54),
                Math.Max(Ellipse(x,z,-170,-151,59,68),Ellipse(x,z,-27,195,70,42)));
            forest*=.84f+.16f*Smooth(4,16,County.StreetDistance(x,z));
            Blend(w,GeoRegion.DeepForest,forest);
            Blend(w,GeoRegion.Industrial,Math.Max(Math.Max(Corridor(x,z,WestFreight,11,31),.90f*Corridor(x,z,NorthFreight,10,25)),.92f*Corridor(x,z,EastFreight,12,31)));
            GeoFacility facility=GeoFacility.None;float strength=0,totalInfluence=0,canopyInfluence=0,pineInfluence=0;
            void Facility(GeoFacility f,float amount,float canopy,float pine)
            {
                if(amount>strength){facility=f;strength=amount;}
                totalInfluence+=amount;canopyInfluence+=amount*canopy;pineInfluence+=amount*pine;
            }
            Facility(GeoFacility.Airport,Ellipse(x,z,184,58,47,40),.08f,.07f);
            Facility(GeoFacility.WildlifePark,Corridor(x,z,ZooGreenway,9,26),.68f,.94f);
            Facility(GeoFacility.Medical,Math.Max(Corridor(x,z,HealthCorridor,13,32),Math.Max(.88f*Corridor(x,z,EastHealth,10,26),.88f*Corridor(x,z,NorthHealth,10,26))),.17f,.24f);
            Facility(GeoFacility.Research,Math.Max(Corridor(x,z,CordonCorridor,13,32),.90f*Corridor(x,z,CordonPerimeter,9,23)),.12f,.18f);
            Facility(GeoFacility.Military,Ellipse(x,z,FortAshfall.CenterX,FortAshfall.CenterZ,39,34),.12f,.30f);
            Facility(GeoFacility.Prison,Ellipse(x,z,30.5f,-72,22,19),.12f,.30f);
            Blend(w,GeoRegion.SpecialInfrastructure,strength);
            return new GeoSample(w,facility,strength,totalInfluence>0?canopyInfluence/totalInfluence:0,totalInfluence>0?pineInfluence/totalInfluence:0);
        }

        // DESIGN road hierarchy, not a replacement for actual County.RoadsX/Z
        // or native route planning. Every existing paved street remains intact.
        public static GeoRoad PlannedRoad(float x,float z)
        {
            var sample=Sample(x,z);
            float xv=500,zv=500;int xl=0,zl=0;
            foreach(int lane in County.RoadsX)if(Math.Abs(lane-x)<xv){xv=Math.Abs(lane-x);xl=lane;}
            foreach(int lane in County.RoadsZ)if(Math.Abs(lane-z)<zv){zv=Math.Abs(lane-z);zl=lane;}
            bool arterial=xv<=zv?(xl==8||xl==60||xl==-96||xl==150):(zl==30||zl==-30||zl==95||zl==-95);
            if(arterial)return GeoRoad.Arterial;
            if(sample.Weight(GeoRegion.Industrial)>=.48f)return GeoRoad.Freight;
            if(sample.FacilityInfluence>=.55f)return GeoRoad.FacilityAccess;
            if(sample.Development>=.73f)return GeoRoad.UrbanLocal;
            if(sample.Development>=.43f)return GeoRoad.ResidentialLocal;
            return sample.Development>=.18f?GeoRoad.VillageLocal:GeoRoad.RuralTrack;
        }
    }

    // Initial, explicit production metadata. Existing asset keys and geometry
    // are never changed here. More metadata can be added before placement is
    // enabled; an unknown profile does not receive implicit global permission.
    public enum GeoAssetRole { Cabin, Farm, DetachedHome, Apartment, LocalShop, LocalFood, LocalWorkshop, FreightDepot, Office, LocalCivic, PublicSafety, Utility, Medical, Airport, WildlifePark, Research, Military, Prison, Entertainment, StaffHousing }
    [Flags] public enum GeoRegionMask
    {
        None=0,Forest=1,Farmland=2,Village=4,Suburban=8,Urban=16,City=32,Industrial=64,Special=128
    }
    public sealed class GeoAssetProfile
    {
        public readonly string AssetId,Category,Height,Density,Style,EnvironmentTags,RoadAccess,Rarity,AllowedTransitions;
        public readonly GeoRegionMask Regions;
        public readonly GeoFacility Facility;
        public GeoAssetProfile(string id,GeoRegionMask regions,string height,string density,string style,string tags,string roads,string rarity,string transitions,GeoFacility facility=GeoFacility.None,string category="building")
        {AssetId=id;Regions=regions;Height=height;Density=density;Style=style;EnvironmentTags=tags;RoadAccess=roads;Rarity=rarity;AllowedTransitions=transitions;Facility=facility;Category=category;}
        public bool Allows(GeoRegion region)=>((int)Regions&(1<<(int)region))!=0;
        public float Compatibility(GeoSample sample)
        {
            float score=0;
            for(int i=0;i<8;i++)if(Allows((GeoRegion)i))score+=sample.Weight((GeoRegion)i);
            return score;
        }
    }
    public static class RegionalAssetMetadata
    {
        const GeoRegionMask Forest=GeoRegionMask.Forest, Farm=GeoRegionMask.Farmland,Village=GeoRegionMask.Village,
            Suburb=GeoRegionMask.Suburban,Urban=GeoRegionMask.Urban,City=GeoRegionMask.City,Industry=GeoRegionMask.Industrial,Special=GeoRegionMask.Special;
        public const float AcceptBlend=.28f;
        static readonly GeoAssetProfile[] profiles={
            new("cabins",Forest|Farm|Village,"low","low","timber/rustic","forest,farmland","track,gravel,local","common","forest-farm,farm-village"),
            new("farm-buildings",Forest|Farm|Village,"low","low","timber,brick","agricultural,forestry","track,gravel,local","common","forest-farm,farm-village"),
            new("detached-homes",Farm|Village|Suburb|Urban,"low","low-medium","brick,timber,plaster","garden,residential","local,collector","common","village-suburban,suburban-urban"),
            new("flat-apartment",Suburb|Urban|City,"low-medium","medium","masonry,mixed-use","residential","local,collector,arterial","common","suburban-urban,urban-centre"),
            new("local-shop",Village|Suburb|Urban|City,"low-medium","medium","storefront","mixed-use","local,collector,arterial","common","village-suburban,suburban-urban,urban-centre"),
            new("local-food",Village|Suburb|Urban|City|Industry,"low","medium","roadside,cafe","services","local,collector,arterial,freight","common","village-suburban,urban-industrial"),
            new("local-workshop",Farm|Village|Suburb|Urban|Industry|Special,"low","low-medium","garage,workshop","service","local,collector,freight,service","common","farm-village,suburban-industrial"),
            new("freight-depot",Industry|Special,"low","medium","industrial,masonry,steel","freight,logistics","freight,arterial,service","common","industrial-airport,industrial-suburban"),
            new("office",Suburb|Urban|City|Industry,"medium","medium-high","masonry,commercial","office","collector,arterial","common","urban-centre,industrial-office"),
            new("local-civic",Village|Suburb|Urban|City,"low-medium","medium","civic,local masonry","public","local,collector,arterial","uncommon","village-suburban,suburban-urban"),
            new("public-safety",Village|Suburb|Urban|City,"low-medium","medium","civic,fire/police","emergency","collector,arterial","rare","village-suburban,suburban-urban"),
            new("utility",Farm|Village|Suburb|Urban|City|Industry|Special,"low","low","functional","water,power,communications","local,freight,service","uncommon","all infrastructure transitions"),
            new("medical",Suburb|Urban|City|Special,"low-medium","medium-high","clinical","healthcare","collector,arterial,service","rare","urban-medical,suburban-medical"),
            new("airport",Special,"low","low","aviation,steel","airport,apron","arterial,service","landmark","airport-industrial",GeoFacility.Airport),
            new("wildlife-park",Special|Forest,"low","low","natural,visitor","wildlife,habitats","local,service","landmark","forest-wildlife",GeoFacility.WildlifePark),
            new("research",Special,"low","low","restricted","research,controlled","arterial,service","landmark","research-buffer",GeoFacility.Research),
            new("military",Special,"low","low","compound","evacuation,security","arterial,service","landmark","military-buffer",GeoFacility.Military),
            new("prison",Special,"low-medium","low","civic controlled","detention","arterial,service","landmark","prison-buffer",GeoFacility.Prison),
            new("entertainment",Urban|City,"medium","medium-high","civic commercial","mall,cinema","collector,arterial","rare","urban-centre"),
            new("staff-housing",Special|Suburb|Urban,"low-medium","medium","residential-service","medical staff","local,collector,service","uncommon","urban-medical",GeoFacility.Medical)
        };
        public static GeoAssetProfile Profile(GeoAssetRole role)=>profiles[(int)role];
        public static GeoAssetRole Role(Parcel p)
        {
            int id=p.below?.id??p.id;
            if(id is Parcel.AirportTerminal or Parcel.AirportCabin or Parcel.AirportCargo)return GeoAssetRole.Airport;
            if(id is Parcel.Zoo or Parcel.ZooAnnex)return GeoAssetRole.WildlifePark;
            if(p.MilitarySite)return GeoAssetRole.Military;
            if(id is Parcel.TestZone or Parcel.ObservationPost or Parcel.TestBunker or 13 or 14 or 15 or 16 or 17 or 18 or 98 or 99 or 100 or 101 or 180 or 181 or 182 or 183 or 184 or 185 or 288 or 289 or 290 or 291 or 320 or 321 or 322 or 323)return GeoAssetRole.Research;
            if(id==Parcel.Prison)return GeoAssetRole.Prison;
            if(id is Parcel.Police or Parcel.FireStation)return GeoAssetRole.PublicSafety;
            if(id is Parcel.School or 8 or 9 or 10 or 11 or 12 or 65 or 95 or 177 or 178 or 179 or 284 or 285)return GeoAssetRole.LocalCivic;
            if(id is Parcel.Cinema or Parcel.Mall)return GeoAssetRole.Entertainment;
            if(id is 163 or 330)return GeoAssetRole.StaffHousing;
            if(id is 73 or 197)return GeoAssetRole.Cabin;
            if(id==84)return GeoAssetRole.Utility;
            if(id is 49 or 50 or 51 or 52 or 53 or 54 or 88 or 118 or 119 or 120 or 121 or 160 or 161 or 162 or 164 or 165 or 218 or 268 or 269 or 270 or 271 or 328 or 329 or 331)return GeoAssetRole.Medical;
            if(id is 85 or 87 or 91 or 230 or 231)return GeoAssetRole.Utility;
            if(id is 1 or 5 or 90 or 92 or 93 or 170 or 171 or 172 or 261 or 280 or 281 or 283 or 301 or 303)return GeoAssetRole.Farm;
            return p.plan switch{
                Plan.Cabin=>GeoAssetRole.Cabin,Plan.Cottage or Plan.Duplex or Plan.Family=>GeoAssetRole.DetachedHome,
                Plan.Flat=>GeoAssetRole.Apartment,Plan.Shop=>GeoAssetRole.LocalShop,Plan.Diner=>GeoAssetRole.LocalFood,
                Plan.Garage=>GeoAssetRole.LocalWorkshop,Plan.Depot=>GeoAssetRole.FreightDepot,
                Plan.Office=>GeoAssetRole.Office,Plan.Ward=>GeoAssetRole.Medical,
                _=>throw new ArgumentOutOfRangeException("Unclassified parcel plan")
            };
        }
        // Only named legacy-service exceptions with a local contextual reason.
        // These are proposals for the master plan, not arbitrary global bypasses.
        public static string HistoricalException(int id)=>id switch
        {
            80=>"Starter home is a surviving original town house in the old core; preserve its story/save geometry.",
            81=>"Historic small-town timber workshop retained on the old core service street; not a heavy factory.",
            86=>"Original ranger service lodge survives as an old town office at the historic core.",
            _=>null
        };
        // Formal candidate gate for future weighted placement. No existing
        // parcel is moved or removed, and all exceptions require an authored reason.
        public static bool Compatible(GeoAssetProfile profile,GeoSample sample,string historicalException=null)
        {
            if(profile==null)return false;
            if(!string.IsNullOrWhiteSpace(historicalException))return true;
            return profile.Compatibility(sample)>=AcceptBlend&&
                (profile.Facility==GeoFacility.None||(sample.Facility==profile.Facility&&sample.FacilityInfluence>=.38f));
        }
    }
    public static class RegionalVisualMetadata
    {
        // First explicit visual profiles, all keys exist in the current art
        // catalog/renderer. Unlisted keys are pending classification.
        const GeoRegionMask All=(GeoRegionMask)255;
        const GeoRegionMask Rural=GeoRegionMask.Forest|GeoRegionMask.Farmland|GeoRegionMask.Village;
        const GeoRegionMask Town=GeoRegionMask.Village|GeoRegionMask.Suburban|GeoRegionMask.Urban|GeoRegionMask.City;
        static readonly Dictionary<string,GeoAssetProfile> visual=new(StringComparer.Ordinal)
        {
            {"pine_sapling_small",new("pine_sapling_small",Rural|GeoRegionMask.Special,"natural","low","tree","forest,screening","none","common","forest-farm,woodland-park",category:"vegetation")},
            {"grass_medium_01",new("grass_medium_01",All,"ground","low","vegetation","grass,overgrowth","none","common","all",category:"vegetation")},
            {"fern_02",new("fern_02",Rural|GeoRegionMask.Suburban|GeoRegionMask.Special,"ground","low","vegetation","shade,woodland","none","common","forest-farm,suburban-greenbelt",category:"vegetation")},
            {"weed_plant_02",new("weed_plant_02",All,"ground","low","vegetation","decay,overgrowth","none","common","all",category:"vegetation")},
            {"Street",new("Street",All,"ground","network","paved asphalt,urban sidewalk","transport","paved","common","legacy network only",category:"road")},
            {"Land",new("Land",All,"ground","continuous","flat grass tile","terrain","none","common","legacy base only",category:"terrain")},
            {"street_lamp_01",new("street_lamp_01",Town|GeoRegionMask.Industrial|GeoRegionMask.Special,"low","low-medium","municipal","paved streets","local,arterial","common","village-suburban,industrial",category:"infrastructure")},
            {"covered_car",new("covered_car",Town|GeoRegionMask.Industrial|GeoRegionMask.Special,"low","low","roadside","abandoned vehicle","local,arterial","common","village-suburban",category:"vehicle")},
            {"Shipping",new("Shipping",GeoRegionMask.Industrial|GeoRegionMask.Special,"low","medium","steel cargo","freight","freight,service","common","industrial-airport",category:"prop")},
            {"SchoolExteriorWall",new("SchoolExteriorWall",Town,"low-medium","medium","civic masonry","school","local,collector","rare","village-suburban",category:"architecture")},
            {"AirportTerminalFacade",new("AirportTerminalFacade",GeoRegionMask.Special,"low","low","aviation","airport","arterial,service","landmark","airport-industrial",GeoFacility.Airport,"architecture")},
            {"FortPrefabWall",new("FortPrefabWall",GeoRegionMask.Special,"low","low","compound","evacuation","service","landmark","military-buffer",GeoFacility.Military,"architecture")},
            {"MedicalExteriorWall",new("MedicalExteriorWall",Town|GeoRegionMask.Special,"low-medium","medium","clinical","hospital","arterial,service","rare","urban-medical",category:"architecture")},
            {"MallExteriorWall",new("MallExteriorWall",GeoRegionMask.Urban|GeoRegionMask.City,"medium","high","modern commercial","mall","arterial","rare","urban-centre",category:"architecture")},
            {"CinemaExteriorWall",new("CinemaExteriorWall",GeoRegionMask.Urban|GeoRegionMask.City|GeoRegionMask.Suburban,"medium","medium","civic commercial","cinema","collector,arterial","rare","suburban-urban",category:"architecture")},
            {"PoliceExteriorWall",new("PoliceExteriorWall",Town,"low-medium","medium","civic","police","collector,arterial","rare","village-suburban",category:"architecture")},
            {"FireExteriorWall",new("FireExteriorWall",Town,"low-medium","medium","civic industrial","fire station","collector,arterial","rare","village-suburban",category:"architecture")},
            {"BlackridgeExteriorWall",new("BlackridgeExteriorWall",GeoRegionMask.Special,"low-medium","low","controlled civic","prison","arterial,service","landmark","prison-buffer",GeoFacility.Prison,"architecture")}
        };
        public static bool TryProfile(string artKey,out GeoAssetProfile profile)
        {profile=null;return artKey!=null&&visual.TryGetValue(artKey,out profile);}
    }

    public static class RegionalVegetation
    {
        // Excludes the current rendered apron/runway/cargo frontage, not an
        // invented larger airport. Woodland authored trees are untouched.
        public static bool AirportApronClearance(float x,float z)=>x>=160&&x<=205&&z>=30&&z<=93;
        public static float PineRetention(float x,float z)
        {
            if(AirportApronClearance(x,z))return 0;
            var s=WorldGeography.Sample(x,z);
            float ax=Math.Max(0,Math.Max(160-x,x-205)),az=Math.Max(0,Math.Max(30-z,z-93));
            float apronBuffer=Math.Clamp((float)Math.Sqrt(ax*ax+az*az)/8,0,1);
            apronBuffer=apronBuffer*apronBuffer*(3-2*apronBuffer);
            return apronBuffer*Math.Clamp(s.Weight(GeoRegion.DeepForest)+s.Weight(GeoRegion.Farmland)*.76f+
                s.Weight(GeoRegion.Village)*.65f+s.Weight(GeoRegion.Suburban)*.57f+
                s.Weight(GeoRegion.UrbanResidential)*.34f+s.Weight(GeoRegion.CityCentre)*.18f+
                s.Weight(GeoRegion.Industrial)*.20f+s.Weight(GeoRegion.SpecialInfrastructure)*s.FacilityPineRetention,0,1);
        }
        public static bool KeepPine(float x,float z,int sampleKey)
        {
            // Separate stable coordinate hash means the original Landscape
            // random sequence, candidate positions, yaw and size are unchanged.
            uint hash=unchecked((uint)((int)Math.Round(x*10)*73856093)^
                (uint)((int)Math.Round(z*10)*19349663)^(uint)(sampleKey*83492791));
            hash^=hash>>16;hash*=0x7feb352d;hash^=hash>>15;hash*=0x846ca68b;hash^=hash>>16;
            return (hash&0xFFFFFF)/16777216f<PineRetention(x,z);
        }
    }

}
