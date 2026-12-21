using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class GeneratorServiceSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static object Field(object target,string name)=>target.GetType().GetField(name).GetValue(target);
    [UnityTest] public IEnumerator ActualGeneratorFixtureAndCampServiceMeshesFollowPowerAndCleanup()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var game=new Expedition{scares=false,silence=999,minutes=740};game.enemies.Clear();
        klass.GetMethod("Enter",Private).Invoke(controller,new object[]{game});
        var home=game.parcels.Find(h=>h.Find(Fixture.Generator)!=null&&!h.Find(Fixture.Generator).state.broken);
        Assert.NotNull(home);var generator=home.Find(Fixture.Generator);
        var prop=klass.GetMethod("MakeProp",Private).Invoke(controller,new object[]{generator});
        var draw=klass.GetMethod("Animate",Private);
        void Draw(){draw.Invoke(controller,new object[]{prop,0f});}
        generator.state.on=false;generator.state.fuel=0;Draw();
        var rig=Field(prop,"generatorService");Assert.NotNull(rig);
        var root=(Transform)Field(rig,"root");var plume=(Renderer)Field(rig,"exhaust");var mesh=(Mesh)Field(rig,"mesh");
        var bulb=(Light)Field(prop,"bulb");var model=(Transform)Field(prop,"model");
        Assert.True(root.gameObject.activeSelf);Assert.False(plume.enabled);Assert.False(bulb.enabled);
        Assert.AreEqual(0,root.GetComponentsInChildren<Collider>(true).Length);Assert.AreEqual(0,root.GetComponentsInChildren<Light>(true).Length);
        Assert.LessOrEqual(mesh.vertexCount,16);
        generator.state.on=true;generator.state.fuel=3;Draw();
        Assert.True(plume.enabled);Assert.True(bulb.enabled);
        Assert.AreEqual(GeneratorServiceLook.Running,Field(rig,"state"));
        generator.state.fuel=1;Draw();Assert.AreEqual(GeneratorServiceLook.LowFuel,Field(rig,"state"));
        generator.state.fuel=0;Draw();Assert.False(plume.enabled);Assert.False(bulb.enabled);
        var release=klass.GetMethod("ReleaseGeneratorService",BindingFlags.Static|BindingFlags.NonPublic);
        release.Invoke(null,new object[]{rig});Assert.False(root.gameObject.activeSelf);Object.Destroy(model.gameObject);Object.Destroy(bulb.gameObject);
        yield return null;Assert.False(root);Assert.False(mesh);

        game.X=game.CameraX=0;game.Z=game.CameraZ=0;game.Refresh(true);game.Travel(0);game.enemies.Clear();
        game.camp.claimed=true;game.camp.nextRaid=99;
        var site=new Installation{kind=Facility.Generator,bay=0,work=4};game.camp.sites.Add(site);
        var community=klass.GetMethod("DrawCommunity",Private);
        var generators=(IList)klass.GetField("yardGeneratorDetails",Private).GetValue(controller);
        void DrawCamp()=>community.Invoke(controller,new object[]{0f});
        DrawCamp();Assert.IsNull(generators[0]);
        Assert.AreEqual("Construction complete",game.Construct(site,"Work"));DrawCamp();
        var built=generators[0];Assert.NotNull(built);
        var campRoot=(Transform)Field(built,"root");var campPlume=(Renderer)Field(built,"exhaust");var campMesh=(Mesh)Field(built,"mesh");
        Assert.False(campPlume.enabled);Assert.AreEqual(0,campRoot.GetComponentsInChildren<Collider>(true).Length);
        Assert.True(game.bag.Add(Item.Fuel));Assert.AreEqual("Generator fueled",game.WaterAction("Fuel"));DrawCamp();Assert.True(campPlume.enabled);
        game.camp.diesel=45;DrawCamp();Assert.AreEqual(GeneratorServiceLook.LowFuel,Field(built,"state"));
        game.camp.diesel=0;DrawCamp();Assert.False(campPlume.enabled);
        site.hp=0;DrawCamp();Assert.IsNull(generators[0]);yield return null;Assert.False(campRoot);Assert.False(campMesh);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
