using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int PondSurveyTracking=14,PondSurveyOut=1,PondSurveyBack=2,PondSurveyReport=3,PondSurveyDone=4;
        // Normal calendar rain reaches ~55–58 from starting 50. The existing
        // High water label at 75 is not a prerequisite for this local survey.
        public const float PondSurveyThreshold=52,PondSurveyOuter=Reedwater.PierEnd-.45f,PondSurveyInner=Reedwater.PierStart+.82f;
        public int pondSurveyStatus;
        public float pondSurveyReading;
        // In-flight legs are intentionally transient: loading a save resumes
        // the current objective from its physical endpoint, never crediting a
        // teleport or a discontinuous position as a completed traversal.
        [NonSerialized] bool pondSurveyLeg;
        [NonSerialized] float pondSurveyLastX,pondSurveyLastZ;
        public bool PondSurveyActive=>pondSurveyStatus>=PondSurveyOut&&pondSurveyStatus<=PondSurveyReport;
        bool PondSurveyOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat;
        bool PondSurveyPier(float x,float z)=>Reedwater.Pier(x,z)&&Math.Abs(z-Reedwater.Z)<=.9f;
        Fitting PondSurveyCabinDoor=>ByKey(Reedwater.Cabin)?.Find(Fixture.Door);
        public bool PondSurveyReady=>pondSurveyStatus==PondSurveyReport&&PondSurveyOnFoot&&PondSurveyCabinDoor!=null&&
            Range(PondSurveyCabinDoor.X,PondSurveyCabinDoor.Z)<=2&&!CourierThreat(X,Z,4);
        public string PondSurveyLabel=>pondSurveyStatus==PondSurveyDone?"Survey filed":PondSurveyActive?pondSurveyStatus==PondSurveyReport?"RETURN":"Active":"Unheard";
        public string PondSurveyObjective=>pondSurveyStatus switch
        {
            PondSurveyOut=>pondLevel<PondSurveyThreshold?"Wait for rain-swollen water":pondSurveyLeg?"Walk to the inner boardwalk tip":"Start at the outer boardwalk entrance",
            PondSurveyBack=>pondSurveyLeg?"Return along the boardwalk":"Resume at the inner boardwalk tip",
            PondSurveyReport=>"File the survey at the ranger cabin",
            _=>"Reedwater survey"
        };
        public string PondSurveyInstruction=>pondSurveyStatus switch
        {
            PondSurveyOut=>"The swollen pond reaches beyond its normal waterline. At water level 52 or higher, walk along the real boardwalk from the outer entrance to the inner tip. If the water recedes, wait for more rain. Stay on the boards.",
            PondSurveyBack=>"The live water level is recorded. Walk back along the boardwalk to dry land. A saved or interrupted crossing can resume from its starting endpoint.",
            PondSurveyReport=>"Follow the forest trail to the ranger cabin entrance and file your observation when safe. The record documents real conditions and gives no supplies.",
            PondSurveyDone=>"The ranger survey records a genuine rain-swollen waterline and safe boardwalk return. It preserves a historical observation, not the current water level.",
            _=>"Visit Reedwater Pond when rain has raised its water level to at least 52 to discover this optional survey."
        };
        void CheckPondSurvey()
        {
            if(pondSurveyStatus!=0||pondLevel<PondSurveyThreshold||!PondSurveyOnFoot||!PondNearby||
                !visited.Contains(Reedwater.PondVisit))return;
            pondSurveyStatus=PondSurveyOut;
            LogEntry("Reedwater rose after rain; survey the boardwalk");
            if(noticeTime<=.1f)Tell("Reedwater rose after rain; survey the boardwalk");
        }
        void PondSurveyWalk(float oldX,float oldZ)
        {
            if(pondSurveyStatus!=PondSurveyOut&&pondSurveyStatus!=PondSurveyBack)return;
            bool outward=pondSurveyStatus==PondSurveyOut;
            if(!PondSurveyOnFoot||outward&&pondLevel<PondSurveyThreshold||!PondSurveyPier(oldX,oldZ)||!PondSurveyPier(X,Z)||
                Distance(oldX,oldZ,X,Z)>.5f){pondSurveyLeg=false;return;}
            if(pondSurveyLeg&&Distance(oldX,oldZ,pondSurveyLastX,pondSurveyLastZ)>.32f)pondSurveyLeg=false;
            bool start=outward?oldX>=PondSurveyOuter:oldX<=PondSurveyInner;
            if(start)pondSurveyLeg=true;
            if(!pondSurveyLeg)return;
            pondSurveyLastX=X;pondSurveyLastZ=Z;
            if(outward&&X<=PondSurveyInner)
            {
                pondSurveyReading=pondLevel;pondSurveyStatus=PondSurveyBack;
                LogEntry("Reedwater waterline measured from the boardwalk");
                Tell("Reedwater waterline measured from the boardwalk");
            }
            else if(!outward&&X>=PondSurveyOuter)
            {
                pondSurveyStatus=PondSurveyReport;pondSurveyLeg=false;
                LogEntry("Safe boardwalk return completed");
                Tell("Safe boardwalk return completed");
            }
        }
        public bool TrackPondSurvey()
        {
            if(!PondSurveyActive)return false;
            tracking=PondSurveyTracking;pin=-1;ClearGuide();return true;
        }
        public bool PondSurveyDestination(out float x,out float z)
        {
            x=z=0;if(!PondSurveyActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            if(pondSurveyStatus==PondSurveyReport)
            {var door=PondSurveyCabinDoor;if(door==null)return false;x=door.X;z=door.Z-.8f;return true;}
            x=pondSurveyStatus==PondSurveyOut?(pondSurveyLeg?PondSurveyInner:PondSurveyOuter):(pondSurveyLeg?PondSurveyOuter:PondSurveyInner);
            z=Reedwater.Z;return true;
        }
        public string FilePondSurvey()
        {
            if(pondSurveyStatus==PondSurveyDone)return "Survey already filed";
            if(!PondSurveyActive)return "No active Reedwater survey";
            if(!PondSurveyReady)return "Finish both boardwalk legs and reach the ranger cabin safely";
            pondSurveyStatus=PondSurveyDone;
            if(tracking==PondSurveyTracking)tracking=0;
            LogEntry("Reedwater survey filed at the ranger cabin");
            return "Survey filed";
        }
        void RestorePondSurvey()
        {
            pondSurveyLeg=false;
            if(pondSurveyStatus<0||pondSurveyStatus>PondSurveyDone)pondSurveyStatus=0;
            if(pondSurveyStatus>=PondSurveyBack&&!(pondSurveyReading>=PondSurveyThreshold&&pondSurveyReading<=100))
            {pondSurveyStatus=PondSurveyOut;pondSurveyReading=0;}
            if(pondSurveyStatus<PondSurveyBack)pondSurveyReading=0;
            if(!PondSurveyActive&&tracking==PondSurveyTracking)tracking=0;
        }
    }
}
