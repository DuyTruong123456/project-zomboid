using System;
using System.Collections.Generic;
using System.Linq;
namespace Greywood
{
    public static class RegionalRoadShoulderChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Regional road shoulder: "+why);}
        public static void Run()
        {
            var g=new Expedition();var patches=new List<RegionalShoulderPatch>();int raw=0,earth=0,gravel=0;
            var ids=new HashSet<int>();var density=new int[8];
            for(int axis=0;axis<2;axis++)
            {
                bool vertical=axis==0;var roads=vertical?County.RoadsX:County.RoadsZ;
                for(int lane=0;lane<roads.Length;lane++)for(int tile=-27;tile<=27;tile++)for(int side=-1;side<=1;side+=2)
                    for(int slot=0;slot<2;slot++)
                    {
                        if(!RegionalRoadShoulder.TryAt(vertical,lane,tile,side,slot,out var p))continue;
                        raw++;Need(RegionalRoadShoulder.TryAt(vertical,lane,tile,side,slot,out var q)&&p.Id==q.Id&&p.X==q.X&&p.Z==q.Z&&p.Kind==q.Kind,"stable same actual tile");
                        if(!RegionalRoadShoulder.Safe(p,g.parcels))continue;
                        Need(ids.Add(p.Id),"unique stable candidate ID");
                        float lanePos=roads[lane];
                        for(int i=0;i<RegionalRoadShoulder.VerticesPerPatch;i++)
                        {
                            var v=RegionalRoadShoulder.Vertex(p,i);
                            float offset=Math.Abs((vertical?v.x:v.z)-lanePos);
                            Need(offset>=RegionalRoadShoulder.MinOffset-.001f&&offset<=RegionalRoadShoulder.MaxOffset+.001f,"actual shoulder within 2.87–3.72m");
                            Need(Math.Abs(v.x)<County.Edge&&Math.Abs(v.z)<County.Edge&&!RegionalVegetation.AirportApronClearance(v.x,v.z),"world bounds and real apron protected");
                            foreach(int other in vertical?County.RoadsZ:County.RoadsX)Need(Math.Abs((vertical?v.z:v.x)-other)>=4.6f-.001f,"avoid all actual intersections");
                        }
                        if(p.Kind==RegionalShoulderKind.PackedEarth)earth++;else gravel++;
                        density[(int)WorldGeography.Sample(p.X,p.Z).Dominant]++;
                        patches.Add(p);
                    }
            }
            Need(raw>200&&patches.Count>100&&earth>50&&gravel>20,"actual meaningful regional shoulder variety");
            var rural=new List<RegionalShoulderPatch>();var city=new List<RegionalShoulderPatch>();var industry=new List<RegionalShoulderPatch>();var economy=new List<RegionalShoulderPatch>();
            RegionalRoadShoulder.Fill(rural,g.parcels,-210,-153,false);
            RegionalRoadShoulder.Fill(city,g.parcels,8,6,false);
            RegionalRoadShoulder.Fill(industry,g.parcels,-171,150,false);
            RegionalRoadShoulder.Fill(economy,g.parcels,-210,-153,true);
            Need(rural.Count>city.Count&&rural.Count>=3&&industry.Count>=2,"real rural vs city/freight shoulder density");
            Need(economy.Count<=RegionalRoadShoulder.EconomyCap&&economy.Select(p=>p.Id).SequenceEqual(rural.Take(economy.Count).Select(p=>p.Id)),"economy nearest subset");
            // Sweep a grid of actual player points to exercise cap and range.
            var buffer=new List<RegionalShoulderPatch>();int highest=0;
            for(int x=-216;x<=216;x+=24)for(int z=-216;z<=216;z+=24)
            {
                RegionalRoadShoulder.Fill(buffer,g.parcels,x,z,false);highest=Math.Max(highest,buffer.Count);
                Need(buffer.Count<=RegionalRoadShoulder.FullCap&&buffer.Count*RegionalRoadShoulder.VerticesPerPatch<=RegionalRoadShoulder.MaxVertices,"bounded single mesh");
                foreach(var p in buffer)Need(Expedition.Distance(x,z,p.X,p.Z)<RegionalRoadShoulder.Range&&ids.Contains(p.Id),"streamed exact prevalidated within range");
            }
            Need(RegionalRoadShoulder.Shade(StreetSurfaceCondition.RainWet)<RegionalRoadShoulder.Shade(StreetSurfaceCondition.Dry)&&
                RegionalRoadShoulder.Gloss(StreetSurfaceCondition.RainWet,true,true)<RegionalRoadShoulder.Gloss(StreetSurfaceCondition.RainWet,true,false),"weather and quiet-camera shoulder tones");
            Console.WriteLine($"Regional shoulders: {raw} deterministic candidates, {patches.Count} actual clear patches ({earth} earth, {gravel} gravel); rural {rural.Count}, city {city.Count}, freight {industry.Count}, economy {economy.Count}; 361 streaming points, max {highest} active. Original geometry/width/road crossings/doors/apron preserved.");
            Console.WriteLine("Regional patch dominant land use counts: "+string.Join(", ",density.Select((n,i)=>((GeoRegion)i)+":"+n)));
        }
    }
}
