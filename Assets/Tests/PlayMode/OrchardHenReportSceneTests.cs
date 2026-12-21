using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class OrchardHenReportSceneTests
{
    [UnityTest] public IEnumerator ActualCareOpensChronicleAndMapWithNoAutomaticTrackingOrReward()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;var k=typeof(GameBootstrapper);
        k.GetField("smoke",f).SetValue(c,true);var g=OrchardHenChecks.At();g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);g.bag.Add(Item.Water);g.bag.Add(Item.Wood);
        k.GetMethod("Enter",f).Invoke(c,new object[]{g});
        void Use()
        {
            g.Step(0,0,false,false,true,.05f);Assert.True(g.HenActionBusy);
            for(int i=0;i<150&&g.HenActionBusy;i++)g.Step(0,0,false,false,false,.05f);
            Assert.False(g.HenActionBusy);
        }
        Use();Assert.Zero(g.henReportStatus);OrchardHenChecks.Stand(g,OrchardHen.WaterTask);Use();
        Assert.AreEqual(Expedition.HenReportCaring,g.henReportStatus);Assert.Zero(g.tracking);
        var screen=k.GetNestedType("ScreenMode",BindingFlags.NonPublic);var show=k.GetMethod("Show",f);
        show.Invoke(c,new[]{Enum.Parse(screen,"Journal")});yield return null;
        Assert.AreEqual(21,k.GetField("chronicleChoice",f).GetValue(c));Assert.True((bool)k.GetField("chroniclePage",f).GetValue(c));
        Assert.True(g.TrackHenReport());show.Invoke(c,new[]{Enum.Parse(screen,"Map")});yield return null;
        Assert.True(g.Destination(out float x,out float z));var station=OrchardHen.Station(OrchardHen.CookTask);
        Assert.AreEqual(station.x,x);Assert.AreEqual(station.z,z);Assert.AreEqual(Expedition.HenReportTracking,g.tracking);
        Assert.Zero(g.bag.Count(Item.Ration));
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
