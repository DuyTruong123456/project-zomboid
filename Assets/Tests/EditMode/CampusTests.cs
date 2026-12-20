using Greywood;
using UnityEngine;
using NUnit.Framework;
using System.IO;

public class CampusTests
{
    [Test] public void LoadFourResidentSave()
    {
        var g=new Expedition();
        g.camp.people.RemoveRange(4,g.camp.people.Count-4);
        g.camp.people[0].hp=39;
        Assert.True(g.RestoreCounty());
        Assert.True(g.RestoreCounty());
        Assert.AreEqual(Resident.Names.Length,g.camp.people.Count);
        Assert.AreEqual(39,g.camp.people[0].hp);
        Assert.AreEqual(461,g.camp.people[4].level);
    }

    [Test] public void ReloadActiveEscortBeforeDescending()
    {
        var g=new Expedition{scares=false};
        g.enemies.Clear();g.Claim();g.Claim();
        var upper=g.ByKey(Parcel.School+400);
        var stairs=upper.Find(Fixture.Stairs);
        g.level=upper.Level;g.X=stairs.X;g.Z=stairs.Z;
        var maya=g.camp.people[4];
        maya.aided=maya.talked=maya.seen=maya.escort=true;
        maya.homeId=g.camp.id;
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));
            g=SaveSlots.Read(path);Assert.NotNull(g);
            stairs=g.ByKey(Parcel.School+400).Find(Fixture.Stairs);
            maya=g.camp.people[4];Assert.True(maya.escort);
            g.Act(stairs,"Descend");
            Assert.AreEqual(stairs.house.Level,g.level);
            Assert.AreEqual(0,g.climb);
            StringAssert.Contains(maya.Name,g.notice);
            maya.x=g.X-1; maya.z=g.Z;
            g.Act(stairs,"Descend");
            Assert.AreEqual(0,g.level);
            Assert.AreEqual(0,maya.level);

            g=SaveSlots.Read(path);Assert.NotNull(g);
            stairs=g.ByKey(Parcel.School+400).Find(Fixture.Stairs);
            maya=g.camp.people[4];
            g.Act(stairs,"Leave behind");
            Assert.AreEqual(0,g.level);
            Assert.AreEqual(stairs.house.Level,maya.level);
            Assert.False(maya.escort);
            Assert.True(maya.aided);
        }
        finally{File.Delete(path);}
    }

    [Test] public void CampusAmbushIsHiddenAndLoadedOnce()
    {
        var g=new Expedition{scares=true,silence=1000};
        g.enemies.Clear();
        var site=g.ByKey(Parcel.Mall);
        Assert.True(site.Split);
        g.X=site.x;g.Z=site.z-2;g.Refresh(true);g.Travel(0);
        int id=9000+site.id*10;
        var sleeper=g.enemies.Find(e=>e.id==id);
        Assert.NotNull(sleeper);
        Assert.True(sleeper.Hidden);
        Assert.AreEqual(2,site.Room(sleeper.x,sleeper.z));
        Assert.False(g.Revealed(site,sleeper.x,sleeper.z));
        Assert.False(g.obstacles.Exists(b=>b.Overlaps(sleeper.x,sleeper.z)));
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));
            var restored=SaveSlots.Read(path);Assert.NotNull(restored);
            restored.Travel(0);restored.Travel(0);
            Assert.AreEqual(1,restored.enemies.FindAll(e=>e.id==id).Count);
        }
        finally{File.Delete(path);}
    }

    [Test] public void FireStageUpgradesOldSaveAndKeepsRepairs()
    {
        var g=new Expedition{scares=false};
        g.enemies.Clear();
        g.camp.people.RemoveRange(8,g.camp.people.Count-8);
        g.fires.RemoveAt(4);
        g.fleet.RemoveAll(v=>v.id==Expedition.FireEngineId);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));
            g=SaveSlots.Read(path);Assert.NotNull(g);
            var station=g.ByKey(Parcel.FireStation);var tower=station.above;
            var engine=g.fleet.Find(v=>v.id==Expedition.FireEngineId);
            Assert.NotNull(engine);Assert.AreEqual(Resident.Names.Length,g.camp.people.Count);
            void Use(Fitting o,string action)
            {
                g.level=o.house.Level;g.X=o.X;g.Z=o.Z-.63f;g.Refresh(true);g.Act(o,action);
            }
            var gate=tower.Find(Fixture.InnerDoor);
            Use(station.Find(Fixture.Note),"Inspect");
            var fire=g.fires.Find(f=>f.building==Parcel.FireStation);
            Assert.True(fire.Active);
            Use(gate,"Release");Assert.True(gate.Solid);
            Use(station.Find(Fixture.Panel),"Switch on");
            Use(station.items.Find(o=>o.label==Parcel.WaterManifold),"Charge water main");
            Assert.False(fire.Active);Assert.True(g.fireWaterOnline);
            Use(gate,"Release");Assert.False(gate.Solid);
            g.level=0;g.X=engine.x+1.83f;g.Z=engine.z+.22f;g.Refresh(true);
            Assert.True(g.bag.Add(Item.Hammer));Assert.True(g.bag.Add(Item.Parts,2));
            Assert.That(g.Service(engine,"Fix",0),Does.Contain("serviced"));
            Assert.True(g.Board(engine));
            for(int i=0;i<65;i++)g.Drive(0,0,false,1f/60);
            g.Ignition();Assert.True(engine.running);
            float from=engine.z;
            for(int i=0;i<56;i++)g.Drive(1,0,false,1f/60);
            Assert.Greater(engine.z,from+.25f);
            Assert.True(SaveSlots.Write(path,g));
            var saved=SaveSlots.Read(path);Assert.NotNull(saved);
            Assert.AreEqual(Expedition.FireEngineId,saved.driver);
            Assert.True(saved.fireWaterOnline && saved.Car.parts[0]>=20);
            Assert.AreEqual(1,saved.fleet.FindAll(v=>v.id==Expedition.FireEngineId).Count);
        }
        finally{File.Delete(path);}
    }

    [Test] public void PoliceLockdownBroadcastAndLegacySave()
    {
        var g=new Expedition{scares=false};
        g.enemies.Clear();
        var station=g.ByKey(Parcel.Police);
        var top=station.above;
        var holding=top.items.Find(o=>o.label==Parcel.HoldingGate);
        var evidence=top.items.Find(o=>o.label==Parcel.EvidenceGate);
        var terminal=top.Find(Fixture.Computer);
        var radio=top.Find(Fixture.Radio);
        void Use(Fitting o,string action)
        {
            g.level=o.house.Level;g.X=o.X;g.Z=o.Z-.65f;g.Refresh(true);g.Act(o,action);
        }
        Use(holding,"Release");Assert.True(holding.Solid);
        Use(top.Find(Fixture.Panel),"Switch on");
        Use(terminal,"Inspect");Assert.False(g.detentionOverride);
        Use(station.Find(Fixture.Note),"Inspect");
        Use(terminal,"Inspect");Assert.True(g.detentionOverride);
        Use(radio,"Broadcast");Use(radio,"Broadcast");Assert.AreEqual(1,g.marks.Count);
        Use(holding,"Release");Assert.False(holding.Solid);Assert.True(evidence.Solid);
        g.camp.people.RemoveRange(7,g.camp.people.Count-7);g.camp.people[0].hp=43;
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));
            var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);
            Assert.AreEqual(Resident.Names.Length,loaded.camp.people.Count);
            Assert.AreEqual(43,loaded.camp.people[0].hp);
            Assert.True(loaded.dispatchAccess && loaded.detentionOverride && loaded.dispatchBroadcast);
            Assert.False(loaded.ByKey(Parcel.PoliceFloor).items.Find(o=>o.label==Parcel.HoldingGate).Solid);
            Assert.True(loaded.ByKey(Parcel.PoliceFloor).items.Find(o=>o.label==Parcel.EvidenceGate).Solid);
        }
        finally{File.Delete(path);}
    }

    [Test] public void ReloadInjuriesAndOpenedCell()
    {
        var g=new Expedition{guardPass=true,lockdownOverride=true,level=462,scares=false};
        var site=g.ByKey(462);
        var door=site.Find(Fixture.InnerDoor);
        g.level=0;
        var breaker=site.below.Find(Fixture.Panel);
        g.X=breaker.X;g.Z=breaker.Z;g.Act(breaker,"Switch on");
        g.level=462;g.X=door.X;g.Z=door.Z-1;
        g.Refresh(true);g.Act(door,"Release");
        Assert.False(door.Solid);
        var e=g.enemies[0];e.Sever(5);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));
            var loaded=SaveSlots.Read(path);
            Assert.NotNull(loaded);
            Assert.True(loaded.guardPass && loaded.lockdownOverride && loaded.ByKey(62).Power);
            Assert.False(loaded.ByKey(462).Find(Fixture.InnerDoor).Solid);
            Assert.AreEqual(5,loaded.enemies[0].missing);
            Assert.True(loaded.enemies[0].crawler);
            Assert.Zero(loaded.enemies[0].fresh);
        }
        finally {File.Delete(path);}
    }
}
