using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class FieldBehaviorTests
{
    [Test] public void HeardGunfireRetainsPriorityOverFootsteps()
    {
        var g=new Expedition{X=30,Z=25,Open=true,scares=false,minutes=790};
        g.obstacles.Clear();g.enemies.Clear();
        var e=new Infected(9100,42,25);g.enemies.Add(e);
        g.Noise(44,25,30,"gun");g.Noise(42.6f,25,4,"step");
        Assert.AreEqual(44,e.tx);
        g.Noise(41.9f,25,32,"gun");
        Assert.AreEqual(41.9f,e.tx);
    }
    [Test] public void ActiveSearchAnchorSurvivesLoading()
    {
        var g=new Expedition{X=26,Z=23,Open=true,scares=false};
        g.enemies.Clear();g.obstacles.Clear();
        var e=new Infected(9101,39,25){intent=Intent.Search,sweeping=true,sweepX=38,sweepZ=25,sweepProbe=1,listenTime=.29f,memory=2.5f};
        g.enemies.Add(e);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);
            Assert.True(loaded.enemies[0].sweeping);Assert.AreEqual(38,loaded.enemies[0].sweepX);
            Assert.AreEqual(1,loaded.enemies[0].sweepProbe);
        }
        finally{File.Delete(path);}
    }
}

