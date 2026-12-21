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

public sealed class OriginFabricDetailSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualSkinHairAndDetailedPlayerOnlyFabricRoundTrip()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();
        var type=typeof(GameBootstrapper);var player=type.GetField("survivor",Private).GetValue(controller);
        var k=player.GetType();var root=(Transform)k.GetField("root",Private).GetValue(player);
        var apply=k.GetMethod("ApplyOriginLook");var wet=k.GetMethod("UpdatePlayerWetLook");
        var outfit=k.GetMethod("UpdateOriginOutfit",Private);
        var upper=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var originalJacket=upper.First(r=>r.name=="Cloth_jacket").sharedMaterial;
        Material clinicShirt=null,fieldHoodie=null;
        foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist,SurvivorOrigin.ForestSurveyor})
        {
            apply.Invoke(player,new object[]{origin});wet.Invoke(player,new object[]{0f});
            var style=OriginOutfitAppearance.Base(origin);var name=OriginOutfitAppearance.MeshName(style);
            var garment=upper.First(r=>r.name==name);Assert.True(garment.gameObject.activeSelf);Assert.NotNull(garment.sharedMesh);
            var mat=garment.sharedMaterial;Assert.True(mat.IsKeywordEnabled("_NORMALMAP"));
            var normal=Resources.Load<Texture2D>("Art/Maps/"+OriginFabricDetailAppearance.NormalMap(name));Assert.NotNull(normal);
            var albedo=Resources.Load<Texture2D>("Art/Maps/"+(name=="Cloth_shirt"?"cloth_shirt":"cloth_hoodie"));Assert.NotNull(albedo);
            Assert.AreSame(normal,mat.GetTexture("_BumpMap"));Assert.AreSame(albedo,mat.GetTexture("_BaseMap"));
            Assert.AreEqual(512,normal.width);Assert.AreEqual(name=="Cloth_shirt"?416:496,normal.height);
            Assert.IsTrue(garment.sharedMesh.tangents.Length==garment.sharedMesh.vertexCount,"real imported tangent basis");
            if(name=="Cloth_shirt"){if(clinicShirt)Assert.AreSame(clinicShirt,mat);else clinicShirt=mat;}else fieldHoodie=mat;
            var dry=new MaterialPropertyBlock();garment.GetPropertyBlock(dry,0);Assert.AreEqual(.93f,dry.GetFloat("_BumpScale"),.001f);
            int tint=name=="Cloth_shirt"?OriginOutfitAppearance.ShirtTint(origin):SurvivorBackground.Accent(origin);
            Assert.AreEqual((Color)new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,255),dry.GetColor("_BaseColor"));
            var skin=upper.First(r=>r.name=="Body");int si=Array.FindIndex(skin.sharedMaterials,m=>m.name=="Skin");
            var block=new MaterialPropertyBlock();skin.GetPropertyBlock(block,si);Assert.AreEqual(OriginFabricDetailAppearance.SkinGloss(origin),block.GetFloat("_Smoothness"),.001f);Assert.AreEqual(OriginHeadAppearance.NormalStrength("Skin",origin),block.GetFloat("_BumpScale"),.001f);
            var hair=upper.First(r=>r.name==OriginHeadAppearance.MeshName(OriginHeadAppearance.Hair(origin))&&r.gameObject.activeSelf);
            hair.GetPropertyBlock(block,0);Assert.AreEqual(OriginFabricDetailAppearance.HairGloss(origin),block.GetFloat("_Smoothness"),.001f);
            var mesh=garment.sharedMesh;
            wet.Invoke(player,new object[]{80f});garment.GetPropertyBlock(block,0);
            Assert.AreSame(mat,garment.sharedMaterial);Assert.AreEqual(dry.GetFloat("_BumpScale"),block.GetFloat("_BumpScale"),.001f);
            Assert.Less(block.GetColor("_BaseColor").r,dry.GetColor("_BaseColor").r);
            wet.Invoke(player,new object[]{0f});garment.GetPropertyBlock(block,0);Assert.AreEqual(dry.GetColor("_BaseColor"),block.GetColor("_BaseColor"));Assert.AreSame(mesh,garment.sharedMesh);
            outfit.Invoke(player,new object[]{true,false});Assert.False(garment.gameObject.activeSelf);Assert.True(upper.First(r=>r.name=="Cloth_jacket").gameObject.activeSelf);
            outfit.Invoke(player,new object[]{false,false});Assert.True(garment.gameObject.activeSelf);Assert.AreSame(mat,garment.sharedMaterial);Assert.AreSame(mesh,garment.sharedMesh);
        }
        Assert.NotNull(clinicShirt);Assert.NotNull(fieldHoodie);Assert.AreNotSame(clinicShirt,fieldHoodie);
        apply.Invoke(player,new object[]{SurvivorOrigin.Morgan});var jacket=upper.First(r=>r.name=="Cloth_jacket");
        Assert.AreSame(originalJacket,jacket.sharedMaterial);Assert.True(jacket.gameObject.activeSelf);
        var library=type.GetField("art",Private).GetValue(controller);
        var npc=Activator.CreateInstance(k,new object[]{library,0,999,false,false,InfectedVariant.Classic});
        var other=(Transform)k.GetField("root",Private).GetValue(npc);
        foreach(var r in other.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        foreach(var mat in r.sharedMaterials)
        {
            if(mat.name=="Cloth_shirt"){Assert.AreNotSame(clinicShirt,mat);Assert.False(mat.IsKeywordEnabled("_NORMALMAP"));}
            if(mat.name=="Cloth_hoodie"){Assert.AreNotSame(fieldHoodie,mat);Assert.False(mat.IsKeywordEnabled("_NORMALMAP"));}
        }
        k.GetMethod("Release").Invoke(npc,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
