using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int GardenDroughtTracking=36;
        const int DroughtWatching=1,DroughtWatered=2,DroughtOther=3,DroughtDead=4,DroughtRemoved=5;
        public int gardenDroughtOutcome,gardenDroughtBase=-1,gardenDroughtBay=-1,gardenDroughtCrop=-1;
        public float gardenDroughtGrowth;
        public bool gardenDroughtIrrigated,gardenDroughtFiled;
        public bool GardenDroughtDiscovered=>gardenDroughtOutcome>0;
        public bool GardenDroughtActive=>GardenDroughtDiscovered&&!gardenDroughtFiled;
        public int GardenDroughtRow=>MorganLunchRow+(MorganLunchDiscovered?1:0);
        public string GardenDroughtPlace=>DroughtBase?.Name??"Greywood";
        public string GardenDroughtCropName=>(uint)gardenDroughtCrop<Seed.All.Length?Seed.All[gardenDroughtCrop].name:"";
        public string GardenDroughtMoisture=>DroughtPlot!=null&&gardenDroughtOutcome==DroughtWatching?
            Math.Clamp((int)Math.Floor(DroughtPlot.wet),0,100).ToString()+"%":"";
        public bool GardenDroughtUrgent=>GardenDroughtActive&&gardenDroughtOutcome==DroughtWatching&&DroughtPlot!=null&&DroughtPlot.wet<=15;
        Settlement DroughtBase=>gardenDroughtBase>=0?Base(gardenDroughtBase):null;
        Installation DroughtPlot=>DroughtBase?.At(gardenDroughtBay);
        Installation DroughtReportPlot=>gardenDroughtOutcome!=DroughtRemoved&&DroughtPlot?.kind==Facility.Garden?DroughtPlot:null;
        bool DroughtOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat;
        bool DroughtSafe(Settlement b)=>b?.claimed==true&&!b.physicalRaid&&b.warning<=0;
        bool NearDroughtGarden(Settlement b,Installation s)
        {
            if(!DroughtOnFoot||!DroughtSafe(b)||Current!=b||!AtCamp)return false;
            float x=s?.X??b.GateX,z=s?.Z??b.GateZ;
            return Range(x,z)<=2.6f&&!CourierThreat(x,z,3);
        }
        public bool GardenDroughtCanFile=>GardenDroughtActive&&gardenDroughtOutcome>DroughtWatching&&NearDroughtGarden(DroughtBase,DroughtReportPlot);
        public string GardenDroughtLabel=>gardenDroughtFiled?gardenDroughtOutcome switch
        {
            DroughtWatered=>"Irrigation recorded",DroughtOther=>"Regrowth recorded",
            DroughtDead=>"Crop loss recorded",_=>"Plot loss recorded"
        }:gardenDroughtOutcome>DroughtWatching?"RETURN":"Active";
        public string GardenDroughtObjective=>gardenDroughtFiled?GardenDroughtLabel:gardenDroughtOutcome>DroughtWatching?
            "File the drought report at the garden":gardenDroughtIrrigated?
            "Wait for measured regrowth":"Get water to the drying garden";
        public string GardenDroughtInstruction=>gardenDroughtOutcome switch
        {
            DroughtWatered=>"The marked crop grew again after you spent water on it. This records observed recovery, not a harvest or a guarantee.",
            DroughtOther=>"The marked crop regained moisture and grew without your irrigation, or finished ripening before you arrived.",
            DroughtDead=>"The marked crop died in the same prolonged dry spell. Record the loss; a later planting is a different crop.",
            DroughtRemoved=>"The original bed or crop was lost before recovery could be verified. Record it at the settlement entrance.",
            DroughtWatching when gardenDroughtIrrigated=>"You watered the marked bed. Give the crop time to grow again, and check the tank before topping it up.",
            _=>"A growing food crop in the marked bed is low on soil moisture. Reach it on foot and use Water in the camp garden panel. It costs one real litre from the local tank. Or wait to see whether ordinary rain or the gardeners save it."
        };

        bool DroughtMatches(Settlement b,Installation s)=>GardenDroughtActive&&gardenDroughtOutcome==DroughtWatching&&
            b.id==gardenDroughtBase&&s.bay==gardenDroughtBay&&s.kind==Facility.Garden&&s.crop==gardenDroughtCrop;
        static bool DroughtAtRisk(Installation s)=>s.kind==Facility.Garden&&s.Ready&&s.crop>=0&&s.crop!=3&&
            s.growth>=.15f&&s.growth<1&&s.wet<=15;

        void DiscoverGardenDrought(Settlement b,Installation s)
        {
            if(GardenDroughtDiscovered||!DroughtSafe(b)||!DroughtAtRisk(s))return;
            // Long advances still observe genuine production, but neither a
            // distant undisclosed bed nor an unsafe local garden sends a notice.
            if(!transmitted&&!NearDroughtGarden(b,s))return;
            gardenDroughtBase=b.id;gardenDroughtBay=s.bay;gardenDroughtCrop=s.crop;gardenDroughtGrowth=s.growth;
            gardenDroughtOutcome=DroughtWatching;
            string message="A planted garden is running dry";
            LogEntry(message);if(noticeTime<=.1f)Tell(message);
        }
        void ObserveGardenDroughtWater(Settlement b,Installation s,Resident worker,bool remote,bool automatic)
        {
            // Only the already-paid ordinary player action reserves credit.
            // Clock irrigation and resident jobs can still genuinely save it.
            if(!remote&&!automatic&&worker==null&&simulation==null&&DroughtMatches(b,s)&&NearDroughtGarden(b,s))
                gardenDroughtIrrigated=true;
        }
        void FinishGardenDrought(int outcome)
        {
            gardenDroughtOutcome=outcome;
            LogEntry(outcome==DroughtDead?"The marked crop did not survive":
                outcome==DroughtRemoved?"The marked garden bed was lost":"The marked crop resumed growing");
        }
        void ObserveGardenDroughtGrowth(Settlement b,Installation s)
        {
            if(DroughtMatches(b,s)&&(s.growth>=1||s.wet>=20&&s.growth>=gardenDroughtGrowth+.08f))
                FinishGardenDrought(gardenDroughtIrrigated?DroughtWatered:DroughtOther);
        }
        void ObserveGardenDroughtDeath(Settlement b,Installation s)
        {
            if(DroughtMatches(b,s))FinishGardenDrought(DroughtDead);
        }
        void ObserveGardenDroughtRemoval(Settlement b,Installation s)
        {
            if(DroughtMatches(b,s))FinishGardenDrought(DroughtRemoved);
        }
        void CheckGardenDrought()
        {
            // Local discovery supports a saved endangered bed and doesn't
            // require a radio or any earlier story. The physical clock can
            // discover a broadcast report during a long advance as well.
            if(!GardenDroughtDiscovered)
            {
                var b=Current;
                if(DroughtOnFoot&&AtCamp)
                    foreach(var s in b.sites){DiscoverGardenDrought(b,s);if(GardenDroughtDiscovered)break;}
            }
            else if(GardenDroughtActive&&gardenDroughtOutcome==DroughtWatching&&DroughtPlot?.kind!=Facility.Garden)
                FinishGardenDrought(DroughtRemoved);
        }
        public bool TrackGardenDrought()
        {
            if(!GardenDroughtActive)return false;
            tracking=GardenDroughtTracking;pin=-1;ClearGuide();return true;
        }
        public bool GardenDroughtDestination(out float x,out float z)
        {
            x=z=0;if(!GardenDroughtActive||DroughtBase==null)return false;
            if(level!=0)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            x=DroughtReportPlot?.X??DroughtBase.GateX;z=DroughtReportPlot?.Z??DroughtBase.GateZ;return true;
        }
        public string FileGardenDrought()
        {
            if(gardenDroughtFiled)return "Drought report already filed";
            if(!GardenDroughtCanFile)return "Check the outcome at the safe garden first";
            gardenDroughtFiled=true;if(tracking==GardenDroughtTracking)tracking=0;
            LogEntry(GardenDroughtLabel);return GardenDroughtLabel;
        }
        public void RestoreGardenDrought()
        {
            bool valid=gardenDroughtOutcome is >=DroughtWatching and <=DroughtRemoved&&DroughtBase?.claimed==true&&
                gardenDroughtBay is >=0 and <18&&(uint)gardenDroughtCrop<Seed.All.Length&&gardenDroughtCrop!=3&&
                gardenDroughtGrowth>=.15f&&gardenDroughtGrowth<1;
            if(!valid)
            {
                gardenDroughtOutcome=0;gardenDroughtBase=gardenDroughtBay=gardenDroughtCrop=-1;
                gardenDroughtGrowth=0;gardenDroughtIrrigated=gardenDroughtFiled=false;
            }
            else if(gardenDroughtOutcome==DroughtWatching)
            {
                // Do not publish or award anything on load. The bed can
                // already have been removed/wrecked in this snapshot.
                if(DroughtPlot?.kind!=Facility.Garden||DroughtPlot.crop!=gardenDroughtCrop)gardenDroughtOutcome=DroughtRemoved;
                gardenDroughtFiled=false;
            }
            if(!GardenDroughtActive&&tracking==GardenDroughtTracking)tracking=0;
        }
    }
}
