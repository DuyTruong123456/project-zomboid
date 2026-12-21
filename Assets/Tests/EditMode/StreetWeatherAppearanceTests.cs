using Greywood;
using NUnit.Framework;
public sealed class StreetWeatherAppearanceTests
{
    [Test] public void SameRealCalendarDrivesRainAndBoundedDrying()
    {
        var g=new Expedition{day=1,minutes=0};
        Assert.AreEqual(StreetSurfaceCondition.Dry,StreetWeatherAppearance.Condition(g));
        g.minutes=450;Assert.True(g.Raining);Assert.AreEqual(StreetSurfaceCondition.RainWet,StreetWeatherAppearance.Condition(g));
        g.minutes=600;Assert.False(g.Raining);Assert.AreEqual(StreetSurfaceCondition.Damp,StreetWeatherAppearance.Condition(g));
        g.minutes=649;Assert.AreEqual(StreetSurfaceCondition.Damp,StreetWeatherAppearance.Condition(g));
        g.minutes=650;Assert.AreEqual(StreetSurfaceCondition.Dry,StreetWeatherAppearance.Condition(g));
        // Day three final weather block is rainy; day four midnight must use
        // the real previous day rather than a fictional tenth 150-min block.
        g.day=3;g.minutes=1439;Assert.True(g.Raining);
        g.day=4;g.minutes=0;Assert.False(g.Raining);Assert.AreEqual(StreetSurfaceCondition.Damp,StreetWeatherAppearance.Condition(g));
        g.minutes=50;Assert.AreEqual(StreetSurfaceCondition.Dry,StreetWeatherAppearance.Condition(g));
    }
    [Test] public void WetSpecularIsMutedInEconomyAndReducedMotion()
    {
        foreach(bool asphalt in new[]{true,false})
        {
            Assert.Greater(StreetWeatherAppearance.Gloss(StreetSurfaceCondition.RainWet,asphalt,false),StreetWeatherAppearance.Gloss(StreetSurfaceCondition.RainWet,asphalt,true));
            Assert.Less(StreetWeatherAppearance.Shade(StreetSurfaceCondition.RainWet,asphalt),StreetWeatherAppearance.Shade(StreetSurfaceCondition.Damp,asphalt));
            Assert.Greater(StreetWeatherAppearance.Bump(StreetSurfaceCondition.Dry),StreetWeatherAppearance.Bump(StreetSurfaceCondition.RainWet));
        }
    }
}
