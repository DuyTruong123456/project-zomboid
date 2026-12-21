using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class FixtureWearTests
{
    [Test] public void FixtureWearAndDetailSelectionAreStableBoundedAndPassageSafe()
    {
        var county=County.Generate();var families=new HashSet<FixtureWearFamily>();
        foreach(var h in county)
        foreach(var floor in new[]{h,h.above})
        {
            if(floor==null)continue;
            var before=floor.items.Count;
            var large=FixtureWearPlanner.Decals(floor,false);var small=FixtureWearPlanner.Decals(floor,true);
            CollectionAssert.AreEqual(large,FixtureWearPlanner.Decals(floor,false));
            Assert.LessOrEqual(large.Count,FixtureWearPlanner.FullCap);Assert.LessOrEqual(small.Count,FixtureWearPlanner.EconomyCap);
            Assert.AreEqual(new HashSet<int>(large).Count,large.Count);
            for(int i=0;i<small.Count;i++)Assert.AreEqual(large[i],small[i]);
            foreach(var f in floor.items)
            {
                if(f.Passage || SecurityAlarms.Is(f) || f.kind==Fixture.Panel)
                {Assert.False(FixtureWearPlanner.Supports(f));Assert.AreEqual(FixtureWearState.None,FixtureWearPlanner.VisibleState(f));}
                if(!FixtureWearPlanner.Supports(f))continue;
                var a=FixtureWearPlanner.Profile(f);var b=FixtureWearPlanner.Profile(f);
                Assert.AreEqual(a.family,b.family);Assert.AreEqual(a.shade,b.shade);Assert.AreEqual(a.warmth,b.warmth);
                Assert.That(a.shade,Is.InRange(.7f,1f));families.Add(a.family);
            }
            foreach(int id in large)Assert.True(FixtureWearPlanner.DecalCandidate(floor.items.Find(f=>f.id==id)));
            Assert.AreEqual(before,floor.items.Count,"Visual details must never create furnishings.");
        }
        Assert.AreEqual(6,families.Count);
    }
    [Test] public void RealSearchStockConditionAndBreakStatesNeverRevealUnknownContents()
    {
        var h=County.Generate().Find(p=>p.id==19);var fridge=h.Find(Fixture.Fridge);var s=fridge.state;
        var profile=FixtureWearPlanner.Profile(fridge);
        s.open=true;s.searched=false;s.stock=0;
        Assert.AreEqual(FixtureWearState.Weathered,FixtureWearPlanner.VisibleState(fridge));
        Assert.False(FixtureWearPlanner.ContentVisible(fridge));Assert.AreEqual(-1,FixtureWearPlanner.ContentWearTier(fridge));
        s.stock=3;s.condition=24;
        Assert.AreEqual(FixtureWearState.Weathered,FixtureWearPlanner.VisibleState(fridge));
        Assert.AreEqual(-1,FixtureWearPlanner.ContentWearTier(fridge));
        s.searched=true;
        Assert.AreEqual(FixtureWearState.SearchedOpen,FixtureWearPlanner.VisibleState(fridge));Assert.AreEqual(3,FixtureWearPlanner.ContentWearTier(fridge));
        s.condition=99;
        Assert.AreEqual(0,FixtureWearPlanner.ContentWearTier(fridge));Assert.AreEqual(profile.shade,FixtureWearPlanner.Profile(fridge).shade);
        Assert.AreEqual(FixtureWearState.SearchedOpen,FixtureWearPlanner.VisibleState(fridge),"Item condition must not be fixture damage.");
        s.stock=0;
        Assert.AreEqual(FixtureWearState.EmptyOpen,FixtureWearPlanner.VisibleState(fridge));
        Assert.AreEqual(-1,FixtureWearPlanner.ContentWearTier(fridge));
        s.open=false;
        Assert.AreEqual(FixtureWearState.SearchedClosed,FixtureWearPlanner.VisibleState(fridge));
        s.stock=3;Assert.AreEqual(FixtureWearState.SearchedClosed,FixtureWearPlanner.VisibleState(fridge));
        s.broken=true;Assert.AreEqual(FixtureWearState.Broken,FixtureWearPlanner.VisibleState(fridge));
        Assert.Less(FixtureWearPlanner.StateShade(FixtureWearState.Broken),FixtureWearPlanner.StateShade(FixtureWearState.Weathered));
        s.removed=true;Assert.AreEqual(FixtureWearState.None,FixtureWearPlanner.VisibleState(fridge));
        Assert.False(FixtureWearPlanner.ContentVisible(fridge));
        var table=h.Find(Fixture.Table);table.state.stock=1;table.state.condition=50;
        Assert.True(FixtureWearPlanner.ContentVisible(table));Assert.AreEqual(2,FixtureWearPlanner.ContentWearTier(table));
    }
}
