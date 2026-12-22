using System;

namespace Greywood
{
    public enum PlayerSkill { Trailcraft, Care, Workshop, Cooking, Fitness, Gardening, Mechanics, Husbandry }
    public sealed partial class Expedition
    {
        public int[] skillExperience=new int[3],skillToday=new int[3];
        public int skillDay;
        public int cookingExperience,cookingToday,cookingDay;
        public int fitnessExperience,fitnessToday,fitnessDay;
        public int gardeningExperience,gardeningToday,gardeningDay;
        public int mechanicsExperience,mechanicsToday,mechanicsDay;
        public int husbandryExperience,husbandryToday,husbandryDay;
        public float fitnessDistance;
        public const float FitnessMetersPerXP=60;
        public float FitnessPracticeDistance=>fitnessDay==day?fitnessDistance:0;
        public float FitnessRecovery=>1+.03f*SkillRank(PlayerSkill.Fitness);
        public const int SkillDailyLimit=5,SkillExperienceLimit=20;
        public static readonly int[] SkillThresholds={0,4,10,SkillExperienceLimit};
        public static string SkillName(PlayerSkill kind)=>kind switch
        {PlayerSkill.Trailcraft=>"Trailcraft",PlayerSkill.Care=>"First aid",PlayerSkill.Cooking=>"Cooking",PlayerSkill.Fitness=>"Fitness",PlayerSkill.Gardening=>"Gardening",PlayerSkill.Mechanics=>"Mechanics",PlayerSkill.Husbandry=>"Husbandry",_=>"Workshop"};
        public int SkillXP(PlayerSkill kind)=>kind==PlayerSkill.Husbandry?husbandryExperience:kind==PlayerSkill.Mechanics?mechanicsExperience:kind==PlayerSkill.Gardening?gardeningExperience:kind==PlayerSkill.Fitness?fitnessExperience:kind==PlayerSkill.Cooking?cookingExperience:skillExperience!=null&&(uint)kind<skillExperience.Length?skillExperience[(int)kind]:0;
        public int SkillDaily(PlayerSkill kind)=>kind==PlayerSkill.Husbandry?(husbandryDay==day?husbandryToday:0):kind==PlayerSkill.Mechanics?(mechanicsDay==day?mechanicsToday:0):kind==PlayerSkill.Gardening?(gardeningDay==day?gardeningToday:0):kind==PlayerSkill.Fitness?(fitnessDay==day?fitnessToday:0):kind==PlayerSkill.Cooking?(cookingDay==day?cookingToday:0):skillDay==day && skillToday!=null && (uint)kind<skillToday.Length?skillToday[(int)kind]:0;
        public int SkillRank(PlayerSkill kind)
        {
            int xp=SkillXP(kind);
            return xp>=SkillExperienceLimit?3:xp>=10?2:xp>=4?1:0;
        }
        public float GatherMultiplier=>1-.06f*SkillRank(PlayerSkill.Trailcraft)-.04f*TalentRank(PlayerSkill.Trailcraft);
        public float QuietFootMultiplier=>1-.07f*SkillRank(PlayerSkill.Trailcraft)-.04f*TalentRank(PlayerSkill.Trailcraft);
        public float WorkshopMultiplier=>1+.08f*SkillRank(PlayerSkill.Workshop)+.05f*TalentRank(PlayerSkill.Workshop);
        public int CareBonus=>SkillRank(PlayerSkill.Care)+TalentRank(PlayerSkill.Care);
        public int CookingMinutes(int original)=>Math.Max(1,original-SkillRank(PlayerSkill.Cooking));
        // Actual sprint distance only, using the same post-displacement
        // movement branch. No menu, time skip, drive, stair or blocked input
        // grants practice. One independent level path, no paid talent points.
        void FitnessPractice(float oldX,float oldZ,bool sprinting)
        {
            if(!sprinting||health<=0||fitnessExperience>=SkillExperienceLimit)return;
            if(fitnessDay!=day){fitnessDay=day;fitnessToday=0;fitnessDistance=0;}
            if(fitnessToday>=SkillDailyLimit)return;
            float distance=Distance(oldX,oldZ,X,Z);
            if(!(distance>.001f&&distance<=.45f))return;
            fitnessDistance+=distance;
            if(fitnessDistance<FitnessMetersPerXP)return;
            fitnessDistance-=FitnessMetersPerXP;
            int old=SkillRank(PlayerSkill.Fitness);fitnessExperience++;fitnessToday++;
            if(fitnessToday>=SkillDailyLimit||fitnessExperience>=SkillExperienceLimit)fitnessDistance=0;
            if(SkillRank(PlayerSkill.Fitness)>old)Milestone(SkillName(PlayerSkill.Fitness)+" improved • rank "+SkillRank(PlayerSkill.Fitness));
        }
        public int GardeningSoilCost=>12-2*SkillRank(PlayerSkill.Gardening);
        bool ManualGardenPractice(Installation plot,Resident worker,bool remote)=>worker==null&&!remote&&simulation==null&&health>0&&
            Current.claimed&&AtCamp&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat&&
            Range(plot.X,plot.Z)<=2.6f&&!CourierThreat(plot.X,plot.Z,3);
        void GainGardeningPractice()
        {
            if(gardeningExperience>=SkillExperienceLimit)return;
            if(gardeningDay!=day){gardeningDay=day;gardeningToday=0;}
            if(gardeningToday>=SkillDailyLimit)return;
            int old=SkillRank(PlayerSkill.Gardening);gardeningExperience++;gardeningToday++;
            if(SkillRank(PlayerSkill.Gardening)>old)Milestone(SkillName(PlayerSkill.Gardening)+" improved • rank "+SkillRank(PlayerSkill.Gardening));
        }
        public int VehicleRepairMinutes(int minutes)=>Math.Max(1,minutes-SkillRank(PlayerSkill.Mechanics));
        void GainHusbandryPractice()
        {
            if(health<=0||husbandryExperience>=SkillExperienceLimit)return;
            if(husbandryDay!=day){husbandryDay=day;husbandryToday=0;}
            if(husbandryToday>=SkillDailyLimit)return;
            int old=SkillRank(PlayerSkill.Husbandry);husbandryExperience++;husbandryToday++;
            if(SkillRank(PlayerSkill.Husbandry)>old)Milestone(SkillName(PlayerSkill.Husbandry)+" improved • rank "+SkillRank(PlayerSkill.Husbandry));
        }
        void GainMechanicsPractice()
        {
            if(health<=0||mechanicsExperience>=SkillExperienceLimit)return;
            if(mechanicsDay!=day){mechanicsDay=day;mechanicsToday=0;}
            if(mechanicsToday>=SkillDailyLimit)return;
            int old=SkillRank(PlayerSkill.Mechanics);mechanicsExperience++;mechanicsToday++;
            if(SkillRank(PlayerSkill.Mechanics)>old)Milestone(SkillName(PlayerSkill.Mechanics)+" improved • rank "+SkillRank(PlayerSkill.Mechanics));
        }
        void GainCookingPractice()
        {
            if(health<=0||cookingExperience>=SkillExperienceLimit)return;
            if(cookingDay!=day){cookingDay=day;cookingToday=0;}
            if(cookingToday>=SkillDailyLimit)return;
            int old=SkillRank(PlayerSkill.Cooking);cookingExperience++;cookingToday++;
            if(SkillRank(PlayerSkill.Cooking)>old)Milestone(SkillName(PlayerSkill.Cooking)+" improved • rank "+SkillRank(PlayerSkill.Cooking));
        }
        void GainSkill(PlayerSkill kind,int amount)
        {
            int i=(int)kind;if(amount<=0 || skillExperience[i]>=SkillExperienceLimit)return;
            if(skillDay!=day){Array.Clear(skillToday,0,skillToday.Length);skillDay=day;}
            int n=Math.Max(0,Math.Min(amount,SkillDailyLimit-skillToday[i]));
            if(n==0)return;
            int old=SkillRank(kind);
            int added=Math.Min(n,SkillExperienceLimit-skillExperience[i]);
            skillExperience[i]+=added;skillToday[i]+=added;
            if(SkillRank(kind)>old)Milestone(SkillName(kind)+" improved • rank "+SkillRank(kind));
        }
        internal void RestorePlayerSkills()
        {
            husbandryExperience=Math.Max(0,Math.Min(SkillExperienceLimit,husbandryExperience));husbandryToday=Math.Max(0,Math.Min(SkillDailyLimit,husbandryToday));
            if(husbandryDay!=day){husbandryDay=day;husbandryToday=0;}
            mechanicsExperience=Math.Max(0,Math.Min(SkillExperienceLimit,mechanicsExperience));mechanicsToday=Math.Max(0,Math.Min(SkillDailyLimit,mechanicsToday));
            if(mechanicsDay!=day){mechanicsDay=day;mechanicsToday=0;}
            gardeningExperience=Math.Max(0,Math.Min(SkillExperienceLimit,gardeningExperience));gardeningToday=Math.Max(0,Math.Min(SkillDailyLimit,gardeningToday));
            if(gardeningDay!=day){gardeningDay=day;gardeningToday=0;}
            fitnessExperience=Math.Max(0,Math.Min(SkillExperienceLimit,fitnessExperience));fitnessToday=Math.Max(0,Math.Min(SkillDailyLimit,fitnessToday));
            if(fitnessDay!=day){fitnessDay=day;fitnessToday=0;fitnessDistance=0;}
            if(!(fitnessDistance>=0&&fitnessDistance<FitnessMetersPerXP)||fitnessToday>=SkillDailyLimit||fitnessExperience>=SkillExperienceLimit)fitnessDistance=0;
            cookingExperience=Math.Max(0,Math.Min(SkillExperienceLimit,cookingExperience));cookingToday=Math.Max(0,Math.Min(SkillDailyLimit,cookingToday));
            if(cookingDay!=day){cookingDay=day;cookingToday=0;}
            if(skillExperience==null)skillExperience=new int[3];else if(skillExperience.Length!=3)Array.Resize(ref skillExperience,3);
            if(skillToday==null)skillToday=new int[3];else if(skillToday.Length!=3)Array.Resize(ref skillToday,3);
            for(int i=0;i<3;i++){skillExperience[i]=Math.Max(0,Math.Min(SkillExperienceLimit,skillExperience[i]));skillToday[i]=Math.Max(0,Math.Min(SkillDailyLimit,skillToday[i]));}
            if(skillDay!=day){Array.Clear(skillToday,0,3);skillDay=day;}
        }
    }
}
