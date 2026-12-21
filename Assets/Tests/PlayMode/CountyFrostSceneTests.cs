using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class CountyFrostSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualSharedGroundTexturesChangeAndRestoreWithoutGeometryChanges()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();var t=typeof(GameBootstrapper);var g=c.Current;
        var terrain=(Transform)t.GetField("terrainRoot",Private).GetValue(c);
        var grass=terrain.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).First(m=>m&&m.name=="leafy_grass");
        var dry=grass.GetTexture("_BaseMap");var normal=grass.GetTexture("_BumpMap");Color tint=grass.GetColor("_BaseColor");
        // Age the world once before taking the geometry baseline. Roadside
        // vegetation now legitimately grows with elapsed survival days, so
        // frost alone must be compared at the same actual winter day.
        g.day=CountySeasonChecks.FrostDay();g.minutes=740;t.GetMethod("Present",Private).Invoke(c,null);
        Assert.AreSame(dry,grass.GetTexture("_BaseMap"));
        var meshes=terrain.GetComponentsInChildren<MeshFilter>(true).Select(m=>m.sharedMesh).ToArray();
        int colliderCount=terrain.GetComponentsInChildren<Collider>(true).Length;
        g.minutes=325;t.GetMethod("Present",Private).Invoke(c,null);
        Assert.AreSame(Resources.Load<Texture2D>("Art/Maps/leafy_grass_frost_heavy"),grass.GetTexture("_BaseMap"));Assert.AreSame(normal,grass.GetTexture("_BumpMap"));Assert.AreNotEqual(tint,grass.GetColor("_BaseColor"));
        g.minutes=390;t.GetMethod("Present",Private).Invoke(c,null);
        Assert.AreSame(Resources.Load<Texture2D>("Art/Maps/leafy_grass_frost_light"),grass.GetTexture("_BaseMap"));
        g.minutes=740;t.GetMethod("Present",Private).Invoke(c,null);
        Assert.AreSame(dry,grass.GetTexture("_BaseMap"));Assert.AreSame(normal,grass.GetTexture("_BumpMap"));Assert.AreEqual(tint,grass.GetColor("_BaseColor"));
        CollectionAssert.AreEqual(meshes,terrain.GetComponentsInChildren<MeshFilter>(true).Select(m=>m.sharedMesh).ToArray());Assert.AreEqual(colliderCount,terrain.GetComponentsInChildren<Collider>(true).Length);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
