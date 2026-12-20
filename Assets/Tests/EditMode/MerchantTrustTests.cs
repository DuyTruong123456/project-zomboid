using System.IO;
using Greywood;
using NUnit.Framework;
public class MerchantTrustTests
{
    static Expedition Setup()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.X=OrchardTrade.X;g.Z=OrchardTrade.Z-16;g.Refresh(true);g.Travel(0);
        g.X=OrchardTrade.X-1.5f;g.Z=OrchardTrade.Z;g.Refresh(true);g.Travel(0);
        Assert.True(g.CanTrade);return g;
    }
    [Test] public void VoluntaryReliefPermanentlyChangesRealPriceAndPersists()
    {
        var g=Setup();Assert.AreEqual("Wary",g.TraderTrustLabel);
        Assert.AreEqual("Build trust by trading or helping Rowan",g.DeliverTraderRelief());
        g.bag.Add(Item.Parts,4);g.bag.Add(Item.Wood);
        Assert.AreEqual("Trade complete",g.Exchange(0));Assert.AreEqual(1,g.traderTrust);
        Assert.AreEqual("Trade complete",g.Exchange(1));Assert.AreEqual(1,g.traderTrust,"daily trust credit is bounded");
        Assert.AreEqual(2,g.TradeCost(0));Assert.True(g.CanDeliverTraderRelief);
        int water=g.bag.Count(Item.Water),bandages=g.bag.Count(Item.Bandage),fuel=g.bag.Count(Item.Fuel);
        Assert.AreEqual("Relief delivered",g.DeliverTraderRelief());
        Assert.AreEqual(water-2,g.bag.Count(Item.Water));Assert.AreEqual(bandages-1,g.bag.Count(Item.Bandage));Assert.AreEqual(fuel+1,g.bag.Count(Item.Fuel));
        Assert.True(g.traderReliefDone);Assert.AreEqual(1,g.TradeCost(0));Assert.AreEqual(3,g.traderTrust);
        Assert.AreEqual("Sold out today",g.Exchange(0),"contract never bypasses daily finite stock");
        Assert.AreEqual("Relief already delivered",g.DeliverTraderRelief());
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.True(copy.traderReliefDone);Assert.AreEqual(3,copy.traderTrust);Assert.AreEqual(1,copy.TradeCost(0));
            copy.day++;copy.minutes=750;copy.Refresh(true);copy.Travel(0);
            int scrap=copy.bag.Count(Item.Parts);Assert.True(copy.CanTrade);
            Assert.AreEqual("Trade complete",copy.Exchange(0));Assert.AreEqual(scrap-1,copy.bag.Count(Item.Parts));
            Assert.AreEqual("Sold out today",copy.Exchange(0));Assert.AreEqual("Relief already delivered",copy.DeliverTraderRelief());
        }
        finally{File.Delete(f);}
    }
    [Test] public void ReliefIsAtomicWhenPackFullAndCannotBeDeliveredDuringDanger()
    {
        var g=Setup();g.bag.Add(Item.Parts,2);g.Exchange(0);
        g.bag=new Pack{limit=80};
        foreach(var item in new[]{Item.Water,Item.Bandage,Item.Food,Item.Wood,Item.Ammo,Item.Kit,Item.Cloth,Item.Parts,Item.Herbs,Item.Radio,Item.Fish,Item.Cell})
            Assert.True(g.bag.Add(item,item==Item.Water?3:item==Item.Bandage?2:1));
        Assert.AreEqual("Pack full",g.DeliverTraderRelief());
        Assert.AreEqual(3,g.bag.Count(Item.Water));Assert.AreEqual(2,g.bag.Count(Item.Bandage));Assert.False(g.traderReliefDone);
        g.enemies.Add(new Infected(9999,OrchardTrade.X+1,OrchardTrade.Z+2));
        Assert.False(g.CanDeliverTraderRelief);Assert.AreEqual("Rowan is not trading right now",g.DeliverTraderRelief());
        Assert.AreEqual(3,g.bag.Count(Item.Water));Assert.AreEqual(2,g.bag.Count(Item.Bandage));
    }
    [Test] public void ActualMedicalAidBuildsTrustOnlyOncePerDay()
    {
        var g=Setup();g.traderHp=g.OrchardMerchant.hp=55;g.bag.Add(Item.Bandage,2);
        Assert.True(g.CanAidMerchant);Assert.AreEqual("Rowan treated",g.AidMerchant());Assert.AreEqual(1,g.traderTrust);
        g.traderHp=g.OrchardMerchant.hp=55;
        Assert.AreEqual("Rowan treated",g.AidMerchant());Assert.AreEqual(1,g.traderTrust);
        g.day++;g.traderHp=g.OrchardMerchant.hp=55;
        Assert.AreEqual("Rowan treated",g.AidMerchant());Assert.AreEqual(2,g.traderTrust);
    }
}
