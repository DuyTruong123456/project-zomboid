using System;
using System.Collections.Generic;
using System.Linq;
namespace Greywood
{
    public enum GeoSeverity { Critical, High, Medium, Low }
    public readonly struct GeoFinding
    {
        public readonly GeoSeverity Severity;
        public readonly string Code,Message;
        public readonly int ParcelId;
        public GeoFinding(GeoSeverity severity,string code,int id,string message)
        {Severity=severity;Code=code;ParcelId=id;Message=message;}
    }
    public static class WorldGeographyValidation
    {
        public static float StreetFootprintClearance(Parcel p)=>Math.Min(County.RoadsX.Min(x=>Math.Abs(x-p.x))-p.w,County.RoadsZ.Min(z=>Math.Abs(z-p.z))-p.d);
        public static List<GeoFinding> Audit(IReadOnlyList<Parcel> parcels)
        {
            var issues=new List<GeoFinding>();
            void Add(GeoSeverity level,string code,int id,string msg)=>issues.Add(new GeoFinding(level,code,id,msg));
            var ids=new HashSet<int>();
            foreach(var p in parcels)
            {
                if(!ids.Add(p.id))Add(GeoSeverity.Critical,"DUPLICATE_ID",p.id,"Duplicate persistent parcel key.");
                if(StreetFootprintClearance(p)<County.StreetHalfWidth-.01f)
                    Add(GeoSeverity.Critical,"STREET_FOOTPRINT",p.id,"Building footprint intrudes on actual street/sidewalk.");
                foreach(var q in parcels)
                    if(q.id>p.id&&Math.Abs(p.x-q.x)<p.w+q.w-.005f&&Math.Abs(p.z-q.z)<p.d+q.d-.005f)
                        Add(GeoSeverity.Critical,"PARCEL_OVERLAP",p.id,"Building overlaps parcel "+q.id+".");
                var sample=WorldGeography.Sample(p.x,p.z);var profile=RegionalAssetMetadata.Profile(RegionalAssetMetadata.Role(p));
                string historical=RegionalAssetMetadata.HistoricalException(p.id);
                if(historical!=null)Add(GeoSeverity.Low,"HISTORIC_EXCEPTION",p.id,historical+" Review actual exterior narrative.");
                if(!RegionalAssetMetadata.Compatible(profile,sample,historical))
                    Add(GeoSeverity.High,"REGION_COMPATIBILITY",p.id,profile.AssetId+" in "+sample.Dominant+" needs relocation, reclassification or authored exception.");
                var door=p.Find(Fixture.Door);
                if(door==null&&p.id is not (80 or 88))Add(GeoSeverity.High,"NO_PUBLIC_DOOR",p.id,"Missing model door; inspect alternate access.");
                else if(door!=null&&County.StreetDistance(door.X,door.Z)-County.StreetHalfWidth>17)
                    Add(GeoSeverity.Medium,"FRONTAGE_LINK",p.id,"Door lies >17m from nearest rendered sidewalk; review a believable access path (not a proof of inaccessibility).");
                if(p.id is 91 or 96 or 97 or 104 or 105)
                    Add(GeoSeverity.High,"NAMED_PLAN_MISMATCH",p.id,RegionalFacilityArchitecture.Supports(p)?"Purpose-specific visual envelope and service-floor proposal present; generic "+p.plan+" functional fixtures intentionally preserved, native visual + functional review required.":"Authored function/name does not match generic "+p.plan+" plan; preserve gameplay and redesign purpose-specific exterior/interior.");
                if(p.id is 95 or 116 or 230 or 231 or 232 or 233 or 234 or 235 or 236)
                    Add(GeoSeverity.Medium,"CONTEXT_REVIEW",p.id,"Inspect institutional/water-name context; no matching full-purpose exterior or mapped reservoir established.");
                if(p.id is 267 or 286 or 304 or 307)
                    Add(GeoSeverity.High,"REMOTE_FLATS",p.id,"Remote two-storey flats: explain historic worker/refuge housing and local access, or change the architecture with save migration.");
                if(p.id is 240 or 241 or 242 or 243 or 244 or 245 or 246)
                    Add(GeoSeverity.Low,"GENERIC_ADDRESS",p.id,"Generic South road name; plan a specific village role and environmental story.");
                if(RegionalAssetMetadata.Role(p)==GeoAssetRole.FreightDepot)
                    foreach(var q in parcels)
                        if(q.id!=p.id&&RegionalAssetMetadata.Role(q) is GeoAssetRole.DetachedHome or GeoAssetRole.Apartment &&
                           Expedition.Distance(p.x,p.z,q.x,q.z)<21)
                            Add(GeoSeverity.Medium,"INDUSTRY_HOUSING_EDGE",p.id,"Nearby residential parcel "+q.id+"; review worker-history context, street/buffer and service frontage.");
            }
            // Global findings have id 0. They describe current source evidence,
            // not invented assets or visual sign-off.
            Add(GeoSeverity.High,"UNIFORM_ROAD_NETWORK",0,"All 19 existing paved axes use the same Street module; target rural/local/arterial/freight/facility hierarchy is not built.");
            Add(GeoSeverity.High,"UNIFORM_TERRAIN",0,"49 repeating flat Land tiles; no hill/valley/river network or elevation-aware bridges authored beyond Reedwater pond/pier.");
            Add(GeoSeverity.High,"URBAN_SCALE_GAP",0,"No authored surface building above two storeys; urban residential/city density and services require future staged work.");
            Add(GeoSeverity.Medium,"VEGETATION_BLEND_GAP",0,"Outer random pine scattering and a separate Reedwater patch are not continuous land-use-aware vegetation.");
            Add(GeoSeverity.High,"AIRFIELD_SCALE_GAP",Parcel.AirportTerminal,"Actual apron and aircraft runway are strongly abbreviated; add dedicated access/perimeter/airfield context without moving gameplay keys.");
            return issues;
        }
    }
}
