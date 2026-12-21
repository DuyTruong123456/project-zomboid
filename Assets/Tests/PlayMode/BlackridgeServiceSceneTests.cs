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

public sealed class BlackridgeServiceSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);
    static Transform[] Units(object chunk)
    {
        var decay=F(chunk,"decay");
        return decay==null?new Transform[0]:((List<Transform>)F(decay,"roots")).Where(t=>t&&t.name.StartsWith("Blackridge fixed cell service ")).ToArray();
    }
    [UnityTest] public IEnumerator ActualRearWallServiceMeshesFitAndRetire()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var g=c.Current;var type=typeof(GameBootstrapper);var floor=g.ByKey(Parcel.Prison).above;
        var load=type.GetMethod("LoadChunk",Flags);var release=type.GetMethod("ReleaseChunk",Flags);
        var setting=type.GetField("economy",Flags);bool old=(bool)setting.GetValue(c);setting.SetValue(c,false);
        var chunk=load.Invoke(c,new object[]{floor,true});var units=Units(chunk);Assert.AreEqual(2,units.Length);
        var walls=(List<Transform>)F(chunk,"walls");var rear=walls[BlackridgeServiceAppearance.RearWall(floor)];
        var meshes=new List<Mesh>();int full=0;
        foreach(var unit in units)
        {
            Assert.AreSame(rear,unit.parent);Assert.Contains(unit,(List<Transform>)F(chunk,"indoor"));
            var fixture=floor.items.Single(f=>unit.name.EndsWith(" "+f.id));
            Assert.AreEqual(Fixture.Toilet,fixture.kind);Assert.AreEqual(fixture.x,unit.position.x,.002f);
            var mesh=unit.GetComponent<MeshFilter>().sharedMesh;meshes.Add(mesh);full=mesh.vertexCount;
            Assert.That(full,Is.InRange(144,240));Assert.AreEqual(2,mesh.subMeshCount);Assert.AreEqual(full,mesh.uv.Length);
            var r=unit.GetComponent<MeshRenderer>();foreach(var m in r.sharedMaterials)Assert.NotNull(m.GetTexture("_BaseMap"));
            Assert.Zero(unit.GetComponentsInChildren<Collider>(true).Length);
            Assert.Less(r.bounds.size.z,BlackridgeServiceAppearance.Projection);Assert.Less(r.bounds.max.z,rear.position.z);
            Assert.Greater(r.bounds.min.z,fixture.z+.34f);Assert.Greater(r.bounds.min.y,floor.Elevation+BlackridgeServiceAppearance.MinY-.01f);
        }
        release.Invoke(c,new[]{chunk});foreach(var unit in units){Assert.False(unit.gameObject.activeSelf);Assert.IsNull(unit.parent);}
        yield return null;foreach(var unit in units)Assert.False(unit);foreach(var mesh in meshes)Assert.False(mesh);
        setting.SetValue(c,true);chunk=load.Invoke(c,new object[]{floor,true});units=Units(chunk);
        Assert.AreEqual(2,units.Length);foreach(var unit in units)Assert.Less(unit.GetComponent<MeshFilter>().sharedMesh.vertexCount,full);
        release.Invoke(c,new[]{chunk});chunk=load.Invoke(c,new object[]{floor,false});Assert.IsEmpty(Units(chunk));release.Invoke(c,new[]{chunk});
        setting.SetValue(c,old);yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
