using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class InfectedFabricPatternSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualIdenticalModelsHaveThreeSourceMappedFabricDesigns()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var art=typeof(GameBootstrapper).GetField("art",Private).GetValue(c);
        var type=typeof(GameBootstrapper).GetField("survivor",Private).GetValue(c).GetType();
        foreach(var g in new[]{(1,"Walker","Cloth_shirt"),(2,"Runner","Cloth_hoodie"),(3,"Brute","Cloth_tshirt"),(4,"Crawler","Cloth_tshirt")})
        {
            Mesh mesh=null;Material shared=null;Texture original=null;
            foreach(InfectedFabricPattern pattern in Enum.GetValues(typeof(InfectedFabricPattern)))
            {
                int id=InfectedFabricAppearance.IdFor(g.Item1,g.Item2,g.Item3,pattern);
                var actor=Activator.CreateInstance(type,new object[]{art,g.Item1,id,false,false,InfectedVariant.Classic});
                Assert.AreEqual(g.Item2,type.GetProperty("VisualModel").GetValue(actor));
                Assert.True((bool)type.GetMethod("FabricMatches").Invoke(actor,new object[]{art,g.Item3,pattern}));
                var body=(Transform)type.GetField("body",Private).GetValue(actor);
                var cloth=body.GetComponentsInChildren<SkinnedMeshRenderer>().First(r=>r.sharedMaterials.Any(m=>m.name==g.Item3));
                int index=Array.FindIndex(cloth.sharedMaterials,m=>m.name==g.Item3);
                var current=cloth.sharedMaterials[index];var block=new MaterialPropertyBlock();cloth.GetPropertyBlock(block,index);
                if(!mesh){mesh=cloth.sharedMesh;shared=current;original=current.GetTexture("_BaseMap");}
                Assert.AreSame(mesh,cloth.sharedMesh);Assert.AreSame(shared,current);Assert.AreSame(original,current.GetTexture("_BaseMap"));
                Assert.AreEqual(1,type.GetProperty("InfectedTrimCount").GetValue(actor));
                var expected=pattern==InfectedFabricPattern.Plain?null:Resources.Load<Texture2D>("Art/Maps/"+InfectedFabricAppearance.Asset(g.Item3,pattern));
                if(pattern!=InfectedFabricPattern.Plain)Assert.NotNull(expected);
                Assert.AreSame(expected,block.GetTexture("_BaseMap"));
                var section=new GameObject("Finish copy test");var renderer=section.AddComponent<MeshRenderer>();renderer.sharedMaterials=cloth.sharedMaterials;
                type.GetMethod("CopySectionFinish",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{cloth,renderer});
                var copied=new MaterialPropertyBlock();renderer.GetPropertyBlock(copied,index);
                Assert.AreEqual(block.GetColor("_BaseColor"),copied.GetColor("_BaseColor"));Assert.AreSame(expected,copied.GetTexture("_BaseMap"));
                Object.Destroy(section);type.GetMethod("Release").Invoke(actor,null);
            }
        }
        yield return null;yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
