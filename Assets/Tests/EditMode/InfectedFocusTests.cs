using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class InfectedFocusTests
{
    [Test] public void VisibleQuarryCommitment()=>InfectedFocusChecks.Run();
    [Test] public void FocusSurvivesSaveAndLegacyRemainsNeutral()
    {
        var g=InfectedFocusChecks.Scene();var e=g.enemies[0];
        g.Think(.05f,false);Assert.AreEqual(-1,e.quarry);
        var p=g.camp.people[0];p.x=e.x;p.z=e.z+g.Range(e.x,e.z)-.25f;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(-1,copy.enemies[0].quarry);copy.Think(.05f,false);
            Assert.AreEqual(-1,copy.enemies[0].quarry);
            var legacy=JsonUtility.FromJson<Infected>("{\"id\":9911,\"hp\":65,\"intent\":2}");
            legacy.CheckSearchSave();Assert.AreEqual(0,legacy.quarry);
        }
        finally{File.Delete(path);}
    }
}
