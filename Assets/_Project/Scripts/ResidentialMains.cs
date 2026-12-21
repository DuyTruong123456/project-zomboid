using System;
namespace Greywood
{
    // Three limited residential feeders, not a universal utility shutdown.
    // Six explicitly authored ordinary homes join the starter feeder after day30.
    public static class ResidentialMains
    {
        public const int ShelterFeeder=0,AshTerracesFeeder=1,WillowFeeder=2,Unrestricted=-1;
        public const int FirstOutageDay=15,CountyOutageDay=31;
        const double MinutesPerDay=1440;
        public static int Feeder(int parcelId)=>parcelId switch {
            80=>ShelterFeeder,19 or 21 or 23=>AshTerracesFeeder,43 or 45 or 47=>WillowFeeder,_=>Unrestricted};
        static int Day(double absolute)=>(int)Math.Floor(absolute/MinutesPerDay);
        static int FirstDay(int feeder)=>feeder==ShelterFeeder?FirstOutageDay:CountyOutageDay;
        static double Start(int feeder)=>feeder==ShelterFeeder?1080:feeder==AshTerracesFeeder?420:780;
        static double End(int feeder,int day)=>feeder==ShelterFeeder?(day<22?1200:day<29?1320:1440):
            Start(feeder)+(day<45?120:240);
        public static bool Available(double absolute)=>Available(ShelterFeeder,absolute);
        public static bool Available(int feeder,double absolute)
        {
            if(feeder==Unrestricted)return true;
            int day=Day(absolute);double minute=absolute-day*MinutesPerDay;
            return day<FirstDay(feeder)||minute<Start(feeder)||minute>=End(feeder,day);
        }
        public static double NextChange(double absolute)=>NextChange(ShelterFeeder,absolute);
        public static double NextChange(int feeder,double absolute)
        {
            if(feeder==Unrestricted)return double.PositiveInfinity;
            int day=Day(absolute);double start=day*MinutesPerDay,minute=absolute-start;
            if(day<FirstDay(feeder))return FirstDay(feeder)*MinutesPerDay+Start(feeder);
            if(minute<Start(feeder))return start+Start(feeder);
            if(minute<End(feeder,day))return start+End(feeder,day);
            return start+MinutesPerDay+Start(feeder);
        }
        // Half-open [start,end); a cook finishing exactly as power fails is valid.
        public static bool Continuous(double start,double duration)=>Continuous(ShelterFeeder,start,duration);
        public static bool Continuous(int feeder,double start,double duration)=>Available(feeder,start)&&start+duration<=NextChange(feeder,start)+1e-8;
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
        public bool ScheduledUtility(Fitting o)=>o?.house!=null&&ResidentialMains.Feeder(o.house.id)!=ResidentialMains.Unrestricted;
        public int LocalMainsNextDay(Fitting o)=>ScheduledUtility(o)?(int)(ResidentialMains.NextChange(ResidentialMains.Feeder(o.house.id),UtilityNow)/1440):0;
        public string LocalMainsNextTime(Fitting o)
        {
            if(!ScheduledUtility(o))return "";
            int minute=(int)(ResidentialMains.NextChange(ResidentialMains.Feeder(o.house.id),UtilityNow)%1440);
            return (minute/60).ToString("00")+":"+(minute%60).ToString("00");
        }
        public string LocalMainsStatus(Fitting o)=>o.house.MainsAvailable?"Mains available • next outage":"Rolling outage • power returns";
        void BindResidentialFeeders()
        {
            shelter.mainsAvailable=()=>ShelterMainsAvailable;
            foreach(var h in parcels)
            {
                int feeder=ResidentialMains.Feeder(h.id);
                if(feeder!=ResidentialMains.Unrestricted)h.mainsAvailable=()=>ResidentialMains.Available(feeder,UtilityNow);
            }
        }
        // Respect the real existing panel and finite running generator. No
        // generator or connection is created for a residential outage. The
        // longer cook is accepted only if one actual source lasts throughout.
        bool ContinuousFixturePower(Fitting o,int duration)
        {
            if(o.house.Find(Fixture.Panel)?.state.on==true&&ResidentialMains.Continuous(ResidentialMains.Feeder(o.house.id),UtilityNow,duration))return true;
            var gen=o.house.Find(Fixture.Generator);
            if(gen?.state.on!=true||gen.state.fuel<=0)return false;
            if(gen.state.expires<=0)return true; // Existing legacy running state.
            return gen.state.expires-UtilityNow+(gen.state.fuel-1)*180>=duration;
        }
        bool UtilityCookingPower(Fitting o,int duration)
        {
            if(!o.house.Power){Tell(ScheduledUtility(o)&&!o.house.MainsAvailable?"Rolling mains outage":"Need electricity");return false;}
            if(ScheduledUtility(o)&&!ContinuousFixturePower(o,duration)){Tell("Power will fail before cooking finishes");return false;}
            return true;
        }
        void CoolShelterFood(double elapsed)
        {
            if(coldStorage==null)return;
            double start=UtilityNow,end=start+elapsed;
            if(!ColdStorageReady){ResolveColdChain(end,false);return;}
            // Segment by exact mains transitions, not the caller's clock slice.
            // Spoiled units cannot be revived by cooling after a power failure.
            while(start<end)
            {
                double next=Math.Min(end,ResidentialMains.NextChange(start));
                if(ResidentialMains.Available(start))
                {
                    ResolveColdChain(start,true);
                    coldStorage.ChillPerishables((float)start,(float)(next-start));
                    if(!ResidentialMains.Available(next))StartColdChainAtCut(next);
                }
                else ResolveColdChain(next,ResidentialMains.Available(next));
                if(next<=start)break;
                start=next;
            }
        }
    }
}
