using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum MapFocusKind { Objective, FieldLead, Courier, Home, Camp, Landmark, Note }
    public readonly struct MapFocusEntry
    {
        public readonly MapFocusKind Kind;
        public readonly string Title;
        public readonly float X,Z;
        public readonly bool Localize;
        public MapFocusEntry(MapFocusKind kind,string title,float x,float z,bool localize=true)
        {Kind=kind;Title=title;X=x;Z=z;Localize=localize;}
        public string Category=>Kind switch
        {
            MapFocusKind.Objective=>"Current objective",MapFocusKind.FieldLead=>"Field lead",
            MapFocusKind.Courier=>"Courier",MapFocusKind.Home=>"Shelter",MapFocusKind.Camp=>"Camp",
            MapFocusKind.Note=>"Map note",_=>"Visited landmark"
        };
    }
    // A view-only index of the knowledge already represented by the county map.
    // These rows never create marks, visit entries, guide tracking or missions.
    public static class CountyMapIndex
    {
        public const int PageSize=4;
        public static int PageCount(int count)=>Math.Max(1,(Math.Max(0,count)+PageSize-1)/PageSize);
        public static int ClampPage(int page,int count)=>Math.Max(0,Math.Min(page,PageCount(count)-1));
        public static int First(int page,int count)=>ClampPage(page,count)*PageSize;
        public static int End(int page,int count)=>Math.Min(Math.Max(0,count),First(page,count)+PageSize);
        // The same visibility rule used to draw the existing courier route dots.
        public static bool CourierVisible(Expedition game,Resident courier)=>
            courier.courier.Active&&(game.transmitted||game.Range(courier.x,courier.z)<15);
        static readonly int[] LandmarkIds={
            Parcel.Mercy,Parcel.Police,Parcel.Market,Parcel.School,Parcel.Prison,Parcel.Mall,
            Parcel.Cinema,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.AirportCabin,Parcel.Zoo,
            Parcel.ObservationPost,Parcel.TestZone,Parcel.ZooAnnex,Parcel.TestBunker,
            Parcel.MilitaryCheckpoint,Parcel.MilitaryBarracks,Parcel.MilitaryAidStore,
            Reedwater.Cabin,Foxglove.Hut,RailYard.Id,OrchardTrade.House,Rainbreak.Lodge,DuskWatch.Cottage,
            81,82,83,84,85,86,87,88
        };
        public static List<MapFocusEntry> Build(Expedition game)
        {
            var rows=new List<MapFocusEntry>();
            if(game.Destination(out float x,out float z))
                rows.Add(new MapFocusEntry(MapFocusKind.Objective,game.Objective,x,z,!game.HasCustomPin));
            if(game.FieldLeadDestination(out x,out z))
                rows.Add(new MapFocusEntry(MapFocusKind.FieldLead,Expedition.FieldLeadName(game.ActiveFieldLead),x,z));
            foreach(var courier in game.camp.people)
                if(CourierVisible(game,courier))
                    rows.Add(new MapFocusEntry(MapFocusKind.Courier,courier.Name,courier.x,courier.z,false));
            rows.Add(new MapFocusEntry(MapFocusKind.Home,"Home",0,0));
            var places=new List<MapFocusEntry>();
            var claimed=new HashSet<int>();
            foreach(var camp in game.outposts)
                if(camp.claimed&&camp.house!=null)
                {
                    claimed.Add(camp.id);
                    places.Add(new MapFocusEntry(MapFocusKind.Camp,camp.Name,camp.GateX,camp.GateZ));
                }
            foreach(int id in LandmarkIds)
            {
                if(claimed.Contains(id))continue;
                var site=game.ByKey(id);
                if(site==null||!game.explored.Contains(site.zone))continue;
                // Match the historical map aliases for downtown/clinic discoveries.
                if(!game.visited.Contains(id)&&!(id==88&&game.visited.Contains(-1))&&
                    !(id>=81&&id<88&&game.visited.Contains(79-id)))continue;
                places.Add(new MapFocusEntry(MapFocusKind.Landmark,site.name,site.x,site.z));
            }
            if(game.visited.Contains(Reedwater.ForestVisit))
                places.Add(new MapFocusEntry(MapFocusKind.Landmark,"Alderbreak Forest",-137,82));
            if(game.visited.Contains(Reedwater.PondVisit))
                places.Add(new MapFocusEntry(MapFocusKind.Landmark,"Reedwater Pond",Reedwater.X,Reedwater.Z));
            for(int i=0;i<game.marks.Count;i++)
            {
                if(game.HasPin&&game.pin==i)continue; // Already the first objective row.
                var mark=game.marks[i];
                places.Add(new MapFocusEntry(MapFocusKind.Note,string.IsNullOrEmpty(mark.text)?"Map note":mark.text,
                    mark.x,mark.z,!mark.UserNamed||string.IsNullOrEmpty(mark.text)));
            }
            places.Sort((a,b)=>{
                int sort=game.Range(a.X,a.Z).CompareTo(game.Range(b.X,b.Z));
                if(sort!=0)return sort;
                sort=a.Kind.CompareTo(b.Kind);
                if(sort!=0)return sort;
                sort=string.CompareOrdinal(a.Title,b.Title);
                return sort!=0?sort:a.X.CompareTo(b.X);
            });
            rows.AddRange(places);return rows;
        }
    }
}
