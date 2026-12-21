using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class PlayerDressingSceneTests
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualGarmentsKeepRegionalDressingFittedAcrossSixOriginsAndMovement()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var ct=typeof(GameBootstrapper);var a=ct.GetField("survivor",Flags).GetValue(c);
        var at=a.GetType();var root=(Transform)at.GetField("root",Flags).GetValue(a);
        var mask=at.GetProperty("PlayerDressingRegions",Flags);
        var enter=ct.GetMethod("Enter",Flags);var present=ct.GetMethod("Present",Flags);
        Mesh cloth=new Mesh(),overlay=new Mesh();
        Material finish=null;
        void CheckFit(int expected)
        {
            Assert.AreEqual(expected,mask.GetValue(a));
            int visible=0;
            foreach(var r in root.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if(!r.name.EndsWith("dressing"))continue;
                visible++;
                if(!finish)finish=r.sharedMaterial;
                Assert.AreSame(finish,r.sharedMaterial);Assert.True(finish.IsKeywordEnabled("_ALPHATEST_ON"));
                Assert.Null(r.GetComponent<Collider>());
                var original=r.transform.parent.GetComponent<SkinnedMeshRenderer>();Assert.NotNull(original);
                r.BakeMesh(overlay);original.BakeMesh(cloth);
                var v=overlay.vertices;var other=cloth.vertices;var indices=overlay.triangles;
                Assert.That(indices.Length,Is.InRange(12,PlayerDressingAppearance.MaxIndices));
                Assert.AreEqual(other.Length,v.Length,"exact neutral combined source uses matching garment topology");
                float closest=float.MaxValue,worst=0;
                foreach(int i in indices)
                {
                    float distance=Vector3.Distance(r.transform.TransformPoint(v[i]),original.transform.TransformPoint(other[i]));
                    closest=Mathf.Min(closest,distance);worst=Mathf.Max(worst,distance);
                }
                Assert.Greater(closest,.0001f,"overlay is offset from the same physical surface");
                Assert.Less(worst,.009f,"rendered band remains on its actual fabric after posing "+r.name);
            }
            Assert.AreEqual(expected==3?2:expected==0?0:1,visible);
        }
        for(int i=0;i<SurvivorBackground.Count;i++)
        {
            var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.ChooseOrigin((SurvivorOrigin)i);
            g.X=g.CameraX=8;g.Z=g.CameraZ=10;g.Plant();g.Refresh(true);
            g.woundLoad=46;g.upperWound=24;g.legWound=22;g.dressing=95;
            enter.Invoke(c,new object[]{g});yield return null;CheckFit(3);
            for(int tick=0;tick<8;tick++){g.Step(1,1,false,true,false,.035f);present.Invoke(c,null);yield return null;}
            CheckFit(3);
            g.gear[1]=(int)Item.Coat+1;present.Invoke(c,null);yield return null;CheckFit(3);
            g.dressing=0;present.Invoke(c,null);yield return null;CheckFit(0);
        }
        var legacy=new Expedition{scares=false,silence=999,dressing=95,woundLoad=40};
        enter.Invoke(c,new object[]{legacy});yield return null;CheckFit(0);
        Object.Destroy(cloth);Object.Destroy(overlay);
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        Assert.False(finish,"owned shared textile cleaned on teardown");LogAssert.NoUnexpectedReceived();
    }
}
