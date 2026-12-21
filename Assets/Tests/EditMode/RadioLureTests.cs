using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class RadioLureTests
{
    [Test] public void ActualRadioDistraction()=>RadioLureChecks.Run();
    [Test] public void ActiveLureSaveResumesScheduleWithoutDuplication()
    {
        var g=RadioLureChecks.MercyReceiver(out var radio);
        g.Act(radio,"Start battery lure");
        for(int i=0;i<15;i++)g.TickClock(.05);
        float next=g.radioLureNext,until=g.radioLureUntil;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var receiver=copy.ByKey(Parcel.WardFloor).Find(Fixture.Radio);
            Assert.True(copy.RadioLureActive(receiver));Assert.AreEqual(next,copy.radioLureNext,.001);Assert.AreEqual(until,copy.radioLureUntil,.001);
            Assert.AreEqual(1,copy.bag.Count(Item.Cell));int pulses=0;copy.Sound=(name,x,z)=>{if(name=="interference")pulses++;};
            for(int i=0;i<20;i++)copy.TickClock(.05);Assert.Zero(pulses);
            for(int i=0;i<60;i++)copy.TickClock(.05);Assert.AreEqual(1,pulses);
            copy.Advance(60);Assert.Zero(copy.radioLureId);Assert.AreEqual(1,copy.bag.Count(Item.Cell));
        }
        finally{File.Delete(path);}
    }
    [Test] public void VietnameseReceiverLabels()
    {
        Assert.AreEqual("Bật radio nhử bằng pin",FieldLocalization.Translate("Start battery lure",true));
        Assert.AreEqual("Radio nhử đang bật",FieldLocalization.Translate("Battery lure active",true));
        Assert.AreEqual("Đã tắt radio đánh lạc hướng",FieldLocalization.Translate("Battery lure stopped",true));
    }
}
