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
public sealed class OriginHeadSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualSkinnedHairFollowsPlayerBonesAndHelmetAndKeepsHealthyMaterials()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var root=(Transform)type.GetField("root",Private).GetValue(player);
        var hair=(SkinnedMeshRenderer[])type.GetField("originHair",Private).GetValue(player);
        Assert.AreEqual(4,hair.Length);
        foreach(var r in hair)
        {
            Assert.NotNull(r);Assert.NotNull(r.sharedMesh);
            Assert.True(r.bones.Length>0);Assert.True(r.bones.All(b=>b&&b.IsChildOf(root)));
            Assert.IsNull(r.GetComponent<Collider>());Assert.AreNotEqual("Greywood/Decay",r.sharedMaterial.shader.name);
        }
        Assert.AreNotSame(hair[0].sharedMesh,hair[1].sharedMesh);Assert.AreNotSame(hair[0].sharedMesh,hair[2].sharedMesh);
        Assert.AreNotSame(hair[1].sharedMesh,hair[2].sharedMesh);
        Assert.True(hair.Select(r=>r.sharedMesh).Distinct().Count()==4);
        var ids=hair.Select(r=>r.GetInstanceID()).ToArray();
        var set=type.GetMethod("ApplyOriginLook");var helmet=type.GetMethod("UpdateOriginHairHelmet",Private);
        float originalTop=0;
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            set.Invoke(player,new object[]{origin});helmet.Invoke(player,new object[]{false});
            var expected=OriginHeadAppearance.Hair(origin);Assert.AreEqual(expected,type.GetProperty("ActiveHair").GetValue(player));
            Assert.AreEqual(1,type.GetProperty("VisibleHairCount").GetValue(player));
            Color shared=hair[(int)expected].sharedMaterial.GetColor("_BaseColor");
            var block=new MaterialPropertyBlock();hair[(int)expected].GetPropertyBlock(block,0);
            int tint=OriginHeadAppearance.HairTint(origin);
            if(tint<0)Assert.True(block.isEmpty);
            else Assert.AreEqual((Color)new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,255),block.GetColor("_BaseColor"));
            var baked=new Mesh();hair[(int)expected].BakeMesh(baked);
            Assert.Greater(baked.vertexCount,0);Assert.Greater(baked.bounds.size.sqrMagnitude,0);
            Assert.False(float.IsNaN(baked.bounds.center.x));
            // A successful rebind can still position hair below the scalp.
            // Compare actual skinned world-space vertex height in the same pose.
            float top=baked.vertices.Max(v=>hair[(int)expected].transform.TransformPoint(v).y);
            if(origin==SurvivorOrigin.Morgan)originalTop=top;
            else Assert.That(top,Is.InRange(originalTop-.055f,originalTop+.12f),
                "Hairstyle must remain over the scalp, not on the collar: "+origin);
            Object.Destroy(baked);
            helmet.Invoke(player,new object[]{true});Assert.AreEqual(0,type.GetProperty("VisibleHairCount").GetValue(player));
            helmet.Invoke(player,new object[]{false});Assert.AreEqual(1,type.GetProperty("VisibleHairCount").GetValue(player));
            Assert.AreEqual(shared,hair[(int)expected].sharedMaterial.GetColor("_BaseColor"));
            CollectionAssert.AreEqual(ids,hair.Select(r=>r.GetInstanceID()).ToArray());
        }
        var art=klass.GetField("art",Private).GetValue(controller);
        var npc=Activator.CreateInstance(type,new object[]{art,0,999,false,false,InfectedVariant.Classic});
        Assert.IsNull(type.GetField("originHair",Private).GetValue(npc));
        type.GetMethod("Release").Invoke(npc,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
