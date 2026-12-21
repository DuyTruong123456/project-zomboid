using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class InfectedIndividualModelsSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator SameModelOrdinaryWalkersHaveActualDistinctUpperBodyPoseWithoutChangingGait()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var klass=typeof(GameBootstrapper);var art=klass.GetField("art",Private).GetValue(c);var player=klass.GetField("survivor",Private).GetValue(c);var type=player.GetType();
        var g=new Expedition{scares=false};g.enemies.Clear();
        var poses=new List<Quaternion>();var actors=new List<object>();
        foreach(InfectedPosture profile in Enum.GetValues(typeof(InfectedPosture)))
        {
            int id=Enumerable.Range(100,2900).First(i=>InfectedModelAppearance.Desired(1,i)=="Walker"&&InfectedPostureAppearance.Profile(i)==profile);
            var e=new Infected(id,8,12);var actor=Activator.CreateInstance(type,new object[]{art,1,id,false,false,InfectedVariant.Classic});actors.Add(actor);
            for(int step=0;step<5;step++)type.GetMethod("Tick").Invoke(actor,new object[]{new Vector3(8,0,12+step*.025f),.033f,false,false,0f,0f,false,false,Vector3.forward,0f,g,0f,ZoneHit.Torso,null,e,false});
            Assert.AreEqual(profile,type.GetProperty("VisualPosture").GetValue(actor));Assert.AreEqual("Walker",type.GetProperty("VisualModel").GetValue(actor));
            var pose=(InfectedPosturePose)type.GetProperty("AppliedPosture").GetValue(actor);Assert.AreNotEqual(0,pose.SpinePitch);
            var spine=(Transform)type.GetField("spine",Private).GetValue(actor);poses.Add(spine.localRotation);
            e.injury=Affliction.Limping;type.GetMethod("Tick").Invoke(actor,new object[]{new Vector3(8,0,12.15f),.033f,false,false,0f,0f,false,false,Vector3.forward,0f,g,0f,ZoneHit.Torso,null,e,false});
            Assert.AreEqual(0,((InfectedPosturePose)type.GetProperty("AppliedPosture").GetValue(actor)).SpinePitch,"existing actual injury pose takes priority");
        }
        Assert.Greater(Quaternion.Angle(poses[0],poses[1]),5);
        foreach(var actor in actors)type.GetMethod("Release").Invoke(actor,null);
        yield return null;yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator ActualSameKindModelsHaveDistinctFittedGeometryAndCorrectGait()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var klass=typeof(GameBootstrapper);var art=klass.GetField("art",Private).GetValue(c);
        var player=klass.GetField("survivor",Private).GetValue(c);var type=player.GetType();var has=art.GetType().GetMethod("HasModel");
        void CheckGroup(int kind,string[] names,string gait)
        {
            var bodies=new HashSet<Mesh>();var wardrobes=new HashSet<string>();
            foreach(string name in names)
            {
                Assert.True((bool)has.Invoke(art,new object[]{name}),"actual source asset "+name);
                int id=InfectedModelAppearance.IdFor(kind,name);Assert.Greater(id,0);
                var actor=Activator.CreateInstance(type,new object[]{art,kind,id,false,false,InfectedVariant.Classic});
                Assert.AreEqual(kind,type.GetProperty("Type").GetValue(actor));Assert.AreEqual(InfectedVariant.Classic,type.GetProperty("Variant").GetValue(actor));
                Assert.AreEqual(name,type.GetProperty("VisualModel").GetValue(actor));
                var root=(Transform)type.GetField("root",Private).GetValue(actor);
                var body=(Transform)type.GetField("body",Private).GetValue(actor);Assert.AreEqual(name,body.name);
                var skin=body.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                var flesh=skin.Single(r=>r.name=="Body");Assert.True(bodies.Add(flesh.sharedMesh),"distinct actual body mesh");
                Assert.True(flesh.bones.All(b=>b&&b.IsChildOf(root)));Assert.NotNull(flesh.sharedMesh);
                var wardrobe=string.Join("|",skin.Where(r=>r.name.StartsWith("Cloth_")||r.name.StartsWith("Hair_")).Select(r=>r.name).OrderBy(k=>k));wardrobes.Add(wardrobe);
                var animator=body.GetComponent<Animation>();Assert.NotNull(animator);
                foreach(string clip in new[]{"lurk",gait,"maul","recoil"})
                    Assert.True(animator.Cast<AnimationState>().Any(a=>a.name==clip||a.name.EndsWith("|"+clip)||a.name.EndsWith(":"+clip)),"correct original gait and clips "+name+" "+clip);
                var baked=new Mesh();flesh.BakeMesh(baked);Assert.Greater(baked.vertexCount,0);Assert.Greater(baked.bounds.size.sqrMagnitude,0);Object.Destroy(baked);
                type.GetMethod("Release").Invoke(actor,null);
            }
            Assert.AreEqual(names.Length,bodies.Count);
            Assert.GreaterOrEqual(wardrobes.Count,Math.Min(3,names.Length),"genuinely distinct visible clothing/hair geometry");
        }
        CheckGroup(1,new[]{"Walker","WalkerCivilianA","WalkerCivilianB","WalkerCivilianC"},"shamble");
        CheckGroup(2,new[]{"Runner","RunnerCivilianA","RunnerCivilianB"},"pursuit");
        CheckGroup(3,new[]{"Brute","BruteCivilianA"},"trudge");
        CheckGroup(4,new[]{"Crawler","CrawlerCivilianA"},"drag");
        yield return null;yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
