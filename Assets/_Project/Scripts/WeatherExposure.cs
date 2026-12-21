using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public float wetness, chill;
        public string WetState=>wetness<15?"Dry":wetness<55?"Damp":"Soaked";
        public string ChillState=>chill<35?"Comfortable":chill<65?"Cold":"Shivering";
        public float WeatherRecovery=>1-Math.Max(0,chill-25)*.0055f;

        public bool RainCover
        {
            get
            {
                if(driver!=0 || level!=0 || inside!=null || Home || Foxglove.Cover(X,Z))return true;
                // Only the physical tarp blocks rain, not the entire turnout.
                if(Math.Abs(X-Rainbreak.X)<2.18f && Math.Abs(Z-Rainbreak.Z)<5 && ByKey(Rainbreak.Lodge) is Parcel lodge)
                {
                    float dz=lodge.z-lodge.d-Z;
                    if(dz>.08f && dz<2.51f)return true;
                }
                return false;
            }
        }
        internal void RestoreWeather()
        {
            wetness=ValidPercent(wetness);chill=ValidPercent(chill);RestoreGarmentWear();
        }
        static float ValidPercent(float v)=>float.IsNaN(v)||v<0?0:Math.Min(100,v);

        bool HotHearth()
        {
            if(level!=0 || driver!=0 || wetness<.01f && chill<.01f)return false;
            if(FieldFireWarm)return true;
            bool Near(Settlement b)
            {
                if(!b.claimed || Range(b.X,b.Z)>18)return false;
                foreach(var s in b.sites)
                    if(s.kind==Facility.Hearth && s.Ready && s.processing>.02f && Range(s.X,s.Z)<=2.5f)return true;
                return false;
            }
            if(Near(camp))return true;
            foreach(var b in outposts)if(Near(b))return true;
            return false;
        }

        void WeatherExposure(float amount)
        {
            if(amount<=0)return;
            bool cover=RainCover, wading=ShoreWading&&driver==0, hot=HotHearth();
            float cabin=VehicleRainIngress;

            // The weather schedule changes in 150-minute blocks; sampling at the start of
            // each short interval also works when resting over a weather or midnight boundary.
            double end=(day-1)*1440d+minutes+clockResidual;
            for(double t=end-amount;t<end-1e-6;)
            {
                double now=Math.Max(0,t),dayStart=Math.Floor(now/1440d)*1440d;
                int d=1+(int)(dayStart/1440d);
                float m=(float)(now-dayStart);int block=(int)((now-dayStart)/WeatherCalendar.BlockMinutes);
                // Land exactly on real rain and midnight boundaries even
                // during a long unclaimed-camp time skip.
                double boundary=dayStart+Math.Min(1440,(block+1)*WeatherCalendar.BlockMinutes);
                float step=(float)Math.Min(5,Math.Min(end-t,Math.Max(.000001,boundary-t)));
                bool rain=WeatherCalendar.RainBlock(d,block), night=m<300 || m>=1140;
                float coat=GarmentProtection(1),boots=GarmentProtection(3);
                float ingress=rain?cabin:0;
                float wetRate=wading?1.28f-.42f*boots:rain&&!cover?.65f-.36f*coat:ingress>0?ingress*(.65f-.36f*coat)-.10f*(1-ingress):hot?-1.2f:cover?-.49f:night?-.095f:-.26f;
                wetness=ValidPercent(wetness+step*wetRate);
                float effect=.35f+wetness*.011f;
                float chillRate=hot?-.95f:ingress>0?(wetness>=35?effect*(1-.46f*coat)*ingress:0)-.46f*(1-ingress):cover&&!wading?-.46f:
                    wetness>=35 && (night || rain || wading)?effect*(1-.46f*coat)-(night?0:.20f):
                    -.24f;
                // Gradual cool-season outdoor chill, especially at night.
                // Warm shelters, intact vehicle roofs and coats retain their
                // existing protection. No freezing or new damage/route rule.
                if(!hot&&!cover&&driver==0)
                    chillRate+=CountySeasons.ColdLoad(d)*(night?.42f:.20f)*(1-.55f*coat);
                chill=ValidPercent(chill+step*chillRate);
                if(chill>=70)fatigue=Math.Min(100,fatigue+step*(chill-65)*.0025f);
                GarmentWeatherWear(ingress>0?step*ingress:step,rain&&(!cover||ingress>0),wading);
                t+=step;
            }
        }
        public string DryAtHearth(Installation s)
        {
            if(s==null || s.kind!=Facility.Hearth || !s.Ready || !Current.sites.Contains(s) ||
               !Current.claimed || !AtCamp || level!=0 || Combat)return "Return to a safe camp stove";
            if(wetness<15 && chill<35)return "Clothes are already dry";
            bool lit=s.processing>.02f;
            if(!lit && !Pay(Item.Wood,1))return "Need one plank to light the stove";
            Advance(WeatherCareMinutes);
            wetness=Math.Max(0,wetness-57);
            chill=Math.Max(0,chill-55);
            Sound?.Invoke("rustle",s.X,s.Z);
            return "Dried and warmed up";
        }
    }
}
