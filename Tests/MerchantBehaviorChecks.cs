using System;
using Greywood;
public static class MerchantBehaviorChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Merchant behavior: "+why);}
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static Expedition Setup()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        At(g,OrchardTrade.X,OrchardTrade.Z-16);At(g,OrchardTrade.X-2,OrchardTrade.Z);
        return g;
    }
    public static void Run()
    {
        var g=Setup();var p=g.OrchardMerchant;
        var e=new Infected(993,p.x+.76f,p.z+.3f);
        g.enemies.Add(e);g.Think(.05f,true);
        Need(g.traderHp<100 && !g.traderDead && e.intent==Intent.Hunt && Math.Abs(e.tx-p.x)<.05,"infected actually target the vulnerable merchant");
        g.enemies.Clear();int bandages=g.bag.Count(Item.Bandage);g.traderHp=p.hp=56;
        Need(g.CanAidMerchant&&g.AidMerchant()=="Rowan treated"&&g.traderHp==91&&g.bag.Count(Item.Bandage)==bandages-1,"player can give real medical aid");
        g.traderAlert=0;g.traderHp=p.hp=30;p.x=g.traderX=OrchardTrade.ShelterX;p.z=g.traderZ=OrchardTrade.ShelterZ;
        g.Advance(100);Need(g.traderHp>50 && g.traderHp<55,"safe refuge recovery costs actual time");
        g=Setup();p=g.OrchardMerchant;g.traderHp=p.hp=1;
        g.enemies.Add(new Infected(995,p.x+.76f,p.z+.3f));g.Think(.05f,true);
        Need(g.traderDead&&g.traderHp==0&&!g.CanTrade&&g.TradeRemaining(0)==0,"dead merchant closes market");
        g.enemies.Clear();g.day++;g.Advance(600);At(g,OrchardTrade.X-1,OrchardTrade.Z);
        Need(g.traderDead&&!g.TraderOpen&&g.OrchardMerchant.hp==0&&g.TradeRemaining(1)==0,"no resurrection or stock exploit");
        Console.WriteLine("Merchant behavior: real infected targeting, damage, treatment, safe recovery and permanent closure passed");
    }
}

