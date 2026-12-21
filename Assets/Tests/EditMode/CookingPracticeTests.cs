using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CookingPracticeTests
{
    [System.Serializable] sealed class OldRecord { public int version=1;public string data;public bool ended=false; }
    [Test] public void ActualOvenAndCaps(){CookingPracticeChecks.Run();}
    [Test] public void CookingRankAndLegacyFieldsPersist()
    {
        var g=new Expedition{day=3,cookingExperience=10,cookingToday=3,cookingDay=3};
        g.skillExperience=new[]{11,4,20};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);
            Assert.AreEqual(2,copy.SkillRank(PlayerSkill.Cooking));Assert.AreEqual(3,copy.SkillDaily(PlayerSkill.Cooking));Assert.AreEqual(8,copy.CookingMinutes(10));Assert.AreEqual(g.skillExperience,copy.skillExperience);
            var data=Regex.Replace(JsonUtility.ToJson(g),",\"(?:cookingExperience|cookingToday|cookingDay)\":[^,}]+","");
            File.WriteAllText(file,JsonUtility.ToJson(new OldRecord{data=data}));
            copy=SaveSlots.Read(file);Assert.AreEqual(0,copy.SkillXP(PlayerSkill.Cooking));Assert.AreEqual(10,copy.CookingMinutes(10));Assert.AreEqual(g.skillExperience,copy.skillExperience);
        }
        finally{File.Delete(file);}
    }
}
