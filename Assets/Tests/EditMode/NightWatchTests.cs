using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class NightWatchTests
{
    [Test] public void ReportAndRewardDayPersist()
    {
        var g=new Expedition{Done=true};Assert.True(g.StartFieldLead(Expedition.ReconLead));g.fieldLeadStep=1;
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(Expedition.ReconLead,copy.ActiveFieldLead);Assert.True(copy.FieldLeadReady);
            Assert.AreEqual(0,copy.WatchProgress);var before=copy.locker.Count(Item.Ammo);
            Assert.True(copy.TurnInFieldLead());Assert.AreEqual(before+6,copy.locker.Count(Item.Ammo));
            Assert.True(SaveSlots.Write(f,copy));var paid=SaveSlots.Read(f);Assert.NotNull(paid);
            Assert.False(paid.StartFieldLead(Expedition.ReconLead));paid.day++;Assert.True(paid.StartFieldLead(Expedition.ReconLead));
        } finally{File.Delete(f);}
    }
}
