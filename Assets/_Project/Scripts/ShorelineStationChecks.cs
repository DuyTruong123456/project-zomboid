using System;
namespace Greywood
{
    public static class ShorelineStationChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Shoreline station: "+why);}
        public static void At(Expedition g,float x,float z)
        {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
        public static void AtStation(Expedition g)=>At(g,ShorelineStation.X,ShorelineStation.Z-.50f);
        public static Expedition Starter()
        {
            var g=new Expedition{scares=false,silence=999,minutes=750};g.bag=new Pack();
            Need(g.bag.Add(Item.Wood)&&g.bag.Add(Item.Parts)&&g.bag.Add(Item.Cloth),"real rig inputs");
            g.Craft(3);Need(g.fishingRig&&g.bag.Count(Item.Wood)==0&&g.bag.Count(Item.Parts)==0,"real original fishing rig crafted");
            AtStation(g);Need(Reedwater.Pier(g.X,g.Z)&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&g.ForestPrompt=="E   Prepare station (plank + scrap)","actual unobstructed boardwalk station interaction");
            return g;
        }
        public static void Begin(Expedition g)=>g.Step(0,0,false,false,true,.016f);
        public static void Finish(Expedition g){for(int i=0;i<160&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);}
        public static void Use(Expedition g){Begin(g);Finish(g);}
        public static Expedition Built()
        {
            var g=Starter();Need(g.bag.Add(Item.Wood)&&g.bag.Add(Item.Parts),"real materials");Use(g);
            Need(g.shorelineStationBuilt&&g.bag.Count(Item.Wood)==0&&g.bag.Count(Item.Parts)==0,"paid timed setup");
            return g;
        }
        public static void Set(Expedition g)
        {Need(g.bag.Add(Item.Herbs),"abstract herb token");Use(g);Need(g.shorelineStationState==ShorelineStation.Waiting&&g.bag.Count(Item.Herbs)==0&&g.ShorelineStationMinutes>0,"actual paid pending state");}
        static void Due(Expedition g)=>g.Advance(Math.Max(.02f,g.shorelineStationDue-g.MealNow+.03f));
        static void Manual(Expedition g)
        {
            At(g,ForestGoods.FishX,ForestGoods.FishZ);
            Need(g.ForestPrompt.Contains("Cast"),"original manual cast remains reachable");
            Use(g);
        }
        public static void Seasonal()
        {
            var g=Built();g.day=137;g.minutes=740;g.pondLevel=50;
            Need(g.FishRemaining==1&&Math.Abs(g.SeasonalFishingTime-1.2f)<.001f,"actual winter quota and colder slower manual cast");
            Set(g);Manual(g);Need(g.FishRemaining==0&&g.bag.Count(Item.Fish)==1,"manual catch exhausts one real winter fish");
            Due(g);Need(g.shorelineStationState==ShorelineStation.Empty&&g.bag.Count(Item.Fish)==1,"station cannot duplicate exhausted winter stock");
            g=Built();g.day=137;g.minutes=740;Set(g);Due(g);
            Need(g.shorelineStationState==ShorelineStation.Caught&&g.FishRemaining==0,"unattended actual catch uses same winter stock");
            At(g,ForestGoods.FishX,ForestGoods.FishZ);Need(g.ForestPrompt=="Fish scarce • try tomorrow","manual cast blocked after station catches only fish");
            g.day++;Need(g.FishRemaining==1,"one fish returns next winter day");
            g.day=196;Need(g.FishRemaining==2&&g.SeasonalFishingTime==1,"spring ordinary finite supply returns");
            g=Built();g.day=105;g.minutes=1380;Set(g);int originalDay=g.day;Due(g);
            Need(g.day==originalDay+1&&g.CalendarDate.Season==CountySeason.Winter&&g.FishRemaining==0&&g.shorelineStationState==ShorelineStation.Caught,"historical due day uses winter stock rather than autumn set day");
            var winter=new Expedition{scares=false};winter.ChooseOrigin(SurvivorOrigin.Morgan);winter.ChooseStartChallenge(StartChallenge.WinterArrival);
            Need(winter.day==1&&winter.FishRemaining==1&&winter.SeasonalFishingTime>1,"actual alternate winter climate on first survival day");
            Console.WriteLine("Seasonal pond: real winter one-fish quota and slower casts, shared station stock, historical season-boundary debit and alternate winter start passed");
        }
        public static void Run()
        {
            Seasonal();
            var g=Starter();Use(g);Need(!g.shorelineStationBuilt,"missing materials no build");
            g.bag.Add(Item.Wood);g.bag.Add(Item.Parts);Begin(g);Need(g.ShorelineStationWork,"actual timed build");
            g.Step(1,0,false,false,false,.05f);Need(!g.ForestBusy&&!g.shorelineStationBuilt&&g.bag.Count(Item.Wood)==1&&g.bag.Count(Item.Parts)==1,"movement cancellation before payment");
            AtStation(g);Use(g);Set(g);float due=g.shorelineStationDue;
            Need(g.FishRemaining==2&&g.bag.Count(Item.Fish)==0,"setting does not summon or reserve new fish");
            Manual(g);Need(g.FishRemaining==1&&g.bag.Count(Item.Fish)==1,"ordinary manual catch shares quota");
            Due(g);Need(g.shorelineStationState==ShorelineStation.Caught&&g.FishRemaining==0&&g.bag.Count(Item.Fish)==1&&Math.Abs(g.ShorelineCatchDeadline-due-Expedition.RawFishLifetime)<.01f,"due time commits actual last fish, not inventory");
            Need(g.ForestPrompt=="Fish scarce • try tomorrow","manual quota exhausted");
            AtStation(g);int cap=g.bag.limit;g.bag.limit=g.bag.Load;Use(g);
            Need(g.shorelineStationState==ShorelineStation.Caught&&g.bag.Count(Item.Fish)==1,"full pack retains actual catch");
            g.bag.limit=cap;float expiry=g.ShorelineCatchDeadline;g.Advance(30);Use(g);
            Need(g.shorelineStationState==ShorelineStation.Idle&&g.bag.Count(Item.Fish)==2&&g.bag.LatestPerishableDeadline(Array.FindIndex(g.bag.ids,x=>x==(int)Item.Fish))==expiry&&g.FishRemaining==0,"retrieval transfers exactly one remaining serving with original due freshness");
            Use(g);Need(g.bag.Count(Item.Fish)==2,"no duplicate retrieval or set when pool empty");
            g=Built();Set(g);Use(g);Need(g.shorelineStationState==ShorelineStation.Idle&&g.bag.Count(Item.Herbs)==0&&g.FishRemaining==2,"cancel pending set loses paid token, does not debit fish");
            g=Built();Set(g);Manual(g);Manual(g);Due(g);Need(g.shorelineStationState==ShorelineStation.Empty&&g.FishRemaining==0&&g.bag.Count(Item.Fish)==2,"two manual catches exhaust pool before unattended due time");
            AtStation(g);Use(g);Need(g.shorelineStationState==ShorelineStation.Idle&&g.bag.Count(Item.Fish)==2,"empty clear no output");
            g=Built();Set(g);Due(g);g.Advance(Expedition.RawFishLifetime+1);AtStation(g);Need(g.shorelineStationState==ShorelineStation.Empty&&g.FishRemaining==1,"late fish spoils at actual due deadline");
            Use(g);Need(g.bag.Count(Item.Fish)==0,"expired catch no fresh output");
            g=Built();g.minutes=1380;Set(g);int startDay=g.day;Manual(g);Manual(g);Need(g.day==startDay&&g.FishRemaining==0,"actual prior day manual pool consumed");
            Due(g);Need(g.day==startDay+1&&g.shorelineStationState==ShorelineStation.Caught&&g.FishRemaining==1&&g.fishDay==g.day,"midnight due debits due day's real stock");
            g=Built();Set(g);g.Advance(3000);Need(g.shorelineStationState==ShorelineStation.Empty&&g.FishRemaining==2&&g.bag.Count(Item.Fish)==0,"multi-day skip resolves once, no repeated generation or debit of later days");
            g=Built();g.bag.Add(Item.Herbs);Begin(g);g.enemies.Add(new Infected(9980,g.X+2,g.Z){stagger=99});g.Step(0,0,false,false,false,.05f);
            Need(!g.ForestBusy&&g.shorelineStationState==ShorelineStation.Idle&&g.bag.Count(Item.Herbs)==1,"actual nearby infected cancels before payment");
            var coarse=Built();Set(coarse);var fine=Built();Set(fine);
            coarse.Advance(120);for(int i=0;i<120;i++)fine.Advance(1);
            Need(coarse.shorelineStationState==fine.shorelineStationState&&coarse.FishRemaining==fine.FishRemaining&&Math.Abs(coarse.ShorelineCatchDeadline-fine.ShorelineCatchDeadline)<.01f,"clock skip and incremental time agree");
            g=Built();Set(g);g.shorelineStationDue=g.MealNow-1;g.RestoreForestGoods();Need(g.shorelineStationState==ShorelineStation.Empty&&g.FishRemaining==2,"invalid overdue saved pending cannot generate free fish");
            Console.WriteLine("Shoreline station: real boardwalk and timed paid actions, shared manual quota, actual due time/midnight, exact retrieval expiry, full-pack/danger/movement cancellation, empty/spoil/no duplication and old restore safeguards passed");
        }
    }
}
