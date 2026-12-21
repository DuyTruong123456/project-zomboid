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

public sealed class MorganLiningSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualOriginalJacketUsesLocalizedFinishAndRestoresAcrossRoles()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var actor=t.GetField("survivor",Private).GetValue(c);var type=actor.GetType();
        var root=(Transform)type.GetField("root",Private).GetValue(actor);var r=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(x=>x.name=="Cloth_jacket");
        var apply=type.GetMethod("ApplyOriginLook");var wet=type.GetMethod("UpdatePlayerWetLook");
        var map=Resources.Load<Texture2D>(MorganMaterialAppearance.JacketLiningMap);Assert.NotNull(map);
        var shared=r.sharedMaterial;var original=shared.GetTexture("_BaseMap");var normal=shared.GetTexture("_BumpMap");Assert.NotNull(original);Assert.NotNull(normal);Assert.AreNotSame(map,original);
        Assert.AreEqual(original.width,map.width);Assert.AreEqual(original.height,map.height);
        apply.Invoke(actor,new object[]{SurvivorOrigin.Morgan});var mono=r.sharedMesh;
        var block=new MaterialPropertyBlock();r.GetPropertyBlock(block,0);
        Assert.AreSame(map,block.GetTexture("_BaseMap"));Color dry=block.GetColor("_BaseColor");
        Assert.AreEqual(1,type.GetProperty("VisibleUpperGarments").GetValue(actor));Assert.True(r.gameObject.activeSelf);
        wet.Invoke(actor,new object[]{80f});r.GetPropertyBlock(block,0);Assert.AreSame(map,block.GetTexture("_BaseMap"));Assert.Less(block.GetColor("_BaseColor").r,dry.r);
        wet.Invoke(actor,new object[]{0f});r.GetPropertyBlock(block,0);Assert.AreEqual(dry,block.GetColor("_BaseColor"));Assert.AreSame(map,block.GetTexture("_BaseMap"));
        apply.Invoke(actor,new object[]{SurvivorOrigin.RailTechnician});r.GetPropertyBlock(block,0);Assert.IsNull(block.GetTexture("_BaseMap"));Assert.AreEqual(1,type.GetProperty("VisibleUpperGarments").GetValue(actor));
        apply.Invoke(actor,new object[]{SurvivorOrigin.Morgan});r.GetPropertyBlock(block,0);Assert.AreSame(map,block.GetTexture("_BaseMap"));Assert.AreSame(mono,r.sharedMesh);
        Assert.AreSame(shared,r.sharedMaterial);Assert.AreSame(original,shared.GetTexture("_BaseMap"));Assert.AreSame(normal,shared.GetTexture("_BumpMap"));
        var art=t.GetField("art",Private).GetValue(c);
        var npc=Activator.CreateInstance(type,new object[]{art,0,999,false,false,InfectedVariant.Classic});
        var nr=(Transform)type.GetField("root",Private).GetValue(npc);var nj=nr.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(x=>x.name=="Cloth_jacket");
        nj.GetPropertyBlock(block,0);Assert.AreNotSame(map,block.GetTexture("_BaseMap"));Assert.AreNotSame(map,nj.sharedMaterial.GetTexture("_BaseMap"));type.GetMethod("Release").Invoke(npc,null);
        // The existing close-only studio re-aims the same actual fill light.
        var routine=(IEnumerator)t.GetMethod("Portrait",Private).Invoke(c,new object[]{false,-1});
        Assert.True(routine.MoveNext());var camera=(Camera)t.GetField("portraitCamera",Private).GetValue(c);camera.Render();Assert.False(routine.MoveNext());
        var lights=(Light[])t.GetField("portraitStudioLights",Private).GetValue(c);Assert.AreEqual(3,lights.Length);
        t.GetMethod("SetPortraitCloseFill",Private).Invoke(c,new object[]{true});float intensity=lights[1].intensity;
        t.GetMethod("SetMorganNeckFill",Private).Invoke(c,null);
        Assert.AreEqual(PortraitLightBalance.MorganFillY,lights[1].transform.localPosition.y);
        Assert.AreEqual(intensity,lights[1].intensity);Assert.False(lights[1].enabled);
        t.GetMethod("SetPortraitCloseFill",Private).Invoke(c,new object[]{true});Assert.AreEqual(PortraitLightBalance.CloseFillY,lights[1].transform.localPosition.y);
        t.GetMethod("SetPortraitCloseFill",Private).Invoke(c,new object[]{false});Assert.AreEqual(.36f,lights[1].transform.localPosition.y,.001f);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
