using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class CivilianSeamSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualExactWalkerMeshHasEightSharedCurvedSewnTrims()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);var t=typeof(GameBootstrapper);
        var art=t.GetField("art",Private).GetValue(c);var type=t.GetField("survivor",Private).GetValue(c).GetType();
        var meshRefs=new HashSet<Mesh>();Mesh originalBody=null;
        foreach(CivilianWear style in Enum.GetValues(typeof(CivilianWear)))
        {
            int id=InfectedAppearance.WearIdFor(1,"Walker",style);Assert.Greater(id,0);
            var actor=Activator.CreateInstance(type,new object[]{art,1,id,false,false,InfectedVariant.Classic});
            var root=(Transform)type.GetField("root",Private).GetValue(actor);
            Assert.AreEqual("Walker",type.GetProperty("VisualModel").GetValue(actor));Assert.AreEqual(1,type.GetProperty("InfectedTrimCount").GetValue(actor));
            var body=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Body").sharedMesh;
            if(!originalBody)originalBody=body;else Assert.AreSame(originalBody,body);
            var trim=root.GetComponentsInChildren<MeshFilter>(true).Single(f=>f.name.StartsWith("Infected wear / "));
            var m=trim.sharedMesh;Assert.True(meshRefs.Add(m));Assert.AreEqual(2,m.subMeshCount);Assert.That(m.vertexCount,Is.InRange(65,220));
            Assert.AreEqual(m.vertexCount,m.uv.Length);Assert.AreEqual(m.vertexCount,m.tangents.Length);
            Assert.Greater(m.bounds.size.z,.13f);Assert.Less(m.bounds.size.z,.53f);Assert.LessOrEqual(m.bounds.size.x,1.01f);Assert.LessOrEqual(m.bounds.size.y,1.01f);
            Assert.AreEqual("spine_01",trim.transform.parent.name);Assert.Zero(trim.GetComponentsInChildren<Collider>(true).Length);
            var r=trim.GetComponent<MeshRenderer>();var shared=r.sharedMaterials;Assert.AreSame(shared[0],shared[1]);Assert.NotNull(shared[0].GetTexture("_BaseMap"));
            var global=new MaterialPropertyBlock();r.GetPropertyBlock(global);int rgb=InfectedAppearance.WearTint(id);
            Assert.AreEqual((Color)new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255),global.GetColor("_BaseColor"));
            Assert.AreSame(m,art.GetType().GetMethod("CivilianSeam").Invoke(art,new object[]{style}));
            type.GetMethod("Release").Invoke(actor,null);
        }
        Assert.AreEqual(8,meshRefs.Count);yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
