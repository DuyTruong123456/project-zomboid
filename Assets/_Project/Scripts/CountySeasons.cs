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
        static uint Hash(int day)
        {
            unchecked{uint x=(uint)day+0x5c9f31bdu;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);}
        }
        internal static int ExtraRainBlock(int day)
        {
            var d=Date(day);
            if(d.Season==CountySeason.Summer)return -1;
            // Modest seasonal variety, ramping into autumn and out of
            // spring. Never remove the legacy rain windows needed by events,
            // and add at most one block, retaining several dry travel windows.
            float chance=d.Season switch {
                CountySeason.Autumn=>.50f*(d.DayOfYear-243)/91f,
                CountySeason.Winter=>.50f,
                CountySeason.Spring=>.50f*(1-(d.DayOfYear-59)/92f),_=>0};
            uint h=Hash(day);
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
    public sealed partial class Expedition
    {
        public CountyDate CalendarDate=>CountySeasons.Date(day);
        public string CalendarSeason=>CalendarDate.Season.ToString();
    }
}
