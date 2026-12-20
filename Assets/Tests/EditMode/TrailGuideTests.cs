using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class TrailGuideTests
{
    [Test] public void GuideTrackingPersistsWithoutStoryChanges()
    {
        var g=new Expedition();Assert.True(g.TrackGuide(4));
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(4,copy.guideTracking);Assert.AreEqual("Orchard swap",copy.Objective);
            Assert.True(copy.Destination(out float x,out float z));Assert.AreEqual(OrchardTrade.X-1.65f,x,.001);
            Assert.False(copy.Done);copy.ClearGuide();Assert.AreEqual("Recover the clinic kit",copy.Objective);
        } finally{File.Delete(f);}
    }
}
