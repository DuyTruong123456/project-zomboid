using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ForestGoodsTests
{
    [Test] public void RealWinterHerbHarvestRegrowthAndSavedDeadline()
    {
        var g=new Expedition{day=137,minutes=740,scares=false,silence=999,X=-120,Z=68,CameraX=-120,CameraZ=68};
        g.enemies.Clear();g.Refresh(true);g.Travel(0);g.Plant();int before=g.bag.Count(Item.Herbs);
        Assert.That(g.ForestPrompt,Does.Contain("sparse"));
        g.Step(0,0,false,false,true,.016f);Assert.True(g.ForestBusy);
        for(int i=0;i<85&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
        Assert.AreEqual(before+1,g.bag.Count(Item.Herbs));Assert.AreEqual(g.day+3,g.forestReady[0]);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);Assert.NotNull(copy);
            Assert.AreEqual(g.forestReady[0],copy.forestReady[0]);copy.day+=2;Assert.False(copy.ForestNodeReady(0));copy.day++;Assert.True(copy.ForestNodeReady(0));
            Assert.AreNotEqual("Gathered 1 herb",FieldLocalization.Translate("Gathered 1 herb",true));
            Assert.AreNotEqual("Gather sparse forest herbs",FieldLocalization.Translate("Gather sparse forest herbs",true));
        }
        finally{File.Delete(file);}
    }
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
