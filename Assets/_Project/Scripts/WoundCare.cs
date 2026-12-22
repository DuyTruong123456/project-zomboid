using System;

namespace Greywood
{
    [Flags] public enum DressingRegion { None=0, Upper=1, Lower=2 }
    public static class PlayerDressingAppearance
    {
        public const int MaxIndices=4800;
        public static DressingRegion Regions(Expedition game)
        {
            if(game==null||!(game.dressing>0)||!(game.woundLoad>0)||game.health<=0)return DressingRegion.None;
            var regions=DressingRegion.None;
            if(game.upperWound>.01f)regions|=DressingRegion.Upper;
            if(game.legWound>.01f)regions|=DressingRegion.Lower;
            return regions;
        }
        public static int Fabric(Expedition game)=>(game.dressing<35?1:0)+(game.wetness>=60?2:0);
    }
    public sealed partial class Expedition
    {
        // Fictional world balance: wound condition is independent of health or
        // the cordon dose. It measures accumulating stress on untreated injuries.
        public float woundLoad,dressing;
        // The existing wound load remains authoritative. Only new confirmed
        // contacts acquire a region; old saves can retain unlocalized wounds.
        public float legWound,upperWound;
        public float LegMobility=>1-Math.Min(.12f,Math.Max(0,legWound)*.004f);
        public float UnlocalizedWound=>Math.Max(0,woundLoad-legWound-upperWound);
        void NormalizeWoundRegions()
        {
            legWound=ValidPercent(legWound);upperWound=ValidPercent(upperWound);
            float sum=legWound+upperWound;
            if(sum>woundLoad&&sum>0){float f=woundLoad/sum;legWound*=f;upperWound*=f;}
        }
        void ScaleWoundRegions(float before)
        {
            if(before<=0||woundLoad<=0){legWound=upperWound=0;return;}
            float k=woundLoad/before;
            legWound*=k;upperWound*=k;NormalizeWoundRegions();
        }
        public string WoundState=>woundLoad<1?"Clear":woundLoad<35?"Minor wound":woundLoad<55?"Irritated":woundLoad<80?"Feverish":"Severe fever";
        public float WoundRecovery=>1-Math.Max(0,woundLoad-38)*.006f;
        void MarkWound(Infected source,int armor)
        {
            float amount=22+(source.brute?7:0)+(source.variant==InfectedVariant.Wader?4:0)-armor*1.2f;
            NormalizeWoundRegions();float before=woundLoad;
            woundLoad=Math.Min(100,woundLoad+Math.Max(10,amount));
            // The actual crawling attack catches an ankle. Upright attacks
            // are recorded as upper-body contact, not invented limb precision.
            float added=woundLoad-before;
            if(source.crawler)legWound+=added;else upperWound+=added;
            NormalizeWoundRegions();
            StressFromActualWound(amount);
            dressing=0;
        }
        void WoundClock(float minutesPassed)
        {
            if(minutesPassed<=0 || woundLoad<=0 && dressing<=0)return;
            for(float left=minutesPassed;left>.0001f;)
            {
                float n=Math.Min(left,5);left-=n;
                if(woundLoad>0)
                {
                    float wet=wetness>=60?.075f:0;
                    bool sheltered=RainCover;
                    float growth=bleeding>0?.115f+.02f*Math.Min(3,bleeding)+wet:
                        dressing>0?(sheltered?-.26f:-.14f)+wet:
                        woundLoad<35?(sheltered?-.10f:-.035f)+wet:
                        (sheltered?-.03f:.045f)+wet;
                    float before=woundLoad;
                    woundLoad=Math.Max(0,Math.Min(100,woundLoad+n*growth));
                    ScaleWoundRegions(before);
                    if(woundLoad>=55)
                    {
                        fatigue=Math.Min(100,fatigue+n*(woundLoad-50)*.002f);
                        if(!BabyMode)thirst=Math.Min(100,thirst+n*.025f);
                    }
                    if(woundLoad>=90)
                        health=Math.Max(0,health-n*.025f);
                }
                dressing=Math.Max(0,dressing-n*(wetness>=60?2:1));
            }
        }
        void WoundCare(Item item)
        {
            float before=woundLoad;
            if(item==Item.Bandage)
            {
                woundLoad=Math.Max(0,woundLoad-6-CareBonus*2);dressing=woundLoad>0?100:0;
            }
            else if(item==Item.Antiseptic)
            {
                woundLoad=Math.Max(0,woundLoad-48-CareBonus*3);dressing=woundLoad>0?120:0;
            }
            else if(item==Item.Kit){woundLoad=0;dressing=0;}
            ScaleWoundRegions(before);
        }
        internal void RestoreWounds()
        {
            woundLoad=ValidPercent(woundLoad);NormalizeWoundRegions();
            dressing=float.IsNaN(dressing)||dressing<0?0:Math.Min(120,dressing);
        }
        public string InfirmaryCare(Installation s)
        {
            if(s==null || s.kind!=Facility.Infirmary || !s.Ready || !Current.sites.Contains(s) ||
               !Current.claimed || !AtCamp || level!=0 || Combat)return "Return to a safe infirmary";
            if(bleeding<=0 && woundLoad<1 && health>=100)return "No treatment needed";
            if(Current.water<=0 || !Pay(Item.Bandage,1))return "Need a bandage and 1 L clean water";
            bool meaningful=bleeding>0||woundLoad>=12||health<=75;
            Current.water--;bleeding=0;
            // One action consumes a single unit of supplies and ten game minutes.
            float before=woundLoad;woundLoad=Math.Max(0,woundLoad-40-CareBonus*3);ScaleWoundRegions(before);dressing=woundLoad>0?120:0;
            health=Math.Min(100,health+15);Advance(10);
            if(meaningful)GainSkill(PlayerSkill.Care,2);
            return "Infirmary treatment complete";
        }
    }
}
