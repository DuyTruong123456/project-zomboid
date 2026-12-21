using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int PrisonReviewTracking=15,PrisonReviewOpen=1,PrisonReviewExit=2,PrisonReviewClosed=3,PrisonReviewLost=4;
        public int prisonReviewStatus,prisonReviewChecks;
        public Resident PrisonOwen=>camp.people[5];
        Parcel PrisonGround=>ByKey(Parcel.Prison);
        Parcel PrisonCells=>PrisonGround?.above;
        Fitting PrisonReviewGate(int i)=>PrisonCells?.items.Find(o=>o.kind==Fixture.InnerDoor&&(i==0?o.X<PrisonCells.x:o.X>PrisonCells.x));
        Fitting PrisonReviewBunk(int i)=>PrisonCells?.items.Find(o=>o.kind==Fixture.Bed&&(i==0?o.X<PrisonCells.x:o.X>PrisonCells.x));
        Fitting PrisonReviewCamera=>PrisonCells?.items.Find(o=>o.label=="Camera feed");
        bool PrisonOwenRescued=>guardPass&&lockdownOverride&&PrisonOwen.aided&&PrisonOwen.joined&&PrisonReviewGate(0)?.state.locked==false;
        bool PrisonReviewOnFoot=>health>0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat;
        bool PrisonOwenLocal
        {
            get
            {
                var p=PrisonOwen;var home=Base(p.homeId);
                return PrisonReviewOnFoot&&level==0&&p.hp>0&&p.level==0&&!p.team&&!p.escort&&!p.courier.Active&&
                    !p.courier.HasCargo&&!p.ride.Active&&!p.stair.Active&&home?.claimed==true&&!home.physicalRaid&&home.warning<=0&&
                    p.Gap(home.X,home.Z)<18&&Range(p.x,p.z)<=2.6f&&Clear(X,Z,p.x,p.z)&&!CourierThreat(p.x,p.z,3);
            }
        }
        bool PrisonReviewRoomClear(int i,bool noPeople)
        {
            var h=PrisonCells;var bed=PrisonReviewBunk(i);if(h==null||bed==null)return false;
            int room=h.Room(bed.X,bed.Z);
            bool InRoom(float x,float z,int floor)=>floor==h.Level&&h.Contains(x,z)&&h.Room(x,z)==room;
            return !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&InRoom(e.x,e.z,e.level))&&
                (!noPeople||!camp.people.Exists(p=>p.hp>0&&InRoom(p.x,p.z,p.level)));
        }
        bool PrisonReviewNear(Fitting o)
        {
            return o!=null&&PrisonReviewOnFoot&&level==o.house.Level&&o.house.Contains(X,Z)&&
                o.house.Room(X,Z)==o.house.Room(o.X,o.Z)&&Range(o.X,o.Z)<=2&&o.house.Sight(X,Z,o.X,o.Z);
        }
        public bool PrisonReviewActive=>prisonReviewStatus==PrisonReviewOpen&&PrisonOwen.hp>0;
        public bool PrisonReviewAtCamera=>PrisonReviewActive&&(prisonReviewChecks&7)==7&&PrisonCells.Power&&PrisonReviewNear(PrisonReviewCamera)&&
            PrisonReviewRoomClear(0,true)&&PrisonReviewRoomClear(1,true);
        public bool PrisonReviewCanFile(bool open)
        {
            if(!PrisonReviewAtCamera)return false;
            for(int i=0;i<2;i++)
            {
                var gate=PrisonReviewGate(i);
                if(gate==null||gate.state.locked||gate.state.broken||gate.state.boarded||gate.state.open!=open)return false;
            }
            return true;
        }
        public string PrisonReviewLabel=>prisonReviewStatus switch
        {PrisonReviewExit=>"Escape routes left open",PrisonReviewClosed=>"Empty gates closed",PrisonReviewLost=>"Review lost",PrisonReviewOpen=>"Active",_=>"Unheard"};
        public string PrisonReviewObjective
        {
            get
            {
                if((prisonReviewChecks&1)==0)return "Inspect the first cell bunk";
                if((prisonReviewChecks&2)==0)return "Inspect the second cell bunk";
                if((prisonReviewChecks&4)==0)return "Power and inspect the prison camera feed";
                return "Choose how to leave the empty cells";
            }
        }
        public string PrisonReviewInstruction=>prisonReviewStatus switch
        {
            PrisonReviewOpen when (prisonReviewChecks&3)!=3=>"Owen remembers the lockdown. Return to Blackridge, release each original cell gate and inspect the real bunk from inside its cell once no infected remain there.",
            PrisonReviewOpen when (prisonReviewChecks&4)==0=>"Restore the upstairs east breaker and inspect the existing camera feed. The two verified bunk observations will form a record.",
            PrisonReviewOpen=>"Make sure both cells are empty of people and infected. Either open both unlocked gates to preserve escape routes or close both empty gates to slow movement. Return to the powered camera feed and file the matching decision. No gates are locked automatically.",
            PrisonReviewExit=>"Owen's review records two cleared cells and unlocked gates left open. This was their condition when the report was filed, not a promise of permanent safety.",
            PrisonReviewClosed=>"Owen's review records two cleared cells and gates closed but unlocked. This was their condition when the report was filed, not a permanent lock.",
            PrisonReviewLost=>"Owen was lost before his review could be finished. The unfinished record is preserved.",
            _=>"After Owen's original prison rescue, meet him safely at his settlement to hear his optional request."
        };
        void CheckPrisonReview(bool reveal=true,bool notify=true)
        {
            if(prisonReviewStatus==PrisonReviewOpen&&PrisonOwen.hp<=0)
            {
                prisonReviewStatus=PrisonReviewLost;if(tracking==PrisonReviewTracking)tracking=0;
                if(notify)LogEntry("Owen's prison review lost");return;
            }
            if(!reveal||prisonReviewStatus!=0||!PrisonOwenRescued||!PrisonOwenLocal)return;
            prisonReviewStatus=PrisonReviewOpen;
            LogEntry("Owen asks for an empty-cell review at Blackridge");
            if(noticeTime<=.1f)Tell("Owen asks for an empty-cell review at Blackridge");
        }
        bool InspectPrisonReview(Fitting o)
        {
            if(!PrisonReviewActive||o?.house!=PrisonCells)return false;
            int cell=o==PrisonReviewBunk(0)?0:o==PrisonReviewBunk(1)?1:-1;
            if(cell>=0)
            {
                if(!PrisonReviewNear(o)||!PrisonReviewRoomClear(cell,false)||PrisonReviewGate(cell)?.state.locked!=false)
                {Tell("Release and clear this cell before inspecting its bunk");return true;}
                int bit=1<<cell;
                if((prisonReviewChecks&bit)==0)
                {prisonReviewChecks|=bit;LogEntry(cell==0?"First prison cell checked":"Second prison cell checked");}
                Tell(cell==0?"First prison cell checked":"Second prison cell checked");return true;
            }
            if(o!=PrisonReviewCamera)return false;
            if((prisonReviewChecks&3)!=3||!PrisonCells.Power||!PrisonReviewNear(o))
            {Tell("Inspect both bunks and power the camera feed first");return true;}
            if((prisonReviewChecks&4)==0){prisonReviewChecks|=4;LogEntry("Prison camera feed checked");}
            Tell("Prison camera feed checked");return true;
        }
        public bool TrackPrisonReview()
        {
            if(!PrisonReviewActive)return false;tracking=PrisonReviewTracking;pin=-1;ClearGuide();return true;
        }
        public bool PrisonReviewDestination(out float x,out float z)
        {
            x=z=0;if(!PrisonReviewActive)return false;
            Fitting target;
            if(level!=PrisonCells.Level)
                target=level!=0?ByKey(level)?.Find(Fixture.Stairs):PrisonGround.Find(Fixture.Stairs);
            else if((prisonReviewChecks&3)!=3)
            {
                int i=(prisonReviewChecks&1)==0?0:1;var gate=PrisonReviewGate(i);
                target=gate?.state.locked==true?gate:PrisonReviewBunk(i);
            }
            else target=!PrisonCells.Power?PrisonCells.Find(Fixture.Panel):PrisonReviewCamera;
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public string FilePrisonReview(bool leaveOpen)
        {
            CheckPrisonReview(false);
            if(prisonReviewStatus==PrisonReviewExit||prisonReviewStatus==PrisonReviewClosed)return "Prison review already filed";
            if(!PrisonReviewCanFile(leaveOpen))return "Return to the powered camera with both empty gates in the chosen state";
            prisonReviewStatus=leaveOpen?PrisonReviewExit:PrisonReviewClosed;
            if(tracking==PrisonReviewTracking)tracking=0;
            LogEntry(leaveOpen?"Blackridge review filed: unlocked escape routes":"Blackridge review filed: empty gates closed");
            return "Prison review filed";
        }
        void RestorePrisonReview()
        {
            if(prisonReviewStatus<0||prisonReviewStatus>PrisonReviewLost||prisonReviewStatus==PrisonReviewOpen&&!PrisonOwenRescued)
                prisonReviewStatus=0;
            prisonReviewChecks&=7;
            if((prisonReviewChecks&3)!=3)prisonReviewChecks&=3;
            if(prisonReviewStatus==0)prisonReviewChecks=0;
            if((prisonReviewStatus==PrisonReviewExit||prisonReviewStatus==PrisonReviewClosed)&&prisonReviewChecks!=7)
                {prisonReviewStatus=0;prisonReviewChecks=0;}
            CheckPrisonReview(false,false);
            if(!PrisonReviewActive&&tracking==PrisonReviewTracking)tracking=0;
        }
    }
}
