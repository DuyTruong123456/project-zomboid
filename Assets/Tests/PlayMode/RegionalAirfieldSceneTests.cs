using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class RegionalAirfieldSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator AllSevenActualMountsFollowOriginalAirportFittings()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var fields=typeof(GameBootstrapper);var g=new Expedition{scares=false,silence=999,minutes=740};
        g.enemies.Clear();
        var terminal=g.ByKey(Parcel.AirportTerminal);var cargo=g.ByKey(Parcel.AirportCargo);
        var desk=terminal.items.Find(AirportAppearance.Checkin);Assert.NotNull(desk);
        void Stand(Parcel h,float x,float z)
        {
            g.level=h.Level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
            g.Refresh(true);g.Travel(0);g.revision++;g.Plant();
        }
        Stand(terminal,desk.X,desk.Z+1.25f);fields.GetMethod("Enter",Private).Invoke(c,new object[]{g});
        var chunks=(IDictionary)fields.GetField("chunks",Private).GetValue(c);
        int found=0;
        foreach(var h in new[]{terminal,cargo})
        {
            if(h==cargo)Stand(h,h.x,h.z-h.d+1.7f);
            fields.GetMethod("Present",Private).Invoke(c,null);yield return null;yield return null;
            var chunk=chunks[h.id];Assert.NotNull(chunk,"actual airport chunk");
            var details=(Transform)chunk.GetType().GetField("details").GetValue(chunk);Assert.NotNull(details);
            foreach(var sign in AirportAppearance.Signs(h))
            {
                var direct=details.Cast<Transform>().Where(t=>t.name=="Airport mounted / "+sign.title).ToArray();
                Assert.AreEqual(1,direct.Length,"actual direct child "+sign.title);
                var mount=direct[0];found++;
                Assert.That(mount.position.x,Is.EqualTo(h.x+sign.x).Within(.03f),sign.title);
                Assert.That(mount.position.z,Is.EqualTo(h.z+sign.z).Within(.03f),sign.title);
                Assert.That(Quaternion.Angle(mount.rotation,Quaternion.Euler(0,sign.yaw,0)),Is.LessThan(.03f));
                Assert.AreEqual(4,mount.childCount,"backplate, two supported mounts, and title");
                Assert.AreEqual(0,mount.GetComponentsInChildren<Collider>(true).Length);
                Assert.AreEqual(sign.title,mount.GetComponentsInChildren<TextMesh>(true).Single().text);
            }
        }
        Assert.AreEqual(7,found);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
