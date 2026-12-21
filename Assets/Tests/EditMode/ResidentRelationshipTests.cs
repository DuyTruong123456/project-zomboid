using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentRelationshipTests
{
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.Refresh(true);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static Expedition RoundTrip(string path,Expedition g)
    {Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void PaidAidWaitsForRealEscortAndPersistsAcrossSave()
    {
        var g=Start();var p=g.camp.people[0];p.x=2;p.z=-8;p.level=0;At(g,2,-7);g.Recruit(p,"Talk");
        int water=g.bag.Count(Item.Water);Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));
        Assert.AreEqual(water-1,g.bag.Count(Item.Water));Assert.True(p.relationshipRescuePending);Assert.AreEqual(0,p.RelationshipLevel);
        g.Recruit(p,"Follow");Assert.True(p.escort);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.True(p.relationshipRescuePending);Assert.True(p.escort);Assert.AreEqual(0,p.RelationshipLevel);
            At(g,5,0);for(int i=0;i<180&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
            Assert.True(p.joined);Assert.AreEqual(Resident.BondRescue,p.relationshipEvidence);Assert.False(p.relationshipRescuePending);
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.AreEqual(1,p.RelationshipLevel);Assert.False(p.relationshipRescuePending);
            Assert.AreEqual(1,g.entries.FindAll(e=>e.EndsWith("Personal bond strengthened • "+p.Name+" • Grateful companion")).Count);
        }
        finally{File.Delete(path);}
    }
    [Test] public void PaidMeaningfulSupplyCooldownAndOneTimeEvidenceSurviveSave()
    {
        var g=Start();var p=g.camp.people[0];p.joined=p.seen=true;p.homeId=0;p.level=0;p.x=5.5f;p.z=0;p.hunger=80;p.thirst=5;At(g,6,0);
        Assert.True(g.Supply(p,Item.Food).Contains(p.Name));Assert.AreEqual(0,g.bag.Count(Item.Food));Assert.AreEqual(Resident.BondFood,p.relationshipEvidence);
        int cooldown=p.relationshipAidUntil;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.AreEqual(cooldown,p.relationshipAidUntil);Assert.AreEqual(1,p.RelationshipLevel);
            p.thirst=80;g.Supply(p,Item.Water);Assert.AreEqual(25,p.thirst);Assert.AreEqual(1,p.RelationshipLevel);
            g.Advance(720);At(g,p.x+.5f,p.z);p.hunger=80;g.bag.Add(Item.Food);g.Supply(p,Item.Food);
            Assert.AreEqual(1,p.RelationshipLevel);Assert.AreEqual(cooldown,p.relationshipAidUntil);
            p.thirst=80;g.bag.Add(Item.Water);g.Supply(p,Item.Water);Assert.AreEqual(Resident.BondFood|Resident.BondWater,p.relationshipEvidence);
            g=RoundTrip(path,g);p=g.camp.people[0];Assert.AreEqual(2,p.RelationshipLevel);Assert.Greater(p.relationshipAidUntil,cooldown);
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord{public int version=1;public string data;public bool ended;}
    [Test] public void LegacyRecruitedResidentDoesNotGetFabricatedTrust()
    {
        var g=Start();var p=g.camp.people[0];p.joined=p.aided=p.seen=true;p.homeId=0;p.level=0;p.x=5;p.z=1;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:relationshipEvidence|relationshipAidUntil|relationshipRescuePending)\\\":(?:true|false|[0-9]+)","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            p=g.camp.people[0];Assert.True(p.joined&&p.aided);Assert.AreEqual(0,p.RelationshipLevel);Assert.AreEqual(0,p.relationshipAidUntil);Assert.False(p.relationshipRescuePending);
            g.Progress();Assert.AreEqual(0,p.RelationshipLevel);
        }
        finally{File.Delete(path);}
    }
    [Test] public void RelationshipLabelsAndProperNamesAreBilingual()
    {
        foreach(string label in new[]{"Personal bond","Rest comfort","Bond unformed","Grateful companion","Established bond","Close companion bond","Rescued to safety","Fed when hungry","Given needed water","Treated injury","Courier rescued","Personal bond strengthened • Linh • Grateful companion"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
        StringAssert.Contains("Linh",FieldLocalization.Translate("Personal bond strengthened • Linh • Grateful companion",true));
    }
}
