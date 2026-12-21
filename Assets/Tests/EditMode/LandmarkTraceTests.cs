using System.Collections.Generic;
using Greywood;
using NUnit.Framework;

public sealed class LandmarkTraceTests
{
    static IEnumerable<Parcel> Landmarks()
    {
        foreach(var h in County.Generate())
        {
            if(!LandmarkTracePlanner.Supports(h))continue;
            yield return h;
            if(h.above!=null && LandmarkTracePlanner.Supports(h.above))yield return h.above;
        }
    }
    [Test] public void EightLandmarkFloorsHaveSafeDeterministicDecorations()
    {
        int floors=0;var kinds=new HashSet<LandmarkTraceKind>();
        foreach(var h in Landmarks())
        {
            floors++;int original=h.items.Count;
            var full=LandmarkTracePlanner.Layout(h);
            var repeat=LandmarkTracePlanner.Layout(h);
            var economy=LandmarkTracePlanner.Layout(h,true);
            Assert.That(full.Count,Is.InRange(1,LandmarkTracePlanner.FullCap),h.name);
            Assert.That(economy.Count,Is.InRange(1,LandmarkTracePlanner.EconomyCap),h.name);
            Assert.AreEqual(full.Count,repeat.Count,h.name);
            var rooms=new HashSet<int>();
            foreach(var p in economy)Assert.True(rooms.Add(p.room),h.name+" economy room limit");
            for(int i=0;i<full.Count;i++)
            {
                var p=full[i];var q=repeat[i];kinds.Add(p.kind);
                Assert.AreEqual(p.fixture,q.fixture);Assert.AreEqual(p.kind,q.kind);
                Assert.AreEqual(p.room,q.room);Assert.AreEqual(p.x,q.x);Assert.AreEqual(p.z,q.z);
                Assert.True(LandmarkTracePlanner.Clear(h,p.x,p.z,p.room),h.name);
                Assert.AreEqual(h.Room(p.x,p.z),p.room,h.name);
                var source=h.items.Find(o=>o.id==p.fixture);
                Assert.NotNull(source);Assert.True(LandmarkTracePlanner.TryKind(h,source,out var kind));Assert.AreEqual(p.kind,kind);
                for(int j=0;j<i;j++)
                    Assert.GreaterOrEqual(Expedition.Distance(p.x,p.z,full[j].x,full[j].z),1.54f,h.name);
            }
            Assert.AreEqual(original,h.items.Count,"No gameplay fittings added: "+h.name);
        }
        Assert.AreEqual(8,floors);
        Assert.AreEqual(8,kinds.Count,"Each site exposes two distinct visual narratives.");
    }
    [Test] public void OpenDoorAndBothStairLandingsStayClear()
    {
        foreach(var h in Landmarks())
        {
            foreach(var f in h.items)
            {
                if(!f.Passage && f.kind!=Fixture.Stairs)continue;
                bool previous=f.state.open;f.state.open=true;
                Assert.False(LandmarkTracePlanner.Clear(h,f.X,f.Z,h.Room(f.X,f.Z)),h.name);
                f.state.open=previous;
            }
            var stairs=h.Find(Fixture.Stairs);
            var other=(h.above??h.below)?.Find(Fixture.Stairs);
            if(stairs!=null && other!=null)
            {
                float x=(stairs.X+other.X)*.5f,z=(stairs.Z+other.Z)*.5f;
                Assert.False(LandmarkTracePlanner.Clear(h,x,z,h.Room(x,z)),h.name+" continuous flight");
            }
        }
        var ordinary=County.Generate().Find(h=>h.id==19);
        Assert.False(LandmarkTracePlanner.Supports(ordinary));Assert.AreEqual(0,LandmarkTracePlanner.Layout(ordinary).Count);
    }
}
