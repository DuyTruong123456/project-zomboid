using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class PumpBlackoutTests
{
    [Serializable] sealed class Envelope {public int version;public string data;public bool ended;}
    [Test] public void GenuineProductionOutageAndActualRelief()=>PumpBlackoutChecks.Run();
    [Test] public void KnownOutageAndTrackingSurviveSaveWithoutDuplicate()
    {
        var g=PumpBlackoutChecks.Setup(out var source,out _);g.Advance(65);
        Assert.True(g.PumpBlackoutActive);Assert.True(g.TrackPumpBlackout());int points=g.MissionSkillPoints;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.AreEqual(Expedition.BlackoutNeedsFuel,copy.pumpBlackoutState);
            Assert.AreEqual(Expedition.BlackoutMissionTracking,copy.tracking);
            Assert.AreEqual(0,copy.pumpBlackoutBay);Assert.True(copy.Destination(out _,out _));
            copy.Advance(5);copy.Progress();Assert.AreEqual(points,copy.MissionSkillPoints);
            // Legacy (pre-mission) fields are completely absent, not reset by UI.
            var old=new Expedition();Assert.True(SaveSlots.Write(path,old));
            var envelope=JsonUtility.FromJson<Envelope>(File.ReadAllText(path));
            envelope.data=Regex.Replace(envelope.data,",?\"(pumpBlackoutState|pumpBlackoutDay|pumpBlackoutBay)\":-?[0-9]+(?=,|})","").Replace("{,","{");
            File.WriteAllText(path,JsonUtility.ToJson(envelope));copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.AreEqual(0,copy.pumpBlackoutState);
            Assert.False(copy.PumpBlackoutActive);Assert.False(copy.PumpBlackoutCompleted);
            g.pumpBlackoutState=98;Assert.True(SaveSlots.Write(path,g));Assert.IsNull(SaveSlots.Read(path));
        }
        finally{File.Delete(path);}
    }
    [Test] public void NewBlackoutObjectivesHaveVietnameseTranslations()
    {
        var g=PumpBlackoutChecks.Setup(out _,out _);g.Advance(65);
        Assert.AreNotEqual(g.PumpBlackoutObjective,FieldLocalization.Translate(g.PumpBlackoutObjective,true));
        Assert.AreNotEqual(g.PumpBlackoutInstruction,FieldLocalization.Translate(g.PumpBlackoutInstruction,true));
        Assert.AreEqual("Cứu viện mất điện trạm bơm",FieldLocalization.Translate("Pump blackout relief",true));
    }
}
