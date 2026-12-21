using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int RegentVigilTracking=16,RegentVigilOpen=1,RegentVigilLit=2,RegentVigilDark=3;
        public int regentVigilStatus,regentVigilChecks;
        Parcel RegentCinema=>ByKey(Parcel.Cinema);
        Parcel RegentBooth=>RegentCinema?.above;
        Fitting RegentRegister=>RegentCinema?.items.Find(o=>o.label==Parcel.CinemaLedger);
        Fitting RegentFinalNote=>RegentBooth?.items.Find(o=>o.label=="Final screening");
        Fitting RegentScreenGate=>RegentCinema?.items.Find(o=>o.label==Parcel.ScreenGate);
        Fitting RegentStage=>RegentCinema?.items.Find(o=>o.label=="Stage supplies");
        bool RegentUnlocked=>cinemaLedger&&cinemaProjection&&RegentScreenGate?.state.locked==false;
        bool RegentOnFoot=>health>0&&driver==0&&boarding==0&&climb<=0&&!WalkingStairs;
        bool RegentNear(Fitting o)=>o!=null&&RegentOnFoot&&level==o.house.Level&&o.house.Contains(X,Z)&&
            o.house.Room(X,Z)==o.house.Room(o.X,o.Z)&&Range(o.X,o.Z)<=2&&o.house.Sight(X,Z,o.X,o.Z);
        bool RegentPower=>RegentCinema.Power&&RegentBooth.Power;
        bool RegentPeaceful=>RegentOnFoot&&!Combat&&!enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&
            (e.level==RegentBooth.Level||e.level==0&&RegentCinema.Contains(e.x,e.z)))&&
            !fires.Exists(f=>f.Active&&(f.building==Parcel.Cinema||f.building==Parcel.ProjectionBooth));
        bool RegentAuditorium=>level==0&&RegentCinema.Contains(X,Z)&&RegentCinema.Room(X,Z)==1;
        bool RegentIsSeat(Fitting o)=>o!=null&&o.house==RegentCinema&&o.kind==Fixture.Chair&&o.label=="Auditorium seat"&&
            !o.state.removed&&RegentCinema.Room(o.X,o.Z)==1;
        Fitting RegentSeat=>RegentCinema?.items.Find(RegentIsSeat);
        public bool RegentVigilActive=>regentVigilStatus==RegentVigilOpen;
        public bool RegentVigilReady=>RegentVigilActive&&regentVigilChecks==3&&RegentNear(RegentRegister)&&RegentPeaceful;
        public bool RegentVigilCanFile(bool lit)=>RegentVigilReady&&RegentCinema.Power==lit&&RegentBooth.Power==lit;
        bool RegentCanKeepVigil=>RegentVigilActive&&regentVigilChecks==1&&RegentAuditorium&&RegentPeaceful&&RegentPower;
        public bool RegentStandingVigilReady=>RegentCanKeepVigil&&RegentSeat==null&&RegentNear(RegentStage);
        public string RegentVigilLabel=>regentVigilStatus switch
        {RegentVigilLit=>"Screen left lit",RegentVigilDark=>"Cinema left dark",RegentVigilOpen=>"Active",_=>"Unheard"};
        public string RegentVigilObjective=>regentVigilChecks switch
        {0=>"Read the final screening note upstairs",1=>RegentSeat!=null?"Rest in the powered auditorium":"Stand vigil at the stage",_=>"Choose the cinema's last light"};
        public string RegentVigilInstruction=>regentVigilStatus switch
        {
            RegentVigilOpen when regentVigilChecks==0=>"The old screening is running. Read the original final screening note beyond the upstairs service door; it is the last record of an ordinary audience.",
            RegentVigilOpen when regentVigilChecks==1=>"Clear the cinema of actual infected and keep both breakers powered. Rest at an existing auditorium seat for ten in-game minutes. If every seat was dismantled, stand vigil at the original stage instead.",
            RegentVigilOpen=>"The vigil is recorded. Decide whether to leave the screen lit for wanderers or let the cinema rest in darkness. Physically match both breakers to your choice, then file at the original showtime register when safe.",
            RegentVigilLit=>"The vigil ended with the screen left lit. Both floors were powered at the time of filing; later power changes remain possible.",
            RegentVigilDark=>"The vigil ended in darkness. Both breakers were off at the time of filing; later power changes remain possible.",
            _=>"Read the original showtime register, restore the projection and release the auditorium shutter to discover this local event."
        };
        void CheckRegentVigil()
        {
            if(regentVigilStatus!=0||!RegentUnlocked||!RegentOnFoot||level!=0||!RegentCinema.Contains(X,Z))return;
            regentVigilStatus=RegentVigilOpen;LogEntry("Regent remembers its last audience");
            if(noticeTime<=.1f)Tell("Regent remembers its last audience");
        }
        bool InspectRegentVigil(Fitting o)
        {
            if(!RegentVigilActive||o!=RegentFinalNote)return false;
            if(!RegentNear(o))return true;
            if(regentVigilChecks==0){regentVigilChecks=1;LogEntry("Final screening note recorded");}
            Tell("Final screening note recorded");return true;
        }
        // Checked before and after the real chair Rest action, never by a
        // journal click, elapsed time elsewhere, loading or a remote rest.
        bool RegentRestStart(Fitting o)=>RegentCanKeepVigil&&RegentIsSeat(o)&&RegentNear(o);
        void RegentRestFinished(Fitting o,bool started,float begin)
        {
            if(started&&RegentRestStart(o)&&MealNow-begin>=9.99f)RecordRegentVigil();
        }
        void RecordRegentVigil()
        {
            regentVigilChecks=3;LogEntry("Ten minutes kept for Regent's last audience");Tell("Ten minutes kept for Regent's last audience");
        }
        public string StandRegentVigil()
        {
            if(!RegentStandingVigilReady)return "Clear the powered auditorium and use a surviving seat";
            float begin=MealNow;Advance(10);
            if(!RegentStandingVigilReady||MealNow-begin<9.99f)return "The vigil was interrupted";
            RecordRegentVigil();return "Vigil recorded";
        }
        public bool TrackRegentVigil()
        {
            if(!RegentVigilActive)return false;tracking=RegentVigilTracking;pin=-1;ClearGuide();return true;
        }
        public bool RegentVigilDestination(out float x,out float z)
        {
            x=z=0;if(!RegentVigilActive)return false;
            Fitting target=null;
            if(regentVigilChecks==0)
                target=level==RegentBooth.Level?RegentFinalNote:level==0?RegentCinema.Find(Fixture.Stairs):ByKey(level)?.Find(Fixture.Stairs);
            else if(regentVigilChecks==1&&!RegentPower)
                target=!RegentBooth.Power?(level==RegentBooth.Level?RegentBooth.Find(Fixture.Panel):level==0?RegentCinema.Find(Fixture.Stairs):ByKey(level)?.Find(Fixture.Stairs)):
                    level==0?RegentCinema.Find(Fixture.Panel):ByKey(level)?.Find(Fixture.Stairs);
            else if(level!=0)target=ByKey(level)?.Find(Fixture.Stairs);
            else if(regentVigilChecks==1)target=RegentSeat??RegentStage;
            else target=RegentRegister;
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public string FileRegentVigil(bool lit)
        {
            if(regentVigilStatus==RegentVigilLit||regentVigilStatus==RegentVigilDark)return "Vigil already filed";
            if(!RegentVigilCanFile(lit))return "Match both breakers to your choice and return to the register safely";
            regentVigilStatus=lit?RegentVigilLit:RegentVigilDark;
            if(tracking==RegentVigilTracking)tracking=0;
            LogEntry(lit?"Regent vigil filed: screen left lit":"Regent vigil filed: cinema left dark");
            return "Vigil filed";
        }
        void RestoreRegentVigil()
        {
            if(regentVigilStatus<0||regentVigilStatus>RegentVigilDark||
                regentVigilStatus==RegentVigilOpen&&!RegentUnlocked)regentVigilStatus=0;
            if(regentVigilChecks is not (0 or 1 or 3))regentVigilChecks=0;
            if(regentVigilStatus>RegentVigilOpen&&regentVigilChecks!=3)regentVigilStatus=0;
            if(regentVigilStatus==0)regentVigilChecks=0;
            if(!RegentVigilActive&&tracking==RegentVigilTracking)tracking=0;
        }
    }
}
