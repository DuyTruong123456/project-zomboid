using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentWaterBreakTests
{
    [Test] public void ActualWorksiteWaterBreaks()=>ResidentWaterBreakChecks.Run();
    [Test] public void SaveMidWalkAndAfterDrinkNeverDuplicatesWater()
    {
        var g=ResidentWaterBreakChecks.Worksite();var p=g.camp.people[0];p.wait=10;
        for(int i=0;i<10;i++)g.Step(0,0,false,false,false,.05f);
        Assert.AreEqual(1,p.waterBreakState);Assert.AreEqual(2,g.camp.water);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var worker=copy.camp.people[0];
            Assert.AreEqual(p.x,worker.x,.001);Assert.AreEqual(p.z,worker.z,.001);
            Assert.AreEqual(Duty.Farmer,worker.job);Assert.AreEqual(3,worker.bay);Assert.Zero(worker.waterBreakState);Assert.AreEqual(2,copy.camp.water);
            for(int i=0;i<300&&worker.waterBreakState!=2;i++)
            {
                float x=worker.x,z=worker.z;copy.Step(0,0,false,false,false,.05f);
                Assert.Less(worker.Gap(x,z),.25f);
            }
            Assert.AreEqual(2,worker.waterBreakState);Assert.AreEqual(1,copy.camp.water);Assert.Less(worker.thirst,10);
            Assert.True(SaveSlots.Write(path,copy));var again=SaveSlots.Read(path);Assert.NotNull(again);
            Assert.Zero(again.camp.people[0].waterBreakState);
            for(int i=0;i<120;i++)again.Step(0,0,false,false,false,.05f);
            Assert.AreEqual(1,again.camp.water);Assert.Less(again.camp.people[0].thirst,50);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ActualGarmentDirtPersistsButLocalWashPlanDoesNotDuplicateWater()
    {
        var g=ResidentWaterBreakChecks.HygieneHome(out var p);
        g.Step(0,0,false,false,false,.05f);Assert.AreEqual(1,p.washState);Assert.AreEqual(4,g.camp.water);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var worker=copy.camp.people[0];Assert.AreEqual(p.clothingGrime,worker.clothingGrime,.001);Assert.Zero(worker.washState);
            for(int i=0;i<700&&worker.clothingGrime>=40;i++)copy.Step(0,0,false,false,false,.05f);
            Assert.Less(worker.clothingGrime,20);Assert.AreEqual(3,copy.camp.water);
            Assert.True(SaveSlots.Write(path,copy));var again=SaveSlots.Read(path);Assert.NotNull(again);
            for(int i=0;i<120;i++)again.Step(0,0,false,false,false,.05f);
            Assert.AreEqual(3,again.camp.water);Assert.Less(again.camp.people[0].clothingGrime,20);
        }
        finally{File.Delete(path);}
    }
    [Test] public void VietnameseWaterBreakLabels()
    {
        Assert.AreEqual("Đang đi lấy nước",FieldLocalization.Translate("Going for water",true));
        Assert.AreEqual("Đang uống nước",FieldLocalization.Translate("Drinking water",true));
    }
}
