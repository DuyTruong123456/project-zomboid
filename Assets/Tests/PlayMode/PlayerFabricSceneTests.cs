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
    [UnityTest] public IEnumerator ActualRegionalHitChangesWalkingGaitAndClearsAfterTreatment()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();var type=typeof(GameBootstrapper);
        var player=type.GetField("survivor",Private).GetValue(controller);var rig=player.GetType();
        var tick=rig.GetMethod("Tick");var weight=rig.GetProperty("PlayerLegLimpWeight");
        var low=WoundRegionChecks.Hit(true);WoundRegionChecks.Walk(low);
        type.GetMethod("Enter",Private).Invoke(controller,new object[]{low});
        void Sample()
        {
            tick.Invoke(player,new object[]{new Vector3(low.X,0,low.Z),.02f,false,false,0f,0f,false,false,Vector3.zero,0f,low,0f,ZoneHit.Torso,null,null,false});
        }
        Sample();
        for(int i=0;i<18;i++){low.Step(1,1,false,false,false,.02f);Sample();}
        Assert.Greater((float)weight.GetValue(player),.25f);
        float original=(float)weight.GetValue(player);
        var knees=(Transform[])rig.GetField("knees",Private).GetValue(player);Assert.NotNull(knees[0]);Assert.NotNull(knees[1]);
        low.bag.Add(Item.Kit);low.Consume(Item.Kit);
        low.Step(1,1,false,false,false,.02f);Sample();Assert.Zero((float)weight.GetValue(player));Assert.Greater(original,0);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator ActualLongDayFatigueAffectsOnlyIdlePose()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();var t=typeof(GameBootstrapper);
        var player=t.GetField("survivor",Private).GetValue(c);var weight=player.GetType().GetProperty("PlayerExhaustionWeight");
        var p=t.GetMethod("Present",Private);var g=FatiguePoseChecks.ActualTired();
        t.GetMethod("Enter",Private).Invoke(c,new object[]{g});
        for(int i=0;i<20;i++){p.Invoke(c,null);yield return null;}
        Assert.Greater((float)weight.GetValue(player),.2f);Assert.GreaterOrEqual(g.fatigue,80);
        for(int i=0;i<8;i++){g.Step(1,1,false,false,false,.05f);p.Invoke(c,null);yield return null;}
        Assert.AreEqual(0f,(float)weight.GetValue(player));
        player.GetType().GetMethod("Reset").Invoke(player,null);Assert.AreEqual(0f,(float)weight.GetValue(player));
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator ActualBootMaterialGetsMudWithoutChangingSharedTextureOrUpperGarment()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();var player=typeof(GameBootstrapper).GetField("survivor",Private).GetValue(controller);
        var t=player.GetType();var root=(Transform)t.GetField("root",Private).GetValue(player);
        var boots=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Cloth_boots");
        var jacket=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Cloth_jacket");
        t.GetMethod("UpdatePlayerFabric").Invoke(player,new object[]{0f,0});
        var dry=new MaterialPropertyBlock();var upper=new MaterialPropertyBlock();boots.GetPropertyBlock(dry,0);jacket.GetPropertyBlock(upper,0);
        var mat=boots.sharedMaterial;var sharedColor=mat.GetColor("_BaseColor");var texture=mat.GetTexture("_BaseMap");
        t.GetMethod("UpdatePlayerFabric").Invoke(player,new object[]{0f,6});
        var mud=new MaterialPropertyBlock();var upperAfter=new MaterialPropertyBlock();boots.GetPropertyBlock(mud,0);jacket.GetPropertyBlock(upperAfter,0);
        Assert.AreEqual(3,t.GetProperty("PlayerMudLook").GetValue(player));Assert.False(mud.isEmpty);
        var baseline=dry.isEmpty?sharedColor:dry.GetColor("_BaseColor");Assert.AreEqual(Color.Lerp(baseline,new Color(.45f,.30f,.17f,baseline.a),.48f),mud.GetColor("_BaseColor"));
        Assert.AreEqual(upper.isEmpty,upperAfter.isEmpty);Assert.AreEqual(upper.GetColor("_BaseColor"),upperAfter.GetColor("_BaseColor"));
        Assert.AreSame(mat,boots.sharedMaterial);Assert.AreSame(texture,mat.GetTexture("_BaseMap"));Assert.AreEqual(sharedColor,mat.GetColor("_BaseColor"));
        t.GetMethod("UpdatePlayerFabric").Invoke(player,new object[]{0f,0});boots.GetPropertyBlock(mud,0);Assert.AreEqual(dry.isEmpty,mud.isEmpty);Assert.AreEqual(dry.GetColor("_BaseColor"),mud.GetColor("_BaseColor"));
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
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
