using System;
namespace Greywood
{
    public static class CookingPracticeChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Cooking practice: "+why);}
        public static Expedition OakOven(out Fitting oven)
        {
            var g=BathWaterChecks.OakBath(out var bath);
            var panel=bath.house.Find(Fixture.Panel);oven=bath.house.Find(Fixture.Oven);
            BathWaterChecks.Stand(g,panel);if(!panel.state.on)g.Act(panel,"Switch on");
            BathWaterChecks.Stand(g,oven);if(oven.state.open)g.Act(oven,"Close");
            g.bag=new Pack();g.bag.limit=40;g.enemies.Clear();
            return g;
        }
        public static void Run()
        {
            var g=OakOven(out var oven);int points=g.SkillPointsEarned;
            Need(g.SkillXP(PlayerSkill.Cooking)==0&&g.CookingMinutes(10)==10,"old starting duration");
            float before=g.MealNow;g.Act(oven,"Cook");
            Need(g.MealNow==before&&g.SkillXP(PlayerSkill.Cooking)==0,"no free XP without ingredient");
            for(int i=0;i<6;i++)
            {
                Need(g.bag.Add(Item.Food),"finite source input");int duration=g.CookingMinutes(10);
                before=g.MealNow;g.Act(oven,"Cook");
                Need(g.bag.Count(Item.Food)==0&&g.bag.Count(Item.Ration)==1&&Math.Abs(g.MealNow-before-duration)<.01f,"paid one-to-one meal and correct cooking duration");
                g.bag.Take(Item.Ration);
            }
            Need(g.SkillXP(PlayerSkill.Cooking)==5&&g.SkillDaily(PlayerSkill.Cooking)==5&&g.CookingMinutes(10)==9&&g.SkillPointsEarned==points,"daily cap, no talent currency");
            g.day++;g.minutes=600;g.bag.AddFish(g.MealNow+20);before=g.MealNow;g.Act(oven,"Cook fish");
            Need(g.bag.Count(Item.Fish)==0&&g.bag.Count(Item.Ration)==1&&Math.Abs(g.MealNow-before-9)<.01f&&g.SkillXP(PlayerSkill.Cooking)==6&&g.SkillDaily(PlayerSkill.Cooking)==1,"new day actual fish advances practice");
            g.bag.Take(Item.Ration);
            g.bag.AddVenison(g.MealNow+20);before=g.MealNow;g.Act(oven,"Cook game");
            Need(g.SkillXP(PlayerSkill.Cooking)==7&&g.bag.Count(Item.Venison)==0&&Math.Abs(g.MealNow-before-14)<.01f,"venison time and XP");
            g.bag.Take(Item.Ration);g.bag.AddFish(g.MealNow+2);before=g.MealNow;g.Act(oven,"Cook fish");
            Need(g.SkillXP(PlayerSkill.Cooking)==7&&g.bag.Count(Item.Fish)==1&&g.MealNow==before,"spoiling fish rejected, untouched");
            g.cookingExperience=99;g.cookingToday=99;g.RestorePlayerSkills();
            Need(g.SkillXP(PlayerSkill.Cooking)==20&&g.SkillDaily(PlayerSkill.Cooking)==5&&g.CookingMinutes(15)==12&&g.skillExperience.Length==3&&g.SkillXP(PlayerSkill.Workshop)==0,"mastered bounded restore, legacy arrays untouched");
            var fire=new Expedition{scares=false,silence=999,minutes=750,cookingExperience=4};
            fire.X=fire.CameraX=Foxglove.RingX;fire.Z=fire.CameraZ=Foxglove.RingZ+1.2f;
            fire.Refresh(true);fire.Travel(0);fire.Plant();fire.enemies.Clear();
            Need(fire.bag.Add(Item.Wood)&&fire.TendFieldFire("Add fuel")=="Campfire lit","actual fuel input");
            Need(fire.bag.AddFish(fire.MealNow+11.5f),"fresh fish for reduced duration");
            before=fire.MealNow;
            Need(fire.TendFieldFire("Cook fish")=="Cooked fish meal"&&fire.bag.Count(Item.Fish)==0&&fire.SkillXP(PlayerSkill.Cooking)==5&&Math.Abs(fire.MealNow-before-11)<.01f,"actual fire cooking uses shortened freshness and clock");
            Need(fire.bag.AddVenison(fire.MealNow+20),"venison input");fire.fieldFireFuel=1;before=fire.MealNow;
            Need(fire.TendFieldFire("Cook game")=="Need more campfire fuel"&&fire.MealNow==before&&fire.SkillXP(PlayerSkill.Cooking)==5&&fire.bag.Count(Item.Venison)==1,"insufficient fuel no practice or resource loss");
            Console.WriteLine("Cooking practice: real Oak oven beans/fish/venison, finite input/output, time, no failed-action XP, daily cap, new-day and legacy restore passed");
        }
    }
}
