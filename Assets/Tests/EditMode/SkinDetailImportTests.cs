using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class SkinDetailImportTests
{
    [Test] public void ActualHairAlphaRetainsFineCoverageAtDistance()
    {
        foreach(string name in new[]{"hair_short02","hair_short04","hair_bob01"})
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/_Project/Resources/Art/Maps/"+name+".png");
            Assert.NotNull(importer);Assert.True(importer.alphaIsTransparency);
            Assert.True(importer.mipmapEnabled);Assert.True(importer.mipMapsPreserveCoverage);
            Assert.AreEqual(.43f,importer.alphaTestReferenceValue,.001f);
            Assert.AreEqual(1024,importer.maxTextureSize);
        }
    }

    [Test] public void OriginalSkinSurfacePreservesDesktopSourceResolutionOnly()
    {
        const string path="Assets/_Project/Resources/Art/Maps/skin.jpg";
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        Assert.NotNull(importer);importer.GetSourceTextureWidthAndHeight(out int width,out int height);
        Assert.AreEqual(2048,width);Assert.AreEqual(2048,height);
        Assert.AreEqual(1024,importer.maxTextureSize);
        var desktop=importer.GetPlatformTextureSettings("Standalone");
        Assert.True(desktop.overridden);Assert.AreEqual(2048,desktop.maxTextureSize);
        foreach(string platform in new[]{"Android","iPhone"})
        {
            var mobile=importer.GetPlatformTextureSettings(platform);
            Assert.False(mobile.overridden,"Mobile uses original 1K default");
        }
        if(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget)==BuildTargetGroup.Standalone)
        {
            var actual=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            Assert.AreEqual(2048,actual.width);Assert.AreEqual(2048,actual.height);
            Assert.Greater(actual.mipmapCount,1);
        }
    }
}
