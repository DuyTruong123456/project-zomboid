using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class ResidentialRoofSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object Field(object target,string name)=>target.GetType().GetField(name,Private).GetValue(target);
    [UnityTest] public IEnumerator ActualPitchedRoofTexturesPaletteWeatherAndPoolLifecycle()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var g=controller.Current;var k=typeof(GameBootstrapper);
        var art=Field(controller,"art");var weather=art.GetType().GetMethod("StreetWeather");
        var finish=art.GetType().GetMethod("ResidentialRoofFinish");
        var load=k.GetMethod("LoadChunk",Private);var release=k.GetMethod("ReleaseChunk",Private);
        var prefab=Resources.Load<GameObject>("Art/Models/Roof");Assert.NotNull(prefab);
        var sourceMeshes=prefab.GetComponentsInChildren<MeshFilter>(true).Select(f=>f.sharedMesh).ToArray();
        Assert.IsNotEmpty(sourceMeshes);
        var house=g.ByKey(130);int palette=ResidentialRoofAppearance.Key(house);Assert.GreaterOrEqual(palette,0);
        var another=g.parcels.First(h=>ResidentialRoofAppearance.Key(h)>=0&&ResidentialRoofAppearance.Key(h)!=palette);
        object chunk=load.Invoke(controller,new object[]{house,false});
        object otherChunk=load.Invoke(controller,new object[]{another,true});
        var roof=(Transform)Field(chunk,"roof");var otherRoof=(Transform)Field(otherChunk,"roof");
        Assert.NotNull(Field(chunk,"roofFinish"));Assert.NotNull(Field(otherChunk,"roofFinish"));
        var actual=roof.GetComponentsInChildren<MeshFilter>(true).Select(f=>f.sharedMesh).ToArray();
        CollectionAssert.AreEquivalent(sourceMeshes,actual,"original actual mesh remains untouched");
        Assert.Zero(roof.GetComponentsInChildren<Collider>(true).Length);
        var renderer=roof.GetComponentInChildren<MeshRenderer>(true);
        var panel=renderer.sharedMaterials.Single(m=>m.name=="ResidenceRoofPanel");
        var ribs=renderer.sharedMaterials.Single(m=>m.name=="ResidenceRoofRib");
        Assert.AreSame(panel,finish.Invoke(art,new object[]{palette,false}));
        Assert.AreSame(ribs,finish.Invoke(art,new object[]{palette,true}));
        var otherPanel=otherRoof.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r=>r.sharedMaterials).First(m=>m.name=="ResidenceRoofPanel");
        Assert.AreNotSame(panel,otherPanel);Assert.AreNotEqual(panel.GetColor("_BaseColor"),otherPanel.GetColor("_BaseColor"));
        var texture=Resources.Load<Texture2D>("Art/Maps/"+ResidentialRoofAppearance.Map(palette,false));
        var normal=Resources.Load<Texture2D>("Art/Maps/"+ResidentialRoofAppearance.Map(palette,false)+"_N");
        Assert.AreSame(texture,panel.GetTexture("_BaseMap"));Assert.AreSame(normal,panel.GetTexture("_BumpMap"));
        var stainOffset=panel.GetTextureOffset("_BaseMap");
        Assert.AreEqual(new Vector2(ResidentialRoofAppearance.OffsetU(palette,false),ResidentialRoofAppearance.OffsetV(palette,false)),stainOffset);
        Assert.AreEqual(stainOffset,panel.GetTextureOffset("_BumpMap"));
        weather.Invoke(art,new object[]{StreetSurfaceCondition.Dry,false});var dry=panel.GetColor("_BaseColor");
        weather.Invoke(art,new object[]{StreetSurfaceCondition.RainWet,false});
        Assert.AreEqual(dry.r*ResidentialRoofAppearance.Shade(StreetSurfaceCondition.RainWet),panel.GetColor("_BaseColor").r,.0001f);
        Assert.AreEqual(ResidentialRoofAppearance.Gloss(palette,false,StreetSurfaceCondition.RainWet,false),panel.GetFloat("_Smoothness"),.0001f);
        weather.Invoke(art,new object[]{StreetSurfaceCondition.RainWet,true});
        Assert.AreEqual(ResidentialRoofAppearance.Gloss(palette,false,StreetSurfaceCondition.RainWet,true),panel.GetFloat("_Smoothness"),.0001f);
        weather.Invoke(art,new object[]{StreetSurfaceCondition.Damp,false});
        Assert.AreEqual(dry.r*.92f,panel.GetColor("_BaseColor").r,.0001f);
        weather.Invoke(art,new object[]{StreetSurfaceCondition.Dry,false});Assert.AreEqual(dry,panel.GetColor("_BaseColor"));
        Assert.AreSame(texture,panel.GetTexture("_BaseMap"));Assert.AreSame(normal,panel.GetTexture("_BumpMap"));Assert.AreEqual(stainOffset,panel.GetTextureOffset("_BaseMap"));
        var original=((IEnumerable)Field(chunk,"roofFinish")).Cast<object>().First();
        var originalMaterials=(Material[])Field(original,"original");
        Assert.IsTrue(originalMaterials.Any(m=>m.name=="Trim"));var baseline=originalMaterials.First(m=>m.name=="Trim").GetColor("_BaseColor");
        // Actual roof model is fully restored before it's returned to shared pool.
        release.Invoke(controller,new[]{chunk});Assert.IsNull(Field(chunk,"roofFinish"));
        CollectionAssert.AreEqual(originalMaterials,renderer.sharedMaterials);Assert.AreEqual(baseline,originalMaterials.First(m=>m.name=="Trim").GetColor("_BaseColor"));
        Assert.False(roof.gameObject.activeSelf);
        release.Invoke(controller,new[]{otherChunk});
        // Rebuild in full detail; original same palette and actual geometry.
        chunk=load.Invoke(controller,new object[]{house,true});roof=(Transform)Field(chunk,"roof");
        Assert.AreSame(panel,roof.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r=>r.sharedMaterials).First(m=>m.name=="ResidenceRoofPanel"));
        var drainage=Field(chunk,"roofDrain");Assert.NotNull(drainage,"actual attached separately generated gutter");
        var drainageMesh=(Mesh)Field(drainage,"mesh");
        var rebuilt=roof.GetComponentsInChildren<MeshFilter>(true).Select(f=>f.sharedMesh).ToArray();
        Assert.AreEqual(1,rebuilt.Count(m=>m==drainageMesh),"one distinct bounded decorative gutter mesh");
        CollectionAssert.AreEquivalent(sourceMeshes,rebuilt.Where(m=>m!=drainageMesh).ToArray(),"all original imported roof meshes unchanged");
        release.Invoke(controller,new[]{chunk});Assert.IsNull(Field(chunk,"roofDrain"),"decorative mesh detached before pool return");
        CollectionAssert.AreEquivalent(sourceMeshes,roof.GetComponentsInChildren<MeshFilter>(true).Select(f=>f.sharedMesh).ToArray());
        var special=load.Invoke(controller,new object[]{g.ByKey(Reedwater.Cabin),false});
        Assert.IsNull(Field(special,"roofFinish"));release.Invoke(controller,new[]{special});
        // Exercise the real streamed cutaway in both exterior and interior.
        var chunks=(IDictionary)Field(controller,"chunks");
        g.scares=false;g.silence=999;g.enemies.Clear();
        void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
        Stand(house.x+house.w+2,house.z-house.d-3);
        for(int i=0;i<12;i++)yield return null;
        chunk=chunks[house.id];Assert.NotNull(chunk);roof=(Transform)Field(chunk,"roof");Assert.True(roof.gameObject.activeSelf);
        Stand(house.x,house.z);for(int i=0;i<12;i++)yield return null;
        chunk=chunks[house.id];roof=(Transform)Field(chunk,"roof");Assert.False(roof.gameObject.activeSelf);
        Stand(0,0);for(int i=0;i<12;i++)yield return null;
        Assert.IsNull(Field(chunk,"roofFinish"),"real streamed unload restores the pooled finish");
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
