using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CurtainSightTests
{
    [Test] public void ActualPairedAperture()=>CurtainSightChecks.Run();
    [Test] public void CurtainOpenCloseStateSurvivesExistingSaveFormat()
    {
        var g=CurtainSightChecks.WindowScene(out var w,out var c,out var e);
        int key=w.house.id;string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var window=copy.ByKey(key).Find(Fixture.Window);var curtain=copy.ByKey(key).Find(Fixture.Curtain);var observer=copy.enemies[0];
            Assert.True(window.state.open);Assert.False(curtain.state.open);
            Assert.True(copy.Clear(copy.X,copy.Z,observer.x,observer.z));Assert.False(copy.VisualClear(copy.X,copy.Z,observer.x,observer.z));
            copy.Act(curtain,"Open");Assert.True(curtain.state.open);
            Assert.True(SaveSlots.Write(path,copy));var again=SaveSlots.Read(path);Assert.NotNull(again);
            Assert.True(again.ByKey(key).Find(Fixture.Curtain).state.open);
            Assert.True(again.VisualClear(again.X,again.Z,again.enemies[0].x,again.enemies[0].z));
        }
        finally{File.Delete(path);}
    }
    [Test] public void BilingualCurtainHint()
    {
        Assert.AreEqual("Rèm đóng • che tầm nhìn, không chặn âm thanh",FieldLocalization.Translate("Curtain closed • blocks sight, not sound",true));
        Assert.AreEqual("Rèm mở • không che tầm nhìn",FieldLocalization.Translate("Curtain open • no visual screen",true));
    }
}
