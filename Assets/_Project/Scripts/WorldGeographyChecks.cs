using System;
using System.Collections.Generic;
using System.Linq;
namespace Greywood
{
    public static class WorldGeographyChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("World geography: "+why);}
        public static void Run()
        {
            var parcels=County.Generate();var shelter=County.Shelter();parcels.Add(shelter);
            Need(parcels.Count==222,"exact baseline footprint census");
            // Derivative/normalization tests over the full real county,
            // not just hand-chosen examples.
            for(int x=-240;x<=240;x+=4)for(int z=-240;z<=240;z+=4)
            {
                var s=WorldGeography.Sample(x,z);var east=WorldGeography.Sample(x+.1f,z);var north=WorldGeography.Sample(x,z+.1f);float sum=0;
                for(int i=0;i<8;i++)
                {
                    float w=s.Weight((GeoRegion)i);
                    Need(w>=0&&w<=1,"bounded region weight");
                    sum+=w;
                    if(x<240)Need(Math.Abs(w-east.Weight((GeoRegion)i))<.04f,"smooth east boundary");
                    if(z<240)Need(Math.Abs(w-north.Weight((GeoRegion)i))<.04f,"smooth north boundary");
                }
                Need(Math.Abs(sum-1)<.0001f,"partition of unity");
                Need(s.Canopy>=0&&s.Canopy<=1&&s.Development>=0&&s.Development<=1,"bounded descriptors");
                if(x<240)Need(Math.Abs(s.Canopy-east.Canopy)<.04f&&
                    Math.Abs(RegionalVegetation.PineRetention(x,z)-RegionalVegetation.PineRetention(x+.1f,z))<.04f,"continuous canopy and pine retention east");
                if(z<240)Need(Math.Abs(s.Canopy-north.Canopy)<.04f&&
                    Math.Abs(RegionalVegetation.PineRetention(x,z)-RegionalVegetation.PineRetention(x,z+.1f))<.04f,"continuous canopy and pine retention north");
            }
            Need(WorldGeography.Sample(-135,63).Weight(GeoRegion.DeepForest)>.65f,"Reedwater forest identity");
            Need(WorldGeography.Sample(55,0).Dominant==GeoRegion.CityCentre,"market centre");
            Need(WorldGeography.Sample(-65,0).Dominant==GeoRegion.UrbanResidential,"Ash terraces urban residence");
            Need(WorldGeography.Sample(-174,124).Weight(GeoRegion.Industrial)>.75f,"freight yard identity");
            Need(WorldGeography.Sample(184,43).Facility==GeoFacility.Airport&&WorldGeography.Sample(184,43).FacilityInfluence>.75f,"airport dedicated zone");
            Need(WorldGeography.Sample(138,-138).Facility==GeoFacility.Research,"research corridor");
            Need(WorldGeography.Sample(-180,-69).Facility==GeoFacility.Military,"military compound");
            Need(WorldGeography.Sample(-74,130).Facility==GeoFacility.WildlifePark,"wildlife park");
            Need(WorldGeography.Sample(46,42).Facility==GeoFacility.Medical,"medical corridor");
            var airport=RegionalAssetMetadata.Profile(GeoAssetRole.Airport);
            Need(!RegionalAssetMetadata.Compatible(airport,WorldGeography.Sample(-135,63))&&RegionalAssetMetadata.Compatible(airport,WorldGeography.Sample(184,43)),
                "airport rejected in remote forest, permitted on actual dedicated site");
            var apartment=RegionalAssetMetadata.Profile(GeoAssetRole.Apartment);
            Need(!RegionalAssetMetadata.Compatible(apartment,WorldGeography.Sample(-170,-150))&&RegionalAssetMetadata.Compatible(apartment,WorldGeography.Sample(-65,0)),
                "dense residential disallowed in forest");
            Need(RegionalAssetMetadata.Compatible(apartment,WorldGeography.Sample(-170,-150),"historic documented forestry workers' flats"),
                "explicit authored exception path");
            Need(!RegionalAssetMetadata.Compatible(null,WorldGeography.Sample(55,0),"unknown")&&
                !RegionalVisualMetadata.TryProfile("UnregisteredAsset",out _)&&RegionalVisualMetadata.TryProfile("Street",out _),"no silent unknown fallback");
            // Explicit generated failure injection, no mutation of County's actual lots.
            var fake=new Parcel{id=99999,x=8,z=0,w=4,d=4,name="Misplaced test",plan=Plan.Flat};
            var copy=new List<Parcel>(parcels){fake};Need(WorldGeographyValidation.Audit(copy).Any(f=>f.ParcelId==fake.id&&f.Code=="STREET_FOOTPRINT"&&f.Severity==GeoSeverity.Critical),"geometry critical injection");
            var real=WorldGeographyValidation.Audit(parcels);
            Need(!real.Any(f=>f.Severity==GeoSeverity.Critical),"no real critical footprint findings");
            foreach(int id in new[]{91,96,97,104,105})Need(real.Any(f=>f.ParcelId==id&&f.Code=="NAMED_PLAN_MISMATCH"),"record observed mismatch "+id);
            // Inventory and visual planning remain read-only; re-generation
            // must have exactly the same model coordinates and stable keys.
            var again=County.Generate();again.Add(County.Shelter());Need(again.Count==parcels.Count,"same parcel count");
            for(int i=0;i<again.Count;i++)
            {
                var a=parcels[i];var b=again[i];
                Need(a.id==b.id&&a.x==b.x&&a.z==b.z&&a.w==b.w&&a.d==b.d&&a.items.Count==b.items.Count&&a.above?.id==b.above?.id,"stable authored world");
            }
            Need(RegionalVegetation.PineRetention(-135,63)>RegionalVegetation.PineRetention(55,0)&&
                RegionalVegetation.PineRetention(-135,63)>RegionalVegetation.PineRetention(-174,124),"forest canopy retained over city/industrial");
            for(int x=160;x<=205;x+=5)for(int z=30;z<=93;z+=5)
                for(int k=0;k<10;k++)Need(!RegionalVegetation.KeepPine(x,z,k),"airfield apron clearance");
            Need(Reedwater.Trees.Length==75,"authored woodland tree geometry remains");
            Console.WriteLine("World geography: 14,641 full-map samples, bounded continuous fields, actual landmarks, compatible/invalid profiles, critical injection, 222 stable footprints, pine zoning and preserved 75 authored trees passed.");
        }
    }
}
