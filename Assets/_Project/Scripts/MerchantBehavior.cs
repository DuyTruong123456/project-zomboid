using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public float traderHp=100;
        public bool traderDead;
        public bool MerchantCanBeHunted=>traderKnown && trader!=null && !traderDead && trader.hp>0 && level==0;
        public bool NearMerchant=>trader!=null && level==0 && inside==null && Range(trader.x,trader.z)<2.6f && Clear(X,Z,trader.x,trader.z);
        public bool CanAidMerchant=>NearMerchant && !traderDead && traderHp<85 && !Combat && !TradeDanger(trader.x,trader.z);
        public string AidMerchant()
        {
            if(!CanAidMerchant)return "Rowan cannot accept help now";
            if(!bag.Take(Item.Bandage))return "Need a bandage";
            traderHp=Math.Min(100,traderHp+35);trader.hp=traderHp;
            GainSkill(PlayerSkill.Care,1);TrustFromAid();Tell("Rowan treated");return "Rowan treated";
        }
        void HurtMerchant(float damage)
        {
            if(trader==null||traderDead)return;
            traderHp=Math.Max(0,traderHp-damage);trader.hp=traderHp;trader.hurt=.34f;traderAlert=8;
            if(traderHp>0)return;
            traderDead=true;trader.team=false;CheckHenReport();LogEntry("Rowan was lost at Orchard house");Tell("Rowan has died");
        }
        float MerchantClearance(float a,float b)
        {
            float gap=20;
            foreach(var e in enemies)
                if(e.level==0 && e.hp>0 && !e.zooHealthy)
                    gap=Math.Min(gap,Distance(a,b,e.x,e.z));
            return gap;
        }
        (float x,float z) MerchantRefuge()
        {
            float x=OrchardTrade.ShelterX,z=OrchardTrade.ShelterZ;
            float safe=MerchantClearance(x,z);
            if(safe>6 && Free(x,z))return (x,z);
            float best=-100;
            // Prefer an open road away from a blocker, rather than stopping on a fixed waypoint.
            for(int i=0;i<16;i++)
            {
                float a=i*.3926991f;
                float tx=OrchardTrade.X+8.6f*(float)Math.Cos(a),tz=OrchardTrade.Z+8.6f*(float)Math.Sin(a);
                if(!Free(tx,tz)||!Clear(trader.x,trader.z,tx,tz,movement:true,padding:.27f))continue;
                float score=MerchantClearance(tx,tz)-.25f*trader.Gap(tx,tz);
                if(score>best){best=score;x=tx;z=tz;}
            }
            return (x,z);
        }
        void MerchantClock(float amount)
        {
            if(!traderInitialized || traderDead || traderHp>=100 || traderAlert>0 ||
               Distance(traderX,traderZ,OrchardTrade.X,OrchardTrade.Z)<6 ||
               MerchantClearance(traderX,traderZ)<8)return;
            traderHp=Math.Min(100,traderHp+amount*.22f);if(trader!=null)trader.hp=traderHp;
        }
    }
}

