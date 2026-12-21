using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class InfectedAdditionalIndividualAssetTests
{
    [UnityTest] public IEnumerator ActualBruteAndCrawlerPeopleUseOriginalTypeClipsWithDifferentRealMesh()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        foreach(var type in new[]{"Brute","Crawler"})
        {
            var prior=Resources.Load<GameObject>("Art/Models/"+type);var alt=Resources.Load<GameObject>("Art/Models/"+type+"CivilianA");
            Assert.NotNull(prior);Assert.NotNull(alt);
            var root=Object.Instantiate(alt);var anim=root.GetComponent<Animation>();Assert.NotNull(anim);
            var old=prior.GetComponent<Animation>();Assert.NotNull(old);
            var r=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var body=r.Single(x=>x.name=="Body");
            Assert.AreNotSame(prior.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(x=>x.name=="Body").sharedMesh,body.sharedMesh);
            Assert.AreEqual(53,body.bones.Length);Assert.True(body.sharedMesh.isReadable);
            Assert.True(body.bones.All(b=>b&&b.IsChildOf(root.transform)));
            Assert.AreEqual(body.sharedMesh.vertexCount,body.sharedMesh.colors.Length);
            Assert.True(r.Any(x=>x.name==(type=="Brute"?"Cloth_hoodie":"Cloth_shirt")));
            Assert.AreEqual(type=="Brute",r.Any(x=>x.name.StartsWith("Hair_")));
            string gait=type=="Brute"?"trudge":"drag";
            foreach(var clip in new[]{"lurk",gait,"maul","recoil"})
            {
                string name="Armature|"+clip;Assert.NotNull(anim[name]);Assert.NotNull(old[name]);
                Assert.True(anim[name].clip.legacy);Assert.AreEqual(old[name].length,anim[name].length,.001f);
            }
            string move="Armature|"+gait;anim.Play(move);var s=anim[move];s.normalizedTime=.15f;anim.Sample();
            var a=new Mesh();body.BakeMesh(a);s.normalizedTime=.65f;anim.Sample();
            var bmesh=new Mesh();body.BakeMesh(bmesh);
            var va=a.vertices;var vb=bmesh.vertices;Assert.AreEqual(va.Length,vb.Length);
            float delta=0;for(int i=0;i<va.Length;i++)delta=Mathf.Max(delta,(va[i]-vb[i]).magnitude);
            Assert.Greater(delta,.01f,"Actual alternate type gait deforms skinned adult "+type);
            Assert.False(root.GetComponentsInChildren<Collider>(true).Any());
            Object.Destroy(a);Object.Destroy(bmesh);Object.Destroy(root);
        }
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
