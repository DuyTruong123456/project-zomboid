using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class OriginAdultFaceSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static bool Match(string actual,string shape)=>actual==shape||actual.EndsWith("."+shape,StringComparison.Ordinal);
    [UnityTest] public IEnumerator HealthyEyesUseTrueCorneaAndRegisteredAdultHeadAcrossSkinBrowsEyes()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(c);
        var type=player.GetType();var root=(Transform)type.GetField("root",Private).GetValue(player);
        var renderers=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var eyes=renderers.Single(r=>r.name=="Eyes");var skin=renderers.Single(r=>r.name=="Body");
        var brow=renderers.Single(r=>r.name=="Eyebrows");var materials=eyes.sharedMaterials;
        int corneaIndex=Array.FindIndex(materials,m=>m.name=="Cornea"),irisIndex=Array.FindIndex(materials,m=>m.name=="Iris"),eyeIndex=Array.FindIndex(materials,m=>m.name=="Eye");
        Assert.GreaterOrEqual(corneaIndex,0);Assert.GreaterOrEqual(irisIndex,0);Assert.GreaterOrEqual(eyeIndex,0);
        var cornea=materials[corneaIndex];
        Assert.AreEqual(.08f,cornea.GetColor("_BaseColor").a,.001f);
        Assert.AreSame(Texture2D.whiteTexture,cornea.GetTexture("_BaseMap"));
        Assert.AreEqual((int)RenderQueue.Transparent,cornea.renderQueue);
        Assert.AreEqual(0,cornea.GetFloat("_ZWrite"));Assert.True(cornea.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT"));
        Assert.False(cornea.GetShaderPassEnabled("ShadowCaster"));
        Assert.NotNull(materials[irisIndex].GetTexture("_BaseMap"));
        Assert.AreSame(materials[eyeIndex].GetTexture("_BaseMap"),materials[irisIndex].GetTexture("_BaseMap"));
        var apply=type.GetMethod("ApplyOriginLook");
        foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist})
        {
            apply.Invoke(player,new object[]{origin});
            var expected=OriginFaceGeometry.Profile(origin);
            Assert.Greater(expected.adultSoft,.8f);
            foreach(var r in new[]{skin,brow,eyes})
            {
                var originalAnimation=root.GetComponentInChildren<Animation>();Assert.NotNull(originalAnimation);
                int fit=-1;
                for(int k=0;k<r.sharedMesh.blendShapeCount;k++)if(Match(r.sharedMesh.GetBlendShapeName(k),OriginFaceGeometry.Shape(3)))fit=k;
                Assert.GreaterOrEqual(fit,0,r.name);Assert.AreEqual(expected.adultSoft*100,r.GetBlendShapeWeight(fit),.01f);
                Assert.True(r.bones.All(x=>x&&x.IsChildOf(root)),r.name);
                var fitted=new Mesh();var previous=new Mesh();r.BakeMesh(fitted);
                r.SetBlendShapeWeight(fit,0);r.BakeMesh(previous);
                r.SetBlendShapeWeight(fit,expected.adultSoft*100);
                var a=fitted.vertices;var b=previous.vertices;Assert.AreEqual(a.Length,b.Length);
                float delta=0;for(int k=0;k<a.Length;k++)delta=Mathf.Max(delta,(a[k]-b[k]).magnitude);
                Assert.That(delta,Is.InRange(r==skin?.007f:.0004f,.035f),"Actual synchronized local adult geometry "+r.name);
                Object.Destroy(fitted);Object.Destroy(previous);
            }
            Assert.AreSame(cornea,eyes.sharedMaterials[corneaIndex]);
            var iris=new MaterialPropertyBlock();eyes.GetPropertyBlock(iris,irisIndex);
            Assert.True(eyes.HasPropertyBlock());
            Assert.AreNotEqual(materials[irisIndex].GetColor("_BaseColor"),iris.GetColor("_BaseColor"));
            int skinIndex=Array.FindIndex(skin.sharedMaterials,m=>m.name=="Skin");
            var faceBlock=new MaterialPropertyBlock();skin.GetPropertyBlock(faceBlock,skinIndex);
            Assert.AreEqual(.60f,faceBlock.GetFloat("_BumpScale"),.001f);
            Assert.AreEqual(1,type.GetProperty("VisibleHairCount").GetValue(player));
        }
        apply.Invoke(player,new object[]{SurvivorOrigin.Morgan});
        Assert.AreSame(cornea,eyes.sharedMaterials[corneaIndex]);
        var art=klass.GetField("art",Private).GetValue(c);
        var infected=Activator.CreateInstance(type,new object[]{art,1,999,false,false,InfectedVariant.Classic});
        var entity=(Transform)type.GetField("root",Private).GetValue(infected);
        foreach(var r in entity.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        foreach(var m in r.sharedMaterials)
            if(m.name=="Cornea"){Assert.AreNotSame(cornea,m);Assert.Less(m.renderQueue,(int)RenderQueue.Transparent);}
        type.GetMethod("Release").Invoke(infected,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
