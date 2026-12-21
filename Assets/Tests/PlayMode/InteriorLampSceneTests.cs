using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class InteriorLampSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualLampLightAndShadeFollowPowerAndRelease()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        klass.GetMethod("Enter",Private).Invoke(controller,new object[]{g});
        var h=g.ByKey(19);var lamp=h.Find(Fixture.Lamp);var panel=h.Find(Fixture.Panel);
        var prop=klass.GetMethod("MakeProp",Private).Invoke(controller,new object[]{lamp});var pt=prop.GetType();
        var field=pt.GetField("interiorLamp");var rig=field.GetValue(prop);Assert.NotNull(rig);
        var bulb=(Light)pt.GetField("bulb").GetValue(prop);var model=(Transform)pt.GetField("model").GetValue(prop);
        var shades=(System.Array)rig.GetType().GetField("shades").GetValue(rig);Assert.Greater(shades.Length,0);
        var item=shades.GetValue(0);var renderer=(Renderer)item.GetType().GetField("renderer").GetValue(item);
        int index=(int)item.GetType().GetField("index").GetValue(item);var mat=renderer.sharedMaterials[index];Color shared=mat.GetColor("_BaseColor");
        var update=klass.GetMethod("UpdateInteriorLamp",Private);
        void Draw(){update.Invoke(controller,new object[]{prop,Vector3.zero,Quaternion.identity});}
        panel.state.on=true;lamp.state.on=true;Draw();Assert.True(bulb.enabled);Assert.AreEqual(4,bulb.intensity,.001f);
        var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block,index);Assert.False(block.isEmpty);
        Assert.AreEqual(shared,mat.GetColor("_BaseColor"));
        lamp.state.condition=55;Draw();Assert.That(bulb.intensity,Is.InRange(2.72f,3.36f));
        lamp.state.condition=100;lamp.state.broken=true;Draw();Assert.False(bulb.enabled);
        lamp.state.broken=false;Draw();Assert.True(bulb.enabled);Assert.AreEqual(4,bulb.intensity,.001f);
        panel.state.on=false;var generator=h.Find(Fixture.Generator);if(generator!=null)generator.state.on=false;
        Draw();Assert.False(bulb.enabled);renderer.GetPropertyBlock(block,index);Assert.True(block.isEmpty);
        panel.state.on=true;Draw();klass.GetMethod("ReleaseInteriorLamp",Private).Invoke(controller,new object[]{prop});
        renderer.GetPropertyBlock(block,index);Assert.True(block.isEmpty);Assert.IsNull(field.GetValue(prop));
        Object.Destroy(model.gameObject);Object.Destroy(bulb.gameObject);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
