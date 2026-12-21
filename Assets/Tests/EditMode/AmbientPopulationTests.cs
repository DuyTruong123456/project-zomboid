using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class AmbientPopulationTests
{
    [Test] public void ActualDistrictBudgetsAndMigration()=>AmbientPopulationChecks.Run();
    [Test] public void NewGameSettingAndMaterializedIdentityPersist()
    {
        foreach(AmbientPopulation mode in new[]{AmbientPopulation.Sparse,AmbientPopulation.Crowded})
        {
            var g=AmbientPopulationChecks.Start(mode);
            AmbientPopulationChecks.Discover(g,2);
            int count=AmbientPopulationChecks.DistrictCount(g,2);
            var r=JsonUtility.FromJson<Expedition>(JsonUtility.ToJson(g));
            Assert.True(r.RestoreCounty());
            Assert.AreEqual(mode,r.PopulationPreset);
            Assert.AreEqual(count,AmbientPopulationChecks.DistrictCount(r,2));
            AmbientPopulationChecks.Discover(r,4);AmbientPopulationChecks.Discover(r,2);
            Assert.AreEqual(count,AmbientPopulationChecks.DistrictCount(r,2));
            Assert.Zero(r.DistrictReserveRemaining(2));
        }
        Assert.AreEqual(AmbientPopulation.Standard,JsonUtility.FromJson<Expedition>("{\"day\":1}").PopulationPreset);
    }
}
