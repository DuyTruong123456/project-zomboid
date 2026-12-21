using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class PlayerThreatStressTests
{
    static Expedition Fresh(float x=5.2f,float z=-1)
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,x,z);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
    static Infected Pursuer(Expedition g)
    {var e=new Infected(9910,11,-1){intent=Intent.Hunt,quarry=-1,tx=g.X,tz=g.Z};g.enemies.Add(e);return e;}
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [Test] public void ActualVisiblePursuitAndKnownCalmHistoryPersist()
    {
        var g=Fresh();Pursuer(g);g.Advance(25);Assert.Greater(g.playerStress,12);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            float fear=g.playerStress;g=RoundTrip(g,path);Assert.AreEqual(fear,g.playerStress,.001f);Assert.AreEqual(12,g.stressPursuitMinutes,.001f);
            At(g,0,0);g.Advance(6);Assert.Less(g.playerStress,fear);Assert.Greater(g.playerStress,fear-1);
            Assert.AreEqual(6,g.stressPursuitMinutes,.001f);g=RoundTrip(g,path);Assert.AreEqual(6,g.stressPursuitMinutes,.001f);
            g.Advance(30);Assert.Zero(g.stressPursuitMinutes);Assert.Less(g.playerStress,fear-8);
        }
        finally{File.Delete(path);}
    }
    [Test] public void AcceptedBiteAndRealRestAffectStressWithoutDoubleCounting()
    {
        var g=Fresh();g.Advance(.1f);g.enemies.Add(new Infected(9910,g.X-.9f,g.Z){wind=.01f,aimX=1});
        g.Think(.03f,false);Assert.Less(g.health,100);Assert.Greater(g.bleeding,0);Assert.Greater(g.playerStress,5);
        float fear=g.playerStress;g.Advance(.01f);Assert.Less(g.playerStress-fear,.1f);
        var rest=Fresh(0,0);var wait=Fresh(0,0);rest.playerStress=wait.playerStress=60;
        var chair=rest.shelter.Find(Fixture.Chair);At(rest,chair.X,chair.Z-.8f);At(wait,chair.X,chair.Z-.8f);
        rest.Act(chair,"Rest");wait.Advance(10);Assert.Less(rest.playerStress,wait.playerStress-2.5f);
        rest.playerStress=100;wait.playerStress=0;rest.Energy=wait.Energy=.5f;
        rest.Step(0,0,false,false,false,.05f);wait.Step(0,0,false,false,false,.05f);
        Assert.Greater(rest.Energy,.5f);Assert.Less(rest.Energy,wait.Energy);Assert.GreaterOrEqual(rest.StressRecovery,.8799f);
    }
    [Serializable] sealed class LegacyRecord{public int version=1;public string data;public bool ended;}
    [Test] public void EarlierSaveStartsNeutralAndLowHealthDoesNotManufactureStress()
    {
        var g=Fresh(0,0);g.health=55;g.playerStress=76;g.stressPursuitMinutes=10;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"(?:playerStress|stressPursuitMinutes)\\\":-?[0-9.]+","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.Zero(g.playerStress);Assert.Zero(g.stressPursuitMinutes);Assert.AreEqual(55,g.health,.01f);
            g.Advance(5);Assert.Zero(g.playerStress);
        }
        finally{File.Delete(path);}
    }
    [Test] public void BilingualStressStatesAndHiddenThreatGuard()
    {
        foreach(string label in new[]{"Stress","Calm","Uneasy","Tense","High stress","Severe stress","Stamina recovery"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
        var g=Fresh();g.enemies.Add(new Infected(9911,6.4f,-1){injury=Affliction.Ambush});
        g.enemies.Add(new Infected(9912,6.5f,-1){level=449});g.enemies.Add(new Infected(9913,7,-1){zooHealthy=true});
        g.Advance(25);Assert.Zero(g.playerStress);
    }
}
