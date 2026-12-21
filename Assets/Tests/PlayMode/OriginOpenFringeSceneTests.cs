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
public sealed class OriginOpenFringeSceneTests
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
    [UnityTest] public IEnumerator ActualTiedBackHairLeavesBothEyesGeometricallyOpen()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var root=(Transform)type.GetField("root",Private).GetValue(player);
        type.GetMethod("ApplyOriginLook").Invoke(player,new object[]{SurvivorOrigin.ClinicAide});
        Assert.AreEqual(OriginHairStyle.TiedBack,type.GetProperty("ActiveHair").GetValue(player));
        var g=new Expedition{scares=false};g.ChooseOrigin(SurvivorOrigin.ClinicAide);
        type.GetMethod("Tick").Invoke(player,new object[]{new Vector3(0,.05f,0),.05f,false,false,0f,0f,false,false,root.forward,0f,g,0f,ZoneHit.Torso,null,null,true});
        var pony=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Hair_ponytail01");
        var eyes=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Eyes");
        Assert.True(pony.gameObject.activeSelf);Assert.NotNull(pony.sharedMaterial.GetTexture("_BaseMap"));
        var hairBake=new Mesh();var eyeBake=new Mesh();pony.BakeMesh(hairBake);eyes.BakeMesh(eyeBake);
        var hv=hairBake.vertices.Select(v=>pony.transform.TransformPoint(v)).ToArray();
        var ev=eyeBake.vertices.Select(v=>eyes.transform.TransformPoint(v)).ToArray();
        int[] triangles=hairBake.triangles;
        Vector3 center=Vector3.zero;foreach(var v in ev)center+=v;center/=ev.Length;
        // Actual pose and actual scene body forward; test frontmost points on
        // each eye. No colliders or alpha assumptions; conservative geometric.
        foreach(int side in new[]{-1,1})
        {
            var front=ev.Where(v=>Vector3.Dot(v-center,root.right)*side>0)
                .OrderByDescending(v=>Vector3.Dot(v,root.forward)).Take(10).ToArray();
            Assert.AreEqual(10,front.Length);int blocked=0;
            foreach(var eye in front)
            {
                var ray=eye+root.forward*.25f;bool occluded=false;
                for(int k=0;k<triangles.Length;k+=3)
                    if(Hit(ray,-root.forward,hv[triangles[k]],hv[triangles[k+1]],hv[triangles[k+2]])){occluded=true;break;}
                if(occluded)blocked++;
            }
            Assert.LessOrEqual(blocked,1,"Tied-back healthy hair must reveal both front eyes, side "+side);
        }
        Object.Destroy(hairBake);Object.Destroy(eyeBake);
        type.GetMethod("UpdateOriginHairHelmet",Private).Invoke(player,new object[]{true});
        Assert.False(pony.gameObject.activeSelf);
        type.GetMethod("UpdateOriginHairHelmet",Private).Invoke(player,new object[]{false});
        Assert.True(pony.gameObject.activeSelf);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
