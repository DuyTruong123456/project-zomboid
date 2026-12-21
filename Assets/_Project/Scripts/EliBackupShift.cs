using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int EliShiftTracking=23,EliShiftOpen=1,EliShiftTested=2,EliShiftBackup=3,EliShiftMains=4,EliTrialMinutes=15;
        public const string EliTrialAction="Run backup signal trial";
        public int eliShiftStatus;
        public float eliShiftStartedAt,eliShiftFuelAt,eliShiftTrialAt,eliShiftFiledAt;
        bool EliShiftEligible=>Origin==SurvivorOrigin.RailTechnician&&PersonalStoryCompleted;
        public bool EliShiftDiscovered=>EliShiftEligible&&eliShiftStatus>0;
        public bool EliShiftActive=>EliShiftDiscovered&&eliShiftStatus is EliShiftOpen or EliShiftTested;
        Parcel EliWorkshop=>ByKey(RailYard.Id);
        Fitting EliGenerator=>EliWorkshop?.Find(Fixture.Generator);
        Fitting EliBreaker=>EliWorkshop?.Find(Fixture.Panel);
        bool EliOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&Range(e.x,e.z)<3);
        bool EliNear(Fitting o)=>o!=null&&EliOnFoot&&o.house==EliWorkshop&&o.house.Contains(X,Z)&&
            Range(o.X,o.Z)<=2&&o.house.Sight(X,Z,o.X,o.Z);
        bool EliBackupLive=>EliBreaker?.state.on==false&&EliGenerator?.state.on==true&&
            !EliGenerator.state.broken&&EliGenerator.state.fuel>0&&EliGenerator.state.expires>MealNow&&SignalLive;
        float EliBackupMinutes=>EliGenerator==null?0:Math.Max(0,EliGenerator.state.expires-MealNow+(EliGenerator.state.fuel-1)*180);
        public string EliShiftLabel=>eliShiftStatus switch {
            EliShiftOpen=>"Active",EliShiftTested=>"RETURN",EliShiftBackup=>"Backup shift recorded",EliShiftMains=>"Grid shift recorded",_=>"Unheard"};
        public string EliShiftObjective=>eliShiftStatus!=EliShiftOpen?
            eliShiftStatus==EliShiftTested?"File the backup shift at the controller":EliShiftLabel:
            EliGenerator?.state.broken==true?"Repair the rail workshop generator":
            eliShiftFuelAt<=0?"Refuel the rail workshop generator":
            EliBreaker?.state.on==true?"Turn off the rail workshop breaker":
            !EliBackupLive?"Start the fueled backup generator":
            "Run the backup signal trial at the controller";
        public string EliShiftInstruction=>eliShiftStatus switch {
            EliShiftOpen=>"Eli reopened the freight manifest. Repair the existing workshop generator if necessary. Put one real fuel can in it after this chapter opens. Turn off the mains breaker, start the generator and run a 15-minute signal trial at the controller.",
            EliShiftTested=>"The repaired signal operated on backup. Return to the controller. Either leave the fueled generator running with the mains breaker off, or turn the breaker on and the generator off to conserve fuel. Record the actual switch state.",
            EliShiftBackup=>"Eli recorded a working backup signal with the mains breaker off. This is a historical report; the generator will still run out of fuel.",
            EliShiftMains=>"Eli recorded a successful backup trial and returned the signal to mains power, leaving the generator off to conserve the remaining fuel.",
            _=>"After filing Eli's original report, inspect the real Sawtooth freight manifest again to begin a second chapter."
        };
        void ObserveEliShiftStart(Fitting o)
        {
            if(!EliShiftEligible||eliShiftStatus!=0||o?.label!=RailYard.Manifest||!EliNear(o))return;
            eliShiftStatus=EliShiftOpen;eliShiftStartedAt=MealNow;
            LogEntry("Eli reopened the freight manifest for a backup shift");
        }
        void ObserveEliShiftFuel(Fitting o)
        {
            if(!EliShiftActive||eliShiftStatus!=EliShiftOpen||eliShiftFuelAt>0||o!=EliGenerator||!EliNear(o))return;
            // Only called after a successful original Refuel debit.
            eliShiftFuelAt=MealNow;LogEntry("Eli paid fuel into the actual backup generator");
        }
        public bool EliTrialAvailable(Fitting o)=>EliShiftActive&&eliShiftStatus==EliShiftOpen&&o==RailSignal;
        public string EliTrialReason()
        {
            if(!EliShiftActive||eliShiftStatus!=EliShiftOpen)return "Backup trial unavailable";
            if(!EliNear(RailSignal))return "Return to the freight signal controller safely";
            if(eliShiftFuelAt<=0)return "Refuel the rail workshop generator";
            if(EliBreaker?.state.on!=false)return "Turn off the rail workshop breaker";
            if(!EliBackupLive)return "Start the fueled backup generator";
            if(EliBackupMinutes<=EliTrialMinutes)return "Need fuel for the entire backup trial";
            return "";
        }
        public string RunEliBackupTrial(Fitting o)
        {
            if(o!=RailSignal)return "Backup trial unavailable";
            string reason=EliTrialReason();if(reason!="")return reason;
            // Only real elapsed time; the existing generator expiration clock
            // consumes its actual cycles. No new fuel, XP or repair award.
            Advance(EliTrialMinutes);
            if(!EliBackupLive||!EliNear(o))return "Backup trial interrupted";
            eliShiftStatus=EliShiftTested;eliShiftTrialAt=MealNow;
            LogEntry("Eli recorded a successful powered backup signal trial");
            return "Backup signal trial completed";
        }
        public bool EliCanFileBackup=>EliShiftActive&&eliShiftStatus==EliShiftTested&&EliNear(RailSignal)&&EliBackupLive;
        public bool EliCanFileMains=>EliShiftActive&&eliShiftStatus==EliShiftTested&&EliNear(RailSignal)&&
            EliBreaker?.state.on==true&&EliGenerator?.state.on==false&&SignalLive;
        public string FileEliShift(bool backup)
        {
            if(eliShiftStatus is EliShiftBackup or EliShiftMains)return "Backup shift report already filed";
            if(!(backup?EliCanFileBackup:EliCanFileMains))return "Return to the controller with the chosen actual power state";
            eliShiftStatus=backup?EliShiftBackup:EliShiftMains;eliShiftFiledAt=MealNow;
            if(tracking==EliShiftTracking)tracking=0;
            LogEntry(backup?"Eli filed the working backup report":"Eli filed the fuel conservation report");
            return EliShiftLabel;
        }
        public bool TrackEliShift()
        {
            if(!EliShiftActive)return false;tracking=EliShiftTracking;pin=-1;ClearGuide();return true;
        }
        public bool EliShiftDestination(out float x,out float z)
        {
            x=z=0;if(!EliShiftActive)return false;
            Fitting target=null;
            if(level!=0)target=ByKey(level)?.Find(Fixture.Stairs);
            if(target==null)
            {
                if(eliShiftStatus==EliShiftOpen)
                    target=EliGenerator?.state.broken==true||eliShiftFuelAt<=0?EliGenerator:
                        EliBreaker?.state.on==true?EliBreaker:!EliBackupLive?EliGenerator:RailSignal;
                else target=EliBreaker?.state.on==false&&EliGenerator?.state.on!=true?EliBreaker:
                    EliBreaker?.state.on==true&&EliGenerator?.state.on==true?EliGenerator:RailSignal;
            }
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public void RestoreEliShift()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool fuel=Stamp(eliShiftFuelAt)&&eliShiftFuelAt>=eliShiftStartedAt;
            bool trial=fuel&&Stamp(eliShiftTrialAt)&&eliShiftTrialAt>=eliShiftFuelAt+EliTrialMinutes-.01f;
            bool filed=trial&&Stamp(eliShiftFiledAt)&&eliShiftFiledAt>=eliShiftTrialAt;
            if(!EliShiftEligible||eliShiftStatus<0||eliShiftStatus>EliShiftMains||
                eliShiftStatus!=0&&!Stamp(eliShiftStartedAt)||
                eliShiftStatus>=EliShiftTested&&!trial||eliShiftStatus>=EliShiftBackup&&!filed)eliShiftStatus=0;
            if(eliShiftStatus==0){eliShiftStartedAt=0;fuel=trial=filed=false;}
            if(!fuel)eliShiftFuelAt=0;
            if(!trial||eliShiftStatus<EliShiftTested)eliShiftTrialAt=0;
            if(!filed||eliShiftStatus<EliShiftBackup)eliShiftFiledAt=0;
            if(!EliShiftActive&&tracking==EliShiftTracking)tracking=0;
        }
    }
}
