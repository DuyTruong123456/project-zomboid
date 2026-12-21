using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int CalderStationTracking=27,CalderStationOpen=1,CalderStationShelter=2,CalderStationAccess=3;
        public int calderStationStatus;
        public float calderStationStartedAt,calderStationLedgerAt,calderStationBoardAt,calderStationOpenAt,calderStationCloseAt,calderStationFiledAt;
        bool CalderEligible=>Origin==SurvivorOrigin.FireResponder&&PersonalStoryCompleted;
        public bool CalderStationDiscovered=>CalderEligible&&calderStationStatus>0;
        public bool CalderStationActive=>CalderStationDiscovered&&calderStationStatus==CalderStationOpen;
        Fitting CalderLog=>ByKey(Parcel.FireStation)?.Find(Fixture.Note);
        Fitting CalderLedger=>ByKey(Parcel.FireTower)?.items.Find(o=>o.label=="Training ledger");
        Fitting CalderWindow=>ByKey(Parcel.FireStation)?.Find(Fixture.Window);
        Fitting CalderBay=>ByKey(Parcel.FireStation)?.items.Find(o=>o.label==Parcel.BayShutter);
        Fitting CalderEntrance=>ByKey(Parcel.FireStation)?.Find(Fixture.Door);
        bool CalderSecure=>!enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&(e.level==0&&ByKey(Parcel.FireStation).Contains(e.x,e.z)||e.level==Parcel.FireTower))&&
            !fires.Exists(f=>f.Active&&f.building==Parcel.FireStation);
        bool CalderNear(Fitting o)=>o!=null&&health>0&&level==o.house.Level&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&!LocalCampDanger(3)&&
            o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&o.house.Sight(X,Z,o.X,o.Z);
        bool CalderWindowSecure=>CalderWindow!=null&&CalderWindow.state.boarded&&CalderWindow.state.barricadeIntegrity>=100;
        bool CalderBayUsable=>CalderBay!=null&&!CalderBay.state.boarded&&!CalderBay.state.broken&&!CalderBay.state.locked&&CalderBay.state.condition==100;
        bool CalderEntranceUsable=>CalderEntrance!=null&&!CalderEntrance.state.boarded&&!CalderEntrance.state.broken&&!CalderEntrance.state.locked;
        bool CalderUtilities=>fireWaterOnline&&ByKey(Parcel.FireStation).Power;
        public bool CalderBoardEvidence=>calderStationBoardAt>0&&CalderWindowSecure;
        public bool CalderBayEvidence=>calderStationOpenAt>0&&calderStationCloseAt>0&&CalderBayUsable;
        public bool CalderStationReady=>CalderStationActive&&CalderBoardEvidence&&CalderBayEvidence&&CalderEntranceUsable&&CalderUtilities&&CalderSecure;
        public bool CalderCanFileShelter=>CalderStationReady&&CalderNear(CalderLog)&&!CalderBay.state.open;
        public bool CalderCanFileAccess=>CalderStationReady&&CalderNear(CalderLog)&&CalderBay.state.open;
        public string CalderStationLabel=>calderStationStatus switch {
            CalderStationOpen=>CalderStationReady?"RETURN":"Active",CalderStationShelter=>"Secured station report filed",CalderStationAccess=>"Accessible station report filed",_=>"Unheard"};
        public string CalderStationObjective=>!CalderStationActive?CalderStationLabel:
            calderStationLedgerAt<=0?"Inspect the tower training ledger":
            !CalderBoardEvidence?"Secure the rear station window":
            !CalderBayEvidence?"Test both positions of the bay shutter":
            !CalderEntranceUsable?"Clear the ordinary station entrance":
            !CalderUtilities?"Restore the station utilities":
            !CalderSecure?"Clear the station and tower of danger":"File the station readiness report";
        public string CalderStationInstruction=>calderStationStatus switch{
            CalderStationOpen when calderStationLedgerAt<=0=>"Calder returned to his crew's dispatch log. Inspect the original training ledger upstairs to review what survived the fire.",
            CalderStationOpen when !CalderBoardEvidence=>"Use a real plank to board the rear station window, or reinforce its damaged boards. Bring timber from the timber yard if needed. Keep the ordinary entrance and apparatus bay usable.",
            CalderStationOpen when !CalderBayEvidence=>"Test the actual apparatus bay shutter by opening and closing it after the window work. Repair damage if needed; the bay must remain usable.",
            CalderStationOpen=>"Restore power and clear infected from both floors. Leave the normal entrance usable. Choose to close the bay for shelter or leave it open for access, then file the matching report at the dispatch log.",
            CalderStationShelter=>"Calder recorded the secured window and a tested, closed bay shutter. The normal doorway remained usable. The report is historical; later damage or opening remains possible.",
            CalderStationAccess=>"Calder recorded the secured window and a tested, open bay shutter for access. The normal doorway remained usable. This was an informed tradeoff, not a guarantee of future safety.",
            _=>"After filing Calder's original report, inspect the fire crew dispatch log again to begin a second chapter."};
        void ObserveCalderStationNotes(Fitting o)
        {
            if(CalderEligible&&calderStationStatus==0&&o==CalderLog&&CalderNear(o))
            {calderStationStatus=CalderStationOpen;calderStationStartedAt=MealNow;LogEntry("Calder reopened the original crew dispatch");}
            if(CalderStationActive&&calderStationLedgerAt<=0&&o==CalderLedger&&CalderNear(o))
            {calderStationLedgerAt=MealNow;LogEntry("Calder inspected the original training ledger");}
        }
        void ObserveCalderStationBoard(Fitting o)
        {
            // Called only after the existing Board/Reinforce action spends an actual plank.
            if(!CalderStationActive||calderStationLedgerAt<=0||o!=CalderWindow||!CalderNear(o)||!CalderWindowSecure)return;
            calderStationBoardAt=MealNow;calderStationOpenAt=calderStationCloseAt=0;
            LogEntry("Calder paid real timber to secure the station window");
        }
        void ObserveCalderStationBay(Fitting o)
        {
            // Called only after the normal shutter physically changes position.
            if(!CalderStationActive||!CalderBoardEvidence||o!=CalderBay||!CalderNear(o)||!CalderBayUsable)return;
            if(o.state.open)calderStationOpenAt=MealNow;else calderStationCloseAt=MealNow;
        }
        public string FileCalderStation(bool access)
        {
            if(calderStationStatus is CalderStationShelter or CalderStationAccess)return "Station readiness report already filed";
            if(!(access?CalderCanFileAccess:CalderCanFileShelter))return "Return to the safe dispatch log with a tested bay and secured window";
            calderStationStatus=access?CalderStationAccess:CalderStationShelter;calderStationFiledAt=MealNow;
            if(tracking==CalderStationTracking)tracking=0;
            LogEntry(access?"Calder filed the accessible station report":"Calder filed the secured station report");return CalderStationLabel;
        }
        public bool TrackCalderStation()
        {
            if(!CalderStationActive)return false;tracking=CalderStationTracking;pin=-1;ClearGuide();return true;
        }
        public bool CalderStationDestination(out float x,out float z)
        {
            x=z=0;if(!CalderStationActive)return false;
            Fitting target;
            if(calderStationLedgerAt<=0)target=level==Parcel.FireTower?CalderLedger:ByKey(level==0?Parcel.FireStation:level)?.Find(Fixture.Stairs);
            else if(level!=0)target=ByKey(level)?.Find(Fixture.Stairs);
            else if(!CalderBoardEvidence)target=CalderWindow;
            else if(!CalderBayEvidence)target=CalderBay;
            else if(!CalderEntranceUsable)target=CalderEntrance;
            else if(!CalderUtilities)target=ByKey(Parcel.FireStation)?.Find(Fixture.Panel);
            else target=CalderLog;
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public void RestoreCalderStation()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool ledger=Stamp(calderStationLedgerAt)&&calderStationLedgerAt>=calderStationStartedAt;
            bool board=ledger&&Stamp(calderStationBoardAt)&&calderStationBoardAt>=calderStationLedgerAt;
            bool open=board&&Stamp(calderStationOpenAt)&&calderStationOpenAt>=calderStationBoardAt;
            bool close=board&&Stamp(calderStationCloseAt)&&calderStationCloseAt>=calderStationBoardAt;
            bool filed=Stamp(calderStationFiledAt)&&calderStationFiledAt>=Math.Max(calderStationOpenAt,calderStationCloseAt);
            if(!CalderEligible||calderStationStatus<0||calderStationStatus>CalderStationAccess||
                calderStationStatus!=0&&!Stamp(calderStationStartedAt)||
                calderStationStatus>=CalderStationShelter&&(!open||!close||!filed))calderStationStatus=0;
            if(calderStationStatus==0){calderStationStartedAt=0;ledger=board=open=close=filed=false;}
            if(!ledger)calderStationLedgerAt=0;if(!board)calderStationBoardAt=0;
            if(!open)calderStationOpenAt=0;if(!close)calderStationCloseAt=0;
            if(!filed||calderStationStatus<CalderStationShelter)calderStationFiledAt=0;
            if(!CalderStationActive&&tracking==CalderStationTracking)tracking=0;
        }
    }
}
