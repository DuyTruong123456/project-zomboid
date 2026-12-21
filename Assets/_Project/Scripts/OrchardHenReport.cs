using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int HenReportTracking=21,HenReportCaring=1,HenReportEgg=2,HenReportCooked=3,HenReportFiled=4,HenReportLost=5;
        public int henReportStatus;
        public float henReportCareAt,henReportEggAt,henReportMealAt,henReportFiledAt;
        public bool HenReportActive=>!traderDead&&henReportStatus is HenReportCaring or HenReportEgg or HenReportCooked;
        public bool HenReportReady=>HenReportActive&&henReportStatus==HenReportCooked&&CanTrade&&driver==0&&boarding==0&&
            !WalkingStairs&&climb<=0&&!HandsBusy;
        public string HenReportLabel=>henReportStatus switch
        {
            HenReportCaring or HenReportEgg=>"Active",HenReportCooked=>"RETURN",
            HenReportFiled=>"Orchard meal report filed",HenReportLost=>"Orchard meal report lost",_=>"Unheard"
        };
        int HenReportTask=>henReportStatus==HenReportEgg||henEggs>=2?OrchardHen.CookTask:
            henFeed<=0?OrchardHen.FeedTask:henWater<=0?OrchardHen.WaterTask:OrchardHen.CookTask;
        public string HenReportObjective=>henReportStatus==HenReportCooked?"Report the meal to Rowan":
            henReportStatus==HenReportEgg?"Cook a real orchard egg meal":
            henEggs>=2?"Cook to clear the full nest":henFeed<=0?"Replenish the hen's feed":
            henWater<=0?"Replenish the hen's water":"Wait for a new orchard egg";
        public string HenReportInstruction=>henReportStatus switch
        {
            HenReportCaring=>"The hen received real paid feed and clean water. Keep both available until a new egg is laid; check the nest while staying outside the pen. A full old nest needs clearing first.",
            HenReportEgg=>"A new egg was produced after the care record opened. Use the existing cooking station outside the pen; an egg and one plank make a real fresh meal. The meal remains yours.",
            HenReportCooked=>"A real meal was prepared. Visit Rowan at the actual Orchard house stall in dry daylight, 7 AM–6 PM, and file the record. You may eat the meal before reporting.",
            HenReportFiled=>"Rowan recorded one verified orchard meal made from real paid care and cooking. The report is historical: the hen must still be tended, and future meals are not guaranteed.",
            HenReportLost=>"Rowan was lost before the orchard meal record could be filed. The hen and its real production remain unchanged.",
            _=>"Begin by feeding and watering the actual orchard hen with real supplies."
        };
        // Called only when a real timed care action consumed its required item.
        // Neither an untouched preexisting hen nor an old egg creates a record.
        void ObserveHenReportCare()
        {
            if(henReportStatus!=0||traderDead||!HenCaredFor)return;
            henReportStatus=HenReportCaring;henReportCareAt=MealNow;
            LogEntry("Orchard meal record opened after paid hen care");
        }
        void ObserveHenReportEgg()
        {
            if(!HenReportActive||henReportStatus!=HenReportCaring)return;
            henReportStatus=HenReportEgg;henReportEggAt=MealNow;
            LogEntry("New orchard egg recorded after paid care");
        }
        void ObserveHenReportMeal()
        {
            if(!HenReportActive||henReportStatus!=HenReportEgg)return;
            henReportStatus=HenReportCooked;henReportMealAt=MealNow;
            LogEntry("Orchard egg meal prepared from paid care");
        }
        public bool TrackHenReport()
        {
            if(!HenReportActive)return false;
            tracking=HenReportTracking;pin=-1;ClearGuide();return true;
        }
        public bool HenReportDestination(out float x,out float z)
        {
            x=z=0;if(!HenReportActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            if(henReportStatus==HenReportCooked){x=OrchardTrade.X;z=OrchardTrade.Z;return true;}
            var station=OrchardHen.Station(HenReportTask);x=station.x;z=station.z;return true;
        }
        public string FileHenReport()
        {
            CheckHenReport();
            if(henReportStatus==HenReportFiled)return "Orchard meal report already filed";
            if(henReportStatus==HenReportLost)return HenReportLabel;
            if(!HenReportReady)return "Meet Rowan safely at his open stall after cooking";
            henReportStatus=HenReportFiled;henReportFiledAt=MealNow;
            if(tracking==HenReportTracking)tracking=0;
            LogEntry("Rowan filed the orchard meal record");
            return HenReportLabel;
        }
        void CheckHenReport(bool notify=true)
        {
            if(!traderDead||henReportStatus is not (HenReportCaring or HenReportEgg or HenReportCooked))return;
            henReportStatus=HenReportLost;if(tracking==HenReportTracking)tracking=0;
            if(notify)LogEntry("Orchard meal report lost with Rowan");
        }
        public void RestoreHenReport()
        {
            bool Valid(float n)=>n>0&&n<=MealNow+1;
            bool egg=Valid(henReportEggAt)&&henReportEggAt>=henReportCareAt;
            bool meal=egg&&Valid(henReportMealAt)&&henReportMealAt>=henReportEggAt;
            bool filed=meal&&Valid(henReportFiledAt)&&henReportFiledAt>=henReportMealAt;
            if(henReportStatus<0||henReportStatus>HenReportLost||henReportStatus!=0&&!Valid(henReportCareAt)||
                henReportStatus==HenReportEgg&&!egg||henReportStatus==HenReportCooked&&!meal||henReportStatus==HenReportFiled&&!filed)henReportStatus=0;
            if(henReportStatus==0)henReportCareAt=henReportEggAt=henReportMealAt=henReportFiledAt=0;
            else
            {
                if(!egg)henReportEggAt=0;if(!meal)henReportMealAt=0;if(!filed)henReportFiledAt=0;
                if(henReportStatus==HenReportCaring)henReportEggAt=henReportMealAt=henReportFiledAt=0;
                if(henReportStatus==HenReportEgg)henReportMealAt=henReportFiledAt=0;
                if(henReportStatus!=HenReportFiled)henReportFiledAt=0;
            }
            CheckHenReport(false);if(!HenReportActive&&tracking==HenReportTracking)tracking=0;
        }
    }
}
