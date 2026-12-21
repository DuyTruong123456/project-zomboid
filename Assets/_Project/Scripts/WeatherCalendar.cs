using System;
using System.Collections.Generic;
namespace Greywood
{
    public readonly struct WeatherPeriod
    {
        public readonly long Start,End;
        public readonly bool Rain;
        public WeatherPeriod(long start,long end,bool rain){Start=start;End=end;Rain=rain;}
        public int StartDay=>1+(int)(Start/1440);
        public int EndDay=>1+(int)(End/1440);
        public int StartMinute=>(int)(Start%1440);
        public int EndMinute=>(int)(End%1440);
    }
    public static class WeatherCalendar
    {
        public const int BlockMinutes=150,DayMinutes=1440,OutlookMinutes=360;
        // Original wet windows are always retained, including the first
        // fourteen survival days in late summer and every later summer.
        internal static bool LegacyRainBlock(int day,int block)=>((long)day*7+block)%4==2;
        public static bool RainBlock(int day,int block,int calendarOffset=0)=>LegacyRainBlock(day,block)||
            block>=0&&block<10&&CountySeasons.ExtraRainBlock(day,calendarOffset)==block;
        public static bool Raining(int day,float minute,int calendarOffset=0)=>RainBlock(day,(int)(minute/BlockMinutes),calendarOffset);
        public static List<WeatherPeriod> Outlook(int day,float minute,int calendarOffset=0)
        {
            long start=(Math.Max(1,(long)day)-1)*DayMinutes+Math.Max(0,Math.Min(DayMinutes-1,(int)minute));
            long end=start+OutlookMinutes,t=start;
            var periods=new List<WeatherPeriod>();
            while(t<end)
            {
                long dayStart=t/DayMinutes*DayMinutes;
                int d=1+(int)(dayStart/DayMinutes),block=(int)((t-dayStart)/BlockMinutes);
                long boundary=Math.Min(end,dayStart+Math.Min(DayMinutes,(block+1)*BlockMinutes));
                bool rain=RainBlock(d,block,calendarOffset);
                // Merge adjacent identical parts of the calendar into readable
                // periods instead of implying a weather change at every block.
                if(periods.Count>0&&periods[periods.Count-1].Rain==rain)
                    periods[periods.Count-1]=new WeatherPeriod(periods[periods.Count-1].Start,boundary,rain);
                else periods.Add(new WeatherPeriod(t,boundary,rain));
                t=boundary;
            }
            return periods;
        }
    }
    public enum WeatherRadioSource { None, RepairedTransmitter, LocalReceiver }
    public sealed partial class Expedition
    {
        public WeatherRadioSource WeatherRadio
        {
            get
            {
                if(health<=0)return WeatherRadioSource.None;
                if(transmitted)return WeatherRadioSource.RepairedTransmitter;
                if(driver!=0||boarding!=0||climb>0||inside==null||inside.Level!=level||!inside.Contains(X,Z)||!inside.Power)return WeatherRadioSource.None;
                foreach(var o in inside.items)
                {
                    // A battery lure is only a noise distraction, not a powered
                    // receiving channel. Reserved mission consoles retain their own actions.
                    if(o.kind!=Fixture.Radio||o.label!=null&&o.label!="Weather receiver"||
                        !o.state.on||o.state.broken||o.state.removed||Range(o.X,o.Z)>2||
                        !inside.Sight(X,Z,o.X,o.Z))continue;
                    return WeatherRadioSource.LocalReceiver;
                }
                return WeatherRadioSource.None;
            }
        }
        public bool WeatherPondKnown=>visited?.Contains(Reedwater.PondVisit)==true;
        public bool TryWeatherOutlook(out List<WeatherPeriod> periods)
        {
            if(WeatherRadio==WeatherRadioSource.None){periods=new List<WeatherPeriod>();return false;}
            periods=WeatherCalendar.Outlook(day,minutes,CalendarOffset);return true;
        }
    }
}
