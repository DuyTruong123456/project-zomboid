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
public sealed class NeighborAppearanceSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator AllNamedNeighborsUseTheirOwnFittedAnimatedMeshesWithoutPlayerGear()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var art=klass.GetField("art",Private).GetValue(controller);
        var playerRoot=(Transform)type.GetField("root",Private).GetValue(player);
        var colors=new System.Collections.Generic.HashSet<int>();
        for(int id=1;id<=11;id++)
        {
            Assert.True(NeighborAppearance.TryGet(id,out var look));
            Assert.True(colors.Add(look.top));
            Assert.AreEqual(id==10?"Rowan":Resident.Names[id==11?9:id-1],look.name);
            var actor=Activator.CreateInstance(type,new object[]{art,0,id,false,false,InfectedVariant.Classic});
            var root=(Transform)type.GetField("root",Private).GetValue(actor);
            Assert.AreEqual(look.name,type.GetProperty("NeighborName").GetValue(actor));
            Assert.AreEqual(look.hair,type.GetProperty("ActiveHair").GetValue(actor));
            Assert.AreEqual(look.garment,type.GetProperty("NeighborGarment").GetValue(actor));
            Assert.AreEqual(1,type.GetProperty("VisibleHairCount").GetValue(actor));
            Assert.AreEqual(3,type.GetProperty("OriginFaceMeshCount").GetValue(actor));
            Assert.AreEqual(6,type.GetProperty("OriginPhysiqueMeshCount").GetValue(actor));
            Assert.True((bool)type.GetProperty("HealthyBlinkReady").GetValue(actor));
            var blink=type.GetMethod("SetHealthyBlinkWeight",Private);blink.Invoke(actor,new object[]{1f});
            Assert.AreEqual(1f,type.GetProperty("HealthyBlinkWeight").GetValue(actor));blink.Invoke(actor,new object[]{0f});
            Assert.AreEqual(0,type.GetProperty("OriginAccessoryCount").GetValue(actor));
            var eyes=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name=="Eyes");
            var cornea=eyes.sharedMaterials.Single(m=>m.name=="Cornea");
            Assert.AreEqual(.08f,cornea.GetColor("_BaseColor").a,.001f);
            Assert.AreEqual((int)UnityEngine.Rendering.RenderQueue.Transparent,cornea.renderQueue);
            Assert.AreSame(Texture2D.whiteTexture,cornea.GetTexture("_BaseMap"));

            Assert.IsNull(type.GetField("originWear",Private).GetValue(actor));
            var hair=(SkinnedMeshRenderer[])type.GetField("originHair",Private).GetValue(actor);
            Assert.AreEqual(look.hair==OriginHairStyle.Original?1:2,hair.Count(r=>r));
            Assert.True(hair[(int)look.hair].bones.All(b=>b&&b.IsChildOf(root)&&!b.IsChildOf(playerRoot)));
            var garment=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name==OriginOutfitAppearance.MeshName(look.garment));
            Assert.True(garment.gameObject.activeSelf);
            Assert.AreEqual(1,root.GetComponentsInChildren<SkinnedMeshRenderer>().Count(r=>r.name is "Cloth_jacket" or "Cloth_hoodie" or "Cloth_shirt"));
            Assert.True(garment.bones.All(b=>b&&b.IsChildOf(root)));
            var block=new MaterialPropertyBlock();garment.GetPropertyBlock(block,0);
            Assert.AreEqual((Color)new Color32((byte)(look.top>>16),(byte)(look.top>>8),(byte)look.top,255),block.GetColor("_BaseColor"));
            var baked=new Mesh();garment.BakeMesh(baked);Assert.Greater(baked.vertexCount,0);Assert.Greater(baked.bounds.size.sqrMagnitude,0);Object.Destroy(baked);
            var helmet=type.GetMethod("UpdateOriginHairHelmet",Private);helmet.Invoke(actor,new object[]{true});
            Assert.AreEqual(0,type.GetProperty("VisibleHairCount").GetValue(actor));helmet.Invoke(actor,new object[]{false});
            Assert.AreEqual(look.hair,type.GetProperty("ActiveHair").GetValue(actor));Assert.AreEqual(1,type.GetProperty("VisibleHairCount").GetValue(actor));
            type.GetMethod("Release").Invoke(actor,null);
        }
        Assert.False(NeighborAppearance.TryGet(0,out _));Assert.False(NeighborAppearance.TryGet(999,out _));
        yield return null;yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
