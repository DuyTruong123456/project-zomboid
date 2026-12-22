using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
public sealed class InfectedAudioAssetTests
{
    [Test] public void EveryOriginalStatusVariationImportsAsCleanMonoPcm()
    {
        var names=new[]{"idle","listen","noticed","pursuit","attack","hurt","collapse","caller","shamble","feeding"};
        var clips=new HashSet<AudioClip>();
        foreach(string family in names)
        for(int i=1;i<=3;i++)
        {
            string path="Art/Audio/Infected/"+family+"_"+i.ToString("00");
            var clip=Resources.Load<AudioClip>(path);
            Assert.NotNull(clip,path);Assert.True(clips.Add(clip),path);
            Assert.AreEqual(1,clip.channels,path);Assert.AreEqual(24000,clip.frequency,path);
            Assert.That(clip.length,Is.InRange(.26f,1.85f),path);
            var samples=new float[clip.samples];Assert.True(clip.GetData(samples,0),path);
            float peak=0;double energy=0;foreach(float v in samples){peak=Mathf.Max(peak,Mathf.Abs(v));energy+=v*v;}
            Assert.That(peak,Is.InRange(.15f,.66f),path);
            Assert.That(Math.Sqrt(energy/samples.Length),Is.InRange(.02,.24),path);
            Assert.That(Mathf.Abs(samples[0]),Is.LessThan(.001f),path);
            Assert.That(Mathf.Abs(samples[samples.Length-1]),Is.LessThan(.001f),path);
        }
        Assert.AreEqual(30,clips.Count);
    }
}
