using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class OrchardHenTests
{
    [Test] public void ActualCareAndMeal()=>OrchardHenChecks.Run();
    [Test] public void SeasonalAnimalBehavior()=>OrchardHenChecks.SeasonalRoost();
    [Test] public void ExistingSaveAndPaidCare()
    {
        var g=new Expedition{henFeed=700,henWater=600,henProgress=450,henEggs=1,henX=OrchardHen.X+.2f};
        var r=JsonUtility.FromJson<Expedition>(JsonUtility.ToJson(g));r.RestoreHen();
        Assert.AreEqual(700,r.henFeed);Assert.AreEqual(600,r.henWater);Assert.AreEqual(450,r.henProgress);Assert.AreEqual(1,r.henEggs);
        var legacy=JsonUtility.FromJson<Expedition>("{\"day\":1}");legacy.RestoreHen();
        Assert.AreEqual(0,legacy.henEggs);Assert.AreEqual(OrchardHen.X,legacy.henX);
    }
}
