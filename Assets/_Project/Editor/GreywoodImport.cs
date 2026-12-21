using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

class GreywoodImport : AssetPostprocessor
{
    const string Root="Assets/_Project/Resources/Art/";
    void OnPreprocessModel()
    {
        if(!assetPath.StartsWith(Root)) return;
        var model=(ModelImporter)assetImporter;
        bool resident=Path.GetFileNameWithoutExtension(assetPath) is "Resident" or "Walker" or "Runner" or "Crawler" or "Brute"
            or "WalkerCivilianA" or "WalkerCivilianB" or "WalkerCivilianC" or "RunnerCivilianA" or "RunnerCivilianB" or "BruteCivilianA" or "CrawlerCivilianA";
        bool face=Path.GetFileNameWithoutExtension(assetPath) is "ResidentFaceVariants" or "ResidentPhysiqueVariants";
        bool healthyHair=Path.GetFileNameWithoutExtension(assetPath) is "ResidentHealthyHair" or "ResidentOpenFringeHair" or "ResidentOpenBobHair";
        if(resident||face||healthyHair)model.isReadable=Path.GetFileNameWithoutExtension(assetPath)!="Resident";
        if(Path.GetFileNameWithoutExtension(assetPath)=="pine_sapling_small")model.isReadable=true; // original foliage submesh reused in bounded forest LODs
        model.importAnimation=resident;
        model.animationType=resident||face||healthyHair?ModelImporterAnimationType.Legacy:ModelImporterAnimationType.None;
        model.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
        model.materialName=ModelImporterMaterialName.BasedOnMaterialName;
        model.importCameras=false; model.importLights=false;
        model.importBlendShapes=face; model.importVisibility=false;
        model.optimizeMeshPolygons=true;
    }
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith(Root)) return;
        var image=(TextureImporter)assetImporter;
        if(assetPath.Contains("/Icons/")) image.npotScale=TextureImporterNPOTScale.None;
        image.maxTextureSize=1024;
        image.anisoLevel=6;
        image.mipmapEnabled=true;
        if(Path.GetFileNameWithoutExtension(assetPath).EndsWith("_N"))
            image.textureType=TextureImporterType.NormalMap;
        // Preserve the original 2K healthy skin surface on desktop close-ups;
        // the default/mobile texture budget stays 1K. No upscaled or new asset.
        // Preserve fine alpha-cut hair strands in the isometric mip levels.
        // Match the actual shared healthy-hair material cutoff without extra maps.
        if(assetPath.StartsWith(Root+"Maps/hair_")&&assetPath.EndsWith(".png")||assetPath==Root+"Maps/woodland_broadleaf_rgba.png")
        {
            image.alphaIsTransparency=true;image.mipMapsPreserveCoverage=true;image.alphaTestReferenceValue=.43f;
        }
        if(assetPath==Root+"Maps/skin.jpg")
        {
            var desktop=image.GetPlatformTextureSettings("Standalone");
            desktop.overridden=true;desktop.maxTextureSize=2048;
            image.SetPlatformTextureSettings(desktop);
        }
    }
    void OnPostprocessTexture(Texture2D tex)
    {
        if(!assetPath.StartsWith(Root) || !assetPath.EndsWith(".jpg")) return;
        var alpha=Path.ChangeExtension(assetPath,null)+"_A.png";
        if(!File.Exists(alpha)) return;
        context.DependsOnSourceAsset(alpha);
        var mask=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
        mask.LoadImage(File.ReadAllBytes(alpha));
        var pixels=tex.GetPixels32(); var values=mask.GetPixels32();
        if(pixels.Length!=values.Length) throw new System.Exception("Mismatched alpha "+assetPath);
        for(int i=0;i<pixels.Length;i++) pixels[i].a=values[i].r;
        tex.SetPixels32(pixels); tex.Apply();
        Object.DestroyImmediate(mask);
    }

    public static void Inspect()
    {
        foreach(var path in Directory.GetFiles(Root+"Models","*.fbx"))
        {
            var go=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            foreach(var r in go.GetComponentsInChildren<Renderer>(true))
                Debug.Log("GW mesh "+go.name+" "+r.name+" "+r.bounds.size.ToString("F2")+" pos "+r.bounds.center.ToString("F2")+" mat "+string.Join(",",r.sharedMaterials.Select(m=>m?m.name:"NULL")));
            if(go.GetComponent<Animation>())
            {
                foreach(var c in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
                    Debug.Log("GW clip "+c.name+" "+c.length+" "+c.legacy);
                Debug.Log("GW legacy "+go.GetComponent<Animation>());
            }
        }
    }
}
