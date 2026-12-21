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
public sealed class OriginFaceSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator GenuineImportedFaceMorphsDeformActualAnimatedPlayerOnly()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var root=(Transform)type.GetField("root",Private).GetValue(player);
        Assert.AreEqual(3,type.GetProperty("OriginFaceMeshCount").GetValue(player));
        var body=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Body");
        var original=body.sharedMesh;var material=body.sharedMaterial;
        var faceParts=(Array)type.GetField("faceMeshes",Private).GetValue(player);
        var first=faceParts.GetValue(0);var originalImport=(Mesh)first.GetType().GetField("original").GetValue(first);
        Assert.AreNotSame(originalImport,original);
        // Actual importer may split additional seam vertices for blendshapes;
        // compare real baked neutral geometry, not an importer dedup count.
        type.GetMethod("SetHealthyBlinkWeight",Private).Invoke(player,new object[]{0f});
        var neutral=new Mesh();body.BakeMesh(neutral);
        var mapped=body.bones;var newRoot=body.rootBone;var newBounds=body.localBounds;
        body.sharedMesh=originalImport;
        body.bones=(Transform[])first.GetType().GetField("oldBones").GetValue(first);
        body.rootBone=(Transform)first.GetType().GetField("oldRoot").GetValue(first);
        body.localBounds=(Bounds)first.GetType().GetField("oldBounds").GetValue(first);
        var imported=new Mesh();body.BakeMesh(imported);
        body.sharedMesh=original;body.bones=mapped;body.rootBone=newRoot;body.localBounds=newBounds;
        Assert.Greater(neutral.vertexCount,0);Assert.Greater(imported.vertexCount,0);
        var neutralV=neutral.vertices;var importedV=imported.vertices;
        for(int k=0;k<neutralV.Length;k+=67)
        {
            float min=float.PositiveInfinity;
            foreach(var v in importedV)min=Mathf.Min(min,(neutralV[k]-v).sqrMagnitude);
            Assert.Less(min,.0005f*.0005f,"Morgan neutral pose exact source geometry, not changed appearance");
        }
        Object.Destroy(neutral);Object.Destroy(imported);
        var originalAnimation=root.GetComponentInChildren<Animation>();
        var set=type.GetMethod("ApplyOriginLook");
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            set.Invoke(player,new object[]{origin});
            var expected=OriginFaceGeometry.Profile(origin);var active=(OriginFaceProfile)type.GetProperty("ActiveFace").GetValue(player);
            Assert.AreEqual(expected.narrow,active.narrow);Assert.AreEqual(expected.broad,active.broad);Assert.AreEqual(expected.weathered,active.weathered);Assert.AreEqual(expected.adultSoft,active.adultSoft);
            Assert.AreSame(material,body.sharedMaterial);Assert.AreSame(originalAnimation,root.GetComponentInChildren<Animation>());
            if(expected.Original){Assert.AreSame(original,body.sharedMesh);continue;}
            Assert.AreNotSame(original,body.sharedMesh);Assert.GreaterOrEqual(body.sharedMesh.blendShapeCount,3);
            Assert.True(body.bones.All(b=>b&&b.IsChildOf(root)));
            var weights=new float[body.sharedMesh.blendShapeCount];var activeCount=0;
            for(int k=0;k<weights.Length;k++)
            {
                string name=body.sharedMesh.GetBlendShapeName(k);
                weights[k]=body.GetBlendShapeWeight(k);
                for(int p=0;p<OriginFaceGeometry.ShapeCount;p++)if(name==OriginFaceGeometry.Shape(p)||name.EndsWith("."+OriginFaceGeometry.Shape(p),StringComparison.Ordinal))
                {
                    Assert.AreEqual(expected.At(p)*100f,weights[k],.01f);activeCount++;
                }
            }
            Assert.AreEqual(OriginFaceGeometry.ShapeCount,activeCount);
            var deformed=new Mesh();var rest=new Mesh();body.BakeMesh(deformed);
            for(int k=0;k<weights.Length;k++)body.SetBlendShapeWeight(k,0);
            body.BakeMesh(rest);
            for(int k=0;k<weights.Length;k++)body.SetBlendShapeWeight(k,weights[k]);
            var a=deformed.vertices;var b=rest.vertices;Assert.AreEqual(a.Length,b.Length);
            float max=0;for(int i=0;i<a.Length;i++)max=Mathf.Max(max,(a[i]-b[i]).magnitude);
            Assert.That(max,Is.GreaterThan(.001f),"Genuine visible deformation "+origin);
            Object.Destroy(deformed);Object.Destroy(rest);
        }
        set.Invoke(player,new object[]{SurvivorOrigin.Morgan});Assert.AreSame(original,body.sharedMesh);
        var art=klass.GetField("art",Private).GetValue(controller);
        var npc=Activator.CreateInstance(type,new object[]{art,0,999,false,false,InfectedVariant.Classic});
        Assert.AreEqual(0,type.GetProperty("OriginFaceMeshCount").GetValue(npc));
        var npcRoot=(Transform)type.GetField("root",Private).GetValue(npc);
        Assert.AreSame(originalImport,npcRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Body").sharedMesh);
        type.GetMethod("Release").Invoke(npc,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
