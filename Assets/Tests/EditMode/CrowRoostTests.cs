using Greywood;
using NUnit.Framework;
public sealed class CrowRoostTests
{
    [Test] public void LoudImpactScattersOnlyNearbyFlockAndDoesNotSpawnInfected()
    {
        var a=CrowRoosts.All[0];
        var g=new Expedition{X=a.x+6,Z=a.z,day=1,minutes=750,scares=false};
        g.enemies.Clear();g.obstacles.Clear();int caw=0;
        g.Sound=(key,x,z)=>{if(key=="crow")caw++;};
        g.Noise(a.x+3,a.z,2,"step");Assert.True(g.CrowPerched(0));
        g.Noise(a.x+3,a.z,28,"gun");
        Assert.Greater(g.CrowFlight(0),2.5f);Assert.True(g.CrowPerched(1));
        Assert.AreEqual(0,g.enemies.Count);Assert.AreEqual(1,caw);
        g.Noise(a.x+3,a.z,28,"gun");Assert.AreEqual(1,caw);
    }
}
