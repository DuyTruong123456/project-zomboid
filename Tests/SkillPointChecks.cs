using System;
using Greywood;

public static class SkillPointChecks
{
    static void Need(bool result,string label){if(!result)throw new Exception("Skill points: "+label);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};
        g.enemies.Clear();return g;
    }
    static void At(Expedition g,float x,float z,int level=0)
    {
        g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
        g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();
    }
    static void FirstClinic(Expedition g)
    {
        g.Open=true;At(g,14,0);g.Step(0,0,false,false,true,.016f);g.Progress();
        Need(g.Kit&&g.MissionSkillPoints==2,"actual starting kit is one completed mission");
    }
    public static void Specializations()
    {
        Need(Enum.GetValues(typeof(PlayerSkill)).Length==8&&(int)PlayerSkill.Cooking==3&&(int)PlayerSkill.Fitness==4&&(int)PlayerSkill.Gardening==5&&(int)PlayerSkill.Mechanics==6&&(int)PlayerSkill.Husbandry==7,"legacy practice categories and appended cooking/fitness/gardening/mechanics/husbandry");
        Need(Enum.GetValues(typeof(TalentPath)).Length==7,"seven paid talent paths");
        Expedition Discover()
        {
            var run=Start();
            for(int district=0;district<9;district++)At(run,(district%3-1)*60,(district/3-1)*60);
            foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.FireStation,Parcel.School,Parcel.Prison,Parcel.Mall,Parcel.Cinema,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.Zoo,Parcel.TestZone,RailYard.Id})
            {
                var place=run.ByKey(id);At(run,place.x,place.z-place.d-1.2f);
            }
            return run;
        }
        var runner=Discover();var stock=runner.SkillPointsAvailable;
        Need(runner.TalentRank(PlayerSkill.Cooking)==0&&runner.SkillPointCost(PlayerSkill.Cooking)==0&&!runner.TrainTalent(PlayerSkill.Cooking),"cooking practice cannot spend talent points");
        Need(runner.TalentRank(PlayerSkill.Fitness)==0&&runner.SkillPointCost(PlayerSkill.Fitness)==0&&!runner.TrainTalent(PlayerSkill.Fitness),"fitness practice cannot spend talent points");
        int[] oldXP=(int[])runner.skillExperience.Clone(),oldToday=(int[])runner.skillToday.Clone();
        Need(stock>=18&&!runner.TrainTalent((TalentPath)(-1))&&!runner.TrainTalent((TalentPath)7)&&runner.SkillPointCost((TalentPath)7)==0,"invalid specializations cannot spend");
        Need(runner.TrainTalent(TalentPath.Scavenging),"shared currency first search talent");
        foreach(int cost in new[]{3,5,7})
        {
            Need(runner.SkillPointCost(TalentPath.Endurance)==cost,"next endurance cost");
            Need(runner.TrainTalent(TalentPath.Endurance),"buy actual map-earned endurance");
        }
        Need(runner.SkillPointsAvailable==stock-18&&runner.SkillPointCost(TalentPath.Endurance)==0&&!runner.TrainTalent(TalentPath.Endurance),"same balance, cap, total spend");
        Need(runner.skillExperience.Length==3&&runner.skillToday.Length==3&&runner.SkillXP(PlayerSkill.Trailcraft)==oldXP[0]&&runner.SkillXP(PlayerSkill.Care)==oldXP[1]&&runner.SkillXP(PlayerSkill.Workshop)==oldXP[2]&&runner.skillToday[0]==oldToday[0]&&runner.skillToday[1]==oldToday[1]&&runner.skillToday[2]==oldToday[2],"talent spend does not create practice XP");
        var baseline=Start();
        float Sprint(Expedition run,bool sprint)
        {
            At(run,0,-9);run.Energy=1;run.health=100;run.fatigue=22;
            float sx=run.X,sz=run.Z;
            for(int i=0;i<24;i++)run.Step(1,0,sprint,false,false,.05f);
            Need(Expedition.Distance(sx,sz,run.X,run.Z)>1,"actual movement under test");
            return 1-run.Energy;
        }
        float baseDrain=Sprint(baseline,true),trainedDrain=Sprint(runner,true);
        Need(baseDrain>.1f&&Math.Abs(trainedDrain/baseDrain-.85f)<.002f,"rank 3 reduces actual sprint drain by 15 percent");
        Need(Sprint(baseline,false)<.001f&&Sprint(runner,false)<.001f,"normal walking unchanged");
        Need(Math.Abs(runner.SprintStaminaMultiplier-.85f)<.0001f,"maximum endurance bound");

        var scavenger=Discover();stock=scavenger.SkillPointsAvailable;
        foreach(int cost in new[]{3,5,7})
        {
            Need(scavenger.SkillPointCost(TalentPath.Scavenging)==cost,"next scavenging cost");
            Need(scavenger.TrainTalent(TalentPath.Scavenging),"buy actual map-earned scavenging");
        }
        Need(scavenger.SkillPointsAvailable==stock-15&&scavenger.SkillPointCost(TalentPath.Scavenging)==0&&!scavenger.TrainTalent(TalentPath.Scavenging),"scavenging cap and spend");
        float Search(Expedition run,bool interrupt)
        {
            var place=run.ByKey(Parcel.Cinema);
            var item=place.items.Find(o=>o.label=="Concessions counter");
            At(run,item.X+.65f,item.Z,item.house.Level);
            if(!item.state.open)run.Act(item,"Open");
            int stockBefore=item.state.stock,load=run.bag.Load;
            run.Act(item,"Search");Need(run.searching==item,"actual timed fixture search");
            float time=run.period;
            if(interrupt)
            {
                run.Step(1,0,false,false,false,.05f);
                Need(run.searching==null&&!item.state.searched&&item.state.stock==stockBefore,"movement still cancels trained search");
                run.Plant();At(run,item.X+.65f,item.Z,item.house.Level);
                run.Act(item,"Search");Need(run.searching==item,"cancelled search can resume normally");
            }
            run.Travel(time*.9f);Need(!item.state.searched&&run.searching==item,"no instantaneous result");
            run.Travel(time*.11f);Need(item.state.searched&&run.searching==null&&item.state.stock==stockBefore&&run.bag.Load==load,"search never creates loot");
            run.Act(item,"Take");Need(item.state.stock==stockBefore-1&&run.bag.Load==load+1,"normal finite Take");
            return time;
        }
        float ordinary=Search(Start(),false),quicker=Search(scavenger,true);
        Need(Math.Abs(quicker/ordinary-.79f)<.001f&&Math.Abs(scavenger.SearchDurationMultiplier-.79f)<.001f,"rank 3 reduces actual timed search by 21 percent");
        int earned=runner.SkillPointsEarned,spent=runner.SkillPointsSpent;
        Need(runner.RestoreCounty()&&runner.SkillPointsEarned==earned&&runner.SkillPointsSpent==spent&&runner.TalentRank(TalentPath.Endurance)==3&&runner.TalentRank(TalentPath.Scavenging)==1,"new specialization state restores without extra reward");
        var old=Start();FirstClinic(old);old.skillPointTalents=new[]{1,0,0};
        Need(old.RestoreCounty()&&old.skillPointTalents.Length==7&&old.TalentRank(PlayerSkill.Trailcraft)==1&&old.TalentRank(TalentPath.Endurance)==0&&old.TalentRank(TalentPath.Scavenging)==0&&old.SkillPointsAvailable==1,"old 3-slot purchased talent preserved");
        old.skillPointTalents=new[]{1,0,0,99,99};
        Need(old.RestoreCounty()&&old.SkillPointsSpent==3&&old.TalentRank(PlayerSkill.Trailcraft)==1&&old.TalentRank(TalentPath.Endurance)==0&&old.TalentRank(TalentPath.Scavenging)==0,"reject malformed overspend in new paths before old valid rank");
        var nutrition=Discover();stock=nutrition.SkillPointsAvailable;
        int[] nutritionXP=(int[])nutrition.skillExperience.Clone();
        float EatActualFreshMeal(Expedition run)
        {
            At(run,0,0);Need(run.bag.AddFish(run.MealNow+Expedition.RawFishLifetime),"fish to actually cook");
            var oven=run.shelter.Find(Fixture.Microwave);At(run,oven.X,oven.Z+.67f);
            int servings=run.bag.Count(Item.Ration);run.Act(oven,"Cook fish");
            Need(run.bag.Count(Item.Ration)==servings+1&&run.bag.Count(Item.Fish)==0,"one real fish became one cooked meal");
            int slot=run.bag.OldestMealSlot();Need(run.bag.MealFresh(slot,run.MealNow),"fresh cooked serving");
            run.hunger=95;run.Consume(Item.Ration,slot);
            Need(run.bag.Count(Item.Ration)==servings,"exact serving consumed");
            return 95-run.hunger;
        }
        Need(EatActualFreshMeal(Start())==68,"legacy untrained fresh meal relief unchanged");
        foreach(int cost in new[]{3,5,7})
        {
            int availableBefore=nutrition.SkillPointsAvailable;int[] beforeXP=(int[])nutrition.skillExperience.Clone();
            Need(nutrition.SkillPointCost(TalentPath.Nutrition)==cost&&nutrition.TrainTalent(TalentPath.Nutrition),"buy nutrition with actual map-earned points");
            Need(nutrition.SkillPointsAvailable==availableBefore-cost&&System.Linq.Enumerable.SequenceEqual(beforeXP,nutrition.skillExperience),"exact shared spend without practice XP");
            int rank=nutrition.TalentRank(TalentPath.Nutrition);
            Need(EatActualFreshMeal(nutrition)==68+rank*3,"actual cooked meal provides purchased nutrition benefit");
        }
        Need(nutrition.SkillPointsSpent==15&&nutrition.SkillPointsAvailable>=stock-15&&nutrition.SkillPointCost(TalentPath.Nutrition)==0&&!nutrition.TrainTalent(TalentPath.Nutrition),"nutrition caps and same currency");
        Need(nutrition.bag.AddMeal(nutrition.MealNow+1),"stored serving");nutrition.Advance(2);nutrition.hunger=95;
        nutrition.Consume(Item.Ration);Need(nutrition.hunger==76,"stale meal nutrition unchanged");
        nutrition.hunger=95;nutrition.Consume(Item.Food);Need(nutrition.hunger==51,"normal food unchanged");
        Need(nutrition.skillExperience[1]==nutritionXP[1]&&nutrition.skillExperience[2]==nutritionXP[2],"nutrition does not create XP category, care or workshop XP");
        earned=nutrition.SkillPointsEarned;spent=nutrition.SkillPointsSpent;
        Need(nutrition.RestoreCounty()&&nutrition.FreshMealHungerRelief==77&&nutrition.SkillPointsEarned==earned&&nutrition.SkillPointsSpent==spent,"nutrition restores purchased rank without new reward");
        var priorFive=Discover();priorFive.skillPointTalents=new[]{1,1,1,1,1};int before=priorFive.SkillPointsAvailable;
        Need(priorFive.RestoreCounty()&&priorFive.skillPointTalents.Length==7&&priorFive.SkillPointsAvailable==before&&priorFive.SkillPointsSpent==15&&priorFive.TalentRank(TalentPath.Nutrition)==0,"all five previous purchased paths preserved");
        for(int i=0;i<5;i++)Need(priorFive.TalentRank((TalentPath)i)==1,"legacy previous rank preserved");
        priorFive.skillPointTalents[5]=99;int paid=priorFive.SkillPointsEarned;
        Need(priorFive.RestoreCounty()&&priorFive.SkillPointsSpent<=paid&&priorFive.TalentRank(TalentPath.Nutrition)<=3,"malformed added rank cannot retain overspend");
        for(int i=0;i<5;i++)Need(priorFive.TalentRank((TalentPath)i)==1,"overspend trims new path before valid old ranks");
        var weather=Discover();
        float DryActual(Expedition run)
        {
            At(run,0,0);run.camp.claimed=true;run.camp.nextRaid=99;
            var stove=run.camp.sites.Find(f=>f.kind==Facility.Hearth);
            if(stove==null){stove=new Installation{kind=Facility.Hearth,bay=0};run.camp.sites.Add(stove);}
            run.wetness=85;run.chill=75;run.locker.Add(Item.Wood);
            int stock=run.Stock(Item.Wood);float start=run.day*1440+run.minutes;
            Need(run.DryAtHearth(stove)=="Dried and warmed up","actual stove drying");
            Need(run.Stock(Item.Wood)==stock-1&&run.wetness<=28&&run.chill<=20,"fixed recovery and one real plank");
            return run.day*1440+run.minutes-start;
        }
        float WarmActual(Expedition run)
        {
            At(run,Foxglove.RingX,Foxglove.RingZ+1.2f);run.fieldFireFuel=0;run.bag.Add(Item.Wood);
            Need(run.TendFieldFire("Add fuel")=="Campfire lit","actual outdoor fire fuel");
            run.minutes=750;run.wetness=70;run.chill=75;float start=run.day*1440+run.minutes;
            Need(!run.Raining&&run.TendFieldFire("Warm up")=="Warmed by campfire","actual field warm-up");
            float elapsed=run.day*1440+run.minutes-start;
            Need(Math.Abs(run.fieldFireFuel-(120-elapsed))<.002f&&run.wetness<=48&&run.chill<=52,"fire burns actual minutes and fixed recovery");
            return elapsed;
        }
        Need(Math.Abs(DryActual(Start())-15)<.002f&&Math.Abs(WarmActual(Start())-15)<.002f,"baseline personal recovery remains fifteen minutes");
        foreach(int cost in new[]{3,5,7})
        {
            int current=weather.SkillPointsAvailable;int[] xp=(int[])weather.skillExperience.Clone();
            Need(weather.SkillPointCost(TalentPath.Weatherwise)==cost&&weather.TrainTalent(TalentPath.Weatherwise),"same finite point costs");
            Need(weather.SkillPointsAvailable==current-cost&&System.Linq.Enumerable.SequenceEqual(xp,weather.skillExperience),"no practice XP or currency duplication");
            int expected=15-2*weather.TalentRank(TalentPath.Weatherwise);
            Need(Math.Abs(DryActual(weather)-expected)<.002f&&Math.Abs(WarmActual(weather)-expected)<.002f,"both actual actions use purchased shorter duration");
        }
        Need(weather.TalentSpent(TalentPath.Weatherwise)==15&&!weather.TrainTalent(TalentPath.Weatherwise)&&weather.WeatherCareMinutes==9,"weatherwise rank bound");
        int restoredEarned=weather.SkillPointsEarned;
        Need(weather.RestoreCounty()&&weather.WeatherCareMinutes==9&&weather.SkillPointsEarned==restoredEarned&&weather.TalentSpent(TalentPath.Weatherwise)==15,"weatherwise persists");
        var priorSix=Discover();priorSix.skillPointTalents=new[]{1,1,1,1,1,1};int oldAvailable=priorSix.SkillPointsAvailable;
        Need(priorSix.RestoreCounty()&&priorSix.skillPointTalents.Length==7&&priorSix.SkillPointsSpent==18&&priorSix.SkillPointsAvailable==oldAvailable&&priorSix.TalentRank(TalentPath.Weatherwise)==0,"all six old ranks preserved");
        for(int i=0;i<6;i++)Need(priorSix.TalentRank((TalentPath)i)==1,"old rank unchanged");
        priorSix.skillPointTalents[6]=99;
        Need(priorSix.RestoreCounty()&&priorSix.SkillPointsSpent<=priorSix.SkillPointsEarned,"invalid newest rank trimmed");
        for(int i=0;i<6;i++)Need(priorSix.TalentRank((TalentPath)i)==1,"new overspend never erases valid old purchase");
        Need(Expedition.MaximumSkillPoints==81,"one additional authored school study claim and no other new points");
        Console.WriteLine("Specializations: actual sprint stamina, finite timed search, cooked meal nutrition, real warm/dry time, shared currency, caps and old three/five/six-slot migration passed.");
    }
    static void SchoolTraining()
    {
        var g=Start();var school=g.ByKey(Parcel.School+400);var note=school.items.Find(o=>o.label==Expedition.SchoolTrainingNote);
        Need(note!=null,"actual stable upper school note");bool reached=false;
        for(int i=0;i<24&&!reached;i++)
        {
            float a=i*.2617994f,x=note.X+1.15f*(float)Math.Cos(a),z=note.Z+1.15f*(float)Math.Sin(a);
            if(!school.Contains(x,z)||!school.Sight(x,z,note.X,note.Z))continue;
            At(g,x,z,school.Level);reached=g.inside==school&&!g.obstacles.Exists(b=>b.Overlaps(x,z));
        }
        Need(reached&&g.TrainingNoteAvailable(note),"actual reachable school preparedness note");
        int before=g.SkillPointsEarned;float clock=g.MealNow;g.Act(note,"Inspect");
        Need(g.notice==school.clue&&g.SkillPointsEarned==before,"original hint and no inspect reward");
        g.Act(note,"Study training notes");Need(g.TrainingSkillPoints==1&&g.SkillPointsEarned==before+1&&Math.Abs(g.MealNow-clock-8)<.01f,"finite one-point school study");
        clock=g.MealNow;g.Act(note,"Study training notes");Need(g.MealNow==clock&&g.SkillPointsEarned==before+1&&!g.TrainingNoteAvailable(note),"no repeat study credit");
        Need(g.RestoreCounty()&&g.TrainingSkillPoints==1&&g.SkillPointsEarned==before+1,"school study restoration");
        Console.WriteLine("Willow preparedness: one actual reachable authored note, original clue, exact eight minutes, one point, no duplicate and restore passed");
    }
    public static void Run()
    {
        SchoolTraining();
        var g=Start();
        g.Progress();Need(g.SkillPointsAvailable==0&&g.ExplorationSkillPoints==0,"starting district is not a free discovery");
        g.tracking=1;g.Progress();Need(g.SkillPointsEarned==0,"tracking grants nothing");
        Need(!g.TrainTalent(PlayerSkill.Trailcraft)&&!g.TrainTalent((PlayerSkill)99),"no balance or invalid purchases");
        FirstClinic(g);
        Need(g.ExplorationSkillPoints==2&&g.SkillPointsAvailable==4,"clinic visit and actual mission supply first purchase: map="+g.ExplorationSkillPoints+" total="+g.SkillPointsAvailable+" landmarks="+g.skillPointLandmarks+" visited="+string.Join(",",g.visited));
        int oldXP=g.SkillXP(PlayerSkill.Trailcraft);
        Need(g.TrainTalent(PlayerSkill.Trailcraft)&&g.TalentRank(PlayerSkill.Trailcraft)==1&&g.SkillPointsAvailable==1,"first permanent talent costs three");
        Need(g.SkillXP(PlayerSkill.Trailcraft)==oldXP&&Math.Abs(g.GatherMultiplier-.96f)<.001f&&Math.Abs(g.QuietFootMultiplier-.96f)<.001f,"talent improves real modifiers without adding XP");
        At(g,14,0);Need(g.SkillPointsAvailable==1,"revisit and progress do not reaward");
        At(g,-40,-40);int after=g.SkillPointsEarned;
        Need((g.skillPointDistricts&(1<<County.Zone(-40,-40)))!=0&&after>4,"first real district visit credits once");
        At(g,0,0);At(g,-40,-40);Need(g.SkillPointsEarned==after,"district revisit no payout");
        var prison=g.ByKey(Parcel.Prison);int mapBefore=g.ExplorationSkillPoints;
        At(g,prison.x,prison.z-prison.d-1.2f);
        Need(g.visited.Contains(Parcel.Prison)&&g.ExplorationSkillPoints>mapBefore,"actual landmark discovery credits once");
        after=g.SkillPointsEarned;At(g,prison.x,prison.z-prison.d-1.2f);Need(g.SkillPointsEarned==after,"landmark repeat no payout");
        Need(g.AwardPersonalStoryOnce()&&!g.AwardPersonalStoryOnce()&&g.SkillPointsEarned==after+3,"personal-story hook is idempotent");
        Need(g.TrainTalent(PlayerSkill.Care)&&g.CareBonus==1,"care talent adds practical treatment");
        g.health=65;g.bleeding=1;g.woundLoad=40;g.Consume(Item.Bandage);
        Need(g.woundLoad==32,"actual bandage treatment gains extra wound reduction");
        // Save restoration re-reads genuine completion ledgers without duplicating their currency.
        int earned=g.SkillPointsEarned,spent=g.SkillPointsSpent;
        Need(g.RestoreCounty()&&g.SkillPointsEarned==earned&&g.SkillPointsSpent==spent,"restore preserves finite earned and spent currency");
        g.Progress();Need(g.SkillPointsEarned==earned,"progress after load cannot duplicate");

        var old=Start();FirstClinic(old);
        old.skillPointDistricts=old.skillPointLandmarks=old.skillPointMissions=old.skillPointLeads=0;
        Need(old.RestoreCounty()&&old.SkillPointsEarned==4&&old.SkillPointsAvailable==4,"legacy discovery and mission retroactive credit");
        Need(old.RestoreCounty()&&old.SkillPointsEarned==4,"legacy credit never repeats");
        old.skillPointTalents=new[]{8,-4,3};
        Need(old.RestoreCounty()&&old.SkillPointsSpent<=old.SkillPointsEarned&&old.TalentRank(PlayerSkill.Care)==0,"malformed talent bounds recovered");

        var lead=Start();FirstClinic(lead);lead.Open=false;At(lead,0,0);
        lead.Step(0,0,false,false,false,.016f);lead.Progress();
        Need(lead.Done,"real safe return");
        int missionBefore=lead.MissionSkillPoints;
        Need(lead.StartFieldLead(Expedition.RangerLead),"accept field lead");
        lead.Progress();Need(lead.MissionSkillPoints==missionBefore,"accepting or tracking optional lead does not grant points");
        void FileRanger()
        {
            At(lead,Reedwater.PierStart+.46f,Reedwater.Z);
            var note=lead.ByKey(Reedwater.Cabin).Find(Fixture.Note);
            At(lead,note.X,note.Z-.62f,note.house.Level);lead.Act(note,"Inspect");
            Need(lead.FieldLeadReady,"physically surveyed boardwalk and inspected ranger note");
            At(lead,0,0);Need(lead.TurnInFieldLead(),"actual report filing");
        }
        FileRanger();Need(lead.MissionSkillPoints==missionBefore+1&&!lead.TurnInFieldLead(),"first report earns point, duplicate blocked");
        lead.day++;Need(lead.StartFieldLead(Expedition.RangerLead),"repeatable lead available next day");
        FileRanger();Need(lead.MissionSkillPoints==missionBefore+1,"repeat lead has supplies/XP but no point farming");

        var rain=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=true};rain.enemies.Clear();
        At(rain,rain.X,rain.Z);Need(rain.rainMission==1,"actual rain mission trigger");
        int rainPoints=rain.MissionSkillPoints;
        var cache=rain.RainbreakCache;At(rain,cache.X-1.15f,cache.Z);
        rain.Act(cache,"Open");rain.Act(cache,"Search");rain.Travel(4);rain.Act(cache,"Take");rain.Progress();
        Need(rain.rainMission==2&&rain.MissionSkillPoints==rainPoints,"recovering cache alone not yet a completed report");
        At(rain,0,0);rain.locker.limit=0;
        Need(!rain.FileRainReport()&&rain.MissionSkillPoints==rainPoints,"blocked report grants nothing");
        rain.locker.limit=90;
        Need(rain.FileRainReport()&&rain.MissionSkillPoints==rainPoints+2&&!rain.FileRainReport(),"actual world event report rewards exactly once");
        var master=Start();
        for(int district=0;district<9;district++)At(master,(district%3-1)*60,(district/3-1)*60);
        foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.FireStation,Parcel.School,Parcel.Prison,Parcel.Mall,Parcel.Cinema,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.Zoo,Parcel.TestZone,RailYard.Id})
        {
            var landmark=master.ByKey(id);At(master,landmark.x,landmark.z-landmark.d-1.2f);
        }
        int reserve=master.SkillPointsAvailable;
        Need(reserve>=15&&master.TrainTalent(PlayerSkill.Workshop)&&master.SkillPointCost(PlayerSkill.Workshop)==5,"map-earned first workshop talent");
        Need(master.TrainTalent(PlayerSkill.Workshop)&&master.SkillPointCost(PlayerSkill.Workshop)==7,"rank two costs five and rank three costs seven");
        Need(master.TrainTalent(PlayerSkill.Workshop)&&master.TalentRank(PlayerSkill.Workshop)==3&&!master.TrainTalent(PlayerSkill.Workshop)&&master.SkillPointsAvailable==reserve-15,"rank cap and exact cumulative spend");
        At(master,0,0);master.camp.claimed=true;master.camp.nextRaid=99;
        var site=new Installation{kind=Facility.Hearth,bay=0,work=15};master.camp.sites.Add(site);
        float workStart=master.minutes;Need(master.Construct(site,"Work")=="Construction complete"&&master.minutes-workStart<14,"trained workshop speeds real construction");
        Specializations();
        Console.WriteLine("Skill points: real map, completed missions, purchases and modifiers, legacy migration, repeat guard and world report passed.");
    }
}
