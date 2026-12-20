using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentDevelopmentTests
{
    [System.Serializable] sealed class OldRecord {public int version=1;public string data;public bool ended=false;}
    [Test] public void LearnedDutiesAndRecoverySurviveReload()
    {
        var g=new Expedition{day=2};var p=g.camp.people[1];p.dutyPractice[(int)Duty.Builder]=5;
        p.dutyPracticeDay=2;p.dutyPracticeToday[(int)Duty.Builder]=2;p.resting=true;p.fatigue=87;p.job=Duty.Builder;
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            p=loaded.camp.people[1];Assert.AreEqual(2,p.Skill(Duty.Builder));Assert.AreEqual(3,p.Skill(Duty.Guard));Assert.AreEqual(2,p.PracticeToday(Duty.Builder,2));
            Assert.AreEqual(87,p.fatigue);Assert.True(p.resting);Assert.AreEqual(Duty.Builder,p.job);
        }
        finally{File.Delete(file);}
    }
    [Test] public void OlderCrewSaveKeepsNaturalTradesWithoutPracticeFields()
    {
        var g=new Expedition();
        var data=Regex.Replace(JsonUtility.ToJson(g), "\"(?:dutyPractice|dutyPracticeToday)\":\\[[^\\]]*\\],?", "");
        data=Regex.Replace(data, "\"dutyPracticeDay\":-?[0-9]+,?", "");
        data=Regex.Replace(data, ",(?=})", "");
        Assert.False(data.Contains("dutyPractice"));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            File.WriteAllText(file,JsonUtility.ToJson(new OldRecord{data=data}));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            var p=loaded.camp.people[1];Assert.AreEqual(3,p.Skill(Duty.Guard));Assert.AreEqual(1,p.Skill(Duty.Builder));Assert.AreEqual(0,p.Practice(Duty.Builder));
        }
        finally{File.Delete(file);}
    }
}
