using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class OrchardHenSceneTests
{
    static void Spend(Expedition g)
    {
        g.Step(0,0,false,false,true,.05f);Assert.True(g.HenActionBusy);
        for(int i=0;i<100&&g.HenActionBusy;i++)g.Step(0,0,false,false,false,.05f);
        Assert.False(g.HenActionBusy);
    }
    [UnityTest] public IEnumerator ActualHenNestAndCareVisibility()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var g=OrchardHenChecks.At();g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);g.bag.Add(Item.Water);g.bag.Add(Item.Wood);
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        typeof(GameBootstrapper).GetMethod("Enter",Private).Invoke(controller,new object[]{g});
        var present=typeof(GameBootstrapper).GetMethod("Present",Private);
        yield return null;
        var bird=GameObject.Find("Living orchard hen");Assert.NotNull(bird);
        Assert.NotNull(GameObject.Find("Hen pecking neck"));
        Assert.IsNull(GameObject.Find("Visible laid orchard egg 0"));
        Assert.IsNull(GameObject.Find("Visible paid feed"));
        Spend(g);present.Invoke(controller,null);yield return null;
        Assert.NotNull(GameObject.Find("Visible paid feed"));
        OrchardHenChecks.Stand(g,OrchardHen.WaterTask);Spend(g);present.Invoke(controller,null);yield return null;
        Assert.NotNull(GameObject.Find("Visible paid water"));
        g.Advance(1220);present.Invoke(controller,null);yield return null;
        Assert.AreEqual(1,g.henEggs);Assert.NotNull(GameObject.Find("Visible laid orchard egg 0"));
        Assert.IsNull(GameObject.Find("Visible laid orchard egg 1"));
        OrchardHenChecks.Stand(g,OrchardHen.CookTask);int meals=g.bag.Count(Item.Ration);
        Spend(g);present.Invoke(controller,null);yield return null;
        Assert.AreEqual(meals+1,g.bag.Count(Item.Ration));Assert.IsNull(GameObject.Find("Visible laid orchard egg 0"));
        Assert.NotNull(GameObject.Find("Living orchard hen"));
        Assert.NotNull(GameObject.Find("Hen roost rain cover"));
        g.minutes=310;g.clockResidual=0;
        for(int i=0;i<100;i++)g.Step(0,0,false,false,false,.05f);
        present.Invoke(controller,null);yield return null;
        Assert.True(g.HenAtRoost);Assert.False(g.henPecking);
        Assert.Less(Vector3.Distance(bird.transform.position,new Vector3(OrchardHen.RoostX,0,OrchardHen.RoostZ)),.13f);
        var sound=(Soundscape)typeof(GameBootstrapper).GetField("sounds",Private).GetValue(controller);
        var calm=sound.HenClip(false);var alarm=sound.HenClip(true);
        Assert.NotNull(calm);Assert.NotNull(alarm);Assert.AreNotSame(calm,alarm);Assert.Greater(alarm.length,calm.length);
        foreach(var clip in new[]{calm,alarm})
        {
            float[] samples=new float[clip.samples];Assert.True(clip.GetData(samples,0));float peak=0;
            foreach(float v in samples)peak=Mathf.Max(peak,Mathf.Abs(v));
            Assert.That(peak,Is.InRange(.1f,.9f));
        }
        LogAssert.NoUnexpectedReceived();
    }
}
