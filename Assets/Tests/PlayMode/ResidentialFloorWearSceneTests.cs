using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public sealed class ResidentialFloorWearSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static object Field(object instance,string name)=>instance.GetType().GetField(name).GetValue(instance);
    [UnityTest] public IEnumerator ActualMovedChairExposesOldFloorWithoutNewObjectAndStreamsSafely()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);var g=controller.Current;
        var house=g.ByKey(2);var chair=house.Find(Fixture.Chair);Assert.AreEqual(212,chair.id);
        g.scares=false;g.silence=999;g.minutes=850;g.enemies.Clear();g.level=0;
        g.X=g.CameraX=chair.X+1;g.Z=g.CameraZ=chair.Z+.6f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
        for(int i=0;i<12;i++)yield return null;
        var chunks=(IDictionary)typeof(GameBootstrapper).GetField("chunks",Private).GetValue(controller);
        object FindRig()
        {
            var chunk=chunks[house.id];Assert.NotNull(chunk);
            foreach(var r in (IEnumerable)Field(chunk,"residentialFloor"))if((Fitting)Field(r,"fixture")==chair)return r;
            Assert.Fail("Authored chair trace streamed");return null;
        }
        var rig=FindRig();
        var rim=(Transform)Field(rig,"rim");var shadow=(Transform)Field(rig,"shadow");var pos=shadow.position;
        Assert.True(rim.gameObject.activeSelf);Assert.False(shadow.gameObject.activeSelf);
        foreach(var t in new[]{rim,shadow})
        {
            Assert.IsNull(t.GetComponent<Collider>());Assert.IsNotNull(t.GetComponent<MeshFilter>().sharedMesh);
            var m=t.GetComponent<MeshFilter>().sharedMesh;
            Assert.LessOrEqual(m.vertexCount,96);
            var bounds=ResidentialFloorWear.Original(chair);
            foreach(var v in m.vertices)
            {
                Assert.LessOrEqual(Mathf.Abs(v.x),bounds.w*.5f+ResidentialFloorWear.Rim+.001f);
                Assert.LessOrEqual(Mathf.Abs(v.z),bounds.d*.5f+ResidentialFloorWear.Rim+.001f);
            }
        }
        int fittingCount=house.items.Count,dropCount=g.drops.Count;
        g.Act(chair,"Move");Assert.True(ResidentialFloorWear.Exposed(chair));
        for(int i=0;i<12;i++)yield return null;
        Assert.True(shadow.gameObject.activeSelf);Assert.AreEqual(pos,shadow.position);
        Assert.AreEqual(fittingCount,house.items.Count);Assert.AreEqual(dropCount,g.drops.Count);
        g.X=g.CameraX=chair.X+1;g.Z=g.CameraZ=chair.Z;g.Refresh(true);g.Act(chair,"Dismantle");
        Assert.True(chair.state.removed);
        for(int i=0;i<12;i++)yield return null;
        Assert.True(shadow.gameObject.activeSelf);Assert.AreEqual(pos,shadow.position);
        g.X=g.CameraX=house.x;g.Z=g.CameraZ=house.z-house.d-1;g.Refresh(true);g.Travel(0);
        for(int i=0;i<8;i++)yield return null;
        Assert.False(shadow.gameObject.activeSelf);Assert.False(rim.gameObject.activeSelf);
        g.X=g.CameraX=house.x+80;g.Z=g.CameraZ=house.z+80;g.Refresh(true);g.Travel(0);
        for(int i=0;i<12;i++)yield return null;
        Assert.False(chunks.Contains(house.id));Assert.False(shadow);Assert.False(rim);
        g.X=g.CameraX=chair.x+1;g.Z=g.CameraZ=chair.z+.6f;g.Refresh(true);g.Travel(0);
        for(int i=0;i<12;i++)yield return null;
        var rebuilt=(Transform)Field(FindRig(),"shadow");
        Assert.True(rebuilt.gameObject.activeSelf);Assert.AreEqual(pos,rebuilt.position);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
