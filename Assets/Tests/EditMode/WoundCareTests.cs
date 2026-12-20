using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class WoundCareTests
{
    [System.Serializable] sealed class OldRecord
    {
        public int version=1;
        public string data;
        public bool ended=false;
    }
    [Test] public void ConditionAndDressingPersistInSave()
    {
        var g=new Expedition{woundLoad=68,dressing=49,wetness=70};
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(68,loaded.woundLoad);Assert.AreEqual(49,loaded.dressing);
            Assert.That(loaded.WoundRecovery,Is.LessThan(1));
        }
        finally{File.Delete(file);}
    }

    [Test] public void OlderSaveWithoutWoundFieldsStartsWithoutAdditionalCondition()
    {
        var g=new Expedition{health=80,bleeding=1};
        var data=JsonUtility.ToJson(g);
        data=Regex.Replace(data,",\"(?:woundLoad|dressing)\":[^,}]+","");
        Assert.False(data.Contains("woundLoad"));Assert.False(data.Contains("\"dressing\""));
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            File.WriteAllText(file,JsonUtility.ToJson(new OldRecord{data=data}));
            var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(0,loaded.woundLoad);Assert.AreEqual(0,loaded.dressing);Assert.AreEqual(1,loaded.bleeding);
        }
        finally{File.Delete(file);}
    }
}
