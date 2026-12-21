using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class OriginAppearanceTests
{
    [Test] public void BackgroundOutfitsAreDistinctBoundedAndLocalized()
    {
        var labels=new HashSet<string>();var captions=new HashSet<string>();
        foreach(var origin in new[]{SurvivorOrigin.Morgan,SurvivorOrigin.ClinicAide,SurvivorOrigin.RailTechnician,SurvivorOrigin.ForestSurveyor})
        {
            string caption=OriginAppearance.Caption(origin);
            Assert.True(captions.Add(caption));Assert.AreNotEqual(caption,FieldLocalization.Translate(caption,true));
            Assert.AreEqual(origin==SurvivorOrigin.ForestSurveyor,OriginAppearance.Hooded(origin));
            int count=OriginAppearance.Count(origin);
            if(origin==SurvivorOrigin.Morgan)Assert.AreEqual(0,count);
            else Assert.That(count,Is.InRange(5,8));
            var anchors=new HashSet<OriginAnchor>();
            for(int i=0;i<count;i++)
            {
                var part=OriginAppearance.Part(origin,i);anchors.Add(part.anchor);
                Assert.True(labels.Add(part.label));Assert.That(part.w,Is.InRange(.01f,.4f));
                Assert.That(part.h,Is.InRange(.008f,.4f));Assert.That(part.d,Is.InRange(.01f,.3f));
                Assert.That(part.x,Is.InRange(-.2f,.2f));Assert.That(part.z,Is.InRange(0f,.25f));
                Assert.That(part.tint,Is.InRange(0,0xffffff));
            }
            if(origin!=SurvivorOrigin.Morgan)
            {
                Assert.Contains(OriginAnchor.Waist,new List<OriginAnchor>(anchors));
                Assert.Contains(OriginAnchor.Chest,new List<OriginAnchor>(anchors));
            }
            if(origin==SurvivorOrigin.ClinicAide)Assert.True(anchors.Contains(OriginAnchor.LeftUpperArm));
            if(origin==SurvivorOrigin.ForestSurveyor)Assert.True(anchors.Contains(OriginAnchor.Neck));
        }
        Assert.AreEqual(0,OriginAppearance.Count((SurvivorOrigin)99));
    }
}
