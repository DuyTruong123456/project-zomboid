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
    // The combined import may split a neutral vertex at a hard normal or UV
    // seam. Compare the posed surfaces, not the importer dictionary order.
    static void CheckSurface(SkinnedMeshRenderer wrap,Mesh laid,Mesh garment,Transform player)
    {
        var v=laid.vertices;var n=laid.normals;var tex=wrap.sharedMesh.uv;var ids=laid.triangles;
        var original=garment.vertices;var source=garment.triangles;
        Assert.Greater(source.Length,100,"actual baked garment topology is available");
        Assert.AreEqual(v.Length,tex.Length);Assert.AreEqual(v.Length,n.Length);
        int measured=0,near=0,positive=0,left=0,right=0,front=0,back=0;
        float depthSum=0;bool upper=wrap.name.Contains("upper");
        const float maxDepth=.013f;
        for(int i=0;i<ids.Length;i+=3)
        {
            int a=ids[i],b=ids[i+1],c=ids[i+2];
            float alphaCoordinate=(tex[a].y+tex[b].y+tex[c].y)/3f;
            if(alphaCoordinate<.16f||alphaCoordinate>.84f)continue;
            var p=(v[a]+v[b]+v[c])/3f;var outward=(n[a]+n[b]+n[c]).normalized;
            if(outward.sqrMagnitude<.99f||Vector3.Cross(v[b]-v[a],v[c]-v[a]).sqrMagnitude<1e-10f)continue;
            measured++;
            float nearest=float.PositiveInfinity;
            for(int j=0;j<source.Length;j+=3)
            {
                var x=original[source[j]];var y=original[source[j+1]];var z=original[source[j+2]];
                if(p.x<Mathf.Min(x.x,Mathf.Min(y.x,z.x))-maxDepth||p.x>Mathf.Max(x.x,Mathf.Max(y.x,z.x))+maxDepth||
                   p.y<Mathf.Min(x.y,Mathf.Min(y.y,z.y))-maxDepth||p.y>Mathf.Max(x.y,Mathf.Max(y.y,z.y))+maxDepth||
                   p.z<Mathf.Min(x.z,Mathf.Min(y.z,z.z))-maxDepth||p.z>Mathf.Max(x.z,Mathf.Max(y.z,z.z))+maxDepth)continue;
                var ab=y-x;var ac=z-x;var normal=Vector3.Cross(ab,ac);
                float alignment=Vector3.Dot(normal,outward);
                if(Mathf.Abs(alignment)<normal.magnitude*.20f||Mathf.Abs(alignment)<1e-9f)continue;
                float hit=Vector3.Dot(normal,p-x)/alignment;
                if(Mathf.Abs(hit)>maxDepth||Mathf.Abs(hit)>=Mathf.Abs(nearest))continue;
                var at=p-outward*hit-x;
                float xx=Vector3.Dot(ab,ab),xy=Vector3.Dot(ab,ac),yy=Vector3.Dot(ac,ac);
                float det=xx*yy-xy*xy;if(det<1e-12f)continue;
                float q=Vector3.Dot(at,ab),r=Vector3.Dot(at,ac);
                float u=(yy*q-xy*r)/det,w=(xx*r-xy*q)/det;
                if(u>=-.005f&&w>=-.005f&&u+w<=1.005f)nearest=hit;
            }
            if(float.IsInfinity(nearest))continue;
            float world=nearest*wrap.transform.TransformVector(outward).magnitude;
            if(Mathf.Abs(world)>.010f)continue;
            near++;depthSum+=world;
            if(world>.00015f)positive++;
            var placed=player.InverseTransformPoint(wrap.transform.TransformPoint(p));
            if(placed.x<-.055f)left++;
            if(placed.x>.055f)right++;
            if(placed.z>.045f)front++;
            if(placed.z<-.045f)back++;
        }
        string actual=wrap.name+" / "+wrap.transform.parent.name+" actual posed coverage near "+near+"/"+measured+", positive "+positive+"/"+measured+", depth "+(depthSum/Mathf.Max(1,near));
        Assert.GreaterOrEqual(measured,48,actual);
        Assert.GreaterOrEqual(near,Mathf.CeilToInt(measured*.96f),actual);
        Assert.GreaterOrEqual(positive,Mathf.CeilToInt(measured*.90f),actual);
        Assert.That(depthSum/near,Is.InRange(.0007f,.006f),actual);
        Assert.Greater(left,5,actual);Assert.Greater(right,5,actual);
        if(upper){Assert.Greater(front,5,actual);Assert.Greater(back,5,actual);}
    }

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
                Assert.That(r.sharedMesh.bindposes.Length,Is.EqualTo(r.bones.Length),"authored skin binding preserved");
                if(original.sharedMesh.isReadable)
                {
                    Assert.AreEqual(other.Length,v.Length,"active fit uses the same exact render mesh import");
                    float closest=float.MaxValue,worst=0;
                    foreach(int i in indices)
                    {
                        float distance=Vector3.Distance(r.transform.TransformPoint(v[i]),original.transform.TransformPoint(other[i]));
                        closest=Mathf.Min(closest,distance);worst=Mathf.Max(worst,distance);
                    }
                    Assert.Greater(closest,.0001f,"overlay is offset from the same physical surface");
                    Assert.Less(worst,.009f,"rendered band remains on its actual fabric after posing "+r.name);
                }
                CheckSurface(r,overlay,cloth,root);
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
