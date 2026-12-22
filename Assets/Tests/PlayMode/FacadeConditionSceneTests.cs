using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
public sealed class FacadeConditionSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static object Field(object target,string key)=>target.GetType().GetField(key).GetValue(target);
    [UnityTest] public IEnumerator ActualWindowBoardBreakAndRepairFollowRealStateAndStorefrontPower()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();var g=controller.Current;
        var house=g.ByKey(19);var window=house.Find(Fixture.Window);
        g.scares=false;g.silence=999;g.minutes=850;g.enemies.Clear();
        void Stand(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
        Stand(window.X,window.Z-1.02f); // inside reveals the real pane rather than intentional exterior camera occlusion
        for(int i=0;i<12;i++)yield return null;
        var chunks=(IDictionary)typeof(GameBootstrapper).GetField("chunks",Private).GetValue(controller);
        var chunk=chunks[house.id];Assert.NotNull(chunk);
        object prop=null;foreach(var p in (IEnumerable)Field(chunk,"props"))if((Fitting)Field(p,"o")==window){prop=p;break;}
        Assert.NotNull(prop);var rig=Field(prop,"passageCondition");Assert.NotNull(rig);
        Assert.IsNull(Field(rig,"remnant"));Assert.IsNull(Field(rig,"cracks"));
        Assert.False(((Transform)Field(prop,"board")).gameObject.activeSelf);
        // A controlled partially damaged pane fixture checks the same condition
        // fields actual infected siege updates (separate actual siege smoke exists).
        window.state.condition=55;yield return null;
        Assert.AreEqual(2,Field(rig,"panelTier"));
        var cracks=Field(rig,"cracks");
        if(cracks!=null){var t=(Transform)Field(cracks,"root");Assert.True(t.gameObject.activeSelf);Assert.IsNull(t.GetComponent<Collider>());}
        g.bag.Add(Item.Wood,2);g.Act(window,"Board");
        Assert.True(window.state.boarded);yield return null;
        Assert.True(((Transform)Field(prop,"board")).gameObject.activeSelf);Assert.AreEqual(0,Field(rig,"boardTier"));
        window.state.barricadeIntegrity=20;yield return null;
        Assert.AreEqual(3,Field(rig,"boardTier"));Assert.AreEqual(2,Field(rig,"panelTier"));
        var scuff=Field(rig,"boardScuff");
        if(scuff!=null){var t=(Transform)Field(scuff,"root");Assert.True(t.gameObject.activeSelf);Assert.IsNull(t.GetComponent<Collider>());}
        g.Act(window,"Unboard");yield return null;
        Assert.False(window.state.boarded);Assert.False(((Transform)Field(prop,"board")).gameObject.activeSelf);
        if(scuff!=null)Assert.False(((Transform)Field(scuff,"root")).gameObject.activeSelf);
        g.Act(window,"Break");yield return null;
        Assert.True(window.state.broken);Assert.False(window.Solid);
        Assert.False(((Transform)Field(prop,"model")).gameObject.activeSelf);
        var remnant=Field(rig,"remnant");Assert.NotNull(remnant);var root=(Transform)Field(remnant,"root");
        Assert.True(root.gameObject.activeSelf);Assert.IsNull(root.GetComponent<Collider>());
        Assert.NotNull(root.GetComponent<MeshFilter>().sharedMesh);
        if(cracks!=null)Assert.False(((Transform)Field(cracks,"root")).gameObject.activeSelf);
        g.bag.Add(Item.Parts,1);g.Act(window,"Repair");yield return null;
        Assert.False(window.state.broken);Assert.AreEqual(100,window.state.condition);
        Assert.False(root.gameObject.activeSelf);
        if(cracks!=null)Assert.False(((Transform)Field(cracks,"root")).gameObject.activeSelf);
        int oldDay=g.day;float oldMinute=g.minutes;g.day=CountySeasonChecks.FrostDay();g.minutes=325;
        if(window.state.open)g.Act(window,"Close");yield return null;
        var ice=Field(rig,"frost");Assert.NotNull(ice);var iceRoot=(Transform)Field(ice,"root");
        Assert.AreSame(Field(prop,"model"),iceRoot.parent);Assert.True(iceRoot.gameObject.activeSelf);Assert.IsNull(iceRoot.GetComponent<Collider>());
        Assert.That(iceRoot.GetComponent<MeshFilter>().sharedMesh.vertexCount,Is.InRange(200,500));
        g.minutes=740;yield return null;Assert.False(iceRoot.gameObject.activeSelf);
        g.day=oldDay;g.minutes=oldMinute;
        // Walk away, stream away the actual damaged-window chunk and its owned
        // meshes, then examine the powered old store trim.
        var shop=g.ByKey(33);var panel=shop.Find(Fixture.Panel);
        Stand(shop.x,shop.z-shop.d-1.15f);for(int i=0;i<12;i++)yield return null;
        Assert.IsNull(Field(prop,"passageCondition"));Assert.False(root);
        Assert.NotNull(panel);
        var storeChunk=chunks[shop.id];Assert.NotNull(storeChunk);
        var sign=Field(storeChunk,"facadeSign");Assert.NotNull(sign);
        var signRoot=(Transform)Field(sign,"root");Assert.AreEqual(Field(storeChunk,"storefrontLip"),signRoot.parent,"old lettering is mounted on the visible actual awning lip");Assert.IsNull(signRoot.GetComponent<Light>());Assert.IsNull(signRoot.GetComponent<Collider>());
        Assert.AreEqual(false,Field(sign,"lit"));
        g.minutes=1220;
        Stand(panel.X-.70f,panel.Z);
        if(!panel.state.on)g.Act(panel,"Switch on");
        Stand(shop.x,shop.z-shop.d-1.15f);for(int i=0;i<8;i++)yield return null;
        Assert.True(shop.Power);Assert.AreEqual(true,Field(sign,"lit"));
        Stand(panel.X-.70f,panel.Z);g.Act(panel,"Switch off");Stand(shop.x,shop.z-shop.d-1.15f);
        for(int i=0;i<8;i++)yield return null;
        Assert.False(shop.Power);Assert.AreEqual(false,Field(sign,"lit"));
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
