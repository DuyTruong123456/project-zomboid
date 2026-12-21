using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MaraLivingWardSaveTests
{
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [Serializable] sealed class LegacyWrapper {public int version=1;public string data;public bool ended;}
    [Test] public void ActualQueueBatchAndFiledHistoryPersistAndLegacyFirstArcRemainsCompleted()
    {
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var g=MaraLivingWardModelTests.Prepare();Assert.True(g.TrackMaraWard());
            g=RoundTrip(g,path);Assert.AreEqual(Expedition.MaraWardOpen,g.maraWardStatus);
            Assert.AreEqual(Expedition.MaraWardTracking,g.tracking);Assert.True(g.PersonalStoryCompleted);
            StringAssert.StartsWith("Medical supply batch queued",g.QueueMercyClinic(g.MercyClinicStation));g.Advance(30);
            float queued=g.maraWardQueuedAt;g=RoundTrip(g,path);Assert.AreEqual(queued,g.maraWardQueuedAt,.001f);
            Assert.True(g.mercyClinicPending);g.Advance(30);Assert.AreEqual(Expedition.MaraWardBatch,g.maraWardStatus);
            float batch=g.maraWardBatchAt;g=RoundTrip(g,path);Assert.AreEqual(batch,g.maraWardBatchAt,.001f);
            MaraLivingWardModelTests.NearStation(g);Assert.AreEqual("Ward supplies recorded",g.FileMaraWard(false));
            int points=g.SkillPointsEarned;g=RoundTrip(g,path);Assert.AreEqual(Expedition.MaraWardStocked,g.maraWardStatus);
            Assert.AreEqual("Living ward report already filed",g.FileMaraWard(false));Assert.AreEqual(points,g.SkillPointsEarned);
            string old=Regex.Replace(JsonUtility.ToJson(g),",\"maraWard(?:Status|StartBatches|BatchNumber|Patient|TreatmentItem|StartedAt|QueuedAt|BatchAt|TreatmentAt|FiledAt)\":-?[0-9.]+","");
            StringAssert.DoesNotContain("\"maraWardStatus\"",old);
            File.WriteAllText(path,JsonUtility.ToJson(new LegacyWrapper{data=old}));var legacy=SaveSlots.Read(path);Assert.NotNull(legacy);
            Assert.True(legacy.PersonalStoryCompleted);Assert.Zero(legacy.maraWardStatus);Assert.AreEqual(points,legacy.SkillPointsEarned);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ExactMaraSecondChapterLabelsAndInstructionsAreBilingual()
    {
        var g=new Expedition();
        foreach(int id in new[]{0,Expedition.MaraWardOpen,Expedition.MaraWardBatch,Expedition.MaraWardStocked,Expedition.MaraWardTreated})
        {
            g.maraWardStatus=id;
            foreach(string key in new[]{"The living ward","First chapter","Second chapter",g.MaraWardLabel,g.MaraWardObjective,g.MaraWardInstruction,
                "File supplies kept at Mercy","File paid patient treatment","Recorded patient treatment"})
            {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
        }
    }
}
