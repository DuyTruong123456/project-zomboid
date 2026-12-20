using System.IO;
using Greywood;
using NUnit.Framework;
public class PhysicalRaidTests
{
    static Expedition Setup(bool actors=true)
    {
        var g=new Expedition{scares=true,silence=999,day=2,minutes=750,X=80,Z=80};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.heat=35;g.camp.nextRaid=2;g.locker.Add(Item.Food,4);
        if(actors){g.enemies.Add(new Infected(1001,5,15));g.enemies.Add(new Infected(1002,6,-15));}
        g.Refresh(true);return g;
    }
    [Test] public void PhysicalWaveUsesActualExistingActorsAndRemoteBreachCostsRealSupplies()
    {
        var g=Setup();float z=g.enemies[0].z;
        g.Advance(5);Assert.True(g.camp.physicalRaid);Assert.Greater(g.camp.warning,0);
        Assert.AreEqual(2,g.enemies.Count);Assert.True(g.enemies[0].regional.Active);Assert.AreEqual(1,g.enemies[0].raidAssignment);
        g.Advance(15);Assert.Less(g.enemies[0].z,z-2);Assert.Greater(g.enemies[0].z,1);
        Assert.AreEqual(4,g.locker.Count(Item.Food));
        g.Advance(110);
        Assert.AreEqual(2,g.enemies.Count);Assert.True(g.Open);Assert.Less(g.locker.Count(Item.Food),4);Assert.False(g.camp.physicalRaid);
    }
    [Test] public void ClearedPopulationCannotGeneratePhantomRaid()
    {
        var g=Setup(false);g.Advance(120);
        Assert.False(g.camp.physicalRaid);Assert.AreEqual(0,g.camp.warning);Assert.AreEqual(0,g.enemies.Count);
        Assert.False(g.Open);Assert.AreEqual(4,g.locker.Count(Item.Food));
    }
    [Test] public void SaveMidApproachRetainsSameWaveAndCanBeDefendedByActualGuard()
    {
        var g=Setup();var guard=g.camp.people[1];guard.joined=guard.seen=true;guard.job=Duty.Guard;guard.x=5.7f;guard.z=0;guard.hunger=guard.thirst=5;
        g.camp.sites.Add(new Installation{kind=Facility.Fence,bay=0});
        g.Advance(15);Assert.True(g.camp.physicalRaid);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);
            Assert.True(g.camp.physicalRaid);Assert.AreEqual(2,g.enemies.Count);
            Assert.True(g.enemies.Exists(e=>e.id==1001&&e.raidAssignment==1));
            g.Advance(150);Assert.AreEqual(2,g.enemies.Count);Assert.True(g.enemies.Exists(e=>e.hp<=0));
            Assert.False(g.camp.physicalRaid);Assert.AreEqual(4,g.locker.Count(Item.Food));Assert.False(g.Open);
        }
        finally{File.Delete(f);}
    }
}
