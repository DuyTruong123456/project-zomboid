using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int MarcusWatchTracking=19,MarcusWatchOpen=1,MarcusWatchCaution=2,MarcusWatchNoneSeen=3,MarcusWatchLost=4;
        public int marcusWatchStatus,marcusWatchBase=-1,marcusWatchCount,marcusWatchSurveyCount=-1;
        public float marcusWatchX,marcusWatchZ,marcusWatchAt,marcusWatchSurveyAt;
        [NonSerialized] bool marcusWatchResurvey;
        public Resident WatchMarcus=>camp.people[1];
        public Settlement MarcusWatchBase=>Base(marcusWatchBase);
        bool MarcusWatchRescued=>WatchMarcus.joined&&WatchMarcus.aided;
        bool MarcusWatchOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!HandsBusy;
        float MarcusSurveyVisibility=>(Night?8.5f:14f)*(Raining?.78f:1);
        public bool MarcusWatchActive=>marcusWatchStatus==MarcusWatchOpen&&WatchMarcus.hp>0&&MarcusWatchBase!=null;
        bool MarcusWatchMeet
        {
            get
            {
                var p=WatchMarcus;var b=Base(p.homeId);
                return MarcusWatchOnFoot&&!Combat&&p.hp>0&&p.level==0&&!p.team&&!p.escort&&!p.courier.Active&&!p.courier.HasCargo&&
                    !p.ride.Active&&!p.stair.Active&&b?.claimed==true&&!b.physicalRaid&&b.warning<=0&&p.Gap(b.X,b.Z)<18&&
                    Range(p.x,p.z)<=2.6f&&Clear(X,Z,p.x,p.z)&&!CourierThreat(p.x,p.z,3);
            }
        }
        public bool MarcusSurveyReady=>MarcusWatchActive&&MarcusWatchOnFoot&&Range(marcusWatchX,marcusWatchZ)<=Math.Min(7.5f,MarcusSurveyVisibility)&&
            Distance(X,Z,MarcusWatchBase.GateX,MarcusWatchBase.GateZ)>=2&&VisualClear(X,Z,marcusWatchX,marcusWatchZ)&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&Range(e.x,e.z)<2.5f);
        public bool MarcusWatchReady=>MarcusWatchActive&&marcusWatchSurveyCount>=0&&MarcusWatchMeet;
        public string MarcusWatchLabel=>marcusWatchStatus switch
        {MarcusWatchOpen=>marcusWatchSurveyCount<0?"Active":"RETURN",MarcusWatchCaution=>"Caution report filed",MarcusWatchNoneSeen=>"No infected seen report filed",MarcusWatchLost=>"Watch report lost",_=>"Unheard"};
        public string MarcusWatchObjective=>marcusWatchSurveyCount<0||marcusWatchResurvey?"Survey Marcus's last sighting":"Report your actual observation to Marcus";
        public string MarcusWatchInstruction=>marcusWatchStatus switch
        {
            MarcusWatchOpen when marcusWatchSurveyCount<0=>"Marcus personally spotted a group of infected while on guard. Approach the last known sighting on foot, away from the gate. Survey from a safe nearby viewing point with a clear line of sight; do not approach within bite range.",
            MarcusWatchOpen=>"Return safely to Marcus and file what you actually saw. You may survey again if the situation changes: report danger seen or none seen. No visible infected does not prove the road is safe.",
            MarcusWatchCaution=>"The historical route survey recorded infected still visible. The report advises caution; their present locations may already have changed.",
            MarcusWatchNoneSeen=>"The historical route survey recorded no visible infected. This is not a guarantee that the route is safe now, or that unseen infected were absent.",
            MarcusWatchLost=>"Marcus was lost before the route report could be filed.",
            _=>"Rescue Marcus, assign him as a guard, and remain near his settlement when he genuinely spots at least two infected to discover this optional route report."
        };
        // Called only from the real local guard scan, and independently checks
        // Marcus' own visual observation rather than attributing other guards'
        // sightings to him. No additional enemy or encounter is generated.
        void MarcusWatchSignal(Settlement b,List<Resident> guards,float visibility,bool remote)
        {
            if(marcusWatchStatus!=0||remote||!MarcusWatchRescued||!guards.Contains(WatchMarcus)||
                level!=0||Range(b.X,b.Z)>=24)return;
            var p=WatchMarcus;Infected nearest=null;float nearestRange=float.MaxValue;int count=0;
            foreach(var e in enemies)
            {
                if(e.hp<=0||e.level!=0||e.zooHealthy||e.Hidden||e.stair.InFlight||
                    Distance(e.x,e.z,b.GateX,b.GateZ)>visibility+8)continue;
                float gap=p.Gap(e.x,e.z);
                if(gap>visibility||!VisualClear(p.x,p.z,e.x,e.z))continue;
                count++;if(gap<nearestRange){nearest=e;nearestRange=gap;}
            }
            if(count<2||nearest==null)return;
            marcusWatchStatus=MarcusWatchOpen;marcusWatchBase=b.id;marcusWatchCount=count;
            marcusWatchX=nearest.x;marcusWatchZ=nearest.z;marcusWatchAt=WatchNow;
            marcusWatchSurveyCount=-1;marcusWatchSurveyAt=0;
            LogEntry("Marcus personally spotted a group at the route");
            if(noticeTime<=.1f)Tell("Marcus personally spotted a group at the route");
        }
        public string SurveyMarcusWatch()
        {
            if(!MarcusSurveyReady)return "Approach the sighting with a clear view and safe distance";
            int count=0;float visibility=MarcusSurveyVisibility;
            foreach(var e in enemies)
            {
                if(e.hp<=0||e.level!=0||e.zooHealthy||e.Hidden||e.stair.InFlight||
                    Distance(e.x,e.z,marcusWatchX,marcusWatchZ)>12||Range(e.x,e.z)>visibility||!VisualClear(X,Z,e.x,e.z))continue;
                count++;
            }
            marcusWatchSurveyCount=count;marcusWatchSurveyAt=WatchNow;marcusWatchResurvey=false;
            LogEntry(count>0?"Route survey: infected still visible":"Route survey: no infected visible");
            return count>0?"Infected seen in route survey":"No infected seen in route survey";
        }
        public bool TrackMarcusWatch()
        {
            if(!MarcusWatchActive)return false;marcusWatchResurvey=false;tracking=MarcusWatchTracking;pin=-1;ClearGuide();return true;
        }
        public bool TrackMarcusSighting()
        {
            if(!TrackMarcusWatch())return false;marcusWatchResurvey=true;return true;
        }
        public bool MarcusWatchDestination(out float x,out float z)
        {
            x=z=0;if(!MarcusWatchActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            if(marcusWatchSurveyCount<0||marcusWatchResurvey){x=marcusWatchX;z=marcusWatchZ;return true;}
            var p=WatchMarcus;var b=Base(p.homeId);if(b==null)return false;
            if(p.level==0&&!p.team&&!p.escort&&!p.courier.Active&&p.Gap(b.X,b.Z)<18){x=p.x;z=p.z;return true;}
            x=b.GateX;z=b.GateZ;return true;
        }
        public string FileMarcusWatch(bool caution)
        {
            CheckMarcusWatch();
            if(marcusWatchStatus==MarcusWatchCaution||marcusWatchStatus==MarcusWatchNoneSeen)return "Watch report already filed";
            if(!MarcusWatchReady||caution!=(marcusWatchSurveyCount>0))return "Meet Marcus safely and file the matching observation";
            marcusWatchStatus=caution?MarcusWatchCaution:MarcusWatchNoneSeen;
            if(tracking==MarcusWatchTracking)tracking=0;
            LogEntry(caution?"Marcus filed a caution route report":"Marcus filed a no-infected-seen route report");
            return MarcusWatchLabel;
        }
        void CheckMarcusWatch(bool notify=true)
        {
            if(marcusWatchStatus==MarcusWatchOpen&&WatchMarcus.hp<=0)
            {
                marcusWatchStatus=MarcusWatchLost;if(tracking==MarcusWatchTracking)tracking=0;
                if(notify)LogEntry("Marcus's watch report lost");
            }
        }
        void RestoreMarcusWatch()
        {
            marcusWatchResurvey=false;
            if(marcusWatchStatus<0||marcusWatchStatus>MarcusWatchLost||marcusWatchStatus==MarcusWatchOpen&&!MarcusWatchRescued)marcusWatchStatus=0;
            if(marcusWatchStatus!=0&&(MarcusWatchBase==null||marcusWatchCount<2||marcusWatchCount>512||
                !(Math.Abs(marcusWatchX)<=County.Edge&&Math.Abs(marcusWatchZ)<=County.Edge)||
                !(marcusWatchAt>0&&marcusWatchAt<=WatchNow+1)))marcusWatchStatus=0;
            if(marcusWatchSurveyCount< -1||marcusWatchSurveyCount>512||marcusWatchSurveyCount>=0&&
                !(marcusWatchSurveyAt>=marcusWatchAt&&marcusWatchSurveyAt<=WatchNow+1))
            {marcusWatchSurveyCount=-1;marcusWatchSurveyAt=0;}
            if(marcusWatchStatus==MarcusWatchCaution&&marcusWatchSurveyCount<=0||marcusWatchStatus==MarcusWatchNoneSeen&&marcusWatchSurveyCount!=0)
                marcusWatchStatus=0;
            if(marcusWatchStatus==0)
            {marcusWatchBase=-1;marcusWatchCount=0;marcusWatchX=marcusWatchZ=marcusWatchAt=marcusWatchSurveyAt=0;marcusWatchSurveyCount=-1;}
            CheckMarcusWatch(false);
            if(!MarcusWatchActive&&tracking==MarcusWatchTracking)tracking=0;
        }
    }
}
