using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class BatchCompatibilityTests
{
    [Serializable] sealed class OldRecord { public int version=1; public string data; public bool ended; }
    static string FileName()=>Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
    [Test] public void OriginalSaveWithoutNewFieldsPreservesTutorialAndEquipment()
    {
        var g=new Expedition{Kit=true,Done=true,rested=true,transmitted=true,pump=true,scares=false,rounds=2};
        g.enemies.Clear();g.bag.Add(Item.Water,2);g.bag.Add(Item.Parts,1);g.Progress();
        var json=JsonUtility.ToJson(g);var fields="storyReportFiled|rainMission|rainDeadline|rifleOwned|rifleDrawn|rifleRounds|rifleWear";
        json=Regex.Replace(json,"\\\"(?:"+fields+")\\\":(?:true|false|[0-9]+),", "");
        json=Regex.Replace(json,",\\\"(?:"+fields+")\\\":(?:true|false|[0-9]+)(?=})", "");
        Assert.False(json.Contains("\"rifleOwned\""));Assert.False(json.Contains("\"rainMission\""));
        var path=FileName();
        try
        {
            File.WriteAllText(path,JsonUtility.ToJson(new OldRecord{data=json}));
            var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);Assert.AreEqual(5,loaded.Stage);Assert.AreEqual(5,loaded.CampaignChapter);
            Assert.False(loaded.rifleOwned);Assert.AreEqual(2,loaded.rounds);Assert.AreEqual(g.bag.Count(Item.Water),loaded.bag.Count(Item.Water));
            Assert.AreEqual(g.bag.Count(Item.Parts),loaded.bag.Count(Item.Parts));Assert.IsFalse(loaded.storyReportFiled);Assert.AreEqual(0,loaded.rainMission);
        }
        finally{File.Delete(path);}
    }
    [Test] public void NewStoryAndArsenalPersistTogetherWithoutRewardDuplication()
    {
        var g=new Expedition{Kit=true,Done=true,rested=true,transmitted=true,pump=true,scares=false,rifleOwned=true,rifleDrawn=true,rifleRounds=3,rifleWear=12};
        g.enemies.Clear();g.dispatchBroadcast=g.fireCrewCall=true;g.freightManifestRead=true;g.storyReportFiled=true;g.surveyed.Add(Rainbreak.EventKey);g.rainMission=3;g.bag.Add(Item.RifleAmmo,2);g.bag.Add(Item.SignalCharge,1);
        g.locker.Add(Item.Fuel,2);g.locker.Add(Item.Kit,1);
        var path=FileName();
        try
        {
            Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);
            Assert.AreEqual(9,loaded.CampaignChapter);Assert.AreEqual(3,loaded.rainMission);Assert.False(loaded.FileNetworkReport());Assert.False(loaded.FileRainReport());
            Assert.True(loaded.RifleDrawn);Assert.AreEqual(3,loaded.rifleRounds);Assert.AreEqual(12,loaded.rifleWear);Assert.AreEqual(2,loaded.bag.Count(Item.RifleAmmo));Assert.AreEqual(1,loaded.bag.Count(Item.SignalCharge));
            Assert.AreEqual(2,loaded.locker.Count(Item.Fuel));Assert.AreEqual(1,loaded.locker.Count(Item.Kit));
        }
        finally{File.Delete(path);}
    }
}
