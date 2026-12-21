using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class RegentVigilTests
{
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.7f);g.Act(o,action);g.Progress();}
    static Expedition Open()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var cinema=g.ByKey(Parcel.Cinema);var booth=cinema.above;var gate=cinema.items.Find(o=>o.label==Parcel.ScreenGate);
        Use(g,cinema.items.Find(o=>o.label==Parcel.CinemaLedger),"Inspect");Use(g,booth.Find(Fixture.Panel),"Switch on");
        Use(g,booth.items.Find(o=>o.label==Parcel.CinemaControl),"Inspect");Assert.False(g.RegentVigilActive);
        Use(g,gate,"Release");Assert.True(g.RegentVigilActive);Assert.True(g.TrackRegentVigil());return g;
    }
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [TestCase(true)]
    [TestCase(false)]
    public void ActualTimedVigilAndHistoricalBreakerChoicePersist(bool lit)
    {
        var g=Open();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var h=g.ByKey(Parcel.Cinema);var booth=h.above;
            Use(g,booth.Find(Fixture.InnerDoor),"Open");Use(g,booth.items.Find(o=>o.label=="Final screening"),"Inspect");
            Assert.AreEqual(1,g.regentVigilChecks);g=RoundTrip(g,path);
            Assert.AreEqual(1,g.regentVigilChecks);Assert.AreEqual(Expedition.RegentVigilTracking,g.tracking);
            h=g.ByKey(Parcel.Cinema);booth=h.above;
            var seat=h.items.Find(o=>o.label=="Auditorium seat");
            // Actual seat Rest cannot count while a living infected remains here.
            var e=new Infected(99992,seat.X+.5f,seat.Z+.5f);g.enemies.Add(e);
            Use(g,seat,"Rest");Assert.AreEqual(1,g.regentVigilChecks);e.hp=0;
            float time=g.MealNow;Use(g,seat,"Rest");Assert.GreaterOrEqual(g.MealNow-time,9.99f);Assert.AreEqual(3,g.regentVigilChecks);
            g=RoundTrip(g,path);Assert.AreEqual(3,g.regentVigilChecks);h=g.ByKey(Parcel.Cinema);booth=h.above;
            if(!lit){Use(g,booth.Find(Fixture.Panel),"Switch off");Use(g,h.Find(Fixture.Panel),"Switch off");}
            Use(g,h.items.Find(o=>o.label==Parcel.CinemaLedger),"Inspect");
            Assert.False(g.RegentVigilCanFile(!lit));Assert.True(g.RegentVigilCanFile(lit));int points=g.MissionSkillPoints;
            Assert.AreEqual("Vigil filed",g.FileRegentVigil(lit));g=RoundTrip(g,path);h=g.ByKey(Parcel.Cinema);booth=h.above;
            Assert.AreEqual(lit?Expedition.RegentVigilLit:Expedition.RegentVigilDark,g.regentVigilStatus);
            Assert.AreEqual(lit,h.Power);Assert.AreEqual(lit,booth.Power);Assert.True(g.cinemaProjection);
            Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual("Vigil already filed",g.FileRegentVigil(!lit));
        }
        finally{File.Delete(path);}
    }
    [Test] public void RegentVigilLabelsAreBilingual()
    {
        foreach(string label in new[]{"Regent's last audience","REGENT'S LAST AUDIENCE","Regent remembers its last audience","Ten minutes kept for Regent's last audience","File the cinema dark","Vigil filed"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
