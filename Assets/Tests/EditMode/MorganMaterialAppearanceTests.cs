using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MorganMaterialAppearanceTests
{
    [Test] public void ActualImportedSkinnedFaceAndFabricRetainGeometryAndTextureBindings()
    {
        var asset=Resources.Load<GameObject>("Art/Models/Resident");Assert.NotNull(asset);
        var instance=Object.Instantiate(asset);
        var surface=Resources.Load<Material>("Art/Surface1");Assert.NotNull(surface);
        try
        {
            var renderers=instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach(string name in new[]{"Skin","Cloth_jacket","Cloth_jeans","Cloth_boots"})
            {
                var r=renderers.First(x=>x.sharedMaterials.Any(m=>m&&m.name==name));
                var mesh=r.sharedMesh;int vertices=mesh.vertexCount;
                var mats=r.sharedMaterials;int slot=System.Array.FindIndex(mats,m=>m&&m.name==name);
                var original=mats[slot];var mapped=new Material(surface){name=name};
                try
                {
                    string map=name=="Skin"?"skin":name.ToLowerInvariant();
                    var diffuse=Resources.Load<Texture2D>("Art/Maps/"+map);var normal=Resources.Load<Texture2D>("Art/Maps/"+map+"_N");
                    Assert.NotNull(diffuse);if(name!="Cloth_boots")Assert.NotNull(normal);
                    mapped.SetTexture("_BaseMap",diffuse);if(normal){mapped.SetTexture("_BumpMap",normal);mapped.EnableKeyword("_NORMALMAP");}else mapped.DisableKeyword("_NORMALMAP");
                    mapped.SetColor("_BaseColor",new Color32(237,196,166,255));mapped.SetFloat("_Smoothness",.19f);mapped.SetFloat("_BumpScale",.8f);
                    Color shared=mapped.GetColor("_BaseColor");mats[slot]=mapped;r.sharedMaterials=mats;
                    Assert.True(MorganMaterialAppearance.Apply(r,slot,mapped));
                    var block=new MaterialPropertyBlock();r.GetPropertyBlock(block,slot);
                    Assert.False(block.isEmpty);Assert.AreEqual(MorganMaterialAppearance.Gloss(name,.19f),block.GetFloat("_Smoothness"),.001f);
                    if(normal)Assert.AreEqual(MorganMaterialAppearance.Normal(name),block.GetFloat("_BumpScale"),.001f);
                    int hex=MorganMaterialAppearance.Tint(name);
                    Color wanted=hex<0?shared:(Color)new Color32((byte)(hex>>16),(byte)(hex>>8),(byte)hex,255);
                    Assert.AreEqual(wanted,block.GetColor("_BaseColor"));
                    Assert.AreSame(mesh,r.sharedMesh);Assert.AreEqual(vertices,r.sharedMesh.vertexCount);
                    Assert.AreSame(diffuse,mapped.GetTexture("_BaseMap"));if(normal)Assert.AreSame(normal,mapped.GetTexture("_BumpMap"));
                    Assert.AreEqual(shared,mapped.GetColor("_BaseColor"));Assert.AreEqual(.8f,mapped.GetFloat("_BumpScale"),.001f);
                }
                finally {r.SetPropertyBlock(null,slot);mats[slot]=original;r.sharedMaterials=mats;Object.DestroyImmediate(mapped);}
            }
            var eye=renderers.First(r=>r.sharedMaterials.Any(m=>m&&m.name=="Cornea"));
            var eyeMaterial=eye.sharedMaterials.First(m=>m&&m.name=="Cornea");
            int eyeSlot=System.Array.FindIndex(eye.sharedMaterials,m=>m&&m.name=="Cornea");
            Assert.False(MorganMaterialAppearance.Apply(eye,eyeSlot,eyeMaterial),"transparent living eye never receives skin or cloth override");
        }
        finally {Object.DestroyImmediate(instance);}
    }
    [Test] public void MorganMaintainsUniqueNaturalTintAndMatteOriginalWardrobe()
    {
        Assert.AreEqual(MorganMaterialAppearance.SkinTone,OriginHeadAppearance.Skin(SurvivorOrigin.Morgan));
        Assert.AreNotEqual(OriginHeadAppearance.Skin(SurvivorOrigin.ClinicAide),MorganMaterialAppearance.SkinTone);
        Assert.Less(MorganMaterialAppearance.SkinGloss,.19f);Assert.Greater(MorganMaterialAppearance.SkinNormal,.8f);
        Assert.AreEqual(.13f,MorganMaterialAppearance.Gloss("Cloth_jacket",.19f));
        Assert.Greater(MorganMaterialAppearance.Normal("Cloth_jacket"),.8f);
        foreach(var material in new[]{"Iris","Eye","Cornea","Hair_short02","Teeth","Eyebrow"})Assert.False(MorganMaterialAppearance.Supported(material));
    }
    [Test] public void CloseLightingIncreasesDirectionalContrastWithoutAddingBrightness()
    {
        Assert.Greater(PortraitLightBalance.CloseKey/PortraitLightBalance.CloseFill,2.12f/1.68f);
        Assert.Less(PortraitLightBalance.CloseKey+PortraitLightBalance.CloseFill+PortraitLightBalance.CloseRim,2.12f+1.68f+1.20f);
        Assert.Less(PortraitLightBalance.CrewFill,1.55f);Assert.Greater(PortraitLightBalance.CrewKey/PortraitLightBalance.CrewFill,1.85f/1.55f);
        Assert.AreEqual(2.30f,PortraitLightBalance.FullKey);Assert.AreEqual(1.24f,PortraitLightBalance.FullFill);Assert.AreEqual(1.65f,PortraitLightBalance.FullRim);
        Assert.AreEqual(-.16f,PortraitLightBalance.FullExposure);
    }
}
