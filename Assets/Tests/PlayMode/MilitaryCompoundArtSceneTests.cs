using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public sealed class MilitaryCompoundArtSceneTests
{
    [UnityTest] public IEnumerator ActualMilitaryBuildingsAndPerimeterRenderExistingLayouts()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
        var k=typeof(GameBootstrapper);var g=new Expedition{scares=false,silence=999,minutes=800};g.enemies.Clear();
        k.GetMethod("Enter",f).Invoke(c,new object[]{g});var gate=g.ByKey(75);
        Assert.NotNull(gate);Assert.Greater(gate.grounds.Count,0);
        var load=k.GetMethod("LoadChunk",f);var release=k.GetMethod("ReleaseChunk",f);
        foreach(int id in new[]{75,76,77})
        {
            var lot=g.ByKey(id);Assert.NotNull(lot);g.X=g.CameraX=lot.x;g.Z=g.CameraZ=lot.z-lot.d-1.5f;
            var chunk=load.Invoke(c,new object[]{lot,true});var ct=chunk.GetType();
            var sign=(Transform)ct.GetField("militarySign").GetValue(chunk);Assert.NotNull(sign);
            Assert.AreEqual(0,sign.GetComponentsInChildren<Collider>(true).Length);
            Assert.AreEqual(MilitaryCompoundAppearance.Sign(id).Replace(" / ","\n"),sign.GetComponentInChildren<TextMesh>().text);
            var painted=(IList)ct.GetField("militaryPainted").GetValue(chunk);Assert.Greater(painted.Count,0);
            release.Invoke(c,new object[]{chunk});Assert.False(sign.gameObject.activeSelf);
            yield return null;Assert.False(sign);
        }
        g.X=g.CameraX=gate.x;g.Z=g.CameraZ=gate.z-2;
        k.GetMethod("UpdateMilitaryPerimeter",f).Invoke(c,null);
        var field=k.GetField("militaryPerimeter",f);var perimeter=(Transform)field.GetValue(c);Assert.NotNull(perimeter);
        Assert.True(perimeter.gameObject.activeSelf);Assert.AreEqual(0,perimeter.GetComponentsInChildren<Collider>().Length);
        Assert.That(perimeter.GetComponentsInChildren<MeshRenderer>().Length,Is.InRange(1,2));
        foreach(var b in gate.grounds)foreach(var p in MilitaryCompoundAppearance.Fence(b,false))
            Assert.True(MilitaryCompoundAppearance.Inside(b,p));
        // Perimeter stays visible at the far northern yard even with gate chunk far away.
        g.Z=g.CameraZ=gate.z+35;k.GetMethod("UpdateMilitaryPerimeter",f).Invoke(c,null);Assert.True(perimeter.gameObject.activeSelf);
        g.X=g.CameraX=0;g.Z=g.CameraZ=0;k.GetMethod("UpdateMilitaryPerimeter",f).Invoke(c,null);Assert.False(perimeter.gameObject.activeSelf);
        k.GetMethod("ReleaseMilitaryPerimeter",f).Invoke(c,null);yield return null;Assert.False(perimeter);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
