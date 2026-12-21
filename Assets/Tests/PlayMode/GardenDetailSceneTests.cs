using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public sealed class GardenDetailSceneTests
{
    [UnityTest] public IEnumerator ActualGardenBedMeshesFollowWaterGrowthAndHarvest()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;var klass=typeof(GameBootstrapper);
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        klass.GetMethod("Enter",flags).Invoke(c,new object[]{g});
        g.X=g.CameraX=0;g.Z=g.CameraZ=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();
        g.camp.claimed=true;g.camp.nextRaid=99;g.camp.seeds=2;g.camp.raw=4;
        var s=new Installation{kind=Facility.Garden,bay=0,soil=100};g.camp.sites.Add(s);
        var draw=klass.GetMethod("DrawCommunity",flags);var yard=(Transform[])klass.GetField("yard",flags).GetValue(c);
        void Draw()=>draw.Invoke(c,new object[]{0f});
        Renderer[] Details()=>yard[0].GetComponentsInChildren<Renderer>().Where(x=>x.name.StartsWith("Garden detail / ")).ToArray();
        int Count(string name)=>Details().Count(x=>x.name.EndsWith(name));
        Draw();var empty=yard[0];Assert.Greater(Count("Worked soil"),0);Assert.AreEqual(0,Count("Crop stem"));
        g.Tend(s,2,"Plant");Draw();Assert.AreNotSame(empty,yard[0]);var thirsty=yard[0];
        var drySoil=Details().Single(x=>x.name.EndsWith("Soil bed")).sharedMaterial.color;
        g.Tend(s,0,"Water");Draw();Assert.AreNotSame(thirsty,yard[0]);
        Assert.AreNotEqual(drySoil,Details().Single(x=>x.name.EndsWith("Soil bed")).sharedMaterial.color);
        Assert.AreEqual(0,Count("Ripe crop"));
        g.Advance(12*60);g.Tend(s,0,"Water");g.Advance(12*60);g.Tend(s,0,"Water");g.Advance(60);Draw();
        Assert.AreEqual(5,s.Stage);Assert.Greater(Count("Ripe crop"),0);
        // Actual ripe crop centers must not all be buried inside the real
        // foliage mesh bounds. The leaf geometry remains textured source art.
        var foliage=Details().Where(r=>r.name.EndsWith("Crop foliage")).ToArray();
        var fruit=Details().Where(r=>r.name.EndsWith("Ripe crop")).ToArray();
        Assert.Greater(foliage.Length,0);
        Assert.True(foliage.All(r=>r.GetComponent<MeshFilter>().sharedMesh.vertexCount>20));
        Assert.True(fruit.Any(r=>!foliage.Any(l=>l.bounds.Contains(r.bounds.center))),"ripe visible fruit not entirely hidden by foliage");
        Assert.LessOrEqual(Details().Length,22);Assert.True(Details().All(x=>!x.GetComponent<Collider>()&&x.GetComponent<MeshFilter>().sharedMesh));
        var ripe=yard[0];g.Tend(s,0,"Harvest");Draw();Assert.AreNotSame(ripe,yard[0]);
        Assert.AreEqual(0,Count("Ripe crop"));Assert.Greater(Count("Worked soil"),0);
        yield return null;Assert.False(ripe);Assert.False(empty);Assert.False(thirsty);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
