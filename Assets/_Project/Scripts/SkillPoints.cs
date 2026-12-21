using System;

namespace Greywood
{
    // Point-spend paths are distinct from the three skill-by-use XP categories.
    public enum TalentPath { Trailcraft, Care, Workshop, Endurance, Scavenging, Nutrition, Weatherwise }
    public static class TalentScreenLayout
    {
        public const int SpecializationPerPage=3,SpecializationFirstPath=3;
        public const float SpecializationCardHeight=128,SpentRowHeight=43;
        public static int SpecializationPageCount=>(Expedition.TalentPathCount-SpecializationFirstPath+SpecializationPerPage-1)/SpecializationPerPage;
        public static int SpecializationPage(int index)=>Math.Max(0,(index-SpecializationFirstPath)/SpecializationPerPage);
        public static int SpecializationFirst(int page)=>SpecializationFirstPath+Math.Max(0,Math.Min(SpecializationPageCount-1,page))*SpecializationPerPage;
        public static int SpecializationEnd(int page)=>Math.Min(Expedition.TalentPathCount,SpecializationFirst(page)+SpecializationPerPage);
        public static float SpecializationY(int index)=>251+((index-SpecializationFirstPath)%SpecializationPerPage)*131;
        public static float SpentY(int index)=>299+index*46;
    }
    public sealed partial class Expedition
    {
        // Claims are append-only save fields. Currency derives from those finite
        // verified rewards, never from an independent, resettable balance.
        public int skillPointDistricts,skillPointLandmarks,skillPointMissions,skillPointLeads;
        public bool skillPersonalStoryRewarded;
        public const int TalentPathCount=7;
        public int[] skillPointTalents=new int[TalentPathCount];
        public const int MaximumTalentRank=3;
        static readonly int[] TalentCosts={3,5,7};

        // The home district (4) and starting safehouse are supplied by a fresh
        // save, so neither is credited. These are the actual map POI visit IDs,
        // not a new proximity trigger or reward for revealing a UI marker.
        const int DistrictRewardMask=511^(1<<4);
        const int MissionRewardCount=20,LeadRewardCount=6;
        static readonly int[] SkillLandmarks=
        {
            -1,Parcel.Mercy,Parcel.Police,Parcel.FireStation,Parcel.School,Parcel.Prison,Parcel.Mall,
            Parcel.Cinema,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.Zoo,Parcel.TestZone,
            Reedwater.ForestVisit,Reedwater.PondVisit,Reedwater.Cabin,Foxglove.Hut,RailYard.Id,
            Rainbreak.Lodge,OrchardTrade.House,DuskWatch.Cottage
        };
        static int Bits(int value)
        {
            int result=0;uint n=(uint)value;
            while(n!=0){n&=n-1;result++;}
            return result;
        }
        static int Mask(int count)=>(1<<count)-1;
        public int ExplorationSkillPoints=>Bits(skillPointDistricts&DistrictRewardMask)+Bits(skillPointLandmarks&Mask(SkillLandmarks.Length));
        public int MissionSkillPoints=>2*Bits(skillPointMissions&Mask(MissionRewardCount))+Bits(skillPointLeads&Mask(LeadRewardCount))+(skillPersonalStoryRewarded?3:0);
        public int SkillPointsEarned=>ExplorationSkillPoints+MissionSkillPoints+TrainingSkillPoints;
        public static int MaximumSkillPoints=>Bits(DistrictRewardMask)+SkillLandmarks.Length+2*MissionRewardCount+LeadRewardCount+3+TrainingNoteCount;
        public int TalentRank(PlayerSkill kind)=>(uint)kind<3?TalentRank((TalentPath)kind):0;
        public int TalentRank(TalentPath kind)=>skillPointTalents!=null&&(uint)kind<TalentPathCount&&(uint)kind<skillPointTalents.Length
            ?Math.Max(0,Math.Min(MaximumTalentRank,skillPointTalents[(int)kind])):0;
        public int TalentSpent(TalentPath path)
        {
            int spent=0;
            for(int n=0;n<TalentRank(path);n++)spent+=TalentCosts[n];
            return spent;
        }
        public int SkillPointsSpent
        {
            get
            {
                int spent=0;
                for(int i=0;i<TalentPathCount;i++)spent+=TalentSpent((TalentPath)i);
                return spent;
            }
        }
        public int SkillPointsAvailable=>Math.Max(0,SkillPointsEarned-SkillPointsSpent);
        public int SkillPointCost(PlayerSkill kind)=>(uint)kind<3?SkillPointCost((TalentPath)kind):0;
        public int SkillPointCost(TalentPath kind)=>((uint)kind>=TalentPathCount||TalentRank(kind)>=MaximumTalentRank)?0:TalentCosts[TalentRank(kind)];
        public static string TalentName(TalentPath kind)=>kind switch
        {TalentPath.Endurance=>"Endurance",TalentPath.Scavenging=>"Scavenging",TalentPath.Nutrition=>"Nutrition",TalentPath.Weatherwise=>"Weatherwise",_=>SkillName((PlayerSkill)kind)};
        public float SprintStaminaMultiplier=>1-.05f*TalentRank(TalentPath.Endurance);
        public float SearchDurationMultiplier=>1-.07f*TalentRank(TalentPath.Scavenging);
        public const int FreshMealBaseRelief=68,NutritionReliefPerRank=3;
        public int FreshMealHungerRelief=>FreshMealBaseRelief+NutritionReliefPerRank*TalentRank(TalentPath.Nutrition);
        public const int WeatherCareBaseMinutes=15,WeatherCareMinutesPerRank=2;
        public int WeatherCareMinutes=>WeatherCareBaseMinutes-WeatherCareMinutesPerRank*TalentRank(TalentPath.Weatherwise);
        // New talent ranks coexist with skill-by-use XP: they do not create XP,
        // bypass its daily cap, reset its ranks, or turn old saves into new runs.
        public bool TrainTalent(PlayerSkill kind)=>(uint)kind<3&&TrainTalent((TalentPath)kind);
        public bool TrainTalent(TalentPath kind)
        {
            int cost=SkillPointCost(kind);
            if(health<=0||cost==0||skillPointTalents==null||skillPointTalents.Length!=TalentPathCount)return false;
            if(SkillPointsAvailable<cost){Tell("Not enough skill points");return false;}
            skillPointTalents[(int)kind]++;
            Tell("Talent developed • "+TalentName(kind));
            return true;
        }
        void ReportSkillPoints(int before,bool notify)
        {
            int gained=SkillPointsEarned-before;
            // Currency feedback is a separate, short-lived HUD badge. It must
            // never occupy the general notice channel used by wounded/thirsty
            // companions or urgent environmental warnings.
            if(notify&&gained>0)
            {
                if(skillPointNoticeTime<=0)skillPointNoticeGain=0;
                skillPointNoticeGain+=gained;skillPointNoticeTime=4;
            }
        }
        [NonSerialized] public float skillPointNoticeTime;
        [NonSerialized] public int skillPointNoticeGain;
        void TickSkillPointNotice(double seconds)
        {
            skillPointNoticeTime=Math.Max(0,skillPointNoticeTime-(float)seconds);
            if(skillPointNoticeTime<=0)skillPointNoticeGain=0;
        }
        [NonSerialized] int skillLastDistrictCount=-1,skillLastVisitCount=-1;
        void ObserveExplorationSkillPoints(bool notify=true)
        {
            if(explored==null||visited==null)return;
            // Only rescan the immutable discovery ledger on first read/new visits.
            if(skillLastDistrictCount==explored.Count&&skillLastVisitCount==visited.Count)return;
            skillLastDistrictCount=explored.Count;skillLastVisitCount=visited.Count;
            int before=SkillPointsEarned;
            foreach(int district in explored)if((uint)district<9&&district!=4)skillPointDistricts|=1<<district;
            for(int i=0;i<SkillLandmarks.Length;i++)if(visited.Contains(SkillLandmarks[i]))skillPointLandmarks|=1<<i;
            ReportSkillPoints(before,notify);
        }
        void ObserveMissionSkillPoints(bool notify=true)
        {
            int before=SkillPointsEarned;
            // Campaign chapters advance only on the existing real objectives.
            // If several were already done, credit each completed chapter once.
            int completed=Math.Max(0,Math.Min(9,CampaignChapter));
            for(int i=0;i<completed;i++)skillPointMissions|=1<<i;
            if(explored!=null)
            {
                int surveyedMask=0;
                foreach(int district in explored)if((uint)district<9)surveyedMask|=1<<district;
                if(surveyedMask==511)skillPointMissions|=1<<9;
            }
            if(kills>=5)skillPointMissions|=1<<10;
            if(rainMission==3)skillPointMissions|=1<<11;
            if(Hiker?.joined==true)skillPointMissions|=1<<12;
            if(traderReliefDone)skillPointMissions|=1<<13;
            if(recoveryGoalAchieved)skillPointMissions|=1<<14;
            if(mercyClinicBatches>0)skillPointMissions|=1<<15;
            if(waterGridLinks!=null&&waterGridLinks.Count>0)skillPointMissions|=1<<16;
            // Only the first genuinely assisted courier return or cargo recovery earns credit.
            if(camp?.people?.Exists(p=>p.courierIncident==CourierReturned||p.courierIncident==CourierCargoRecovered)==true)skillPointMissions|=1<<17;
            if(PumpBlackoutCompleted)skillPointMissions|=1<<18;
            if(communityAidEverFulfilled)skillPointMissions|=1<<19;
            for(int id=RangerLead;id<=ReconLead;id++)
                if(FieldLeadPaidDay(id)>0)skillPointLeads|=1<<(id-RangerLead);
            ReportSkillPoints(before,notify);
        }
        // Called only from a completed personal storyline. No assumption about
        // character-origin IDs or UI tracking; the separate story owns completion.
        public bool AwardPersonalStoryOnce(bool notify=true)
        {
            if(skillPersonalStoryRewarded)return false;
            int before=SkillPointsEarned;skillPersonalStoryRewarded=true;
            ReportSkillPoints(before,notify);return true;
        }
        void RestoreSkillPoints()
        {
            if(PersonalStoryCompleted)skillPersonalStoryRewarded=true;
            skillPointDistricts&=DistrictRewardMask;
            skillPointLandmarks&=Mask(SkillLandmarks.Length);
            skillPointMissions&=Mask(MissionRewardCount);
            skillPointLeads&=Mask(LeadRewardCount);
            skillPointTraining&=Mask(TrainingNoteCount);
            if(skillPointTalents==null)skillPointTalents=new int[TalentPathCount];
            else if(skillPointTalents.Length!=TalentPathCount)Array.Resize(ref skillPointTalents,TalentPathCount);
            for(int i=0;i<TalentPathCount;i++)skillPointTalents[i]=Math.Max(0,Math.Min(MaximumTalentRank,skillPointTalents[i]));
            // Legacy saves are retroactively credited for their existing visited
            // and completed objectives, without new notifications or duplicate payout.
            skillLastDistrictCount=skillLastVisitCount=-1;
            ObserveExplorationSkillPoints(false);ObserveMissionSkillPoints(false);
            // A malformed or edited purchase history cannot produce negative
            // points or retain a talent it couldn't afford. Valid saves never enter this loop.
            for(int i=TalentPathCount-1;i>=0&&SkillPointsSpent>SkillPointsEarned;i--)
                while(skillPointTalents[i]>0&&SkillPointsSpent>SkillPointsEarned)skillPointTalents[i]--;
        }
    }
}
