using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class WillowPlaygroundSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);
    [UnityTest] public IEnumerator ActualSchoolPersonalObjectsFitAndReleaseWithoutGameplayMutation()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var school=c.Current.ByKey(Parcel.School);
        t.GetField("economy",Flags).SetValue(c,false);
        var load=t.GetMethod("LoadChunk",Flags);var release=t.GetMethod("ReleaseChunk",Flags);
        foreach(var h in new[]{school,school.above})
        {
            var stock=new System.Collections.Generic.Dictionary<int,int>();foreach(var o in h.items)stock[o.id]=o.state.stock;
            var chunk=load.Invoke(c,new object[]{h,true});var roots=new System.Collections.Generic.List<Transform>();int count=0;
            foreach(var raw in (System.Collections.IEnumerable)F(chunk,"props"))
            {
                var fitting=(Fitting)F(raw,"o");var dressing=(Transform)F(raw,"schoolDressing");
                var specs=SchoolPersonalDressing.Plan(fitting);Assert.AreEqual(stock[fitting.id],fitting.state.stock);
                if(specs.Length==0){Assert.IsTrue(dressing==null);continue;}
                Assert.NotNull(dressing,$"actual school {h.id} fixture {fitting.id}");Assert.AreSame(F(raw,"model"),dressing.parent);Assert.AreEqual(specs.Length,dressing.childCount);
                Assert.Zero(dressing.GetComponentsInChildren<Collider>(true).Length);
                foreach(Transform item in dressing)
                {
                    Assert.True(FortInteriorDressing.RelativeBounds(dressing,item,out var b));
                    Assert.That(b.size.x,Is.InRange(.10f,.5f));Assert.That(b.size.y,Is.InRange(.02f,.25f));Assert.That(b.size.z,Is.InRange(.1f,.32f));
                }
                roots.Add(dressing);count++;
            }
            Assert.AreEqual(h.id==school.id?3:6,count);
            release.Invoke(c,new[]{chunk});yield return null;
            foreach(var root in roots)Assert.True(root==null);
        }
        LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator OriginalSchoolYardUsesSourceMaterialsAndFullySupportedFittedSwing()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var load=t.GetMethod("LoadChunk",Flags);var release=t.GetMethod("ReleaseChunk",Flags);
        var school=c.Current.ByKey(Parcel.School);
        Assert.True(WillowPlaygroundAppearance.TrySwing(school,out var footprint));
        var chunk=load.Invoke(c,new object[]{school,true});var yard=(Transform)F(chunk,"grounds");
        var slab=yard.Find("Willow original yard slab");Assert.NotNull(slab);
        Assert.AreEqual(new Vector3(15,.1f,8),slab.localScale);Assert.AreEqual(-.05f,slab.localPosition.y,.0001f);
        var finish=slab.GetComponent<MeshRenderer>().sharedMaterial;
        Assert.AreEqual("worn_asphalt",finish.GetTexture("_BaseMap").name);Assert.NotNull(finish.GetTexture("_BumpMap"));
        Assert.Zero(yard.GetComponentsInChildren<Collider>(true).Length);
        var swing=yard.Find("Original standing swing pair");Assert.NotNull(swing);
        Assert.AreEqual(footprint.x,swing.position.x,.001f);Assert.AreEqual(footprint.z,swing.position.z,.001f);
        var mesh=swing.GetComponent<MeshFilter>().sharedMesh;var v=mesh.vertices;
        Assert.That(v.Length,Is.InRange(300,WillowPlaygroundAppearance.MaxSwingVertices));
        Assert.AreEqual(4,mesh.subMeshCount);
        foreach(var point in v)
        {
            Assert.LessOrEqual(Mathf.Abs(point.x),footprint.w*.5f+.001f);
            Assert.LessOrEqual(Mathf.Abs(point.z),footprint.d*.5f+.001f);
            Assert.GreaterOrEqual(point.y,.0f);
        }
        var colors=swing.GetComponent<MeshRenderer>().sharedMaterials;
        Assert.AreEqual("rusty_painted_metal",colors[1].GetTexture("_BaseMap").name);
        Assert.AreEqual("wood_planks_dirt",colors[3].GetTexture("_BaseMap").name);
        int reaches=0,feet=0,hangers=0;
        foreach(int i in mesh.GetTriangles(1))
        {
            var p=v[i];
            if(p.y>WillowPlaygroundAppearance.BeamHeight-.065f&&Mathf.Abs(p.z)<.057f)reaches++;
            if(p.y<.065f&&Mathf.Abs(p.z)>.53f)feet++;
        }
        foreach(int i in mesh.GetTriangles(2))if(v[i].y>2.14f&&Mathf.Abs(v[i].z)<.028f)hangers++;
        Assert.Greater(reaches,40,"both pairs physically meet the top bar");Assert.Greater(feet,40);
        Assert.Greater(hangers,40,"actual seat chain tops reach the bar hardware");
        var chalk=yard.Find("Faded playground scuffs and chalk").GetComponent<MeshFilter>().sharedMesh;
        Assert.That(chalk.vertexCount,Is.InRange(90,WillowPlaygroundAppearance.MaxPaintVertices));
        foreach(var n in chalk.normals)Assert.Greater(n.y,.95f,"all low decals actually face the camera/sky");
        release.Invoke(c,new[]{chunk});yield return null;Assert.False(yard);Assert.True(mesh&&chalk);
        var reloaded=load.Invoke(c,new object[]{school,false});var newYard=(Transform)F(reloaded,"grounds");
        Assert.AreSame(mesh,newYard.Find("Original standing swing pair").GetComponent<MeshFilter>().sharedMesh);
        var other=load.Invoke(c,new object[]{c.Current.ByKey(Parcel.Prison),true});
        Assert.IsNull(((Transform)F(other,"grounds")).Find("Original standing swing pair"));
        release.Invoke(c,new[]{reloaded});release.Invoke(c,new[]{other});yield return null;
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;Assert.False(mesh);Assert.False(chalk);
        LogAssert.NoUnexpectedReceived();
    }
}
