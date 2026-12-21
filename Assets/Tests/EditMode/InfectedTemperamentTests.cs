using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class InfectedTemperamentTests
{
    [Test] public void RealSearchAndCueCommitment()=>InfectedTemperamentChecks.Run();
    [Test] public void IdentityAndObservedMemorySurviveExistingSave()
    {
        var g=InfectedTemperamentChecks.CueRoad(3,out var e);
        var restored=JsonUtility.FromJson<Infected>(JsonUtility.ToJson(e));
        Assert.AreEqual(3,restored.id);Assert.AreEqual(e.memory,restored.memory);
        Assert.AreEqual(SearchDisposition.Persistent,restored.Disposition);
        Assert.AreEqual(e.AcceptedCueThreshold,restored.AcceptedCueThreshold);
        Assert.AreEqual(SearchDisposition.Distractible,JsonUtility.FromJson<Infected>("{\"id\":6}").Disposition);
    }
}
