using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class EliWeatherTests
{
    [Test] public void FourthFeederEvidenceRejectsLegacyAndHasLocalizedReceipt()
    {
        var old=new Expedition{tracking=Expedition.EliGridTracking,eliGridOutageAt=100,eliGridOutagePanel=1901};
        old.RestoreEliGrid();Assert.False(old.EliGridDiscovered);Assert.Zero(old.tracking);Assert.False(old.TrackEliGrid());
        foreach(string k in new[]{"Across the rolling outages","Feeder comparison filed","Inspect a live panel on the other residential feeder","File feeder comparison","Ash terraces","Willow park"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
    [Test] public void LegacyAndPrematureReportAreUnavailable()
    {
        var g=new Expedition();g.RestoreEliWeather();Assert.False(g.EliWeatherDiscovered);
        Assert.False(g.TrackEliWeather());Assert.False(g.EliWeatherCanSample);Assert.False(g.EliWeatherCanFile);
    }
    [Test] public void ActualPostHasExistingReceiverAndExposedWaypoint()
    {
        var g=new Expedition();var h=g.ByKey(Parcel.ObservationPost);
        Assert.AreEqual("Weather receiver",h.Find(Fixture.Radio).label);
        Assert.AreEqual("Observation log",h.Find(Fixture.Note).label);
        Assert.False(h.Contains(g.EliWeatherSampleX,g.EliWeatherSampleZ));
    }
    [Test] public void ActualWeatherBoundaryAndBilingualLabels()
    {
        var periods=WeatherCalendar.Outlook(1,700);Assert.Greater(periods.Count,1);
        var b=periods[0].End;Assert.AreNotEqual(periods[0].Rain,periods[1].Rain);
        Assert.AreEqual(periods[1].Rain,WeatherCalendar.Raining(1+(int)(b/1440),(int)(b%1440)));
        foreach(string k in new[]{"The weather handover","Take the before reading outside","Verify the weather change outside","File weather handover","Weather handover filed"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
