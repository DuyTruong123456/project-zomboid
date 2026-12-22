using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CountySeasonTests
{
    [Test] public void MixedOptionsPersistThroughActualSaveSlot()
    {
        var g=new Expedition{ambientPopulation=AmbientPopulation.Crowded};
        Assert.True(g.ChooseOrigin(SurvivorOrigin.ClinicAide));
        Assert.True(g.ChooseStartChallenge(StartChallenge.ScavengedHomes,123456,ArrivalClimate.Winter));
        string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(StartChallenge.ScavengedHomes,copy.StartPreset);Assert.AreEqual(123456,copy.scavengedLayoutCode);
            Assert.AreEqual(ArrivalClimate.Winter,copy.ExplicitClimate);Assert.AreEqual(AmbientPopulation.Crowded,copy.PopulationPreset);
            Assert.AreEqual("01/01",copy.CalendarDate.Numeric);Assert.AreEqual(1,copy.day);
            Assert.False(copy.ChooseStartChallenge(StartChallenge.Standard,0,ArrivalClimate.Spring));
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
    }
    [Test] public void RealRipeHarvestAgeSurvivesSave()
    {
        CountySeasonChecks.HarvestAgeChecks();var g=CountySeasonChecks.RipeGarden(out var plot);g.Advance(2880);
        string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(plot.ripeMinutes,copy.camp.At(0).ripeMinutes,.001f);Assert.AreEqual(1,copy.camp.At(0).HarvestLoss);
            copy.Advance(2880);Assert.AreEqual(2,copy.camp.At(0).HarvestLoss);
        }
        finally{System.IO.File.Delete(path);}
    }
    [Test] public void ActualDryWinterFrostClock(){CountySeasonChecks.FrostChecks();}
    [Test] public void DateWeatherAndExposure()=>CountySeasonChecks.Run();
    [Test] public void ActualPlantedGardenSeasonAndGrowthSurviveSaveSlots()
    {
        var g=new Expedition{day=136,minutes=1430,scares=false,silence=999};g.enemies.Clear();
        g.camp.claimed=true;g.camp.nextRaid=int.MaxValue;g.camp.seeds=4;
        var site=new Installation{kind=Facility.Garden,bay=0,soil=100,wet=65};g.camp.sites.Add(site);
        Assert.AreEqual("Planted Carrots",g.Tend(site,1,"Plant"));
        g.Advance(15);Assert.AreEqual(137,g.day);Assert.Greater(site.growth,0);
        string file=System.IO.Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            var plot=loaded.camp.At(0);Assert.NotNull(plot);
            Assert.AreEqual(site.growth,plot.growth);Assert.AreEqual(site.wet,plot.wet);
            Assert.AreEqual(g.GardenForecastHours(site,1),loaded.GardenForecastHours(plot,1),.001f);
            Assert.AreEqual(3,loaded.camp.seeds);Assert.AreEqual(CountySeason.Winter,loaded.CalendarDate.Season);
            g.Advance(35);loaded.Advance(35);
            Assert.AreEqual(site.growth,plot.growth,.000001f);Assert.AreEqual(site.wet,plot.wet,.001f);
        }
        finally{System.IO.File.Delete(file);}
    }
    [Test] public void ExistingSaveDayIsCalendarSource()
    {
        var g=new Expedition{day=137,minutes=61};
        string json=JsonUtility.ToJson(g);
        var restored=JsonUtility.FromJson<Expedition>(json);
        Assert.AreEqual("01/01",restored.CalendarDate.Numeric);
        Assert.AreEqual(2,restored.CalendarDate.Year);
        Assert.AreEqual(restored.Raining,g.Raining);
        Assert.AreEqual(CountySeason.Summer,JsonUtility.FromJson<Expedition>("{\"day\":1}").CalendarDate.Season);
    }
}
