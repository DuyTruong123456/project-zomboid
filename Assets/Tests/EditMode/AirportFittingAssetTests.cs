using Greywood;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public sealed class AirportFittingAssetTests
{
    [TestCase("AirportCheckinDesk",1.992f,1.24f,.709f)]
    [TestCase("AirportBaggageTransfer",2.155f,.905f,.834f)]
    [TestCase("AirportBaggageServiceDoor",.69f,.834f,.132f)]
    [TestCase("DrawerAirportCheckin",.79f,.226f,.484f)]
    [TestCase("AirportDepartureSeat",.49f,.988f,.528f)]
    [TestCase("AirportCabinSeat",.462f,1.045f,.603f)]
    public void OriginalCompactAirportAssetsImportAtTrueScale(string name,float w,float h,float d)
    {
        var path="Assets/_Project/Resources/Art/Models/"+name+".fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);Assert.False(importer.addCollider);Assert.False(importer.importAnimation);
        var go=Object.Instantiate(asset);
        try
        {
            var render=go.GetComponentsInChildren<MeshRenderer>();Assert.Greater(render.Length,0);var b=render[0].bounds;
            foreach(var r in render){b.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);Assert.True(m.name.StartsWith("Airport"));}}
            Assert.That(b.size.x,Is.EqualTo(w).Within(.025f));Assert.That(b.size.y,Is.EqualTo(h).Within(.025f));Assert.That(b.size.z,Is.EqualTo(d).Within(.025f));
            Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }finally{Object.DestroyImmediate(go);}
    }
}
