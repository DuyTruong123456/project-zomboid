using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class OrchardTradeTests
{
    [Test] public void MerchantAndStockRoundTrip()
    {
        var g=new Expedition{day=1,minutes=750,traderKnown=true,traderInitialized=true,
              traderX=OrchardTrade.X,traderZ=OrchardTrade.Z-4,traderAlert=3,tradeDay=1,tradeMask=5};
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.True(copy.traderKnown);Assert.True(copy.traderInitialized);
            Assert.AreEqual(g.traderZ,copy.traderZ);Assert.AreEqual(3,copy.traderAlert);
            Assert.AreEqual(0,copy.TradeRemaining(0));Assert.AreEqual(1,copy.TradeRemaining(1));Assert.AreEqual(0,copy.TradeRemaining(2));
            copy.day++;Assert.AreEqual(1,copy.TradeRemaining(0));
        } finally {File.Delete(f);}
    }
    [Test] public void PriorSaveOnNewStallIsMovedClear()
    {
        var g=new Expedition{X=OrchardTrade.TableX,Z=OrchardTrade.TableZ};g.Refresh(true);
        Assert.True(g.RestoreCounty());
        foreach(var b in OrchardTrade.Blocks)Assert.False(b.Overlaps(g.X,g.Z));
    }
}
