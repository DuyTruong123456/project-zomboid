using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class NoaWinterTests
{
    [Test] public void FourthWildlifeRecordRequiresCorrectOriginAndHistoricalDates()
    {
        var legacy=new Expedition{tracking=Expedition.NoaWildTracking,noaWildFirstAt=400,noaWildFirstX=-135,noaWildFirstZ=78};
        legacy.RestoreNoaWild();Assert.False(legacy.NoaWildDiscovered);Assert.Zero(legacy.tracking);
        var g=new Expedition{minutes=700};Assert.True(g.ChooseOrigin(SurvivorOrigin.ForestSurveyor));
        g.personalStoryStage=Expedition.PersonalStoryEnd;g.noaWaystationStatus=Expedition.NoaWaystationWater;
        g.noaWaystationStartedAt=600;g.noaWaystationLogAt=610;g.noaWaystationFuelAt=620;g.noaWaystationWaterAt=630;g.noaWaystationFiledAt=640;
        g.noaWinterStatus=Expedition.NoaWinterFiled;g.noaWinterStartAt=650;g.noaWinterPreparedAt=660;g.noaWinterSurveyAt=680;g.noaWinterFiledAt=690;
        // Intentional schema-only fixture; actual physical discovery exercised
        // independently by NoaWildChecks and the native story scenario.
        g.noaWildFirstAt=695;g.noaWildFirstX=-135;g.noaWildFirstZ=78;
        g.noaWildSecondAt=698;g.noaWildSecondX=-135.1f;g.noaWildSecondZ=78;g.noaWildFiledAt=699;
        g.RestoreNoaWild();Assert.True(g.NoaWildDiscovered);Assert.AreEqual(1,g.NoaWildObservations);Assert.False(g.NoaWildActive);
        foreach(var key in new[]{"Tracks in the silence","Distinct physical observations","File wildlife record","Wildlife record filed"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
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
