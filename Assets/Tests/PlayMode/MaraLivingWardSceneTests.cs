using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class MaraLivingWardSceneTests
{
    [UnityTest] public IEnumerator ActualSecondChapterOpensPersonalJournalAndRealMercyMapTarget()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var g=new Expedition{scares=false,silence=999,minutes=700};g.enemies.Clear();Assert.True(g.ChooseOrigin(SurvivorOrigin.ClinicAide));
        void At(float x,float z,int level=0){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=level;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
        void Use(Fitting o,string action){At(o.X,o.Z-.65f,o.house.Level);g.Act(o,action);g.Progress();}
        var h=g.ByKey(Parcel.Mercy);var ward=h.above;var pharmacy=ward.Find(Fixture.Medicine);
        Use(h.Find(Fixture.Note),"Inspect");Use(ward.Find(Fixture.Panel),"Switch on");Use(pharmacy,"Release");
        if(!pharmacy.state.open)Use(pharmacy,"Open");Use(pharmacy,"Search");
        for(int i=0;i<100&&!pharmacy.state.searched;i++)g.Step(0,0,false,false,false,.05f);
        Use(pharmacy,"Take");At(0,0);Assert.True(g.FilePersonalStory());Assert.Zero(g.maraWardStatus);
        Use(h.Find(Fixture.Note),"Inspect");Assert.AreEqual(Expedition.MaraWardOpen,g.maraWardStatus);
        const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;var k=typeof(GameBootstrapper);
        k.GetField("smoke",f).SetValue(c,true);k.GetMethod("Enter",f).Invoke(c,new object[]{g});
        var mode=k.GetNestedType("ScreenMode",BindingFlags.NonPublic);var show=k.GetMethod("Show",f);
        show.Invoke(c,new[]{Enum.Parse(mode,"Journal")});yield return null;
        Assert.True((bool)k.GetField("personalPage",f).GetValue(c));Assert.True((bool)k.GetField("maraSecondPage",f).GetValue(c));
        Assert.Zero(g.tracking);Assert.True(g.TrackMaraWard());show.Invoke(c,new[]{Enum.Parse(mode,"Map")});yield return null;
        Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(h.Find(Fixture.Door).X,x);Assert.AreEqual(h.Find(Fixture.Door).Z,z);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
