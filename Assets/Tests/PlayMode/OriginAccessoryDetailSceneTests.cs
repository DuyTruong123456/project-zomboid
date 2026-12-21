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
public sealed class OriginAccessoryDetailSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator AuthoredAccessoriesUseSharedTexturedBeveledAndOpenBandMeshes()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var cohorts=(Transform[][])type.GetField("originWear",Private).GetValue(player);
        var unique=new HashSet<Mesh>();var fitted=new HashSet<Mesh>();var styles=new Dictionary<OriginAccessoryStyle,Mesh>();
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            type.GetMethod("ApplyOriginLook").Invoke(player,new object[]{origin});
            Assert.True((bool)type.GetMethod("OriginAccessoriesMatch").Invoke(player,new object[]{origin}));
            Assert.AreEqual(OriginAppearance.Count(origin),type.GetProperty("OriginAccessoryCount").GetValue(player));
            for(int i=0;i<cohorts[(int)origin].Length;i++)
            {
                var part=cohorts[(int)origin][i];var style=OriginAccessoryAppearance.Style(OriginAppearance.Part(origin,i));
                var mesh=part.GetComponent<MeshFilter>().sharedMesh;var r=part.GetComponent<MeshRenderer>();
                Assert.True(mesh.name.StartsWith("Origin crafted "));Assert.That(mesh.vertexCount,Is.InRange(20,OriginAccessoryAppearance.MaxVertices));
                Assert.AreEqual(2,mesh.subMeshCount);Assert.Greater(mesh.GetIndexCount(0),0);Assert.Greater(mesh.GetIndexCount(1),0);
                Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);Assert.AreEqual(mesh.vertexCount,mesh.normals.Length);
                Assert.AreEqual(mesh.vertexCount,mesh.tangents.Length);
                Assert.True(mesh.normals.All(n=>!float.IsNaN(n.x)&&n.sqrMagnitude>.01f));
                Assert.That(mesh.bounds.size.x,Is.InRange(.8f,1.003f));
                bool fittedStrap=mesh.name.StartsWith("Origin crafted fitted strap");
                if(!fittedStrap)Assert.That(mesh.bounds.size.z,Is.InRange(.8f,1.006f));
                bool band=style==OriginAccessoryStyle.ClothBand||style==OriginAccessoryStyle.FoldedScarf;
                Assert.That(mesh.bounds.size.y,Is.InRange(band?1.99f:fittedStrap?.23f:.8f,band?2.001f:1.006f));
                if(band)Assert.True(mesh.vertices.All(v=>new Vector2(v.x,v.z).sqrMagnitude>.16f),"Annular band has an open center");
                if(OriginAccessoryAppearance.Cloth(style))Assert.NotNull(r.sharedMaterials[0].GetTexture("_BaseMap"));
                Assert.True(r.HasPropertyBlock());Assert.IsNull(part.GetComponent<Collider>());
                if(fittedStrap)fitted.Add(mesh);
                else {if(styles.TryGetValue(style,out var prev))Assert.AreSame(prev,mesh);else styles.Add(style,mesh);unique.Add(mesh);}
            }
        }
        Assert.AreEqual(7,unique.Count);Assert.AreEqual(3,fitted.Count);
        type.GetMethod("ApplyOriginLook").Invoke(player,new object[]{SurvivorOrigin.Morgan});
        Assert.AreEqual(0,type.GetProperty("OriginAccessoryCount").GetValue(player));
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
