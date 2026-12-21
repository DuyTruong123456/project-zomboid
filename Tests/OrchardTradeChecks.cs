using System;
using Greywood;
public static class OrchardTradeChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Orchard barter: "+why);}
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static void Step(Expedition g,int frames){for(int i=0;i<frames;i++)g.Step(0,0,false,false,false,.05f);}
    static void FreshTenderFixture()
    {
        // Production has no apple offer; only a test-local temporary tender
        // substitution exercises the true barter transaction and age guard.
        var g=new Expedition{scares=false,minutes=750,silence=999};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,OrchardTrade.X,OrchardTrade.Z-16);At(g,OrchardTrade.X-1.5f,OrchardTrade.Z);
        var original=OrchardTrade.Offers[3];
        try
        {
            OrchardTrade.Offers[3]=new OrchardTrade.Offer(Item.Apple,2,Item.Parts,1);
            g.bag.AddApple(g.MealNow-1,2);
            Need(g.Exchange(3)=="Rowan needs fresh food"&&g.bag.Count(Item.Apple)==2&&g.TradeRemaining(3)==1,"test-only apple tender rejects stale atomically");
            g.bag.AddApple(g.MealNow+90,2);
            Need(g.Exchange(3)=="Trade complete"&&g.bag.Count(Item.Apple)==2&&g.bag.FreshAppleCount(g.MealNow)==0,"test-only apple tender consumes only fresh fruit");
        }
        finally{OrchardTrade.Offers[3]=original;}
        Need(OrchardTrade.Offers.Length==4&&OrchardTrade.Offers[3].give==Item.Fish,"existing real economy restored exactly");
    }
    public static void Run()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        At(g,OrchardTrade.X,OrchardTrade.Z-16);
        Need(g.TradeHours&&g.TraderOpen,"daylight approach");
        At(g,OrchardTrade.X-1.5f,OrchardTrade.Z);
        Need(g.CanTrade&&g.traderKnown&&g.Exchange(0)=="Not enough supplies","near with missing supplies");
        g.bag.Add(Item.Parts,4);int food=g.bag.Count(Item.Food);
        Need(g.Exchange(0)=="Trade complete"&&g.bag.Count(Item.Parts)==2&&g.bag.Count(Item.Food)==food+1,"actual exchange");
        Need(g.Exchange(0)=="Sold out today"&&g.bag.Count(Item.Parts)==2,"daily stock");
        var original=g.bag;g.bag=new Pack{limit=60};
        foreach(var item in new[]{Item.Food,Item.Water,Item.Wood,Item.Ammo,Item.Kit,Item.Cloth,Item.Parts,Item.Herbs,Item.Radio,Item.Fuel,Item.Fish,Item.Cell})
            Need(g.bag.Add(item,item==Item.Fuel?2:1),"fill all 12 slots");
        Need(g.bag.Valid(),"valid full-slot pack");
        Need(g.Exchange(2)=="Pack full"&&g.bag.Count(Item.Fuel)==2&&g.TradeRemaining(2)==1,"atomic full pack");
        g.bag=original;
        g.bag.AddFish(g.MealNow-1,2);
        Need(g.Exchange(3)=="Rowan needs fresh fish"&&g.bag.Count(Item.Fish)==2&&g.TradeRemaining(3)==1,"no trade for spoiled fish");
        g.bag.AddFish(g.MealNow+90,2);
        Need(g.Exchange(3)=="Trade complete"&&g.bag.Count(Item.Fish)==2&&g.bag.FreshFishCount(g.MealNow)==0,"trade consumes genuinely fresh fish only");
        var enemy=new Infected(9999,OrchardTrade.X+1,OrchardTrade.Z+2);
        g.enemies.Add(enemy);
        Need(!g.CanTrade&&g.Exchange(1)=="Rowan is not trading right now","danger shuts trade");
        float initial=g.OrchardMerchant.z;Step(g,15);
        Need(g.traderAlert>0 && g.OrchardMerchant.z<initial-.8f,"physical retreat");
        g.enemies.Clear();Step(g,280);
        Need(g.TraderOpen&&g.TradeRemaining(0)==0,"reopens without restocking");
        g.day++;g.minutes=750;
        Need(g.TradeRemaining(0)==1,"next day restock");
        g.minutes=1230;Step(g,5);Need(!g.CanTrade,"night closure");
        FreshTenderFixture();
        Console.WriteLine("Orchard barter: real stock, atomic inventory, threat retreat, reopening and next-day restock passed");
    }
}
