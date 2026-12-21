using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ReadingCornerTests
{
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.65f);g.Act(o,action);}
    static Expedition ActualRescue()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};
        g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var school=g.ByKey(Parcel.School);
        Use(g,school.items.Find(o=>o.label=="Principal's key file"),"Inspect");
        Use(g,school.above.items.Find(o=>o.label=="Class 2B barricade"),"Release");
        var p=g.ReadingMaya;At(g,p.level,p.x,p.z-.35f);
        g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));Assert.False(g.ReadingCornerActive);
        g.Recruit(p,"Follow");Assert.True(p.escort);
        var b=g.Base(p.homeId);p.level=0;p.x=b.GateX;p.z=b.GateZ;At(g,0,b.GateX,b.GateZ);
        for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);At(g,0,p.x+.7f,p.z);Assert.True(g.ReadingCornerActive);return g;
    }
    static Fitting Shelf(Expedition g)=>g.ByKey(Parcel.School).items.Find(o=>o.label=="Library");
    static void RecoverBook(Expedition g)
    {
        var shelf=Shelf(g);Use(g,shelf,"Open");Use(g,shelf,"Search");g.Travel(4);Use(g,shelf,"Take");
        Assert.AreEqual(1,shelf.state.stock);Assert.True(g.ReadingCornerReady);Assert.True(g.TrackReadingCorner());
    }
    static Expedition RoundTrip(string path,Expedition g)
    {Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void ActualRecoveredBookAndMayaGiftPersistAcrossSaves()
    {
        var g=ActualRescue();RecoverBook(g);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.True(g.ReadingCornerReady);Assert.AreEqual(1,g.ReadingRecoveredBooks);Assert.AreEqual(Expedition.ReadingCornerTracking,g.tracking);
            var p=g.ReadingMaya;Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(p.x,x);Assert.AreEqual(p.z,z);
            Assert.AreEqual("Meet Maya safely at her settlement",g.GiveReadingCornerBook());At(g,0,p.x+.7f,p.z);
            int before=g.bag.Count(Item.Journal),bond=p.RelationshipLevel,points=g.MissionSkillPoints;
            Assert.AreEqual("Book shared with Maya",g.GiveReadingCornerBook());
            Assert.AreEqual(before-1,g.bag.Count(Item.Journal));Assert.AreEqual(bond,p.RelationshipLevel);Assert.AreEqual(points,g.MissionSkillPoints);
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.ReadingGifted,g.readingCornerStatus);Assert.AreEqual(0,g.readingCornerBase);
            Assert.AreEqual(before-1,g.bag.Count(Item.Journal));Assert.AreEqual(1,Shelf(g).state.stock);
            Assert.AreEqual("Maya already received her book",g.GiveReadingCornerBook());
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord{public int version=1;public string data;public bool ended;}
    [Test] public void LegacyRealRescueAndLibraryRecoveryAreNotRepeatedOrFabricated()
    {
        var g=ActualRescue();RecoverBook(g);g.tracking=0;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:readingCornerStatus|readingCornerBase)\\\":-?[0-9]+","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.AreEqual(1,g.ReadingRecoveredBooks);Assert.False(g.ReadingCornerActive);g.Progress();Assert.False(g.ReadingCornerActive);
            var p=g.ReadingMaya;At(g,0,p.x+.7f,p.z);Assert.True(g.ReadingCornerReady);
            p.hp=5;p.bleedRate=3;p.woundSeverity=90;g.Advance(40);
            Assert.AreEqual(0,p.hp);Assert.AreEqual(Expedition.ReadingLost,g.readingCornerStatus);Assert.AreEqual(1,g.bag.Count(Item.Journal));
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.ReadingLost,g.readingCornerStatus);Assert.False(g.ReadingCornerActive);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ReadingCornerLabelsAndProperNamesAreBilingual()
    {
        foreach(string label in new[]{"Maya's reading corner","MAYA'S READING CORNER","Maya asks for a library book","Recover a book from Willow library","Give Maya a book","Maya received a real library book • Greywood","Book shared with Maya"})
        {
            Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));
        }
        StringAssert.EndsWith("Greywood",FieldLocalization.Translate("Maya received a real library book • Greywood",true));
    }
}
