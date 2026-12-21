using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class CrewPortraitStudioSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static T Read<T>(GameBootstrapper c,string name)=>(T)typeof(GameBootstrapper).GetField(name,Private).GetValue(c);
    [UnityTest] public IEnumerator ActualCrewCameraUsesScopedLightingAndRestoresEveryRendererLayer()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);var type=typeof(GameBootstrapper);
        type.GetField("economy",Private).SetValue(controller,false);
        var game=ResidentSocialChecks.SocialHome();type.GetMethod("Enter",Private).Invoke(controller,new object[]{game});
        var sun=Read<Light>(controller,"sun");var torch=Read<Light>(controller,"torch");
        int sunMask=sun.cullingMask,torchMask=torch.cullingMask;var ambient=RenderSettings.ambientMode;
        var faces=Read<RenderTexture[]>(controller,"faces");
        for(int i=0;i<150&&(!faces[0]||!faces[1]);i++){type.GetMethod("DrawCommunity",Private).Invoke(controller,new object[]{0f});yield return null;}
        Assert.True(faces[0]);Assert.True(faces[1]);
        var camera=Read<Camera>(controller,"crewPortraitCamera");
        var lights=Read<Light[]>(controller,"crewPortraitLights");
        Assert.NotNull(camera);Assert.False(camera.enabled);Assert.IsNull(camera.targetTexture);
        Assert.AreEqual(CrewPortraitAppearance.LightMask,camera.cullingMask);
        Assert.That(camera.orthographicSize,Is.InRange(.275f,.31f));
        var data=camera.GetUniversalAdditionalCameraData();
        Assert.False(data.renderShadows);Assert.AreEqual(CrewPortraitAppearance.LightMask,data.volumeLayerMask.value);
        Assert.AreEqual(3,lights.Length);
        foreach(var l in lights){Assert.NotNull(l);Assert.False(l.enabled);Assert.AreEqual(CrewPortraitAppearance.LightMask,l.cullingMask);}
        Assert.IsNull(Read<System.Collections.IDictionary>(controller,"crewPortraitLayers"));
        Assert.AreEqual(sunMask,sun.cullingMask);Assert.AreEqual(torchMask,torch.cullingMask);Assert.AreEqual(ambient,RenderSettings.ambientMode);
        var residents=Read<Array>(controller,"neighbors");
        var actor=residents.GetValue(0);var root=(Transform)actor.GetType().GetField("root",Private).GetValue(actor);
        var renderers=root.GetComponentsInChildren<Renderer>(true);
        var sample=renderers.First(r=>r.name=="Body");sample.gameObject.layer=9;
        var original=renderers.Select(r=>r.gameObject.layer).ToArray();
        // Invalidate actual portraits, then capture again with a deliberately
        // non-default original render layer. Both actor and all other world
        // lights must recover exactly, not just reset everything to Default.
        type.GetMethod("ClearCrewPortraits",Private).Invoke(controller,null);
        Assert.False(faces[0]);Assert.False(faces[1]);
        for(int i=0;i<150&&(!faces[0]||!faces[1]);i++){type.GetMethod("DrawCommunity",Private).Invoke(controller,new object[]{0f});yield return null;}
        Assert.True(faces[0]);Assert.True(faces[1]);
        CollectionAssert.AreEqual(original,renderers.Select(r=>r.gameObject.layer).ToArray());
        Assert.AreSame(camera,Read<Camera>(controller,"crewPortraitCamera"));
        Assert.False(camera.enabled);Assert.IsNull(camera.targetTexture);
        Assert.True(lights.All(l=>l&&!l.enabled));
        Assert.AreEqual(sunMask,sun.cullingMask);Assert.AreEqual(torchMask,torch.cullingMask);
        foreach(var face in faces.Take(2))
        {
            Assert.True(face.IsCreated());Assert.AreEqual(CrewPortraitAppearance.Width(false,Application.isMobilePlatform),face.width);
            Assert.AreEqual(face.width*11/8,face.height);
            if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null)
            {
                var prior=RenderTexture.active;var tex=new Texture2D(face.width,face.height,TextureFormat.RGBA32,false);
                try
                {
                    RenderTexture.active=face;tex.ReadPixels(new Rect(0,0,face.width,face.height),0,0);tex.Apply();
                    var pixels=tex.GetPixels32();var a=pixels[0];
                    int different=pixels.Count(p=>Mathf.Abs(p.r-a.r)+Mathf.Abs(p.g-a.g)+Mathf.Abs(p.b-a.b)>30);
                    Assert.Greater(different,pixels.Length/25,"Rendered real person rather than blank background");
                }
                finally{RenderTexture.active=prior;Object.Destroy(tex);}
            }
        }
        sample.gameObject.layer=0;
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
