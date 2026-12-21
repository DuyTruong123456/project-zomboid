using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MarcusWatchTests
{
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static Expedition Watch()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,0,0);g.Claim();g.Claim();g.camp.nextRaid=99;
        var p=g.WatchMarcus;At(g,p.x,p.z-.9f);g.Recruit(p,"Talk");Assert.AreEqual("Ready to travel",g.Recruit(p,"Help"));
        g.Recruit(p,"Follow");p.level=0;p.x=g.camp.GateX;p.z=g.camp.GateZ;At(g,g.camp.GateX,g.camp.GateZ);
        for(int i=0;i<120&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Assert.True(p.joined);At(g,5.2f,-1);p.x=5.5f;p.z=-1;g.Refresh(true);g.Assign(p,Duty.Guard);
        g.enemies.Add(new Infected(9910,11,-1));g.Advance(5);Assert.False(g.MarcusWatchActive);
        g.enemies.Add(new Infected(9911,12,1));g.enemies.Add(new Infected(9912,60,60));g.Advance(5);
        Assert.True(g.MarcusWatchActive);Assert.AreEqual(2,g.marcusWatchCount);Assert.True(g.TrackMarcusWatch());return g;
    }
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [TestCase(true)]
    [TestCase(false)]
    public void GenuineWatchSightingAndSurveyHistoryPersist(bool caution)
    {
        var g=Watch();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(g,path);Assert.AreEqual(2,g.marcusWatchCount);Assert.AreEqual(11,g.marcusWatchX,.001f);
            Assert.AreEqual(Expedition.MarcusWatchTracking,g.tracking);Assert.False(g.MarcusSurveyReady);
            At(g,8.2f,-1);Assert.True(g.MarcusSurveyReady);Assert.AreEqual("Infected seen in route survey",g.SurveyMarcusWatch());Assert.AreEqual(2,g.marcusWatchSurveyCount);
            g=RoundTrip(g,path);Assert.AreEqual(2,g.marcusWatchSurveyCount);
            if(!caution)
            {
                foreach(var e in g.enemies)if(e.id==9910||e.id==9911){e.x=55;e.z=55;}
                At(g,8.2f,-1);Assert.True(g.TrackMarcusSighting());Assert.AreEqual("No infected seen in route survey",g.SurveyMarcusWatch());
            }
            var p=g.WatchMarcus;At(g,p.x-.4f,p.z);Assert.True(g.MarcusWatchReady);int points=g.MissionSkillPoints;
            Assert.AreEqual(caution?"Caution report filed":"No infected seen report filed",g.FileMarcusWatch(caution));
            g=RoundTrip(g,path);Assert.AreEqual(caution?Expedition.MarcusWatchCaution:Expedition.MarcusWatchNoneSeen,g.marcusWatchStatus);
            Assert.AreEqual(caution?2:0,g.marcusWatchSurveyCount);Assert.AreEqual(points,g.MissionSkillPoints);
            Assert.AreEqual("Watch report already filed",g.FileMarcusWatch(!caution));Assert.AreEqual(3,g.enemies.Count);
        }
        finally{File.Delete(path);}
    }
    [Test] public void MarcusLossAndBilingualWatchLabels()
    {
        var g=Watch();g.WatchMarcus.hp=0;g.Progress();Assert.AreEqual(Expedition.MarcusWatchLost,g.marcusWatchStatus);Assert.False(g.MarcusWatchActive);
        foreach(string label in new[]{"Marcus's watch report","MARCUS'S WATCH REPORT","Marcus personally spotted a group at the route","Track sighting","File caution report","No infected seen report filed"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
