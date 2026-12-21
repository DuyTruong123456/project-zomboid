using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class OriginOutfitSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator RealRoleShirtAndEquippedCoatSwitchActualSkinnedGeometryAndAttachments()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var player=klass.GetField("survivor",Private).GetValue(controller);
        var type=player.GetType();var garments=(SkinnedMeshRenderer[])type.GetField("originGarments",Private).GetValue(player);
        var cohorts=(Transform[][])type.GetField("originWear",Private).GetValue(player);
        var axes=(Vector3[][])type.GetField("originWearForward",Private).GetValue(player);
        var set=type.GetMethod("ApplyOriginLook");var tick=type.GetMethod("Tick");
        foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist,SurvivorOrigin.ForestSurveyor,SurvivorOrigin.RailTechnician,SurvivorOrigin.Morgan})
        {
            var g=new Expedition{scares=false,silence=999};g.enemies.Clear();Assert.True(g.ChooseOrigin(origin));g.bag=new Pack{limit=90};g.bag.Add(Item.Coat);
            set.Invoke(player,new object[]{origin});
            var original=OriginOutfitAppearance.Base(origin);
            void Draw(bool preview=false,bool crouch=false)
            {
                tick.Invoke(player,new object[]{new Vector3(0,.05f,0),.05f,crouch,false,0f,0f,false,false,Vector3.right,0f,g,0f,ZoneHit.Torso,null,null,preview});
            }
            void Check(OriginUpperGarment expected)
            {
                Assert.AreEqual(expected,type.GetProperty("ActiveUpperGarment").GetValue(player));
                Assert.AreEqual(1,type.GetProperty("VisibleUpperGarments").GetValue(player));
                for(int i=0;i<garments.Length;i++)Assert.AreEqual(i==(int)expected,garments[i].gameObject.activeSelf);
                Assert.True((bool)type.GetMethod("OriginAccessoriesMatch").Invoke(player,new object[]{origin}));
            }
            Draw();Check(original);
            var first=(int)origin;var before=cohorts[first].Length>0?cohorts[first][0].localPosition:Vector3.zero;
            if(original==OriginUpperGarment.Shirt)
            {
                var shirt=garments[(int)original];Assert.AreEqual("Cloth_shirt",shirt.name);Assert.NotNull(shirt.sharedMesh);
                Assert.NotNull(shirt.sharedMaterial.GetTexture("_BaseMap"));
                type.GetMethod("UpdatePlayerWetLook").Invoke(player,new object[]{70f});
                Assert.AreEqual(FabricWetLook.Soaked,type.GetProperty("PlayerWetLook").GetValue(player));
                Assert.True(shirt.HasPropertyBlock());
            }
            int slot=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Coat);g.Equip(slot);
            Assert.AreEqual((int)Item.Coat+1,g.gear[1]);Draw();Check(OriginUpperGarment.Jacket);
            if(original==OriginUpperGarment.Shirt&&cohorts[first].Length>0)
            {
                var spec=OriginAppearance.Part(origin,0);
                float shift=OriginOutfitAppearance.ForwardShift(original,spec.anchor);
                Assert.That(Vector3.Distance(cohorts[first][0].localPosition,before-axes[first][0]*shift),Is.LessThan(.0001f));
                Assert.AreEqual(FabricWetLook.Soaked,type.GetProperty("PlayerWetLook").GetValue(player));
            }
            Draw(true);Check(original); // wardrobe ignores actual equipment only while previewing
            Draw(false,true);Check(OriginUpperGarment.Jacket);
            g.Unequip(1);Assert.AreEqual(0,g.gear[1]);Draw();Check(original);
            if(cohorts[first].Length>0)Assert.That(Vector3.Distance(before,cohorts[first][0].localPosition),Is.LessThan(.0001f));
        }
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
