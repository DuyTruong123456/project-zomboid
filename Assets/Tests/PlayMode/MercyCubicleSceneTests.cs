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
public sealed class MercyCubicleSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object Field(object value,string name)=>value.GetType().GetField(name,Flags).GetValue(value);
    static Transform[] Cubicles(object chunk)
    {
        var decay=Field(chunk,"decay");
        return decay==null?new Transform[0]:((List<Transform>)Field(decay,"roots")).Where(t=>t&&t.name.StartsWith("Ward cubicle • ")).ToArray();
    }
    [UnityTest] public IEnumerator ActualWardCubiclesRespectBedFootprintsTexturesAndStreamCleanup()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var g=c.Current;var type=typeof(GameBootstrapper);
        var load=type.GetMethod("LoadChunk",Flags);var release=type.GetMethod("ReleaseChunk",Flags);
        var economy=type.GetField("economy",Flags);bool old=(bool)economy.GetValue(c);
        Material metal=null,fabric=null;
        foreach(int id in new[]{Parcel.Mercy,Parcel.WardFloor})
        {
            var floor=g.ByKey(id);int count=floor.items.Count;economy.SetValue(c,false);
            var plans=HospitalCubicleAppearance.Layout(floor,false);var chunk=load.Invoke(c,new object[]{floor,true});
            var roots=Cubicles(chunk);Assert.AreEqual(id==Parcel.Mercy?1:2,roots.Length);Assert.AreEqual(plans.Count,roots.Length);
            var meshes=new List<Mesh>();int fullVertices=0;
            foreach(var root in roots)
            {
                var plan=plans.Single(q=>root.name.EndsWith(" "+q.Bed));var renderer=root.GetComponent<MeshRenderer>();var mesh=root.GetComponent<MeshFilter>().sharedMesh;
                Assert.NotNull(renderer);Assert.NotNull(mesh);meshes.Add(mesh);
                Assert.AreEqual(2,mesh.subMeshCount);Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);Assert.AreEqual(mesh.vertexCount,mesh.tangents.Length);
                Assert.That(mesh.vertexCount,Is.InRange(160,320));fullVertices=mesh.vertexCount;
                Assert.AreEqual(plan.X,root.position.x,.001f);Assert.AreEqual(plan.Z,root.position.z,.001f);Assert.AreEqual(floor.Elevation,root.position.y,.001f);
                Assert.LessOrEqual(mesh.bounds.max.x,HospitalCubicleAppearance.XExtent+.001f);Assert.GreaterOrEqual(mesh.bounds.min.x,-HospitalCubicleAppearance.XExtent-.001f);
                Assert.LessOrEqual(mesh.bounds.max.z,HospitalCubicleAppearance.ZExtent+.001f);Assert.GreaterOrEqual(mesh.bounds.min.z,-HospitalCubicleAppearance.ZExtent-.001f);
                Assert.GreaterOrEqual(mesh.bounds.min.y,HospitalCubicleAppearance.MinY);Assert.LessOrEqual(mesh.bounds.max.y,HospitalCubicleAppearance.MaxY+.001f);
                Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);
                Assert.True(((List<Transform>)Field(chunk,"indoor")).Contains(root),"actual interior reveal registration");
                var mats=renderer.sharedMaterials;Assert.AreEqual(2,mats.Length);
                Assert.NotNull(mats[0].GetTexture("_BaseMap"));Assert.NotNull(mats[1].GetTexture("_BaseMap"));
                if(!metal){metal=mats[0];fabric=mats[1];}else{Assert.AreSame(metal,mats[0]);Assert.AreSame(fabric,mats[1]);}
                Assert.AreEqual(count,floor.items.Count);
            }
            release.Invoke(c,new[]{chunk});Assert.IsNull(Field(chunk,"decay"));
            foreach(var root in roots)Assert.False(root.gameObject.activeSelf);
            yield return null;foreach(var root in roots)Assert.False(root);foreach(var mesh in meshes)Assert.False(mesh);
            economy.SetValue(c,true);chunk=load.Invoke(c,new object[]{floor,true});roots=Cubicles(chunk);
            Assert.AreEqual(1,roots.Length);Assert.Less(roots[0].GetComponent<MeshFilter>().sharedMesh.vertexCount,fullVertices);
            release.Invoke(c,new[]{chunk});chunk=load.Invoke(c,new object[]{floor,false});Assert.IsEmpty(Cubicles(chunk));release.Invoke(c,new[]{chunk});
        }
        economy.SetValue(c,old);yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
