using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ForestGoodsTests
{
    [Test] public void ForestRegrowthAndFiniteBoardDatesSurviveReload()
    {
        var g=new Expedition{day=1};
        g.forestReady[0]=3;g.forestReady[4]=int.MaxValue;g.camp.jug=3;
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.False(loaded.ForestNodeReady(0));Assert.False(loaded.ForestNodeReady(4));Assert.AreEqual(3,loaded.camp.jug);
            loaded.day=3;Assert.True(loaded.ForestNodeReady(0));Assert.False(loaded.ForestNodeReady(4));
        }
        finally{File.Delete(file);}
    }
    [Test] public void IncompleteTimedWaterDrawDoesNotRewardAfterReload()
    {
        var g=new Expedition{X=ForestGoods.WaterX,Z=ForestGoods.WaterZ,scares=false,minutes=750};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);g.Refresh(true);g.Travel(0);
        g.Step(0,0,false,false,true,.016f);Assert.True(g.ForestBusy);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.False(loaded.ForestBusy);Assert.AreEqual(0,loaded.camp.jug);
        }
        finally{File.Delete(file);}
    }
}
