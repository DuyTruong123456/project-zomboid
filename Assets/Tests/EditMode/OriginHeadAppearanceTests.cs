using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class OriginHeadAppearanceTests
{
    [Test] public void AllSixIndividualPalettesAndFiveBundledHairStyles()
    {
        var skin=new HashSet<int>();var hair=new HashSet<int>();var jeans=new HashSet<int>();var styles=new HashSet<OriginHairStyle>();
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            Assert.True(skin.Add(OriginHeadAppearance.Skin(origin)));
            Assert.True(hair.Add(OriginHeadAppearance.HairTint(origin)));
            Assert.True(jeans.Add(OriginHeadAppearance.Jeans(origin)));
            styles.Add(OriginHeadAppearance.Hair(origin));
        }
        Assert.AreEqual(6,skin.Count);Assert.AreEqual(4,styles.Count);
        Assert.AreEqual(MorganMaterialAppearance.SkinTone,OriginHeadAppearance.Skin(SurvivorOrigin.Morgan));
        Assert.AreEqual(OriginHairStyle.Original,OriginHeadAppearance.Hair(SurvivorOrigin.Morgan));
        Assert.AreEqual("Hair_short04",OriginHeadAppearance.MeshName(OriginHairStyle.ShortCropped));
        Assert.AreEqual("Hair_bob01",OriginHeadAppearance.MeshName(OriginHairStyle.LayeredBob));
        Assert.AreEqual("Hair_ponytail01",OriginHeadAppearance.MeshName(OriginHairStyle.TiedBack));
        Assert.AreEqual("Hair_bob02",OriginHeadAppearance.MeshName(OriginHairStyle.OpenBob));
        Assert.AreEqual(OriginHairStyle.OpenBob,OriginHeadAppearance.Hair(SurvivorOrigin.Projectionist));
        Assert.AreEqual(.13f,OriginHeadAppearance.FabricGloss("Cloth_jacket",.19f));
        Assert.AreEqual(.10f,OriginHeadAppearance.FabricGloss("Cloth_jeans",.19f));
        Assert.AreEqual(.24f,OriginHeadAppearance.FabricGloss("Cloth_boots",.19f));
    }
}
