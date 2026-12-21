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
public sealed class OriginWearSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualRigSwitchesCosmeticCohortsWithoutDuplicatingOrChangingNpc()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var enter=typeof(GameBootstrapper).GetMethod("Enter",Private);
        var player=typeof(GameBootstrapper).GetField("survivor",Private).GetValue(controller);
        var playerType=player.GetType();
        var look=playerType.GetMethod("ApplyOriginLook");
        var match=playerType.GetMethod("OriginAccessoriesMatch");
        var count=playerType.GetProperty("OriginAccessoryCount");
        var root=(Transform)playerType.GetField("root",Private).GetValue(player);
        int total=OriginAppearance.Count(SurvivorOrigin.ClinicAide)+OriginAppearance.Count(SurvivorOrigin.RailTechnician)+OriginAppearance.Count(SurvivorOrigin.ForestSurveyor);
        var originals=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Origin wear / ",StringComparison.Ordinal)).ToArray();
        Assert.AreEqual(total,originals.Length);
        var originalIds=originals.Select(t=>t.GetInstanceID()).ToArray();
        var material=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.sharedMaterial);
        Color sharedColor=material.sharedMaterial.GetColor("_BaseColor");
        foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.ClinicAide,SurvivorOrigin.Morgan})
        {
            var run=new Expedition{scares=false};Assert.True(run.ChooseOrigin(origin));run.enemies.Clear();run.silence=999;
            enter.Invoke(controller,new object[]{run});yield return null;
            look.Invoke(player,new object[]{origin});look.Invoke(player,new object[]{origin});
            Assert.True((bool)match.Invoke(player,new object[]{origin}),origin.ToString());
            Assert.AreEqual(OriginAppearance.Count(origin),(int)count.GetValue(player));
            Assert.AreEqual(sharedColor,material.sharedMaterial.GetColor("_BaseColor"),"No shared material mutation");
            var active=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Origin wear / ",StringComparison.Ordinal)).ToArray();
            CollectionAssert.AreEquivalent(originalIds,active.Select(t=>t.GetInstanceID()).ToArray());
            Assert.AreEqual(OriginAppearance.Count(origin),active.Count(t=>t.gameObject.activeSelf));
            foreach(var t in active){Assert.IsNull(t.GetComponent<Collider>());Assert.NotNull(t.GetComponent<MeshFilter>().sharedMesh);}
            Assert.AreEqual(OriginAppearance.Hooded(origin),root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Cloth_hoodie").gameObject.activeSelf);
        }
        // An ordinary living resident uses the same class/material library. Its
        // previous appearance must survive even if a background call is attempted.
        var art=typeof(GameBootstrapper).GetField("art",Private).GetValue(controller);
        var npc=Activator.CreateInstance(playerType,new object[]{art,0,999,false,false,InfectedVariant.Classic});
        var npcRoot=(Transform)playerType.GetField("root",Private).GetValue(npc);
        var npcJacket=npcRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Cloth_jacket");
        var before=new MaterialPropertyBlock();npcJacket.GetPropertyBlock(before,0);
        look.Invoke(npc,new object[]{SurvivorOrigin.ForestSurveyor});
        var after=new MaterialPropertyBlock();npcJacket.GetPropertyBlock(after,0);
        Assert.AreEqual(before.GetColor("_BaseColor"),after.GetColor("_BaseColor"));
        Assert.True(npcJacket.gameObject.activeSelf);
        Assert.AreEqual(0,(int)count.GetValue(npc));
        Assert.False(npcRoot.GetComponentsInChildren<Transform>(true).Any(t=>t.name.StartsWith("Origin wear / ",StringComparison.Ordinal)));
        playerType.GetMethod("Release").Invoke(npc,null);yield return null;
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
