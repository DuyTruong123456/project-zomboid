using System.IO;
using System;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class FieldArsenalTests
{
    [Serializable] sealed class Envelope {public int version;public string data;public bool ended;}
    [Test] public void NewWeaponsHaveDistinctPlayableEconomies()=>FieldArsenalChecks.Run();

    [Test] public void CurrentAndLegacyArsenalRoundTrip()
    {
        var game=new Expedition{rifleOwned=true,rifleDrawn=true,rifleRounds=3,rifleWear=18,rounds=2};
        game.bag.Add(Item.RifleAmmo,6);game.bag.Add(Item.SignalCharge,1);
        string path=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(path,game));
            var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.True(copy.RifleDrawn);Assert.AreEqual(3,copy.rifleRounds);
            Assert.AreEqual(18,copy.rifleWear);Assert.AreEqual(2,copy.rounds);
            Assert.AreEqual(6,copy.bag.Count(Item.RifleAmmo));Assert.AreEqual(1,copy.bag.Count(Item.SignalCharge));
            var legacy=new Expedition{pistolDrawn=true,rounds=4};
            Assert.True(SaveSlots.Write(path,legacy));
            var envelope=JsonUtility.FromJson<Envelope>(File.ReadAllText(path));
            envelope.data=Regex.Replace(envelope.data,",?\"(rifleOwned|rifleDrawn|rifleRounds|rifleWear)\":(?:true|false|[0-9]+)(?=,|})","").Replace("{,","{");
            StringAssert.DoesNotContain("\"rifleOwned\"",envelope.data);File.WriteAllText(path,JsonUtility.ToJson(envelope));
            copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.True(copy.pistolDrawn);Assert.False(copy.rifleOwned);Assert.AreEqual(4,copy.rounds);
            game.rifleRounds=5;Assert.True(SaveSlots.Write(path,game));Assert.IsNull(SaveSlots.Read(path));
        }
        finally{File.Delete(path);}
    }

    [Test] public void FieldArsenalArtCatalogContainsThreeNewModelIconPairs()
    {
        var catalog=Resources.Load<ItemCatalog>("Art/Catalog");
        Assert.NotNull(catalog);Assert.AreEqual(Pack.Labels.Length,catalog.icons.Length);
        foreach(var item in new[]{Item.Rifle,Item.RifleAmmo,Item.SignalCharge})
        {
            Assert.NotNull(catalog.icons[(int)item]);Assert.AreEqual(192,catalog.icons[(int)item].width);
            Assert.NotNull(Resources.Load<GameObject>("Art/Models/"+ItemCatalog.Models[(int)item]));
        }
    }
}
