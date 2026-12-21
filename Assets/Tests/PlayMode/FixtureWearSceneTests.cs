using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public sealed class FixtureWearSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static object Field(object instance,string name)=>instance.GetType().GetField(name).GetValue(instance);
    [UnityTest] public IEnumerator RealKitchenSearchEmptyAndPoolCleanup()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();var g=controller.Current;
        var house=g.ByKey(19);var fridge=house.Find(Fixture.Fridge);
        g.scares=false;g.silence=999;g.minutes=850;g.enemies.Clear();
        g.X=g.CameraX=fridge.X+1.02f;g.Z=g.CameraZ=fridge.Z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
        for(int i=0;i<12;i++)yield return null;
        var chunkMap=(IDictionary)typeof(GameBootstrapper).GetField("chunks",Private).GetValue(controller);
        var chunk=chunkMap[house.id];Assert.NotNull(chunk);
        object prop=null;foreach(var p in (IEnumerable)Field(chunk,"props"))if((Fitting)Field(p,"o")==fridge){prop=p;break;}
        Assert.NotNull(prop);var wear=Field(prop,"wear");Assert.NotNull(wear);
        Assert.AreEqual(FixtureWearState.Weathered,Field(wear,"state"));
        var exterior=Field(wear,"exterior");var empty=Field(wear,"empty");
        Assert.NotNull(exterior,"Flat refrigerator door exposes actual wear marks.");
        Assert.NotNull(empty,"Flat refrigerator reverse panel supports known empty rub.");
        var emptyRoot=(Transform)Field(empty,"root");var exteriorRoot=(Transform)Field(exterior,"root");
        Assert.AreEqual(Field(prop,"moving"),emptyRoot.parent);
        Assert.False(emptyRoot.gameObject.activeSelf);
        Assert.IsNull(emptyRoot.GetComponent<Collider>());Assert.IsNull(exteriorRoot.GetComponent<Collider>());
        Assert.NotNull(exteriorRoot.GetComponent<MeshFilter>().sharedMesh);
        g.Act(fridge,"Open");for(int i=0;i<24;i++)yield return null;
        Assert.True(fridge.state.open);Assert.False(fridge.state.searched);
        Assert.AreEqual(FixtureWearState.Weathered,Field(wear,"state"));
        Assert.False(emptyRoot.gameObject.activeSelf);Assert.IsNull(Field(prop,"content"));
        g.Act(fridge,"Search");for(int i=0;i<100 && !fridge.state.searched;i++){g.Step(0,0,false,false,false,.05f);g.enemies.Clear();}
        for(int i=0;i<12;i++)yield return null;
        Assert.True(fridge.state.searched);Assert.AreEqual(FixtureWearState.SearchedOpen,Field(wear,"state"));
        Assert.NotNull(Field(prop,"content"));Assert.False(emptyRoot.gameObject.activeSelf);
        // Synthetic damaged food/loot fixture: the actual revealed item, not the
        // cabinet, adopts the changed condition color tier.
        fridge.state.condition=25;yield return null;
        Assert.AreEqual(3,Field(wear,"tier"));Assert.AreEqual(FixtureWearState.SearchedOpen,Field(wear,"state"));
        int stock=fridge.state.stock;
        for(int i=0;i<stock;i++)g.Act(fridge,"Take");
        for(int i=0;i<16;i++)yield return null;
        Assert.AreEqual(0,fridge.state.stock);Assert.AreEqual(FixtureWearState.EmptyOpen,Field(wear,"state"));
        Assert.IsNull(Field(prop,"content"));Assert.True(emptyRoot.gameObject.activeSelf);
        g.Act(fridge,"Close");for(int i=0;i<20;i++)yield return null;
        Assert.AreEqual(FixtureWearState.SearchedClosed,Field(wear,"state"));Assert.False(emptyRoot.gameObject.activeSelf);
        // Exercise exact cleanup used before Rent/Return. Only touched renderer
        // indexes are cleared: shared materials and other overrides are unchanged.
        var targets=(IEnumerable)Field(wear,"moving");int count=0;
        var clear=typeof(GameBootstrapper).GetMethod("ReleaseFixtureWear",BindingFlags.Static|BindingFlags.NonPublic);
        clear.Invoke(null,new[]{prop});
        foreach(var target in targets)
        {
            var renderer=(Renderer)Field(target,"renderer");int index=(int)Field(target,"index");
            var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block,index);
            Assert.True(block.isEmpty);count++;
        }
        Assert.Greater(count,0);Assert.IsNull(Field(prop,"wear"));
        Assert.False(emptyRoot.gameObject.activeSelf);Assert.False(exteriorRoot.gameObject.activeSelf);
        // Unity destroys owned marks/meshes on the following frame.
        yield return null;
        Assert.False(emptyRoot);Assert.False(exteriorRoot);
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
