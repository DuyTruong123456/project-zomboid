using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class VehicleConditionSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualElapsedWinterChangesGlassFinishAndClearsAfterRunningEngine()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();var klass=typeof(GameBootstrapper);
        var g=VehicleRainChecks.WinterGlass();var v=g.Car;
        var rig=klass.GetMethod("Coachwork",Private).Invoke(controller,new object[]{v});var rt=rig.GetType();
        var root=(Transform)rt.GetField("root").GetValue(rig);var glass=(Transform)rt.GetField("glass").GetValue(rig);
        var update=klass.GetMethod("UpdateGlassFrost",Private);var draw=glass.GetComponent<Renderer>();
        var shared=draw.sharedMaterial;Color baseColor=shared.GetColor("_BaseColor");
        var pattern=(Transform)rt.GetField("frostPattern").GetValue(rig);Assert.NotNull(pattern);Assert.True(pattern.gameObject.activeSelf);
        Assert.IsNull(pattern.GetComponent<Collider>());Assert.That(pattern.GetComponent<MeshFilter>().sharedMesh.vertexCount,Is.InRange(150,250));
        var block=new MaterialPropertyBlock();update.Invoke(controller,new object[]{rig,v});draw.GetPropertyBlock(block);
        Assert.False(block.isEmpty);Assert.Greater(block.GetColor("_BaseColor").r,baseColor.r);Assert.AreSame(shared,draw.sharedMaterial);
        Assert.AreEqual(baseColor,shared.GetColor("_BaseColor"));g.Ignition();g.Advance(18);
        update.Invoke(controller,new object[]{rig,v});draw.GetPropertyBlock(block);Assert.True(block.isEmpty);Assert.AreSame(shared,draw.sharedMaterial);Assert.False(pattern.gameObject.activeSelf);
        Object.Destroy(root.gameObject);foreach(var mesh in (List<Mesh>)rt.GetField("meshes").GetValue(rig))Object.Destroy(mesh);
        yield return null;LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator ActualCarRigSwapsWindowMeshesAndRetiresOwnedObjects()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);
        var coach=klass.GetMethod("Coachwork",Private);
        var update=klass.GetMethod("UpdateWindowCondition",Private);
        foreach(int type in new[]{0,1,2})
        {
            var v=Vehicle.Create(800+type,type,0,0,0,10);
            var rig=coach.Invoke(controller,new object[]{v});var rt=rig.GetType();
            var root=(Transform)rt.GetField("root").GetValue(rig);
            var glass=(Transform)rt.GetField("glass").GetValue(rig);
            var marks=(Transform[])rt.GetField("windowStages").GetValue(rig);
            var meshes=(List<Mesh>)rt.GetField("meshes").GetValue(rig);
            Assert.AreEqual(3,marks.Length);
            foreach(var mark in marks)
            {
                Assert.IsNull(mark.GetComponent<Collider>());
                var m=mark.GetComponent<MeshFilter>().sharedMesh;
                Assert.Contains(m,meshes);
                Assert.That(m.vertexCount,Is.InRange(8,300));
            }
            foreach(int condition in new[]{100,60,20,0,40,80,100})
            {
                v.parts[(int)CarPart.Windows]=condition;update.Invoke(controller,new object[]{rig,v});
                var look=VehicleConditionAppearance.Windows(v);
                Assert.AreEqual(look,rt.GetField("windowLook").GetValue(rig));
                Assert.AreEqual(look!=WindowLook.Missing,glass.gameObject.activeSelf);
                for(int i=0;i<marks.Length;i++)Assert.AreEqual((int)look==i+1,marks[i].gameObject.activeSelf);
            }
            Object.Destroy(root.gameObject);foreach(var mesh in meshes)Object.Destroy(mesh);
            yield return null;Assert.True(root==null);foreach(var mesh in meshes)Assert.True(mesh==null);
        }
        LogAssert.NoUnexpectedReceived();
    }
}
