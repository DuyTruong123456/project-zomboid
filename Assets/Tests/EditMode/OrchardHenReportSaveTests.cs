using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class OrchardHenReportSaveTests
{
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [Serializable] sealed class LegacyWrapper {public int version=1;public string data;public bool ended;}
    [Test] public void ActualCareEggMealAndHistoricalFiledStatePersistAndLegacyDoesNotAutoOpen()
    {
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var g=OrchardHenReportModelTests.Care();Assert.True(g.TrackHenReport());float started=g.henReportCareAt;
            g=RoundTrip(g,path);Assert.AreEqual(Expedition.HenReportCaring,g.henReportStatus);Assert.AreEqual(started,g.henReportCareAt,.01f);
            Assert.AreEqual(Expedition.HenReportTracking,g.tracking);
            OrchardHenReportModelTests.CookNew(g);float meal=g.henReportMealAt;
            g=RoundTrip(g,path);Assert.AreEqual(Expedition.HenReportCooked,g.henReportStatus);Assert.AreEqual(meal,g.henReportMealAt,.01f);
            OrchardHenReportModelTests.MeetRowan(g);g.FileHenReport();float filed=g.henReportFiledAt;int food=g.bag.Count(Item.Ration);
            Assert.GreaterOrEqual(filed,meal);g=RoundTrip(g,path);
            Assert.AreEqual(Expedition.HenReportFiled,g.henReportStatus);Assert.AreEqual(filed,g.henReportFiledAt,.01f);
            Assert.AreEqual(food,g.bag.Count(Item.Ration));Assert.AreEqual("Orchard meal report already filed",g.FileHenReport());
            string old=JsonUtility.ToJson(g);
            foreach(string field in new[]{"henReportStatus","henReportCareAt","henReportEggAt","henReportMealAt","henReportFiledAt"})
            {string key="\""+field+"\":-?[0-9.]+";old=Regex.Replace(old,","+key+"|"+key+",","");}
            File.WriteAllText(path,JsonUtility.ToJson(new LegacyWrapper{data=old}));var legacy=SaveSlots.Read(path);Assert.NotNull(legacy);
            Assert.Zero(legacy.henReportStatus);Assert.False(legacy.HenReportActive);Assert.AreEqual(g.henEggs,legacy.henEggs);
            Assert.AreEqual(food,legacy.bag.Count(Item.Ration));Assert.False(ObjectiveInbox.Build(legacy).Any(r=>r.Kind==ObjectiveInboxKind.HenReport));
        }
        finally{File.Delete(path);}
    }
    [Test] public void ActualLabelsAndStageInstructionsAreBilingual()
    {
        var g=new Expedition();
        foreach(int stage in new[]{0,Expedition.HenReportCaring,Expedition.HenReportEgg,Expedition.HenReportCooked,Expedition.HenReportFiled,Expedition.HenReportLost})
        {
            g.henReportStatus=stage;
            foreach(string key in new[]{"Rowan's orchard meal",g.HenReportLabel,g.HenReportObjective,g.HenReportInstruction,"File orchard meal report","Recorded meal","Eggs in nest"})
            {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
        }
    }
}
