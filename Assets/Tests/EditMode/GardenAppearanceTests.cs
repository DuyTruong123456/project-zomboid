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
