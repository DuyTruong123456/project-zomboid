using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.Universal;

public static class LookSetup
{
    [MenuItem("Greywood/Set up lighting and material variants")]
    public static void Apply()
    {
        const string folder="Assets/_Project/Settings/";
        var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(folder+"Renderer.asset");
        renderer.postProcessData=AssetDatabase.LoadAssetAtPath<PostProcessData>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
        if(!renderer.rendererFeatures.Exists(f=>f is ScreenSpaceAmbientOcclusion))
        {
            var ao=ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
            ao.name="Contact shading";
            var data=new SerializedObject(ao);
            var settings=data.FindProperty("m_Settings");
            settings.FindPropertyRelative("Radius").floatValue=.36f;
            settings.FindPropertyRelative("Intensity").floatValue=2.15f;
            settings.FindPropertyRelative("DirectLightingStrength").floatValue=.44f;
            settings.FindPropertyRelative("Downsample").boolValue=true;
            data.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.AddObjectToAsset(ao,renderer);
            renderer.rendererFeatures.Add(ao);
        }
        EditorUtility.SetDirty(renderer);
        var asset=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(folder+"Dusk.asset");
        var serialized=new SerializedObject(asset);
        serialized.FindProperty("m_AdditionalLightShadowsSupported").boolValue=true;
        serialized.FindProperty("m_SoftShadowsSupported").boolValue=true;
        serialized.FindProperty("m_MainLightShadowmapResolution").intValue=4096;
        serialized.FindProperty("m_ShadowDepthBias").floatValue=.5f;
        serialized.FindProperty("m_ShadowNormalBias").floatValue=.6f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        asset.shadowDistance=52;
        asset.msaaSampleCount=2;
        EditorUtility.SetDirty(asset);
        for(int i=1;i<8;i++)
        {
            string path="Assets/_Project/Resources/Art/Surface"+i+".mat";
            if(AssetDatabase.LoadAssetAtPath<Material>(path)) continue;
            var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if((i&1)!=0)mat.EnableKeyword("_NORMALMAP");
            if((i&2)!=0) { mat.SetFloat("_AlphaClip",1); mat.EnableKeyword("_ALPHATEST_ON"); }
            if((i&4)!=0)mat.EnableKeyword("_EMISSION");
            AssetDatabase.CreateAsset(mat,path);
        }
        AssetDatabase.SaveAssets();
    }
}
