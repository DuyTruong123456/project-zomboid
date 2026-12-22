using Greywood;
using NUnit.Framework;
public sealed class GardenAppearanceTests
{
    [Test] public void ActualPlantWaterGrowthHarvestDrivesGarden()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        var s=new Installation{kind=Facility.Garden,bay=0,soil=100};g.camp.sites.Add(s);
        g.camp.seeds=3;g.camp.raw=4;
        Assert.AreEqual(0,GardenAppearance.Look(s).Stage);int empty=GardenAppearance.Key(s,false);
        Assert.AreEqual("Planted Tomatoes",g.Tend(s,2,"Plant"));
        Assert.True(GardenAppearance.Look(s).Thirsty);Assert.False(GardenAppearance.Look(s).Fruit);
        int dry=GardenAppearance.Key(s,false);
        Assert.AreEqual("Watered • 1 L",g.Tend(s,0,"Water"));
        Assert.False(GardenAppearance.Look(s).Thirsty);Assert.AreNotEqual(dry,GardenAppearance.Key(s,false));
        Assert.AreNotEqual(empty,dry);
        g.Advance(12*60);Assert.Greater(s.Stage,1);Assert.False(GardenAppearance.Look(s).Fruit);
        g.Tend(s,0,"Water");g.Advance(12*60);g.Tend(s,0,"Water");g.Advance(60);
        Assert.AreEqual(5,s.Stage);Assert.True(GardenAppearance.Look(s).Fruit);
        int ripe=GardenAppearance.Key(s,false);
        int before=g.Stores.Count(Item.Food);StringAssert.StartsWith("Stored",g.Tend(s,0,"Harvest"));
        Assert.Greater(g.Stores.Count(Item.Food),before);
        Assert.AreEqual(0,GardenAppearance.Look(s).Stage);Assert.False(GardenAppearance.Look(s).Fruit);
        Assert.AreNotEqual(ripe,GardenAppearance.Key(s,false));
        s.hp=0;Assert.AreEqual(0,GardenAppearance.Key(s,false));Assert.AreEqual(0,GardenAppearance.Look(s).Stage);
    }
    [Test] public void FiniteMulchPersistsAndDoesNotDuplicateResources()
    {
        var g=GardeningPracticeChecks.Ready(out var plot);g.locker.Add(Item.Herbs,2);
        int stock=g.Stock(Item.Herbs);Assert.AreEqual("Mulched • slower moisture loss",g.ApplyGardenMulch(plot));
        string path=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var restored=copy.camp.At(plot.bay);Assert.True(restored.Mulched);
            Assert.AreEqual(plot.mulchMinutes,restored.mulchMinutes,.001f);
            Assert.AreEqual(stock-2,copy.Stock(Item.Herbs));Assert.AreEqual("Mulch is still effective",copy.ApplyGardenMulch(restored));
            copy.Advance(30);Assert.AreEqual(plot.mulchMinutes-30,restored.mulchMinutes,.001f);
        }
        finally{System.IO.File.Delete(path);}
    }
    [Test] public void ActualLateHarvestChangesPhysicalPlantLookAndKey()
    {
        var g=CountySeasonChecks.RipeGarden(out var plot);var fresh=GardenAppearance.Look(plot);int key=GardenAppearance.Key(plot,false);
        g.Advance(2880);var late=GardenAppearance.Look(plot);
        Assert.AreEqual(1,late.Overripe);Assert.AreNotEqual(fresh.LeafColor,late.LeafColor);Assert.Less(late.Height,fresh.Height);Assert.AreNotEqual(key,GardenAppearance.Key(plot,false));
        int lateKey=GardenAppearance.Key(plot,false);g.Advance(2880);var older=GardenAppearance.Look(plot);
        Assert.AreEqual(2,older.Overripe);Assert.Less(older.Height,late.Height);Assert.AreNotEqual(lateKey,GardenAppearance.Key(plot,false));
        Assert.AreEqual(fresh.Stage,older.Stage);Assert.False(older.Thirsty);Assert.AreEqual(1,plot.ProjectedYield(1));
    }
    [Test] public void CropKindsDifferAndGeometryRemainsBounded()
    {
        var s=new Installation{kind=Facility.Garden,soil=70,wet=50};
        var keys=new System.Collections.Generic.HashSet<int>();
        for(int crop=-1;crop<8;crop++)
        {
            s.crop=crop;
            for(int stage=0;stage<5;stage++)
            {
                if(crop<0&&stage>0)continue;
                s.growth=stage*.25f;
                foreach(float wet in new[]{0f,15f,60f})
                foreach(float soil in new[]{20f,80f})
                foreach(bool economy in new[]{false,true})
                {
                    s.wet=wet;s.soil=soil;var look=GardenAppearance.Look(s);
                    Assert.True(keys.Add(GardenAppearance.Key(s,economy)));
                    Assert.That(look.Height,Is.InRange(0f,.78f));Assert.That(look.Spread,Is.InRange(0f,.35f));
                    Assert.LessOrEqual(3+GardenAppearance.Rows(economy)*3,GardenAppearance.PieceCap(economy));
                    Assert.AreEqual(crop>=0&&stage==4&&(crop==2||crop==4||crop==6||crop==7),look.Fruit);
                }
            }
        }
    }
}
