using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class BirchLitterSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static object F(object o,string n)=>o.GetType().GetField(n,Private).GetValue(o);
    [UnityTest] public IEnumerator ActualGroundMeshSeasonQualityAndSceneRetirement()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var g=c.Current;var scene=t.GetMethod("ReedwaterScene",Private);
        var economy=t.GetField("economy",Private);bool old=(bool)economy.GetValue(c);economy.SetValue(c,false);
        var litter=(Transform)F(c,"birchLitter");var root=(Transform)F(c,"reedwaterRoot");
        Assert.AreSame(root,litter.parent);Assert.Zero(litter.GetComponentsInChildren<Collider>(true).Length);
        var meshes=(Mesh[,])F(c,"birchLitterMeshes");var filter=litter.GetComponent<MeshFilter>();
        var source=Resources.Load<Texture2D>("Art/Maps/woodland_broadleaf_rgba");
        var mat=litter.GetComponent<MeshRenderer>().sharedMaterial;Assert.AreSame(source,mat.GetTexture("_BaseMap"));Assert.True(mat.IsKeywordEnabled("_ALPHATEST_ON"));
        var layout=BirchLitterAppearance.Layout(g.parcels);Assert.Greater(layout.Count,160);
        for(int a=0;a<2;a++)for(int q=0;q<2;q++)
        {
            var m=meshes[a,q];int leaves=layout.FindAll(p=>BirchLitterAppearance.Keeps(p,a==0?CountySeason.Autumn:CountySeason.Winter,q==1)).Count;
            Assert.AreEqual(leaves*6,m.vertexCount);Assert.AreEqual(m.vertexCount,m.uv.Length);Assert.AreEqual((uint)(leaves*12),m.GetIndexCount(0));
            foreach(var v in m.vertices){Assert.That(v.y,Is.InRange(-.080f,-.071f));Assert.GreaterOrEqual(Reedwater.TrailGap(v.x,v.z),.75f);}
        }
        g.X=-121.4f;g.Z=71.1f;g.level=0;g.day=1;scene.Invoke(c,new object[]{1f});Assert.False(litter.gameObject.activeSelf);
        int day=1;while(CountySeasons.Date(day).Season!=CountySeason.Autumn)day++;
        g.day=day;scene.Invoke(c,new object[]{1f});Assert.True(litter.gameObject.activeInHierarchy);Assert.AreSame(meshes[0,0],filter.sharedMesh);
        economy.SetValue(c,true);scene.Invoke(c,new object[]{1f});Assert.AreSame(meshes[0,1],filter.sharedMesh);
        g.day=CountySeasonChecks.FrostDay();scene.Invoke(c,new object[]{1f});Assert.AreSame(meshes[1,1],filter.sharedMesh);
        g.X=0;g.Z=0;scene.Invoke(c,new object[]{1f});Assert.False(litter.gameObject.activeInHierarchy);
        economy.SetValue(c,old);yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        Assert.False(litter);foreach(var mesh in meshes)Assert.False(mesh);LogAssert.NoUnexpectedReceived();
    }
}
