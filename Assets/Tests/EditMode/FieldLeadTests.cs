using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;

public sealed class FieldLeadTests
{
    [Test] public void FieldLeadProgressAndRewardPersistAcrossReload()
    {
        var g=new Expedition{scares=false,Kit=true,Done=true};
        g.enemies.Clear();
        Assert.True(g.StartFieldLead(Expedition.RangerLead));
        g.X=Reedwater.PierStart+.48f;g.Z=Reedwater.Z;g.Refresh(true);g.Travel(0);g.Progress();
        Assert.AreEqual(1,g.fieldLeadStep);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));
            var read=SaveSlots.Read(path);Assert.NotNull(read);
            Assert.AreEqual(Expedition.RangerLead,read.ActiveFieldLead);Assert.AreEqual(1,read.fieldLeadStep);
            var note=read.ByKey(Reedwater.Cabin).Find(Fixture.Note);
            read.X=note.X;read.Z=note.Z-.65f;read.Refresh(true);read.Travel(0);read.Act(note,"Inspect");
            Assert.True(read.FieldLeadReady);Assert.False(read.TurnInFieldLead());
            read.X=0;read.Z=0;read.Refresh(true);read.Travel(0);
            Assert.True(read.TurnInFieldLead());Assert.AreEqual(2,read.locker.Count(Item.Wood));
            Assert.True(SaveSlots.Write(path,read));
            var finished=SaveSlots.Read(path);Assert.NotNull(finished);
            Assert.False(finished.TurnInFieldLead());
            Assert.False(finished.StartFieldLead(Expedition.RangerLead));
            Assert.AreEqual(2,finished.locker.Count(Item.Wood));
            finished.day++;Assert.True(finished.StartFieldLead(Expedition.RangerLead));
        }
        finally{File.Delete(path);}
    }
}

