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
public sealed class PoliceInteriorDetailSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object Field(object value,string name)=>value.GetType().GetField(name,Flags).GetValue(value);
    static Transform[] Boards(object chunk)
    {
        var decay=Field(chunk,"decay");
        return decay==null?new Transform[0]:((List<Transform>)Field(decay,"roots")).Where(t=>t&&t.name.StartsWith("Detention • ")).ToArray();
    }
    [UnityTest] public IEnumerator ActualPoliceFloorStairOpeningAndWallBoardsAreBoundedAndRetired()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var g=c.Current;var type=typeof(GameBootstrapper);
        var load=type.GetMethod("LoadChunk",Flags);var release=type.GetMethod("ReleaseChunk",Flags);
        var h=g.ByKey(Parcel.Police);var upper=h.above;
        var ground=load.Invoke(c,new object[]{h,true});var floor=(Transform)Field(ground,"tiles");
        Assert.NotNull(floor);Assert.AreSame(Field(ground,"details"),floor.parent);Assert.Zero(floor.GetComponentsInChildren<Collider>(true).Length);
        var baseMaterial=floor.GetComponent<MeshRenderer>().sharedMaterial;
        Assert.AreEqual("PoliceReceptionFloor",baseMaterial.name);Assert.NotNull(baseMaterial.GetTexture("_BaseMap"));Assert.NotNull(baseMaterial.GetTexture("_BumpMap"));
        Assert.IsNull(Field(ground,"tileOpening"));Assert.IsEmpty(Boards(ground));
        release.Invoke(c,new[]{ground});yield return null;Assert.False(floor);
        var chunk=load.Invoke(c,new object[]{upper,true});floor=(Transform)Field(chunk,"tiles");Assert.NotNull(floor);
        var mat=floor.GetComponent<MeshRenderer>().sharedMaterial;Assert.AreEqual("PoliceDetentionFloor",mat.name);
        Assert.AreNotSame(baseMaterial,mat);Assert.NotNull(mat.GetTexture("_BaseMap"));Assert.NotNull(mat.GetTexture("_BumpMap"));
        var cut=(Mesh)Field(chunk,"tileOpening");Assert.NotNull(cut);Assert.AreSame(cut,floor.GetComponent<MeshFilter>().sharedMesh);
        Assert.AreEqual(cut.vertexCount,cut.uv.Length);Assert.AreEqual(cut.vertexCount,cut.tangents.Length);
        // Actual concrete mesh has no triangle across the actual upper stairwell center.
        var a=h.Find(Fixture.Stairs);var b=upper.Find(Fixture.Stairs);
        float x=(a.X+b.X)*.5f,z=(a.Z+b.Z)*.5f;var vertices=cut.vertices;var idx=cut.GetTriangles(0);
        for(int i=0;i<idx.Length;i+=3)
        {
            var p=floor.TransformPoint(vertices[idx[i]]);var q=floor.TransformPoint(vertices[idx[i+1]]);var r=floor.TransformPoint(vertices[idx[i+2]]);
            bool over=x>Mathf.Min(p.x,q.x,r.x)+.01f&&x<Mathf.Max(p.x,q.x,r.x)-.01f&&z>Mathf.Min(p.z,q.z,r.z)+.01f&&z<Mathf.Max(p.z,q.z,r.z)-.01f;
            Assert.False(over,"actual stairwell center left open by original cut geometry");
        }
        var plans=PoliceInteriorAppearance.Layout(upper);var boards=Boards(chunk);Assert.AreEqual(2,boards.Length);
        var walls=(List<Transform>)Field(chunk,"walls");var meshes=new List<Mesh>();
        foreach(var plan in plans)
        {
            string name=plan.Kind==PoliceWallDetailKind.BookingScale?"Detention • worn booking chart":"Detention • empty evidence catalog";
            var root=boards.Single(t=>t.name==name);Assert.AreSame(walls[plan.Wall],root.parent);
            var renderer=root.GetComponent<MeshRenderer>();var mesh=root.GetComponent<MeshFilter>().sharedMesh;meshes.Add(mesh);
            Assert.NotNull(renderer);Assert.AreEqual(3,mesh.subMeshCount);Assert.That(mesh.vertexCount,Is.InRange(100,2600));
            Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);Assert.True(((List<Transform>)Field(chunk,"indoor")).Contains(root));
            Assert.AreEqual(plan.X,root.position.x,.001f);Assert.AreEqual(plan.Bottom+upper.Elevation,root.position.y,.001f);
            Assert.LessOrEqual(renderer.bounds.size.x,plan.Width+.02f);Assert.LessOrEqual(renderer.bounds.size.y,plan.Height+.02f);Assert.Less(renderer.bounds.size.z,.04f);
            var wall=walls[plan.Wall];wall.gameObject.SetActive(false);Assert.False(root.gameObject.activeInHierarchy);wall.gameObject.SetActive(true);
        }
        Assert.True(upper.items.FindAll(o=>o.kind==Fixture.InnerDoor).TrueForAll(o=>o.state.locked&&!o.state.open));
        release.Invoke(c,new[]{chunk});foreach(var root in boards){Assert.False(root.gameObject.activeSelf);Assert.IsNull(root.parent);}
        yield return null;Assert.False(floor);Assert.False(cut);foreach(var root in boards)Assert.False(root);foreach(var mesh in meshes)Assert.False(mesh);
        chunk=load.Invoke(c,new object[]{h,false});Assert.IsNull(Field(chunk,"tiles"));Assert.IsEmpty(Boards(chunk));release.Invoke(c,new[]{chunk});
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
