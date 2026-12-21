using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ListenerOrientTests
{
    [Test] public void ActualListenerOrientationAndPriorities()=>ListenerOrientChecks.Run();
    [Test] public void SaveResumesFiniteInitialOrientationWithoutNewCue()
    {
        var g=ListenerOrientChecks.RoadListener(out var e);
        for(int i=0;i<2;i++)g.Think(.05f,true);
        Assert.True(e.ListeningForCue);float time=e.listenerOrientTime,cooldown=e.listenerOrientCooldown,x=e.x,z=e.z;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var walker=copy.enemies[0];Assert.True(walker.ListeningForCue);
            Assert.AreEqual(time,walker.listenerOrientTime,.001);Assert.AreEqual(cooldown,walker.listenerOrientCooldown,.001);
            Assert.AreEqual(e.tx,walker.tx,.001);Assert.AreEqual(e.tz,walker.tz,.001);
            copy.Think(.05f,true);Assert.AreEqual(x,walker.x,.001);Assert.AreEqual(z,walker.z,.001);
            for(int i=0;i<18;i++)copy.Think(.05f,true);
            Assert.False(walker.ListeningForCue);Assert.Greater(Expedition.Distance(x,z,walker.x,walker.z),.3f);
            var legacy=JsonUtility.FromJson<Infected>("{\"id\":9961,\"hp\":60,\"variant\":5,\"intent\":1}");
            legacy.NormalizeVariant();Assert.Zero(legacy.listenerOrientTime);Assert.Zero(legacy.listenerOrientCooldown);
        }
        finally{File.Delete(path);}
    }
}
