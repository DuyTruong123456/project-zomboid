using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class PlayerMoodSceneTests
{
    [UnityTest] public IEnumerator SurvivorStatusOpensWithoutClockTickAndActualReadingCostsTime()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
        var k=typeof(GameBootstrapper);var g=new Expedition{scares=false,silence=999,minutes=750,playerBoredom=78};
        g.enemies.Clear();g.bag.Add(Item.Journal);
        k.GetField("smoke",f).SetValue(c,true);k.GetMethod("Enter",f).Invoke(c,new object[]{g});
        var mode=k.GetNestedType("ScreenMode",BindingFlags.NonPublic);var show=k.GetMethod("Show",f);
        show.Invoke(c,new[]{Enum.Parse(mode,"Record")});float before=g.MealNow,bored=g.playerBoredom;
        yield return new WaitForSecondsRealtime(.15f);
        Assert.AreEqual(before,g.MealNow,.001f);Assert.AreEqual(bored,g.playerBoredom,.001f);
        Assert.AreEqual("Reading eased your boredom",g.ReadForComfort());Assert.AreEqual(15,g.MealNow-before,.01f);
        Assert.AreEqual(bored-35,g.playerBoredom,.001f);Assert.AreEqual(1,g.bag.Count(Item.Journal));
        yield return new WaitForSecondsRealtime(.1f);Assert.AreEqual(bored-35,g.playerBoredom,.001f);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
