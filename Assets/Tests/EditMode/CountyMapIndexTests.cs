using System.Linq;
using Greywood;
using NUnit.Framework;

public sealed class CountyMapIndexTests
{
    static void Visit(Expedition g,Parcel site)
    {
        g.X=g.CameraX=site.x;g.Z=g.CameraZ=site.z-site.d-1.25f;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();
    }

    [Test] public void NewMapShowsOnlyExistingObjectiveAndHomeThenActualVisitedLandmarks()
    {
        var g=new Expedition{scares=false,silence=999};var rows=CountyMapIndex.Build(g);
        Assert.AreEqual(2,rows.Count);
        Assert.AreEqual(MapFocusKind.Objective,rows[0].Kind);
        Assert.AreEqual(14f,rows[0].X);
        Assert.AreEqual(MapFocusKind.Home,rows[1].Kind);
        var hospital=g.ByKey(Parcel.Mercy);
        // Revealing the district alone never publishes hospital discovery.
        g.explored.Add(hospital.zone);
        rows=CountyMapIndex.Build(g);
        Assert.False(rows.Any(r=>r.Kind==MapFocusKind.Landmark&&r.Title==hospital.name));
        Visit(g,hospital);Assert.True(g.visited.Contains(hospital.id));
        rows=CountyMapIndex.Build(g);
        Assert.True(rows.Any(r=>r.Kind==MapFocusKind.Landmark&&r.Title==hospital.name&&r.X==hospital.x&&r.Z==hospital.z));
        var prison=g.ByKey(Parcel.Prison);
        Assert.False(g.visited.Contains(prison.id));
        Assert.False(rows.Any(r=>r.Kind==MapFocusKind.Landmark&&r.Title==prison.name));
        var known=rows.Where(r=>r.Kind==MapFocusKind.Landmark||r.Kind==MapFocusKind.Note||r.Kind==MapFocusKind.Camp).ToArray();
        for(int i=1;i<known.Length;i++)
            Assert.GreaterOrEqual(g.Range(known[i].X,known[i].Z),g.Range(known[i-1].X,known[i-1].Z));
    }

    [Test] public void CurrentTargetAndAuthoredNoteAndCustomNameRetainOriginalSemantics()
    {
        var g=new Expedition();g.tracking=2;
        g.marks.Add(new Mark{text="Shelter",x=30,z=-50,labelKind=2});
        g.marks.Add(new Mark{text="Memorial list • fire crew trajectory",x=16,z=-14,labelKind=1});
        g.pin=0;
        var rows=CountyMapIndex.Build(g);
        Assert.AreEqual(MapFocusKind.Objective,rows[0].Kind);Assert.AreEqual("Shelter",rows[0].Title);
        Assert.False(rows[0].Localize);Assert.AreEqual(30f,rows[0].X);Assert.AreEqual(-50f,rows[0].Z);
        Assert.AreEqual(1,rows.Count(r=>r.Title=="Shelter"),"active pin not duplicated in index");
        Assert.True(rows.Any(r=>r.Kind==MapFocusKind.Note&&r.Localize&&r.Title.Contains("Memorial list")));
        int known=g.visited.Count,explored=g.explored.Count,marks=g.marks.Count,entries=g.entries.Count,points=g.SkillPointsEarned;
        CountyMapIndex.Build(g);CountyMapIndex.Build(g);
        Assert.AreEqual(0,g.pin);Assert.AreEqual(2,g.tracking);Assert.False(g.HasGuide);
        Assert.AreEqual(known,g.visited.Count);Assert.AreEqual(explored,g.explored.Count);
        Assert.AreEqual(marks,g.marks.Count);Assert.AreEqual(entries,g.entries.Count);Assert.AreEqual(points,g.SkillPointsEarned);
        g.pin=-1;rows=CountyMapIndex.Build(g);
        Assert.False(rows.Any(r=>r.Kind==MapFocusKind.Objective));
        Assert.True(rows.Any(r=>r.Kind==MapFocusKind.Note&&!r.Localize&&r.Title=="Shelter"));
    }

    [Test] public void RemoteCourierIsInvisibleWithoutTransmissionAndVisibleOnlyUnderExistingRule()
    {
        var g=new Expedition();
        var p=g.camp.people[0];p.x=90;p.z=95;
        p.courier.route=new[]{90f,95f,95f,95f};
        Assert.False(CountyMapIndex.CourierVisible(g,p));
        Assert.False(CountyMapIndex.Build(g).Any(r=>r.Kind==MapFocusKind.Courier));
        g.transmitted=true;
        var row=CountyMapIndex.Build(g).Single(r=>r.Kind==MapFocusKind.Courier);
        Assert.AreEqual(p.Name,row.Title);Assert.False(row.Localize);Assert.AreEqual(90f,row.X);
        g.transmitted=false;p.x=3;p.z=4;
        Assert.True(CountyMapIndex.CourierVisible(g,p));
        Assert.True(CountyMapIndex.Build(g).Any(r=>r.Kind==MapFocusKind.Courier));
        p.courier.Clear();
        Assert.False(CountyMapIndex.Build(g).Any(r=>r.Kind==MapFocusKind.Courier));
    }

    [Test] public void ActualLeadAndPagingShowAllKnownRowsWithoutChangingTrackedMission()
    {
        var g=new Expedition{Kit=true,Done=true,scares=false,silence=999};g.tracking=1;
        Assert.True(g.StartFieldLead(Expedition.RangerLead));
        var rows=CountyMapIndex.Build(g);
        Assert.True(g.FieldLeadDestination(out float x,out float z));
        Assert.True(rows.Any(r=>r.Kind==MapFocusKind.FieldLead&&r.X==x&&r.Z==z));
        Assert.AreEqual(1,g.tracking);
        for(int i=0;i<21;i++)g.marks.Add(new Mark{text="Custom "+i,x=i,z=0,labelKind=2});
        rows=CountyMapIndex.Build(g);
        int index=0;
        for(int page=0;page<CountyMapIndex.PageCount(rows.Count);page++)
        {
            Assert.AreEqual(index,CountyMapIndex.First(page,rows.Count));
            for(;index<CountyMapIndex.End(page,rows.Count);index++)Assert.NotNull(rows[index].Title);
        }
        Assert.AreEqual(rows.Count,index);
        Assert.AreEqual(0,CountyMapIndex.First(9,0));Assert.AreEqual(0,CountyMapIndex.End(9,0));
        Assert.AreEqual(0,CountyMapIndex.ClampPage(-5,12));Assert.AreEqual(1,CountyMapIndex.ClampPage(9,5));
    }

    [Test] public void TypedNotesPersistAndLegacyLabelsStayNeutral()
    {
        MapRoadPlanChecks.NoteCategories();var g=new Expedition();
        g.marks.Add(new Mark{x=2,z=3,text="Old note",labelKind=0});
        int i=g.AddMapNote(4,5,"Clinic",MapNoteKind.Supplies);g.ToggleMapNote(i);
        string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"greywood-map-notes-"+System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(MapNoteKind.Plain,copy.marks[i-1].Category);Assert.AreEqual(MapNoteKind.Supplies,copy.marks[i].Category);
            Assert.AreEqual(i,copy.pin);Assert.AreEqual("Clinic",copy.Objective);Assert.True(copy.HasCustomPin);
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
        foreach(var k in new[]{MapNoteKind.Supplies,MapNoteKind.Risk,MapNoteKind.Rest})
        {
            Assert.AreNotEqual(MapNoteCategory.Label(k),FieldLocalization.Translate(MapNoteCategory.Label(k),true));
            Assert.AreNotEqual(MapNoteCategory.Short(k),FieldLocalization.Translate(MapNoteCategory.Short(k),true));
        }
    }

    [Test] public void SidebarLabelsAreVietnameseAndUserNamesRemainRaw()
    {
        foreach(string text in new[]{"Known places","Current objective","Field lead","Visited landmark","Map note","Choose a place to center the map."})
        {
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true));
            Assert.AreEqual(text,FieldLocalization.Translate(text,false));
        }
        Assert.AreEqual("Nơi đã biết",FieldLocalization.Translate("Known places",true));
    }
}
