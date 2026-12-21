using System;
using System.Linq;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using Greywood;
public sealed class CalderStationTests
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Calder station: "+why);}
    static void At(Expedition g,float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static void Use(Expedition g,Fitting o,string act)
    {
        // Find an actual interior interaction point, never stand inside the fixture.
        for(int i=0;i<16;i++)
        {
            float a=i*(float)Math.PI/8;
            At(g,o.X+1.15f*(float)Math.Cos(a),o.Z+1.15f*(float)Math.Sin(a),o.house.Level);
            if(o.house.Contains(g.X,g.Z)&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&o.house.Sight(g.X,g.Z,o.X,o.Z)){g.Act(o,act);g.Progress();return;}
        }
        throw new Exception("No actual reachable fixture "+o.label+" "+o.kind);
    }
    static void Take(Expedition g,Fitting o)
    {
        if(!o.state.open)Use(g,o,"Open");Use(g,o,"Search");
        for(int n=0;n<200&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
        Need(o.state.searched,"actual search "+o.house.id+" "+o.kind+" "+g.notice);int stock=o.state.stock;Use(g,o,"Take");Need(o.state.stock==stock-1,"actual finite stock");
    }
    public static Fitting Log(Expedition g)=>g.ByKey(Parcel.FireStation).Find(Fixture.Note);
    public static Fitting Ledger(Expedition g)=>g.ByKey(Parcel.FireTower).items.Find(o=>o.label=="Training ledger");
    public static Fitting Bay(Expedition g)=>g.ByKey(Parcel.FireStation).items.Find(o=>o.label=="Apparatus bay shutter");
    public static Fitting Window(Expedition g)=>g.ByKey(Parcel.FireStation).Find(Fixture.Window);
    public static Expedition First()
    {
        var g=new Expedition{scares=false,silence=999,minutes=700};Need(g.ChooseOrigin(SurvivorOrigin.FireResponder),"choose Calder");g.enemies.Clear();
        var h=g.ByKey(Parcel.FireStation);Use(g,Log(g),"Inspect");Need(g.fireCrewCall&&g.PersonalStoryStage==1,"actual dispatch");
        Use(g,h.Find(Fixture.Panel),"Switch on");Use(g,h.items.Find(o=>o.label=="Station water manifold"),"Charge water main");
        Need(g.fireWaterOnline&&g.PersonalStoryStage==2,"actual water main");
        Use(g,h.above.items.Find(o=>o.label=="Tower dormitory"),"Release");
        Take(g,h.above.items.Find(o=>o.label=="Rescue tools"));Need(g.PersonalStoryStage==3,"actual rescue tool recovery");
        At(g,0,0);Need(g.FilePersonalStory()&&!g.CalderStationDiscovered,"actual first report");
        Use(g,Log(g),"Inspect");Need(g.CalderStationActive&&g.TrackCalderStation(),"real second dispatch");
        var stair=h.Find(Fixture.Stairs);Need(g.Destination(out float x,out float z)&&x==stair.X&&z==stair.Z,"tower stair map");
        Need(ObjectiveInbox.Build(g).Any(row=>row.Kind==ObjectiveInboxKind.CalderStation&&row.Tracked&&!ObjectiveInbox.IsChronicle(row,g.CampaignChapter)),"personal inbox");
        Use(g,Ledger(g),"Inspect");Need(g.calderStationLedgerAt>0,"real tower training ledger");
        Take(g,g.ByKey(81).items.Find(o=>o.kind==Fixture.Cupboard&&o.loot==Item.Wood&&o.state.stock>0));Need(g.bag.Count(Item.Wood)>0,"real timber yard boards");
        return g;
    }
    public static Expedition Prepare()
    {
        var g=First();int before=g.bag.Count(Item.Wood);Use(g,Window(g),"Board");
        Need(g.CalderBoardEvidence&&g.bag.Count(Item.Wood)==before-1,"actual paid window board");
        var b=Bay(g);Use(g,b,"Open");Need(b.state.open&&!g.CalderBayEvidence,"actual open shutter only");
        Use(g,b,"Close");Need(!b.state.open&&g.CalderBayEvidence&&g.CalderStationReady,"actual close shutter");
        return g;
    }
    public static void File(Expedition g,bool access)
    {
        if(access)Use(g,Bay(g),"Open");
        At(g,0,0);Need(!g.CalderCanFileAccess&&!g.CalderCanFileShelter,"remote no report");
        Use(g,Log(g),"Inspect");g.enemies.Add(new Infected(19981,g.X+.6f,g.Z){level=Parcel.FireTower});
        Need(!g.CalderCanFileAccess&&!g.CalderCanFileShelter,"tower danger blocks report");g.enemies.Clear();
        Need(access?g.CalderCanFileAccess&&!g.CalderCanFileShelter:g.CalderCanFileShelter&&!g.CalderCanFileAccess,"matching actual bay position");
        int points=g.MissionSkillPoints;Need(g.FileCalderStation(access)==(access?"Accessible station report filed":"Secured station report filed")&&g.MissionSkillPoints==points&&g.tracking==0,"historical choice no reward");
        g.RestoreCalderStation();Need(g.calderStationStatus==(access?Expedition.CalderStationAccess:Expedition.CalderStationShelter)&&g.FileCalderStation(access)=="Station readiness report already filed","persistent no repeat");
    }
    [Test] public void ActualStationPreparationBothChoicesAndSave()
    {
        var g=Prepare();
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.True(g.CalderBoardEvidence&&g.CalderBayEvidence&&g.CalderStationReady);Assert.AreEqual(Expedition.CalderStationTracking,g.tracking);
            File(g,false);g=SaveSlots.Read(path);Assert.NotNull(g);File(g,true);
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.AreEqual(Expedition.CalderStationAccess,g.calderStationStatus);
        }finally{System.IO.File.Delete(path);}
    }
    [Test] public void DamagedWindowOrBayCannotBeReportedAndLegacyDefaults()
    {
        var g=Prepare();Use(g,Log(g),"Inspect");Assert.True(g.CalderCanFileShelter);
        Window(g).state.barricadeIntegrity=50;Assert.False(g.CalderCanFileShelter);
        Window(g).state.barricadeIntegrity=100;Bay(g).state.broken=true;Assert.False(g.CalderCanFileShelter);
        var old=new Expedition();old.RestoreCalderStation();Assert.False(old.CalderStationDiscovered);
    }
    [Test] public void StationReadinessLabelsBilingual()
    {
        foreach(string key in new[]{"The station after the fire","Inspect the tower training ledger","Secure the rear station window","Test both positions of the bay shutter","File the station readiness report","File secured station report","File accessible station report","Secured station report filed","Accessible station report filed"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
