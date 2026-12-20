using System;
using System.IO;
using Greywood;
using NUnit.Framework;
public class PassageSiegeTests
{
    static Expedition Setup(out Fitting door)
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        door=g.ByKey(Parcel.Mercy).Find(Fixture.Door);g.X=door.X;g.Z=door.Z+1.1f;g.Refresh(true);g.Travel(0);return g;
    }
    static Infected Outside(Expedition g,Fitting door,int id,bool brute=false,float xOffset=0)
    {
        var e=new Infected(id,door.X+xOffset,door.Z-1.1f){brute=brute};g.enemies.Add(e);return e;
    }
    static void AtDoor(Expedition g,Fitting door)
    {g.X=door.X;g.Z=door.Z+1.1f;g.Refresh(true);g.Travel(0);}
    [Test] public void BruteActuallyBreachesDoorAndWalksThroughOnlyAfterIntegrityFails()
    {
        var g=Setup(out var door);var e=Outside(g,door,9901,true);
        g.Noise(g.X,g.Z,24,"gun");g.Think(.1f,false);
        Assert.Less(door.state.condition,100);Assert.True(door.Solid);
        Assert.False(g.Clear(door.X,door.Z-1.1f,door.X,door.Z+1.1f,movement:true));
        Assert.Less(e.z,door.Z);
        for(int i=0;i<220&&!door.state.broken;i++)g.Think(.1f,false);
        Assert.True(door.state.broken);Assert.AreEqual(0,door.state.condition);Assert.False(door.Solid);
        Assert.True(g.Clear(door.X,door.Z-1.1f,door.X,door.Z+1.1f,movement:true));
        g.X=door.X;g.Z=door.Z+3;g.Travel(0);
        for(int i=0;i<80&&e.z<door.Z+.4f;i++)g.Think(.05f,false);
        Assert.Greater(e.z,door.Z+.1f);
    }
    [Test] public void BoardsAreADistinctFiniteLayerAndRealReinforcementCostsWood()
    {
        var g=Setup(out var door);g.bag.Add(Item.Wood,3);g.Act(door,"Board");Assert.True(door.state.boarded);
        int wood=g.bag.Count(Item.Wood);Outside(g,door,9902,true);g.Noise(g.X,g.Z,24,"gun");g.Think(.1f,false);
        Assert.AreEqual(78,door.state.barricadeIntegrity);Assert.AreEqual(100,door.state.condition);
        g.Act(door,"Reinforce");Assert.AreEqual(100,door.state.barricadeIntegrity);Assert.AreEqual(wood-1,g.bag.Count(Item.Wood));
        for(int i=0;i<220&&door.state.boarded;i++)g.Think(.1f,false);
        Assert.False(door.state.boarded);Assert.AreEqual(100,door.state.condition);Assert.True(door.Solid);
    }
    [Test] public void ClosedDoorWearPersistsAndRepairActuallyCostsScrap()
    {
        var g=Setup(out var door);Outside(g,door,9903);g.Noise(g.X,g.Z,24,"gun");g.Think(.1f,false);
        int hp=door.state.condition;Assert.Less(hp,100);g.enemies.Clear();
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);door=g.ByKey(Parcel.Mercy).Find(Fixture.Door);
            Assert.AreEqual(hp,door.state.condition);AtDoor(g,door);g.bag.Add(Item.Parts);
            int scrap=g.bag.Count(Item.Parts);g.Act(door,"Repair");
            Assert.AreEqual(100,door.state.condition);Assert.AreEqual(scrap-1,g.bag.Count(Item.Parts));
        }finally{File.Delete(f);}
    }
    [Test] public void IdleInfectedDoNotRandomlyBreakDoorsAndOrdinaryInterestExpires()
    {
        var g=Setup(out var door);var e=Outside(g,door,9904);
        for(int i=0;i<160;i++)g.Think(.1f,false);
        Assert.AreEqual(100,door.state.condition);
        g.Noise(g.X,g.Z,24,"gun");for(int i=0;i<250;i++)g.Think(.1f,false);
        Assert.Greater(door.state.condition,0);Assert.Less(door.state.condition,100);
        int hp=door.state.condition;
        for(int i=0;i<100;i++)g.Think(.1f,false);
        Assert.AreEqual(hp,door.state.condition);
        g.Noise(g.X,g.Z,24,"gun");for(int i=0;i<250&&!door.state.broken;i++)g.Think(.1f,false);
        Assert.True(door.state.broken,"renewed noise re-engages the physical barrier attack");
    }
    [Test] public void WindowsAreVulnerableToSustainedAttackButRemainSolidUntilBroken()
    {
        var g=Setup(out var door);var window=g.ByKey(Parcel.Mercy).Find(Fixture.Window);
        g.X=window.X;g.Z=window.Z-1.1f;g.Refresh(true);g.Travel(0);
        var e=new Infected(9910,window.X,window.Z+1.1f);g.enemies.Add(e);
        g.Noise(g.X,g.Z,24,"gun");g.Think(.1f,false);
        Assert.AreEqual(84,window.state.condition);Assert.True(window.Solid);
        for(int i=0;i<200&&!window.state.broken;i++)g.Think(.1f,false);
        Assert.True(window.state.broken);Assert.False(window.Solid);
    }
    [Test] public void MultipleInfectedCombineDamageButSpecialLockedQuestGateIsProtected()
    {
        var g=Setup(out var door);Outside(g,door,9905,false,-.45f);Outside(g,door,9906,false,.45f);Outside(g,door,9907,false,0);
        g.Noise(g.X,g.Z,24,"gun");g.Think(.1f,false);Assert.LessOrEqual(door.state.condition,82);
        for(int i=0;i<160&&!door.state.broken;i++)g.Think(.1f,false);
        Assert.True(door.state.broken);
        var floor=g.ByKey(Parcel.PoliceFloor);
        var gate=floor.items.Find(o=>o.label==Parcel.HoldingGate);
        Assert.True(g.Secured(gate));g.enemies.Clear();g.level=Parcel.PoliceFloor;
        g.X=gate.X;g.Z=gate.Z+1.1f;g.Refresh(true);g.Travel(0);
        g.enemies.Add(new Infected(9908,gate.X,gate.Z-1.1f){brute=true,level=g.level});
        g.Noise(g.X,g.Z,24,"gun");
        for(int i=0;i<200;i++)g.Think(.1f,false);
        Assert.True(gate.state.locked);Assert.True(gate.Solid);Assert.AreEqual(100,gate.state.condition);
    }
}
