using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CountySeasonTests
{
    [Test] public void DateWeatherAndExposure()=>CountySeasonChecks.Run();
    [Test] public void ExistingSaveDayIsCalendarSource()
    {
        var g=new Expedition{day=137,minutes=61};
        string json=JsonUtility.ToJson(g);
        var restored=JsonUtility.FromJson<Expedition>(json);
        Assert.AreEqual("01/01",restored.CalendarDate.Numeric);
        Assert.AreEqual(2,restored.CalendarDate.Year);
        Assert.AreEqual(restored.Raining,g.Raining);
        Assert.AreEqual(CountySeason.Summer,JsonUtility.FromJson<Expedition>("{\"day\":1}").CalendarDate.Season);
    }
}
