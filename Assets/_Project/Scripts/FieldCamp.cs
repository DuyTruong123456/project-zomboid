using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public float fieldFireFuel;
        [NonSerialized] float fireCrackle;
        public bool FieldFireLit=>fieldFireFuel>.01f;
        public bool AtFieldFire=>level==0 && driver==0 && inside==null && Range(Foxglove.RingX,Foxglove.RingZ)<2.65f;
        public bool CanUseFieldFire=>AtFieldFire && !Combat && !LocalCampDanger(5);
        public string FieldFirePrompt=>!AtFieldFire?"":!CanUseFieldFire?"Campfire unsafe • clear infected":FieldFireLit?"E   Tend campfire":"E   Use campfire";
        bool LocalCampDanger(float radius)=>enemies.Exists(e=>e.hp>0 && !e.zooHealthy && e.level==level && Range(e.x,e.z)<radius);
        void RestoreFieldCamp(){if(!(fieldFireFuel>=0 && fieldFireFuel<=240))fieldFireFuel=0;fireCrackle=0;}
        void FieldFireClock(float amount)
        {
            if(!FieldFireLit || amount<=0)return;
            double end=(day-1)*1440d+minutes+clockResidual;
            for(double t=end-amount;t<end-1e-6 && fieldFireFuel>0;)
            {
                float step=(float)Math.Min(5,end-t);
                int d=1+(int)Math.Floor(Math.Max(0,t)/1440d);
                float m=(float)(Math.Max(0,t)%1440);
                bool rain=WeatherCalendar.Raining(d,m,CalendarOffset);
                fieldFireFuel=Math.Max(0,fieldFireFuel-step*(rain?3:1));t+=step;
            }
        }
        bool FieldFireWarm=>FieldFireLit && level==0 && driver==0 && Range(Foxglove.RingX,Foxglove.RingZ)<2.85f;
        void FieldFireStep(float dt)
        {
            if(!FieldFireLit || level!=0 || Range(Foxglove.RingX,Foxglove.RingZ)>30)return;
            fireCrackle-=dt;
            if(fireCrackle>0)return;
            fireCrackle=6.5f;
            // A small campfire is reassuring to a survivor but not silent in the wilderness.
            Noise(Foxglove.RingX,Foxglove.RingZ,Night?8:4,"rustle");
        }
        public string TendFieldFire(string action)
        {
            if(!CanUseFieldFire)return "Campfire unsafe • clear infected";
            if(action=="Add fuel")
            {
                if(fieldFireFuel>120)return "Fire already well fueled";
                if(!bag.Take(Item.Wood))return "Need one plank";
                fieldFireFuel=Math.Min(240,fieldFireFuel+120);ObserveNoaWaystationFuel();
                Noise(X,Z,6,"rustle");return "Campfire lit";
            }
            if(!FieldFireLit)return "Add fuel first";
            if(action=="Extinguish")
            {
                fieldFireFuel=0;Sound?.Invoke("pour",Foxglove.RingX,Foxglove.RingZ);return "Campfire out";
            }
            if(action=="Warm up")
            {
                if(fieldFireFuel<45)return "Need more campfire fuel";
                if(wetness<15 && chill<25)return "Already warm and dry";
                Advance(WeatherCareMinutes);wetness=Math.Max(0,wetness-22);chill=Math.Max(0,chill-23);return "Warmed by campfire";
            }
            if(action is "Cook fish" or "Cook game")
            {
                bool gameMeat=action=="Cook game";var raw=gameMeat?Item.Venison:Item.Fish;
                int duration=CookingMinutes(gameMeat?15:12);
                if(fieldFireFuel<duration*3)return "Need more campfire fuel";
                if(bag.Count(raw)<1)return gameMeat?"Need raw venison":"Need raw fish";
                if(bag.FreshPerishableCount(raw,MealNow+duration)<1)return gameMeat?"Need venison fresh enough to cook":"Need fish fresh enough to cook";
                var after=bag.Copy();
                if(!after.TakeFreshPerishable(raw,MealNow+duration)||!after.AddMeal(MealNow+720+duration))return "Pack full";
                bag.Apply(after);
                Advance(duration);GainCookingPractice();Noise(X,Z,3,"rustle");return gameMeat?"Cooked venison meal":"Cooked fish meal";
            }
            return "Unknown campfire action";
        }
        bool TentRestSafe=>!Combat && !LocalCampDanger(8) && bleeding==0 && grab<=0;
        public bool ForestRestWork=>ForestBusy && (forestTask==ForestGoods.RestTask || forestTask==ForestGoods.RestTask+1);
        int TentRestNear()
        {
            if(Math.Abs(X-Foxglove.TentX)<.86f&&Math.Abs(Z-Foxglove.TentZ)<1.03f)return ForestGoods.RestTask;
            if(Math.Abs(X-Foxglove.Tent2X)<.86f&&Math.Abs(Z-Foxglove.Tent2Z)<1.03f)return ForestGoods.RestTask+1;
            return 0;
        }
        bool RestSupplies=>hunger+pressure*75*hungerPerHour/60<95 && thirst+pressure*75*thirstPerHour/60<95;
        string TentRestPrompt=>!TentRestSafe?"Tent unsafe • clear infected and wounds":!RestSupplies?"Eat and drink before resting":fatigue<20?"Already rested":"E   Rest in tent";
        void CompleteTentRest()
        {
            if(!TentRestSafe || !RestSupplies)return;
            float before=fatigue;AdvanceStressRest(55);
            float gain=wetness>=50 || chill>=50?14:25;
            fatigue=Math.Max(0,fatigue-gain);Energy=1;
            ObserveNoaWaystationRest(before);Tell("Rested at Foxglove");
        }
    }
}

