using System;
using System.IO;
using Greywood;
using NUnit.Framework;

public sealed class ColdChainReportTests
{
    [Test] public void ActualFeederAndExistingFridgeTieTheReportToPerishableFood()=>ColdChainReportChecks.Run();

    [Test] public void SaveAfterTakingMealPreservesReceiptButNotConsumption()
    {
        var game=ColdChainReportChecks.NearCut();ColdChainReportChecks.FirstCut(game);
        Assert.True(game.TrackColdChain());Assert.True(ColdChainReportChecks.Take(game));Assert.False(game.ColdChainCanFile);
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,game));var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.True(copy.coldChainTook);Assert.False(copy.ColdChainCanFile);
            Assert.AreEqual(Expedition.ColdChainTracking,copy.tracking);copy.Consume(Item.Ration);
            Assert.AreEqual(0,copy.bag.Count(Item.Ration));
            Assert.AreEqual("Meal used before spoilage",copy.FileColdChain());
            Assert.True(SaveSlots.Write(path,copy));copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.True(copy.coldChainFiled);
            Assert.AreEqual("Cold-chain record already filed",copy.FileColdChain());
        }
        finally{if(File.Exists(path))File.Delete(path);if(File.Exists(path+".writing"))File.Delete(path+".writing");}
    }

    [Test] public void SceneAndChronicleLanguageIsBilingual()
    {
        foreach(string k in new[]{"Use it before dark","File cold-chain record","Fresh minutes left without cooling","Meal used before spoilage","Meal kept cold after power returned","Spoiled meal recorded","Meal outcome not verified"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
