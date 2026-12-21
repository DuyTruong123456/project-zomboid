using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Local rainfall and evaporation change the shallow fringe. The measured
        // deep-water collision footprint and the boardwalk remain fixed so a
        // rising pond never creates an impassable trap around a saved actor.
        public float pondLevel=50;
        public float PondWaterline=>.993f+(pondLevel-50)*.002f;
        public string PondLevelLabel=>pondLevel>=75?"High water":pondLevel<=30?"Low water":"Normal water";
        public bool PondWet(float x,float z)
        {
            return Math.Abs(x-Reedwater.X)<Reedwater.RX*1.35f&&Math.Abs(z-Reedwater.Z)<Reedwater.RZ*1.35f&&
                !Reedwater.Pier(x,z)&&Reedwater.Shore(x,z)<PondWaterline;
        }
        public bool PondMud(float x,float z)
        {
            if(pondLevel<65||Math.Abs(x-Reedwater.X)>Reedwater.RX*1.4f||Math.Abs(z-Reedwater.Z)>Reedwater.RZ*1.4f||Reedwater.Pier(x,z))return false;
            float shore=Reedwater.Shore(x,z);return shore>=PondWaterline&&shore<PondWaterline+.10f;
        }
        public bool ShoreMud=>level==0&&inside==null&&PondMud(X,Z);
        public bool MireInWater(Infected e)=>e.variant==InfectedVariant.MireCrawler&&e.level==0&&PondWet(e.x,e.z);
        public float MireWaterSpeed(Infected e)=>MireInWater(e)?1.72f:.64f;
        public float PondFishingMultiplier=>pondLevel>=75?1.18f:pondLevel<=30?.90f:1;
        public bool PondNearby=>level==0&&Range(Reedwater.X,Reedwater.Z)<18;
        void PondClock(float amount)
        {
            if(amount<=0)return;
            string previous=PondLevelLabel;
            double end=(day-1)*1440d+minutes+clockResidual;
            for(double t=end-amount;t<end-1e-6;)
            {
                double now=Math.Max(0,t),dayStart=Math.Floor(now/1440d)*1440d;
                int d=1+(int)(dayStart/1440d),block=(int)((now-dayStart)/150d);
                double boundary=dayStart+Math.Min(1440,(block+1)*150);
                double step=Math.Min(end-t,Math.Max(.000001,boundary-t));
                // Integrate each actual calendar weather interval analytically,
                // so one time skip and many real-time frames agree.
                bool rain=WeatherCalendar.RainBlock(d,block,CalendarOffset);
                double next=rain?140+(pondLevel-140)*Math.Exp(-.001*step):
                    -50+(pondLevel+50)*Math.Exp(-.00035*step);
                pondLevel=ValidPercent((float)next);t+=step;
            }
            if(PondNearby&&previous!=PondLevelLabel)Tell("Reedwater Pond • "+PondLevelLabel+" • use the boardwalk");
        }
        void RestorePondHydrology(){pondLevel=float.IsNaN(pondLevel)?50:ValidPercent(pondLevel);}
    }
}
