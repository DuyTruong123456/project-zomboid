using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class PlayerMoodSaveTests
{
    [Serializable] sealed class LegacyWrapper {public int version=1;public string data;public bool ended;}
    [Test] public void ActualConversationSharedDailyLimitPersists()
    {
        var g=MoodChatChecks.Rescued();var p=g.camp.people[0];Assert.AreEqual("Conversation eased your boredom",g.ChatForComfort(p));
        string path=System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);Assert.AreEqual(g.day,copy.moodChatDay);
            Assert.AreEqual("Already chatted for comfort today",copy.ChatForComfort(copy.camp.people[0]));
            Assert.AreNotEqual("Chat for comfort (10m)",FieldLocalization.Translate("Chat for comfort (10m)",true));
            Assert.AreNotEqual("Conversation eased your boredom",FieldLocalization.Translate("Conversation eased your boredom",true));
        }
        finally{System.IO.File.Delete(path);}
    }
    [Test] public void ActualSaveKeepsReadCooldownAndOldSavesStartNeutral()
    {
        var g=new Expedition{minutes=700,scares=false,silence=999};g.enemies.Clear();g.playerBoredom=70;g.bag.Add(Item.Journal);
        g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);
        Assert.AreEqual("Reading eased your boredom",g.ReadForComfort());Assert.AreEqual(35,g.playerBoredom,.001f);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(35,copy.playerBoredom,.001f);Assert.AreEqual(g.moodReadDay,copy.moodReadDay);
            Assert.AreEqual("Already read for comfort today",copy.ReadForComfort());Assert.AreEqual(1,copy.bag.Count(Item.Journal));
            string old=JsonUtility.ToJson(g);
            foreach(string field in new[]{"playerBoredom","boredomIdleMinutes","moodReadDay"})
            {
                string key="\""+field+"\":-?[0-9.]+";
                old=Regex.Replace(old,","+key+"|"+key+",","");
            }
            File.WriteAllText(path,JsonUtility.ToJson(new LegacyWrapper{data=old}));var legacy=SaveSlots.Read(path);Assert.NotNull(legacy);
            Assert.Zero(legacy.playerBoredom);Assert.Zero(legacy.boredomIdleMinutes);Assert.Zero(legacy.moodReadDay);
            Assert.AreEqual(g.health,legacy.health);Assert.AreEqual(g.playerStress,legacy.playerStress);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ExactMoodStatesActionsAndFeedbackAreBilingual()
    {
        foreach(string label in new[]{"Boredom","Engaged","Restless","Bored","Deeply bored","Read for comfort (15m)","Read today","Carry a real book to read",
            "Visit Maya with her shared book or carry a book","Read in a closed safe shelter","Already read for comfort today",
            "Not bored enough to need a reading break","Reading break interrupted","Reading eased your boredom"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
