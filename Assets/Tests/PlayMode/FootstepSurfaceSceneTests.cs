using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class FootstepSurfaceSceneTests
{
    [UnityTest] public IEnumerator RealWetFootstepsRenderSharedColliderFreeSolesAndFade()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        var type=typeof(GameBootstrapper);var field=type.GetField("game",Private);var original=(Expedition)field.GetValue(controller);
        var g=FootstepSurfaceChecks.MudTracks();field.SetValue(controller,g);
        try
        {
            var draw=type.GetMethod("DrawMudTracks",Private);draw.Invoke(controller,null);
            var views=(Transform[])type.GetField("mudPrintViews",Private).GetValue(controller);
            Assert.AreEqual(Expedition.MudTrackCap,views.Length);Assert.NotNull(views[1]);Assert.True(views[1].gameObject.activeSelf);
            Assert.IsNull(views[1].GetComponent<Collider>());var mesh=(Mesh)type.GetField("mudSole",Private).GetValue(controller);
            Assert.AreSame(mesh,views[1].GetComponent<MeshFilter>().sharedMesh);Assert.AreEqual(16u,mesh.GetIndexCount(0)/3);
            g.Advance(13);draw.Invoke(controller,null);Assert.False(views[1].gameObject.activeSelf);Assert.Zero(g.mudTracks.Count);
        }
        finally{field.SetValue(controller,original);}
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator RainStreakMeshRespectsRealRoofFootprintsAndUnderground()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        var renderer=typeof(GameBootstrapper).GetField("weather",Private).GetValue(controller);var type=renderer.GetType();
        var g=FootstepSurfaceChecks.MudTracks();Assert.True(g.Raining);Assert.True(g.RainVisualCovered(g.X,g.Z));
        type.GetMethod("Tick").Invoke(renderer,new object[]{g,1f,false});
        Assert.Greater((int)type.GetProperty("VisibleDrops").GetValue(renderer),0);Assert.Greater((int)type.GetProperty("CoveredDrops").GetValue(renderer),0);
        Assert.Greater((int)type.GetProperty("ProjectedDrops").GetValue(renderer),0,"actual visible cutaway projection culled while outside streaks remain");
        Assert.True((bool)type.GetMethod("RoofsClear").Invoke(renderer,new object[]{g}));
        g.level=Parcel.Crypt;type.GetMethod("Tick").Invoke(renderer,new object[]{g,1f,false});Assert.Zero((int)type.GetProperty("VisibleDrops").GetValue(renderer));
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator ActualSurfaceSoundsUseExistingSpatialAudio()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        var sound=(Soundscape)typeof(GameBootstrapper).GetField("sounds",Private).GetValue(controller);
        var original=(Expedition)typeof(GameBootstrapper).GetField("game",Private).GetValue(controller);
        var clips=(Dictionary<string,AudioClip>)typeof(Soundscape).GetField("clips",Private).GetValue(sound);
        var voices=(AudioSource[])typeof(Soundscape).GetField("pool",Private).GetValue(sound);
        float oldVolume=sound.Volume,oldEffects=sound.Effects;bool oldSpatial=sound.Spatial;
        sound.Volume=sound.Effects=1;sound.Spatial=true;
        foreach(var (x,z,minute,cue) in new[]{
            (8f,10f,600f,"step"),(-90f,49f,600f,"stepGrass"),
            (-90f,49f,450f,"stepMud"),(8f,10f,450f,"stepWet"),
            (1f,0f,600f,"stepIndoor"),(Reedwater.PierStart+.55f,Reedwater.Z,600f,"stepBoardwalk"),
            (Reedwater.X+8.7f,Reedwater.Z+1.64f,600f,"splash")})
        {
            var g=FootstepSurfaceChecks.At(x,z,minute);sound.Attach(g);
            g.Step(1,1,false,false,false,.05f);
            Assert.True(clips.ContainsKey(cue));var clip=clips[cue];Assert.NotNull(clip);
            var data=new float[clip.samples];Assert.True(clip.GetData(data,0));
            float peak=0;foreach(float sample in data)peak=Mathf.Max(peak,Mathf.Abs(sample));
            Assert.Greater(peak,.02f);
            var source=System.Array.Find(voices,v=>v.clip==clip&&Vector3.Distance(v.transform.position,new Vector3(g.X,1,g.Z))<.01f);
            Assert.NotNull(source,cue);Assert.Greater(source.volume,0);Assert.Greater(source.spatialBlend,.9f);
            // Surface variants are actual clip assets, not alternate text labels.
            Assert.AreEqual(cue,clip.name);
        }
        sound.Volume=oldVolume;sound.Effects=oldEffects;sound.Spatial=oldSpatial;sound.Attach(original);
        LogAssert.NoUnexpectedReceived();
    }
}
