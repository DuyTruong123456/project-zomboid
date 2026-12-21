using System;
namespace Greywood
{
    public static class MapRoadPlanChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Map route: "+why);}
        public static Expedition KnownHomeDetour()
        {
            var g=new Expedition{scares=false,silence=999,minutes=740,X=-7,Z=0,CameraX=-7,CameraZ=0};
            g.enemies.Clear();g.Refresh(true);g.Travel(0);g.Plant();g.explored.Clear();g.explored.Add(4);
            g.marks.Clear();g.marks.Add(new Mark{x=7,z=0,text="Rally point",labelKind=2});g.pin=0;
            return g;
        }
        public static void NoteCategories()
        {
            var g=new Expedition();g.marks.Clear();g.tracking=2;
            int visits=g.visited.Count,known=g.explored.Count,points=g.SkillPointsEarned;
            g.marks.Add(new Mark{x=16,z=-14,text="Dispatch • last fire crew call",labelKind=1,category=2});
            Need(g.marks[0].Category==MapNoteKind.Plain,"authored mark remains plain");
            int loot=g.AddMapNote(-16,8,"Clinic",MapNoteKind.Supplies),danger=g.AddMapNote(18,12,"Crowd",MapNoteKind.Risk),rest=g.AddMapNote(9,-17,"Shelter",MapNoteKind.Rest);
            Need(loot==1&&danger==2&&rest==3&&g.marks[rest].Category==MapNoteKind.Rest,"three independent note categories");
            Need(g.AddMapNote(float.NaN,1,"invalid",MapNoteKind.Risk)==-1&&g.AddMapNote(County.Edge+1,0,"outside",MapNoteKind.Rest)==-1&&g.AddMapNote(0,0,"invalid",(MapNoteKind)9)==-1,"reject malformed notes");
            var row=CountyMapIndex.Build(g).Find(r=>r.Title=="Clinic");
            Need(row.Kind==MapFocusKind.Note&&row.NoteKind==MapNoteKind.Supplies&&row.Category=="Supply note"&&!row.Localize,"actual index category and literal user text");
            Need(g.ToggleMapNote(rest)&&g.pin==rest&&g.Destination(out float x,out float z)&&x==9&&z==-17&&g.tracking==2,"tracking existing target behavior");
            Need(g.UpdateMapNote(danger,"Crowd cleared",MapNoteKind.Supplies)&&g.marks[danger].Category==MapNoteKind.Supplies,"update only selected note");
            Need(g.RemoveMapNote(loot)&&g.pin==rest-1&&g.marks[g.pin].text=="Shelter","deleting earlier note preserves tracked identity");
            Need(g.ToggleMapNote(g.pin)&&g.pin==-1&&g.tracking==2,"stop pin returns prior mission");
            while(g.marks.Count<64)Need(g.AddMapNote(0,0,"",MapNoteKind.Plain)>=0,"bounded existing mark capacity");
            Need(g.AddMapNote(0,0,"Full",MapNoteKind.Rest)==-1&&g.marks.Count==64&&g.visited.Count==visits&&g.explored.Count==known&&g.SkillPointsEarned==points,"no map knowledge or progression from notes");
            Console.WriteLine("Map categories: original authored/legacy notes, three independent markings, bounded input, literal names, index, tracked removal and no discovery passed");
        }
        public static void Run()
        {
            NoteCategories();var g=KnownHomeDetour();float x=g.X,z=g.Z,bag=g.bag.Load;int points=g.SkillPointsEarned,marks=g.marks.Count;
            var plan=g.PlanKnownRoute();
            Need(plan.Ready&&plan.Length>14.2f&&plan.Points.Length>=6,"actual obstacle detour around shelter: "+plan.Status);
            Need(plan.Points[0]==x&&plan.Points[1]==z&&plan.Points[plan.Points.Length-2]==7&&plan.Points[plan.Points.Length-1]==0,"exact outdoor endpoints");
            for(int i=2;i<plan.Points.Length;i+=2)
            {
                float a=plan.Points[i-2],b=plan.Points[i-1],c=plan.Points[i],d=plan.Points[i+1];
                Need(g.MapRouteKnown(a,b,c,d),"all segment intervals surveyed");
                for(int step=0;step<=100;step++)
                {
                    float t=step/100f;Need(!g.shelter.Contains(a+(c-a)*t,b+(d-b)*t),"real route avoids shelter footprint");
                }
            }
            Need(g.X==x&&g.Z==z&&g.bag.Load==bag&&g.SkillPointsEarned==points&&g.marks.Count==marks&&g.pin==0&&g.explored.Count==1,"planner is read-only");
            g.marks[0].x=0;g.marks[0].z=0;plan=g.PlanKnownRoute();
            Need(plan.Ready&&plan.OutsideTarget&&plan.Points[plan.Points.Length-2]==g.camp.GateX&&plan.Points[plan.Points.Length-1]==g.camp.GateZ,"interior target routes to real exterior approach");
            g.marks[0].x=60;g.marks[0].z=95;Need(!g.PlanKnownRoute().Ready&&g.PlanKnownRoute().Status=="Destination is not surveyed","unknown destination not revealed");
            g.explored.Clear();g.explored.Add(6);g.explored.Add(2);
            Need(!g.MapRouteKnown(-40,40,40,-40),"known endpoints don't imply known intervening district");
            g.X=0;g.Z=0;g.Refresh(true);Need(!g.PlanKnownRoute().Ready&&g.PlanKnownRoute().Status=="Step outside to plan","indoor player not routed through wall");
            Console.WriteLine("Map route: actual swept detour, surveyed intervals, interior approach, unknown refusal and read-only planning passed");
        }
    }
}
