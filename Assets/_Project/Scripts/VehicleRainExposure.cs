using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Roof still shelters a rider: broken actual glazing allows only
        // partial wind/rain ingress. No new window inventory or save fields.
        public float VehicleRainIngress
        {
            get
            {
                var v=Car;if(v==null)return 0;
                int glass=v.parts[(int)CarPart.Windows];
                float movement=Math.Min(1,Math.Abs(v.speed)/12);
                if(glass<=0)return .67f+.15f*movement;
                if(glass<=30)return .16f+.08f*movement;
                return 0;
            }
        }
        public string VehicleRainLabel=>VehicleRainIngress<=0||!Raining?null:
            Car.parts[(int)CarPart.Windows]<=0?"Rain enters broken glazing":"Rain seeps through damaged glazing";

        public string VehicleGlassFrostLabel=>VehicleGlassFrostAppearance.Weight(Car)>.30f?"Frost on glazing":null;
        bool FrostVehicleRoof(Vehicle v)
        {
            if(!v.frostRoofKnown||Distance(v.frostRoofX,v.frostRoofZ,v.x,v.z)>.35f)
            {
                v.frostRoofKnown=true;v.frostRoofX=v.x;v.frostRoofZ=v.z;
                v.frostRoofed=SoundRoofed(v.x,v.z,0)||parcels.Exists(h=>h.Contains(v.x,v.z));
            }
            return v.frostRoofed;
        }
        public const float VehicleBodyWeatherThreshold=720;
        bool BodyWeatherExposed(Vehicle v)=>!v.Ruined&&v.type!=2&&!v.running&&Math.Abs(v.speed)<.2f&&
            v.parts[(int)CarPart.Body]>60&&v.bodyWeatherDamage<16&&!FrostVehicleRoof(v);
        // Real repeated rain on a late-survival parked car, never damage
        // engines, tank or tires, never create a wreck through weather alone.
        void VehicleBodyWeatherClock(double delta)
        {
            if(delta<=0||day<14&&day*1440+minutes+delta<14*1440||!fleet.Exists(BodyWeatherExposed))return;
            double start=Math.Max(14*1440,day*1440.0+minutes+clockResidual),end=day*1440.0+minutes+clockResidual+delta;
            float rain=0;
            while(start<end-1e-7&&rain<VehicleBodyWeatherThreshold*16)
            {
                double dayStart=Math.Floor(start/1440)*1440;int d=(int)(dayStart/1440);int block=(int)((start-dayStart)/150);
                double boundary=Math.Min(end,dayStart+Math.Min(1440,(block+1)*150));
                if(boundary<=start)break;
                if(WeatherCalendar.RainBlock(d,block,CalendarOffset))rain+=(float)(boundary-start);
                start=boundary;
            }
            if(rain<=0)return;
            foreach(var v in fleet)
            {
                if(!BodyWeatherExposed(v))continue;
                v.bodyWeatherMinutes+=rain;
                while(v.bodyWeatherMinutes>=VehicleBodyWeatherThreshold&&v.bodyWeatherDamage<16&&v.parts[(int)CarPart.Body]>60)
                {
                    v.bodyWeatherMinutes-=VehicleBodyWeatherThreshold;v.parts[(int)CarPart.Body]--;v.bodyWeatherDamage++;
                }
                if(v.bodyWeatherDamage>=16||v.parts[(int)CarPart.Body]<=60)v.bodyWeatherMinutes=0;
            }
        }
        // Real elapsed calendar and weather boundaries; no arbitrary frost
        // on entry, no extra fuel, no driving or hitbox penalty.
        void VehicleGlassFrostClock(double delta)
        {
            if(delta<=0)return;
            double start=day*1440.0+minutes+clockResidual,end=start+delta;
            // Every calendar day has more than enough non-frost midday
            // minutes to clear older frost. Limit huge historical skips.
            if(delta>1440){start=end-1440;foreach(var v in fleet)v.windshieldFrost=0;}
            while(start<end-1e-7)
            {
                double dayStart=Math.Floor(start/1440)*1440;int d=(int)(dayStart/1440);double m=start-dayStart;
                int block=(int)(m/150);double boundary=Math.Min(end,dayStart+Math.Min(1440,(block+1)*150));
                if(m<330)boundary=Math.Min(boundary,dayStart+330);else if(m<450)boundary=Math.Min(boundary,dayStart+450);else if(m<1320)boundary=Math.Min(boundary,dayStart+1320);
                if(boundary<=start)break;
                float amount=(float)(boundary-start);bool rain=WeatherCalendar.RainBlock(d,block,CalendarOffset);
                bool winter=CountySeasons.Date(CalendarDay(d)).Season==CountySeason.Winter;
                float frostRate=!rain&&winter?(m<330?.026f:m<450||m>=1320?.009f:0):0;
                foreach(var v in fleet)
                {
                    if(!VehicleGlassFrostAppearance.Supports(v)){v.windshieldFrost=0;continue;}
                    float rate=v.running&&v.fuel>0?-.060f:frostRate>0&&Math.Abs(v.speed)<.2f&&!FrostVehicleRoof(v)?frostRate:rain?-.05f:-.02f;
                    v.windshieldFrost=Math.Max(0,Math.Min(1,v.windshieldFrost+amount*rate));
                }
                start=boundary;
            }
        }
    }
}
