using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class BlazeAftermathSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualDousedInteriorTraceRetainsMeshUntilStreamRetirement()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var g=new Expedition{scares=false,silence=999};g.enemies.Clear();
        klass.GetMethod("Enter",Private).Invoke(controller,new object[]{g});
        var draw=klass.GetMethod("DrawBlazeAftermath",Private);
        var traces=(System.Array)klass.GetField("blazeTraces",Private).GetValue(controller);
        var f=g.fires[1];g.X=f.x;g.Z=f.z;g.Refresh(true);g.Travel(0);Assert.AreEqual(f.building,g.inside.id);
        draw.Invoke(controller,null);var trace=traces.GetValue(1);Assert.NotNull(trace);
        var type=trace.GetType();var root=(Transform)type.GetField("root").GetValue(trace);
        var mesh=(Mesh)type.GetField("mesh").GetValue(trace);
        Assert.True(root.gameObject.activeSelf);Assert.IsNull(root.GetComponent<Collider>());Assert.NotNull(mesh);
        Assert.That(mesh.vertexCount,Is.InRange(24,576));Assert.AreEqual(3,mesh.subMeshCount);
        g.camp.jug=2;g.Douse();g.Douse();draw.Invoke(controller,null);
        Assert.True(f.charred);Assert.AreSame(trace,traces.GetValue(1));Assert.True(root.gameObject.activeSelf);
        g.X=g.Z=0;g.Refresh(true);g.Travel(0);draw.Invoke(controller,null);Assert.False(root.gameObject.activeSelf);
        g.X=60;g.Z=60;g.Refresh(true);g.Travel(0);draw.Invoke(controller,null);Assert.IsNull(traces.GetValue(1));
        yield return null;Assert.True(root==null);Assert.True(mesh==null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
