using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public int traderTrust,traderTradeTrustDay,traderAidTrustDay;
        public bool traderReliefDone;
        public string TraderTrustLabel=>traderTrust switch {0=>"Wary",1=>"Familiar",2=>"Trusted",_=>"Ally"};
        public int TradeCost(int id)=>id<0||id>=OrchardTrade.Offers.Length?0:
            id==0&&traderReliefDone?1:OrchardTrade.Offers[id].cost;
        public bool CanDeliverTraderRelief=>CanTrade && traderTrust>=1 && !traderReliefDone;
        void GainTraderTrust()
        {
            if(traderDead || traderTrust>=3)return;
            traderTrust++;
            LogEntry("Rowan trust • "+TraderTrustLabel);
        }
        void TrustFromTrade()
        {
            if(traderTradeTrustDay==day)return;
            traderTradeTrustDay=day;GainTraderTrust();
        }
        void TrustFromAid()
        {
            if(traderAidTrustDay==day)return;
            traderAidTrustDay=day;GainTraderTrust();
        }
        // Use the same atomic inventory staging as the daily barter offers.
        Pack TradePack()=>new Pack{limit=bag.limit,ids=(int[])bag.ids.Clone(),counts=(int[])bag.counts.Clone(),wear=(int[])bag.wear.Clone()};
        void CommitTrade(Pack after)
        {bag.ids=after.ids;bag.counts=after.counts;bag.wear=after.wear;}
        public string DeliverTraderRelief()
        {
            if(traderReliefDone)return "Relief already delivered";
            if(!CanTrade)return "Rowan is not trading right now";
            if(traderTrust<1)return "Build trust by trading or helping Rowan";
            if(bag.Count(Item.Water)<2||bag.Count(Item.Bandage)<1)return "Need 2 clean water and 1 bandage";
            var after=TradePack();
            if(!after.Take(Item.Water,2)||!after.Take(Item.Bandage)||!after.Add(Item.Fuel,1))return "Pack full";
            CommitTrade(after);
            traderReliefDone=true;traderTrust=Math.Max(traderTrust,2);
            GainTraderTrust();
            Milestone("Rowan has relief supplies • spare fuel and a lasting food barter discount");
            Noise(X,Z,3,"rustle");Tell("Relief delivered");
            return "Relief delivered";
        }
        void RestoreTraderTrust()
        {
            traderTrust=Math.Max(0,Math.Min(3,traderTrust));
            if(traderReliefDone)traderTrust=Math.Max(2,traderTrust);
            if(traderTradeTrustDay<0||traderTradeTrustDay>day)traderTradeTrustDay=0;
            if(traderAidTrustDay<0||traderAidTrustDay>day)traderAidTrustDay=0;
        }
    }
}
