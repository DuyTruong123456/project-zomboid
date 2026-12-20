using NUnit.Framework;
using Greywood;
using System.IO;
public sealed class SimulationTests
{
    [Test] public void SprintAndRest()
    {
        var g=new Expedition();
        for(int i=0;i<35;i++) g.Step(1,-1,true,false,false,.02f);
        Assert.Less(g.Energy,.95f);
        for(int i=0;i<65;i++) g.Step(0,0,false,false,false,.02f);
        Assert.AreEqual(1,g.Energy);
    }

    [Test] public void MissionAndCraftingRoundTrip()
    {
        var g=new Expedition{rested=true};
        g.Loot(4); g.Loot(2);
        g.Craft(2);
        Assert.IsTrue(g.transmitted);
        Assert.AreEqual(0,g.bag.Count(Item.Radio));
        g.Loot(4);
        Assert.AreEqual(0,g.bag.Count(Item.Radio));
        int spare=System.Array.IndexOf(g.bag.ids,(int)Item.Journal);
        if(spare>=0) g.Drop(spare);
        g.bag.Add(Item.Herbs);
        g.Craft(0);
        Assert.AreEqual(1,g.bag.Count(Item.Antiseptic));
        g.bleeding=1; g.Consume(Item.Antiseptic);
        Assert.AreEqual(0,g.bleeding);
        string file=Path.GetTempFileName();
        try
        {
            Assert.IsTrue(SaveSlots.Write(file,g));
            var restored=SaveSlots.Read(file);
            Assert.IsTrue(restored.transmitted);
            Assert.AreEqual(g.crafts,restored.crafts);
            Assert.AreEqual(g.collected,restored.collected);
        }
        finally { File.Delete(file); }
    }
    [Test] public void RangedFireAndNoise()
    {
        var g=new Expedition();
        g.enemies.Clear();
        var a=new Infected(11,2,0);
        var b=new Infected(12,7,0);
        g.enemies.Add(a); g.enemies.Add(b);
        g.Attack(true,1,0);
        Assert.AreEqual(Intent.Dead,a.intent);
        Assert.AreEqual(Intent.Investigate,b.intent);
        Assert.AreEqual(5,g.rounds);
        g.bag.Add(Item.Ammo,5); g.Reload();
        Assert.AreEqual(6,g.rounds);
        Assert.AreEqual(4,g.bag.Count(Item.Ammo));
    }
    [Test] public void WaterIsRenewableOnlyAfterDawn()
    {
        var g=new Expedition{transmitted=true};
        g.Loot(6);
        Assert.IsTrue(g.pump);
        g.Loot(6); g.Loot(6);
        Assert.AreEqual(3,g.bag.Count(Item.Water));
        g.Advance(500); g.Loot(6);
        Assert.AreEqual(5,g.bag.Count(Item.Water));
    }

    [Test] public void BruteCanForceEntry()
    {
        var g=new Expedition{boards=1};
        g.enemies.Clear();
        var brute=new Infected(17,4.7f,0){brute=true};
        g.enemies.Add(brute);
        g.Noise(0,0,11,"gun");
        g.Think(.02f,false);
        Assert.AreEqual(0,g.boards);
        Assert.IsFalse(g.Open);
        for(int i=0;i<145;i++) g.Think(.02f,false);
        Assert.IsTrue(g.Open);
    }

    [Test] public void CrowdAndDistantFreeze()
    {
        var g=new Expedition();
        var distant=new Infected(99,24,21){intent=Intent.Search,memory=4};
        g.enemies.Add(distant);
        var time=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<600;i++)
        {
            if(i%60==0) g.Noise(1,1,32,"gun");
            g.Think(1f/60,false);
        }
        UnityEngine.Debug.Log("600 crowd ticks (ms) "+time.ElapsedMilliseconds);
        Assert.AreEqual(4,distant.memory);
        Assert.AreEqual(100,g.health);
    }
}
