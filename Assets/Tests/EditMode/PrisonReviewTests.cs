using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class PrisonReviewTests
{
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.7f);g.Act(o,action);}
    static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var prison=g.ByKey(Parcel.Prison);var upper=prison.above;
        Use(g,prison.items.Find(o=>o.label=="Medic's access card"),"Inspect");Use(g,prison.Find(Fixture.Panel),"Switch on");Use(g,prison.Find(Fixture.Computer),"Inspect");
        Use(g,upper.items.Find(o=>o.kind==Fixture.InnerDoor&&o.X<upper.x),"Release");
        At(g,0,prison.x,prison.z);g.Establish();var home=g.Current;home.nextRaid=99;Assert.AreEqual(Parcel.Prison,home.id);
        var p=g.PrisonOwen;At(g,p.level,p.x,p.z-.35f);g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));
        g.Recruit(p,"Follow");p.level=0;p.x=home.GateX;p.z=home.GateZ;At(g,0,home.GateX,home.GateZ);
        for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);At(g,0,p.x+.7f,p.z);Assert.True(g.PrisonReviewActive);Assert.True(g.TrackPrisonReview());return g;
    }
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [TestCase(true)]
    [TestCase(false)]
    public void RealBunksCameraAndChoicePersist(bool leaveOpen)
    {
        var g=Rescue();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var h=g.ByKey(Parcel.Prison).above;
            Use(g,h.items.Find(o=>o.kind==Fixture.Bed&&o.X<h.x),"Inspect");Assert.AreEqual(1,g.prisonReviewChecks);
            g=RoundTrip(g,path);Assert.AreEqual(1,g.prisonReviewChecks);Assert.AreEqual(Expedition.PrisonReviewTracking,g.tracking);
            h=g.ByKey(Parcel.Prison).above;
            Use(g,h.items.Find(o=>o.kind==Fixture.Bed&&o.X>h.x),"Inspect");Assert.AreEqual(1,g.prisonReviewChecks);
            Use(g,h.items.Find(o=>o.kind==Fixture.InnerDoor&&o.X>h.x),"Release");Use(g,h.items.Find(o=>o.kind==Fixture.Bed&&o.X>h.x),"Inspect");
            var camera=h.items.Find(o=>o.label=="Camera feed");Use(g,camera,"Inspect");Assert.AreEqual(3,g.prisonReviewChecks);
            Use(g,h.Find(Fixture.Panel),"Switch on");Use(g,camera,"Inspect");Assert.AreEqual(7,g.prisonReviewChecks);
            if(!leaveOpen)foreach(var f in h.items.FindAll(o=>o.kind==Fixture.InnerDoor))Use(g,f,"Close");
            Use(g,camera,"Inspect");Assert.True(g.PrisonReviewCanFile(leaveOpen));Assert.False(g.PrisonReviewCanFile(!leaveOpen));
            int points=g.MissionSkillPoints;
            // A real living companion in a surveyed cell blocks the final declaration.
            var p=g.camp.people[1];var bed=h.items.Find(o=>o.kind==Fixture.Bed&&o.X<h.x);
            float x=p.x,z=p.z;int floor=p.level;p.x=bed.X;p.z=bed.Z;p.level=h.Level;
            Assert.False(g.PrisonReviewCanFile(leaveOpen));p.x=x;p.z=z;p.level=floor;
            Assert.AreEqual("Prison review filed",g.FilePrisonReview(leaveOpen));g=RoundTrip(g,path);h=g.ByKey(Parcel.Prison).above;
            Assert.AreEqual(leaveOpen?Expedition.PrisonReviewExit:Expedition.PrisonReviewClosed,g.prisonReviewStatus);
            Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual("Prison review already filed",g.FilePrisonReview(!leaveOpen));
            Assert.True(h.items.FindAll(o=>o.kind==Fixture.InnerDoor).TrueForAll(o=>!o.state.locked&&o.state.open==leaveOpen));
        }
        finally{File.Delete(path);}
    }
    [Test] public void OwenLossAndBilingualLabels()
    {
        var g=Rescue();g.PrisonOwen.hp=0;g.Progress();Assert.AreEqual(Expedition.PrisonReviewLost,g.prisonReviewStatus);Assert.False(g.PrisonReviewActive);
        foreach(string label in new[]{"Owen's prison review","OWEN'S PRISON REVIEW","Owen asks for an empty-cell review at Blackridge","File closed empty gates","Prison review filed","Escape routes left open"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
