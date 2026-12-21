using UnityEngine;
namespace Greywood
{
    // Indexed property blocks on the actual healthy Morgan skinned meshes.
    // Keep original diffuse/normal textures, geometry, animation, transparent
    // living eyes and shared material library untouched.
    public static class MorganMaterialAppearance
    {
        public const int SkinTone=0xcfa88f,AmberJacket=0xe1a063,Denim=0x788b94;
        public const float SkinGloss=.17f,SkinNormal=1.00f;
        public static bool Supported(string material)=>material=="Skin"||PlayerFabricAppearance.Fabric(material);
        public static int Tint(string material)=>material switch {
            "Skin"=>SkinTone,"Cloth_jacket"=>AmberJacket,"Cloth_jeans"=>Denim,_=>-1};
        public static float Gloss(string material,float fallback)=>material=="Skin"?SkinGloss:OriginHeadAppearance.FabricGloss(material,fallback);
        public static float Normal(string material)=>material=="Skin"?SkinNormal:OriginHeadAppearance.NormalStrength(material);
        public static bool Apply(Renderer renderer,int slot,Material material)
        {
            if(!renderer||!material||!Supported(material.name))return false;
            int hex=Tint(material.name);
            Color tint=hex<0?material.GetColor("_BaseColor"):(Color)new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
            var block=new MaterialPropertyBlock();
            block.SetColor("_BaseColor",tint);
            block.SetFloat("_Smoothness",Gloss(material.name,material.GetFloat("_Smoothness")));
            if(material.IsKeywordEnabled("_NORMALMAP"))block.SetFloat("_BumpScale",Normal(material.name));
            renderer.SetPropertyBlock(block,slot);
            return true;
        }
    }
}
