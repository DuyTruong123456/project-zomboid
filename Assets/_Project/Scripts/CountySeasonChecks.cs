using System;
namespace Greywood
{
    public static class CountySeasonChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("County seasons: "+why);}
        public static Expedition Outside(int day,float minute)
        {
            var g=new Expedition{X=-90,Z=49,CameraX=-90,CameraZ=49,day=day,minutes=minute,scares=false,silence=999};
            for(int i=0;i<9;i++)g.explored.Add(i);
            g.enemies.Clear();g.Refresh(true);g.Travel(0);g.Plant();
            Need(!g.RainCover&&!g.ShoreWading,"real exposed free county location");
            return g;
        }
        public static void WinterArrival()
        {
            for(int i=0;i<SurvivorBackground.Count;i++)
            {
                var standard=new Expedition();var winter=new Expedition();
                Need(standard.ChooseOrigin((SurvivorOrigin)i)&&winter.ChooseOrigin((SurvivorOrigin)i),"actual matching origins");
                Need(standard.ChooseStartChallenge(StartChallenge.Standard)&&winter.ChooseStartChallenge(StartChallenge.WinterArrival),"actual optional winter creation");
                Need(winter.CalendarDate.Numeric=="01/01"&&winter.CalendarDate.Year==1&&winter.CalendarDate.Season==CountySeason.Winter&&winter.day==1&&winter.Stage==0&&winter.PersonalStoryStage==0&&winter.Home,"climate changes, not story clock or starting location");
                Need(winter.bag.Load==standard.bag.Load&&winter.health==standard.health&&winter.rounds==standard.rounds&&winter.enemies.Count==standard.enemies.Count&&winter.ShelterMainsAvailable==standard.ShelterMainsAvailable,"no initial gear, health, population or utility changes");
                foreach(Item item in Enum.GetValues(typeof(Item)))Need(winter.bag.Count(item)==standard.bag.Count(item),"all actual origin inventory unchanged");
            }
            int extra=0;
            for(int d=1;d<=60;d++)
            {
                int count=0;
                for(int b=0;b<10;b++)
                {
                    bool legacy=WeatherCalendar.LegacyRainBlock(d,b),rain=WeatherCalendar.RainBlock(d,b,CountySeasons.WinterStartOffset);
                    Need(!legacy||rain,"original quest wet windows guaranteed");if(rain&&!legacy){count++;extra++;}
                }
                Need(count<=1,"at most one seasonal bonus block");
                foreach(var period in WeatherCalendar.Outlook(d,1430,CountySeasons.WinterStartOffset))
                    for(long t=period.Start;t<period.End;t++)Need(WeatherCalendar.Raining(1+(int)(t/1440),(int)(t%1440),CountySeasons.WinterStartOffset)==period.Rain,"accurate survival-day seasonal radio");
            }
            Need(extra>0,"actual early winter seasonal rainfall");
            Expedition Start(bool winter)
            {
                var g=new Expedition{scares=false,silence=999};g.ChooseOrigin(SurvivorOrigin.Morgan);g.ChooseStartChallenge(winter?StartChallenge.WinterArrival:StartChallenge.Standard);
                g.X=g.CameraX=-90;g.Z=g.CameraZ=49;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.camp.nextRaid=99;g.minutes=10;g.wetness=g.chill=0;
                return g;
            }
            var cold=Start(true);var warm=Start(false);
            Need(!cold.RainCover&&!cold.ShoreWading&&cold.CalendarDate.Season==CountySeason.Winter,"real exposed location on winter day one");
            // Pick the same available dry weather block for both starts.
            int dry=0;for(int m=10;m<1440;m+=150)if(!WeatherCalendar.Raining(1,m)&&!WeatherCalendar.Raining(1,m,CountySeasons.WinterStartOffset)){dry=m;break;}
            Need(dry>0,"actual shared dry interval");cold.minutes=warm.minutes=dry;
            cold.Advance(30);warm.Advance(30);
            Need(cold.chill>=warm.chill&&cold.health==warm.health&&cold.day==1&&warm.day==1,"bounded actual early cold without direct damage or skipped story");
            var plot=new Installation{kind=Facility.Garden,bay=0,soil=100,wet=90};var summerPlot=new Installation{kind=Facility.Garden,bay=0,soil=100,wet=90};
            cold.camp.claimed=warm.camp.claimed=true;cold.camp.seeds=warm.camp.seeds=3;cold.camp.sites.Add(plot);warm.camp.sites.Add(summerPlot);
            Need(cold.Tend(plot,4,"Plant").StartsWith("Planted")&&warm.Tend(summerPlot,4,"Plant").StartsWith("Planted"),"actual winter and summer planting");
            cold.Advance(60);warm.Advance(60);
            Need(cold.GardenForecastHours(plot,4)>warm.GardenForecastHours(summerPlot,4)&&plot.growth<summerPlot.growth,"actual early winter growth and forecasts agree");
            cold.minutes=1439;cold.Advance(2);Need(cold.day==2&&cold.CalendarDate.Numeric=="02/01","actual calendar and original day advance independently");
            Console.WriteLine("Winter arrival: all six original starts, alternate early winter, original mission/utility days, bounded real rainfall, exact outlook and physical crop consequences passed");
        }
        public static void OtherArrivals()
        {
            foreach(var choice in new[]{(StartChallenge.AutumnArrival,CountySeason.Autumn,"01/09", "02/09"),(StartChallenge.SpringArrival,CountySeason.Spring,"01/04","02/04")})
            {
                for(int i=0;i<SurvivorBackground.Count;i++)
                {
                    var standard=new Expedition();var g=new Expedition();standard.ChooseOrigin((SurvivorOrigin)i);g.ChooseOrigin((SurvivorOrigin)i);standard.ChooseStartChallenge(StartChallenge.Standard);
                    Need(g.ChooseStartChallenge(choice.Item1)&&g.CalendarDate.Season==choice.Item2&&g.CalendarDate.Numeric==choice.Item3&&g.CalendarDate.Year==1&&g.day==1&&g.Stage==0&&g.PersonalStoryStage==0&&g.Home,"actual alternate calendar and original story day");
                    Need(g.bag.Load==standard.bag.Load&&g.health==standard.health&&g.rounds==standard.rounds&&g.enemies.Count==standard.enemies.Count&&g.ShelterMainsAvailable==standard.ShelterMainsAvailable,"original gear/health/population/utilities preserved");
                    foreach(Item item in Enum.GetValues(typeof(Item)))Need(g.bag.Count(item)==standard.bag.Count(item),"all actual origin stock unchanged");
                    g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.minutes=1439;g.Advance(2);Need(g.day==2&&g.CalendarDate.Numeric==choice.Item4&&g.CalendarDate.Year==1,"actual alternate midnight");
                    for(int d=1;d<=50;d++)for(int b=0;b<10;b++)Need(!WeatherCalendar.LegacyRainBlock(d,b)||WeatherCalendar.RainBlock(d,b,g.CalendarOffset),"original event rain windows preserved");
                }
            }
            Console.WriteLine("Autumn/spring starts: all six original starts, exact Year1 dates and midnight, original gear/story/utilities and legacy rain windows passed");
        }
        public static void MixedStarts()
        {
            foreach(var climate in new[]{ArrivalClimate.Autumn,ArrivalClimate.Winter,ArrivalClimate.Spring})
            foreach(var challenge in new[]{StartChallenge.Standard,StartChallenge.LeanSupplies,StartChallenge.ExhaustedArrival,StartChallenge.ScavengedHomes})
            foreach(var origin in new[]{SurvivorOrigin.Morgan,SurvivorOrigin.ClinicAide,SurvivorOrigin.FireResponder})
            {
                var baseline=new Expedition{ambientPopulation=AmbientPopulation.Crowded};
                var combined=new Expedition{ambientPopulation=AmbientPopulation.Crowded};
                Need(baseline.ChooseOrigin(origin)&&combined.ChooseOrigin(origin),"same actual origin");
                Need(baseline.ChooseStartChallenge(challenge,123456)&&combined.ChooseStartChallenge(challenge,123456,climate),"actual independent choices");
                Need(combined.StartPreset==challenge&&combined.ExplicitClimate==climate&&combined.CalendarOffset==ArrivalClimates.Offset(climate),"separate saved selections and actual rebased weather");
                Need(combined.CalendarDate.Year==1&&combined.CalendarDate.Season==(climate==ArrivalClimate.Autumn?CountySeason.Autumn:climate==ArrivalClimate.Winter?CountySeason.Winter:CountySeason.Spring)&&combined.day==1&&combined.Stage==0&&combined.PersonalStoryStage==0,"first survival story and actual requested weather season coexist");
                Need(combined.hunger==baseline.hunger&&combined.thirst==baseline.thirst&&combined.fatigue==baseline.fatigue&&combined.Energy==baseline.Energy&&combined.rounds==baseline.rounds&&combined.health==baseline.health&&combined.ShelterMainsAvailable==baseline.ShelterMainsAvailable&&combined.enemies.Count==baseline.enemies.Count,"all actual challenge costs, starting population and original utilities preserved");
                foreach(Item item in Enum.GetValues(typeof(Item)))Need(combined.bag.Count(item)==baseline.bag.Count(item),"actual same inventory for same supply option");
                foreach(var house in combined.parcels)if(Expedition.ScavengedHome(house.id))
                {
                    var other=baseline.ByKey(house.id);
                    for(int n=0;n<house.items.Count;n++)Need(house.items[n].state.stock==other.items[n].state.stock,"seeded physical stock unchanged by season");
                }
                Need(!combined.ChooseStartChallenge(StartChallenge.Standard,0,ArrivalClimate.Original),"no mid-run option mutation");
                combined.hungerPerHour=combined.thirstPerHour=combined.fatiguePerHour=0;combined.minutes=1439;combined.Advance(2);
                Need(combined.day==2&&combined.CalendarDate.Day==2&&combined.CalendarDate.Year==1,"actual midnight with combined climate");
            }
            var old=new Expedition{startChallenge=(int)StartChallenge.WinterArrival};old.RestoreStartChallenge();
            Need(old.ExplicitClimate==ArrivalClimate.Original&&old.ArrivalClimatePreset==ArrivalClimate.Winter&&old.CalendarDate.Numeric=="01/01","legacy seasonal save retained");
            var invalid=new Expedition{startClimate=999};invalid.RestoreStartChallenge();Need(invalid.CalendarOffset==0&&invalid.ExplicitClimate==ArrivalClimate.Original,"invalid climate restores original");
            var bad=new Expedition();bad.ChooseOrigin(SurvivorOrigin.Morgan);
            Need(!bad.ChooseStartChallenge(StartChallenge.WinterArrival,0,ArrivalClimate.Spring)&&!bad.startChallengeApplied,"conflicting legacy and explicit dates rejected before mutation");
            Console.WriteLine("Mixed arrival settings: 36 actual challenge/season/origin combinations with crowded population, same physical stock, gear and original story days; legacy saves retained");
        }
        public static int BonusDay(out int bonus)
        {
            for(int d=50;d<180;d++)
            {
                bonus=CountySeasons.ExtraRainBlock(d);
                if(bonus>=0&&bonus<9&&!WeatherCalendar.LegacyRainBlock(d,bonus+1))return d;
            }
            bonus=-1;throw new Exception("County seasons: no seasonal bonus period");
        }
        public static int DryWinterNight()
        {
            for(int d=110;d<170;d++)if(CountySeasons.Date(d).Season==CountySeason.Winter&&!WeatherCalendar.Raining(d,10))return d;
            throw new Exception("County seasons: no dry winter night");
        }
        static Expedition Garden(int day,int seed,float minute,out Installation site,bool plant=true)
        {
            var g=new Expedition{day=day,minutes=minute,scares=false,silence=999,hungerPerHour=0,thirstPerHour=0,fatiguePerHour=0};
            g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=int.MaxValue;g.camp.seeds=5;
            site=new Installation{kind=Facility.Garden,bay=0,soil=100};g.camp.sites.Add(site);
            if(plant)Need(g.Tend(site,seed,"Plant").StartsWith("Planted")&&g.camp.seeds==4,"real planting uses seed");
            return g;
        }
        public static Expedition RipeGarden(out Installation mature)
        {
            var g=Garden(1,1,740,out mature);g.camp.raw=5;
            for(int i=0;i<12&&mature.Stage!=5;i++)
            {
                if(mature.wet<40)Need(g.Tend(mature,1,"Water")=="Watered • 1 L","actual paid irrigation for healthy late crop");
                g.Advance(120);
            }
            Need(mature.Stage==5&&mature.HarvestLoss==0&&mature.ripeMinutes<120,"actual healthy crop reaches maturity without premature decay");
            return g;
        }
        public static void HarvestAgeChecks()
        {
            var g=RipeGarden(out var plot);int expected=Seed.All[1].yield,food=g.locker.Count(Item.Food),seeds=g.camp.seeds;
            g.Advance(1440);Need(plot.HarvestLoss==0&&plot.ProjectedYield(1)==expected,"real first day retains full harvest");
            g.Advance(1440);Need(plot.HarvestLoss==1&&plot.ProjectedYield(1)==expected-1,"real two days late reduces food yield");
            g.Advance(2880);Need(plot.HarvestLoss==2&&plot.ProjectedYield(1)==Math.Max(1,expected-2),"late harvest bounded, not total destruction");
            Need(g.Tend(plot,1,"Harvest").StartsWith("Stored")&&g.locker.Count(Item.Food)==food+expected-2&&g.camp.seeds==seeds+2&&plot.ripeMinutes==0,"actual reduced harvest and unchanged seed recovery");
            Need(g.Tend(plot,1,"Plant").StartsWith("Planted")&&plot.ripeMinutes==0,"new crop never inherits prior aging");
            var a=RipeGarden(out var pa);var b=RipeGarden(out var pb);a.Advance(480);for(int i=0;i<48;i++)b.Advance(10);
            Need(Math.Abs(pa.ripeMinutes-pb.ripeMinutes)<.01f,"actual accumulated ripeness independent of advance slices");
            Console.WriteLine("Ripe garden: actual finite planting, irrigation and maturity, generous 48 h window, cap and real late yield, seed recovery and clock equivalence passed");
        }
        public static void GardenChecks()
        {
            for(int d=1;d<=14;d++)
            {
                Need(CountySeasons.GardenMoistureRate(d)==1,"initial fortnight moisture unchanged");
                for(int crop=0;crop<Seed.All.Length;crop++)Need(CountySeasons.GardenGrowthRate(d,crop)==1,"initial fortnight all crops unchanged");
            }
            for(int d=1;d<=730;d++)
            {
                float wet=CountySeasons.GardenMoistureRate(d);
                Need(wet>=.849f&&wet<=1,"bounded seasonal moisture demand");
                for(int crop=0;crop<Seed.All.Length;crop++)
                {
                    float r=CountySeasons.GardenGrowthRate(d,crop);
                    Need(r>=.499f&&r<=1&&Math.Abs(r-CountySeasons.GardenGrowthRate(d+1,crop))<.013f,"all crops remain viable with smooth seasonal changes");
                }
            }
            int winter=137;
            var summer=Garden(1,4,740,out var summerCorn);var cold=Garden(winter,4,740,out var winterCorn);
            var hardy=Garden(winter,5,740,out var winterCabbage);
            summerCorn.wet=winterCorn.wet=winterCabbage.wet=100;
            summer.Advance(60);cold.Advance(60);hardy.Advance(60);
            Need(Math.Abs(summerCorn.growth-1f/Seed.All[4].hours)<.0001f,"actual unmodified warm-weather growth");
            Need(Math.Abs(winterCorn.growth*Seed.All[4].hours-CountySeasons.GardenGrowthRate(winter,4))<.0001f,"actual winter corn slowed");
            Need(Math.Abs(winterCabbage.growth*Seed.All[5].hours-CountySeasons.GardenGrowthRate(winter,5))<.0001f,"actual winter cabbage rate");
            Need(winterCabbage.growth*Seed.All[5].hours>winterCorn.growth*Seed.All[4].hours*1.4f,"hardy crop has seasonal advantage");
            Need(cold.GardenForecastHours(winterCorn,4)>(1-winterCorn.growth)*Seed.All[4].hours,"forecast reflects actual season");
            winterCorn.soil=20;
            Need(cold.GardenForecastHours(winterCorn,4)>(1-winterCorn.growth)*Seed.All[4].hours*2,"forecast reflects actual low soil too");
            int dryMinute=0;for(int m=10;m<1300;m+=150)if(!WeatherCalendar.Raining(winter,m)){dryMinute=m;break;}
            Need(dryMinute>0,"actual dry weather window");
            var dry=Garden(winter,5,dryMinute,out var dryPlot);
            dry.Advance(30);Need(dryPlot.growth==0&&dryPlot.wet==0,"winter moisture modifier never invents water");
            dry.camp.raw=1;Need(dry.Tend(dryPlot,5,"Water")=="Watered • 1 L"&&dry.camp.raw==0,"actual paid winter irrigation");
            dry.Advance(30);Need(dryPlot.growth>0&&dryPlot.wet<65,"actual finite moist growth");
            var whole=Garden(105,5,1430,out var wholePlot);var small=Garden(105,5,1430,out var smallPlot);
            wholePlot.wet=smallPlot.wet=40;whole.Advance(40);for(int i=0;i<40;i++)small.Advance(1);
            Need(whole.day==106&&small.day==106&&Math.Abs(wholePlot.growth-smallPlot.growth)<.000001f&&Math.Abs(wholePlot.wet-smallPlot.wet)<.001f,"actual season boundary and skip vs minute simulation agreement");
            var worker=Garden(winter,5,dryMinute,out var assigned,false);
            worker.camp.raw=2;var farmer=worker.camp.people[0];farmer.joined=farmer.seen=true;farmer.x=assigned.X;farmer.z=assigned.Z;farmer.seed=5;farmer.job=Duty.Farmer;
            worker.Advance(40);
            Need(assigned.crop==5&&assigned.growth>0&&worker.camp.seeds==4&&worker.camp.raw<2,"actual winter farmer plants and irrigates with paid water/seed");
            var harvest=Garden(winter,5,740,out var mature);harvest.camp.raw=3;
            Need(harvest.Tend(mature,5,"Water")=="Watered • 1 L","winter garden initial paid water");
            for(int i=0;i<7&&mature.Stage!=5;i++){if(mature.wet<40)Need(harvest.Tend(mature,5,"Water")=="Watered • 1 L","paid supplemental winter water");harvest.Advance(360);}
            Need(mature.Stage==5&&harvest.camp.raw<3,"hardy winter crops reach real maturity");
            int food=harvest.locker.Count(Item.Food),seeds=harvest.camp.seeds;
            Need(harvest.Tend(mature,5,"Harvest").StartsWith("Stored")&&mature.crop<0&&harvest.locker.Count(Item.Food)==food+Seed.All[5].yield&&harvest.camp.seeds==seeds+2,"winter harvest preserves exact original yield and seed recovery");
            HarvestAgeChecks();
            Console.WriteLine("Seasonal gardens: original fortnight, eight viable crops, real winter growth advantage, finite watering/worker, season boundary clocks and exact harvest passed");
        }
        public static int FrostDay()
        {
            for(int d=106;d<196;d++)
                if(!WeatherCalendar.Raining(d,325)&&!WeatherCalendar.Raining(d,390)&&!WeatherCalendar.Raining(d,740))return d;
            throw new Exception("County seasons: no actual dry winter dawn and midday");
        }
        public static void FrostChecks()
        {
            var g=Outside(FrostDay(),325);
            Need(CountyFrostAppearance.Condition(g)==GroundFrost.Heavy,"actual dry winter cold dawn");
            var pane=g.ByKey(19).Find(Fixture.Window);
            Need(FacadeConditionPlanner.WindowFrost(pane,CountyFrostAppearance.Condition(g))==GroundFrost.Heavy,"actual closed exterior glass responds to genuine frost");
            pane.state.open=true;Need(FacadeConditionPlanner.WindowFrost(pane,GroundFrost.Heavy)==GroundFrost.None,"open pane no artificial ice");pane.state.open=false;
            pane.state.boarded=true;Need(FacadeConditionPlanner.WindowFrost(pane,GroundFrost.Heavy)==GroundFrost.None,"boarded aperture no glass frost");pane.state.boarded=false;
            pane.state.broken=true;Need(FacadeConditionPlanner.WindowFrost(pane,GroundFrost.Heavy)==GroundFrost.None,"broken glass no artificial pane");pane.state.broken=false;

            g.minutes=390;Need(CountyFrostAppearance.Condition(g)==GroundFrost.Light,"actual frost recedes at warmer dawn");
            g.minutes=740;Need(CountyFrostAppearance.Condition(g)==GroundFrost.None,"actual dry winter noon melts frost");
            g.day=1;g.minutes=325;Need(CountyFrostAppearance.Condition(g)==GroundFrost.None,"summer dry dawn has no frost");
            g.day=196;Need(CountyFrostAppearance.Condition(g)==GroundFrost.None,"spring no residual winter frost");
            bool rainChecked=false;
            for(int d=106;d<196&&!rainChecked;d++)for(int m=0;m<450&&!rainChecked;m+=30)
                if(WeatherCalendar.Raining(d,m)){g.day=d;g.minutes=m;Need(CountyFrostAppearance.Condition(g)==GroundFrost.None,"active rain replaces frost");rainChecked=true;}
            Need(rainChecked,"actual winter rain checked");
            Console.WriteLine("County frost: actual season/dry dawn, heavy/light melt, summer/spring and rain guard passed");
        }
        public static void Run()
        {
            WinterArrival();OtherArrivals();MixedStarts();
            FrostChecks();
            var date=CountySeasons.Date(1);Need(date.Numeric=="18/08"&&date.Year==1&&date.Season==CountySeason.Summer,"day one late summer calendar");
            date=CountySeasons.Date(15);Need(date.Numeric=="01/09"&&date.Season==CountySeason.Autumn,"actual next month boundary");
            date=CountySeasons.Date(106);Need(date.Numeric=="01/12"&&date.Season==CountySeason.Winter,"winter begins at December");
            date=CountySeasons.Date(137);Need(date.Numeric=="01/01"&&date.Year==2,"calendar year rollover");
            date=CountySeasons.Date(196);Need(date.Numeric=="01/03"&&date.Season==CountySeason.Spring,"spring calendar boundary");
            date=CountySeasons.Date(366);Need(date.Numeric=="18/08"&&date.Year==2,"fixed full year");
            Need(CountySeasons.Date(int.MaxValue).Year>1&&CountySeasons.Date(-5).Numeric=="18/08","bounded legacy date arithmetic");
            for(int d=1;d<=14;d++)for(int b=0;b<10;b++)
                Need(WeatherCalendar.RainBlock(d,b)==((d*7+b)%4==2)&&CountySeasons.ColdLoad(d)==0,"all original first fortnight windows unchanged");
            int added=0;
            for(int d=1;d<=730;d++)
            {
                int extra=0,wet=0;
                for(int b=0;b<10;b++)
                {
                    bool legacy=WeatherCalendar.LegacyRainBlock(d,b),rain=WeatherCalendar.RainBlock(d,b);
                    Need(!legacy||rain,"legacy mission rainfall never removed");
                    if(rain)wet++;if(rain&&!legacy)extra++;
                }
                Need(extra<=1&&wet<=4,"bounded extra wet block leaves dry travel windows");
                if(CountySeasons.Date(d).Season==CountySeason.Summer)Need(extra==0,"summer legacy rainfall unchanged");
                added+=extra;
                Need(CountySeasons.ColdLoad(d)>=0&&CountySeasons.ColdLoad(d)<=1.001f&&
                    Math.Abs(CountySeasons.ColdLoad(d+1)-CountySeasons.ColdLoad(d))<.025f,"gradual coolness, no abrupt seasonal penalty");
            }
            Need(added>35&&added<350,"meaningful but modest seasonal rainfall");
            int day=BonusDay(out int block);
            var g=Outside(day,block*150+10);g.transmitted=true;
            Need(g.Raining&&!WeatherCalendar.LegacyRainBlock(day,block)&&g.TryWeatherOutlook(out var rows)&&rows[0].Rain,"actual seasonal extra rainfall appears in real radio forecast");
            float pond=g.pondLevel;g.Advance(25);
            Need(g.wetness>8&&g.pondLevel>pond,"actual seasonal rain wets player and raises existing pond");
            g.minutes=(block+1)*150+10;
            Need(!g.Raining&&StreetWeatherAppearance.Condition(g)==StreetSurfaceCondition.Damp,"seasonal rain also produces actual residual damp street");
            foreach(int d in new[]{14,105,136,195,287,365})
            {
                var outlook=WeatherCalendar.Outlook(d,1430);
                Need(outlook[0].StartDay==d&&outlook[outlook.Count-1].EndDay==d+1&&
                    outlook[outlook.Count-1].End-outlook[0].Start==360,"exact forecast across month/season/year rollover");
                foreach(var period in outlook)
                {
                    for(long t=period.Start;t<period.End;t++)
                        Need(WeatherCalendar.Raining(1+(int)(t/1440),(int)(t%1440))==period.Rain,"forecast every minute equals actual calendar");
                }
            }
            g=Outside(14,1438);g.Advance(3);
            Need(g.day==15&&g.CalendarDate.Numeric=="01/09"&&g.CalendarSeason=="Autumn","actual clock advances calendar without separate mutable date");
            int winter=DryWinterNight();
            var bare=Outside(winter,10);var coat=Outside(winter,10);coat.gear[1]=(int)Item.Coat+1;
            var early=Outside(1,10);var roof=new Expedition{X=0,Z=0,day=winter,minutes=10,scares=false,silence=999};roof.Refresh(true);roof.Travel(0);
            Need(roof.RainCover&&!bare.Raining&&!early.Raining,"dry nights and actual shelter");
            bare.Advance(30);coat.Advance(30);early.Advance(30);roof.Advance(30);
            Need(bare.chill>2&&coat.chill<bare.chill&&early.chill==0&&roof.chill==0&&bare.health==100,"gradual winter outdoor night chill, coat/shelter protect, no invented health damage");
            var whole=Outside(136,1438);var little=Outside(136,1438);whole.Advance(22);
            for(int i=0;i<22;i++)little.Advance(1);
            Need(whole.day==little.day&&whole.CalendarDate.Numeric==little.CalendarDate.Numeric&&Math.Abs(whole.pondLevel-little.pondLevel)<.01f&&
                Math.Abs(whole.wetness-little.wetness)<.05f&&Math.Abs(whole.chill-little.chill)<1.0f,"time skip and short clock steps agree across year boundary");
            GardenChecks();
            Console.WriteLine("County seasons: persistent survival-day calendar, legacy fortnight, bounded seasonal wet windows, exact forecast, actual pond/street/wetness, protected winter chill and time-skip consistency passed");
        }
    }
}
