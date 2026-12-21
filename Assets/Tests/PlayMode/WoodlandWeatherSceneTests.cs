using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class WoodlandWeatherSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ExistingForestMeshesReactToCalendarAndRestoreExactQuietPose()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);
        var game=(Expedition)klass.GetField("game",Private).GetValue(controller);
        var root=(Transform)klass.GetField("reedwaterRoot",Private).GetValue(controller);
        var prefs=klass.GetField("prefs",Private).GetValue(controller);
        var quiet=prefs.GetType().GetField("quietCamera");
        var economy=klass.GetField("economy",Private);var clock=klass.GetField("clock",Private);
        var scene=klass.GetMethod("ReedwaterScene",Private);
        bool initialEconomy=(bool)economy.GetValue(controller),initialQuiet=(bool)quiet.GetValue(prefs);
        economy.SetValue(controller,false);quiet.SetValue(prefs,true);
        game.X=Reedwater.X+8;game.Z=Reedwater.Z;game.level=0;game.day=1;game.minutes=0;game.pondLevel=30;
        scene.Invoke(controller,new object[]{1f});
        Assert.True(root.gameObject.activeSelf);
        Assert.AreEqual(BoardwalkFinish.Dry,klass.GetField("boardwalkLook",Private).GetValue(controller));
        var plants=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Woodland canopy"||t.name=="Shore rushes").ToArray();
        var rest=plants.Select(t=>t.localRotation).ToArray();
        var slat=root.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Boardwalk weathered slat").GetComponent<MeshRenderer>().sharedMaterial;
        Color dry=slat.color;
        game.pondLevel=80;scene.Invoke(controller,new object[]{1f});
        Assert.AreEqual(BoardwalkFinish.Damp,klass.GetField("boardwalkLook",Private).GetValue(controller));
        Assert.Less(slat.color.r,dry.r);
        game.minutes=450;quiet.SetValue(prefs,false);clock.SetValue(controller,11f);
        scene.Invoke(controller,new object[]{1f});
        Assert.True(game.Raining);
        Assert.AreEqual(BoardwalkFinish.RainSlick,klass.GetField("boardwalkLook",Private).GetValue(controller));
        Assert.AreEqual(.46f,slat.GetFloat("_Smoothness"),.001f);
        int canopies=0,rushes=0;
        for(int i=0;i<plants.Length;i++)if(Quaternion.Angle(rest[i],plants[i].localRotation)>.001f)
        {if(plants[i].name=="Woodland canopy")canopies++;else rushes++;}
        Assert.That(canopies,Is.InRange(1,WoodlandWeatherAppearance.CanopyCap));
        Assert.That(rushes,Is.InRange(1,WoodlandWeatherAppearance.RushCap));
        quiet.SetValue(prefs,true);scene.Invoke(controller,new object[]{1f});
        for(int i=0;i<plants.Length;i++)Assert.Less(Quaternion.Angle(rest[i],plants[i].localRotation),.001f);
        game.minutes=0;game.pondLevel=30;scene.Invoke(controller,new object[]{1f});Assert.AreEqual(dry,slat.color);
        quiet.SetValue(prefs,initialQuiet);economy.SetValue(controller,initialEconomy);
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
