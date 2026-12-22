using Greywood;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public sealed class FireTurnoutAssetTests
{
    [TestCase("FireTurnoutLocker",.88f,1.89f,.625f)]
    [TestCase("FireHoseRack",.868f,1.22f,.633f)]
    [TestCase("FireExteriorWall",8f,2.7f,.267f)]
    [TestCase("FireExteriorWindow",8f,2.7f,.31f)]
    [TestCase("FireInteriorWall",8f,2.7f,.25f)]
    [TestCase("FireCanopy",3.2f,.38f,.827f)]
    [TestCase("FireParapet",8f,.392f,.31f)]
    [TestCase("FirePublicDoor",1.8f,2.1f,.196f)]
    [TestCase("FireServiceShutter",1.98f,2.18f,.12f)]
    [TestCase("FireTurnoutDoor",.88f,1.87f,.154f)]
    public void TurnoutStorageImportsAsBoundedOriginalMesh(string name,float w,float h,float d)
    {
        var path="Assets/_Project/Resources/Art/Models/"+name+".fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);Assert.False(importer.addCollider);Assert.False(importer.importAnimation);
        var go=Object.Instantiate(asset);
        try
        {
            var render=go.GetComponentsInChildren<MeshRenderer>();Assert.Greater(render.Length,0);var b=render[0].bounds;
            foreach(var r in render){b.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);Assert.True(m.name.StartsWith("Fire"));}}
            Assert.That(b.size.x,Is.EqualTo(w).Within(.025f));Assert.That(b.size.y,Is.EqualTo(h).Within(.025f));Assert.That(b.size.z,Is.EqualTo(d).Within(.025f));
            Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }finally{Object.DestroyImmediate(go);}
    }
}
