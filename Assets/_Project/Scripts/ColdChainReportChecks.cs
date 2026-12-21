using System;

namespace Greywood
{
    // The runner and the packaged smoke use the same actual gameplay fixture.
    public static class ColdChainReportChecks
    {
        static void Need(bool yes,string why){if(!yes)throw new Exception("Cold chain: "+why);}
        public static void At(Expedition g,Fitting f)
        {
            g.level=0;g.X=g.CameraX=f.X;g.Z=g.CameraZ=f.Z+.65f;
            g.Plant();g.Refresh(true);g.Travel(0);g.Progress();
        }
        public static Expedition Prepare(float minute=1160)
        {
            var g=new Expedition{day=14,minutes=minute,Open=false,scares=false,silence=999};
            g.enemies.Clear();
            var panel=g.shelter.Find(Fixture.Panel);var fridge=g.shelter.Find(Fixture.Fridge);
            var oven=g.shelter.Find(Fixture.Microwave);
            At(g,panel);g.Act(panel,"Switch on");Need(g.ColdStorageCooling,"physical panel lights the closed fridge");
            At(g,oven);int beans=g.bag.Count(Item.Food);g.Act(oven,"Cook");
            Need(g.bag.Count(Item.Food)==beans-1&&g.bag.Count(Item.Ration)==1,"actual cook spends starter beans");
            At(g,fridge);g.Act(fridge,"Open");
            int meal=g.bag.OldestMealSlot();g.Act(fridge,"Store chilled food",meal);g.Act(fridge,"Close");
            Need(g.coldStorage.Count(Item.Ration)==1&&g.bag.Count(Item.Ration)==0&&g.ColdStorageCooling&&fridge.state.stock==3,
                "actual paid cooked serving is chilled separately from original finite fridge loot");
            return g;
        }
        public static void AdvanceSafely(Expedition g,float untilAbsolute)
        {
            while(g.MealNow<untilAbsolute)
            {
                if(g.thirst>=65&&g.bag.Count(Item.Water)>0)g.Consume(Item.Water);
                g.Advance(Math.Min(60,untilAbsolute-g.MealNow));
                Need(g.health>0,"QA still alive");
            }
        }
        public static Expedition NearCut(float minute=1160)
        {
            var g=Prepare(minute);
            AdvanceSafely(g,15*1440+1078);
            Need(g.ShelterMainsAvailable&&g.coldChainResult==0,"powered day before exact cutoff");
            return g;
        }
        public static void FirstCut(Expedition g,bool discover=true)
        {
            g.Advance(2);
            Need(g.coldChainResult>0&&!g.ColdChainDiscovered&&!g.ShelterMainsAvailable&&g.coldChainCut==15*1440+1080&&
                g.coldChainDeadline>g.MealNow,"actual transition bookmarks previously chilled known serving");
            if(discover)At(g,g.shelter.Find(Fixture.Fridge));
        }
        public static bool Take(Expedition g)
        {
            var f=g.shelter.Find(Fixture.Fridge);At(g,f);if(!f.state.open)g.Act(f,"Open");
            int meal=g.coldStorage.OldestMealSlot();
            if(meal>=0)g.Act(f,"Take chilled food",meal);
            return g.coldChainTook;
        }
        public static void Run()
        {
            var old=new Expedition();old.tracking=Expedition.ColdChainTracking;old.RestoreColdChain();
            Need(!old.ColdChainDiscovered&&old.tracking==0,"old save has no evidence or tracked objective");

            var g=NearCut();FirstCut(g);
            var f=g.shelter.Find(Fixture.Fridge);
            Need(g.ColdChainUrgent&&g.TrackColdChain()&&g.Destination(out float x,out float z)&&x==f.X&&z==f.Z&&
                ObjectiveInbox.Build(g).Exists(e=>e.Kind==ObjectiveInboxKind.ColdChain&&e.Tracked&&e.Urgent),"real nearby discovery, inbox and waypoint");
            int points=g.MissionSkillPoints;
            Need(Take(g)&&g.bag.Count(Item.Ration)==1&&!g.ColdChainCanFile,"genuine transfer alone does not prove consumption");
            g.RestoreColdChain();Need(g.coldChainTook&&g.ColdChainUrgent,"midway validated state");
            g.Consume(Item.Ration);
            Need(g.bag.Count(Item.Ration)==0&&g.coldStorage.Count(Item.Ration)==0&&g.ColdChainCanFile&&
                g.FileColdChain()=="Meal used before spoilage"&&g.MissionSkillPoints==points&&g.tracking==0,"ordinary use and local report no bonuses");
            g.RestoreColdChain();Need(g.FileColdChain()=="Cold-chain record already filed"&&g.bag.Count(Item.Ration)==0,"no repeat");
            g=NearCut();FirstCut(g,false);
            AdvanceSafely(g,15*1440+1200);
            Need(!g.ColdChainDiscovered&&g.coldStorage.Count(Item.Ration)==1&&g.coldStorage.FreshPerishableCount(Item.Ration,g.MealNow)==0,"unseen actual loss, no revival from restored power");
            At(g,g.shelter.Find(Fixture.Fridge));Need(g.FileColdChain()=="Spoiled meal recorded","record loss on physical visit");
            g=NearCut(1360);FirstCut(g);
            AdvanceSafely(g,15*1440+1200);Need(g.ColdStorageCooling&&g.coldStorage.FreshPerishableCount(Item.Ration,g.MealNow)==1&&
                g.FileColdChain()=="Meal kept cold after power returned","restore exactly on real feeder with closed apparatus");
            g=NearCut(1310);FirstCut(g);
            Need(g.coldChainDeadline==15*1440+1200,"original deadline exactly meets real restart");
            AdvanceSafely(g,15*1440+1200);
            Need(g.FileColdChain()=="Spoiled meal recorded","same instant restart does not make an expired serving fresh");
            g=NearCut(1360);FirstCut(g);f=g.shelter.Find(Fixture.Fridge);g.Act(f,"Open");
            AdvanceSafely(g,15*1440+1200);Need(g.ColdChainUrgent&&!g.ColdStorageCooling,"open appliance cannot count as restored");
            g.Act(f,"Close");g.Advance(1);Need(g.FileColdChain()=="Meal kept cold after power returned","physical closure restores actual cooling");
            g=NearCut();FirstCut(g);Need(Take(g),"actual withdrawal");
            // Ordinary placement/drop is not proof that the meal was used.
            int slot=g.bag.OldestMealSlot();g.Drop(slot);
            AdvanceSafely(g,15*1440+1200);Need(g.FileColdChain()=="Meal outcome not verified","unverified dropped serving never credited as used or spoiled in fridge");
            g=NearCut();FirstCut(g);Need(Take(g),"authentic packed serving before ambiguous duplicate");
            g.bag.AddMeal(g.coldChainDeadline);g.Consume(Item.Ration);
            Need(!g.coldChainTook&&!g.ColdChainCanFile,"indistinguishable duplicate serving cannot verify original use");
            g=NearCut();FirstCut(g);Need(Take(g),"authentic packed serving before physical drop");
            g.Drop(g.bag.OldestMealSlot());Need(!g.coldChainTook,"actual outgoing ground transfer immediately invalidates receipt");
            var drop=g.drops.Find(d=>d.state.item==(int)Item.Ration);
            At(g,drop);g.Act(drop,"Pick up");g.Consume(Item.Ration);
            Need(!g.ColdChainCanFile,"unverified relocation cannot be silently certified as direct fridge use");
            g=NearCut();FirstCut(g);Need(Take(g),"authentic packed serving before return");f=g.shelter.Find(Fixture.Fridge);
            g.Act(f,"Store chilled food",g.bag.OldestMealSlot());Need(!g.coldChainTook&&!g.ColdChainCanFile,"returning actual serving invalidates carried evidence");
            g=NearCut();f=g.shelter.Find(Fixture.Fridge);g.Act(f,"Open");g.Advance(2);g.Progress();
            Need(g.coldChainResult==0&&!g.ColdChainDiscovered,"already open appliance was not cooling at cutoff");
            g=NearCut();At(g,g.shelter.Find(Fixture.Panel));g.Act(g.shelter.Find(Fixture.Panel),"Switch off");
            g.Advance(1);g.Progress();Need(g.coldChainResult==0&&g.ShelterMainsAvailable,"manual panel shutdown is not the scheduled event");
            var whole=NearCut(1360);var slices=NearCut(1360);
            whole.Advance(124);
            for(int i=0;i<124;i++)slices.Advance(1);
            Need(whole.coldChainCut==slices.coldChainCut&&Math.Abs(whole.coldChainDeadline-slices.coldChainDeadline)<.005f&&
                whole.coldChainResult==slices.coldChainResult,"clock subdivision does not swap scheduled outcome");
            Console.WriteLine("Cold chain: actual beans/cooking and fridge storage, real exact feeder interruption, local discovery, ordinary fresh use, powered recovery, stale and unverified relocation, no forced inputs or bonus passed");
        }
    }
}
