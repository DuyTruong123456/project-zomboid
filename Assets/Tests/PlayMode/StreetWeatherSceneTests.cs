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
public sealed class StreetWeatherSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualStreetModelsShareReversibleCalendarFinishes()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var klass=typeof(GameBootstrapper);var art=klass.GetField("art",Private).GetValue(controller);
        var apply=art.GetType().GetMethod("StreetWeather");
        var terrain=(Transform)klass.GetField("terrainRoot",Private).GetValue(controller);
        var mats=terrain.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m!=null).Distinct().ToArray();
        // The 9m real street modules share a bounded palette, rather than
        // exactly one material. Verify the renderers actually use the palette
        // planned for each original road coordinate and share each palette slot.
        var streets=(System.Collections.Generic.List<Transform>)klass.GetField("streets",Private).GetValue(controller);
        var roadAsphalt=new System.Collections.Generic.Dictionary<int,Material>();
        var roadPavement=new System.Collections.Generic.Dictionary<int,Material>();
        var roadStripes=new System.Collections.Generic.HashSet<Material>();
        void CheckModule(int index,bool vertical,int lane,int tile)
        {
            var t=streets[index];int variant=RegionalRoadAppearance.At(vertical,lane,tile).Variant;
            Assert.AreEqual(vertical?lane:tile*9,t.position.x,.01f);
            Assert.AreEqual(vertical?tile*9:lane,t.position.z,.01f);
            var slots=t.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Where(m=>m).Distinct().ToArray();
            var asphalt=slots.Single(m=>m.name=="worn_asphalt");var pavement=slots.Single(m=>m.name=="concrete_pavement_02");
            void Shared(System.Collections.Generic.Dictionary<int,Material> map,Material material)
            {
                if(map.TryGetValue(variant,out var previous))Assert.AreSame(previous,material,"shared material within palette "+variant);
                else map.Add(variant,material);
            }
            Shared(roadAsphalt,asphalt);Shared(roadPavement,pavement);
            foreach(var stripe in slots.Where(m=>m.name=="Stripe"))roadStripes.Add(stripe);
        }
        // Inspect original mesh slots after actual clipping, including UVs
        // and each triangle's entire longitudinal span, not just its centroid.
        var checkedMeshes=new System.Collections.Generic.HashSet<Mesh>();
        void CheckArm(int index,bool vertical,int tile)
        {
            if(!RegionalRoadIntersection.Modified(vertical,tile))return;
            var root=streets[index];var keep=RegionalRoadIntersection.Keep(vertical,tile);
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh=filter.sharedMesh;
                Assert.IsTrue(mesh.isReadable);Assert.IsTrue(mesh.name.StartsWith("Street original geometry"));
                if(!checkedMeshes.Add(mesh))continue;
                Assert.Greater(mesh.vertexCount,0);Assert.AreEqual(mesh.vertexCount,mesh.normals.Length);
                Assert.AreEqual(mesh.vertexCount,mesh.uv.Length);Assert.AreEqual(mesh.vertexCount,mesh.tangents.Length);
                var along=mesh.vertices.Select(v=>root.InverseTransformPoint(filter.transform.TransformPoint(v)).z).ToArray();
                for(int slot=0;slot<mesh.subMeshCount;slot++)
                {
                    var indices=mesh.GetTriangles(slot);
                    for(int i=0;i<indices.Length;i+=3)
                    {
                        float a=along[indices[i]],b=along[indices[i+1]],c=along[indices[i+2]];
                        float min=Mathf.Min(a,Mathf.Min(b,c)),max=Mathf.Max(a,Mathf.Max(b,c));
                        if(!keep.Any(k=>min>=k.min-.001f&&max<=k.max+.001f))
                            Assert.Fail("Visible source triangle crosses the actual perpendicular carriageway: "+root.position+" "+slot);
                    }
                }
                Assert.AreEqual(0,root.GetComponentsInChildren<Collider>(true).Length);
            }
        }
        var junctions=(System.Collections.Generic.List<Transform>)klass.GetField("junctions",Private).GetValue(controller);
        Assert.AreEqual(RegionalRoadIntersection.JunctionCount,junctions.Count);Assert.AreEqual(90,junctions.Count);
        var fill=junctions[0].GetComponent<MeshFilter>().sharedMesh;
        Assert.AreEqual(9,fill.vertexCount);Assert.AreEqual(24,fill.triangles.Length);
        Assert.AreEqual(5.022f,fill.bounds.size.x,.001f);Assert.AreEqual(5.022f,fill.bounds.size.z,.001f);
        foreach(var root in junctions)
        {
            Assert.Contains(Mathf.RoundToInt(root.position.x),County.RoadsX);Assert.Contains(Mathf.RoundToInt(root.position.z),County.RoadsZ);
            Assert.AreSame(fill,root.GetComponent<MeshFilter>().sharedMesh);
            Assert.AreEqual("worn_asphalt",root.GetComponent<MeshRenderer>().sharedMaterial.name);
            Assert.AreEqual(0,root.GetComponentsInChildren<Collider>(true).Length);
        }
        int index=0;
        for(int tile=-27;tile<=27;tile++)
        {
            foreach(int lane in County.RoadsX){CheckArm(index,true,tile);CheckModule(index++,true,lane,tile);}
            foreach(int lane in County.RoadsZ){CheckArm(index,false,tile);CheckModule(index++,false,lane,tile);}
        }
        Assert.AreEqual(index,streets.Count);Assert.AreEqual(1045,index);Assert.Greater(checkedMeshes.Count,0);Assert.LessOrEqual(checkedMeshes.Count,20);
        Assert.Greater(roadAsphalt.Count,1);Assert.LessOrEqual(roadAsphalt.Count,RegionalRoadAppearance.VariantCount+1);
        Assert.AreEqual(roadAsphalt.Count,roadAsphalt.Values.Distinct().Count());
        Assert.AreEqual(roadPavement.Count,roadPavement.Values.Distinct().Count());
        Assert.AreEqual(roadAsphalt.Count,roadPavement.Count);
        Assert.AreEqual(1,roadStripes.Count,"paint markings still shared across regional variants");

        var asphalt=mats.Where(m=>m.name=="worn_asphalt").ToArray();
        var pavement=mats.Where(m=>m.name=="concrete_pavement_02").ToArray();
        // Include any legacy base material outside the roads as well.
        CollectionAssert.IsSubsetOf(roadAsphalt.Values.ToArray(),asphalt);
        CollectionAssert.IsSubsetOf(roadPavement.Values.ToArray(),pavement);
        Assert.LessOrEqual(asphalt.Length,RegionalRoadAppearance.VariantCount+1);
        Assert.LessOrEqual(pavement.Length,RegionalRoadAppearance.VariantCount+1);
        var stripes=mats.Where(m=>m.name=="Stripe").ToDictionary(m=>m,m=>m.GetColor("_BaseColor"));
        Assert.IsNotEmpty(stripes);
        var asphaltMap=asphalt[0].mainTexture;var pavementMap=pavement[0].mainTexture;
        var asphaltNormal=asphalt[0].GetTexture("_BumpMap");var pavementNormal=pavement[0].GetTexture("_BumpMap");
        Assert.NotNull(asphaltMap);Assert.NotNull(pavementMap);Assert.NotNull(asphaltNormal);Assert.NotNull(pavementNormal);

        var g=new Expedition{day=1,minutes=0};Assert.AreEqual(StreetSurfaceCondition.Dry,StreetWeatherAppearance.Condition(g));
        apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});
        var dry=asphalt.Concat(pavement).ToDictionary(m=>m,m=>m.GetColor("_BaseColor"));
        void SameColor(Color expected,Color actual,string label)
        {
            Assert.AreEqual(expected.r,actual.r,.0001f,label+" R");Assert.AreEqual(expected.g,actual.g,.0001f,label+" G");
            Assert.AreEqual(expected.b,actual.b,.0001f,label+" B");Assert.AreEqual(expected.a,actual.a,.0001f,label+" A");
        }
        Color DryTint(int variant,bool isAsphalt)
        {int rgb=RegionalRoadAppearance.DryTint(variant,isAsphalt);return new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);}
        foreach(var pair in roadAsphalt)SameColor(DryTint(pair.Key,true),dry[pair.Value],"actual asphalt geographical tint "+pair.Key);
        foreach(var pair in roadPavement)SameColor(DryTint(pair.Key,false),dry[pair.Value],"actual pavement geographical tint "+pair.Key);
        void Verify(StreetSurfaceCondition condition,bool subdued)
        {
            foreach(var material in asphalt.Concat(pavement))
            {
                bool isAsphalt=material.name=="worn_asphalt";Color original=dry[material];
                float shade=StreetWeatherAppearance.Shade(condition,isAsphalt);
                var color=material.GetColor("_BaseColor");
                SameColor(new Color(original.r*shade,original.g*shade,original.b*shade,original.a),color,material.name+" "+condition);
                if(condition!=StreetSurfaceCondition.Dry)Assert.Less(color.r,original.r);
                Assert.AreEqual(StreetWeatherAppearance.Gloss(condition,isAsphalt,subdued),material.GetFloat("_Smoothness"),.001f);
                Assert.AreEqual(StreetWeatherAppearance.Bump(condition),material.GetFloat("_BumpScale"),.001f);
                Assert.AreSame(isAsphalt?asphaltMap:pavementMap,material.mainTexture);
                Assert.AreSame(isAsphalt?asphaltNormal:pavementNormal,material.GetTexture("_BumpMap"));
            }
            foreach(var pair in stripes)Assert.AreEqual(pair.Value,pair.Key.GetColor("_BaseColor"));
        }
        Verify(StreetSurfaceCondition.Dry,false);
        g.minutes=450;Assert.True(g.Raining);Assert.AreEqual(StreetSurfaceCondition.RainWet,StreetWeatherAppearance.Condition(g));
        apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});Verify(StreetSurfaceCondition.RainWet,false);
        foreach(var m in asphalt)Assert.AreEqual(.55f,m.GetFloat("_Smoothness"),.001f);
        foreach(var m in pavement)Assert.AreEqual(.38f,m.GetFloat("_Smoothness"),.001f);
        apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),true});Verify(StreetSurfaceCondition.RainWet,true);
        foreach(var m in asphalt)Assert.AreEqual(.43f,m.GetFloat("_Smoothness"),.001f);
        g.minutes=600;Assert.AreEqual(StreetSurfaceCondition.Damp,StreetWeatherAppearance.Condition(g));
        apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});Verify(StreetSurfaceCondition.Damp,false);
        foreach(var m in asphalt)Assert.AreEqual(.37f,m.GetFloat("_Smoothness"),.001f);
        g.minutes=650;Assert.AreEqual(StreetSurfaceCondition.Dry,StreetWeatherAppearance.Condition(g));
        apply.Invoke(art,new object[]{StreetWeatherAppearance.Condition(g),false});Verify(StreetSurfaceCondition.Dry,false);
        foreach(var pair in dry)Assert.AreEqual(pair.Value,pair.Key.GetColor("_BaseColor"));
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
