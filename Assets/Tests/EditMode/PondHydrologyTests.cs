using System;
using System.IO;
using Greywood;
using NUnit.Framework;
public class PondHydrologyTests
{
    static Expedition Create(float level=50)
    {
        var g=new Expedition{scares=false,silence=999,minutes=455,pondLevel=level};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);return g;
    }
    static (float x,float z) Shore(float fraction)
    {
        double a=Math.PI/2;return (Reedwater.X,Reedwater.Z+Reedwater.RZ*Reedwater.ShoreShape(a)*fraction);
    }
    static void Stand(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    [Test] public void RainRaisesAndDryWeatherLowersPersistentPondLevel()
    {
        var g=Create();float initial=g.pondLevel;g.Advance(135);float raised=g.pondLevel;
        Assert.Greater(raised,initial+8);g.Advance(120);Assert.Less(g.pondLevel,raised-3);
        var single=Create();var sliced=Create();single.Advance(450);
        for(int i=0;i<90;i++)sliced.Advance(5);
        Assert.AreEqual(single.pondLevel,sliced.pondLevel,.02f);
        string f=Path.GetTempFileName();
        try{Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);Assert.AreEqual(g.pondLevel,copy.pondLevel,.001f);}
        finally{File.Delete(f);}
    }
    [Test] public void WaterlineChangesActualWadingMudAndMireSpeedButNeverSwampsPier()
    {
        var g=Create(20);var point=Shore(1.02f);Stand(g,point.x,point.z);
        Assert.False(g.ShoreWading);var mire=Infected.Wild(16101,point.x,point.z,InfectedVariant.MireCrawler);
        Assert.AreEqual(.64f,g.MireWaterSpeed(mire));
        g.pondLevel=90;Assert.True(g.ShoreWading);Assert.AreEqual(1.72f,g.MireWaterSpeed(mire));
        var edge=Shore(1.13f);Stand(g,edge.x,edge.z);
        Assert.True(g.ShoreMud);Assert.False(g.ShoreWading);
        Stand(g,ForestGoods.WaterX,ForestGoods.WaterZ);Assert.True(Reedwater.Pier(g.X,g.Z));Assert.False(g.ShoreWading||g.ShoreMud);
        Assert.True(Array.Exists(Reedwater.Pool,b=>b.Overlaps(Reedwater.X,Reedwater.Z)),"deep pool collision remains fixed");
    }
    [Test] public void HighWaterSlowsRealWalkingAndFishingWithoutChangingDailyStock()
    {
        float Move(float height)
        {
            var g=Create(height);var point=Shore(1.02f);Stand(g,point.x,point.z);float x=g.X;
            for(int i=0;i<12;i++)g.Step(1,-1,false,false,false,.05f);
            return Math.Abs(g.X-x);
        }
        float low=Move(20),high=Move(90);
        Assert.Greater(low,.8f);Assert.Greater(high,.4f);Assert.Less(high,low*.80f);
        var l=Create(20);var h=Create(90);l.fishingRig=h.fishingRig=true;
        Stand(l,ForestGoods.FishX,ForestGoods.FishZ);Stand(h,ForestGoods.FishX,ForestGoods.FishZ);
        l.Step(0,0,false,false,true,.016f);h.Step(0,0,false,false,true,.016f);
        Assert.True(l.ForestFishingWork&&h.ForestFishingWork);
        for(int i=0;i<80;i++){l.Step(0,0,false,false,false,.05f);h.Step(0,0,false,false,false,.05f);}
        Assert.Greater(l.ForestProgress,h.ForestProgress+.1f);Assert.AreEqual(2,l.FishRemaining);Assert.AreEqual(2,h.FishRemaining);
    }
}
