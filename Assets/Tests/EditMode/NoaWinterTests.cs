using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class NoaWinterTests
{
    [Test] public void NonWinterAndLegacyAreNotCredited()
    {
        var g=new Expedition();g.RestoreNoaWinter();Assert.False(g.NoaWinterDiscovered);Assert.False(g.NoaWinterFrost);
        Assert.False(g.TrackNoaWinter());Assert.AreEqual("Return safely to the ranger notebook",g.FileNoaWinter());
    }
    [Test] public void ActualWeatherDerivesFrostAndOriginalTrailPointsRemainDry()
    {
        var g=new Expedition();
        g.startChallenge=(int)StartChallenge.WinterArrival;
        for(int d=1;d<12&&!g.NoaWinterFrost;d++){g.day=d;g.minutes=355;}
        Assert.True(g.NoaWinterFrost);
        foreach(var p in Expedition.NoaWinterPosts){Assert.False(g.PondWet(p.x,p.z));Assert.Less(Reedwater.TrailGap(p.x,p.z),.01f);}
        g.minutes=700;Assert.False(g.NoaWinterFrost);
    }
    [Test] public void SavedSurveyReceiptSurvivesColdStartWithoutDuplicate()
    {
        // Deliberate save-schema fixture; actual traversal and proof are
        // exercised end to end in the model and standalone scenario.
        var g=new Expedition{minutes=700};Assert.True(g.ChooseOrigin(SurvivorOrigin.ForestSurveyor));
        g.personalStoryStage=Expedition.PersonalStoryEnd;
        g.noaWaystationStatus=Expedition.NoaWaystationWater;
        g.noaWaystationStartedAt=600;g.noaWaystationLogAt=610;g.noaWaystationFuelAt=620;g.noaWaystationWaterAt=630;g.noaWaystationFiledAt=640;
        g.noaWinterStatus=Expedition.NoaWinterFiled;g.noaWinterStartAt=650;g.noaWinterPreparedAt=660;g.noaWinterSurveyAt=680;g.noaWinterFiledAt=690;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");try
        {
            Assert.True(SaveSlots.Write(path,g));var read=SaveSlots.Read(path);Assert.NotNull(read);
            Assert.True(read.NoaWinterDiscovered&&read.NoaWinterSurveyed);Assert.AreEqual(0,read.tracking);
            Assert.AreEqual("Winter survey already filed",read.FileNoaWinter());
        }finally{File.Delete(path);}
    }
    [Test] public void WinterSurveyLabelsAreBilingual()
    {
        foreach(string k in new[]{"Before the thaw","Prepare winter trail flags","Wait for dry winter ground frost","Follow the next frosted trail bend","File winter survey","Winter survey filed"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
