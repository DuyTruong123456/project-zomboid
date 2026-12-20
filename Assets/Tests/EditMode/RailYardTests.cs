using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class RailYardTests
{
    [Test] public void SignalAndReserveStateSurviveReload()
    {
        var g=new Expedition{Done=true,scares=false};Assert.True(g.StartFieldLead(Expedition.RailLead));
        g.freightManifestRead=true;g.fieldLeadStep=2;g.surveyed.Add(RailYard.Encounter);
        var h=g.ByKey(RailYard.Id);var main=h.Find(Fixture.Panel);main.state.on=true;g.changes.Add(main.state);
        var signal=g.RailSignal;signal.state.broken=false;signal.state.on=true;g.changes.Add(signal.state);
        var cache=h.items.Find(o=>o.id==RailYard.Cache);cache.state.locked=false;cache.state.stock=1;g.changes.Add(cache.state);
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.True(loaded.SignalLive);Assert.True(loaded.freightManifestRead);Assert.True(loaded.surveyed.Contains(RailYard.Encounter));
            Assert.AreEqual(Expedition.RailLead,loaded.ActiveFieldLead);Assert.AreEqual(2,loaded.fieldLeadStep);
            cache=loaded.ByKey(RailYard.Id).items.Find(o=>o.id==RailYard.Cache);Assert.False(cache.state.locked);Assert.AreEqual(1,cache.state.stock);
        }
        finally{File.Delete(file);}
    }
    [Test] public void OlderPositionInBoxcarFootprintRelocatesSafely()
    {
        var g=new Expedition{X=RailYard.TrackX,Z=RailYard.WagonZ};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.That(Expedition.Distance(g.X,g.Z,loaded.X,loaded.Z),Is.GreaterThan(.2f).And.LessThan(12));
            Assert.False(loaded.obstacles.Exists(b=>b.Overlaps(loaded.X,loaded.Z)));
        }
        finally{File.Delete(file);}
    }
}
