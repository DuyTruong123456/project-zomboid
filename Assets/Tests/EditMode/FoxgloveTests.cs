using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class FoxgloveTests
{
    [Test] public void AnOldPositionOnNewHutWallLoadsAtClearNearbyGround()
    {
        var g=new Expedition{X=Foxglove.X+Foxglove.W,Z=Foxglove.Z,minutes=740};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.That(Expedition.Distance(loaded.X,loaded.Z,g.X,g.Z),Is.GreaterThan(.1f).And.LessThan(8));
            Assert.False(loaded.obstacles.Exists(b=>b.Overlaps(loaded.X,loaded.Z)));
        }
        finally{File.Delete(file);}
    }
    [Test] public void FourthFieldLeadAndCampEncounterPersist()
    {
        var g=new Expedition{X=0,Z=0,Done=true,scares=false};
        Assert.True(g.StartFieldLead(Expedition.FoxgloveLead));g.foxgloveBriefed=true;g.fieldLeadStep=1;g.surveyed.Add(Foxglove.Encounter);
        var box=g.ByKey(Foxglove.Hut).items.Find(o=>o.id==Foxglove.Cache);
        box.state.locked=false;box.state.stock=1;g.changes.Add(box.state);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(Expedition.FoxgloveLead,loaded.ActiveFieldLead);Assert.AreEqual(1,loaded.fieldLeadStep);
            Assert.True(loaded.foxgloveBriefed);Assert.True(loaded.surveyed.Contains(Foxglove.Encounter));
            box=loaded.ByKey(Foxglove.Hut).items.Find(o=>o.id==Foxglove.Cache);
            Assert.False(box.state.locked);Assert.AreEqual(1,box.state.stock);
        }
        finally{File.Delete(file);}
    }
}
