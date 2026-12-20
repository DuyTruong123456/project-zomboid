using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class UrbanInfectedTests
{
    [Test] public void UrbanTypesAndRushStateSurviveReload()
    {
        var g=new Expedition();g.enemies.Clear();
        g.enemies.Add(Infected.Wild(901,8,13,InfectedVariant.WardDrifter));
        g.enemies.Add(Infected.Wild(902,9,13,InfectedVariant.Listener));
        g.enemies[0].rushTime=.8f;g.enemies[0].rushDelay=4.4f;
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(InfectedVariant.WardDrifter,loaded.enemies[0].variant);
            Assert.AreEqual(.8f,loaded.enemies[0].rushTime,.001f);
            Assert.True(loaded.enemies[0].Rushing);
            Assert.AreEqual(InfectedVariant.Listener,loaded.enemies[1].variant);
        }
        finally{File.Delete(file);}
    }
    [Test] public void OlderClassicStateDoesNotBecomeNewType()
    {
        var e=new Infected(903,0,0);e.NormalizeVariant();Assert.AreEqual(InfectedVariant.Classic,e.variant);
        e.variant=(InfectedVariant)99;e.rushTime=7;e.NormalizeVariant();
        Assert.AreEqual(InfectedVariant.Classic,e.variant);Assert.AreEqual(0,e.rushTime);
    }
}
