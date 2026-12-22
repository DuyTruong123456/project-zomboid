using Greywood;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public sealed class CinemaFittingAssetTests
{
    [TestCase("CinemaAuditoriumSeat",.486f,1.026f,.602f)]
    [TestCase("CinemaAcousticPanel",1.15f,1.43f,.114f)]
    [TestCase("CinemaExteriorWall",8f,2.7f,.323f)]
    [TestCase("CinemaExteriorWindow",8f,2.7f,.323f)]
    [TestCase("CinemaInteriorWall",8f,2.7f,.258f)]
    [TestCase("CinemaMarquee",6.2f,.278f,1.272f)]
    [TestCase("CinemaParapet",8f,.398f,.315f)]
    [TestCase("CinemaPublicDoor",1.8f,2.1f,.174f)]
    [TestCase("CinemaProjector",.596f,.373f,.517f)]
    [TestCase("CinemaScreenSurround",7.30f,2.05f,.226f)]
    public void OriginalCinemaGeometryAndScale(string name,float w,float h,float d)
    {
        var path="Assets/_Project/Resources/Art/Models/"+name+".fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);Assert.False(importer.addCollider);Assert.False(importer.importAnimation);
        var go=Object.Instantiate(asset);
        try
        {
            var render=go.GetComponentsInChildren<MeshRenderer>();Assert.Greater(render.Length,0);var b=render[0].bounds;
            foreach(var r in render){b.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);Assert.True(m.name.StartsWith("Cinema"));}}
            Assert.That(b.size.x,Is.EqualTo(w).Within(.025f));Assert.That(b.size.y,Is.EqualTo(h).Within(.025f));Assert.That(b.size.z,Is.EqualTo(d).Within(.025f));
            Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }finally{Object.DestroyImmediate(go);}
    }
}
