using System;using System.Linq;using System.Globalization;using System.IO;using System.Collections.Generic;using Greywood;
class WorldGeoEvidence
{
 static void Main(string[] args){
  CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
  var g=new Expedition();var parcels=g.parcels.ToList();parcels.Add(g.shelter);
  using(var f=new StreamWriter(args[0]+"/zoned_parcels.tsv")){
   f.WriteLine("id\trole\tdominant\tfacility\tfacilityWeight\tcompatibility\tplannedRoad\tforest\tfarm\tvillage\tsuburb\turban\tcity\tindustry\tspecial");
   foreach(var p in parcels.OrderBy(p=>p.id)){var s=WorldGeography.Sample(p.x,p.z);var role=RegionalAssetMetadata.Role(p);var meta=RegionalAssetMetadata.Profile(role);
    f.WriteLine($"{p.id}\t{role}\t{s.Dominant}\t{s.Facility}\t{s.FacilityInfluence:F3}\t{meta.Compatibility(s):F3}\t{WorldGeography.PlannedRoad(p.x,p.z)}\t"+string.Join("\t",Enumerable.Range(0,8).Select(i=>s.Weight((GeoRegion)i).ToString("F3"))));
   }
  }
  using(var f=new StreamWriter(args[0]+"/findings.tsv")){
   f.WriteLine("severity\tcode\tparcelId\tmessage");
   foreach(var a in WorldGeographyValidation.Audit(parcels))f.WriteLine($"{a.Severity}\t{a.Code}\t{a.ParcelId}\t{a.Message}");
  }
  using(var f=new StreamWriter(args[0]+"/sample_grid.tsv")){
   f.WriteLine("x\tz\tforest\tfarm\tvillage\tsuburb\turban\tcity\tindustry\tspecial\tfacility\tcanopy\tdevelopment");
   for(int x=-238;x<=238;x+=4)for(int z=-238;z<=238;z+=4){var s=WorldGeography.Sample(x,z);f.WriteLine($"{x}\t{z}\t"+string.Join("\t",Enumerable.Range(0,8).Select(i=>s.Weight((GeoRegion)i).ToString("F4")))+$"\t{s.Facility}\t{s.Canopy:F4}\t{s.Development:F4}");}
  }
  // Exact DistrictView.Landscape random call sequence; count actual generic
  // pine candidates after original building clearance and retained subset.
  var rand=new Random(761);
  float Rand(float a,float b)=>a+(b-a)*(float)rand.NextDouble();
  int[] before=new int[8],after=new int[8],facilityBefore=new int[7],facilityAfter=new int[7];int apronBefore=0,apronAfter=0;
  void Candidate(float x,float z,float size,int key,float margin){
   if(!SceneryClearance.BuildingFree(g.parcels,x,z,margin))return;
   var s=WorldGeography.Sample(x,z);int r=(int)s.Dominant,facility=(int)s.Facility;
   bool keep=RegionalVegetation.KeepPine(x,z,key);
   before[r]++;facilityBefore[facility]++;if(keep){after[r]++;facilityAfter[facility]++;}
   if(RegionalVegetation.AirportApronClearance(x,z)){apronBefore++;if(keep)apronAfter++;}
  }
  for(int i=0;i<630;i++){
   float x=Rand(-237,237),z=Rand(-237,237);
   if(Math.Abs(x)<95&&Math.Abs(z)<95||Reedwater.InForest(x,z))continue;
   if(County.StreetDistance(x,z)<5||g.parcels.Exists(h=>Math.Abs(h.x-x)<h.w+2&&Math.Abs(h.z-z)<h.d+2))continue;
   if(i%2==0){float yaw=Rand(0,360),size=Rand(2.4f,5.8f);Candidate(x,z,size,i,Math.Max(2,.57f*size));}
  }
  for(int i=0;i<530;i++){
   float x=Rand(-30,30),z=Rand(-29,29);
   if(Math.Abs(x-8)<4)continue;
   if(Math.Abs(x)>25||Math.Abs(z)>23){
    if(i%2==0&&Math.Abs(x-8)>4&&Math.Abs(z)<26){float yaw=Rand(0,360),size=Rand(2.5f,5.7f);Candidate(x,z,size,1000+i,Math.Max(2,.57f*size));}
    continue;
   }
   if(Math.Abs(x-16*Math.Round(x/16))<4.35f&&Math.Abs(z-14*Math.Round(z/14))<4.35f)continue;
   string plant=i%7==0?"fern_02":i%2==0?"grass_medium_01":"weed_plant_02";
   float plantYaw=Rand(0,360),plantSize=plant=="fern_02"?Rand(.6f,1.4f):Rand(1.5f,3.4f);
   if(i%9==0&&Math.Abs(z)>5&&Math.Abs(x)>5){float yaw=Rand(0,360),size=Rand(1.45f,2.45f);Candidate(x,z,size,2000+i,Math.Max(1.15f,size*.57f));}
  }
  using(var f=new StreamWriter(args[0]+"/vegetation-evidence.tsv")){
   f.WriteLine("region\tbaseline\tretained");
   for(int i=0;i<8;i++)f.WriteLine($"{(GeoRegion)i}\t{before[i]}\t{after[i]}");
   f.WriteLine($"ALL\t{before.Sum()}\t{after.Sum()}");f.WriteLine($"APRON\t{apronBefore}\t{apronAfter}");
   for(int i=0;i<7;i++)f.WriteLine($"FACILITY:{(GeoFacility)i}\t{facilityBefore[i]}\t{facilityAfter[i]}");
  }
  WorldGeographyChecks.Run();
 }
}
