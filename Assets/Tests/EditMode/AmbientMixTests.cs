using Greywood;
using NUnit.Framework;

public sealed class AmbientMixTests
{
    [Test] public void OutdoorRainAndShelteredRainUseDifferentLayers()
    {
        var open=new Expedition{X=-90,Z=49,minutes=455,scares=false};
        var home=new Expedition{X=0,Z=0,minutes=455,scares=false};
        Assert.IsTrue(open.Raining);Assert.IsTrue(home.RainCover);Assert.IsFalse(open.RainCover);
        var a=AmbientMix.At(open,false);var b=AmbientMix.At(home,false);
        Assert.That(a.Rain,Is.GreaterThan(b.Rain));Assert.AreEqual(0,a.Roof);Assert.Greater(b.Roof,0);Assert.Greater(a.Wind,b.Wind);
    }
    [Test] public void NightInsectsRespectWeatherAndCover()
    {
        var g=new Expedition{X=-90,Z=49,minutes=1200,scares=false};
        Assert.IsTrue(g.Night);Assert.IsFalse(g.Raining);var night=AmbientMix.At(g,false);
        Assert.Greater(night.NightLife,0);
        g.minutes=600;Assert.AreEqual(0,AmbientMix.At(g,false).NightLife);
        g.minutes=165;Assert.IsTrue(g.Night);Assert.IsFalse(g.Raining);
        g.minutes=450;Assert.IsTrue(g.Raining);Assert.AreEqual(0,AmbientMix.At(g,false).NightLife);
    }
    [Test] public void PowerAndPauseChangeMixWithoutMutatingSimulation()
    {
        var g=new Expedition{scares=false};var h=new Parcel();
        var f=new Fitting{kind=Fixture.Panel,house=h,state=new Change{on=true}};h.items.Add(f);g.inside=h;
        Assert.Greater(AmbientMix.At(g,false).Hum,0); f.state.on=false;Assert.AreEqual(0,AmbientMix.At(g,false).Hum);
        var a=AmbientMix.At(g,true);Assert.AreEqual(0,a.Wind+a.Rain+a.Roof+a.NightLife+a.Hum+a.Breath);
        Assert.IsFalse(f.state.on);
    }
}
