using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class TriageAppealTests
{
    static Expedition Setup(out Resident p)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true,X=80,Z=80};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        p=g.camp.people[0];p.joined=p.seen=true;p.homeId=0;p.level=0;p.x=5.5f;p.z=1;p.hunger=p.thirst=5;
        p.hp=50;p.bleedRate=1.2f;p.woundSeverity=75;g.Refresh(true);return g;
    }
    static Expedition RoundTrip(string path,Expedition g){Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void SustainedInjuryActiveTrackerAndPaidStabilizationPersistThroughSave()
    {
        var g=Setup(out var p);g.Advance(5);Assert.False(g.MedicalAppealActive);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.AreEqual(5,p.medicalCriticalMinutes,.01f);
            g.Advance(5);Assert.True(g.MedicalAppealActive);Assert.True(g.TrackMedicalAppeal());
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.True(g.MedicalAppealActive);Assert.AreEqual(p,g.MedicalPatient);
            Assert.AreEqual(Expedition.MedicalAppealTracking,g.tracking);Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(p.x,x);Assert.AreEqual(p.z,z);
            g.X=p.x+.8f;g.Z=p.z;g.Refresh(true);g.Travel(0);
            while(g.bag.Take(Item.Kit)){}while(g.locker.Take(Item.Kit)){}
            Assert.AreEqual("Need Med kit",g.TreatMedicalAppeal(Item.Kit));
            Assert.True(g.bag.Add(Item.Kit));Assert.True(g.TreatMedicalAppeal(Item.Kit).Contains(p.Name));
            Assert.AreEqual(0,g.bag.Count(Item.Kit));Assert.AreEqual(0,p.bleedRate);Assert.AreEqual(0,p.woundSeverity);
            Assert.AreEqual(Expedition.MedicalStabilized,g.medicalAppealStatus);Assert.AreEqual(1,g.medicalAppealCompleted);
            float morale=p.morale;g=RoundTrip(path,g);g.Progress();Assert.AreEqual(morale,g.camp.people[0].morale,.01f);
            Assert.AreEqual(1,g.medicalAppealCompleted);Assert.AreEqual(0,g.tracking);Assert.AreEqual(Expedition.MedicalStabilized,g.medicalAppealStatus);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ActualUntreatedLossPersistsAndCannotBeTreated()
    {
        var g=Setup(out var p);p.hp=5;p.bleedRate=3;p.woundSeverity=90;g.Advance(10);Assert.True(g.MedicalAppealActive);
        g.Advance(40);Assert.AreEqual(0,p.hp);Assert.AreEqual(Expedition.MedicalLost,g.medicalAppealStatus);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);g.Progress();Assert.AreEqual(Expedition.MedicalLost,g.medicalAppealStatus);
            Assert.AreEqual("No active medical appeal",g.TreatMedicalAppeal(Item.Kit));Assert.AreEqual(0,g.medicalAppealCompleted);
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord{public int version=1;public string data;public bool ended;}
    [Test] public void LegacySaveNeedsNewSustainedEvidenceBeforeReveal()
    {
        var g=Setup(out var p);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:medicalCriticalMinutes|medicalAppealCooldown|medicalAppealStatus|medicalAppealPatient|medicalAppealBase|medicalAppealCompleted|medicalAppealTreated)\\\":(?:true|false|-?[0-9.]+)","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            g.Progress();Assert.False(g.MedicalAppealActive);g.Advance(5);Assert.False(g.MedicalAppealActive);
            g.Advance(5);Assert.True(g.MedicalAppealActive);
        }
        finally{File.Delete(path);}
    }
    [Test] public void BilingualMedicalLabelsPreserveNames()
    {
        foreach(string label in new[]{"Medical appeal","MEDICAL APPEAL","Reach the injured resident","Medical appeal • Hazel","Patient stabilized","Patient lost"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
        StringAssert.EndsWith("Hazel",FieldLocalization.Translate("Medical appeal • Hazel",true));
    }
}
