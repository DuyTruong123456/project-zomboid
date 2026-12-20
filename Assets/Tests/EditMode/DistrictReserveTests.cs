using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
public class DistrictReserveTests
{
    static Expedition Setup()
    {
        var g=new Expedition{scares=true,silence=999,minutes=740};g.enemies.Clear();return g;
    }
    static int MaterializedSource(Expedition g)
    {for(int n=0;n<9;n++)if(n!=4&&g.DistrictMaterialized(n)&&!g.explored.Contains(n))return n;return -1;}
    static int Population(Expedition g,int d)=>g.enemies.FindAll(e=>e.id>=1000+d*20&&e.id<1020+d*20).Count;
    [Test] public void SignificantNoiseMobilizesFiniteAdjacentUnvisitedPopulationAndActualRoute()
    {
        var g=Setup();g.districtNoise[4]=65;g.districtNoiseX[4]=g.districtNoiseZ[4]=0;
        g.Advance(20);int source=MaterializedSource(g);Assert.GreaterOrEqual(source,0);
        Assert.AreEqual(1,g.explored.Count);Assert.AreEqual(County.Density[source],Population(g,source));
        Assert.AreEqual(0,g.DistrictReserveRemaining(source));
        Assert.True(g.enemies.Exists(e=>e.regional.Active&&e.regional.destination==4));
        var migrant=g.enemies.Find(e=>e.regional.Active);float x=migrant.x,z=migrant.z;g.Advance(100);
        Assert.Greater(Expedition.Distance(x,z,migrant.x,migrant.z),3);
        Assert.AreEqual(g.enemies.Count,g.enemies.Select(e=>e.id).Distinct().Count());
    }
    [Test] public void SavingBeforeDiscoveryDoesNotRespawnDeadOrMigratingIdentitiesOnEntry()
    {
        var g=Setup();g.districtNoise[4]=65;g.Advance(20);int source=MaterializedSource(g);Assert.GreaterOrEqual(source,0);
        var actor=g.enemies.Find(e=>e.id==1000+source*20);actor.hp=0;int count=Population(g,source);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);
            Assert.True(g.DistrictMaterialized(source));Assert.False(g.explored.Contains(source));
            g.X=(source%3-1)*60;g.Z=(source/3-1)*60;g.Refresh(true);g.Travel(0);
            Assert.True(g.explored.Contains(source));Assert.AreEqual(count,Population(g,source));
            Assert.AreEqual(0,g.enemies.Find(e=>e.id==1000+source*20).hp);
        }finally{File.Delete(f);}
    }
    [Test] public void QuietUnvisitedReservesRemainLatentAndOldExploredSectorsStaySpent()
    {
        var g=Setup();g.Advance(120);Assert.AreEqual(0,g.enemies.Count);
        Assert.AreEqual(1<<4,g.districtReserveMask);Assert.AreEqual(County.Density[5],g.DistrictReserveRemaining(5));
        g.explored.Add(5);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);
            Assert.True(g.DistrictMaterialized(5));Assert.AreEqual(0,g.DistrictReserveRemaining(5));
            g.X=60;g.Z=0;g.Refresh(true);g.Travel(0);Assert.AreEqual(0,Population(g,5));
        }finally{File.Delete(f);}
    }
}
