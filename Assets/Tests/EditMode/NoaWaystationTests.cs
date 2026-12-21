using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class NoaWaystationTests
{
    static void At(Expedition g,float x,float z,int l=0){g.level=l;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static void Use(Expedition g,Fitting o,string act){At(g,o.X,o.Z-.65f,o.house.Level);g.Act(o,act);g.Progress();}
    static Fitting Ranger(Expedition g)=>g.ByKey(Reedwater.Cabin).Find(Fixture.Note);
    static Fitting Crew(Expedition g)=>g.ByKey(Foxglove.Hut).Find(Fixture.Note);
    static void Ring(Expedition g)=>At(g,Foxglove.RingX,Foxglove.RingZ+1.2f);
    static void Gather(Expedition g,int i)
    {
        var node=ForestGoods.All[i];bool reached=false;
        for(int n=0;n<12&&!reached;n++)
        {
            float a=n*.523599f;At(g,node.x+.65f*Mathf.Cos(a),node.z+.65f*Mathf.Sin(a));
            reached=!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,node.x,node.z)&&g.inside==null&&!g.ShoreWading&&
                g.ForestPrompt.Contains(node.Herb?"Gather forest herbs":"Recover trail boards");
        }
        Assert.True(reached);g.Step(0,0,false,false,true,.016f);Assert.True(g.ForestBusy);
        for(int n=0;n<100&&g.ForestBusy;n++){g.Step(0,0,false,false,false,.05f);g.Progress();}
        Assert.False(g.ForestNodeReady(i));
    }
    static Expedition Prepare()
    {
        var g=new Expedition{scares=false,silence=999,minutes=700};Assert.True(g.ChooseOrigin(SurvivorOrigin.ForestSurveyor));g.enemies.Clear();
        Use(g,Ranger(g),"Inspect");At(g,Reedwater.PierStart+.72f,Reedwater.Z);Gather(g,0);Assert.AreEqual(3,g.PersonalStoryStage);
        At(g,0,0);Assert.True(g.FilePersonalStory());Assert.False(g.NoaWaystationDiscovered);At(g,0,-6);g.DrawWater();
        Use(g,Ranger(g),"Inspect");Assert.True(g.NoaWaystationActive);Assert.True(g.TrackNoaWaystation());
        Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(Crew(g).X,x);Assert.AreEqual(Crew(g).Z,z);
        Use(g,Crew(g),"Inspect");Gather(g,3);Ring(g);Assert.AreEqual(2,g.bag.Count(Item.Wood));
        Assert.AreEqual("Campfire lit",g.TendFieldFire("Add fuel"));Assert.AreEqual(1,g.bag.Count(Item.Wood));Assert.Greater(g.noaWaystationFuelAt,0);return g;
    }
    [Test] public void ActualPaidCampfireWaterAndHistoricalReportPersist()
    {
        var g=Prepare();int water=g.bag.Count(Item.Water),raw=g.camp.jug;float time=g.MealNow;
        Assert.AreEqual("Travel water boiled",g.ExecuteCraft(CraftRecipeId.TravelWater));Assert.AreEqual(raw-1,g.camp.jug);Assert.AreEqual(water+1,g.bag.Count(Item.Water));
        Assert.AreEqual(time+10,g.MealNow,.01f);Assert.True(g.NoaWaterEvidence);Assert.False(g.NoaWaystationReady);
        Assert.AreEqual("Campfire out",g.TendFieldFire("Extinguish"));Use(g,Crew(g),"Inspect");Assert.True(g.NoaCanFileWater);Assert.False(g.NoaCanFileRest);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");try{
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.True(g.NoaCanFileWater);Assert.AreEqual(Expedition.NoaWaystationTracking,g.tracking);
            Assert.True(ObjectiveInbox.Build(g).Any(row=>row.Kind==ObjectiveInboxKind.NoaWaystation&&row.Tracked&&row.Status=="RETURN"));
            int pts=g.MissionSkillPoints;Assert.AreEqual("Water waystation report filed",g.FileNoaWaystation(true));Assert.AreEqual(pts,g.MissionSkillPoints);
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);Assert.AreEqual(Expedition.NoaWaystationWater,g.noaWaystationStatus);
            Assert.AreEqual("Trail waystation report already filed",g.FileNoaWaystation(true));
        }finally{File.Delete(path);}
    }
    [Test] public void ActualTimedTentRestAndCancellationDoNotInventWaterEvidence()
    {
        var g=Prepare();At(g,Foxglove.TentX,Foxglove.TentZ);g.Step(0,0,false,false,true,.05f);Assert.True(g.ForestRestWork);
        g.Step(1,0,false,false,false,.05f);Assert.False(g.ForestBusy);Assert.False(g.NoaRestEvidence);
        At(g,Foxglove.TentX,Foxglove.TentZ);float fatigue=g.fatigue;g.Step(0,0,false,false,true,.05f);
        for(int i=0;i<180&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
        Assert.True(g.NoaRestEvidence);Assert.False(g.NoaWaterEvidence);Assert.Greater(g.noaWaystationRestGain,0);Assert.Less(g.fatigue,fatigue);
        if(g.FieldFireLit){Ring(g);g.TendFieldFire("Extinguish");}Use(g,Crew(g),"Inspect");Assert.True(g.NoaCanFileRest);Assert.False(g.NoaCanFileWater);
        Assert.AreEqual("Rest waystation report filed",g.FileNoaWaystation(false));g.RestoreNoaWaystation();Assert.AreEqual(Expedition.NoaWaystationRest,g.noaWaystationStatus);
    }
    [Test] public void WaystationLabelsAreBilingualAndOldDataDefaultsUnheard()
    {
        var legacy=new Expedition();legacy.RestoreNoaWaystation();Assert.False(legacy.NoaWaystationDiscovered);
        foreach(string key in new[]{"The trail waystation","Inspect the Foxglove crew log","Fuel the Foxglove campfire with one plank","Boil water or complete a safe tent rest","Extinguish the Foxglove campfire before departure","File water waystation report","File rest waystation report","Water waystation report filed","Rest waystation report filed"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
