using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentMealBreakTests
{
    [Test] public void ActualLocalAndSharedMealBreaks()=>ResidentMealBreakChecks.Run();
    [Test] public void SaveBeforeAndAfterActualMealNeverDuplicatesServing()
    {
        var g=ResidentMealBreakChecks.MealWorksite();var p=g.camp.people[0];p.wait=10;
        float deadline=g.locker.MealDeadline(g.locker.OldestMealSlot());
        for(int i=0;i<10;i++)g.Step(0,0,false,false,false,.05f);
        Assert.True(p.waterBreakMeal);Assert.AreEqual(1,p.waterBreakState);Assert.AreEqual(1,g.locker.Count(Item.Ration));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var worker=copy.camp.people[0];
            Assert.AreEqual(p.x,worker.x,.001);Assert.AreEqual(p.z,worker.z,.001);Assert.AreEqual(Duty.Farmer,worker.job);Assert.AreEqual(3,worker.bay);
            Assert.Zero(worker.waterBreakState);Assert.False(worker.waterBreakMeal);
            Assert.AreEqual(1,copy.locker.Count(Item.Ration));Assert.AreEqual(deadline,copy.locker.MealDeadline(copy.locker.OldestMealSlot()),.001);
            for(int i=0;i<300&&!(worker.waterBreakState==2&&worker.waterBreakMeal);i++)
            {
                float x=worker.x,z=worker.z;copy.Step(0,0,false,false,false,.05f);
                Assert.Less(worker.Gap(x,z),.25f);
            }
            Assert.AreEqual(2,worker.waterBreakState);Assert.True(worker.waterBreakMeal);Assert.Zero(copy.locker.Count(Item.Ration));Assert.Less(worker.hunger,5);
            Assert.True(SaveSlots.Write(path,copy));var again=SaveSlots.Read(path);Assert.NotNull(again);
            Assert.Zero(again.camp.people[0].waterBreakState);Assert.False(again.camp.people[0].waterBreakMeal);
            for(int i=0;i<120;i++)again.Step(0,0,false,false,false,.05f);
            Assert.Zero(again.locker.Count(Item.Ration));Assert.Less(again.camp.people[0].hunger,50);
        }
        finally{File.Delete(path);}
    }
    [Test] public void VietnameseMealLabels()
    {
        Assert.AreEqual("Đang đi lấy thức ăn",FieldLocalization.Translate("Going for food",true));
        Assert.AreEqual("Đang dùng bữa",FieldLocalization.Translate("Eating meal",true));
        Assert.AreEqual("Đang dùng bữa cùng nhau",FieldLocalization.Translate("Eating together",true));
    }
}
