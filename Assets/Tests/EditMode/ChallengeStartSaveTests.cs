using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ChallengeStartSaveTests
{
    [Serializable] sealed class LegacyWrapper {public int version=1;public string data;public bool ended;}
    [Test] public void ScavengedHomeActualStockRemainsFiniteAfterSave()
    {
        var g=new Expedition();Assert.True(g.ChooseOrigin(SurvivorOrigin.Morgan));Assert.True(g.ChooseStartChallenge(StartChallenge.ScavengedHomes));
        var f=g.ByKey(19).Find(Fixture.Fridge);int stock=f.state.stock;Assert.Greater(stock,0);
        string file=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try{Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);Assert.NotNull(copy);Assert.AreEqual(StartChallenge.ScavengedHomes,copy.StartPreset);Assert.AreEqual(stock,copy.ByKey(19).Find(Fixture.Fridge).state.stock);Assert.False(copy.ChooseStartChallenge(StartChallenge.ScavengedHomes));}
        finally{System.IO.File.Delete(file);}
    }
    [Test] public void LayoutCodeAndActualStockPersistWithoutReapplying()
    {
        var g=new Expedition();Assert.True(g.ChooseOrigin(SurvivorOrigin.Morgan));Assert.True(g.ChooseStartChallenge(StartChallenge.ScavengedHomes,123456));
        string file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);Assert.NotNull(copy);
            Assert.AreEqual(123456,copy.scavengedLayoutCode);
            foreach(var home in g.parcels)foreach(var fixture in home.items)
                Assert.AreEqual(fixture.state.stock,copy.ByKey(home.id).items.Find(f=>f.id==fixture.id).state.stock);
            Assert.False(copy.ChooseStartChallenge(StartChallenge.ScavengedHomes,654321));
            Assert.AreNotEqual("Layout code (0 = classic)",FieldLocalization.Translate("Layout code (0 = classic)",true));
            Assert.AreNotEqual("Shuffle",FieldLocalization.Translate("Shuffle",true));
            g.startChallenge=(int)StartChallenge.Standard;g.RestoreStartChallenge();Assert.AreEqual(0,g.scavengedLayoutCode);
        }
        finally{File.Delete(file);}
    }
    [Test] public void WinterArrivalPersistsAsClimateOnlyAndFirstNightIsPlayable()
    {
        CountySeasonChecks.WinterArrival();FirstNight.Play(StartChallenge.WinterArrival);
        var g=new Expedition();Assert.True(g.ChooseOrigin(SurvivorOrigin.Morgan));Assert.True(g.ChooseStartChallenge(StartChallenge.WinterArrival));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(StartChallenge.WinterArrival,copy.StartPreset);Assert.AreEqual(1,copy.day);
            Assert.AreEqual("01/01",copy.CalendarDate.Numeric);Assert.AreEqual(1,copy.CalendarDate.Year);Assert.AreEqual(g.Raining,copy.Raining);
            Assert.False(copy.ChooseStartChallenge(StartChallenge.Standard));
            Assert.AreNotEqual("Winter arrival",FieldLocalization.Translate("Winter arrival",true));
        }
        finally{File.Delete(path);}
    }
    [Test] public void SeasonalArrivalAlternatesPersistAndLegacyUnaffected()
    {
        CountySeasonChecks.OtherArrivals();
        foreach(var id in new[]{StartChallenge.AutumnArrival,StartChallenge.SpringArrival})
        {
            FirstNight.Play(id);var g=new Expedition();g.ChooseOrigin(SurvivorOrigin.Morgan);Assert.True(g.ChooseStartChallenge(id));string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
            try{Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(id,copy.StartPreset);Assert.AreEqual(g.CalendarDate.Numeric,copy.CalendarDate.Numeric);Assert.AreEqual(1,copy.CalendarDate.Year);Assert.False(copy.ChooseStartChallenge(StartChallenge.Standard));Assert.AreNotEqual(ChallengeStarts.Name(id),FieldLocalization.Translate(ChallengeStarts.Name(id),true));Assert.AreNotEqual(ChallengeStarts.Description(id),FieldLocalization.Translate(ChallengeStarts.Description(id),true));}
            finally{File.Delete(path);}
        }
    }
    [Test] public void ActualSaveReloadPreservesPresetAndConsumedResourcesAndMigratesLegacy()
    {
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            foreach(StartChallenge id in new[]{StartChallenge.Standard,StartChallenge.LeanSupplies,StartChallenge.ExhaustedArrival})
            {
                var g=new Expedition{scares=false};Assert.True(g.ChooseOrigin(SurvivorOrigin.ForestSurveyor));Assert.True(g.ChooseStartChallenge(id));
                g.Consume(Item.Water);g.Advance(15);int ammo=g.rounds,water=g.bag.Count(Item.Water);float thirst=g.thirst;
                Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
                Assert.AreEqual(id,copy.StartPreset);Assert.AreEqual(ammo,copy.rounds);
                Assert.AreEqual(water,copy.bag.Count(Item.Water));Assert.AreEqual(thirst,copy.thirst,.001f);
                Assert.False(copy.ChooseStartChallenge(StartChallenge.LeanSupplies));
            }
            var legacy=new Expedition();legacy.ChooseOrigin(SurvivorOrigin.ClinicAide);
            string old=JsonUtility.ToJson(legacy);
            foreach(string key in new[]{"startChallenge","startChallengeApplied"})
            {
                string field="\""+key+"\":(?:-?\\d+|true|false)";
                old=Regex.Replace(old,","+field+"|"+field+",","");
            }
            StringAssert.DoesNotContain("\"startChallenge\"",old);StringAssert.DoesNotContain("\"startChallengeApplied\"",old);
            File.WriteAllText(path,JsonUtility.ToJson(new LegacyWrapper{data=old}));
            var migrated=SaveSlots.Read(path);Assert.NotNull(migrated);Assert.AreEqual(StartChallenge.Standard,migrated.StartPreset);
            Assert.AreEqual(legacy.rounds,migrated.rounds);Assert.AreEqual(legacy.bag.Count(Item.Food),migrated.bag.Count(Item.Food));
            Assert.False(migrated.ChooseStartChallenge(StartChallenge.ExhaustedArrival));
        }
        finally{File.Delete(path);}
    }
    [Test] public void PresetLabelsAndExactPlayerDescriptionsAreBilingual()
    {
        foreach(StartChallenge id in new[]{StartChallenge.Standard,StartChallenge.LeanSupplies,StartChallenge.ExhaustedArrival})
        foreach(string label in new[]{ChallengeStarts.Name(id),ChallengeStarts.Description(id),"Challenge start"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
