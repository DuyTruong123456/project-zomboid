using System;
using System.Linq;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public class CountyTests
{
    [Test] public void HouseholdRoundTrip()
    {
        var g=new Expedition();
        var h=g.parcels.First(p=>p.plan==Plan.Family);
        var f=h.Find(Fixture.Fridge);var d=h.Find(Fixture.Door);
        g.X=h.x;g.Z=d.Z-1;g.Travel(0);g.Act(d,"Open");
        Assert.IsTrue(d.state.open);
        g.X=f.X+1;g.Z=f.Z;g.Travel(0);
        g.Act(f,"Open");g.Act(f,"Search");g.Travel(.6f);
        Assert.IsFalse(f.state.searched);g.Travel(2f);Assert.IsTrue(f.state.searched);
        g.Act(f,"Take");g.Act(f,"Close");
        Assert.AreEqual(2,f.state.stock);
        var chair=h.Find(Fixture.Chair);
        g.X=chair.X+1;g.Z=chair.Z+.6f;g.Act(chair,"Move");
        if(chair.state.x==0){g.X=chair.X-1;g.Act(chair,"Move");}
        Assert.AreNotEqual(0,chair.state.x);
        var window=h.Find(Fixture.Window);g.X=window.X;g.Z=window.Z-1;g.Act(window,"Break");
        g.bag.Insert(Item.Hammer,47);
        g.Drop(Array.IndexOf(g.bag.ids,(int)Item.Hammer));
        g.bag.Insert(Item.Rucksack,0);g.Equip(Array.IndexOf(g.bag.ids,(int)Item.Rucksack));
        Assert.AreEqual(36,g.bag.limit);
        g.marks.Add(new Mark{x=g.X,z=g.Z,text="reserve"});
        g.X=-82;g.Z=81;g.Travel(1);
        var path=Path.GetTempFileName();
        try
        {
            Assert.IsTrue(SaveSlots.Write(path,g));var r=SaveSlots.Read(path);Assert.NotNull(r);
            var b=r.parcels.First(p=>p.id==h.id);
            Assert.IsTrue(b.Find(Fixture.Window).state.broken);
            Assert.AreEqual(chair.X,b.Find(Fixture.Chair).X,.01);
            Assert.AreEqual(2,b.Find(Fixture.Fridge).state.stock);Assert.IsFalse(b.Find(Fixture.Fridge).state.open);
            Assert.IsTrue(b.Find(Fixture.Door).state.open);
            Assert.AreEqual(36,r.bag.limit);Assert.AreEqual(1,r.marks.Count);
            var drop=r.drops.Single();r.X=drop.X;r.Z=drop.Z;r.Travel(0);r.Act(drop,"Pick up");r.Act(drop,"Pick up");
            Assert.AreEqual(1,r.bag.Count(Item.Hammer));Assert.AreEqual(47,r.bag.wear[Array.IndexOf(r.bag.ids,(int)Item.Hammer)]);
            Assert.Zero(r.drops.Count);
        }
        finally{File.Delete(path);}
    }
    [Test] public void RenamedProductKeepsOldActualSlotRootWithoutOverwritingConflicts()
    {
        var temp=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
        var legacy=Path.Combine(temp,"After the Fall");var current=Path.Combine(temp,"Greywood Silent County");
        Directory.CreateDirectory(legacy);Directory.CreateDirectory(current);
        try
        {
            Assert.AreEqual(current,SaveSlots.ResolveSaveRoot(current,legacy));
            var run=new Expedition{scares=false,day=3,callsign="Rename QA"};
            string old=Path.Combine(legacy,"greywood-1.json");
            Assert.True(SaveSlots.Write(old,run));var before=File.ReadAllBytes(old);
            Assert.AreEqual(legacy,SaveSlots.ResolveSaveRoot(current,legacy));
            var restored=SaveSlots.Read(Path.Combine(SaveSlots.ResolveSaveRoot(current,legacy),"greywood-1.json"));
            Assert.NotNull(restored);Assert.AreEqual("Rename QA",restored.callsign);Assert.AreEqual(3,restored.day);
            CollectionAssert.AreEqual(before,File.ReadAllBytes(old));
            string newSlot=Path.Combine(current,"greywood-2.json");Assert.True(SaveSlots.Write(newSlot,new Expedition{callsign="Separate local run"}));
            Assert.AreEqual(current,SaveSlots.ResolveSaveRoot(current,legacy));CollectionAssert.AreEqual(before,File.ReadAllBytes(old));
            Assert.False(File.Exists(Path.Combine(current,"greywood-1.json")));
        }
        finally{Directory.Delete(temp,true);}
    }
    [Test] public void OldSlotCompatibility()
    {
        string file=SaveSlots.PathFor(1);
        if(File.Exists(file) && !File.ReadAllText(file).Contains("nextDrop"))
            Assert.NotNull(SaveSlots.Read(file),"legacy local run (read only)");
        var path=Path.GetTempFileName();
        try
        {
            File.WriteAllText(path,"{\"version\":1,\"data\":\"{\\\"collected\\\":[0,0,0,0,0,0,0],\\\"enemies\\\":[],\\\"health\\\":81}\"}");
            var g=SaveSlots.Read(path);Assert.NotNull(g);Assert.AreEqual(81,g.health);Assert.GreaterOrEqual(g.parcels.Count,91);
        }
        finally{File.Delete(path);}
    }
    [Test] public void SimulationAndUtilities()
    {
        var g=new Expedition{scares=false};
        foreach(var h in g.parcels)
        {
            g.X=h.x;g.Z=h.z-h.d-1;g.Travel(0);
            var door=h.Find(Fixture.Door);
            if(door==null) { g.X=h.x;g.Z=h.z;g.Travel(.1f);Assert.AreSame(h,g.inside);continue; }
            Assert.IsFalse(g.Clear(g.X,g.Z,h.x,h.z-h.d+1));
            g.Act(door,"Open");Assert.IsTrue(g.Clear(g.X,g.Z,h.x,h.z-h.d+1),h.name);
            g.X=h.x;g.Z=h.z-h.d+1;g.Travel(.1f);
            Assert.AreSame(h,g.inside);
        }
        var shop=g.parcels.Find(p=>p.id==82);
        int searchable=0;foreach(var o in shop.items) if(o.Container && o.state.stock>0) searchable++;
        Assert.GreaterOrEqual(searchable,6);
        Assert.AreEqual(9,g.explored.Count);int population=g.enemies.Count;
        var watch=System.Diagnostics.Stopwatch.StartNew();
        for(int j=0;j<600;j++)g.Step(0,0,false,true,false,1f/60);
        Debug.Log("County 600 simulation frames ms "+watch.Elapsed.TotalMilliseconds+" population "+population);
        Assert.AreEqual(population,g.enemies.Count);
        var panel=g.inside.Find(Fixture.Panel);g.X=panel.X-.95f;g.Z=panel.Z;
        g.Act(panel,"Switch on");Assert.IsTrue(g.inside.Power);
    }
    [Test] public void EnemyAttackHasOneContactAndCanMiss()
    {
        var g=new Expedition();g.enemies.Clear();var e=new Infected(7,.99f,0);g.enemies.Add(e);
        g.Think(.01f,false);Assert.AreEqual(100,g.health);
        g.X=-2;g.Think(.4f,false);Assert.AreEqual(100,g.health);
        g.X=0;e.cooldown=0;g.Think(.01f,false);g.Think(.4f,false);g.Think(.04f,false);Assert.AreEqual(88,g.health);
        e.cooldown=0;g.Think(.01f,false);g.Think(.4f,false);Assert.Greater(g.grab,0);
        g.Push();Assert.Zero(g.grab);Assert.Greater(e.x,1.1f);
        g.pushTime=0;g.Attack(false,-1,0);Assert.AreEqual(65,e.hp);
        g.weaponDelay=0;g.Attack(false,1,0);Assert.Less(e.hp,65);Assert.Greater(g.clubWear,0);
    }
}
