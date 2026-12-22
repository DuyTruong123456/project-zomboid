using System.IO;
using Greywood;
using NUnit.Framework;
public sealed class ResidentialIdentityTests
{
    [Test] public void EveryEligibleLayoutPreservesFixtureIdentityAndCirculation()
    {Assert.IsNotEmpty(ResidentialIdentityChecks.Run());}
    [Test] public void ActualCurrentAndLegacySaveRoundtrip()
    {
        var g=new Expedition{scares=false};Assert.True(g.EnableResidentialIdentity());
        var chair=g.ByKey(23).Find(Fixture.Chair);
        chair.state.x=.44f;chair.state.z=-.32f;chair.state.condition=62;g.changes.Add(chair.state);
        string path=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);
            Assert.AreEqual(ResidentialIdentity.Version,loaded.residentialLayoutVersion);
            var restored=loaded.ByKey(23).Find(Fixture.Chair);
            Assert.AreEqual(chair.x,restored.x);Assert.AreEqual(chair.z,restored.z);
            Assert.AreEqual(chair.X,restored.X);Assert.AreEqual(chair.Z,restored.Z);Assert.AreEqual(62,restored.state.condition);
            var legacy=new Expedition{scares=false};var old=legacy.ByKey(23).Find(Fixture.Chair);
            Assert.True(SaveSlots.Write(path,legacy));loaded=SaveSlots.Read(path);Assert.NotNull(loaded);
            Assert.AreEqual(0,loaded.residentialLayoutVersion);Assert.AreEqual(old.x,loaded.ByKey(23).Find(Fixture.Chair).x);
        }
        finally{File.Delete(path);}
    }
}
