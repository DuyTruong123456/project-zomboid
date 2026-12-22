using Greywood;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
public sealed class ForestBerryTests
{
    [Test] public void ActualPeriodicPondNormalImportsAsLinearRepeatTexture()
    {
        const string path="Assets/_Project/Resources/Art/Maps/pond_ripple_N.png";
        var texture=Resources.Load<Texture2D>("Art/Maps/pond_ripple_N");
        Assert.NotNull(texture);Assert.AreEqual(256,texture.width);Assert.AreEqual(256,texture.height);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);Assert.NotNull(importer);
        Assert.AreEqual(TextureImporterType.NormalMap,importer.textureType);
        Assert.False(importer.sRGBTexture);Assert.AreEqual(TextureWrapMode.Repeat,texture.wrapMode);
        Assert.Greater(texture.mipmapCount,1);
    }
    [Test] public void PhysicalSeasonalPatchAndPerishableInventory()
    {
        ForestBerryChecks.Run();
        Assert.AreEqual(Pack.Labels.Length,Pack.Weight.Length);
        Assert.AreEqual(Pack.Labels.Length,ItemCatalog.Models.Length);
        Assert.AreEqual(Pack.Labels.Length,ItemCatalog.Notes.Length);
        var catalog=Resources.Load<ItemCatalog>("Art/Catalog");Assert.NotNull(catalog);
        Assert.AreEqual(Pack.Labels.Length,catalog.icons.Length);Assert.NotNull(catalog.icons[(int)Item.Berries]);
        Assert.AreEqual(192,catalog.icons[(int)Item.Berries].width);
    }
    [Test] public void BerryPatchAndServingExpirySurviveRealSave()
    {
        var g=ForestBerryChecks.Starter();g.bag=new Pack();ForestBerryChecks.At(g,0);g.Step(0,0,false,false,true,.016f);
        for(int i=0;i<130&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
        Assert.AreEqual(2,g.bag.Count(Item.Berries));Assert.False(g.BerriesReady(0));
        string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.False(copy.BerriesReady(0));Assert.AreEqual(g.berryReady[0],copy.berryReady[0]);
            Assert.True(copy.BerryPatchKnown(0));Assert.False(copy.BerryPatchKnown(1));Assert.AreEqual("Berry patch • picked",copy.BerryMapLabel(0));
            int slot=System.Array.IndexOf(copy.bag.ids,(int)Item.Berries);Assert.GreaterOrEqual(slot,0);
            Assert.AreEqual(g.bag.PerishableDeadline(slot),copy.bag.PerishableDeadline(slot),.001f);
            Assert.AreEqual(2,copy.bag.FreshPerishableCount(Item.Berries,copy.MealNow));
        }
        finally{System.IO.File.Delete(path);}
    }
    [TestCase("WildBerryBush",.712f,.572f,.709f)]
    [TestCase("WildBerryFruit",.472f,.163f,.482f)]
    [TestCase("WildBerries",.199f,.096f,.217f)]
    public void ActualOriginalBerryGeometry(string name,float w,float h,float d)
    {
        var path="Assets/_Project/Resources/Art/Models/"+name+".fbx";
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(path);Assert.NotNull(asset);
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);Assert.False(importer.addCollider);Assert.False(importer.importAnimation);
        var go=Object.Instantiate(asset);
        try
        {
            var render=go.GetComponentsInChildren<MeshRenderer>();Assert.Greater(render.Length,0);var b=render[0].bounds;
            foreach(var r in render){b.Encapsulate(r.bounds);foreach(var m in r.sharedMaterials){Assert.NotNull(m);Assert.True(m.name.StartsWith("WildBerry"));}}
            Assert.That(b.size.x,Is.EqualTo(w).Within(.025f));Assert.That(b.size.y,Is.EqualTo(h).Within(.025f));Assert.That(b.size.z,Is.EqualTo(d).Within(.025f));
            Assert.IsEmpty(go.GetComponentsInChildren<Collider>(true));
        }finally{Object.DestroyImmediate(go);}
    }
}
