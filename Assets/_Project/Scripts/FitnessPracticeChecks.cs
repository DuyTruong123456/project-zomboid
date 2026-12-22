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
    public static class FatiguePoseChecks
    {
        public static Expedition ActualTired()
        {
            var g=new Expedition{scares=false,silence=999,minutes=760,hungerPerHour=0,thirstPerHour=0};
            g.X=g.CameraX=-180;g.Z=g.CameraZ=-110;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            g.Advance(1500);if(g.fatigue<80||g.health<=0)throw new Exception("Fatigue pose: actual long-day fatigue");
            return g;
        }
        public static void Run()
        {
            var g=ActualTired();
            if(PlayerFatigueAppearance.Weight(g.fatigue,g.Energy,true)<.4f||
                PlayerFatigueAppearance.Weight(g.fatigue,g.Energy,false)!=0||
                PlayerFatigueAppearance.Weight(20,.1f,true)<=0||
                PlayerFatigueAppearance.Weight(20,1,true)!=0)throw new Exception("Fatigue pose: actual tired vs normal and input exclusions");
            Console.WriteLine("Player fatigue appearance: actual elapsed fatigue, idle stamina weighting and activity exclusion");
        }
    }
    public static class GardeningPracticeChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Gardening practice: "+why);}
        public static Expedition Ready(out Installation plot)
        {
            var g=new Expedition{scares=false,silence=999,minutes=420,hungerPerHour=0,thirstPerHour=0,fatiguePerHour=0};
            g.camp.claimed=true;g.camp.nextRaid=int.MaxValue;g.camp.seeds=6;g.camp.raw=4;g.enemies.Clear();
            plot=new Installation{kind=Facility.Garden,bay=0,soil=100};g.camp.sites.Add(plot);
            g.X=g.CameraX=plot.X;g.Z=g.CameraZ=plot.Z-1.7f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(g.AtCamp&&g.Range(plot.X,plot.Z)<2.6f,"actual reachable garden approach");return g;
        }
        public static void Grow(Expedition g,Installation plot)
        {
            Need(g.Tend(plot,3,"Plant")=="Planted Herbs","actual paid herb seed");
            Need(g.Tend(plot,3,"Water")=="Watered • 1 L","actual irrigation");
            for(int n=0;n<5&&plot.Stage<5;n++)g.Advance(180);
            Need(plot.Stage==5,"physical timed crop maturation");
        }
        public static Expedition Trained()
        {
            var g=Ready(out var plot);int herbs=g.locker.Count(Item.Herbs),seeds=g.camp.seeds,points=g.SkillPointsEarned;
            Grow(g,plot);Need(g.SkillXP(PlayerSkill.Gardening)==1&&g.SkillDaily(PlayerSkill.Gardening)==1,"successful physical planting only, no water/time XP");
            Need(g.Tend(plot,3,"Harvest").StartsWith("Stored")&&g.SkillXP(PlayerSkill.Gardening)==2&&plot.soil==88&&g.locker.Count(Item.Herbs)==herbs+2&&g.camp.seeds==seeds+1,"actual original harvest with one practice point");
            Need(!g.Tend(plot,3,"Harvest").StartsWith("Stored")&&g.SkillXP(PlayerSkill.Gardening)==2&&g.SkillPointsEarned==points,"failed repeat and no paid points");return g;
        }
        public static void Mulch()
        {
            var g=Ready(out var plot);g.locker.Add(Item.Herbs,1);g.bag.Add(Item.Herbs,1);
            int total=g.Stock(Item.Herbs),xp=g.SkillXP(PlayerSkill.Gardening);float now=g.MealNow;
            float x=g.X,z=g.Z;g.X=g.CameraX=9;g.Z=g.CameraZ=9;g.Refresh(true);
            Need(g.ApplyGardenMulch(plot)=="Stand beside a safe garden bed"&&g.Stock(Item.Herbs)==total,"no remote mulch consumption");
            g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);
            Need(g.ApplyGardenMulch(plot)=="Mulched • slower moisture loss"&&plot.Mulched&&plot.mulchMinutes==Expedition.GardenMulchLifetime&&g.Stock(Item.Herbs)==total-2&&g.MealNow==now+8&&g.SkillXP(PlayerSkill.Gardening)==xp,"finite two herbs, eight minutes, no XP or water");
            Need(g.ApplyGardenMulch(plot)=="Mulch is still effective"&&g.Stock(Item.Herbs)==total-2,"no stacking paid cover");
            var copy=new Installation{kind=Facility.Garden,mulchMinutes=30};
            Need(Math.Abs(Expedition.AgeGardenMulch(copy,1)-.85f)<.001f&&!copy.Mulched&&Expedition.AgeGardenMulch(copy,1)==1,"precise partial expiry; no immortal moisture benefit");
            g.Advance(120);Need(Math.Abs(plot.mulchMinutes-(Expedition.GardenMulchLifetime-120))<.01f,"empty actual garden mulch decays with simulation time");
            var dry=Ready(out var unprotected);var wet=Ready(out var protectedPlot);
            foreach(var p in new[]{unprotected,protectedPlot}){p.crop=1;p.wet=75;p.soil=100;}
            protectedPlot.mulchMinutes=Expedition.GardenMulchLifetime;
            dry.Advance(60);wet.Advance(60);
            Need(protectedPlot.wet>unprotected.wet&&Math.Abs(protectedPlot.growth-unprotected.growth)<.001f,"actual moisture retention without faster growth");
            Console.WriteLine("Garden mulch: finite paid nearby action, correct expiry, ordinary rain/growth and moisture retention");
        }
        public static void Compost()
        {
            var g=Ready(out var plot);plot.soil=60;float t=g.MealNow;int xp=g.SkillXP(PlayerSkill.Gardening);
            g.locker.AddApple(g.MealNow-1);g.bag.AddApple(g.MealNow+1000);
            Need(g.CompostOldApples(plot)=="Need 2 stale apples"&&g.locker.Count(Item.Apple)==1&&g.bag.Count(Item.Apple)==1&&plot.soil==60&&g.MealNow==t,"fresh apple cannot replace missing old one");
            g.bag.AddApple(g.MealNow-10);float x=g.X,z=g.Z;
            g.X=g.CameraX=9;g.Z=g.CameraZ=9;g.Refresh(true);
            Need(g.CompostOldApples(plot)=="Stand beside a safe garden bed"&&plot.soil==60,"no remote action");
            g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);
            plot.crop=2;Need(g.CompostOldApples(plot)=="Compost only an empty garden bed","actual active crop protected");plot.crop=-1;
            Need(g.CompostOldApples(plot)=="Old apples composted • soil restored"&&plot.soil==78&&g.locker.Count(Item.Apple)==0&&g.bag.Count(Item.Apple)==1&&g.bag.FreshAppleCount(g.MealNow)==1&&g.MealNow==t+10,"exact split stale servings consumed, fresh remaining, finite soil and time");
            Need(g.SkillXP(PlayerSkill.Gardening)==xp&&g.CompostOldApples(plot)=="Need 2 stale apples","no extra practice or duplicate");
            Console.WriteLine("Apple compost: actual stored and carried stale produce only, nearby empty soil, no fresh consumption or remote gain");
        }
        public static void Run()
        {
            Compost();Mulch();Trained();var g=Ready(out var plot);g.gardeningExperience=4;Grow(g,plot);int herb=g.locker.Count(Item.Herbs);
            Need(g.GardeningSoilCost==10&&g.Tend(plot,3,"Harvest").StartsWith("Stored")&&plot.soil==90&&g.locker.Count(Item.Herbs)==herb+2,"rank saves exactly two soil, unchanged output");
            // A fresh morning fixture allows the whole second real crop cycle inside one calendar day.
            g.day++;g.minutes=420;g.gardeningExperience=9;g.gardeningDay=g.day;g.gardeningToday=4;Need(g.Tend(plot,3,"Plant").StartsWith("Planted")&&g.SkillXP(PlayerSkill.Gardening)==10&&g.SkillDaily(PlayerSkill.Gardening)==5,"physical planting reaches daily cap and rank");
            Need(g.Tend(plot,3,"Water")=="Watered • 1 L"&&g.SkillXP(PlayerSkill.Gardening)==10,"no water practice");
            for(int n=0;n<4&&plot.Stage<5;n++)g.Advance(180);
            Need(plot.Stage==5&&g.Tend(plot,3,"Harvest").StartsWith("Stored")&&g.SkillXP(PlayerSkill.Gardening)==10&&plot.soil==82,"capped successful actual harvest still gets earned soil care");
            var trainedPlot=plot;var remote=Ready(out plot);remote.X=remote.CameraX=9;remote.Z=remote.CameraZ=9;remote.Refresh(true);remote.Travel(0);remote.Plant();
            Need(remote.Tend(plot,3,"Plant").StartsWith("Planted")&&remote.SkillXP(PlayerSkill.Gardening)==0,"ordinary distant legacy planting no personal XP");
            var crew=Ready(out plot);var worker=crew.camp.people[0];worker.joined=true;worker.job=Duty.Farmer;worker.x=plot.X;worker.z=plot.Z;
            Need(crew.Tend(plot,3,"Plant",worker).StartsWith("Planted")&&crew.SkillXP(PlayerSkill.Gardening)==0,"resident planting no player XP");
            g.day++;Need(g.SkillDaily(PlayerSkill.Gardening)==0&&g.Tend(trainedPlot,3,"Plant")=="Planted Herbs"&&g.SkillXP(PlayerSkill.Gardening)==11&&g.SkillDaily(PlayerSkill.Gardening)==1,"actual new-day personal planting awards practice again");
            Console.WriteLine("Gardening practice: real nearby paid seed and matured harvest, daily cap, exact soil benefit, crew/distance/water/failed action negatives passed");
        }
    }

    public static class MechanicsPracticeChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Mechanics practice: "+why);}
        public static Expedition Ready(out Vehicle car)
        {
            var g=InventorySortChecks.Home();g.camp.nextRaid=99;g.bag=new Pack{limit=24};
            Need(g.bag.Add(Item.Hammer)&&g.bag.Add(Item.Parts,6)&&g.bag.Add(Item.Cell)&&g.bag.Add(Item.Fuel),"actual finite service materials");
            car=InventorySortChecks.AtCar(g);car.running=false;car.parts[(int)CarPart.Tires]=20;car.parts[(int)CarPart.Engine]=40;car.parts[(int)CarPart.Battery]=10;car.parts[(int)CarPart.Windows]=20;return g;
        }
        public static Expedition Trained(out Vehicle car)
        {
            var g=Ready(out car);float time=g.MealNow;int points=g.SkillPointsEarned,parts=g.bag.Count(Item.Parts);
            Need(g.Service(car,"Fix",(int)CarPart.Tires)=="Tires serviced"&&car.parts[(int)CarPart.Tires]==60&&g.bag.Count(Item.Parts)==parts-1&&Math.Abs(g.MealNow-time-12)<.01f&&g.SkillXP(PlayerSkill.Mechanics)==1,"actual tire repair paid and timed");
            time=g.MealNow;Need(g.Service(car,"Fix",(int)CarPart.Engine)=="Engine serviced"&&car.parts[(int)CarPart.Engine]==80&&g.bag.Count(Item.Parts)==parts-3&&Math.Abs(g.MealNow-time-25)<.01f&&g.SkillXP(PlayerSkill.Mechanics)==2&&g.SkillPointsEarned==points,"actual engine paid two parts, original duration and no talent currency");return g;
        }
        public static void Run()
        {
            var g=Trained(out var car);float time=g.MealNow;int xp=g.SkillXP(PlayerSkill.Mechanics);
            Need(g.Service(car,"Fix",(int)CarPart.Battery)=="Battery serviced"&&Math.Abs(g.MealNow-time-6)<.01f&&g.SkillXP(PlayerSkill.Mechanics)==xp,"battery replacement retains duration and no scrap repair XP");
            car.fuel=0;Need(g.Service(car,"Fill")=="Added 4 L"&&g.SkillXP(PlayerSkill.Mechanics)==xp,"fuel is not mechanical practice");
            g.mechanicsExperience=4;time=g.MealNow;int parts=g.bag.Count(Item.Parts);
            Need(g.Service(car,"Fix",(int)CarPart.Windows)=="Windows serviced"&&car.parts[(int)CarPart.Windows]==60&&g.bag.Count(Item.Parts)==parts-1&&Math.Abs(g.MealNow-time-11)<.01f&&g.SkillXP(PlayerSkill.Mechanics)==5,"actual rank speeds repair by exactly one minute with original condition/cost");
            g.mechanicsExperience=9;g.mechanicsToday=4;g.mechanicsDay=g.day;
            Need(g.Service(car,"Fix",(int)CarPart.Windows)=="Windows serviced"&&g.SkillXP(PlayerSkill.Mechanics)==10&&g.SkillDaily(PlayerSkill.Mechanics)==5,"real paid service earns daily cap and new rank");
            xp=g.SkillXP(PlayerSkill.Mechanics);time=g.MealNow;
            Need(g.Service(car,"Fix",(int)CarPart.Windows)=="No repair needed"&&g.SkillXP(PlayerSkill.Mechanics)==xp&&g.MealNow==time,"full condition no practice/time");
            Need(g.Service(car,"Fix",(int)CarPart.Tires)=="Tires serviced"&&g.SkillXP(PlayerSkill.Mechanics)==xp&&g.SkillDaily(PlayerSkill.Mechanics)==5,"real capped service without extra XP");
            g.X=80;g.Z=60;g.Refresh(true);g.Travel(0);Need(g.Service(car,"Fix",(int)CarPart.Engine)=="Get close and lose pursuers first"&&g.SkillXP(PlayerSkill.Mechanics)==xp,"remote service refused");
            g.day++;Need(g.SkillDaily(PlayerSkill.Mechanics)==0,"new day practice display resets");
            Console.WriteLine("Mechanics practice: actual paid tire/engine/window repair, original cost/condition, bounded time effect, caps and no battery/fuel/remote/failed XP passed");
        }
    }

}
