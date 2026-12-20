using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public class RegionalMigrationTests
{
    static Expedition Setup(out Infected a,out Infected b)
    {
        var g=new Expedition{minutes=740,scares=true,silence=999,X=8,Z=0};
        g.enemies.Clear();
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        a=new Infected(1060,-60,-15);b=new Infected(1061,-60,-18);
        g.enemies.Add(a);g.enemies.Add(b);g.Refresh(true);g.Travel(0);g.Advance(1);
        return g;
    }
    [Test] public void NoiseMovesExistingPopulationAndRoutePersists()
    {
        var g=Setup(out var a,out var b);
        Assert.Zero(g.districtNoise[4]);g.Noise(8,0,4,"step");Assert.Zero(g.districtNoise[4]);
        g.Noise(8,0,32,"gun");g.Noise(8,0,32,"gun");
        Assert.Greater(g.districtNoise[4],20);Assert.Zero(g.districtNoise[3]);
        g.Advance(20);
        Assert.True(a.regional.Active||b.regional.Active,"existing district actor has a real route");
        var e=a.regional.Active?a:b;int id=e.id;
        Assert.AreEqual(4,e.regional.destination);Assert.AreEqual(Intent.Roam,e.intent);
        Assert.AreEqual(2,g.enemies.Count);float prior=e.x,priorZ=e.z;
        string path=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(path,g));var restored=SaveSlots.Read(path);
            Assert.NotNull(restored);var copy=restored.enemies.Single(x=>x.id==id);
            Assert.True(copy.regional.Active);Assert.AreEqual(Intent.Roam,copy.intent);
            Assert.AreEqual(e.x,copy.x,.001);Assert.AreEqual(e.z,copy.z,.001);
            CollectionAssert.AreEqual(e.regional.points,copy.regional.points);
            Assert.AreEqual(g.districtNoise[4],restored.districtNoise[4],.001);
            for(int i=0;i<120 && copy.regional.Active;i++)
            {
                float x=copy.x,z=copy.z;restored.Advance(4);
                Assert.LessOrEqual(Expedition.Distance(x,z,copy.x,copy.z),2.8f,"bounded offscreen move");
                Assert.False(restored.parcels.Any(p=>p.Contains(copy.x,copy.z)),"never crosses a building");
                Assert.AreEqual(2,restored.enemies.Count);
            }
            Assert.False(copy.regional.Active);Assert.AreEqual(4,County.Zone(copy.x,copy.z));
            Assert.Greater(Expedition.Distance(prior,priorZ,copy.x,copy.z),10);
            Assert.Greater(restored.DistrictOutdoorInfected(4),0);
            Assert.Less(restored.districtNoise[4],g.districtNoise[4]);Assert.AreEqual(2,restored.enemies.Select(z=>z.id).Distinct().Count());
            copy.hp=0;restored.Advance(120);Assert.Zero(copy.hp);Assert.AreEqual(2,restored.enemies.Count);
        }
        finally{File.Delete(path);}
    }
    [Test] public void OvernightTimeSkipMovesPopulationWithoutRespawning()
    {
        var g=Setup(out var a,out var b);
        g.Noise(8,0,32,"gun");g.Noise(8,0,32,"gun");
        // One large unclaimed-shelter advance must still process historical
        // pressure pulses and bounded travel, not decay the cue before migration.
        g.Advance(240);
        Assert.AreEqual(2,g.enemies.Count);
        Assert.True(County.Zone(a.x,a.z)==4 || County.Zone(b.x,b.z)==4,"migration occurs during time skip");
        Assert.Less(g.districtNoise[4],20);
        Assert.AreEqual(2,g.enemies.Select(e=>e.id).Distinct().Count());
    }
    [Test] public void ParkedWreckStopsOffscreenMigrationAndQuietDayDoesNotMove()
    {
        var g=Setup(out var a,out var b);g.Advance(20);
        Assert.False(a.regional.Active||b.regional.Active);
        g.Noise(8,0,32,"gun");g.Noise(8,0,32,"gun");g.Advance(20);
        var e=a.regional.Active?a:b;
        Assert.True(e.regional.Active);
        float x=e.x,z=e.z;
        float gx=e.regional.X,gz=e.regional.Z;
        // A roadblock directly between today's position and next waypoint.
        float gap=Expedition.Distance(x,z,gx,gz);
        Assert.Greater(gap,2);
        float k=Math.Min(.65f,2.65f/gap);
        float carX=x+(gx-x)*k,carZ=z+(gz-z)*k;
        var wreck=Vehicle.Create(12,0,carX,carZ,0,0,Wreck.Burnt);
        g.fleet.Add(wreck);
        for(int i=0;i<4;i++)g.Advance(4);
        Assert.Less(Expedition.Distance(x,z,e.x,e.z),1.5f);
        Assert.False(wreck.Contains(e.x,e.z,.15f));
        Assert.AreEqual(2,g.enemies.Count);
    }
    [Test] public void MigratorTransitionsToActiveGameplayAndInvestigatesPlayerNoise()
    {
        var g=Setup(out var a,out var b);
        g.Noise(8,0,32,"gun");g.Noise(8,0,32,"gun");g.Advance(20);
        var e=a.regional.Active?a:b;Assert.True(e.regional.Active);
        for(int i=0;i<15;i++)g.Advance(4);
        float oldX=e.x,oldZ=e.z;
        g.X=e.x-10;g.Z=e.z;g.Refresh(true);g.Travel(0);
        Assert.Less(g.Range(e.x,e.z),24);
        for(int i=0;i<45;i++)g.Step(0,0,false,false,false,.0333f);
        Assert.Greater(Expedition.Distance(oldX,oldZ,e.x,e.z),.6f,"local movement, not a teleport");
        Assert.True(e.regional.Active);
        g.Noise(g.X,g.Z,32,"gun");
        Assert.AreEqual(Intent.Investigate,e.intent,"nearby sound interrupts travel");
        Assert.True(e.regional.Active,"retains its regional destination");
        Assert.AreEqual(2,g.enemies.Count);
    }
}
