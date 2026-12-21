using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class WindshieldWiperSceneTests
{
    static readonly BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    static object F(object o,string n)=>o.GetType().GetField(n,Flags).GetValue(o);
    [UnityTest] public IEnumerator ActualSedanAndSuvBladesRemainInsideExistingGlassAndRetire()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);var t=typeof(GameBootstrapper);
        var build=t.GetMethod("Coachwork",Flags);var update=t.GetMethod("UpdateWipers",Flags);
        var g=VehicleRainChecks.Cabin(100);var car=g.Car;t.GetField("game",Flags).SetValue(c,g);
        var economy=t.GetField("economy",Flags);economy.SetValue(c,false);
        var prefs=F(c,"prefs");var quiet=prefs.GetType().GetField("quietCamera");quiet.SetValue(prefs,false);
        foreach(var vehicle in new[]{car,g.fleet[1]})
        {
            var rig=build.Invoke(c,new object[]{vehicle});var w=F(rig,"wipers");Assert.NotNull(w);
            var glass=(Transform)F(rig,"glass");var root=(Transform)F(w,"root");Assert.AreSame(glass,root.parent);
            var arms=(Transform[])F(w,"arms");Assert.AreEqual(2,arms.Length);
            var mesh=glass.GetComponent<MeshFilter>().sharedMesh;var v=mesh.vertices;
            var top=(v[20]+v[21])*.5f;var bottom=(v[28]+v[29])*.5f;float length=Vector3.Distance(top,bottom);
            for(float angle=WindshieldWiperAppearance.Park;angle<=WindshieldWiperAppearance.SweepEnd;angle+=2)
                foreach(var arm in arms)
                {
                    arm.localRotation=Quaternion.Euler(0,0,angle);
                    foreach(var f in arm.GetComponentsInChildren<MeshFilter>())
                        foreach(var point in f.sharedMesh.vertices)
                        {
                            var p=root.InverseTransformPoint(f.transform.TransformPoint(point));
                            Assert.That(p.y,Is.InRange(0,length));
                            float width=Mathf.Lerp(v[28].x,v[20].x,p.y/length);
                            Assert.Less(Mathf.Abs(p.x),width-.005f,"each visible box vertex stays within actual tapered glazing");
                            Assert.Greater(p.z+.016f,.003f,"arm remains outside sloped glazing");
                        }
                }
            Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);
            if(vehicle==car)
            {
                g.Ignition();Assert.True(g.Raining&&car.running);
                for(int i=0;i<8;i++)update.Invoke(c,new object[]{rig,car,.05f});
                Assert.Greater((float)F(w,"angle"),-30);
                quiet.SetValue(prefs,true);update.Invoke(c,new object[]{rig,car,.05f});Assert.AreEqual(WindshieldWiperAppearance.Park,F(w,"angle"));
                car.parts[7]=0;update.Invoke(c,new object[]{rig,car,.05f});Assert.False(root.gameObject.activeInHierarchy);
                // Use the actual streaming retirement path for this real rig.
                var rigs=(IDictionary)F(c,"rigs");rigs[car]=rig;
                g.level=Parcel.WardFloor;t.GetMethod("RoadScene",Flags).Invoke(c,new object[]{.05f});
                Assert.False(rigs.Contains(car));yield return null;Assert.False(root);
                g.level=0;
            }
            else
            {
                foreach(var allocated in (IList)F(rig,"meshes"))Object.Destroy((Mesh)allocated);
                Object.Destroy(((Transform)F(rig,"root")).gameObject);
            }
        }
        var wreck=build.Invoke(c,new object[]{g.fleet[2]});Assert.IsNull(F(wreck,"wipers"));
        foreach(var mesh in (IList)F(wreck,"meshes"))Object.Destroy((Mesh)mesh);
        Object.Destroy(((Transform)F(wreck,"root")).gameObject);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
