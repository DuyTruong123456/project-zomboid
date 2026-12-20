using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MerchantBehaviorTests
{
    [Test] public void InjuryAndDeathPersist()
    {
        var g=new Expedition{minutes=750,traderInitialized=true,traderKnown=true,
              traderX=OrchardTrade.ShelterX,traderZ=OrchardTrade.ShelterZ,traderHp=40};
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(40,copy.traderHp);Assert.False(copy.traderDead);
            copy.traderHp=0;copy.traderDead=true;
            Assert.True(SaveSlots.Write(f,copy));copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.True(copy.traderDead);Assert.AreEqual(0,copy.traderHp);Assert.AreEqual(0,copy.TradeRemaining(1));
            copy.day++;Assert.AreEqual(0,copy.TradeRemaining(1));
        } finally{File.Delete(f);}
    }
    [Test] public void LegacyZeroWithoutDeathIsHealthy()
    {
        var g=new Expedition{traderHp=0,traderDead=false};
        Assert.True(g.RestoreCounty());Assert.AreEqual(100,g.traderHp);
    }
}
