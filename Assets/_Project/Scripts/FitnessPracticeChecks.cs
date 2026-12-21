using System;
namespace Greywood
{
    public static class FitnessPracticeChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Fitness practice: "+why);}
        public static Expedition Trained()
        {
            var g=FootstepSurfaceChecks.At(8,10,600);
            g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.camp.nextRaid=99;g.enemies.Clear();
            bool resting=false,north=true;float distance=0;
            for(int i=0;i<2400&&g.SkillXP(PlayerSkill.Fitness)==0;i++)
            {
                if(g.Energy<.1f)resting=true;else if(g.Energy>.85f)resting=false;
                if(g.Z>17)north=false;else if(g.Z<10)north=true;
                float z=g.Z,x=g.X,input=north?1:-1;
                g.Step(resting?0:input,resting?0:input,!resting,false,false,.05f);
                if(!resting)distance+=Expedition.Distance(x,z,g.X,g.Z);
            }
            Need(g.SkillXP(PlayerSkill.Fitness)==1&&g.SkillDaily(PlayerSkill.Fitness)==1&&distance>=Expedition.FitnessMetersPerXP-.1f,"actual full sixty-meter sprint practice "+distance+" XP "+g.SkillXP(PlayerSkill.Fitness));
            return g;
        }
        public static void Run()
        {
            var g=Trained();int score=g.SkillPointsEarned;float partial=g.FitnessPracticeDistance;
            for(int i=0;i<80;i++)g.Step(0,0,true,false,false,.05f);
            Need(g.SkillXP(PlayerSkill.Fitness)==1&&g.FitnessPracticeDistance==partial,"stationary sprint never grants practice");
            g.Advance(15);Need(g.FitnessPracticeDistance==partial&&g.SkillXP(PlayerSkill.Fitness)==1,"time skip gives no training");
            g.fitnessExperience=9;g.fitnessToday=4;g.fitnessDay=g.day;g.fitnessDistance=59.95f;g.Energy=1;g.Plant();
            for(int i=0;i<10&&g.fitnessToday<5;i++)g.Step(-1,-1,true,false,false,.05f);
            Need(g.fitnessExperience==10&&g.fitnessToday==5&&g.SkillRank(PlayerSkill.Fitness)==2&&g.FitnessPracticeDistance==0,"actual cap and independent rank");
            for(int i=0;i<15;i++)g.Step(1,1,true,false,false,.05f);
            Need(g.fitnessExperience==10&&g.fitnessToday==5&&g.SkillPointsEarned==score,"daily cap, no talent currency");
            g.day++;g.Energy=1;g.Plant();for(int i=0;i<5;i++)g.Step(1,1,true,false,false,.05f);
            Need(g.SkillDaily(PlayerSkill.Fitness)==0&&g.FitnessPracticeDistance>0,"new day's partial training");
            var a=FootstepSurfaceChecks.At(8,10);var b=FootstepSurfaceChecks.At(8,10);a.fitnessExperience=4;a.Energy=b.Energy=.3f;
            for(int i=0;i<20;i++){a.Step(0,0,false,false,false,.05f);b.Step(0,0,false,false,false,.05f);}
            Need(a.SkillRank(PlayerSkill.Fitness)==1&&Math.Abs(a.FitnessRecovery-1.03f)<.0001f&&a.Energy>b.Energy&&a.Energy-b.Energy<.01f,"bounded real passive stamina recovery");
            var blocked=FootstepSurfaceChecks.At(3.4f,0);blocked.Open=false;blocked.Refresh(true);
            for(int i=0;i<40;i++)blocked.Step(1,-1,true,false,false,.05f);
            float progress=blocked.FitnessPracticeDistance;
            for(int i=0;i<40;i++)blocked.Step(1,-1,true,false,false,.05f);
            Need(blocked.FitnessPracticeDistance==progress&&blocked.SkillXP(PlayerSkill.Fitness)==0,"actual wall blocks physical sprint training");
            Console.WriteLine("Fitness practice: actual sixty-meter sprint, no blocked/idle/time-skip XP, daily cap, actual stamina recovery and independent persistent ranks passed");
        }
    }
}
