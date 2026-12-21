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
public sealed class OriginPhysiqueSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static bool Match(string actual,string shape)=>actual==shape||actual.EndsWith("."+shape,StringComparison.Ordinal);
    [UnityTest] public IEnumerator ActualFittedBodyAndFiveGarmentsAnimateTogetherAndKeepFaceAndAttachments()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var root=(Transform)type.GetField("root",Private).GetValue(player);
        Assert.AreEqual(3,type.GetProperty("OriginFaceMeshCount").GetValue(player));
        Assert.AreEqual(6,type.GetProperty("OriginPhysiqueMeshCount").GetValue(player));
        var names=new[]{"Body","Cloth_jacket","Cloth_hoodie","Cloth_jeans","Cloth_boots","Cloth_shirt"};
        var renderers=names.Select(n=>root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name==n)).ToArray();
        var originals=renderers.Select(r=>r.sharedMesh).ToArray();var materials=renderers.Select(r=>r.sharedMaterial).ToArray();
        var set=type.GetMethod("ApplyOriginLook");var tick=type.GetMethod("Tick");
        var rest=(Vector3[][])type.GetField("originWearRest",Private).GetValue(player);
        var axes=(Vector3[][])type.GetField("originWearForward",Private).GetValue(player);
        var attachments=(Transform[][])type.GetField("originWear",Private).GetValue(player);
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.gear[0]=0;
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            set.Invoke(player,new object[]{origin});
            var profile=OriginPhysiqueAppearance.Profile(origin);
            var active=(OriginPhysiqueProfile)type.GetProperty("ActivePhysique").GetValue(player);
            Assert.AreEqual(profile.lean,active.lean);Assert.AreEqual(profile.stocky,active.stocky);Assert.AreEqual(profile.fittedAdult,active.fittedAdult);
            Assert.True((bool)type.GetMethod("OriginAccessoriesMatch").Invoke(player,new object[]{origin}));
            for(int k=0;k<attachments[(int)origin].Length;k++)
            {
                var part=attachments[(int)origin][k];var spec=OriginAppearance.Part(origin,k);
                float shift=spec.z>0?OriginPhysiqueAppearance.ForwardShift(profile,spec.anchor)+OriginOutfitAppearance.ForwardShift(OriginOutfitAppearance.Base(origin),spec.anchor):0;
                Assert.That(Vector3.Distance(part.localPosition,rest[(int)origin][k]+axes[(int)origin][k]*shift),Is.LessThan(.0001f));
            }
            for(int i=0;i<renderers.Length;i++)
            {
                var r=renderers[i];Assert.AreSame(materials[i],r.sharedMaterial);
                if(profile.Original){Assert.AreSame(originals[i],r.sharedMesh);continue;}
                Assert.AreNotSame(originals[i],r.sharedMesh);Assert.True(r.bones.All(b=>b&&b.IsChildOf(root)));
                int found=0;
                for(int k=0;k<r.sharedMesh.blendShapeCount;k++)
                for(int p=0;p<OriginPhysiqueAppearance.ShapeCount;p++)if(Match(r.sharedMesh.GetBlendShapeName(k),OriginPhysiqueAppearance.Shape(p)))
                {Assert.AreEqual(profile.At(p)*100,r.GetBlendShapeWeight(k),.01f);found++;}
                if(r.name=="Cloth_boots")Assert.That(found,Is.InRange(2,3));else Assert.AreEqual(OriginPhysiqueAppearance.ShapeCount,found);
                if(i==0)
                {
                    var face=OriginFaceGeometry.Profile(origin);int faceCount=0;
                    for(int k=0;k<r.sharedMesh.blendShapeCount;k++)for(int p=0;p<OriginFaceGeometry.ShapeCount;p++)if(Match(r.sharedMesh.GetBlendShapeName(k),OriginFaceGeometry.Shape(p)))
                    {Assert.AreEqual(face.At(p)*100,r.GetBlendShapeWeight(k),.01f);faceCount++;}
                    Assert.AreEqual(OriginFaceGeometry.ShapeCount,faceCount);
                }
            }
            if(profile.Original)continue;
            // Sample the actual player's existing walk and crouch/attack pose,
            // verify live attachment bones remain fixed locally and genuine
            // outer garment deforms with the matching Body in animation.
            for(int step=0;step<8;step++)
                tick.Invoke(player,new object[]{new Vector3(step*.13f,.05f,0),.05f,step>=4,false,0f,step>=4?.4f:0f,false,false,Vector3.right,0f,g,0f,ZoneHit.Torso,null,null,false});
            Assert.True((bool)type.GetMethod("OriginAccessoriesMatch").Invoke(player,new object[]{origin}));
            for(int k=0;k<attachments[(int)origin].Length;k++)
            {
                var part=attachments[(int)origin][k];var spec=OriginAppearance.Part(origin,k);
                float shift=spec.z>0?OriginPhysiqueAppearance.ForwardShift(profile,spec.anchor)+OriginOutfitAppearance.ForwardShift(OriginOutfitAppearance.Base(origin),spec.anchor):0;
                Assert.That(Vector3.Distance(part.localPosition,rest[(int)origin][k]+axes[(int)origin][k]*shift),Is.LessThan(.0001f));
                Assert.That(Vector3.Distance(root.position,part.position),Is.LessThan(2.2f));
            }
            var garment=renderers.First(r=>r.name==OriginOutfitAppearance.MeshName(OriginOutfitAppearance.Base(origin)));
            var baked=new Mesh();var neutral=new Mesh();garment.BakeMesh(baked);
            for(int k=0;k<garment.sharedMesh.blendShapeCount;k++)garment.SetBlendShapeWeight(k,0);
            garment.BakeMesh(neutral);
            for(int k=0;k<garment.sharedMesh.blendShapeCount;k++)for(int p=0;p<OriginPhysiqueAppearance.ShapeCount;p++)
                if(Match(garment.sharedMesh.GetBlendShapeName(k),OriginPhysiqueAppearance.Shape(p)))garment.SetBlendShapeWeight(k,profile.At(p)*100);
            if(profile.fittedAdult>0)
            {
                var fitted=new Mesh();var previous=new Mesh();garment.BakeMesh(fitted);
                int fit=-1;
                for(int k=0;k<garment.sharedMesh.blendShapeCount;k++)
                    if(Match(garment.sharedMesh.GetBlendShapeName(k),OriginPhysiqueAppearance.Shape(2)))fit=k;
                Assert.GreaterOrEqual(fit,0);
                garment.SetBlendShapeWeight(fit,0);garment.BakeMesh(previous);
                garment.SetBlendShapeWeight(fit,profile.fittedAdult*100);
                float delta=0;var fitVerts=fitted.vertices;var oldVerts=previous.vertices;
                for(int k=0;k<fitVerts.Length;k++)delta=Mathf.Max(delta,Vector3.Distance(fitVerts[k],oldVerts[k]));
                Assert.That(delta,Is.InRange(.005f,.05f),"Actual modest additional fitted adult silhouette");
                Object.Destroy(fitted);Object.Destroy(previous);
            }
            var a=baked.vertices;var b=neutral.vertices;Assert.AreEqual(a.Length,b.Length);
            float max=0;for(int i=0;i<a.Length;i++)max=Mathf.Max(max,(a[i]-b[i]).magnitude);
            Assert.Greater(max,.002f,"Actual posed garment silhouette changed "+origin);
            Object.Destroy(baked);Object.Destroy(neutral);
        }
        set.Invoke(player,new object[]{SurvivorOrigin.Morgan});for(int i=0;i<renderers.Length;i++)Assert.AreSame(originals[i],renderers[i].sharedMesh);
        var art=klass.GetField("art",Private).GetValue(controller);
        var npc=Activator.CreateInstance(type,new object[]{art,0,999,false,false,InfectedVariant.Classic});
        Assert.AreEqual(0,type.GetProperty("OriginPhysiqueMeshCount").GetValue(npc));type.GetMethod("Release").Invoke(npc,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
