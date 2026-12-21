using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class PortraitStudioTests
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator RealPortraitHasHighResolutionIsolatedLightsAndRestoresWorld()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();var t=typeof(GameBootstrapper);
        var actor=t.GetField("survivor",Private).GetValue(c);
        var root=(Transform)actor.GetType().GetField("root",Private).GetValue(actor);
        var original=root.GetComponentsInChildren<Renderer>(true);
        var layers=new int[original.Length];for(int i=0;i<original.Length;i++)layers[i]=original[i].gameObject.layer;
        // High quality, even if the developer's persistent preference is Economy.
        var economy=t.GetField("economy",Private);bool old=(bool)economy.GetValue(c);economy.SetValue(c,false);
        var routine=(IEnumerator)t.GetMethod("Portrait",Private).Invoke(c,new object[]{false,-1});
        Assert.True(routine.MoveNext());Assert.IsInstanceOf<WaitForEndOfFrame>(routine.Current);
        var lights=(Light[])t.GetField("portraitStudioLights",Private).GetValue(c);
        Assert.AreEqual(3,lights.Length);
        foreach(var l in lights){Assert.True(l.enabled);Assert.AreEqual(1<<28,l.cullingMask);Assert.AreEqual(LightShadows.None,l.shadows);}
        var portrait=(RenderTexture)t.GetField("portrait",Private).GetValue(c);
        Assert.AreEqual(Application.isMobilePlatform?256:512,portrait.width);Assert.AreEqual(portrait.width*11/8,portrait.height);
        // Unity batch-mode tests cannot yield WaitForEndOfFrame. Render the actual
        // configured camera explicitly, then complete the same production coroutine.
        var cam=(Camera)t.GetField("portraitCamera",Private).GetValue(c);cam.Render();
        Assert.True(portrait.IsCreated());Assert.False(routine.MoveNext());
        foreach(var l in lights)Assert.False(l.enabled);
        for(int i=0;i<original.Length;i++)Assert.AreEqual(layers[i],original[i].gameObject.layer);
        Assert.False(cam.enabled);
        // A close portrait only rebalances the same three scoped lights.
        // No new materials, no global lighting, previous field/full-body
        // values return automatically on the next normal capture.
        var key=lights[0];var fill=lights[1];var rim=lights[2];
        var defaultPos=fill.transform.localPosition;var defaultColor=fill.color;
        float defaultKey=key.intensity,defaultFill=fill.intensity,defaultRim=rim.intensity;
        var sun=(Light)t.GetField("sun",Private).GetValue(c);int sunMask=sun.cullingMask;float sunStrength=sun.intensity;
        t.GetMethod("SetPortraitCloseFill",Private).Invoke(c,new object[]{true});
        Assert.Less(fill.transform.localPosition.y,0);
        Assert.AreEqual(PortraitLightBalance.FullFill,defaultFill,.001f);
        Assert.AreEqual(PortraitLightBalance.CloseFill,fill.intensity,.001f);Assert.Less(fill.intensity,defaultFill);
        Assert.AreEqual(PortraitLightBalance.CloseKey,key.intensity,.001f);Assert.Less(key.intensity,defaultKey);
        Assert.AreEqual(PortraitLightBalance.CloseRim,rim.intensity,.001f);Assert.Less(rim.intensity,defaultRim);
        Assert.AreNotEqual(defaultColor,fill.color);Assert.AreEqual(sunMask,sun.cullingMask);Assert.AreEqual(sunStrength,sun.intensity);
        foreach(var l in lights){Assert.False(l.enabled);Assert.AreEqual(1<<28,l.cullingMask);}
        economy.SetValue(c,true);
        var low=(IEnumerator)t.GetMethod("Portrait",Private).Invoke(c,new object[]{false,-1});
        Assert.True(low.MoveNext());Assert.IsInstanceOf<WaitForEndOfFrame>(low.Current);cam.Render();Assert.False(low.MoveNext());
        var small=(RenderTexture)t.GetField("portrait",Private).GetValue(c);Assert.AreEqual(256,small.width);Assert.False(cam.enabled);
        Assert.AreSame(lights,t.GetField("portraitStudioLights",Private).GetValue(c));
        Assert.AreEqual(defaultPos,fill.transform.localPosition);Assert.AreEqual(defaultColor,fill.color);
        Assert.AreEqual(defaultKey,key.intensity);Assert.AreEqual(defaultFill,fill.intensity);Assert.AreEqual(defaultRim,rim.intensity);
        economy.SetValue(c,old);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
