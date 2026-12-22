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
public sealed class InfectedWearSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator SameWalkerHeadwearFitsActualHeadAndRemainsRenderOnly()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();var art=typeof(GameBootstrapper).GetField("art",Private).GetValue(controller);
        var type=typeof(GameBootstrapper).GetField("survivor",Private).GetValue(controller).GetType();
        foreach(CivilianHeadwear style in Enum.GetValues(typeof(CivilianHeadwear)))
        {
            int id=InfectedAppearance.HeadwearIdFor(1,"Walker",style);Assert.Greater(id,0);
            var actor=Activator.CreateInstance(type,new object[]{art,1,id,false,false,InfectedVariant.Classic});
            Assert.AreEqual("Walker",type.GetProperty("VisualModel").GetValue(actor));Assert.AreEqual(style,type.GetProperty("HeadwearStyle").GetValue(actor));
            var root=(Transform)type.GetField("root",Private).GetValue(actor);
            var headwear=root.GetComponentsInChildren<MeshFilter>(true).SingleOrDefault(m=>m.name.StartsWith("Civilian headwear / "));
            if(style==CivilianHeadwear.None)Assert.IsTrue(headwear==null);
            else
            {
                Assert.NotNull(headwear);Assert.AreEqual("head",headwear.transform.parent.name);Assert.IsNull(headwear.GetComponent<Collider>());
                var mesh=headwear.sharedMesh;var vertices=mesh.vertices;
                // Renderer.bounds is the transformed local AABB, not the actual geometry.
                var bounds=new Bounds(headwear.transform.TransformPoint(vertices[0]),Vector3.zero);
                foreach(var vertex in vertices)bounds.Encapsulate(headwear.transform.TransformPoint(vertex));
                Assert.That(mesh.vertexCount,Is.InRange(60,161));Assert.AreEqual(2,mesh.subMeshCount);
                Assert.That(bounds.size.x,Is.InRange(.16f,.40f),style.ToString());Assert.That(bounds.size.y,Is.InRange(.04f,.23f),style.ToString());Assert.That(bounds.size.z,Is.InRange(.17f,.48f),style.ToString());
                Assert.That(bounds.center.y-headwear.transform.parent.position.y,Is.InRange(.015f,.40f));
            }
            type.GetMethod("Release").Invoke(actor,null);yield return null;Assert.True(root==null);
        }
        LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator SameModelEyewearFollowsRealSkinnedEyesWithoutColliders()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();
        var art=typeof(GameBootstrapper).GetField("art",Private).GetValue(controller);
        var type=typeof(GameBootstrapper).GetField("survivor",Private).GetValue(controller).GetType();
        foreach(string model in new[]{"Walker","WalkerCivilianA","WalkerCivilianB","WalkerCivilianC","Runner","RunnerCivilianA","RunnerCivilianB"})
        foreach(CivilianEyewear style in Enum.GetValues(typeof(CivilianEyewear)))
        {
            int kind=model.StartsWith("Runner")?2:1;
            int id=InfectedAppearance.EyewearIdFor(kind,model,style);Assert.Greater(id,0);
            var actor=Activator.CreateInstance(type,new object[]{art,kind,id,false,false,InfectedVariant.Classic});
            Assert.AreEqual(model,type.GetProperty("VisualModel").GetValue(actor));Assert.AreEqual(style,type.GetProperty("EyewearStyle").GetValue(actor),model);
            var root=(Transform)type.GetField("root",Private).GetValue(actor);
            var frame=root.GetComponentsInChildren<MeshFilter>(true).SingleOrDefault(m=>m.name.StartsWith("Civilian eyewear / "));
            if(style==CivilianEyewear.None)Assert.IsTrue(frame==null);
            else
            {
                Assert.NotNull(frame);Assert.AreEqual("head",frame.transform.parent.name);Assert.IsNull(frame.GetComponent<Collider>());
                var mesh=frame.sharedMesh;
                Assert.That(mesh.vertexCount,Is.InRange(184,224));
                var points=mesh.vertices.Select(v=>frame.transform.TransformPoint(v)).ToArray();
                var r=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(v=>v.name=="Eyes");
                var baked=new Mesh();r.BakeMesh(baked);var eyes=baked.vertices.Select(v=>r.transform.TransformPoint(v)).ToArray();Object.Destroy(baked);
                float width=points.Max(v=>v.x)-points.Min(v=>v.x);
                Assert.That(width,Is.InRange(.06f,.27f),model);
                float eyeY=(eyes.Min(v=>v.y)+eyes.Max(v=>v.y))*.5f;
                Assert.That(Mathf.Abs((points.Min(v=>v.y)+points.Max(v=>v.y))*.5f-eyeY),Is.LessThan(.02f),model);
                Assert.Greater(points.Max(v=>v.z),eyes.Max(v=>v.z),model);
                var pre=frame.transform.localPosition;
                frame.transform.parent.Rotate(0,30,0,Space.Self);
                Assert.AreEqual(pre,frame.transform.localPosition);
            }
            type.GetMethod("Release").Invoke(actor,null);yield return null;Assert.True(root==null);
        }
        LogAssert.NoUnexpectedReceived();
    }
    [UnityTest] public IEnumerator ActualRigsHaveBoundedRenderOnlyTrimAndIndividualMaterialBlocks()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var art=typeof(GameBootstrapper).GetField("art",Private).GetValue(controller);
        var type=typeof(GameBootstrapper).GetField("survivor",Private).GetValue(controller).GetType();
        var actors=new[]
        {
            (1,false,false,InfectedVariant.Classic,1),
            (9000+Parcel.School*10,false,false,InfectedVariant.Classic,1),
            (9000+Parcel.Prison*10,false,false,InfectedVariant.Classic,2),
            (9000+Parcel.Mall*10,false,false,InfectedVariant.Classic,1),
            (Parcel.PoliceOfficer,true,false,InfectedVariant.Classic,3),
            (Parcel.BurnedFirefighter,false,true,InfectedVariant.Classic,1),
            (16550,false,false,InfectedVariant.Classic,1),
            (16001,false,false,InfectedVariant.Bramble,1),
            (16002,false,false,InfectedVariant.Wader,1),
            (16003,false,false,InfectedVariant.WardDrifter,1),
            (16004,false,false,InfectedVariant.Caller,1),
            (16005,false,false,InfectedVariant.Listener,1),
            (16006,false,false,InfectedVariant.Shade,1),
            (16007,false,false,InfectedVariant.MireCrawler,4)
        };
        foreach(var (id,armor,fire,variant,kind) in actors)
        {
            var actor=Activator.CreateInstance(type,new object[]{art,kind,id,armor,fire,variant});
            var root=(Transform)type.GetField("root",Private).GetValue(actor);
            var expected=InfectedAppearance.Attire(id,armor,fire,variant);
            Assert.AreEqual(expected,type.GetProperty("Attire").GetValue(actor));
            Assert.AreEqual(id,type.GetProperty("Identity").GetValue(actor));
            var trim=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Infected wear / ")).ToArray();
            Assert.AreEqual(InfectedAppearance.TrimCount(expected),trim.Length);
            foreach(var piece in trim)
            {
                Assert.AreEqual("spine_01",piece.parent.name);Assert.IsNull(piece.GetComponent<Collider>());
                Assert.NotNull(piece.GetComponent<MeshFilter>().sharedMesh);
                Assert.True(piece.GetComponent<MeshRenderer>().HasPropertyBlock());
            }
            int tinted=0;
            foreach(var renderer in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            for(int i=0;i<renderer.sharedMaterials.Length;i++)
            {
                var mat=renderer.sharedMaterials[i];int tint=InfectedAppearance.Tint(expected,id,mat.name);
                if(tint<0)continue;
                var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block,i);
                Assert.AreEqual((Color)new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,255),block.GetColor("_BaseColor"));
                tinted++;
            }
            Assert.Greater(tinted,0);
            type.GetMethod("Hide").Invoke(actor,null);Assert.False(root.gameObject.activeSelf);
            type.GetMethod("Reset").Invoke(actor,null);Assert.AreEqual(trim.Length,(int)type.GetProperty("InfectedTrimCount").GetValue(actor));
            type.GetMethod("Release").Invoke(actor,null);yield return null;Assert.True(root==null);
        }
        // Same-kind actual skinned models, visible material blocks and real
        // render-only geometry, not just distinct model integers.
        var signatures=new HashSet<string>();var shapes=new HashSet<string>();
        foreach(int id in InfectedIndividualChecks.GroupIds())
        {
            var actor=Activator.CreateInstance(type,new object[]{art,1,id,false,false,InfectedVariant.Classic});
            var root=(Transform)type.GetField("root",Private).GetValue(actor);
            var trim=root.GetComponentsInChildren<Transform>(true).Single(t=>t.name.StartsWith("Infected wear / "));
            shapes.Add(trim.name);
            var trimBlock=new MaterialPropertyBlock();trim.GetComponent<MeshRenderer>().GetPropertyBlock(trimBlock);
            int trimTint=InfectedAppearance.WearTint(id);
            Assert.AreEqual((Color)new Color32((byte)(trimTint>>16),(byte)(trimTint>>8),(byte)trimTint,255),trimBlock.GetColor("_BaseColor"));
            Assert.IsNull(trim.GetComponent<Collider>());
            string signature=trim.name+"/"+trimBlock.GetColor("_BaseColor");
            int activeSlots=0;
            foreach(var renderer in root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r=>r.gameObject.activeInHierarchy&&r.enabled))
            for(int i=0;i<renderer.sharedMaterials.Length;i++)
            {
                string material=renderer.sharedMaterials[i].name;
                int tint=InfectedAppearance.Tint(InfectedAttire.Civilian,id,material);
                if(tint<0)continue;
                var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block,i);
                Assert.AreEqual((Color)new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,255),block.GetColor("_BaseColor"));
                signature+="/"+material+":"+tint;activeSlots++;
            }
            Assert.Greater(activeSlots,2);
            signatures.Add(signature);
            type.GetMethod("Release").Invoke(actor,null);yield return null;
        }
        Assert.GreaterOrEqual(signatures.Count,12);
        Assert.GreaterOrEqual(shapes.Count,5);
        LogAssert.NoUnexpectedReceived();
    }
}
