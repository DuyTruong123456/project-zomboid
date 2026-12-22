using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class BloodTraceTests
{
    [Test] public void ActualShortLivedBleedingTraces()=>BloodTraceChecks.Run();
    [Test] public void CombatContactEventsAreNotPersistedOrReplayed()
    {
        var g=BloodTraceChecks.ImpactScene(out var victim);g.Attack(false,0,1,ZoneHit.Torso);Assert.AreEqual(1,g.combatImpacts.Count);
        int hp=victim.hp;string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.Zero(copy.combatImpacts.Count);Assert.AreEqual(0,copy.combatImpactSerial);
            Assert.AreEqual(hp,copy.enemies.Find(e=>e.id==victim.id).hp);
        }
        finally{File.Delete(path);}
    }
    [Test] public void SaveRetainsFiniteTraceAndPreviouslyExaminedId()
    {
        var g=BloodTraceChecks.NearbyClue(out var e);g.Think(.05f,true);
        int id=e.lastBloodTrace;Assert.Greater(id,0);
        var mark=g.bloodTraces.Find(m=>m.id==id);Assert.NotNull(mark);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var old=copy.bloodTraces.Find(m=>m.id==id);var walker=copy.enemies[0];Assert.NotNull(old);
            Assert.AreEqual(mark.x,old.x,.001);Assert.AreEqual(mark.z,old.z,.001);Assert.AreEqual(mark.life,old.life,.001);
            Assert.AreEqual(id,walker.lastBloodTrace);Assert.AreEqual(g.bloodTraceSerial,copy.bloodTraceSerial);
            copy.bloodTraces.RemoveAll(m=>m.id!=id);walker.intent=Intent.Idle;walker.heardWeight=0;
            copy.Think(.05f,true);Assert.AreEqual(Intent.Idle,walker.intent);Assert.AreEqual(id,walker.lastBloodTrace);
            copy.Advance(20);Assert.Zero(copy.bloodTraces.Count);
        }
        finally{File.Delete(path);}
    }
    [Test] public void VietnameseTraceWarning()
        =>Assert.AreEqual("Chảy máu • xác sống nhận ra dấu vết",FieldLocalization.Translate("Bleeding • infected notice tracks",true));
}
