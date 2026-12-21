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
public sealed class SeasonalBirchSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static object Field(object o,string name)=>o.GetType().GetField(name,Private).GetValue(o);
    [UnityTest] public IEnumerator RealSeasonalLeafSubsetsRetainEveryOriginalBranchAndSummerIdentity()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var root=(Transform)Field(c,"reedwaterRoot");var g=c.Current;var t=typeof(GameBootstrapper);
        var seasonal=(Mesh[,])Field(c,"seasonalBirchMeshes");var summer=(Mesh[])Field(c,"birchCrownMeshes");
        Assert.AreEqual(12,seasonal.Cast<Mesh>().Distinct().Count(),"fixed shared seasonal variants");
        for(int variant=0;variant<3;variant++)
        {
            var original=summer[variant];Assert.AreSame(original,seasonal[(int)CountySeason.Summer,variant]);
            var sourcePositions=original.vertices;var sourceUV=original.uv;
            var originalBranches=original.GetTriangles(0);var originalLeaves=original.GetTriangles(1);
            Assert.AreEqual(192*12,originalLeaves.Length);
            foreach(CountySeason season in Enum.GetValues(typeof(CountySeason)))
            {
                var mesh=seasonal[(int)season,variant];var points=mesh.vertices;var uv=mesh.uv;var branches=mesh.GetTriangles(0);var leaves=mesh.GetTriangles(1);
                Assert.AreEqual(originalBranches.Length,branches.Length,"all actual original twig triangles survive");
                Assert.AreEqual(WoodlandSeasonalAppearance.LeafCount(season)*12,leaves.Length,"actual visible leaf card topology");
                Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);
                for(int i=0;i<branches.Length;i++)
                {
                    Assert.AreEqual(sourcePositions[originalBranches[i]],points[branches[i]],"branch position data equivalent");
                    Assert.AreEqual(sourceUV[originalBranches[i]],uv[branches[i]],"branch texture data equivalent");
                }
                int at=0;
                for(int leaf=0;leaf<192;leaf++)if(WoodlandSeasonalAppearance.KeepLeaf(season,leaf,variant))
                    for(int i=0;i<12;i++)Assert.AreEqual(sourcePositions[originalLeaves[leaf*12+i]],points[leaves[at++]],"retained actual leaf pose identical");
                Assert.AreEqual(leaves.Length,at);Assert.AreEqual(2,mesh.subMeshCount);
            }
        }
        var birches=root.GetComponentsInChildren<MeshFilter>(true).Where(x=>x.name=="Natural birch branch sprays").ToArray();
        Assert.AreEqual(Reedwater.Trees.Count(x=>x.type==1),birches.Length);
        var originalParents=birches.Select(b=>b.transform.parent).ToArray();
        var originalMaterials=birches.Select(b=>b.GetComponent<MeshRenderer>().sharedMaterials).ToArray();
        int nodes=root.GetComponentsInChildren<Transform>(true).Length;
        var prefs=Field(c,"prefs");var quiet=prefs.GetType().GetField("quietCamera");bool old=(bool)quiet.GetValue(prefs);quiet.SetValue(prefs,true);
        var scene=t.GetMethod("ReedwaterScene",Private);
        g.level=0;g.X=-121.4f;g.Z=71.1f;g.day=1;scene.Invoke(c,new object[]{1f});
        var originalMeshes=birches.Select(b=>b.sharedMesh).ToArray();
        var originalRotations=originalParents.Select(x=>x.localRotation).ToArray();
        foreach(var season in new[]{CountySeason.Autumn,CountySeason.Winter,CountySeason.Spring,CountySeason.Summer})
        {
            int day=Enumerable.Range(1,365).First(d=>CountySeasons.Date(d).Season==season);
            g.day=day;
            // A season change while the forest is hidden applies correctly
            // on re-entry, without adding any renderer or collision.
            g.X=0;g.Z=0;scene.Invoke(c,new object[]{1f});Assert.False(root.gameObject.activeSelf);
            g.X=-121.4f;g.Z=71.1f;scene.Invoke(c,new object[]{1f});Assert.True(root.gameObject.activeSelf);
            for(int i=0;i<birches.Length;i++)
            {
                int variant=Array.IndexOf(summer,originalMeshes[i]);Assert.GreaterOrEqual(variant,0);
                Assert.AreSame(seasonal[(int)season,variant],birches[i].sharedMesh);
                Assert.AreSame(originalParents[i],birches[i].transform.parent);Assert.Less(Quaternion.Angle(originalRotations[i],originalParents[i].localRotation),.001f);
                var mats=birches[i].GetComponent<MeshRenderer>().sharedMaterials;
                Assert.AreSame(originalMaterials[i][0],mats[0]);Assert.AreSame(originalMaterials[i][1],mats[1]);Assert.Zero(birches[i].GetComponentsInChildren<Collider>(true).Length);
            }
            Assert.AreEqual(nodes,root.GetComponentsInChildren<Transform>(true).Length);
            // Consecutive calls in one season keep exact shared mesh references.
            var prior=birches.Select(b=>b.sharedMesh).ToArray();scene.Invoke(c,new object[]{1f});
            for(int i=0;i<birches.Length;i++)Assert.AreSame(prior[i],birches[i].sharedMesh);
        }
        for(int i=0;i<birches.Length;i++)Assert.AreSame(originalMeshes[i],birches[i].sharedMesh,"original summer exact object restored");
        quiet.SetValue(prefs,old);yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
