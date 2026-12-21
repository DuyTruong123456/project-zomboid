using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResponseEngineTests
{
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.65f);g.Act(o,action);}
    static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();
        g.camp.claimed=true;g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var station=g.ByKey(Parcel.FireStation);var tower=station.above;
        Use(g,station.Find(Fixture.Note),"Inspect");Use(g,station.Find(Fixture.Panel),"Switch on");Use(g,station.items.Find(o=>o.label==Parcel.WaterManifold),"Charge water main");
        Use(g,tower.items.Find(o=>o.label==Parcel.Dormitory),"Release");
        At(g,0,station.x,station.z);g.Establish();var home=g.Current;home.nextRaid=99;Assert.AreEqual(Parcel.FireStation,home.id);
        var p=g.ResponseMateo;At(g,p.level,p.x,p.z-.35f);g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));
        g.Recruit(p,"Follow");p.level=0;p.x=home.GateX;p.z=home.GateZ;At(g,0,home.GateX,home.GateZ);
        for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);At(g,0,p.x+.7f,p.z);Assert.True(g.ResponseEngineActive);return g;
    }
    static void Repair(Expedition g)
    {
        var v=g.ResponseEngine;Assert.True(g.TrackResponseEngine());
        var tools=g.ByKey(Parcel.FireTower).items.Find(o=>o.label=="Rescue tools");
        Use(g,tools,"Open");Use(g,tools,"Search");g.Travel(4);Use(g,tools,"Take");
        At(g,0,v.x+1.83f,v.z+.22f);int slot=Array.IndexOf(v.trunk.ids,(int)Item.Parts);
        Assert.AreEqual("Took Scrap",g.Cargo(v,true,slot));Assert.AreEqual("Took Scrap",g.Cargo(v,true,slot));
        StringAssert.Contains("serviced",g.Service(v,"Fix",0));Assert.AreEqual(56,v.parts[0]);Assert.AreEqual(2,g.ResponseEngineStep);
    }
    static Expedition RoundTrip(string path,Expedition g)
    {Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void ActualMeasuredRoadTestAndOneTimeReportPersistThroughSaves()
    {
        var g=Rescue();Repair(g);var v=g.ResponseEngine;Assert.True(g.Board(v));
        for(int i=0;i<25;i++)g.Drive(0,0,false,.0333f);g.Ignition();
        for(int i=0;i<300&&g.responseEngineDriven<3;i++)g.Drive(-1,0,false,.05f);
        Assert.GreaterOrEqual(g.responseEngineDriven,3);Assert.Less(g.responseEngineDriven,8);
        float measured=g.responseEngineDriven;string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);v=g.ResponseEngine;Assert.AreEqual(measured,g.responseEngineDriven,.001f);Assert.AreEqual(Expedition.ResponseEngineTracking,g.tracking);
            Assert.AreEqual(Expedition.FireEngineId,g.driver);
            for(int i=0;i<300&&g.responseEngineDriven<8;i++)g.Drive(-1,0,false,.05f);
            Assert.AreEqual(8,g.responseEngineDriven,.001f);
            for(int i=0;i<120&&Math.Abs(v.speed)>.2f;i++)g.Drive(0,0,true,.05f);
            Assert.True(g.Disembark());for(int i=0;i<30&&g.boarding!=0;i++)g.Step(0,0,false,false,false,.0333f);
            Assert.True(g.ResponseEngineReady);
            var p=g.ResponseMateo;At(g,0,p.x+.7f,p.z);int points=g.MissionSkillPoints,bond=p.RelationshipLevel;
            Assert.AreEqual("Engine report filed",g.FileResponseEngine());
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.ResponseFiled,g.responseEngineStatus);Assert.AreEqual(Parcel.FireStation,g.responseEngineBase);
            Assert.AreEqual(8,g.responseEngineDriven,.001f);Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual(bond,g.ResponseMateo.RelationshipLevel);
            Assert.True(g.ResponseEngine.owned);Assert.AreEqual("Engine report already filed",g.FileResponseEngine());
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord{public int version=1;public string data;public bool ended;}
    [Test] public void LegacyRepairedTruckNeedsRealNewTestAndDestroyedTruckCloses()
    {
        var g=Rescue();Repair(g);g.tracking=0;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:responseEngineStatus|responseEngineBase|responseEngineDriven)\\\":-?[0-9.]+","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.AreEqual(56,g.ResponseEngine.parts[0]);Assert.AreEqual(0,g.responseEngineDriven);Assert.False(g.ResponseEngineActive);
            var p=g.ResponseMateo;At(g,0,p.x+.7f,p.z);Assert.True(g.ResponseEngineActive);Assert.AreEqual(2,g.ResponseEngineStep);
            g.ResponseEngine.parts[6]=0;g.Progress();Assert.AreEqual(Expedition.ResponseLost,g.responseEngineStatus);Assert.False(g.ResponseEngineActive);
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.ResponseLost,g.responseEngineStatus);Assert.True(g.ResponseEngine.Ruined);
        }
        finally{File.Delete(path);}
    }
    [Test] public void MateoResponseLabelsAndProperNamesAreBilingual()
    {
        foreach(string label in new[]{"Mateo's response engine","MATEO'S RESPONSE ENGINE","Mateo asks to restore the original fire engine","Test-drive the fire engine","Road test","Fire engine returned and tested • Greywood","Engine report filed"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
        StringAssert.EndsWith("Greywood",FieldLocalization.Translate("Fire engine returned and tested • Greywood",true));
    }
}
