using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class PondSurveyTests
{
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static void Walk(Expedition g,float x,float z)
    {
        for(int i=0;i<1800;i++)
        {
            float dx=x-g.X,dz=z-g.Z,mag=g.Range(x,z);
            if(mag<.09f){g.Plant();return;}
            g.Step((dx+dz)*.7071f/mag,(dz-dx)*.7071f/mag,false,false,false,1f/60);
        }
        Assert.Fail($"Physical route stalled toward {x},{z}");
    }
    static Expedition Open()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,Reedwater.PierEnd-.2f,Reedwater.Z);Assert.False(g.PondSurveyActive);
        At(g,0,0);g.Advance(180);Assert.GreaterOrEqual(g.pondLevel,Expedition.PondSurveyThreshold);Assert.False(g.PondSurveyActive);
        At(g,Reedwater.PierEnd-.2f,Reedwater.Z);Assert.True(g.PondSurveyActive);Assert.True(g.TrackPondSurvey());return g;
    }
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [Test] public void RainSwollenSurveyRealWalkAndPersistentMeasuredReport()
    {
        var g=Open();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Walk(g,(Expedition.PondSurveyInner+Expedition.PondSurveyOuter)/2,Reedwater.Z);g=RoundTrip(g,path);
            Assert.AreEqual(Expedition.PondSurveyOut,g.pondSurveyStatus);Assert.AreEqual(Expedition.PondSurveyTracking,g.tracking);
            Walk(g,Expedition.PondSurveyInner-.15f,Reedwater.Z);Assert.AreEqual(Expedition.PondSurveyOut,g.pondSurveyStatus,"partial saved leg cannot create credit");
            Walk(g,Reedwater.PierEnd-.2f,Reedwater.Z);Walk(g,Expedition.PondSurveyInner-.15f,Reedwater.Z);
            Assert.AreEqual(Expedition.PondSurveyBack,g.pondSurveyStatus);float reading=g.pondSurveyReading;
            g=RoundTrip(g,path);Assert.AreEqual(reading,g.pondSurveyReading,.001f);
            Walk(g,Reedwater.PierEnd-.2f,Reedwater.Z);Assert.AreEqual(Expedition.PondSurveyReport,g.pondSurveyStatus);
            Assert.False(g.PondSurveyReady);Walk(g,-124.9f,63);Walk(g,-120.8f,66);
            foreach(var p in Reedwater.Trails[1])Walk(g,p.x,p.z);
            Assert.True(g.PondSurveyReady);int points=g.MissionSkillPoints;
            Assert.AreEqual("Survey filed",g.FilePondSurvey());g=RoundTrip(g,path);
            Assert.AreEqual(Expedition.PondSurveyDone,g.pondSurveyStatus);Assert.AreEqual(reading,g.pondSurveyReading,.001f);
            Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual("Survey already filed",g.FilePondSurvey());
        }
        finally{File.Delete(path);}
    }
    [Test] public void RecedingWaterAndDiscontinuousTraversalCannotMeasure()
    {
        var g=Open();g.pondLevel=51;
        Walk(g,Expedition.PondSurveyInner-.15f,Reedwater.Z);Assert.AreEqual(Expedition.PondSurveyOut,g.pondSurveyStatus);Assert.Zero(g.pondSurveyReading);
        g.pondLevel=55;At(g,Reedwater.PierEnd-.2f,Reedwater.Z);
        Walk(g,(Expedition.PondSurveyInner+Expedition.PondSurveyOuter)/2,Reedwater.Z);
        At(g,Expedition.PondSurveyInner-.15f,Reedwater.Z);g.Step(0,0,false,false,false,.016f);
        Assert.AreEqual(Expedition.PondSurveyOut,g.pondSurveyStatus);Assert.Zero(g.pondSurveyReading);
    }
    [Test] public void SurveyLabelsAreBilingual()
    {
        foreach(string label in new[]{"Reedwater survey","REEDWATER SURVEY","Reedwater rose after rain; survey the boardwalk","Recorded water level","Survey filed","File survey"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
