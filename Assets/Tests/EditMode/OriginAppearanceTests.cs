using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class OriginAppearanceTests
{
    static (float x,float y) End(OriginWearPart p,int side)
    {
        float a=p.roll*(float)Math.PI/180f,y=side*.49f*p.h;
        return (p.x-y*(float)Math.Sin(a),p.y+y*(float)Math.Cos(a));
    }
    [Test] public void ChestWebbingReachesCollarWithExistingLowerAttachment()
    {
        var cross=OriginAppearance.Part(SurvivorOrigin.ClinicAide,4);
        var low=End(cross,-1);var high=End(cross,1);
        // Original lower satchel connection: x=-.105, y=-.191.
        Assert.AreEqual(-.105f,low.x,.004f);Assert.AreEqual(-.191f,low.y,.004f);
        Assert.That(high.x,Is.InRange(.095f,.13f));Assert.Greater(high.y,.25f);
        var left=OriginAppearance.Part(SurvivorOrigin.Projectionist,2);
        var right=OriginAppearance.Part(SurvivorOrigin.Projectionist,3);
        var l=End(left,-1);var r=End(right,-1);var lt=End(left,1);var rt=End(right,1);
        Assert.Less(-l.x,.035f);Assert.Less(r.x,.035f);
        Assert.Less(lt.x,l.x);Assert.Greater(rt.x,r.x);
        Assert.Greater(lt.y,.285f);Assert.Greater(rt.y,.285f);
        var badge=OriginAppearance.Part(SurvivorOrigin.Projectionist,4);
        Assert.That(l.x,Is.InRange(badge.x-badge.w*.5f,badge.x+badge.w*.5f));
        Assert.That(l.y,Is.InRange(badge.y-badge.h*.5f,badge.y+badge.h*.5f));
        Assert.AreEqual(l.y,r.y,.0001f);
    }
    [Test] public void BackgroundOutfitsAreDistinctBoundedAndLocalized()
    {
        var labels=new HashSet<string>();var captions=new HashSet<string>();
        foreach(var origin in ((SurvivorOrigin[])Enum.GetValues(typeof(SurvivorOrigin))))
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
                Assert.That(part.h,Is.InRange(.008f,part.label=="Cross-body clinic strap"?.53f:.4f));Assert.That(part.d,Is.InRange(.01f,.3f));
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
