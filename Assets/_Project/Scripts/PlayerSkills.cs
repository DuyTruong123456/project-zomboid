using System;

namespace Greywood
{
    public enum PlayerSkill { Trailcraft, Care, Workshop, Cooking }
    public sealed partial class Expedition
    {
        public int[] skillExperience=new int[3],skillToday=new int[3];
        public int skillDay;
        public int cookingExperience,cookingToday,cookingDay;
        public const int SkillDailyLimit=5,SkillExperienceLimit=20;
        public static readonly int[] SkillThresholds={0,4,10,SkillExperienceLimit};
        public static string SkillName(PlayerSkill kind)=>kind switch
        {PlayerSkill.Trailcraft=>"Trailcraft",PlayerSkill.Care=>"First aid",PlayerSkill.Cooking=>"Cooking",_=>"Workshop"};
        public int SkillXP(PlayerSkill kind)=>kind==PlayerSkill.Cooking?cookingExperience:skillExperience!=null&&(uint)kind<skillExperience.Length?skillExperience[(int)kind]:0;
        public int SkillDaily(PlayerSkill kind)=>kind==PlayerSkill.Cooking?(cookingDay==day?cookingToday:0):skillDay==day && skillToday!=null && (uint)kind<skillToday.Length?skillToday[(int)kind]:0;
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
            cookingExperience=Math.Max(0,Math.Min(SkillExperienceLimit,cookingExperience));cookingToday=Math.Max(0,Math.Min(SkillDailyLimit,cookingToday));
            if(cookingDay!=day){cookingDay=day;cookingToday=0;}
            if(skillExperience==null)skillExperience=new int[3];else if(skillExperience.Length!=3)Array.Resize(ref skillExperience,3);
            if(skillToday==null)skillToday=new int[3];else if(skillToday.Length!=3)Array.Resize(ref skillToday,3);
            for(int i=0;i<3;i++){skillExperience[i]=Math.Max(0,Math.Min(SkillExperienceLimit,skillExperience[i]));skillToday[i]=Math.Max(0,Math.Min(SkillDailyLimit,skillToday[i]));}
            if(skillDay!=day){Array.Clear(skillToday,0,3);skillDay=day;}
        }
    }
}
