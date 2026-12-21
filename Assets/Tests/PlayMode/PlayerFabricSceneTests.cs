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
public sealed class PlayerFabricSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator SixOriginPalettesRestoreExactlyAndNpcMaterialIsUnchanged()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var look=type.GetMethod("ApplyOriginLook");var wet=type.GetMethod("UpdatePlayerWetLook");
        var root=(Transform)type.GetField("root",Private).GetValue(player);
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            look.Invoke(player,new object[]{origin});wet.Invoke(player,new object[]{0f});
            var garment=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name==OriginOutfitAppearance.MeshName(OriginOutfitAppearance.Base(origin)));
            var mat=garment.sharedMaterial;var shared=mat.GetColor("_BaseColor");
            var dry=new MaterialPropertyBlock();garment.GetPropertyBlock(dry,0);
            Color baseline=dry.isEmpty?shared:dry.GetColor("_BaseColor");
            float dryGloss=origin==SurvivorOrigin.Morgan?MorganMaterialAppearance.Gloss(mat.name,mat.GetFloat("_Smoothness")):OriginHeadAppearance.FabricGloss(mat.name,mat.GetFloat("_Smoothness"));
            Assert.AreEqual(dryGloss,dry.isEmpty?mat.GetFloat("_Smoothness"):dry.GetFloat("_Smoothness"),.001f,"actual configured dry indexed gloss");
            var count=(int)type.GetProperty("PlayerFabricSlots").GetValue(player);Assert.Greater(count,0);
            var priorAttachments=(int)type.GetProperty("OriginAccessoryCount").GetValue(player);
            foreach(float amount in new[]{30f,85f,30f,0f})
            {
                wet.Invoke(player,new object[]{amount});var block=new MaterialPropertyBlock();garment.GetPropertyBlock(block,0);
                var expected=PlayerFabricAppearance.Look(amount);
                Assert.AreEqual(expected,type.GetProperty("PlayerWetLook").GetValue(player));
                Assert.AreEqual(count,type.GetProperty("PlayerFabricSlots").GetValue(player));
                if(expected==FabricWetLook.Dry)
                {
                    Assert.AreEqual(dry.isEmpty,block.isEmpty);
                    Assert.AreEqual(baseline,block.isEmpty?shared:block.GetColor("_BaseColor"));
                    Assert.AreEqual(dryGloss,block.isEmpty?mat.GetFloat("_Smoothness"):block.GetFloat("_Smoothness"),.001f,"exact indexed dry gloss restored");
                }
                else
                {
                    float shade=PlayerFabricAppearance.Shade(expected,false);
                    Assert.AreEqual(new Color(baseline.r*shade,baseline.g*shade,baseline.b*shade,baseline.a),block.GetColor("_BaseColor"));
                    Assert.AreEqual(PlayerFabricAppearance.Gloss(expected,dryGloss,false),block.GetFloat("_Smoothness"),.001f);
                }
                Assert.AreEqual(shared,mat.GetColor("_BaseColor"));
                Assert.AreEqual(priorAttachments,type.GetProperty("OriginAccessoryCount").GetValue(player));
            }
        }
        wet.Invoke(player,new object[]{90f});type.GetMethod("Reset").Invoke(player,null);
        Assert.AreEqual(FabricWetLook.Dry,type.GetProperty("PlayerWetLook").GetValue(player));
        var art=klass.GetField("art",Private).GetValue(controller);
        var npc=Activator.CreateInstance(type,new object[]{art,0,999,false,false,InfectedVariant.Classic});
        var npcRoot=(Transform)type.GetField("root",Private).GetValue(npc);
        var jacket=npcRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Cloth_jacket");
        var before=new MaterialPropertyBlock();jacket.GetPropertyBlock(before,0);
        wet.Invoke(npc,new object[]{90f});
        var after=new MaterialPropertyBlock();jacket.GetPropertyBlock(after,0);
        Assert.AreEqual(before.isEmpty,after.isEmpty);Assert.AreEqual(before.GetColor("_BaseColor"),after.GetColor("_BaseColor"));
        Assert.AreEqual(0,type.GetProperty("PlayerFabricSlots").GetValue(npc));
        type.GetMethod("Release").Invoke(npc,null);
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
