using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class InfectedIndividualAssetSceneTests
{
    [UnityTest] public IEnumerator ActualSameKindPeopleHaveDistinctMeshesAndOriginalBakedAnimations()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        string[] names={"WalkerCivilianA","WalkerCivilianB","WalkerCivilianC","RunnerCivilianA","RunnerCivilianB"};
        string[] coats={"Cloth_hoodie","Cloth_shirt","Cloth_shirt","Cloth_shirt","Cloth_hoodie"};
        string[] hair={"Hair_bob02",null,"Hair_short02","Hair_short04",null};
        float[] top=new float[names.Length];
        var originalWalk=Resources.Load<GameObject>("Art/Models/Walker");
        var originalRun=Resources.Load<GameObject>("Art/Models/Runner");
        Assert.NotNull(originalWalk);Assert.NotNull(originalRun);
        var originals=new[]{originalWalk.GetComponent<Animation>(),originalRun.GetComponent<Animation>()};
        var seen=new System.Collections.Generic.HashSet<Mesh>();
        for(int i=0;i<names.Length;i++)
        {
            var prefab=Resources.Load<GameObject>("Art/Models/"+names[i]);Assert.NotNull(prefab,names[i]);
            var actor=Object.Instantiate(prefab);var rig=actor.GetComponent<Animation>();Assert.NotNull(rig,names[i]);
            var renderers=actor.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Assert.True(renderers.Any(r=>r.name==coats[i]));
            if(hair[i]==null)Assert.False(renderers.Any(r=>r.name.StartsWith("Hair_")));
            else Assert.True(renderers.Any(r=>r.name==hair[i]));
            var skin=renderers.Single(r=>r.name=="Body");Assert.True(seen.Add(skin.sharedMesh));
            Assert.True(skin.sharedMesh.isReadable);Assert.AreEqual(53,skin.bones.Length);
            Assert.True(skin.bones.All(b=>b&&b.IsChildOf(actor.transform)));
            Assert.AreEqual(skin.sharedMesh.vertexCount,skin.sharedMesh.colors.Length);
            Assert.IsFalse(actor.GetComponentsInChildren<Collider>(true).Any());
            var prior=originals[i<3?0:1];string gait=i<3?"shamble":"pursuit";
            foreach(var clip in new[]{"lurk",gait,"maul","recoil"})
            {
                string key="Armature|"+clip;var actual=rig[key];var expected=prior[key];
                Assert.NotNull(actual,names[i]+clip);Assert.NotNull(expected);
                Assert.True(actual.clip.legacy);Assert.AreEqual(expected.length,actual.length,.001f);
            }
            string walk="Armature|"+gait;rig.Play(walk);
            var state=rig[walk];state.normalizedTime=.18f;rig.Sample();
            var a=new Mesh();skin.BakeMesh(a);
            state.normalizedTime=.62f;rig.Sample();
            var bmesh=new Mesh();skin.BakeMesh(bmesh);
            var av=a.vertices;var bv=bmesh.vertices;Assert.AreEqual(av.Length,bv.Length);
            float deformation=0;
            for(int k=0;k<av.Length;k++)deformation=Mathf.Max(deformation,(av[k]-bv[k]).magnitude);
            Assert.Greater(deformation,.02f,"Actual original type animation on alternate fitted skin "+names[i]);
            top[i]=av.Max(p=>skin.transform.TransformPoint(p).y);
            Object.Destroy(a);Object.Destroy(bmesh);Object.Destroy(actor);
        }
        Assert.AreEqual(5,seen.Count);
        Assert.Greater(Mathf.Abs(top[0]-top[1]),.04f,"Ordinary walker people have real different fitted heights");
        Assert.Greater(Mathf.Abs(top[3]-top[4]),.04f,"Same runner type has real different fitted heights");
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
