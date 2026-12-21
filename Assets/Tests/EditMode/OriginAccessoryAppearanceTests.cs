using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class OriginAccessoryAppearanceTests
{
    [Test] public void ActualOriginPartsUseSevenBoundedStylesWithoutCountChange()
    {
        var styles=new HashSet<OriginAccessoryStyle>();int total=0;
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        for(int i=0;i<OriginAppearance.Count(origin);i++)
        {
            var spec=OriginAppearance.Part(origin,i);var style=OriginAccessoryAppearance.Style(spec);
            styles.Add(style);total++;
            if(spec.shape==OriginShape.Cylinder)Assert.True(style==OriginAccessoryStyle.ClothBand||style==OriginAccessoryStyle.FoldedScarf);
        }
        Assert.AreEqual(35,total);Assert.AreEqual(OriginAccessoryAppearance.MeshKinds,styles.Count);
        Assert.True(OriginAccessoryAppearance.Cloth(OriginAccessoryStyle.PaddedPouch));
        Assert.True(OriginAccessoryAppearance.CastsShadow(OriginAccessoryStyle.PaddedPouch));
        Assert.False(OriginAccessoryAppearance.CastsShadow(OriginAccessoryStyle.Webbing));
        Assert.That(OriginAccessoryAppearance.MaxVertices,Is.LessThanOrEqualTo(400));
    }
}
