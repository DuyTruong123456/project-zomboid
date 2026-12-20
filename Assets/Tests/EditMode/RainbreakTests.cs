using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class RainbreakTests
{
    [Test] public void RainbreakDoesNotResupplyAfterLoading()
    {
        var game=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=true};
        game.enemies.Clear();game.explored.Add(6);game.Refresh(true);game.Travel(0);
        Assert.True(game.RainbreakSupplies);
        var cache=game.RainbreakCache;
        game.enemies.Clear();game.X=cache.X-1.15f;game.Z=cache.Z;
        game.Refresh(true);game.Travel(0);game.Act(cache,"Open");game.Act(cache,"Search");game.Travel(4);
        game.Act(cache,"Take");game.Act(cache,"Take");
        Assert.False(game.RainbreakSupplies);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,game));
            var loaded=SaveSlots.Read(file);Assert.IsNotNull(loaded);
            Assert.True(loaded.RainbreakSeen);Assert.False(loaded.RainbreakSupplies);
            loaded.X=-90;loaded.Z=49;loaded.Refresh(true);loaded.Travel(1);
            Assert.False(loaded.RainbreakSupplies);
            Assert.False(loaded.enemies.Exists(e=>Rainbreak.IsWalker(e.id)));
        }
        finally{File.Delete(file);}
    }
    [Test] public void MuffledChimeAndItsRemainingBatteriesSurviveReload()
    {
        var g=new Expedition{X=-90,Z=-83,day=2,minutes=1154,scares=true};
        g.enemies.Clear();g.explored.Add(0);g.Refresh(true);g.Travel(0);
        Assert.True(g.DuskWatchClattering);
        var chime=g.DuskWatchChime;g.X=chime.X-.50f;g.Z=chime.Z+.77f;
        g.Refresh(true);g.Travel(0);g.Act(chime,"Muffle chime");
        Assert.False(g.DuskWatchClattering);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.IsNotNull(loaded);
            Assert.True(loaded.DuskWatchSeen);Assert.True(loaded.DuskWatchSupplies);
            loaded.Travel(20);Assert.False(loaded.DuskWatchClattering);
            Assert.AreEqual(3,loaded.DuskWatchCache.state.stock);
        }
        finally{File.Delete(file);}
    }
}
