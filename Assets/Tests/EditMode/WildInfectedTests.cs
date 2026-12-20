using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class WildInfectedTests
{
    static Expedition Lane()
    {
        var g=new Expedition{X=45,Z=40,minutes=720,scares=false,Open=true};
        g.enemies.Clear();g.obstacles.Clear();return g;
    }

    [Test] public void BrambleAmbushWakesOnlyAtCloseRangeAndKeepsItsAppearance()
    {
        var g=Lane();
        var bramble=Infected.Wild(17001,g.X+2.3f,g.Z,InfectedVariant.Bramble);
        g.enemies.Add(bramble);
        g.Think(.1f,false);
        Assert.True(bramble.Hidden);
        bramble.x=g.X+1.7f;g.Think(.1f,false);
        Assert.False(bramble.Hidden);Assert.AreEqual(Intent.Hunt,bramble.intent);
        Assert.AreEqual(InfectedVariant.Bramble,bramble.variant);
        Assert.Greater(bramble.WildSpeed,new Infected(13,0,0).WildSpeed);
    }

    [Test] public void WaderTelegraphsLongReachWhileOrdinaryWalkerMustGetCloser()
    {
        var g=Lane();
        var wader=Infected.Wild(17002,g.X+1.22f,g.Z,InfectedVariant.Wader);
        var normal=new Infected(17003,g.X-1.22f,g.Z);
        g.enemies.Add(wader);g.enemies.Add(normal);
        g.Think(.04f,false);
        Assert.AreEqual(wader.BiteWind,wader.wind,.001f);
        Assert.AreEqual(0,normal.wind);
        Assert.Greater(wader.BiteWind,normal.BiteWind);
        Assert.Less(wader.WildSpeed,normal.WildSpeed);
        for(int i=0;i<18;i++)g.Think(.04f,false);
        Assert.Less(g.health,100);
    }

    [Test] public void CallerAttractsSameLevelInfectedOnceThenRespectsCooldown()
    {
        var g=Lane();
        var caller=Infected.Wild(17004,g.X+4,g.Z,InfectedVariant.Caller);
        var ally=new Infected(17005,g.X+13,g.Z);
        var upstairs=new Infected(17006,g.X+12,g.Z){level=449};
        var sleeper=Infected.Wild(17007,g.X+9,g.Z,InfectedVariant.Bramble);
        g.enemies.AddRange(new[]{caller,ally,upstairs,sleeper});
        int cries=0;g.Sound+=(sound,x,z)=>{if(sound=="caller")cries++;};
        g.Think(.05f,false);
        Assert.AreEqual(1,cries);
        Assert.AreEqual(Intent.Investigate,ally.intent);
        Assert.AreEqual(Intent.Idle,upstairs.intent);
        Assert.True(sleeper.Hidden);Assert.AreEqual(Intent.Idle,sleeper.intent);
        for(int i=0;i<8;i++)g.Think(.05f,false);
        Assert.AreEqual(1,cries);
        Assert.Greater(caller.callDelay,10);
    }

    [Serializable] sealed class TestRecord { public int version; public bool ended; public string data; }
    [Test] public void WildAppearanceAndCooldownRoundTripAndOldInfectedStayClassic()
    {
        var g=Lane();
        var caller=Infected.Wild(17009,g.X+4,g.Z,InfectedVariant.Caller);
        caller.callDelay=8;
        g.enemies.Add(caller);
        var classic=new Infected(17010,g.X+2,g.Z){armored=true,hp=132};
        g.enemies.Add(classic);
        string file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));
            var loaded=SaveSlots.Read(file);
            Assert.NotNull(loaded);
            Assert.AreEqual(InfectedVariant.Caller,loaded.enemies[0].variant);
            Assert.AreEqual(8,loaded.enemies[0].callDelay);
            Assert.True(loaded.enemies[1].armored);
            var old=JsonUtility.FromJson<TestRecord>(File.ReadAllText(file));
            old.data=Regex.Replace(old.data,",?\"(?:variant|callDelay)\":-?\\d+(?:\\.\\d+)?","");
            File.WriteAllText(file,JsonUtility.ToJson(old));
            loaded=SaveSlots.Read(file);
            Assert.NotNull(loaded);
            Assert.AreEqual(InfectedVariant.Classic,loaded.enemies[0].variant);
            Assert.AreEqual(0,loaded.enemies[0].callDelay);
            Assert.True(loaded.enemies[1].armored);
            Assert.AreEqual(132,loaded.enemies[1].hp);
        }
        finally{File.Delete(file);}
    }
}

