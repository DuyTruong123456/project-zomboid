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
public sealed class OriginOpenBobSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static bool Hit(Vector3 from,Vector3 direction,Vector3 a,Vector3 b,Vector3 c)
    {
        Vector3 e=b-a,f=c-a,p=Vector3.Cross(direction,f);
        float det=Vector3.Dot(e,p);if(Mathf.Abs(det)<.0000001f)return false;
        float inv=1/det;Vector3 t=from-a;float u=Vector3.Dot(t,p)*inv;if(u<0||u>1)return false;
        var q=Vector3.Cross(t,e);float v=Vector3.Dot(direction,q)*inv;if(v<0||u+v>1)return false;
        float d=Vector3.Dot(f,q)*inv;return d>0&&d<.248f;
    }
    [UnityTest] public IEnumerator InezHasActualShortBobWithOpenOtherEyeAndRetainsOriginalNeighborBob()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(c);
        var type=player.GetType();var root=(Transform)type.GetField("root",Private).GetValue(player);
        type.GetMethod("ApplyOriginLook").Invoke(player,new object[]{SurvivorOrigin.Projectionist});
        Assert.AreEqual(OriginHairStyle.OpenBob,type.GetProperty("ActiveHair").GetValue(player));
        var g=new Expedition{scares=false};g.ChooseOrigin(SurvivorOrigin.Projectionist);
        type.GetMethod("Tick").Invoke(player,new object[]{new Vector3(0,.05f,0),.05f,false,false,0f,0f,false,false,root.forward,0f,g,0f,ZoneHit.Torso,null,null,true});
        var hair=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Hair_bob02");
        var previous=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Hair_bob01");
        var eyes=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Eyes");
        Assert.True(hair.gameObject.activeSelf);Assert.False(previous.gameObject.activeSelf);
        Assert.NotNull(hair.sharedMaterial.GetTexture("_BaseMap"));Assert.True(hair.bones.All(b=>b&&b.IsChildOf(root)));
        Assert.IsNull(hair.GetComponent<Collider>());
        var hm=new Mesh();var em=new Mesh();hair.BakeMesh(hm);eyes.BakeMesh(em);
        var hv=hm.vertices.Select(v=>hair.transform.TransformPoint(v)).ToArray();var ev=em.vertices.Select(v=>eyes.transform.TransformPoint(v)).ToArray();
        int[] tris=hm.triangles;Vector3 center=Vector3.zero;foreach(var p in ev)center+=p;center/=ev.Length;
        // One eye remains hidden by source side fringe, but the other must be
        // geometrically clear at frontal and both modest orbit angles.
        foreach(float angle in new[]{-17f,0f,17f})
        {
            var view=Quaternion.AngleAxis(angle,Vector3.up)*root.forward;int best=10;
            foreach(int side in new[]{-1,1})
            {
                var front=ev.Where(v=>Vector3.Dot(v-center,root.right)*side>0)
                    .OrderByDescending(v=>Vector3.Dot(v,view)).Take(10).ToArray();
                int blocked=0;foreach(var p in front)
                {
                    bool hit=false;foreach(var i in Enumerable.Range(0,tris.Length/3))
                        if(Hit(p+view*.25f,-view,hv[tris[i*3]],hv[tris[i*3+1]],hv[tris[i*3+2]])){hit=true;break;}
                    if(hit)blocked++;
                }
                best=Math.Min(best,blocked);
            }
            Assert.LessOrEqual(best,1,"At least one actual eye remains open from orbit "+angle);
        }
        Object.Destroy(hm);Object.Destroy(em);
        type.GetMethod("UpdateOriginHairHelmet",Private).Invoke(player,new object[]{true});Assert.False(hair.gameObject.activeSelf);
        type.GetMethod("UpdateOriginHairHelmet",Private).Invoke(player,new object[]{false});Assert.True(hair.gameObject.activeSelf);
        var art=klass.GetField("art",Private).GetValue(c);
        var neighbor=Activator.CreateInstance(type,new object[]{art,0,1,false,false,InfectedVariant.Classic});
        Assert.AreEqual(OriginHairStyle.LayeredBob,type.GetProperty("ActiveHair").GetValue(neighbor));
        Assert.AreEqual(1,type.GetProperty("VisibleHairCount").GetValue(neighbor));
        type.GetMethod("Release").Invoke(neighbor,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
