using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class ReedwaterTests
{
    [Test] public void OpenPondBlocksMovementButNotVision()
    {
        var g=new Expedition{scares=false,X=Reedwater.X,Z=Reedwater.Z+8};
        g.Refresh(true);
        Assert.True(g.Clear(Reedwater.X-2,Reedwater.Z,Reedwater.X+2,Reedwater.Z));
        Assert.False(g.Clear(Reedwater.X-2,Reedwater.Z,Reedwater.X+2,Reedwater.Z,movement:true));
        Assert.True(Reedwater.Pier(Reedwater.X+3.4f,Reedwater.Z));
        Assert.False(Reedwater.Wet(Reedwater.X+3.4f,Reedwater.Z));
        Assert.GreaterOrEqual(Reedwater.Trees.Length,65);
    }
    [Test] public void ForestDiscoveryAndEncountersPersistAndOldWaterSaveCanLoad()
    {
        var g=new Expedition{scares=true,X=Reedwater.PierEnd+1,Z=Reedwater.Z};
        g.enemies.Clear();g.Refresh(true);g.Travel(0);
        Assert.True(g.visited.Contains(Reedwater.ForestVisit)&&g.visited.Contains(Reedwater.PondVisit));
        int count=g.enemies.FindAll(e=>e.id>=16031 && e.id<=16035).Count;
        Assert.AreEqual(5,count);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));
            var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);
            Assert.True(loaded.visited.Contains(Reedwater.PondVisit));
            loaded.Travel(0);
            Assert.AreEqual(count,loaded.enemies.FindAll(e=>e.id>=16031 && e.id<=16035).Count);
            g.X=Reedwater.X;g.Z=Reedwater.Z;
            Assert.True(SaveSlots.Write(path,g));
            var legacy=SaveSlots.Read(path);Assert.NotNull(legacy);
            Assert.False(System.Array.Exists(Reedwater.Pool,b=>b.Overlaps(legacy.X,legacy.Z)));
            Assert.Less(g.Range(legacy.X,legacy.Z),8);
        }
        finally{File.Delete(path);}
    }
}

