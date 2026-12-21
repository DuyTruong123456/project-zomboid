using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class VehicleBodyWearSceneTests
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator RealCoachworkChangesWearWithoutNewCollidersAndRetiresMeshes()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();var klass=typeof(GameBootstrapper);
        var coach=klass.GetMethod("Coachwork",Private);var refresh=klass.GetMethod("UpdateVehicleBodyWear",Private);
        foreach(int type in new[]{0,1,2})
        {
            var v=Vehicle.Create(900+type,type,0,0,0,10);var rig=coach.Invoke(c,new object[]{v});var rt=rig.GetType();
            var root=(Transform)rt.GetField("root").GetValue(rig);var stages=(Transform[])rt.GetField("bodyWeather").GetValue(rig);
            var meshes=(List<Mesh>)rt.GetField("meshes").GetValue(rig);
            Assert.AreEqual(2,stages.Length);
            foreach(var stage in stages)
            {
                var mesh=stage.GetComponent<MeshFilter>().sharedMesh;Assert.Contains(mesh,meshes);
                Assert.That(mesh.vertexCount,Is.InRange(24,VehicleBodyAppearance.MaxMarkVertices));Assert.IsNull(stage.GetComponent<Collider>());
            }
            foreach(int health in new[]{100,89,55,0,100})
            {
                v.parts[(int)CarPart.Body]=health;refresh.Invoke(c,new object[]{rig,v});
                var look=VehicleBodyAppearance.Look(v);
                Assert.AreEqual(look is VehicleBodyLook.Weathered or VehicleBodyLook.Battered,stages[0].gameObject.activeSelf);
                Assert.AreEqual(look==VehicleBodyLook.Battered,stages[1].gameObject.activeSelf);
            }
            Object.Destroy(root.gameObject);foreach(var mesh in meshes)Object.Destroy(mesh);yield return null;
            Assert.True(root==null);foreach(var mesh in meshes)Assert.True(mesh==null);
        }
        LogAssert.NoUnexpectedReceived();
    }
}
