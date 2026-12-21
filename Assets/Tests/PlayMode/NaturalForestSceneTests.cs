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
public sealed class NaturalForestSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static object Field(object o,string name)=>o.GetType().GetField(name,Private).GetValue(o);
    [UnityTest] public IEnumerator ActualSourceHerbPlantsAndBoundedSeasonalSprigGeometry()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var g=c.Current;var t=typeof(GameBootstrapper);var scene=t.GetMethod("ReedwaterScene",Private);
        var leaves=(GameObject[,])Field(c,"forestLeafPlants");var sprigs=(GameObject[,])Field(c,"forestHerbSprigs");var harvest=(GameObject[])Field(c,"forestHarvest");
        g.X=-120;g.Z=68;g.day=1;g.level=0;scene.Invoke(c,new object[]{1f});yield return null;
        Mesh cluster=null;
        for(int i=0;i<ForestGoods.All.Length;i++)if(ForestGoods.All[i].Herb)
        {
            for(int j=0;j<5;j++)
            {
                Assert.True(leaves[i,j].activeSelf);Assert.Zero(leaves[i,j].GetComponentsInChildren<Collider>(true).Length);
                var r=leaves[i,j].GetComponentInChildren<MeshRenderer>(true);Assert.NotNull(r);Assert.NotNull(r.GetComponent<MeshFilter>().sharedMesh);
                Assert.AreSame(Resources.Load<Texture2D>("Art/Maps/woodland_broadleaf_rgba"),r.sharedMaterial.GetTexture("_BaseMap"));
            }
            for(int j=0;j<9;j++)
            {
                Assert.True(sprigs[i,j].activeSelf);var flower=sprigs[i,j].transform.Find("Yarrow floret cluster").GetComponent<MeshFilter>().sharedMesh;
                Assert.AreEqual(30u,flower.GetIndexCount(0)/3);
                if(cluster==null)cluster=flower;else Assert.AreSame(cluster,flower);
            }
        }
        g.day=137;scene.Invoke(c,new object[]{1f});
        for(int i=0;i<ForestGoods.All.Length;i++)if(ForestGoods.All[i].Herb)
        {
            for(int j=0;j<5;j++)Assert.AreEqual(j<2,leaves[i,j].activeSelf);
            for(int j=0;j<9;j++)Assert.AreEqual(j<3,sprigs[i,j].activeSelf);
        }
        g.forestReady[0]=140;scene.Invoke(c,new object[]{1f});Assert.False(harvest[0].activeSelf);
        g.day=140;scene.Invoke(c,new object[]{1f});Assert.True(harvest[0].activeSelf);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator ActualSourceFoliageAndTrailWithOriginalTreeClearanceAndQualityCaps()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var root=(Transform)Field(c,"reedwaterRoot");var g=c.Current;var t=typeof(GameBootstrapper);
        var full=(Mesh)Field(c,"pineFull");var medium=(Mesh)Field(c,"pineMedium");var low=(Mesh)Field(c,"pineEconomy");
        Assert.NotNull(full,"actual original readable pine foliage resource");Assert.NotNull(medium);Assert.NotNull(low);
        var source=Resources.Load<GameObject>("Art/Models/pine_sapling_small");Assert.NotNull(source);
        var mf=source.GetComponentsInChildren<MeshFilter>(true).First(f=>f.GetComponent<MeshRenderer>().sharedMaterials.Any(m=>m.name=="PH_pine_sapling_small_1"));
        var sm=mf.sharedMesh;int slot=Array.FindIndex(mf.GetComponent<MeshRenderer>().sharedMaterials,m=>m.name=="PH_pine_sapling_small_1");
        Assert.True(sm.isReadable);Assert.AreEqual(sm.GetIndexCount(slot),full.GetIndexCount(0),"actual complete original foliage triangles, trunk slot excluded");
        Assert.That(full.GetIndexCount(0)/3,Is.InRange(5000u,(uint)WoodlandNaturalAppearance.PineFullCap));
        Assert.AreEqual((uint)WoodlandNaturalAppearance.PineMediumCap,medium.GetIndexCount(0)/3);Assert.AreEqual((uint)WoodlandNaturalAppearance.PineEconomyCap,low.GetIndexCount(0)/3);
        foreach(var mesh in new[]{full,medium,low})
        {
            Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);Assert.AreEqual(mesh.vertexCount,mesh.normals.Length);Assert.AreEqual(mesh.vertexCount,mesh.tangents.Length);
            Assert.That(mesh.bounds.size.y,Is.InRange(.85f,1.01f));Assert.LessOrEqual(mesh.bounds.size.x,1.001f);Assert.LessOrEqual(mesh.bounds.size.z,1.001f);
        }
        var canopy=root.GetComponentsInChildren<Transform>(true).Where(x=>x.name=="Woodland canopy").ToArray();
        Assert.AreEqual(Reedwater.Trees.Length,canopy.Length);
        var cedars=root.GetComponentsInChildren<MeshFilter>(true).Where(x=>x.name=="Natural cedar boughs").ToArray();
        var birches=root.GetComponentsInChildren<MeshFilter>(true).Where(x=>x.name=="Natural birch branch sprays").ToArray();
        Assert.AreEqual(Reedwater.Trees.Count(x=>x.type==0),cedars.Length);Assert.AreEqual(Reedwater.Trees.Count(x=>x.type==1),birches.Length);
        var atlas=Resources.Load<Texture2D>("Art/Maps/woodland_broadleaf_rgba");Assert.NotNull(atlas);Assert.True(UnityEngine.Experimental.Rendering.GraphicsFormatUtility.HasAlphaChannel(atlas.graphicsFormat),"standalone explicit RGBA leaf atlas");
        var birchMeshes=(Mesh[])Field(c,"birchCrownMeshes");Assert.AreEqual(3,birchMeshes.Distinct().Count());
        foreach(var b in birches)
        {
            Assert.Contains(b.sharedMesh,birchMeshes);Assert.AreEqual(2,b.sharedMesh.subMeshCount);
            Assert.That(b.sharedMesh.vertexCount,Is.InRange(1200,2400));Assert.AreEqual(b.sharedMesh.vertexCount,b.sharedMesh.uv.Length);
            Assert.That(b.sharedMesh.GetIndexCount(0)+b.sharedMesh.GetIndexCount(1),Is.LessThan(8000u));
            var normals=b.sharedMesh.normals;var leafIndices=b.sharedMesh.GetTriangles(1);
            Assert.Greater(leafIndices.Average(i=>normals[i].y),.25f,"actual upper leaf cards receive daylight instead of reversed underside normals");
            var materials=b.GetComponent<MeshRenderer>().sharedMaterials;Assert.AreSame(atlas,materials[1].GetTexture("_BaseMap"));Assert.True(materials[1].IsKeywordEnabled("_ALPHATEST_ON"));
            Assert.Zero(b.GetComponentsInChildren<Collider>(true).Length);
        }
        var trunks=root.GetComponentsInChildren<MeshFilter>(true).Where(x=>x.name=="Cedar trunk"||x.name=="Silver birch trunk"||x.name=="Dead snag").ToArray();
        Assert.AreEqual(Reedwater.Trees.Length,trunks.Length);
        foreach(var tree in Reedwater.Trees)
        {
            var trunk=trunks.Single(q=>Mathf.Abs(q.transform.localPosition.x-tree.x)<.001f&&Mathf.Abs(q.transform.localPosition.z-tree.z)<.001f);
            Assert.AreEqual(tree.radius,trunk.transform.localScale.x,.001f);Assert.AreEqual(tree.radius,trunk.transform.localScale.z,.001f);
            var mat=trunk.GetComponent<MeshRenderer>().sharedMaterial;Assert.NotNull(mat.GetTexture("_BaseMap"));Assert.NotNull(mat.GetTexture("_BumpMap"));
            Assert.Zero(trunk.GetComponentsInChildren<Collider>(true).Length);
        }
        var paths=root.GetComponentsInChildren<MeshFilter>(true).Where(x=>x.name=="Blazed hiking path").ToArray();
        Assert.AreEqual(Reedwater.Trails.Sum(p=>p.Length-1),paths.Length);
        foreach(var p in paths)
        {
            var m=p.sharedMesh;Assert.AreEqual(m.vertexCount,m.uv.Length);Assert.NotNull(p.GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_BumpMap"));
            foreach(var point in m.vertices)Assert.LessOrEqual(Reedwater.TrailGap(point.x,point.z),WoodlandNaturalAppearance.TrailHalfWidth+.005f);
        }
        var economy=t.GetField("economy",Private);bool prior=(bool)economy.GetValue(c);var scene=t.GetMethod("ReedwaterScene",Private);
        g.level=0;g.X=-121.4f;g.Z=71.1f;economy.SetValue(c,false);scene.Invoke(c,new object[]{1f});
        Assert.That(cedars.Count(q=>q.sharedMesh==full),Is.InRange(1,WoodlandNaturalAppearance.NearPineCap));Assert.True(cedars.All(q=>q.sharedMesh==full||q.sharedMesh==medium));
        economy.SetValue(c,true);scene.Invoke(c,new object[]{1f});Assert.True(cedars.All(q=>q.sharedMesh==low));
        economy.SetValue(c,false);scene.Invoke(c,new object[]{1f});Assert.That(cedars.Count(q=>q.sharedMesh==full),Is.InRange(1,WoodlandNaturalAppearance.NearPineCap));
        g.X=0;g.Z=0;scene.Invoke(c,new object[]{1f});Assert.False(root.gameObject.activeSelf);economy.SetValue(c,prior);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
