using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class SkillTrainingSaveTests
{
    [Serializable] sealed class Envelope {public int version;public string data;public bool ended;}
    [Test] public void LegacySaveWithVisitedNotesDoesNotAutoAwardAndRealStudyPersists()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};
        foreach(var note in SkillTrainingNoteTests.Notes(g))SkillTrainingNoteTests.Reach(g,note);
        string file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            int oldEarned=g.SkillPointsEarned;
            Assert.True(SaveSlots.Write(file,g));
            var env=JsonUtility.FromJson<Envelope>(File.ReadAllText(file));
            env.data=Regex.Replace(env.data,",?\"skillPointTraining\":[^,}]+","").Replace("{,","{");
            Assert.False(env.data.Contains("skillPointTraining"));
            File.WriteAllText(file,JsonUtility.ToJson(env));
            var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(0,loaded.TrainingSkillPoints);Assert.AreEqual(oldEarned,loaded.SkillPointsEarned);
            var note=SkillTrainingNoteTests.Notes(loaded)[0];SkillTrainingNoteTests.Reach(loaded,note);
            loaded.Act(note,"Study training notes");Assert.AreEqual(1,loaded.TrainingSkillPoints);
            Assert.AreEqual(oldEarned+1,loaded.SkillPointsEarned);
            Assert.True(SaveSlots.Write(file,loaded));loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(1,loaded.TrainingSkillPoints);Assert.AreEqual(oldEarned+1,loaded.SkillPointsEarned);
            note=SkillTrainingNoteTests.Notes(loaded)[0];SkillTrainingNoteTests.Reach(loaded,note);
            float minute=loaded.minutes;loaded.Act(note,"Study training notes");
            Assert.AreEqual(minute,loaded.minutes);Assert.AreEqual(1,loaded.TrainingSkillPoints);
        }
        finally{File.Delete(file);}
    }
}
