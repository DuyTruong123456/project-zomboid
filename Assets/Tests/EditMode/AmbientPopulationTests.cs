using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class AmbientPopulationTests
{
    [Test] public void ActualDistrictBudgetsAndMigration()=>AmbientPopulationChecks.Run();
    [Test] public void OptionalRenewalPolicyRoundTripsAndLegacyDefaults()
    {
        Assert.AreEqual(Expedition.RenewalMinutes,JsonUtility.FromJson<Expedition>("{}").ConfiguredRenewalMinutes);
        foreach(int policy in new[]{0,1,2})
        {
            var g=AmbientPopulationChecks.Start(AmbientPopulation.Standard);g.populationRenewalPolicy=policy;g.EnablePopulationRenewal();
            string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
            try
            {
                Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
                Assert.AreEqual(policy,copy.RenewalPolicy);Assert.AreEqual(g.ConfiguredRenewalMinutes,copy.ConfiguredRenewalMinutes);
            }
            finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
        }
    }
    [Test] public void ActualRoamingCodeAndDiscoveredActorsPersist()
    {
        var g=AmbientPopulationChecks.Start(AmbientPopulation.Crowded);g.roamingLayoutCode=123456;
        AmbientPopulationChecks.Discover(g,2);int n=AmbientPopulationChecks.DistrictCount(g,2);
        string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(123456,copy.RoamingLayoutCode);Assert.AreEqual(n,AmbientPopulationChecks.DistrictCount(copy,2));
            AmbientPopulationChecks.Discover(copy,4);AmbientPopulationChecks.Discover(copy,2);
            Assert.AreEqual(n,AmbientPopulationChecks.DistrictCount(copy,2));Assert.AreEqual(0,copy.DistrictReserveRemaining(2));
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
    }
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
    [Test] public void ExpandedWorldActualBudgetsAndRenewal()=>AmbientPopulationChecks.ExpandedRenewal();
    [Test] public void ActualKilledSupplementalActorCooldownSurvivesReload()
    {
        var g=AmbientPopulationChecks.Start(AmbientPopulation.Standard);g.EnablePopulationRenewal();
        var actor=g.enemies.Find(e=>Expedition.SupplementalIdentity(e.id));
        Assert.NotNull(actor);actor.hp=0;g.RecordAmbientDeath(actor);
        string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.True(copy.ExpandedPopulation);
            var after=copy.enemies.Find(e=>e.id==actor.id);Assert.NotNull(after);Assert.AreEqual(actor.ambientRespawnDue,after.ambientRespawnDue);
            Assert.AreEqual(actor.ambientRespawnDistrict,after.ambientRespawnDistrict);Assert.AreEqual(26,copy.SupplementalCount(4));Assert.AreEqual(0,copy.RenewAmbientPopulation());
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
    }
}
