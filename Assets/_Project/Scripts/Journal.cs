using System;
using System.Collections.Generic;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public string callsign="Morgan";
        public float elapsed,pressure=1;
        // Existing save ordinals 0-3 remain Normal/Hard/Nightmare/Custom.
        public const int BabyDifficulty=4;
        public int difficulty,tracking,pin=-1;
        public bool BabyMode=>difficulty==BabyDifficulty;
        public static bool ValidDifficulty(int value)=>value>=0&&value<=BabyDifficulty;
        public void MaintainBabyNeeds(){if(BabyMode){hunger=0;thirst=0;}}
        bool BabyPassive(Infected actor)=>BabyMode&&actor!=null&&!actor.zooHealthy&&!actor.wildDeer;
        void FreezeBabyInfected(Infected actor)
        {
            if(!BabyPassive(actor)||actor.hp<=0)return;
            actor.EndFeeding();
            actor.intent=Intent.Idle;actor.memory=actor.wind=actor.heardWeight=0;
            actor.tx=actor.x;actor.tz=actor.z;actor.rushTime=actor.callDelay=actor.breachInterest=actor.breachSwing=0;
            if(actor.stair.Active)actor.stair.Clear();
            if(actor.Hidden)actor.injury=Affliction.Normal;
        }
        public List<string> entries=new();
        public int Stage=>!Kit?0:!Done?1:!rested?2:!transmitted?3:!pump?4:5;
        public bool HasPin=>pin>=0 && pin<marks.Count;
        public bool HasCustomPin=>HasPin&&marks[pin].UserNamed;
        public bool ShowClinicTargetLabel=>tracking==0&&!HasPin&&!HasGuide&&Stage==0&&!visited.Contains(-1);
        public string Objective=>HasPin?marks[pin].text:HasGuide?TrailGuide.Name(guideTracking):StoryObjective;
        string StoryObjective=>tracking switch {
            1=>"Scout the county   "+explored.Count+" / 9",2=>"Clear walkers   "+Math.Min(kills,5)+" / 5",
            RainMissionTracking=>RainMissionObjective,CourierMissionTracking=>CourierMissionObjective,PersonalStoryTracking=>PersonalStoryObjective,BlackoutMissionTracking=>PumpBlackoutObjective,CommunityAidTracking=>CommunityAidObjective,RaidRecoveryTracking=>RaidRecoveryObjective,MedicalAppealTracking=>MedicalAppealObjective,FlightReliefTracking=>FlightReliefObjective,RecoveryEpilogueTracking=>RecoveryEpilogueObjective,ReadingCornerTracking=>ReadingCornerObjective,ResponseEngineTracking=>ResponseEngineObjective,PondSurveyTracking=>PondSurveyObjective,PrisonReviewTracking=>PrisonReviewObjective,RegentVigilTracking=>RegentVigilObjective,LinhGardenTracking=>LinhGardenObjective,IrisAuditTracking=>IrisAuditObjective,MarcusWatchTracking=>MarcusWatchObjective,FortMissionTracking=>FortMissionObjective,HenReportTracking=>HenReportObjective,MaraWardTracking=>MaraWardObjective,EliShiftTracking=>EliShiftObjective,MorganRefugeTracking=>MorganRefugeObjective,IrisDispatchTracking=>IrisDispatchObjective,NoaWaystationTracking=>NoaWaystationObjective,CalderStationTracking=>CalderStationObjective,InezRouteTracking=>InezRouteObjective,AlderMapTracking=>AlderMapObjective,NoaWinterTracking=>NoaWinterObjective,EliWeatherTracking=>EliWeatherObjective,CalderMillTracking=>CalderMillObjective,IrisExitTracking=>IrisExitObjective,MaraFollowTracking=>MaraFollowObjective,MorganLunchTracking=>MorganLunchObjective,GardenDroughtTracking=>GardenDroughtObjective,ColdChainTracking=>ColdChainObjective,NoaWildTracking=>NoaWildObjective,EliGridTracking=>EliGridObjective,CalderWeatherTracking=>CalderWeatherObjective,MorganReadingTracking=>MorganReadingObjective,MaraFieldTracking=>MaraFieldObjective,IrisHandoverTracking=>IrisHandoverObjective,CalderRoadTracking=>CalderRoadObjective,NoaTraceTracking=>NoaTraceObjective,MorganGardenTracking=>MorganGardenObjective,EliBackupTracking=>EliBackupObjective,MaraSupplyTracking=>MaraSupplyObjective,IrisReturnTracking=>IrisReturnObjective,LastShiftTracking=>LastShiftTrackedObjective,
            _=>Stage>=5?CampaignObjective:Stage==2 && boards==0 && bag.Count(Item.Wood)==0?"Find planks at the timber yard":Stage==3 && bag.Count(Item.Radio)==0?"Find a radio at West relay":Stage==3 && bag.Count(Item.Parts)<2?"Collect scrap for the radio":Goal.Split('·')[0].Trim()};
        public bool Destination(out float x,out float z)
        {
            x=z=0;
            if(HasPin){x=marks[pin].x;z=marks[pin].z;return true;}
            if(HasGuide)return GuideSpot(guideTracking,out x,out z);
            if(tracking==RainMissionTracking)return RainMissionDestination(out x,out z);
            if(tracking==CourierMissionTracking)return CourierMissionDestination(out x,out z);
            if(tracking==PersonalStoryTracking)return PersonalStoryDestination(out x,out z);
            if(tracking==BlackoutMissionTracking)return PumpBlackoutDestination(out x,out z);
            if(tracking==CommunityAidTracking)return CommunityAidDestination(out x,out z);
            if(tracking==RaidRecoveryTracking)return RaidRecoveryDestination(out x,out z);
            if(tracking==MedicalAppealTracking)return MedicalAppealDestination(out x,out z);
            if(tracking==FlightReliefTracking)return FlightReliefDestination(out x,out z);
            if(tracking==RecoveryEpilogueTracking)return RecoveryEpilogueDestination(out x,out z);
            if(tracking==ReadingCornerTracking)return ReadingCornerDestination(out x,out z);
            if(tracking==ResponseEngineTracking)return ResponseEngineDestination(out x,out z);
            if(tracking==PondSurveyTracking)return PondSurveyDestination(out x,out z);
            if(tracking==PrisonReviewTracking)return PrisonReviewDestination(out x,out z);
            if(tracking==RegentVigilTracking)return RegentVigilDestination(out x,out z);
            if(tracking==LinhGardenTracking)return LinhGardenDestination(out x,out z);
            if(tracking==IrisAuditTracking)return IrisAuditDestination(out x,out z);
            if(tracking==MarcusWatchTracking)return MarcusWatchDestination(out x,out z);
            if(tracking==FortMissionTracking)return FortMissionDestination(out x,out z);
            if(tracking==HenReportTracking)return HenReportDestination(out x,out z);
            if(tracking==MaraWardTracking)return MaraWardDestination(out x,out z);
            if(tracking==EliShiftTracking)return EliShiftDestination(out x,out z);
            if(tracking==MorganRefugeTracking)return MorganRefugeDestination(out x,out z);
            if(tracking==IrisDispatchTracking)return IrisDispatchDestination(out x,out z);
            if(tracking==NoaWaystationTracking)return NoaWaystationDestination(out x,out z);
            if(tracking==CalderStationTracking)return CalderStationDestination(out x,out z);
            if(tracking==InezRouteTracking)return InezRouteDestination(out x,out z);
            if(tracking==AlderMapTracking)return AlderMapDestination(out x,out z);
            if(tracking==NoaWinterTracking)return NoaWinterDestination(out x,out z);
            if(tracking==EliWeatherTracking)return EliWeatherDestination(out x,out z);
            if(tracking==CalderMillTracking)return CalderMillDestination(out x,out z);
            if(tracking==IrisExitTracking)return IrisExitDestination(out x,out z);
            if(tracking==MaraFollowTracking)return MaraFollowDestination(out x,out z);
            if(tracking==ColdChainTracking)return ColdChainDestination(out x,out z);
            if(tracking==NoaWildTracking)return NoaWildDestination(out x,out z);
            if(tracking==EliGridTracking)return EliGridDestination(out x,out z);
            if(tracking==CalderWeatherTracking)return CalderWeatherDestination(out x,out z);
            if(tracking==MorganReadingTracking)return MorganReadingDestination(out x,out z);
            if(tracking==MaraFieldTracking)return MaraFieldDestination(out x,out z);
            if(tracking==IrisHandoverTracking)return IrisHandoverDestination(out x,out z);
            if(tracking==CalderRoadTracking)return CalderRoadDestination(out x,out z);
            if(tracking==NoaTraceTracking)return NoaTraceDestination(out x,out z);
            if(tracking==MorganGardenTracking)return MorganGardenDestination(out x,out z);
            if(tracking==EliBackupTracking)return EliBackupDestination(out x,out z);
            if(tracking==MaraSupplyTracking)return MaraSupplyDestination(out x,out z);
            if(tracking==IrisReturnTracking)return IrisReturnDestination(out x,out z);
            if(tracking==LastShiftTracking)return LastShiftDestination(out x,out z);
            if(tracking==GardenDroughtTracking)return GardenDroughtDestination(out x,out z);
            if(tracking==MorganLunchTracking)return MorganLunchDestination(out x,out z);
            if(tracking!=0)return false;
            switch(Stage)
            {
                case 0:x=14;break;
                case 1:x=4;break;
                case 2:if(boards>0){x=-2.9f;z=1.8f;}else if(bag.Count(Item.Wood)==0)z=14;else x=4;break;
                case 3:if(bag.Count(Item.Radio)==0)x=-16;else if(bag.Count(Item.Parts)<2){x=16;z=-14;}break;
                case 4:x=-16;z=14;break;
                default:return CampaignDestination(out x,out z);
            }
            return true;
        }
        public void LogEntry(string value)
        {
            if(string.IsNullOrEmpty(value))return;
            string line=$"{day:00}   {(int)minutes/60:00}:{(int)minutes%60:00}    {value}";
            if(entries.Count>0 && entries[0]==line)return;
            if(entries.Count>=80)entries.RemoveAt(entries.Count-1);
            entries.Insert(0,line);
        }
        [NonSerialized] int lastStage=-1,lastKills,lastAreas;
        [NonSerialized] public float eventTime;
        [NonSerialized] public string eventText;
        void Milestone(string value){LogEntry(value);eventText=value;eventTime=3;ObserveMissionSkillPoints();}
        public void Progress()
        {
            if(lastStage>=0)
            {
                if(lastKills<5 && kills>=5){Milestone("Five walkers down");if(tracking==2)tracking=0;}
                if(lastAreas<9 && explored.Count==9){Milestone("All sectors surveyed");if(tracking==1)tracking=0;}
                if(Stage!=lastStage)Milestone(Stage==5?"Water restored":StoryObjective);
            }
            CheckFieldLeadPosition();MissionProgress();PersonalStoryProgress();ObservePumpBlackout();CommunityRequestCheck();CheckRaidRecovery();CheckMedicalAppeal();CheckReadingCorner();CheckResponseEngine();CheckPrisonReview();CheckRegentVigil();CheckLinhGarden();CheckIrisAudit();CheckIrisDispatch();CheckIrisExit();CheckMaraFollow();CheckMorganLunch();CheckGardenDrought();CheckColdChain();CheckMarcusWatch();CheckHenReport();ObserveMissionSkillPoints();
            lastStage=Stage;lastKills=kills;lastAreas=explored.Count;
        }
    }
}
