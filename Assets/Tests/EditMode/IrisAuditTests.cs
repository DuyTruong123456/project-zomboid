using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class IrisAuditTests
{
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.7f);g.Act(o,action);g.Progress();}
    static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var mall=g.ByKey(Parcel.Mall);var upper=mall.above;
        Use(g,upper.Find(Fixture.Panel),"Switch on");Use(g,upper.Find(Fixture.InnerDoor),"Open");
        Use(g,upper.items.Find(o=>o.label=="Shutter controls"),"Inspect");Use(g,mall.items.Find(o=>o.label=="Outfitters shutter"),"Release");
        At(g,0,mall.x,mall.z);g.Establish();var home=g.Current;home.nextRaid=99;Assert.AreEqual(Parcel.Mall,home.id);
        var p=g.AuditIris;At(g,p.level,p.x,p.z-.8f);g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));
        g.Recruit(p,"Follow");p.level=0;p.x=home.GateX;p.z=home.GateZ;At(g,0,home.GateX,home.GateZ);
        for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);At(g,0,p.x+.7f,p.z);Assert.True(g.IrisAuditActive);Assert.True(g.TrackIrisAudit());return g;
    }
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [TestCase(true)]
    [TestCase(false)]
    public void ActualFiniteStockAndHistoricalChoicePersist(bool reserve)
    {
        var g=Rescue();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var cache=g.IrisAuditCache;Assert.AreEqual(4,cache.state.stock);
            Use(g,cache,"Inspect");Assert.False(g.irisAuditObserved);
            Use(g,cache,"Open");Use(g,cache,"Search");g.Travel(4);Use(g,cache,"Inspect");Assert.True(g.irisAuditObserved);
            int limit=g.bag.limit;g.bag.limit=g.bag.Load;Use(g,cache,"Take");Assert.Zero(g.irisAuditTaken);Assert.AreEqual(4,cache.state.stock);g.bag.limit=limit;
            Use(g,cache,"Take");Assert.AreEqual(1,g.irisAuditTaken);Assert.AreEqual(3,cache.state.stock);
            g=RoundTrip(g,path);cache=g.IrisAuditCache;Assert.AreEqual(3,cache.state.stock);Assert.AreEqual(1,g.irisAuditTaken);Assert.True(g.irisAuditObserved);Assert.AreEqual(Expedition.IrisAuditTracking,g.tracking);
            if(reserve)Use(g,cache,"Close");else for(int i=0;i<3;i++)Use(g,cache,"Take");
            var upper=g.ByKey(Parcel.Mall).above;var console=upper.items.Find(o=>o.label=="Shutter controls");
            Use(g,upper.Find(Fixture.Panel),"Switch off");Use(g,console,"Inspect");Assert.False(g.IrisAuditCanFile(reserve));
            Use(g,upper.Find(Fixture.Panel),"Switch on");Use(g,console,"Inspect");
            Assert.True(g.IrisAuditCanFile(reserve));Assert.False(g.IrisAuditCanFile(!reserve));int points=g.MissionSkillPoints;
            Assert.AreEqual("Mall audit filed",g.FileIrisAudit(reserve));g=RoundTrip(g,path);
            Assert.AreEqual(reserve?Expedition.IrisAuditReserved:Expedition.IrisAuditRecovered,g.irisAuditStatus);
            Assert.AreEqual(reserve?3:0,g.IrisAuditRemaining);Assert.AreEqual(reserve?1:4,g.irisAuditTaken);
            Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual("Mall audit already filed",g.FileIrisAudit(!reserve));
            if(reserve)
            {
                cache=g.IrisAuditCache;Use(g,cache,"Open");Use(g,cache,"Take");Assert.AreEqual(2,cache.state.stock);
                Assert.AreEqual(3,g.IrisAuditRemaining);Assert.AreEqual(1,g.irisAuditTaken);
            }
        }
        finally{File.Delete(path);}
    }
    [Test] public void ActualIrisLossAndBilingualAuditLabels()
    {
        var g=Rescue();g.AuditIris.hp=0;g.Progress();Assert.AreEqual(Expedition.IrisAuditLost,g.irisAuditStatus);Assert.False(g.IrisAuditActive);
        foreach(string label in new[]{"Iris's mall audit","IRIS'S MALL AUDIT","Iris asks you to audit a remaining mall cache","Personally recovered","File reserve left","Mall audit filed"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
