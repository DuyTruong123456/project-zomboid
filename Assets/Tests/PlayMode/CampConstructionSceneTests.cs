using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class CampConstructionSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualFacilityModelsHaveBoundedRenderOnlyWorkStages()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var model=klass.GetMethod("FacilityModel",Private);
        var quality=klass.GetField("economy",Private);bool old=(bool)quality.GetValue(controller);
        foreach(bool economy in new[]{false,true})
        {
            quality.SetValue(controller,economy);
            foreach(Facility kind in new[]{Facility.Fence,Facility.Workshop,Facility.Infirmary,Facility.Generator})
            {
                var site=new Installation{kind=kind};
                foreach(float fraction in new[]{1f,.5f,.1f,0})
                {
                    site.work=site.Plan.time*fraction;site.hp=fraction==0?0:100;
                    var look=CampConstructionAppearance.Look(site);
                    var root=(Transform)model.Invoke(controller,new object[]{site,false,new Settlement()});
                    Assert.True(root.name.EndsWith(look.ToString()));
                    var pieces=root.GetComponentsInChildren<MeshRenderer>(true);
                    Assert.That(pieces.Length,Is.InRange(3,CampConstructionAppearance.Cap(economy)));
                    Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);
                    foreach(var p in pieces)Assert.True(p.name.StartsWith("Committed structure / "));
                    Object.Destroy(root.gameObject);yield return null;Assert.True(root==null);
                }
            }
        }
        var fence=new Installation{kind=Facility.Fence,hp=20};
        var battered=(Transform)model.Invoke(controller,new object[]{fence,false,new Settlement()});
        var worn=battered.GetComponentsInChildren<Transform>().First(t=>t.name=="Palisade / battered wood and metal");
        Assert.True(worn.GetComponentsInChildren<Renderer>().All(r=>r.HasPropertyBlock()));
        fence.hp=100;var repaired=(Transform)model.Invoke(controller,new object[]{fence,false,new Settlement()});
        Assert.False(repaired.GetComponentsInChildren<Transform>().Any(t=>t.name.StartsWith("Palisade / ")));
        Object.Destroy(battered.gameObject);Object.Destroy(repaired.gameObject);quality.SetValue(controller,old);
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
