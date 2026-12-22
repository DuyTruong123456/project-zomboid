using System.Collections;
using System.Linq;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

public sealed class ResidentialDrainageSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    static object Field(object target,string name)=>target.GetType().GetField(name,Private).GetValue(target);
    static Bounds BoundsOf(Renderer[] renderers)
    {
        Assert.IsNotEmpty(renderers);Bounds bounds=renderers[0].bounds;
        for(int i=1;i<renderers.Length;i++)bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }
    [UnityTest] public IEnumerator ActualRoofAndWallDrainageGeometryAndLifecycle()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        var g=controller.Current;var type=typeof(GameBootstrapper);
        var load=type.GetMethod("LoadChunk",Private);var release=type.GetMethod("ReleaseChunk",Private);
        var surfaceBounds=type.GetMethod("DrainWallSurfaceBounds",BindingFlags.Static|BindingFlags.NonPublic);
        Assert.NotNull(surfaceBounds);
        Bounds ActualWallSurface(object c,int wallIndex)
        {
            object[] args={c,wallIndex,new Bounds()};
            Assert.True((bool)surfaceBounds.Invoke(null,args),"actual imported wall surface present after dressing");
            return (Bounds)args[2];
        }
        var house=g.ByKey(130);Assert.True(ResidentialDrainAppearance.TryLayout(house,out var plan));
        var economy=type.GetField("economy",Private);bool old=(bool)economy.GetValue(controller);
        economy.SetValue(controller,false);
        var chunk=load.Invoke(controller,new object[]{house,true});
        var roof=(Transform)Field(chunk,"roof");
        var rig=Field(chunk,"roofDrain");Assert.NotNull(rig,"actual imported eave supports drainage");
        var root=(Transform)Field(rig,"root");var mesh=(Mesh)Field(rig,"mesh");var renderer=root.GetComponent<MeshRenderer>();
        Assert.AreSame(roof,root.parent);Assert.AreSame(mesh,root.GetComponent<MeshFilter>().sharedMesh);
        Assert.AreEqual(2,mesh.subMeshCount);Assert.LessOrEqual(mesh.vertexCount,312);Assert.Greater(mesh.vertexCount,120);
        Assert.Zero(root.GetComponentsInChildren<Collider>(true).Length);
        var roofRenderers=roof.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r!=renderer).Cast<Renderer>().ToArray();
        Bounds actualRoof=BoundsOf(roofRenderers);
        var walls=(IList)Field(chunk,"walls");
        Bounds actualWall=ActualWallSurface(chunk,plan.Wall);
        Assert.True(ResidentialDrainAppearance.Clear(house,plan.Wall,plan.X));
        Bounds detail=renderer.bounds;
        Assert.GreaterOrEqual(detail.min.x,actualRoof.min.x-.01f);Assert.LessOrEqual(detail.max.x,actualRoof.max.x+.01f);
        Assert.GreaterOrEqual(detail.min.z,actualRoof.min.z-.25f);Assert.LessOrEqual(detail.max.z,actualWall.min.z+.04f);
        Assert.LessOrEqual(detail.max.y,actualRoof.min.y+.14f);Assert.GreaterOrEqual(detail.min.y,house.Elevation+.17f);
        Assert.AreSame(roofRenderers.SelectMany(r=>r.sharedMaterials).First(m=>m.name=="ResidenceRoofRib"),renderer.sharedMaterials[0]);
        Assert.NotNull(renderer.sharedMaterials[0].GetTexture("_BaseMap"));Assert.NotNull(renderer.sharedMaterials[0].GetTexture("_BumpMap"));
        int full=mesh.vertexCount;
        roof.gameObject.SetActive(false);Assert.False(root.gameObject.activeInHierarchy);roof.gameObject.SetActive(true);
        release.Invoke(controller,new[]{chunk});Assert.IsNull(Field(chunk,"roofDrain"));Assert.IsNull(root.parent);
        Assert.False(root.gameObject.activeSelf);Assert.False(roof.GetComponentsInChildren<MeshRenderer>(true).Any(r=>r==renderer),"delayed destruction cannot leak into pooled roof");
        yield return null;Assert.False(root);Assert.False(mesh);
        economy.SetValue(controller,true);chunk=load.Invoke(controller,new object[]{house,true});
        rig=Field(chunk,"roofDrain");Assert.NotNull(rig);var economical=(Mesh)Field(rig,"mesh");Assert.Less(economical.vertexCount,full);
        release.Invoke(controller,new[]{chunk});economy.SetValue(controller,old);
        var bell=g.ByKey(131);Assert.True(ResidentialDrainAppearance.TryLayout(bell,out var bellPlan));Assert.AreEqual(1,bellPlan.Coverage);Assert.False(bellPlan.MissingShoe);
        chunk=load.Invoke(controller,new object[]{bell,true});rig=Field(chunk,"roofDrain");Assert.NotNull(rig);
        root=(Transform)Field(rig,"root");renderer=root.GetComponent<MeshRenderer>();roof=(Transform)Field(chunk,"roof");
        actualRoof=BoundsOf(roof.GetComponentsInChildren<MeshRenderer>(true).Where(r=>r!=renderer).Cast<Renderer>().ToArray());
        walls=(IList)Field(chunk,"walls");actualWall=ActualWallSurface(chunk,bellPlan.Wall);
        Bounds decoratedWall=BoundsOf(((Transform)walls[bellPlan.Wall]).GetComponentsInChildren<MeshRenderer>(true).Cast<Renderer>().ToArray());
        Assert.GreaterOrEqual(actualWall.min.z,decoratedWall.min.z-.001f,"actual facade plane excludes only registered cosmetic patches");
        if(FacadeConditionPlanner.TryResidenceHardware(bell,out int addressWall,out float hardwareX,out _)&&addressWall==bellPlan.Wall)
            Assert.Greater(Mathf.Abs(hardwareX-bellPlan.X),.34f,"actual pipe and address hardware retain separate wall locations");
        detail=renderer.bounds;string geometry=" Bell detail min="+detail.min.ToString("F3")+" max="+detail.max.ToString("F3")+" roof min="+actualRoof.min.ToString("F3")+" max="+actualRoof.max.ToString("F3")+" wall min="+actualWall.min.ToString("F3");
        Assert.GreaterOrEqual(detail.min.x,actualRoof.min.x-.01f,geometry);Assert.LessOrEqual(detail.max.x,actualRoof.max.x+.01f,geometry);
        Assert.GreaterOrEqual(detail.min.z,actualRoof.min.z-.25f,geometry);Assert.LessOrEqual(detail.max.z,actualWall.min.z+.04f,geometry);
        Assert.LessOrEqual(detail.max.y,actualRoof.min.y+.14f,geometry);Assert.GreaterOrEqual(detail.min.y,bell.Elevation+.17f,geometry);
        release.Invoke(controller,new[]{chunk});
        chunk=load.Invoke(controller,new object[]{house,false});Assert.IsNull(Field(chunk,"roofDrain"));release.Invoke(controller,new[]{chunk});
        chunk=load.Invoke(controller,new object[]{g.ByKey(Reedwater.Cabin),true});Assert.IsNull(Field(chunk,"roofDrain"));release.Invoke(controller,new[]{chunk});
        // Actual existing streaming cutaway hides roof and drainage together.
        var chunks=(IDictionary)Field(controller,"chunks");
        g.scares=false;g.silence=999;g.enemies.Clear();
        void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
        Stand(house.x+house.w+2,house.z-house.d-3);
        for(int i=0;i<10;i++)yield return null;
        chunk=chunks[house.id];rig=Field(chunk,"roofDrain");Assert.NotNull(rig);root=(Transform)Field(rig,"root");Assert.True(root.gameObject.activeInHierarchy);
        Stand(house.x,house.z);for(int i=0;i<10;i++)yield return null;
        chunk=chunks[house.id];root=(Transform)Field(Field(chunk,"roofDrain"),"root");Assert.False(root.gameObject.activeInHierarchy);
        Stand(0,0);for(int i=0;i<10;i++)yield return null;
        Assert.IsNull(Field(chunk,"roofDrain"));Assert.False(root);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
