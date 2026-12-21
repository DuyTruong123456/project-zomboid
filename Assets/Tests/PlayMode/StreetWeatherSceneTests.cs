using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class StreetWeatherSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualStreetModelsShareReversibleCalendarFinishes()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var art=klass.GetField("art",Private).GetValue(controller);
        var apply=art.GetType().GetMethod("StreetWeather");
        var terrain=(Transform)klass.GetField("terrainRoot",Private).GetValue(controller);
        var mats=terrain.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();
        var asphalt=mats.Single(m=>m.name=="worn_asphalt");var pavement=mats.Single(m=>m.name=="concrete_pavement_02");
        var stripe=mats.First(m=>m.name=="Stripe");var stripes=stripe.GetColor("_BaseColor");
        var asphaltMap=asphalt.mainTexture;var pavementMap=pavement.mainTexture;
        var g=new Expedition{day=1,minutes=0};
        apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});
        Color asphaltDry=asphalt.GetColor("_BaseColor"),pavementDry=pavement.GetColor("_BaseColor");
        g.minutes=450;Assert.True(g.Raining);apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});
        Assert.Less(asphalt.GetColor("_BaseColor").r,asphaltDry.r);
        Assert.Less(pavement.GetColor("_BaseColor").r,pavementDry.r);
        Assert.AreEqual(.55f,asphalt.GetFloat("_Smoothness"),.001f);Assert.AreEqual(.38f,pavement.GetFloat("_Smoothness"),.001f);
        apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),true});
        Assert.AreEqual(.43f,asphalt.GetFloat("_Smoothness"),.001f);
        g.minutes=600;apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});
        Assert.AreEqual(.37f,asphalt.GetFloat("_Smoothness"),.001f);
        g.minutes=650;apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});
        Assert.AreEqual(asphaltDry,asphalt.GetColor("_BaseColor"));Assert.AreEqual(pavementDry,pavement.GetColor("_BaseColor"));
        Assert.AreEqual(stripes,stripe.GetColor("_BaseColor"));Assert.AreSame(asphaltMap,asphalt.mainTexture);Assert.AreSame(pavementMap,pavement.mainTexture);
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
