using System;

namespace Greywood
{
    public static class OrchardTrade
    {
        public const int House=4;
        public const float X=-43.5f,Z=-68.8f,ShelterX=-43.5f,ShelterZ=-76.8f,TableX=-40.8f,TableZ=-69.2f;
        public readonly struct Offer
        {
            public readonly Item give,get; public readonly int cost,count;
            public Offer(Item give,int cost,Item get,int count){this.give=give;this.cost=cost;this.get=get;this.count=count;}
        }
        public static readonly Offer[] Offers={
            new(Item.Parts,2,Item.Food,1),new(Item.Wood,1,Item.Water,1),
            new(Item.Fuel,1,Item.Bandage,2),new(Item.Fish,2,Item.Parts,1)
        };
        public static readonly Block[] Blocks={
            new(TableX,TableZ,1.9f,.85f),new(TableX+1.35f,TableZ+.3f,.75f,.7f),
            new(-54,-64,.55f,.55f),new(-54,-60,.55f,.55f),new(-54,-56,.55f,.55f)
        };
    }
    public sealed partial class Expedition
    {
        public bool traderKnown,traderInitialized;
        public int tradeDay,tradeMask;
        public float traderX,traderZ,traderAlert;
        [NonSerialized] Resident trader;
        public Resident OrchardMerchant=>trader;
        public int TradeRemaining(int id)=>!traderDead && id>=0 && id<OrchardTrade.Offers.Length && (tradeDay!=day || (tradeMask&(1<<id))==0)?1:0;
        public bool TradeHours=>minutes>=420 && minutes<1080 && !Raining;
        bool TradeDanger(float x,float z)=>enemies.Exists(e=>e.level==0 && e.hp>0 && !e.zooHealthy &&
            Distance(x,z,e.x,e.z)<(e.intent==Intent.Hunt?10:6.5f) && Clear(x,z,e.x,e.z));
        bool AtStall=>level==0 && inside==null && Range(OrchardTrade.X,OrchardTrade.Z)<3.2f;
        public bool TraderOpen=>trader!=null && traderInitialized && !traderDead && traderHp>=50 && TradeHours && traderAlert<=0 &&
            trader.Gap(OrchardTrade.X,OrchardTrade.Z)<.65f && !TradeDanger(trader.x,trader.z);
        public bool CanTrade=>AtStall && TraderOpen && Range(trader.x,trader.z)<2.6f && Clear(X,Z,trader.x,trader.z) && !Combat;
        public string TradePrompt=>!AtStall && !NearMerchant?"":traderDead?"Orchard swap abandoned":CanTrade?"E   Barter with Rowan":
            CanAidMerchant?"E   Help wounded Rowan":traderHp<50?"Rowan is recovering":!TradeHours?"Stall closed • 7 AM–6 PM, dry weather":
            traderAlert>0||TradeDanger(OrchardTrade.X,OrchardTrade.Z)?"Rowan is keeping clear of infected":"Rowan is on the way";
        void RestoreTrader()
        {
            tradeMask&=15;RestoreTraderTrust();
            if(traderDead)traderHp=0;else if(!(traderHp>0 && traderHp<=100))traderHp=100;
            if(tradeDay!=day){tradeDay=day;tradeMask=0;}
            if(!traderInitialized||!(Distance(traderX,traderZ,OrchardTrade.X,OrchardTrade.Z)<12)){traderInitialized=false;traderX=OrchardTrade.ShelterX;traderZ=OrchardTrade.ShelterZ;}
            traderAlert=Math.Max(0,Math.Min(8,traderAlert));trader=null;
            if(level!=0)return;
            bool Blocked(float x,float z){foreach(var b in OrchardTrade.Blocks)if(b.Overlaps(x,z))return true;return false;}
            var car=Car;
            if(!Blocked(X,Z)&&(car==null||!Blocked(car.x,car.z)))return;
            float sx=X,sz=Z;
            for(float r=.65f;r<8;r+=.35f)for(int n=0;n<20;n++)
            {
                double a=n*Math.PI*.1;float x=sx+r*(float)Math.Cos(a),z=sz+r*(float)Math.Sin(a);
                if(Blocked(x,z)||!Free(x,z))continue;
                X=CameraX=x;Z=CameraZ=z;if(car!=null){car.x=x;car.z=z;car.speed=0;}
                Plant();Refresh(true);return;
            }
        }
        void TradeBlocks()
        {
            if(level==0 && Range(OrchardTrade.X,OrchardTrade.Z)<48)obstacles.AddRange(OrchardTrade.Blocks);
        }
        void TradeTravel(float dt)
        {
            if(level!=0 || Range(OrchardTrade.X,OrchardTrade.Z)>40)return;
            if(!traderKnown && Range(OrchardTrade.X,OrchardTrade.Z)<8)
            {traderKnown=true;LogEntry("Rowan trades at Orchard house in dry daylight");}
            if(trader==null)
            {
                if(!traderInitialized)
                {
                    bool ready=TradeHours && Range(OrchardTrade.X,OrchardTrade.Z)>12 && !TradeDanger(OrchardTrade.X,OrchardTrade.Z);
                    traderX=ready?OrchardTrade.X:OrchardTrade.ShelterX;
                    traderZ=ready?OrchardTrade.Z:OrchardTrade.ShelterZ;
                    traderInitialized=true;
                }
                trader=new Resident{id=6,x=traderX,z=traderZ,armed=false,faceX=0,faceZ=-1,hp=traderHp};
            }
            if(traderDead)return;
            trader.hurt=Math.Max(0,trader.hurt-dt);
            bool threat=TradeDanger(trader.x,trader.z)||TradeDanger(OrchardTrade.X,OrchardTrade.Z);
            traderAlert=threat?8:Math.Max(0,traderAlert-dt);
            bool flee=traderAlert>0,close=!TradeHours||flee||traderHp<50;
            var (tx,tz)=close?MerchantRefuge():(OrchardTrade.X,OrchardTrade.Z);
            // An unarmed merchant leaves the exposed stall; they are not a recruit or camp worker.
            trader.team=flee;trader.order=Order.Follow;
            if(trader.Gap(tx,tz)>.33f)
            {
                trader.faceX=tx-trader.x;trader.faceZ=tz-trader.z;
                Walk(trader,tx,tz,dt,.33f);
            }
            else if(!close && Range(trader.x,trader.z)<5){trader.faceX=X-trader.x;trader.faceZ=Z-trader.z;}
            traderX=trader.x;traderZ=trader.z;
        }
        public string Exchange(int id)
        {
            const string unavailable="Rowan is not trading right now";
            if(!CanTrade)return unavailable;
            if(id<0||id>=OrchardTrade.Offers.Length)return "Unknown offer";
            if(TradeRemaining(id)==0)return "Sold out today";
            var offer=OrchardTrade.Offers[id];
            int cost=TradeCost(id);
            if(bag.Count(offer.give)<cost)return "Not enough supplies";
            if(Pack.Perishable(offer.give)&&bag.FreshPerishableCount(offer.give,MealNow)<cost)return offer.give==Item.Fish?"Rowan needs fresh fish":"Rowan needs fresh food";
            // Stage the trade in a private copy first; failed trades do not reorder or lose items.
            var after=TradePack();
            if(!(Pack.Perishable(offer.give)?after.TakeFreshPerishable(offer.give,MealNow,cost):after.Take(offer.give,cost))||!after.Add(offer.get,offer.count))return "Pack full";
            CommitTrade(after);
            if(tradeDay!=day){tradeDay=day;tradeMask=0;}
            tradeMask|=1<<id;TrustFromTrade();Noise(X,Z,3,"rustle");Tell("Trade complete");return "Trade complete";
        }
    }
}

