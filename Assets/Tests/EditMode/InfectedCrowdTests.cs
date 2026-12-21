using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class InfectedCrowdTests
{
    [Test] public void BoundedLocalCrowdMovement()=>InfectedCrowdChecks.Run();
    [Test] public void ExactCrowdAfterSaveRetainsStablePhysicalSteering()
    {
        var g=InfectedCrowdChecks.ShelterCrowd();
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.AreEqual(g.enemies.Count,copy.enemies.Count);
            for(int i=0;i<copy.enemies.Count;i++){Assert.AreEqual(5.8f,copy.enemies[i].x,.0001f);Assert.AreEqual(0,copy.enemies[i].z,.0001f);}
            for(int i=0;i<40;i++){g.Think(.05f,true);copy.Think(.05f,true);}
            for(int i=0;i<copy.enemies.Count;i++)
            {
                Assert.AreEqual(g.enemies[i].id,copy.enemies[i].id);
                Assert.AreEqual(g.enemies[i].x,copy.enemies[i].x,.01f);Assert.AreEqual(g.enemies[i].z,copy.enemies[i].z,.01f);
                Assert.False(copy.obstacles.Exists(b=>b.Overlaps(copy.enemies[i].x,copy.enemies[i].z)));
            }
        }
        finally{File.Delete(path);}
    }
}
