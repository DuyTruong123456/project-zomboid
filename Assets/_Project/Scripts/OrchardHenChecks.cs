using System;
namespace Greywood
{
    public static class OrchardHenChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Orchard hen: "+why);}
        public static void Stand(Expedition g,int task)
        {
            var s=OrchardHen.Station(task);g.X=g.CameraX=s.x;g.Z=g.CameraZ=s.z;
            g.Refresh(true);g.Travel(0);g.Plant();
            Need(!g.obstacles.Exists(b=>b.Overlaps(s.x,s.z))&&g.inside==null,"actual free exterior service approach");
        }
        public static Expedition At(int task=OrchardHen.FeedTask)
        {
            var g=new Expedition{scares=false,minutes=600,silence=999,hunger=0,thirst=0};g.enemies.Clear();
            Stand(g,task);return g;
        }
        static void Use(Expedition g)
        {
            g.Step(0,0,false,false,true,.05f);
            Need(g.HenActionBusy,"actual E starts timed hen action");
            for(int i=0;i<100&&g.HenActionBusy;i++)g.Step(0,0,false,false,false,.05f);
            Need(!g.HenActionBusy,"actual timed action completes");
        }
        public static void SeasonalRoost()
        {
            var g=At();g.minutes=310;
            for(int i=0;i<100;i++)g.Step(0,0,false,false,false,.05f);
            Need(g.HenSeeksRoost&&g.HenAtRoost&&!g.henPecking&&OrchardHen.InPen(g.henX,g.henZ),"living hen walks into real roost at night");
            g.minutes=600;
            for(int i=0;i<100;i++)g.Step(0,0,false,false,false,.05f);
            Need(!g.HenSeeksRoost&&!g.HenAtRoost&&OrchardHen.InPen(g.henX,g.henZ),"hen leaves shelter for dry daytime forage");
            g.minutes=500;
            for(int i=0;i<100;i++)g.Step(0,0,false,false,false,.05f);
            Need(g.Raining&&g.HenSeeksRoost&&g.HenAtRoost&&!g.henPecking,"actual rain drives sheltered animal behavior during daylight");
            var a=At(OrchardHen.CookTask);var b=At(OrchardHen.CookTask);
            a.startClimate=b.startClimate=(int)ArrivalClimate.Winter;
            a.henFeed=a.henWater=b.henFeed=b.henWater=1440;
            Need(a.HenLayingRate<.84f&&a.Prompt=="Cold slows laying • keep feed and water supplied","honest winter care prompt");
            a.Advance(1220);for(int i=0;i<244;i++)b.Advance(5);
            Need(a.henEggs==0&&b.henEggs==0&&a.henProgress>900&&Math.Abs(a.henProgress-b.henProgress)<.03f,"winter paid care slows laying and agrees through midnight");
            Need(a.bag.AddApple(a.MealNow+Expedition.AppleLifetime)&&a.bag.Add(Item.Water),"actual renewal supplies");
            int apples=a.bag.Count(Item.Apple),water=a.bag.Count(Item.Water);
            Stand(a,OrchardHen.FeedTask);Use(a);
            Stand(a,OrchardHen.WaterTask);Use(a);
            a.Advance(400);
            Need(a.henEggs==1&&a.henFeed>1030&&a.henWater>=1039&&a.bag.Count(Item.Apple)==apples-1&&a.bag.Count(Item.Water)==water-1,"renewed finite winter care can produce one egg");
        }
        public static void Husbandry()
        {
            var g=At();g.startClimate=(int)ArrivalClimate.Winter;g.hungerPerHour=g.thirstPerHour=0;
            float rate=g.HenLayingRate;int points=g.SkillPointsAvailable;
            for(int cycle=0;cycle<2;cycle++)
            {
                Stand(g,OrchardHen.FeedTask);g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);Use(g);
                Need(g.SkillXP(PlayerSkill.Husbandry)==cycle*2+1,"only actual fresh apple earns paid husbandry practice");
                g.Step(0,0,false,false,true,.05f);
                Need(g.SkillXP(PlayerSkill.Husbandry)==cycle*2+1&&!g.ForestBusy,"full feed cannot award repeat practice");
                Stand(g,OrchardHen.WaterTask);g.bag.Add(Item.Water);if(cycle==1)points=g.SkillPointsAvailable;Use(g);
                Need(g.SkillXP(PlayerSkill.Husbandry)==cycle*2+2,"actual finite bottle earns paid husbandry practice");
                if(cycle==0)g.Advance(1280);
            }
            Need(g.SkillRank(PlayerSkill.Husbandry)==1&&g.HenLayingRate>rate&&g.SkillPointsAvailable==points&&g.henEggs==0,$"practice improves winter laying rate without granting eggs or paid points: rank {g.SkillRank(PlayerSkill.Husbandry)} rate {rate}->{g.HenLayingRate} points {points}->{g.SkillPointsAvailable} eggs {g.henEggs}");
            g.husbandryExperience=100;g.husbandryToday=100;g.RestorePlayerSkills();
            Need(g.SkillXP(PlayerSkill.Husbandry)==20&&g.SkillDaily(PlayerSkill.Husbandry)==5&&g.TalentRank(PlayerSkill.Husbandry)==0,"separate bounded legacy-safe practice");
            g.startClimate=0;g.day=1;Need(g.HenLayingRate==1,"summer no bonus yield");
        }
        public static void HenAlarmChecks()
        {
            var g=At();int clucks=0,alarms=0;float sx=0,sz=0;bool cluckPeck=false;
            g.Sound=(key,x,z)=>{if(key=="henCluck"){clucks++;cluckPeck=g.henPecking&&Math.Abs(x-g.henX)<.001f&&Math.Abs(z-g.henZ)<.001f;}if(key=="henAlarm"){alarms++;sx=x;sz=z;}};
            for(int i=0;i<110;i++)g.Step(0,0,false,false,false,.05f);
            Need(clucks==1&&alarms==0&&cluckPeck,$"real relaxed daytime cluck is bounded: {clucks}/{alarms}/{cluckPeck}");
            var threat=new Infected(9938,g.henX-2.7f,g.henZ){level=1,stagger=99};g.enemies.Add(threat);
            g.Step(0,0,false,false,false,.05f);Need(!g.HenAlert&&alarms==0,"other floor cannot alarm animal");
            threat.level=0;threat.x=OrchardHen.X-2.8f;threat.z=OrchardHen.Z+.58f;
            float vx=g.henX,vz=g.henZ;g.Step(0,0,false,false,false,.05f);
            Need(g.HenAlert&&alarms==1&&Math.Abs(sx-vx)<.001f&&Math.Abs(sz-vz)<.001f,"actual alarm at animal position");
            for(int i=0;i<48;i++)g.Step(0,0,false,false,false,.05f);
            Need(g.HenAtRoost&&!g.henPecking&&alarms==1,"real threat causes bounded physical retreat and no repeated alarm spam");
            g.enemies.Clear();for(int i=0;i<80;i++)g.Step(0,0,false,false,false,.05f);
            Need(!g.HenAlert&&!g.HenAtRoost&&alarms==1,"actual threat removal allows normal foraging again");
        }
        public static void Run()
        {
            var g=At();int apples=g.bag.Count(Item.Apple),water=g.bag.Count(Item.Water),wood=g.bag.Count(Item.Wood);
            Need(g.henEggs==0&&g.henFeed==0&&g.henWater==0&&g.Prompt=="E   Feed hen (1 apple)","one actual persistent unfed hen, no free eggs");
            g.Step(0,0,false,false,true,.05f);Need(!g.ForestBusy&&g.notice=="Need one apple","cannot create feed from nothing");
            Need(g.bag.AddApple(g.MealNow+Expedition.AppleLifetime)&&g.bag.Add(Item.Water)&&g.bag.Add(Item.Wood),"finite provision fixture");
            float x=g.henX,z=g.henZ;Use(g);
            Need(g.henFeed>1439&&g.bag.Count(Item.Apple)==apples&&g.henWater==0,"actual apple consumed exactly once");
            Need(Expedition.Distance(x,z,g.henX,g.henZ)>.1f&&OrchardHen.InPen(g.henX,g.henZ),"actual hen physically moves in fenced pen");
            Need(g.Prompt=="Hen has feed","no repeated payment while full");
            Stand(g,OrchardHen.WaterTask);Use(g);
            Need(g.henWater>1439&&g.bag.Count(Item.Water)==water&&g.HenCaredFor,"actual clean water consumed exactly once");
            g.Advance(1220);Need(g.health>0&&g.henEggs==1&&g.henProgress>0&&g.henFeed<240,"timed paid feed and water produce finite single egg");
            Stand(g,OrchardHen.CookTask);int meals=g.bag.Count(Item.Ration);
            Need(g.Prompt=="E   Cook egg meal (1 plank)","real nest cooking access");
            Use(g);
            Need(g.henEggs==0&&g.bag.Count(Item.Wood)==wood&&g.bag.Count(Item.Ration)==meals+1&&g.bag.MealFresh(g.bag.OldestMealSlot(),g.MealNow),"one actual egg and plank become existing fresh prepared meal");
            g.Step(0,0,false,false,true,.05f);Need(!g.ForestBusy&&g.bag.Count(Item.Ration)==meals+1,"empty nest cannot duplicate meal");
            g=At();g.henWater=1440;g.bag.AddApple(g.MealNow-1);
            g.Step(0,0,false,false,true,.05f);Need(!g.HenActionBusy&&g.notice=="Need one fresh apple"&&g.henFeed==0&&g.henReportStatus==0&&g.bag.Count(Item.Apple)==1,"spoiled fruit cannot feed or start Rowan mission");
            g.bag.AddApple(g.MealNow+.5f);g.Step(0,0,false,false,true,.05f);Need(g.HenActionBusy,"starts care with not-yet-expired apple");
            for(int i=0;i<100&&g.HenActionBusy;i++)g.Step(0,0,false,false,false,.05f);
            Need(!g.HenActionBusy&&g.henFeed==0&&g.henReportStatus==0&&g.bag.Count(Item.Apple)==2,"expiry during care cannot complete feeding or real mission");
            g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);Use(g);
            Need(g.henFeed>1439&&g.bag.Count(Item.Apple)==2&&g.bag.FreshAppleCount(g.MealNow)==0&&g.henReportStatus==Expedition.HenReportCaring,"mixed stack fresh fruit triggers actual paid Rowan care mission");
            g=At();g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);
            g.Step(0,0,false,false,true,.05f);Need(g.HenActionBusy,"actual feed action starts");
            g.Step(1,0,false,false,false,.05f);Need(!g.HenActionBusy&&g.bag.Count(Item.Apple)==1&&g.henFeed==0,"movement interrupts with no payment");
            g=At();g.Advance(1201);Need(g.henEggs==0&&g.henProgress==0,"unprovided hen never generates eggs");
            g=At();g.henFeed=1440;g.Advance(1201);Need(g.henEggs==0&&g.henProgress==0,"feed alone cannot generate eggs");
            g=At();g.bag.AddApple(g.MealNow+Expedition.AppleLifetime);g.enemies.Add(new Infected(9930,g.X+.9f,g.Z){stagger=99});
            g.Step(0,0,false,false,true,.05f);Need(!g.HenActionBusy&&g.henFeed==0&&g.bag.Count(Item.Apple)==1,"actual close infected prevent care");
            g=At(OrchardHen.CookTask);g.henEggs=1;g.bag=new Pack{limit=100};
            foreach(Item item in new[]{Item.Wood,Item.Food,Item.Water,Item.Bandage,Item.Ammo,Item.Kit,Item.Cloth,Item.Parts,Item.Herbs,Item.Radio,Item.Axe,Item.Antiseptic})
                Need(g.bag.Add(item,item==Item.Wood?2:1),"full pack fixture");
            Use(g);Need(g.henEggs==1&&g.bag.Count(Item.Wood)==2&&g.bag.Count(Item.Ration)==0,"full pack rejects cooking atomically");
            g=At();g.henEggs=1;g.henProgress=1199;g.henFeed=g.henWater=1440;g.Advance(20);
            Need(g.henEggs==2&&g.henProgress==0,"nest caps at two eggs");
            g.Advance(40);Need(g.henEggs==2&&g.henProgress==0,"full nest never generates extra stock");
            g.henX=float.NaN;g.henZ=100;g.henFeed=float.NaN;g.henWater=9000;g.henEggs=99;g.RestoreHen();
            Need(g.henX==OrchardHen.X&&g.henZ==OrchardHen.Z&&g.henFeed==0&&g.henWater==1440&&g.henEggs==2,"malformed saved state bounded, single existing hen");
            var a=At();var b=At();a.henFeed=a.henWater=b.henFeed=b.henWater=1440;
            a.Advance(1210);for(int i=0;i<242;i++)b.Advance(5);
            Need(a.henEggs==b.henEggs&&Math.Abs(a.henProgress-b.henProgress)<.01f&&Math.Abs(a.henWater-b.henWater)<.01f,"time skip and short clocks agree");
            SeasonalRoost();Husbandry();HenAlarmChecks();
            Console.WriteLine("Orchard hen: actual fenced movement, reachable E care, finite apple/water, timed capped eggs, fresh cooked meal, no repeat, cancellation/danger/full pack/restore/time skip passed");
        }
    }
}
