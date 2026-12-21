using System.Reflection;
using System.Collections;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class CollectorDetailSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);
    [UnityTest] public IEnumerator ActualOriginalBarrelCatchmentAndFiniteGaugeRemainInsideBay()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);var t=typeof(GameBootstrapper);
        var g=new Expedition{day=1,minutes=450,scares=false};g.Claim();g.Claim();g.camp.nextRaid=99;
        t.GetField("game",Flags).SetValue(c,g);var draw=t.GetMethod("DrawCommunity",Flags);
        var s=new Installation{kind=Facility.Collector,bay=7,work=25};
        g.camp.sites.Add(s);g.camp.raw=0;
        void Update()=>draw.Invoke(c,new object[]{0f});
        var yard=(Transform[])F(c,"yard");var views=(System.Array)F(c,"yardCollectors");
        Update();Assert.True(yard[s.bay].name.EndsWith("MaterialsSet"));Assert.IsNull(views.GetValue(s.bay));
        s.work=0;Update();var root=yard[s.bay];var rig=views.GetValue(s.bay);Assert.NotNull(rig);
        var funnel=root.Find("Fitted metal rain catchment");Assert.NotNull(funnel);Assert.NotNull(root.Find("Barrel_01 group"));
        var material=funnel.GetComponent<MeshRenderer>().sharedMaterial;Assert.NotNull(material.GetTexture("_BaseMap"));
        Assert.AreEqual(85,funnel.GetComponent<MeshFilter>().sharedMesh.vertexCount);
        Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);
        foreach(var f in root.GetComponentsInChildren<MeshFilter>(true))
        {
            var b=f.sharedMesh.bounds;
            for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)for(int y=-1;y<=1;y+=2)
            {
                var p=root.InverseTransformPoint(f.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3(x,y,z))));
                Assert.LessOrEqual(Mathf.Abs(p.x),.82f);Assert.LessOrEqual(Mathf.Abs(p.z),.58f);
            }
        }
        var fill=(Transform)F(rig,"fill");Assert.False(fill.gameObject.activeSelf);
        g.Advance(35);Update();Assert.Greater(g.camp.raw,0);Assert.True(fill.gameObject.activeSelf);
        Assert.AreEqual(CollectorAppearance.GaugeHeight*CollectorAppearance.Fill(g.camp),fill.localScale.y,.001f);
        Assert.AreSame(root,yard[s.bay]);Assert.AreSame(rig,views.GetValue(s.bay));
        g.camp.raw=g.camp.Tank;Update();Assert.AreEqual(CollectorAppearance.GaugeHeight,fill.localScale.y,.001f);Assert.AreSame(root,yard[s.bay]);
        s.hp=0;Update();Assert.IsNull(views.GetValue(s.bay));Assert.True(yard[s.bay].name.EndsWith("Wreck"));
        yield return null;Assert.False(root);
        g.camp.sites.Remove(s);Update();Assert.IsNull(yard[s.bay]);Assert.IsNull(views.GetValue(s.bay));
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
