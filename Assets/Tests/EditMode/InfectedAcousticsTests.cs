using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class InfectedAcousticsTests
{
    [Test] public void LayeredHearingAndLocalWeather()=>InfectedAcousticsChecks.Run();
    [TestCase(false)][TestCase(true)] public void MuffledLastKnownTargetPersistsOnLoadWithoutOmniscience(bool authored)
    {
        Infected e;var g=authored?InfectedAcousticsChecks.ActualPoliceScene(out e):InfectedAcousticsChecks.MuffledScene(out e);
        float x=e.tx,z=e.tz;string file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);Assert.NotNull(copy);
            var actor=copy.enemies.Find(v=>v.id==e.id);Assert.NotNull(actor);
            Assert.AreEqual(Intent.Investigate,actor.intent);Assert.AreEqual(x,actor.tx,.001f);Assert.AreEqual(z,actor.tz,.001f);
            if(authored){Assert.AreEqual(Parcel.PoliceFloor,actor.level);Assert.AreEqual(-13.347084f,actor.tx,.025f);}
            else Assert.Greater(actor.tx,32.3f);
            Assert.AreEqual(1,copy.enemies.Count);
        }
        finally{File.Delete(file);}
    }
}
