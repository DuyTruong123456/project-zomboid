using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class LinhGardenTests
{
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999,minutes=700};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,0,0);g.Claim();g.Claim();g.camp.nextRaid=99;
        At(g,-2,-6);g.Salvage();var plot=new Installation{kind=Facility.Garden,bay=0};
        g.PlaceSite(plot);while(plot.work>0)g.Construct(plot,"Work");Assert.True(plot.Ready);
        var p=g.GardenLinh;At(g,p.x,p.z-.9f);g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));
        g.Recruit(p,"Follow");p.level=0;p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g,g.camp.GateX,g.camp.GateZ);
        for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);At(g,p.x+.7f,p.z);Assert.True(g.LinhGardenActive);Assert.True(g.TrackLinhGarden());return g;
    }
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [TestCase(true)]
    [TestCase(false)]
    public void RealCropHarvestAndOptionalSowingPersist(bool sow)
    {
        var g=Rescue();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var plot=g.camp.At(0);At(g,0,-6);g.DrawWater();g.WaterAction("Pour");At(g,plot.X+1.2f,plot.Z);
            Assert.AreEqual("Planted Carrots",g.Tend(plot,1,"Plant"));g.Tend(plot,0,"Water");g.Advance(725);
            Assert.AreEqual(5,plot.Stage);g=RoundTrip(g,path);Assert.AreEqual(Expedition.LinhGardenOpen,g.linhGardenStatus);
            Assert.AreEqual(Expedition.LinhGardenTracking,g.tracking);plot=g.camp.At(0);At(g,plot.X+1.2f,plot.Z);
            int seed=g.camp.seeds,food=g.locker.Count(Item.Food);g.locker.limit=0;
            Assert.AreEqual("Free locker space",g.Tend(plot,0,"Harvest"));Assert.AreEqual(Expedition.LinhGardenOpen,g.linhGardenStatus);
            g.locker.limit=90;StringAssert.StartsWith("Stored",g.Tend(plot,0,"Harvest"));
            Assert.AreEqual(food+Seed.All[1].yield,g.locker.Count(Item.Food));Assert.AreEqual(seed+2,g.camp.seeds);
            g=RoundTrip(g,path);Assert.AreEqual(Expedition.LinhGardenHarvested,g.linhGardenStatus);Assert.AreEqual(1,g.linhGardenCrop);Assert.AreEqual(Seed.All[1].yield,g.linhGardenYield);
            if(sow)
            {
                plot=g.camp.At(0);At(g,plot.X+1.2f,plot.Z);Assert.AreEqual("Planted Potatoes",g.Tend(plot,0,"Plant"));
                Assert.AreEqual(seed+1,g.camp.seeds);g=RoundTrip(g,path);Assert.AreEqual(0,g.linhGardenNextCrop);
            }
            var p=g.GardenLinh;At(g,p.x+.7f,p.z);Assert.True(g.LinhGardenReady);int points=g.MissionSkillPoints;
            Assert.AreEqual(sow?"Harvest and sowing filed":"Harvest report filed",g.FileLinhGarden());g=RoundTrip(g,path);
            Assert.AreEqual(sow?Expedition.LinhGardenReplanted:Expedition.LinhGardenFiled,g.linhGardenStatus);
            Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual("Harvest report already filed",g.FileLinhGarden());
        }
        finally{File.Delete(path);}
    }
    [Test] public void LinhLossAndBilingualLabels()
    {
        var g=Rescue();g.GardenLinh.hp=0;g.Progress();Assert.AreEqual(Expedition.LinhGardenLost,g.linhGardenStatus);Assert.False(g.LinhGardenActive);
        foreach(string label in new[]{"Linh's first harvest","LINH'S FIRST HARVEST","Linh wants to record a real community harvest","Next sowing","Harvest and sowing filed","File harvest report"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
