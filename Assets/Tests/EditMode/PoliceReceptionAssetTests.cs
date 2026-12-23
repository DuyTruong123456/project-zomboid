using Greywood;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public sealed class PoliceReceptionAssetTests
{
    [Test] public void BlackridgeArtUsesOnlyRealAuthoredRestAndIntakeFixtures()
    {
        var h=County.Generate().Find(p=>p.id==Parcel.Prison);
        Assert.NotNull(h);Assert.NotNull(h.above);
        Assert.AreEqual(2,h.above.items.FindAll(BlackridgeAppearance.RestBed).Count);
        Assert.AreEqual(1,h.items.FindAll(BlackridgeAppearance.InfirmaryBed).Count);
        Assert.AreEqual(1,h.items.FindAll(BlackridgeAppearance.IntakeDesk).Count);
        Assert.AreEqual(1,h.items.FindAll(BlackridgeAppearance.InfirmaryCabinet).Count);
        Assert.AreEqual(3,PublicLightingPlan.Layout(h).Count);Assert.AreEqual(3,PublicLightingPlan.Layout(h.above).Count);
        Assert.True(h.above.items.FindAll(f=>f.kind==Fixture.InnerDoor).TrueForAll(f=>f.state.locked));
    }
    [Test] public void PublicMountedLightingFollowsActualWalls(){Assert.Greater(PublicLightingChecks.Run(),20);}
    [Test] public void OriginalTerrazzoColourAndNormalImportMatch()
    {
        foreach(string suffix in new[]{"","_N"})
        {
            string name="civic_terrazzo"+suffix;var texture=Resources.Load<Texture2D>("Art/Maps/"+name);
            Assert.NotNull(texture);Assert.AreEqual(512,texture.width);Assert.AreEqual(512,texture.height);
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/_Project/Resources/Art/Maps/"+name+".png");
            Assert.AreEqual(suffix=="_N"?TextureImporterType.NormalMap:TextureImporterType.Default,importer.textureType);
            Assert.AreEqual(suffix=="",importer.sRGBTexture);
        }
    }
    [TestCase("OverturnedWreckUnderside",1.5957f,.2380f,3.7769f)]
    [TestCase("BlackridgeExteriorWall",8.0000f,2.7000f,0.2810f)]
    [TestCase("BlackridgeIntakeDesk",0.8760f,0.8240f,0.6400f)]
    [TestCase("BlackridgeInteriorWall",8.0000f,2.7000f,0.2540f)]
    [TestCase("BlackridgeRestBed",1.9990f,0.7015f,0.8140f)]
    [TestCase("DrawerBlackridgeIntake",0.7900f,0.2190f,0.4790f)]
    [TestCase("PublicSchoolStrip",0.9930f,0.1690f,0.2210f)]
    [TestCase("PublicShopPanel",0.7200f,0.3760f,0.2450f)]
    [TestCase("PublicTheatreSconce",0.3200f,0.4095f,0.2400f)]
    [TestCase("PublicUtilityLamp",0.6800f,0.1915f,0.2430f)]
    [TestCase("FortCotPadding",.77f,.034f,.82f)]
    [TestCase("FortPrefabWall",8.0000f,2.7000f,0.2995f)]
    [TestCase("FortPrefabRoof",8.0000f,0.2035f,8.0000f)]
    [TestCase("FortPublicDoor",1.8040f,2.1000f,0.2150f)]
    [TestCase("FortOrdinaryWindow",1.5220f,1.2400f,0.0900f)]
    [TestCase("FortWindowSill",1.5600f,0.9100f,0.2950f)]
    [TestCase("FortWindowHeader",1.5600f,0.5600f,0.2565f)]
    [TestCase("FortBarracksBunk",2.0160f,0.7900f,0.8320f)]
    [TestCase("FortAidCot",2.0400f,0.7475f,0.8400f)]
    [TestCase("FortWorkDesk",0.8760f,0.8220f,0.6400f)]
    [TestCase("DrawerFortDesk",0.7900f,0.2190f,0.4790f)]
    [TestCase("MallExteriorWall",8.0000f,2.7000f,0.3050f)]
    [TestCase("MallExteriorWindow",8.0000f,2.7000f,0.3050f)]
    [TestCase("MallInteriorWall",8.0000f,2.7000f,0.2460f)]
    [TestCase("MallCanopy",6.0000f,0.3800f,1.7520f)]
    [TestCase("MallParapet",8.0000f,0.3690f,0.3100f)]
    [TestCase("MallPublicDoor",1.8000f,2.1000f,0.1780f)]
    [TestCase("MallEscalatorTread",1.4350f,0.2295f,1.0000f)]
    [TestCase("MallDisplayPanel",3.4700f,2.0010f,0.3900f)]
    [TestCase("MallDemoMonitor",0.4900f,0.4865f,0.2200f)]
    [TestCase("MallDisplayBustOchre",0.5040f,1.2705f,0.2700f)]
    [TestCase("MallDisplayBustMoss",0.5040f,1.2705f,0.2700f)]
    [TestCase("MallElectronicsCounter",0.8760f,0.8760f,0.6420f)]
    [TestCase("DrawerMallElectronics",0.7900f,0.2220f,0.4785f)]
    [TestCase("MallOutfittersCabinet",0.8750f,1.8205f,0.6350f)]
    [TestCase("MallOutfittersDoor",0.8450f,1.8200f,0.1305f)]
    [TestCase("MallHousewaresCabinet",0.8760f,1.6800f,0.6350f)]
    [TestCase("MallHousewaresDoor",0.8400f,1.6775f,0.1210f)]
    [TestCase("MallReceivingCarton",0.8400f,0.4380f,0.6275f)]
    [TestCase("MallReceivingLid",0.8400f,0.0525f,0.6200f)]
    [TestCase("SchoolExteriorWall",8f,2.7f,.3115f)]
    [TestCase("SchoolExteriorWindow",8f,2.7f,.39f)]
    [TestCase("SchoolInteriorWall",8f,2.7f,.275f)]
    [TestCase("SchoolCanopy",5.8f,.3755f,1.648f)]
    [TestCase("SchoolParapet",8f,.354f,.31f)]
    [TestCase("SchoolPublicDoor",1.8f,2.099f,.167f)]
    [TestCase("SchoolClassroomDoor",1.8f,2.1f,.185f)]
    [TestCase("SchoolStairTread",1.435f,.23f,1f)]
    [TestCase("WarehousePackingTable",1.12f,.8f,.634f)]
    [TestCase("WarehouseReceivingRack",.88f,1.76f,.644f)]
    [TestCase("WarehouseStaffBench",2.034f,.915f,.7715f)]
    [TestCase("SchoolStudentDesk",.877f,.817f,.64f)]
    [TestCase("DrawerSchoolDesk",.735f,.155f,.4555f)]
    [TestCase("SchoolClassroomChair",.475f,.8625f,.5395f)]
    [TestCase("SchoolLibraryShelf",.876f,1.7645f,.6365f)]
    [TestCase("PoliceWritingTable",1.14f,0.81f,0.645f)]
    [TestCase("PolicePublicChair",0.482f,0.87f,0.5375f)]
    [TestCase("PoliceRestCot",1.95f,0.665f,0.8f)]
    [TestCase("PoliceReceptionDesk",1.59f,1.033f,.70f)]
    [TestCase("PoliceExteriorWall",8f,2.7f,.276f)]
    [TestCase("PoliceExteriorWindow",8f,2.7f,.337f)]
    [TestCase("PoliceInteriorWall",8f,2.7f,.265f)]
    [TestCase("PoliceCanopy",4.2f,.451f,1.265f)]
    [TestCase("PoliceParapet",8f,.373f,.310f)]
    [TestCase("PolicePublicDoor",1.8f,2.1f,.196f)]
    [TestCase("DrawerPoliceReception",.79f,.2255f,.4845f)]
    public void PublicLobbyFurnitureUsesRealOriginalImportedGeometry(string name,float w,float h,float d)
    {
        var path="Assets/_Project/Resources/Art/Models/"+name+".fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        Assert.False(importer.addCollider);Assert.False(importer.importAnimation);
        var go=Object.Instantiate(asset);
        try
        {
            var renderers=go.GetComponentsInChildren<MeshRenderer>(true);
            Assert.Greater(renderers.Length,0);var bounds=renderers[0].bounds;
            foreach(var r in renderers){bounds.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);Assert.True(m.name.StartsWith(name.StartsWith("OverturnedWreck")?"Wreck":name.Contains("Blackridge")?"Blackridge":name.StartsWith("Public")?"Public":name.Contains("School")?"School":name.Contains("Mall")||name.StartsWith("Warehouse")?"Mall":name.Contains("Fort")?"Fort":"Police"));}}
            Assert.That(bounds.size.x,Is.EqualTo(w).Within(.025f));Assert.That(bounds.size.y,Is.EqualTo(h).Within(.025f));Assert.That(bounds.size.z,Is.EqualTo(d).Within(.025f));
            Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }
        finally{Object.DestroyImmediate(go);}
    }
}
