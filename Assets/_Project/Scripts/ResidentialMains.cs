using System;
namespace Greywood
{
    // One damaged residential feeder, not a universal utility shutdown. County
    // story buildings and settlement generators retain their authored circuits.
    public static class ResidentialMains
    {
        public const int FirstOutageDay=15;
        const double MinutesPerDay=1440,OutageStart=1080;
        static int Day(double absolute)=>(int)Math.Floor(absolute/MinutesPerDay);
        static bool Affected(int day)=>day>=FirstOutageDay;
        static double End(int day)=>day<22?1200:day<29?1320:1440;
        public static bool Available(double absolute)
        {
            int day=Day(absolute);double minute=absolute-day*MinutesPerDay;
            return !Affected(day)||minute<OutageStart||minute>=End(day);
        }
        public static double NextChange(double absolute)
        {
            int day=Day(absolute);double start=day*MinutesPerDay,minute=absolute-start;
            if(!Affected(day))return FirstOutageDay*MinutesPerDay+OutageStart;
            if(minute<OutageStart)return start+OutageStart;
            if(minute<End(day))return start+End(day);
            return start+MinutesPerDay+OutageStart;
        }
        // Half-open [start,end); a cook finishing exactly as power fails is valid.
        public static bool Continuous(double start,double duration)=>Available(start)&&start+duration<=NextChange(start)+1e-8;
    }
    public sealed partial class Expedition
    {
        double UtilityNow=>day*1440.0+minutes+clockResidual;
        public bool ShelterMainsAvailable=>ResidentialMains.Available(UtilityNow);
        public int ShelterNextMainsDay=>(int)(ResidentialMains.NextChange(UtilityNow)/1440);
        public string ShelterNextMainsTime
        {
            get {int minute=(int)(ResidentialMains.NextChange(UtilityNow)%1440);return (minute/60).ToString("00")+":"+(minute%60).ToString("00");}
        }
        public string ShelterMainsStatus=>ShelterMainsAvailable?"Mains available • next outage":"Rolling outage • power returns";
        public bool ShelterUtility(Fitting o)=>o!=null&&o.house==shelter;
        bool ShelterCookingPower(Fitting o,int duration)
        {
            if(!o.house.Power){Tell(ShelterUtility(o)&&!ShelterMainsAvailable?"Rolling mains outage":"Need electricity");return false;}
            if(ShelterUtility(o)&&!ResidentialMains.Continuous(UtilityNow,duration)){Tell("Power will fail before cooking finishes");return false;}
            return true;
        }
        void CoolShelterFood(double elapsed)
        {
            if(coldStorage==null||!ColdStorageReady)return;
            double start=UtilityNow,end=start+elapsed;
            // Segment by exact mains transitions, not the caller's clock slice.
            // Spoiled units cannot be revived by cooling after a power failure.
            while(start<end)
            {
                double next=Math.Min(end,ResidentialMains.NextChange(start));
                if(ResidentialMains.Available(start))coldStorage.ChillPerishables((float)start,(float)(next-start));
                if(next<=start)break;
                start=next;
            }
        }
    }
}
