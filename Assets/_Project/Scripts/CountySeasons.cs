using System;
namespace Greywood
{
    public enum CountySeason { Summer, Autumn, Winter, Spring }
    public readonly struct CountyDate
    {
        public readonly int Year,Month,Day,DayOfYear;
        public CountyDate(int year,int month,int day,int dayOfYear)
        {Year=year;Month=month;Day=day;DayOfYear=dayOfYear;}
        public CountySeason Season=>Month is >=6 and <=8?CountySeason.Summer:
            Month is >=9 and <=11?CountySeason.Autumn:Month==12||Month<=2?CountySeason.Winter:CountySeason.Spring;
        public string Numeric=>$"{Day:00}/{Month:00}";
    }
    public static class CountySeasons
    {
        // Fictional local calendar: day one is 18 August, Year 1. A
        // fixed 365-day year avoids dependence on device clock/time zone.
        // Existing saves already persist the only source of truth: survival day.
        const int StartDayOfYear=229;
        public const int WinterStartOffset=136,AutumnStartOffset=14,SpringStartOffset=226;
        public static int OffsetDay(int day,int offset)=> (int)Math.Min(int.MaxValue,(long)Math.Max(1,day)+Math.Max(0,Math.Min(364,offset)));
        static readonly int[] MonthDays={31,28,31,30,31,30,31,31,30,31,30,31};
        public static CountyDate Date(int day)
        {
            long elapsed=(long)Math.Max(1,day)-1+StartDayOfYear;
            int year=1+(int)(elapsed/365),d=(int)(elapsed%365),left=d,month=0;
            while(left>=MonthDays[month]){left-=MonthDays[month];month++;}
            return new CountyDate(year,month+1,left+1,d);
        }
        public static float ColdLoad(int day)
        {
            var d=Date(day);float phase;
            switch(d.Season)
            {
                case CountySeason.Autumn:return .8f*(d.DayOfYear-243)/91f;
                case CountySeason.Winter:
                    phase=(d.DayOfYear>=334?d.DayOfYear-334:d.DayOfYear+31)/90f;
                    return .8f+.2f*(float)Math.Sin(phase*Math.PI);
                case CountySeason.Spring:return .8f*(1-(d.DayOfYear-59)/92f);
                default:return 0;
            }
        }
        // Fictional crop balance. All eight authored seeds remain viable in
        // winter, but hardy roots and leafy crops outperform warm-season crops.
        public static float GardenGrowthRate(int day,int seed)
        {
            float winterRate=seed switch { 0=>.78f,1=>.82f,2=>.52f,3=>.75f,4=>.50f,5=>.86f,6=>.67f,7=>.61f,_=>1f };
            return 1-(1-winterRate)*ColdLoad(day);
        }
        public static float GardenMoistureRate(int day)=>1-.15f*ColdLoad(day);
        public static string GardenCropProfile(int seed)=>seed switch
        {
            0 or 1 or 3 or 5=>"Cold-tolerant crop",
            2 or 4=>"Warm-season crop",
            _=>"Temperate crop"
        };
        static uint Hash(int day)
        {
            unchecked{uint x=(uint)day+0x5c9f31bdu;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);}
        }
        internal static int ExtraRainBlock(int day,int calendarOffset=0)
        {
            int calendarDay=OffsetDay(day,calendarOffset);var d=Date(calendarDay);
            if(d.Season==CountySeason.Summer)return -1;
            // Modest seasonal variety, ramping into autumn and out of
            // spring. Never remove the legacy rain windows needed by events,
            // and add at most one block, retaining several dry travel windows.
            float chance=d.Season switch {
                CountySeason.Autumn=>.50f*(d.DayOfYear-243)/91f,
                CountySeason.Winter=>.50f,
                CountySeason.Spring=>.50f*(1-(d.DayOfYear-59)/92f),_=>0};
            uint h=Hash(calendarDay);
            if((h&65535)/65535f>=chance)return -1;
            int start=(int)((h>>16)%10);
            for(int i=0;i<10;i++)
            {
                int b=(start+i)%10;
                if(!WeatherCalendar.LegacyRainBlock(day,b))return b;
            }
            return -1;
        }
    }
    public enum GroundFrost { None, Light, Heavy }
    public static class CountyFrostAppearance
    {
        // Derived from the actual persistent calendar and dry dawn weather.
        // No system clock, arbitrary particles, new colliders or gameplay damage.
        public static GroundFrost Condition(Expedition g)
        {
            if(g==null||g.CalendarDate.Season!=CountySeason.Winter||g.Raining)return GroundFrost.None;
            float m=g.minutes;
            if(m<0||m>=1440)return GroundFrost.None;
            if(m<330)return GroundFrost.Heavy;
            return m<450||m>=1320?GroundFrost.Light:GroundFrost.None;
        }
        public static string Map(GroundFrost frost)=>frost switch {
            GroundFrost.Light=>"leafy_grass_frost_light",GroundFrost.Heavy=>"leafy_grass_frost_heavy",_=>"leafy_grass"};
    }
    public sealed partial class Expedition
    {
        // Challenge changes only calendar climate; all mission, resource,
        // electricity and survival deadlines continue to use original day.
        public int CalendarOffset=>ArrivalClimates.Offset(ArrivalClimatePreset);
        public int CalendarDay(int survivalDay)=>CountySeasons.OffsetDay(survivalDay,CalendarOffset);
        public CountyDate CalendarDate
        {
            get{var d=CountySeasons.Date(CalendarDay(day));int initial=CountySeasons.Date(CalendarDay(1)).Year;return initial==1?d:new CountyDate(d.Year-initial+1,d.Month,d.Day,d.DayOfYear);}
        }
        public string CalendarSeason=>CalendarDate.Season.ToString();
        // A living resident deliberately reduces normal walking speed on
        // actual heavy frost. No slipping damage, route/role change or new
        // state. Use the actor's own location, never the player's surface.
        public float ResidentFrostGrip(Resident actor)
        {
            if(actor==null||actor.level!=0||actor.stair.InFlight||actor.ride.Seated||
               CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy||County.StreetDistance(actor.x,actor.z)<3.91f||
               Reedwater.Pier(actor.x,actor.z)||PondWet(actor.x,actor.z)||PondMud(actor.x,actor.z)||SoundRoofed(actor.x,actor.z,0))return 1;
            return .91f;
        }
        public float InfectedFrostGrip(Infected actor)
        {
            if(actor==null||actor.level!=0||actor.stair.Active||actor.wildDeer||actor.zooAnimal!=0||actor.variant is InfectedVariant.Wader or InfectedVariant.MireCrawler||
               CountyFrostAppearance.Condition(this)!=GroundFrost.Heavy||County.StreetDistance(actor.x,actor.z)<3.91f||
               Reedwater.Pier(actor.x,actor.z)||PondWet(actor.x,actor.z)||PondMud(actor.x,actor.z)||SoundRoofed(actor.x,actor.z,0))return 1;
            return actor.crawler?.96f:actor.runner?.85f:actor.brute?.93f:.90f;
        }
        public float GardenForecastHours(Installation site,int seed)
        {
            if(site==null||(uint)seed>=Seed.All.Length)return 0;
            var def=Seed.All[seed];
            float remaining=site.crop<0?1:Math.Max(0,1-site.growth);
            return remaining*def.hours/(CountySeasons.GardenGrowthRate(CalendarDay(day),seed)*(site.soil<def.soil?.45f:1));
        }
    }
}
