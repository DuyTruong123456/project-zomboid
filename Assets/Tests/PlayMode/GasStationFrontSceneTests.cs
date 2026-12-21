using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class GasStationFrontSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);
    [UnityTest] public IEnumerator ActualMarketRowStationKeepsDoorAndUsesOnlyWallAndOverheadClearances()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var g=c.Current;var h=g.ByKey(GasStopAppearance.ParcelId);
        var stream=t.GetMethod("StreamCounty",Flags);var chunks=(IDictionary)F(c,"chunks");
        Assert.True(GasStopAppearance.TryFront(h,out var door,out var l,out var r));
        int fixtures=h.items.Count;var originalFuel=h.Find(Fixture.Fuel);int count=originalFuel.state.stock;
        void Move(float x,float z){g.X=x;g.Z=z;g.Refresh(true);stream.Invoke(c,new object[]{.05f});}
        Move(door.X,door.Z-3.3f);Assert.True(chunks.Contains(h.id));
        var root=(Transform)F(chunks[h.id],"grounds");Assert.True(root.gameObject.activeInHierarchy);
        Assert.AreEqual(door.Z,root.position.z,.001f);
        Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);Assert.Zero(root.GetComponentsInChildren<Light>(true).Length);
        var fascia=root.Find("Canopy and stripped fuel cabinets");
        var m=fascia.GetComponent<MeshFilter>().sharedMesh;
        Assert.AreEqual(4,m.subMeshCount);Assert.That(m.vertexCount,Is.InRange(360,GasStopAppearance.MaxFasciaVertices));
        var mats=fascia.GetComponent<MeshRenderer>().sharedMaterials;
        Assert.AreEqual("rusty_painted_metal",mats[0].GetTexture("_BaseMap").name);
        int left=0,right=0,overhead=0;
        foreach(var p in m.vertices)
        {
            if(p.y>=GasStopAppearance.TopClearance){overhead++;continue;}
            float x=p.x+h.x;
            var support=x<door.X?l:r;
            Assert.True(p.z>=-GasStopAppearance.CaseDepth-.001f&&p.z<=.0f);
            Assert.LessOrEqual(Mathf.Abs(support.x-x),support.w*.5f-.34f);
            Assert.False(Mathf.Abs(x-door.X)<1.1f,"lower dressing cannot narrow the actual door");
            if(x<door.X)left++;else right++;
        }
        Assert.Greater(left,100);Assert.Greater(right,100);Assert.Greater(overhead,100);
        var apron=root.Find("Abraded forecourt edge paint").GetComponent<MeshFilter>().sharedMesh;
        Assert.That(apron.vertexCount,Is.InRange(20,GasStopAppearance.MaxApronVertices));
        foreach(var v in apron.vertices)Assert.Greater(Mathf.Abs(v.x),1.3f,"entry center stays visually clear");
        Assert.True(root.Find("Faded MARKET ROW FUEL letters"));Assert.AreSame(originalFuel,h.Find(Fixture.Fuel));
        Assert.AreEqual(fixtures,h.items.Count);Assert.AreEqual(count,originalFuel.state.stock);
        Move(h.x,h.z);Assert.False(root.gameObject.activeInHierarchy);
        Move(door.X,door.Z-3.3f);Assert.True(root.gameObject.activeInHierarchy);
        Move(8,10);yield return null;Assert.False(root);Assert.False(chunks.Contains(h.id));Assert.True(m&&apron);
        Move(door.X,door.Z-3.3f);var reloaded=(Transform)F(chunks[h.id],"grounds");
        Assert.AreSame(m,reloaded.Find("Canopy and stripped fuel cabinets").GetComponent<MeshFilter>().sharedMesh);
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;Assert.False(m);Assert.False(apron);
        LogAssert.NoUnexpectedReceived();
    }
}
