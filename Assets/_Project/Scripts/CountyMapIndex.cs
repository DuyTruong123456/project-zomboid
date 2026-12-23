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
        public readonly MapNoteKind NoteKind;
        public MapFocusEntry(MapFocusKind kind,string title,float x,float z,bool localize=true,MapNoteKind noteKind=MapNoteKind.Plain)
        {Kind=kind;Title=title;X=x;Z=z;Localize=localize;NoteKind=noteKind;}
        public string Category=>Kind switch
        {
            MapFocusKind.Objective=>"Current objective",MapFocusKind.FieldLead=>"Field lead",
            MapFocusKind.Courier=>"Courier",MapFocusKind.Home=>"Shelter",MapFocusKind.Camp=>"Camp",
            MapFocusKind.Note=>MapNoteCategory.Label(NoteKind),_=>"Visited landmark"
        };
    }
    public static class MapNoteCategory
    {
        public static bool Valid(MapNoteKind kind)=>(uint)kind<4;
        public static string Label(MapNoteKind kind)=>kind switch {MapNoteKind.Supplies=>"Supply note",MapNoteKind.Risk=>"Danger note",MapNoteKind.Rest=>"Rest note",_=>"Map note"};
        public static string Short(MapNoteKind kind)=>kind switch {MapNoteKind.Supplies=>"Loot pin",MapNoteKind.Risk=>"Risk pin",MapNoteKind.Rest=>"Rest pin",_=>"Plain pin"};
        public static int Ink(MapNoteKind kind)=>kind switch {MapNoteKind.Supplies=>0x276a80,MapNoteKind.Risk=>0xa53e25,MapNoteKind.Rest=>0x39713d,_=>0x983824};
        public static int Accent(MapNoteKind kind)=>kind switch {MapNoteKind.Supplies=>0x85d6e4,MapNoteKind.Risk=>0xe99575,MapNoteKind.Rest=>0x98c78e,_=>0xe7d6af};
    }
    public sealed partial class Expedition
    {
        static string NoteText(string text)=>string.IsNullOrEmpty(text)?"":text.Length>26?text.Substring(0,26):text;
        public int AddMapNote(float x,float z,string text,MapNoteKind kind)
        {
            if(marks.Count>=64||!(Math.Abs(x)<=County.Edge&&Math.Abs(z)<=County.Edge)||!MapNoteCategory.Valid(kind))return -1;
            marks.Add(new Mark{x=x,z=z,text=NoteText(text),labelKind=2,category=(int)kind});return marks.Count-1;
        }
        public bool UpdateMapNote(int index,string text,MapNoteKind kind)
        {
            if((uint)index>=marks.Count||!MapNoteCategory.Valid(kind))return false;
            var mark=marks[index];mark.text=NoteText(text);mark.labelKind=2;mark.category=(int)kind;return true;
        }
        public bool RemoveMapNote(int index)
        {
            if((uint)index>=marks.Count)return false;
            if(pin==index)pin=-1;else if(pin>index)pin--;marks.RemoveAt(index);return true;
        }
        public bool ToggleMapNote(int index)
        {
            if((uint)index>=marks.Count)return false;
            pin=pin==index?-1:index;return true;
        }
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
            Parcel.Cinema,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.AirportCabin,Parcel.AirportCargo,Parcel.Zoo,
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
                    mark.x,mark.z,!mark.UserNamed||string.IsNullOrEmpty(mark.text),mark.Category));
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
