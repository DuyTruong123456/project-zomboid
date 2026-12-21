using System.IO;
using Greywood;
using NUnit.Framework;
public sealed class ResidentialFloorWearTests
{
    [Test] public void StableCountyLayoutsAndRealMoveDismantleSavedWithoutNewState()
    {
        var g=new Expedition();g.enemies.Clear();int rooms=0,traces=0;
        foreach(var root in g.parcels)foreach(var h in new[]{root,root.above})
        {
            if(h==null)continue;var full=ResidentialFloorWear.Layout(h);var eco=ResidentialFloorWear.Layout(h,true);
            Assert.LessOrEqual(full.Count,2);Assert.LessOrEqual(eco.Count,1);
            if(eco.Count>0)Assert.AreSame(full[0].fixture,eco[0].fixture);
            if(full.Count>0)rooms++;
            foreach(var t in full)
            {
                traces++;Assert.True(ResidentialFloorWear.Clear(t.fixture));Assert.False(ResidentialFloorWear.Exposed(t.fixture));
                var f=t.fixture;float x=t.footprint.x,z=t.footprint.z;
                f.state.x=.55f;f.state.z=-.55f;Assert.True(ResidentialFloorWear.Exposed(f));
                Assert.AreEqual(x,ResidentialFloorWear.Original(f).x);Assert.AreEqual(z,ResidentialFloorWear.Original(f).z);
                CollectionAssert.AreEqual(full,ResidentialFloorWear.Layout(h));
                f.state.x=f.state.z=0;Assert.False(ResidentialFloorWear.Exposed(f));
                f.state.removed=true;Assert.True(ResidentialFloorWear.Exposed(f));f.state.removed=false;
            }
        }
        Assert.Greater(rooms,80);Assert.Greater(traces,150);
        var house=g.ByKey(2);var chair=house.Find(Fixture.Chair);
        Assert.AreEqual(212,chair.id);Assert.AreSame(chair,ResidentialFloorWear.Layout(house,true)[0].fixture);
        g.X=chair.X+1;g.Z=chair.Z+.6f;g.Refresh(true);g.Act(chair,"Move");
        Assert.True(ResidentialFloorWear.Exposed(chair));Assert.AreNotEqual(chair.x,chair.X);
        g.X=chair.X+1;g.Z=chair.Z;g.Refresh(true);g.Act(chair,"Dismantle");
        Assert.True(chair.state.removed);Assert.True(ResidentialFloorWear.Exposed(chair));
        string path=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);
            var other=loaded.ByKey(house.id);var saved=other.Find(Fixture.Chair);
            Assert.True(saved.state.removed);Assert.True(ResidentialFloorWear.Exposed(saved));
            Assert.AreEqual(chair.x,ResidentialFloorWear.Original(saved).x);
            Assert.AreEqual(chair.z,ResidentialFloorWear.Original(saved).z);
            Assert.AreSame(saved,ResidentialFloorWear.Layout(other,true)[0].fixture);
        }
        finally{File.Delete(path);}
    }
}
