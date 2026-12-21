using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class VergeGrowthSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);
    [UnityTest] public IEnumerator OriginalCurbGrowthAdvancesInPlaceAndUsesBoundedSourceCutout()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var economy=t.GetField("economy",Flags);
        var g=new Expedition{scares=false,silence=999,minutes=755,hungerPerHour=0,thirstPerHour=0,fatiguePerHour=0};g.enemies.Clear();
        Assert.True(VergeGrowthAppearance.CaptureSite(g,out var site));
        g.X=g.CameraX=site.X-.7f*site.Side;g.Z=g.CameraZ=site.Z;g.Refresh(true);
        economy.SetValue(c,false);t.GetMethod("Enter",Flags).Invoke(c,new object[]{g});
        var draw=t.GetMethod("Present",Flags);draw.Invoke(c,null);yield return null;
        var fresh=(MeshRenderer)F(c,"vergeRenderer");Assert.True(!fresh||!fresh.gameObject.activeSelf);
        g.Advance(4*1440);draw.Invoke(c,null);yield return null;Assert.AreEqual(5,g.day);
        var r=(MeshRenderer)F(c,"vergeRenderer");Assert.True(r&&r.gameObject.activeInHierarchy);
        Assert.AreSame(F(c,"terrainRoot"),r.transform.parent);
        var mat=r.sharedMaterial;
        Assert.True(mat.IsKeywordEnabled("_ALPHATEST_ON"));Assert.AreEqual("roadside_weed_rgba",mat.GetTexture("_BaseMap").name);
        Assert.Zero(r.GetComponents<Collider>().Length);Assert.Zero(r.GetComponents<Light>().Length);
        var mesh=r.GetComponent<MeshFilter>().sharedMesh;int young=mesh.vertexCount;
        var plan=(List<RoadVergeSpot>)F(c,"vergePlan");Assert.True(plan.Exists(p=>p.Id==site.Id));
        Assert.That(plan.Count,Is.InRange(2,VergeGrowthAppearance.FullCap));
        int revision=(int)F(c,"vergeBuildRevision");
        draw.Invoke(c,null);draw.Invoke(c,null);Assert.AreEqual(revision,F(c,"vergeBuildRevision"),"idle frame never regenerates mesh");
        g.Advance(25*1440);draw.Invoke(c,null);yield return null;Assert.AreEqual(30,g.day);
        Assert.AreSame(mesh,r.GetComponent<MeshFilter>().sharedMesh);
        Assert.Greater(mesh.vertexCount,young*2);Assert.LessOrEqual(mesh.vertexCount,VergeGrowthAppearance.MaxVertices);
        // Every blade stays in the material band measured on the original
        // Street model, rather than drifting across a walkable vehicle lane.
        foreach(var p in mesh.vertices)
        {
            var spot=plan.Find(s=>Mathf.Abs(p.x-s.X)<(s.Vertical?VergeGrowthAppearance.Across:VergeGrowthAppearance.Along)+.001f&&
                Mathf.Abs(p.z-s.Z)<(s.Vertical?VergeGrowthAppearance.Along:VergeGrowthAppearance.Across)+.001f);
            Assert.AreNotEqual(0,spot.Id);Assert.True(VergeGrowthAppearance.Safe(spot,g.parcels));
            Assert.That(p.y,Is.InRange(spot.CurbTop-.002f,spot.CurbTop+.32f));
        }
        int full=mesh.vertexCount;economy.SetValue(c,true);draw.Invoke(c,null);
        Assert.Less(mesh.vertexCount,full);Assert.LessOrEqual(plan.Count,VergeGrowthAppearance.EconomyCap);Assert.True(plan.Exists(p=>p.Id==site.Id));
        g.X=g.CameraX=-32;g.Z=g.CameraZ=0;g.Refresh(true);draw.Invoke(c,null);Assert.False(r.gameObject.activeSelf);
        g.X=g.CameraX=site.X;g.Z=g.CameraZ=site.Z;g.Refresh(true);draw.Invoke(c,null);
        Assert.True(r.gameObject.activeSelf);Assert.AreSame(mesh,r.GetComponent<MeshFilter>().sharedMesh);
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;Assert.False(mesh);
        LogAssert.NoUnexpectedReceived();
    }
}
