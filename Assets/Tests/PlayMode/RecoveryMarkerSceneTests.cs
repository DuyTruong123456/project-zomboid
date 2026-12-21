using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class RecoveryMarkerSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator StreamedClaimMarkerUsesWallAndNoCollisionAndReleases()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);
        var g=new Expedition{scares=true,silence=999,minutes=740,transmitted=true,pump=true};
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        g.enemies.Clear();g.camp.claimed=true;
        klass.GetMethod("Enter",Private).Invoke(controller,new object[]{g});
        var h=g.ByKey(Expedition.PumpGridSource);g.X=h.x;g.Z=h.z;g.Refresh(true);g.Travel(0);
        var chunk=klass.GetMethod("LoadChunk",Private).Invoke(controller,new object[]{h,true});
        var field=chunk.GetType().GetField("recoveryMarker");
        var rig=field.GetValue(chunk);Assert.NotNull(rig);
        var root=(Transform)rig.GetType().GetField("root").GetValue(rig);
        var state=rig.GetType().GetField("state");var update=klass.GetMethod("UpdateRecoveryMarker",Private);
        Assert.False(root.gameObject.activeSelf);
        Assert.That(root.childCount,Is.InRange(6,RecoveryMarkerAppearance.MaxPieces));
        Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);
        g.Establish();var source=g.Current;
        update.Invoke(controller,new object[]{chunk,true});Assert.True(root.gameObject.activeSelf);
        Assert.AreEqual(RecoveryMarkerState.Claimed,state.GetValue(rig));
        source.sites.Add(new Installation{kind=Facility.Generator,bay=0,placed=true,worldX=source.X+5,worldZ=source.Z+4});source.diesel=180;
        update.Invoke(controller,new object[]{chunk,true});Assert.AreEqual(RecoveryMarkerState.PoweredWaiting,state.GetValue(rig));
        var worker=g.camp.people[3];worker.joined=true;worker.homeId=h.id;worker.level=0;
        var sink=h.Find(Fixture.Sink);worker.x=sink.X+1.25f;worker.z=sink.Z;g.Assign(worker,Duty.Water);
        update.Invoke(controller,new object[]{chunk,true});Assert.AreEqual(RecoveryMarkerState.ServiceReady,state.GetValue(rig));
        var parent=root.parent;parent.gameObject.SetActive(false);Assert.False(root.gameObject.activeInHierarchy);parent.gameObject.SetActive(true);
        source.diesel=0;update.Invoke(controller,new object[]{chunk,true});Assert.AreEqual(RecoveryMarkerState.Claimed,state.GetValue(rig));
        klass.GetMethod("ReleaseChunk",Private).Invoke(controller,new object[]{chunk});Assert.IsNull(field.GetValue(chunk));
        yield return null;Assert.True(root==null);
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
