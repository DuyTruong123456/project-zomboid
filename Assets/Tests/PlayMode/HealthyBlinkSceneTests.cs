using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class HealthyBlinkSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static bool Hit(Vector3 from,Vector3 direction,Vector3 a,Vector3 b,Vector3 c)
    {
        Vector3 e=b-a,f=c-a,p=Vector3.Cross(direction,f);
        float det=Vector3.Dot(e,p);if(Mathf.Abs(det)<.00000001f)return false;
        float inv=1/det;Vector3 t=from-a;float u=Vector3.Dot(t,p)*inv;if(u<0||u>1)return false;
        var q=Vector3.Cross(t,e);float v=Vector3.Dot(direction,q)*inv;if(v<0||u+v>1)return false;
        float d=Vector3.Dot(f,q)*inv;return d>0&&d<.299f;
    }
    static int Visible(Vector3[] skin,int[] triangles,Vector3[] samples,Vector3 view)
    {
        int visible=0;
        foreach(var eye in samples)
        {
            bool hit=false;var start=eye+view*.30f;
            for(int i=0;i<triangles.Length;i+=3)if(Hit(start,-view,skin[triangles[i]],skin[triangles[i+1]],skin[triangles[i+2]])){hit=true;break;}
            if(!hit)visible++;
        }
        return visible;
    }
    [UnityTest] public IEnumerator SixActualHealthyFacesBlinkWithRealEyelidsAndRecover()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);var klass=typeof(GameBootstrapper);
        var player=klass.GetField("survivor",Private).GetValue(c);var type=player.GetType();
        var root=(Transform)type.GetField("root",Private).GetValue(player);
        var r=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var skin=r.Single(x=>x.name=="Body");var eye=r.Single(x=>x.name=="Eyes");var brow=r.Single(x=>x.name=="Eyebrows");
        var apply=type.GetMethod("ApplyOriginLook");var blink=type.GetMethod("SetHealthyBlinkWeight",Private);var tick=type.GetMethod("Tick");
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            var g=new Expedition{scares=false};g.ChooseOrigin(origin);g.enemies.Clear();
            apply.Invoke(player,new object[]{origin});Assert.True((bool)type.GetProperty("HealthyBlinkReady").GetValue(player));
            tick.Invoke(player,new object[]{new Vector3(0,.05f,0),.05f,false,false,0f,0f,false,false,root.forward,0f,g,0f,ZoneHit.Torso,null,null,true});
            blink.Invoke(player,new object[]{0f});
            var skinOpen=new Mesh();skin.BakeMesh(skinOpen);var eyeOpen=new Mesh();eye.BakeMesh(eyeOpen);var browOpen=new Mesh();brow.BakeMesh(browOpen);
            var reference=skin.sharedMesh;var cornea=eye.sharedMaterials.Single(m=>m.name=="Cornea");
            var ev=eyeOpen.vertices.Select(v=>eye.transform.TransformPoint(v)).ToArray();
            var sv=skinOpen.vertices.Select(v=>skin.transform.TransformPoint(v)).ToArray();
            var tris=skinOpen.triangles;
            blink.Invoke(player,new object[]{1f});Assert.AreEqual(1f,type.GetProperty("HealthyBlinkWeight").GetValue(player));
            var skinClosed=new Mesh();skin.BakeMesh(skinClosed);var eyeClosed=new Mesh();eye.BakeMesh(eyeClosed);var browClosed=new Mesh();brow.BakeMesh(browClosed);
            var cv=skinClosed.vertices.Select(v=>skin.transform.TransformPoint(v)).ToArray();
            var closedEye=eyeClosed.vertices.Select(v=>eye.transform.TransformPoint(v)).ToArray();
            Assert.AreSame(reference,skin.sharedMesh);Assert.AreSame(cornea,eye.sharedMaterials.Single(m=>m.name=="Cornea"));
            Assert.AreEqual(ev.Length,closedEye.Length);Assert.AreEqual(sv.Length,cv.Length);
            float skinDelta=0,eyeDelta=0,browDelta=0;
            for(int i=0;i<sv.Length;i++)skinDelta=Mathf.Max(skinDelta,Vector3.Distance(sv[i],cv[i]));
            for(int i=0;i<ev.Length;i++)eyeDelta=Mathf.Max(eyeDelta,Vector3.Distance(ev[i],closedEye[i]));
            var bv0=browOpen.vertices;var bv1=browClosed.vertices;
            for(int i=0;i<bv0.Length;i++)browDelta=Mathf.Max(browDelta,Vector3.Distance(bv0[i],bv1[i]));
            Assert.That(skinDelta,Is.InRange(.006f,.025f));Assert.Less(eyeDelta,.00001f);Assert.That(browDelta,Is.InRange(.00002f,.003f));
            Vector3 center=Vector3.zero;foreach(var v in ev)center+=v;center/=ev.Length;
            foreach(int side in new[]{-1,1})
            {
                var front=ev.Where(v=>Vector3.Dot(v-center,root.right)*side>0)
                    .OrderByDescending(v=>Vector3.Dot(v,root.forward)).Take(32).ToArray();
                int open=Visible(sv,tris,front,root.forward),closed=Visible(cv,tris,front,root.forward);
                Assert.Greater(open,5,"Actual open eye "+origin+" side "+side);
                Assert.LessOrEqual(closed,1,"Actual eyelid must occlude closed eye "+origin+" side "+side);
            }
            blink.Invoke(player,new object[]{0f});Assert.AreEqual(0f,type.GetProperty("HealthyBlinkWeight").GetValue(player));
            var recovered=new Mesh();skin.BakeMesh(recovered);
            var recoveredV=recovered.vertices;var originalV=skinOpen.vertices;
            for(int i=0;i<originalV.Length;i++)Assert.That(Vector3.Distance(originalV[i],recoveredV[i]),Is.LessThan(.00001f));
            foreach(var m in new[]{skinOpen,eyeOpen,browOpen,skinClosed,eyeClosed,browClosed,recovered})Object.Destroy(m);
        }
        var art=klass.GetField("art",Private).GetValue(c);
        var infected=Activator.CreateInstance(type,new object[]{art,1,999,false,false,InfectedVariant.Classic});
        Assert.False((bool)type.GetProperty("HealthyBlinkReady").GetValue(infected));
        type.GetMethod("Release").Invoke(infected,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
