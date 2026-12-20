using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class PlayerSkillTests
{
    [System.Serializable] sealed class OldRecord { public int version=1;public string data;public bool ended=false; }
    [Test] public void SkillsAndDailyCapsPersistThroughReload()
    {
        var g=new Expedition{day=2};
        g.skillExperience=new[]{11,4,20};g.skillToday=new[]{3,4,5};g.skillDay=2;
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(2,loaded.SkillRank(PlayerSkill.Trailcraft));Assert.AreEqual(1,loaded.SkillRank(PlayerSkill.Care));Assert.AreEqual(3,loaded.SkillRank(PlayerSkill.Workshop));
            Assert.AreEqual(4,loaded.SkillDaily(PlayerSkill.Care));Assert.AreEqual(0.88f,loaded.GatherMultiplier,.001f);
        }
        finally{File.Delete(file);}
    }
    [Test] public void OldSaveWithNoSkillsStartsAtRankZero()
    {
        var g=new Expedition();
        var data=Regex.Replace(JsonUtility.ToJson(g),",\"(?:skillExperience|skillToday)\":\\[[^\\]]*\\]","");
        data=Regex.Replace(data,",\"skillDay\":[^,}]+","");
        Assert.False(data.Contains("skillExperience"));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            File.WriteAllText(file,JsonUtility.ToJson(new OldRecord{data=data}));
            var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(0,loaded.SkillRank(PlayerSkill.Trailcraft));Assert.AreEqual(1,loaded.GatherMultiplier);
        }
        finally{File.Delete(file);}
    }
}
