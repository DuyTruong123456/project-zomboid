using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class OriginStrapRouteSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualLongerRoutesFollowRoleShirtsAndEquippedCoats()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var type=typeof(GameBootstrapper);var player=type.GetField("survivor",Private).GetValue(controller);
        var actor=player.GetType();var fits=(Array)actor.GetField("fittedStraps",Private).GetValue(player);
        var set=actor.GetMethod("ApplyOriginLook");var tick=actor.GetMethod("Tick");
        foreach(var origin in new[]{SurvivorOrigin.ClinicAide,SurvivorOrigin.Projectionist})
        {
            var g=new Expedition{scares=false,silence=999};g.enemies.Clear();
            Assert.True(g.ChooseOrigin(origin));g.bag=new Pack{limit=90};g.bag.Add(Item.Coat);
            set.Invoke(player,new object[]{origin});
            void Draw(bool preview)
            {
                for(int n=0;n<4;n++)tick.Invoke(player,new object[]{new Vector3(0,.05f,0),.05f,false,false,0f,0f,false,false,Vector3.right,0f,g,0f,ZoneHit.Torso,null,null,preview});
            }
            void Check()
            {
                int first=origin==SurvivorOrigin.ClinicAide?0:1,last=first==0?1:3;
                for(int i=first;i<last;i++)
                {
                    var fit=fits.GetValue(i);Assert.NotNull(fit);var f=fit.GetType();
                    var part=(Transform)f.GetField("part").GetValue(fit);var mesh=(Mesh)f.GetField("mesh").GetValue(fit);
                    Assert.NotNull(mesh);Assert.AreEqual(130,mesh.vertexCount);Assert.AreEqual(2,mesh.subMeshCount);
                    Assert.True(part.gameObject.activeSelf);Assert.IsNull(part.GetComponent<Collider>());
                    int covered=(int)f.GetProperty("LastCoveredRow").GetValue(fit);
                    Assert.GreaterOrEqual(covered,first==0?9:8,"Authored collar reach should not regress to original mid-chest end "+part.name);
                    var v=mesh.vertices;
                    for(int row=1;row<13;row++)Assert.Greater(v[row*5+2].y,v[(row-1)*5+2].y);
                }
                Assert.True((bool)actor.GetMethod("OriginAccessoriesMatch").Invoke(player,new object[]{origin}));
            }
            Draw(true);Check();Assert.AreEqual(OriginUpperGarment.Shirt,actor.GetProperty("ActiveUpperGarment").GetValue(player));
            int slot=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Coat);g.Equip(slot);
            Draw(false);Check();Assert.AreEqual(OriginUpperGarment.Jacket,actor.GetProperty("ActiveUpperGarment").GetValue(player));
            g.Unequip(1);Draw(true);Check();Assert.AreEqual(OriginUpperGarment.Shirt,actor.GetProperty("ActiveUpperGarment").GetValue(player));
        }
        set.Invoke(player,new object[]{SurvivorOrigin.Morgan});
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
