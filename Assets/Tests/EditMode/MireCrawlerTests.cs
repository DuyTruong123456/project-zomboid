using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MireCrawlerTests
{
    [Test] public void MireRetainsDistinctVariantAndHiddenCrawlerState()
    {
        var g=new Expedition();g.enemies.Clear();
        var e=Infected.Wild(16036,Reedwater.X,Reedwater.Z-6.25f,InfectedVariant.MireCrawler);g.enemies.Add(e);
        g.surveyed.Add(Expedition.MireEncounter);
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(6,(int)InfectedVariant.Shade);Assert.AreEqual(7,(int)InfectedVariant.MireCrawler);
            Assert.AreEqual(InfectedVariant.MireCrawler,copy.enemies[0].variant);Assert.True(copy.enemies[0].crawler);
            Assert.True(copy.enemies[0].Hidden);Assert.True(copy.surveyed.Contains(Expedition.MireEncounter));
        } finally{File.Delete(f);}
    }
}
