using Greywood;
using NUnit.Framework;
public sealed class WoodlandWeatherAppearanceTests
{
    [Test] public void CalendarAndActualHydrologySelectFinishAndQuietMotionCaps()
    {
        var g=new Expedition{day=1,minutes=0,pondLevel=50};
        Assert.False(g.Raining);Assert.AreEqual(BoardwalkFinish.Dry,WoodlandWeatherAppearance.Boardwalk(g.Raining,g.pondLevel));
        g.pondLevel=80;Assert.AreEqual(BoardwalkFinish.Damp,WoodlandWeatherAppearance.Boardwalk(g.Raining,g.pondLevel));
        g.minutes=450;Assert.True(g.Raining);Assert.AreEqual(BoardwalkFinish.RainSlick,WoodlandWeatherAppearance.Boardwalk(g.Raining,g.pondLevel));
        Assert.Less(WoodlandWeatherAppearance.Shade(BoardwalkFinish.RainSlick),WoodlandWeatherAppearance.Shade(BoardwalkFinish.Damp));
        Assert.Greater(WoodlandWeatherAppearance.Smoothness(BoardwalkFinish.RainSlick),WoodlandWeatherAppearance.Smoothness(BoardwalkFinish.Dry));
        Assert.False(WoodlandWeatherAppearance.SwayEnabled(true,false));
        Assert.False(WoodlandWeatherAppearance.SwayEnabled(false,true));
        Assert.True(WoodlandWeatherAppearance.SwayEnabled(false,false));
        Assert.AreEqual(18,WoodlandWeatherAppearance.CanopyCap);Assert.AreEqual(24,WoodlandWeatherAppearance.RushCap);
        for(int i=0;i<1200;i++)
        {
            float clock=i*.1f;int seed=i%91;
            Assert.That(WoodlandWeatherAppearance.Sway(clock,seed,true,false,false),Is.InRange(-1.65f,1.65f));
            Assert.That(WoodlandWeatherAppearance.Sway(clock,seed,true,true,false),Is.InRange(-5f,5f));
            Assert.AreEqual(0,WoodlandWeatherAppearance.Sway(clock,seed,true,true,true));
        }
        Assert.True(WoodlandWeatherAppearance.Near(Reedwater.X,Reedwater.Z,Reedwater.X+20,Reedwater.Z));
        Assert.False(WoodlandWeatherAppearance.Near(Reedwater.X,Reedwater.Z,Reedwater.X+21,Reedwater.Z));
    }
}
