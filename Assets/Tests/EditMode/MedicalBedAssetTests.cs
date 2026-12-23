using System.Collections.Generic;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
public sealed class MedicalBedAssetTests
{
    [Test]
    public void ClinicalVinylIsSeamlessMaterialWithoutDomesticTileTexture()
    {
        string root="Assets/_Project/Resources/Art/Maps/";
        var color=AssetDatabase.LoadAssetAtPath<Texture2D>(root+"medical_vinyl_sheet.png");
        var normal=AssetDatabase.LoadAssetAtPath<Texture2D>(root+"medical_vinyl_sheet_N.png");
        Assert.NotNull(color);Assert.NotNull(normal);Assert.AreEqual(512,color.width);Assert.AreEqual(512,normal.width);
        var ci=(TextureImporter)AssetImporter.GetAtPath(root+"medical_vinyl_sheet.png");
        var ni=(TextureImporter)AssetImporter.GetAtPath(root+"medical_vinyl_sheet_N.png");
        Assert.True(ci.sRGBTexture);Assert.False(ni.sRGBTexture);
        Assert.AreEqual(TextureImporterType.NormalMap,ni.textureType);
        Assert.True(ci.mipmapEnabled&&ni.mipmapEnabled);
    }
    [TestCase("MedicalStaffCot",1.974f,0.749f,0.808f)]
    [TestCase("MedicalOperatingTable",1.95f,.814f,.646f)]
    [TestCase("MedicalOperatingLight",1.12f,.57f,.68f)]
    [TestCase("MedicalReceptionDesk",.881f,.8405f,.64f)]
    [TestCase("DrawerMedicalReception",.79f,.2255f,.4835f)]
    [TestCase("MedicalWaitingChair",.50f,.87f,.524f)]
    [TestCase("MedicalWashBasin",.78f,1.136f,.5925f)]
    [TestCase("MedicalRoof",8f,.191f,8f)]
    [TestCase("MedicalParapet",8f,.417f,.310f)]
    [TestCase("MedicalCanopy",4.426f,.419f,1.593f)]
    [TestCase("MedicalRoofPlant",1.48f,.86f,.996f)]
    [TestCase("MedicalFluorescent",.92f,.126f,.178f)]
    [TestCase("MedicalDispensingRack",.878f,1.6875f,.6425f)]
    [TestCase("MedicalLabBench",.881f,1.288f,.64f)]
    [TestCase("MedicalBedsideCabinet",.88f,.821f,.642f)]
    [TestCase("MercyWardCabinet",.888f,1.541f,.6405f)]
    [TestCase("MercyWardCabinetDoor",.88f,1.54f,.136f)]
    [TestCase("MedicalCabinet",.88f,1.08f,.64f)]
    [TestCase("MedicalCabinetDoor",.88f,1.08f,.151f)]
    [TestCase("MedicalHeadwall",1.14f,.28f,.178f)]
    [TestCase("MedicalPatientMonitor",.49f,.356f,.2175f)]
    [TestCase("MedicalInteriorWall",8f,2.7f,.293f)]
    [TestCase("MedicalExteriorWall",8f,2.7f,.248f)]
    [TestCase("MedicalExteriorWindow",8f,2.7f,.330f)]
    [TestCase("MedicalDoor",1.8f,2.11f,.213f)]
    [TestCase("MedicalJamb",2.08f,2.24f,.230f)]
    public void ClinicalArchitectureImportsAtOriginalModuleScale(string name,float w,float h,float d)
    {
        var path="Assets/_Project/Resources/Art/Models/"+name+".fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        Assert.False(importer.importAnimation);Assert.False(importer.addCollider);
        var go=Object.Instantiate(asset);
        try
        {
            var render=go.GetComponentsInChildren<MeshRenderer>(true);Assert.Greater(render.Length,0);
            var bounds=render[0].bounds;foreach(var r in render){bounds.Encapsulate(r.bounds);foreach(var material in r.sharedMaterials){Assert.NotNull(material);Assert.True(material.name.StartsWith("Medical"));}}
            Assert.That(bounds.size.x,Is.EqualTo(w).Within(.025f));Assert.That(bounds.size.y,Is.EqualTo(h).Within(.025f));Assert.That(bounds.size.z,Is.EqualTo(d).Within(.025f));
            Assert.That(bounds.min.y,Is.EqualTo(0).Within(.025f));Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }finally{Object.DestroyImmediate(go);}
    }
    [Test]
    public void MercyWalkInCanopyHasRealScaleOriginalDoorClearanceAndDarkDiffuser()
    {
        string path="Assets/_Project/Resources/Art/Models/MercyEntryCanopy.fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        Assert.False(importer.importAnimation);Assert.False(importer.addCollider);
        var go=Object.Instantiate(asset);
        try
        {
            var render=go.GetComponentsInChildren<MeshRenderer>(true);Assert.Greater(render.Length,0);
            var bounds=render[0].bounds;var names=new HashSet<string>();int triangles=0;
            foreach(var r in render){bounds.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);names.Add(m.name);}}
            foreach(var f in go.GetComponentsInChildren<MeshFilter>(true))
                for(int i=0;i<f.sharedMesh.subMeshCount;i++)triangles+=(int)f.sharedMesh.GetIndexCount(i)/3;
            Assert.That(bounds.size.x,Is.EqualTo(5.563f).Within(.025f));
            Assert.That(bounds.size.y,Is.EqualTo(.57215f).Within(.025f));
            Assert.That(bounds.size.z,Is.EqualTo(1.5905f).Within(.025f));
            Assert.That(bounds.min.y,Is.EqualTo(0).Within(.025f));
            Assert.That(2.16f+bounds.min.y,Is.GreaterThan(2.11f));
            Assert.That(triangles,Is.EqualTo(4980));
            CollectionAssert.AreEquivalent(new[]{"MedicalControl","MedicalExteriorPanel","MedicalPlastic","MedicalRoofSeam","MedicalRoofSurface","MedicalSteel","MedicalWallRail","MercyEntryDiffuser"},names);
            Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }
        finally{Object.DestroyImmediate(go);}
    }
    [Test] public void MercyAdmissionsLedgerHasOriginalWallScaleAndNoCollider()
    {
        string path="Assets/_Project/Resources/Art/Models/MercyAdmissionsLedger.fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        Assert.False(importer.importAnimation);Assert.False(importer.addCollider);
        var go=Object.Instantiate(asset);
        try
        {
            var render=go.GetComponentsInChildren<MeshRenderer>(true);Assert.Greater(render.Length,0);
            var b=render[0].bounds;var names=new HashSet<string>();int triangles=0;
            foreach(var r in render){b.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);names.Add(m.name);}}
            foreach(var f in go.GetComponentsInChildren<MeshFilter>(true))
                for(int i=0;i<f.sharedMesh.subMeshCount;i++)triangles+=(int)f.sharedMesh.GetIndexCount(i)/3;
            Assert.That(b.size.x,Is.EqualTo(.38f).Within(.025f));
            Assert.That(b.size.y,Is.EqualTo(.494f).Within(.025f));
            Assert.That(b.size.z,Is.EqualTo(.143f).Within(.025f));
            Assert.That(b.min.y,Is.EqualTo(0).Within(.025f));Assert.That(triangles,Is.EqualTo(1776));
            CollectionAssert.AreEquivalent(new[]{"MedicalControl","MedicalSteel","MedicalWallRail","MedicalLedgerPaper","MedicalLedgerInk","MedicalLedgerTab"},names);
            Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }
        finally{Object.DestroyImmediate(go);}
    }
    [TestCase("MedicalBed",.869f)]
    [TestCase("MedicalBedICU",.935f)]
    public void ImportedClinicalBedRespectsOriginalFixtureAndMaterialBudget(string name,float height)
    {
        var path="Assets/_Project/Resources/Art/Models/"+name+".fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        Assert.False(importer.importAnimation);Assert.False(importer.addCollider);Assert.AreEqual(1,importer.globalScale);
        var obj=Object.Instantiate(asset);
        try
        {
            var render=obj.GetComponentsInChildren<MeshRenderer>(true);Assert.Greater(render.Length,0);
            var bounds=render[0].bounds;var materials=new HashSet<string>();int triangles=0;
            foreach(var r in render){bounds.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);materials.Add(m.name);}}
            foreach(var filter in obj.GetComponentsInChildren<MeshFilter>(true))
                for(int i=0;i<filter.sharedMesh.subMeshCount;i++)triangles+=(int)filter.sharedMesh.GetIndexCount(i)/3;
            Assert.That(bounds.size.x,Is.InRange(2.00f,2.10f));
            Assert.That(bounds.size.z,Is.InRange(.83f,.93f));
            Assert.That(bounds.size.y,Is.EqualTo(height).Within(.025f));
            Assert.That(bounds.min.y,Is.EqualTo(0).Within(.025f));
            Assert.That(triangles,Is.InRange(5000,10000));
            CollectionAssert.AreEquivalent(new[]{"MedicalSteel","MedicalPlastic","MedicalVinyl","MedicalLinen","MedicalRubber","MedicalControl"},materials);
            Assert.IsEmpty(obj.GetComponentsInChildren<Collider>(true));
        }
        finally{Object.DestroyImmediate(obj);}
        Assert.NotNull(Resources.Load<Texture2D>("Art/Maps/medical_linen"));
        Assert.NotNull(Resources.Load<Texture2D>("Art/Maps/denim_fabric_N"));
        var g=new Expedition();
        foreach(int id in new[]{Parcel.Mercy,Parcel.WardFloor})
        {
            var beds=g.ByKey(id).items.Where(f=>f.kind==Fixture.Bed).ToArray();
            Assert.AreEqual(id==Parcel.Mercy?1:2,beds.Length);
            foreach(var bed in beds)
            {Assert.AreEqual(2.1f,bed.Bounds.w);Assert.AreEqual(.93f,bed.Bounds.d);Assert.True(bed.Solid);CollectionAssert.Contains(bed.Actions(g).ToArray(),"Sleep");}
        }
    }
}
