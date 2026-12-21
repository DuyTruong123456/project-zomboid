using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class ShirtAccessoryFitSceneTests
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static bool Hit(Vector3 org,Vector3 dir,Vector3 a,Vector3 b,Vector3 c,out float t)
    {
        t=0;var e1=b-a;var e2=c-a;var p=Vector3.Cross(dir,e2);
        float det=Vector3.Dot(e1,p);if(Mathf.Abs(det)<1e-7f)return false;
        float inv=1/det;var offset=org-a;float u=Vector3.Dot(offset,p)*inv;
        if(u<0||u>1)return false;
        var q=Vector3.Cross(offset,e1);float v=Vector3.Dot(dir,q)*inv;
        if(v<0||u+v>1)return false;
        t=Vector3.Dot(e2,q)*inv;return t>=0;
    }
    [UnityTest] public IEnumerator ActualRoleShirtFrontWebbingClearsSkinnedFabricInWardrobePose()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();var type=typeof(GameBootstrapper);
        var actor=type.GetField("survivor",Private).GetValue(c);var t=actor.GetType();
        var root=(Transform)t.GetField("root",Private).GetValue(actor);
        var garments=(SkinnedMeshRenderer[])t.GetField("originGarments",Private).GetValue(actor);
        var wear=(Transform[][])t.GetField("originWear",Private).GetValue(actor);
        var set=t.GetMethod("ApplyOriginLook");var tick=t.GetMethod("Tick");
        foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist})
        {
            var g=new Expedition{scares=false,silence=999};g.ChooseOrigin(origin);g.enemies.Clear();
            set.Invoke(actor,new object[]{origin});
            tick.Invoke(actor,new object[]{Vector3.zero,.05f,false,false,0f,0f,false,false,Vector3.forward,0f,g,0f,ZoneHit.Torso,null,null,true});
            var shirt=garments[(int)OriginUpperGarment.Shirt];Assert.True(shirt.gameObject.activeSelf);
            var baked=new Mesh();shirt.BakeMesh(baked);var v=baked.vertices;var tris=baked.triangles;
            for(int k=0;k<v.Length;k++)v[k]=shirt.transform.TransformPoint(v[k]);
            for(int partIndex=0;partIndex<wear[(int)origin].Length;partIndex++)
            {
                var spec=OriginAppearance.Part(origin,partIndex);
                if(spec.anchor!=OriginAnchor.Chest || !spec.label.Contains("strap")&&!spec.label.Contains("lanyard"))continue;
                var part=wear[(int)origin][partIndex];
                int sampled=0,visible=0;float minimum=1,maximum=-1;
                var web=part.GetComponent<MeshFilter>().sharedMesh.vertices;
                for(int j=0;j<9;j++)
                {
                    // Sample the actual curved/interpolated mesh front rather
                    // than assuming its old straight primitive coordinates.
                    float y=-.40f+.10f*j,bestY=float.PositiveInfinity;
                    foreach(var q in web)bestY=Mathf.Min(bestY,Mathf.Abs(q.y-y));
                    if(bestY>.085f)continue;
                    float front=float.NegativeInfinity;Vector3 sum=Vector3.zero;int count=0;
                    foreach(var q in web)
                    {
                        if(Mathf.Abs(q.y-y)>bestY+.012f)continue;
                        var world=part.TransformPoint(q);float depth=Vector3.Dot(root.forward,world);
                        if(depth>front+.0015f){front=depth;sum=world;count=1;}
                        else if(depth>=front-.0015f){sum+=world;count++;}
                    }
                    if(count==0)continue;
                    var sample=sum/count;
                    var from=sample+root.forward*.32f;float nearest=float.PositiveInfinity;
                    for(int i=0;i<tris.Length;i+=3)
                        if(Hit(from,-root.forward,v[tris[i]],v[tris[i+1]],v[tris[i+2]],out float distance))nearest=Mathf.Min(nearest,distance);
                    if(float.IsPositiveInfinity(nearest))continue;
                    sampled++;float clearance=nearest-.32f;minimum=Mathf.Min(minimum,clearance);maximum=Mathf.Max(maximum,clearance);
                    if(clearance>=-.003f)visible++;
                }
                TestContext.WriteLine("Actual shirt webbing fit "+origin+" "+spec.label+" visible "+visible+"/"+sampled+" minimum "+minimum+" maximum "+maximum);
                Assert.GreaterOrEqual(sampled,5);
                Assert.GreaterOrEqual(visible,sampled-1,"Actual webbing must remain out of shirt: "+origin+" "+spec.label);
                Assert.That(minimum,Is.GreaterThan(.001f));Assert.That(maximum,Is.LessThan(.016f));
            }
            Object.Destroy(baked);
        }
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
