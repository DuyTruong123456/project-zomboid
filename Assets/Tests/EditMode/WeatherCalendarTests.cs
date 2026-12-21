using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class WeatherCalendarTests
{
    static void At(Expedition g,float x,float z,int level=0)
    {
        g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();
    }
    static void Use(Expedition g,Fitting o,string action)
    {
        At(g,o.X,o.Z-.5f,o.house.Level);g.Act(o,action);
    }

    [Test] public void AllCalendarIntervalsMatchOriginalWeatherAcrossMidnightAndShortLastBlock()
    {
        for(int day=1;day<=12;day++)
        {
            for(int minute=0;minute<1440;minute++)
                Assert.AreEqual((day*7+minute/150)%4==2,WeatherCalendar.Raining(day,minute));
            foreach(float minute in new[]{0f,149.99f,150f,359f,599f,849f,1199f,1349f,1350f,1439.99f})
            {
                var rows=WeatherCalendar.Outlook(day,minute);
                long start=(day-1)*1440+(int)minute,expected=start;
                Assert.That(rows.Count,Is.InRange(1,5));
                for(int i=0;i<rows.Count;i++)
                {
                    var period=rows[i];Assert.AreEqual(expected,period.Start);Assert.Greater(period.End,period.Start);
                    if(i>0)Assert.AreNotEqual(rows[i-1].Rain,period.Rain,"same weather merged");
                    for(long t=period.Start;t<period.End;t++)
                        Assert.AreEqual(((1+(int)(t/1440))*7+(int)(t%1440)/150)%4==2,period.Rain);
                    expected=period.End;
                }
                Assert.AreEqual(start+360,expected);
            }
        }
    }

    [Test] public void ActualTransmitterRepairEnablesForecastAndReadingDoesNotAdvanceWeather()
    {
        var g=new Expedition{scares=false,silence=999,rested=true,minutes=1345};
        Assert.False(g.TryWeatherOutlook(out var blocked));Assert.AreEqual(0,blocked.Count);
        g.bag.Add(Item.Radio);g.bag.Add(Item.Parts,2);g.Craft(2);
        Assert.True(g.transmitted);Assert.AreEqual(0,g.bag.Count(Item.Radio));Assert.AreEqual(0,g.bag.Count(Item.Parts));
        Assert.AreEqual(WeatherRadioSource.RepairedTransmitter,g.WeatherRadio);
        int day=g.day,entries=g.entries.Count,visited=g.visited.Count,points=g.SkillPointsEarned,track=g.tracking;
        float minute=g.minutes,water=g.pondLevel,wet=g.wetness;
        Assert.True(g.TryWeatherOutlook(out var rows));Assert.AreEqual(g.Raining,rows[0].Rain);
        Assert.True(rows.Any(r=>r.EndDay>day));
        g.TryWeatherOutlook(out _);
        Assert.AreEqual(day,g.day);Assert.AreEqual(minute,g.minutes);Assert.AreEqual(water,g.pondLevel);Assert.AreEqual(wet,g.wetness);
        Assert.AreEqual(entries,g.entries.Count);Assert.AreEqual(visited,g.visited.Count);Assert.AreEqual(points,g.SkillPointsEarned);Assert.AreEqual(track,g.tracking);
        Assert.False(g.WeatherPondKnown);
        At(g,Reedwater.X,Reedwater.Z);Assert.True(g.WeatherPondKnown);
    }

    [Test] public void ActualNamedReceiverRequiresPowerSwitchAndPhysicalProximity()
    {
        var g=new Expedition{scares=false,silence=999};
        var site=g.ByKey(Parcel.ObservationPost);var radio=site.items.Find(o=>o.label=="Weather receiver");
        Assert.NotNull(radio);At(g,radio.X,radio.Z-.5f,site.Level);
        Assert.False(g.TryWeatherOutlook(out _));
        Use(g,site.Find(Fixture.Panel),"Switch on");Assert.True(site.Power);
        Use(g,radio,"Switch on");Assert.True(radio.state.on);
        Assert.AreEqual(WeatherRadioSource.LocalReceiver,g.WeatherRadio);Assert.True(g.TryWeatherOutlook(out var rows));
        Assert.AreEqual(g.Raining,rows[0].Rain);
        At(g,radio.X+4f,radio.Z,site.Level);Assert.False(g.TryWeatherOutlook(out _));
        Use(g,radio,"Switch off");Assert.False(g.TryWeatherOutlook(out _));
        Use(g,radio,"Switch on");Use(g,site.Find(Fixture.Panel),"Switch off");
        At(g,radio.X,radio.Z-.5f,site.Level);Assert.False(g.TryWeatherOutlook(out _),"unpowered receiver cannot forecast");
    }

    [Test] public void BatteryLureIsNotWeatherReceptionAndReservedMissionRadioNotEligible()
    {
        var g=new Expedition{scares=false,silence=999};var site=g.parcels.Find(h=>h.items.Any(g.BatteryRadio));
        var radio=site.items.Find(g.BatteryRadio);At(g,radio.X,radio.Z-.5f,site.Level);
        Assert.True(g.bag.Add(Item.Cell));g.Act(radio,"Start battery lure");Assert.True(g.RadioLureActive(radio));
        Assert.False(g.TryWeatherOutlook(out _));
        g.Act(radio,"Stop battery lure");Assert.False(g.RadioLureActive(radio));
        if(!site.Power)Use(g,site.Find(Fixture.Panel),"Switch on");
        Use(g,radio,"Switch on");Assert.AreEqual(WeatherRadioSource.LocalReceiver,g.WeatherRadio);
        var police=g.ByKey(Parcel.PoliceFloor);var dispatch=police.Find(Fixture.Radio);
        At(g,dispatch.X,dispatch.Z-.5f,police.Level);dispatch.state.on=true;
        Assert.False(g.TryWeatherOutlook(out _));
    }

    [Test] public void AllWeatherOutlookTextTranslatedWithoutChangingEnglish()
    {
        foreach(string text in new[]{"Weather outlook","Receiving via repaired transmitter","Receiving via nearby powered radio","Current weather","Next six in-game hours","Rain expected","Dry weather expected","Forecast shows rainfall only. Local mist and water levels may differ.","No working weather receiver","Repair the shelter transmitter, or stand beside a switched-on powered radio. Battery lures cannot receive forecasts."})
        {
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true),text);
            Assert.AreEqual(text,FieldLocalization.Translate(text,false));
        }
    }
}
