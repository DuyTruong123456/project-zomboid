using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class BathWaterTests
{
    [Test] public void FiniteRawWaterAndTreatment()=>BathWaterChecks.Run();
    [Test] public void FixtureDepletionSurvivesExistingSave()
    {
        var g=BathWaterChecks.OakBath(out var bath);g.Act(bath,"Recover bathwater");
        var r=JsonUtility.FromJson<Expedition>(JsonUtility.ToJson(g));
        Assert.True(r.RestoreCounty());
        var b=r.ByKey(21).Find(Fixture.Bath);
        Assert.AreEqual(1,BathWater.Remaining(b));Assert.AreEqual(2,r.camp.jug);
        r.Act(b,"Recover bathwater");Assert.AreEqual(0,BathWater.Remaining(b));
        Assert.AreEqual(0,JsonUtility.FromJson<Change>("{\"id\":2127}").rawWaterRecovered);
    }
}
