using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public sealed class BasinFlowSceneTests
{
    [UnityTest] public IEnumerator ActualBasinTapVisualFollowsFiniteCisternAndRestoredPump()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var klass=typeof(GameBootstrapper);var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        klass.GetMethod("Enter",flags).Invoke(c,new object[]{g});
        var lot=g.parcels.Find(p=>p.Find(Fixture.Sink)!=null&&p.Find(Fixture.Sink).state.stock>0);
        var sink=lot.Find(Fixture.Sink);g.level=lot.Level;g.X=g.CameraX=sink.X;g.Z=g.CameraZ=sink.Z-.75f;g.Refresh(true);g.Travel(0);g.Plant();
        var prop=klass.GetMethod("MakeProp",flags).Invoke(c,new object[]{sink});
        var pt=prop.GetType();var draw=klass.GetMethod("Animate",flags);
        void Draw()=>draw.Invoke(c,new object[]{prop,.1f});
        var model=(Transform)pt.GetField("model").GetValue(prop);
        var bulb=(Light)pt.GetField("bulb").GetValue(prop);
        Draw();Assert.IsNull(pt.GetField("basinFlow").GetValue(prop));Assert.False(bulb.enabled);
        g.Act(sink,"Switch on");Draw();var rig=pt.GetField("basinFlow").GetValue(prop);Assert.NotNull(rig);
        var root=(Transform)rig.GetType().GetField("root").GetValue(rig);
        Assert.AreEqual(model,root.parent);Assert.True(root.gameObject.activeSelf);Assert.True(bulb.enabled);
        Assert.AreEqual(0,root.GetComponentsInChildren<Collider>(true).Length);
        Assert.AreEqual(0,root.GetComponentsInChildren<Light>(true).Length);
        var drops=(Transform[])rig.GetType().GetField("droplets").GetValue(rig);
        Assert.That(drops.Length,Is.InRange(2,3));
        Assert.That(root.GetComponentsInChildren<MeshRenderer>().Length,Is.InRange(3,4));
        foreach(var drop in drops)
            Assert.That(drop.localPosition.y,Is.InRange(.99f,1.22f));
        int stock=sink.state.stock;for(int i=0;i<stock;i++)g.Act(sink,"Fill");
        Draw();Assert.AreEqual(0,sink.state.stock);Assert.False(root.gameObject.activeSelf);Assert.False(bulb.enabled);
        g.pump=true;Draw();Assert.True(root.gameObject.activeSelf);Assert.True(bulb.enabled);
        g.Act(sink,"Switch off");Draw();Assert.False(root.gameObject.activeSelf);
        klass.GetMethod("ReleaseBasinFlow",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{prop});
        Assert.IsNull(pt.GetField("basinFlow").GetValue(prop));
        Object.Destroy(model.gameObject);Object.Destroy(bulb.gameObject);
        yield return null;Assert.False(root);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
