using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class GutterRunoffSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);
    [UnityTest] public IEnumerator ActualOutletAndGapReusePoolAndStopOnDryCutawayAndRetirement()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);var g=c.Current;var type=typeof(GameBootstrapper);
        var chunks=(IDictionary)F(c,"chunks");var slots=(Array)F(c,"gutterFlow");
        var economy=type.GetField("economy",Flags);bool old=(bool)economy.GetValue(c);economy.SetValue(c,false);
        var update=type.GetMethod("StreamCounty",Flags);g.scares=false;g.silence=999;g.enemies.Clear();
        void Update()=>update.Invoke(c,new object[]{.2f});
        void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();Update();}
        void Approach(Parcel p)=>Stand(p.x+p.w+1.8f,p.z-p.d-2.9f);
        object Active(Parcel h)
        {
            Assert.True(chunks.Contains(h.id));var source=F(chunks[h.id],"roofDrain");Assert.NotNull(source);
            foreach(var slot in slots)if(slot!=null&&ReferenceEquals(F(slot,"source"),source))return slot;
            Assert.Fail("actual roof has pooled runoff");return null;
        }
        var hazel=g.ByKey(130);var bell=g.ByKey(131);
        g.day=1;g.minutes=450;Assert.True(g.Raining);Approach(hazel);var slotA=Active(hazel);var rig=F(slotA,"source");
        var outlet=(Transform)F(slotA,"outlet");var gap=(Transform)F(slotA,"gap");
        Assert.AreEqual(F(rig,"outlet"),outlet.position);Assert.AreEqual(F(rig,"gap"),gap.position);Assert.True(gap.gameObject.activeSelf);
        var pool=(Transform)F(c,"gutterFlowRoot");var mesh=outlet.GetComponent<MeshFilter>().sharedMesh;
        Assert.AreEqual(24,mesh.vertexCount);Assert.AreSame(mesh,gap.GetComponent<MeshFilter>().sharedMesh);Assert.Zero(pool.GetComponentsInChildren<Collider>(true).Length);
        Approach(bell);var slotB=Active(bell);Assert.False(((Transform)F(slotB,"gap")).gameObject.activeSelf);
        Assert.AreSame(pool,F(c,"gutterFlowRoot"));Assert.AreEqual(6,pool.childCount);
        economy.SetValue(c,true);Update();int n=0;foreach(var s in slots)if(F(s,"source")!=null)n++;Assert.That(n,Is.InRange(0,1));
        economy.SetValue(c,false);g.minutes=740;Update();Assert.False(g.Raining);
        foreach(var s in slots){Assert.IsNull(F(s,"source"));Assert.False(((Transform)F(s,"outlet")).gameObject.activeSelf);}
        g.minutes=450;Approach(hazel);Active(hazel);
        Stand(hazel.x,hazel.z);var hidden=F(chunks[hazel.id],"roofDrain");
        foreach(var s in slots)Assert.AreNotSame(hidden,F(s,"source"));
        Stand(0,0);Assert.False(chunks.Contains(hazel.id));Assert.AreSame(pool,F(c,"gutterFlowRoot"));
        economy.SetValue(c,old);yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
