using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class FittedWheelSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);

    [UnityTest] public IEnumerator OriginalAxlesUseSharedFittedProfilesAndRetireWithoutLosingCache()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var road=t.GetMethod("RoadScene",Flags);var economy=t.GetField("economy",Flags);
        var g=new Expedition{X=6.7f,Z=6};t.GetField("game",Flags).SetValue(c,g);
        economy.SetValue(c,false);road.Invoke(c,new object[]{.05f});
        var rigs=(IDictionary)F(c,"rigs");
        var sedan=g.fleet[0];var suv=g.fleet[1];var worn=g.fleet[2];
        Assert.True(rigs.Contains(sedan)&&rigs.Contains(suv)&&rigs.Contains(worn));
        Assert.IsNull(F(rigs[worn],"fittedWheel"),"burnt original model and missing wheel retained");
        Assert.AreEqual(0,((Transform[])F(rigs[worn],"wheel"))[1].childCount);
        Mesh[] full=new Mesh[2];
        foreach(var car in new[]{sedan,suv})
        {
            var rig=rigs[car];
            var mounts=(Transform[])F(rig,"wheel");
            var wheels=(MeshFilter[])F(rig,"fittedWheel");
            full[car.type]=wheels[0].sharedMesh;
            float r=VehicleBodyAppearance.WheelRadius(car.type);
            for(int i=0;i<4;i++)
            {
                var f=wheels[i];Assert.AreSame(mounts[i],f.transform.parent);
                Assert.AreEqual(1,mounts[i].GetComponentsInChildren<Renderer>(true).Length);
                Assert.Zero(mounts[i].GetComponentsInChildren<Collider>(true).Length);
                Assert.AreSame(full[car.type],f.sharedMesh);Assert.AreEqual(2,f.sharedMesh.subMeshCount);
                Assert.LessOrEqual(f.sharedMesh.vertexCount,FittedWheelAppearance.MaxVertices);
                Assert.AreEqual(r,mounts[i].localPosition.y,.001f);
                Assert.AreEqual((i%2==0?-1f:1f)*.839f,mounts[i].localPosition.x,.001f);
                float side=i%2==0?-1:1;Assert.Greater(side*(f.transform.localRotation*Vector3.right).x,.99f);
                foreach(var p in f.sharedMesh.vertices)
                {
                    Assert.That(p.x,Is.InRange(-.0596f,.164f),"fit within original rim/tire envelope");
                    Assert.LessOrEqual(Mathf.Sqrt(p.y*p.y+p.z*p.z),r+.0001f);
                }
                Assert.AreEqual(r,f.sharedMesh.bounds.extents.y,.001f);
                var mesh=f.sharedMesh;var vertices=mesh.vertices;var metal=mesh.GetTriangles(1);
                for(int j=0;j<metal.Length;j+=3)
                {
                    var a=vertices[metal[j]];
                    var n=Vector3.Cross(vertices[metal[j+1]]-a,vertices[metal[j+2]]-a);
                    Assert.Greater(n.sqrMagnitude,.0000000001f,"non-degenerate rim normal");
                }
            }
        }
        Assert.AreNotSame(full[0],full[1]);
        sedan.steering=.6f;sedan.spin=52;road.Invoke(c,new object[]{.05f});
        var front=((Transform[])F(rigs[sedan],"wheel"))[0];
        Assert.Less(Quaternion.Angle(front.localRotation,Quaternion.Euler(0,14.4f,0)*Quaternion.Euler(52,0,0)),.03f);
        economy.SetValue(c,true);road.Invoke(c,new object[]{.05f});
        var old=(MeshFilter[])F(rigs[sedan],"fittedWheel");var low=old[0].sharedMesh;
        Assert.Less(low.vertexCount,full[0].vertexCount*.65f);
        g.level=Parcel.WardFloor;road.Invoke(c,new object[]{.05f});yield return null;
        Assert.False(old[0]);Assert.False(rigs.Contains(sedan));Assert.True(low&&full[0]&&full[1]);
        g.level=0;economy.SetValue(c,false);road.Invoke(c,new object[]{.05f});
        Assert.AreSame(full[0],((MeshFilter[])F(rigs[sedan],"fittedWheel"))[0].sharedMesh);
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        Assert.False(low);Assert.False(full[0]);Assert.False(full[1]);LogAssert.NoUnexpectedReceived();
    }
}
