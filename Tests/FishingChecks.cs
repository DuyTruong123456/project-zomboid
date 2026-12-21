using System;
using Greywood;
public static class FishingChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Pond fishing: "+msg);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();
        for(int n=0;n<9;n++)g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static void Begin(Expedition g)=>g.Step(0,0,false,false,true,.016f);
    static void Wait(Expedition g){for(int n=0;n<135;n++)g.Step(0,0,false,false,false,.05f);}
    static void FreshnessChecks()
    {
        var g=Start();At(g,0,0);
        float now=g.MealNow;
        var p=new Pack();p.AddFish(now+120);p.AddFish(now-1);
        Need(p.FishDeadline(0)==now-1&&p.FreshFish(0,now)==1,"mixed slot sorted by age");
        var copy=p.Copy();copy.Move(0,11,true);
        Need(copy.FishDeadline(11)==now-1&&copy.FishDeadline(0)==now+120&&p.Count(Item.Fish)==2,"copy split exact");
        copy.Add(Item.Food);copy.Move(11,1,false);
        Need(copy.FishDeadline(1)==now-1&&copy.FishDeadline(0)==now+120,"fish item swap");
        var empty=new Pack();Need(copy.TransferOne(empty,1)&&empty.FishDeadline(0)==now-1,"transfer stale exact");
        var full=new Pack{limit=0};Need(!copy.TransferOne(full,0)&&copy.FishDeadline(0)==now+120,"failed transfer atomic");
        Need(!p.TakeFreshFish(now,2)&&p.Count(Item.Fish)==2,"insufficient fresh selection atomic");
        Need(p.TakeFreshFish(now)&&p.Count(Item.Fish)==1&&p.FishDeadline(0)==now-1,"fresh selection leaves spoiled fish");
        p.mealDeadlines=null;p.RestoreMealDeadlines(now);
        Need(p.FishDeadline(0)==0&&p.FreshFishCount(now)==0,"legacy unknown fish remains stale");
        p.AddFish(now+Expedition.RawFishLifetime+1);p.RestoreMealDeadlines(now);
        Need(p.FreshFishCount(now)==0,"tampered future expiry clamped");
        g.bag.AddFish(now+5);int slot=Array.FindIndex(g.bag.ids,i=>i==(int)Item.Fish);
        g.Drop(slot);var d=g.drops.Find(o=>o.state.item==(int)Item.Fish);
        Need(d!=null&&d.state.mealDeadline==now+5,"ground drop exact deadline");
        g.Advance(6);g.Act(d,"Pick up");Need(g.bag.Count(Item.Fish)==1&&g.bag.FreshFishCount(g.MealNow)==0,"pickup cannot refresh");
        var oven=g.shelter.Find(Fixture.Microwave);At(g,oven.X,oven.Z+.67f);
        g.Act(oven,"Cook fish");
        Need(g.bag.Count(Item.Ration)==0&&g.bag.Count(Item.Fish)==1,"oven refuses expired fish");
        g.bag.AddFish(g.MealNow+120);g.Act(oven,"Cook fish");
        Need(g.bag.Count(Item.Ration)==1&&g.bag.Count(Item.Fish)==1&&g.bag.FreshFishCount(g.MealNow)==0,"oven cooks only fresh fish");
        At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;
        var stove=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(stove);
        slot=Array.FindIndex(g.bag.ids,i=>i==(int)Item.Fish);Need(g.bag.TransferOne(g.locker,slot),"transfer expired to locker");
        g.locker.Add(Item.Wood);g.camp.water=1;
        Need(g.ProcessFish(stove)=="Need fish fresh enough to cook"&&g.camp.water==1&&g.locker.Count(Item.Wood)==1&&g.locker.Count(Item.Fish)==1,"camp rejects expired fish without charges");
        g.locker.AddFish(g.MealNow+11);Need(g.ProcessFish(stove)=="Need fish fresh enough to cook","expires during preparation");
        g.locker.AddFish(g.MealNow+120);Need(g.ProcessFish(stove)=="Batch started","camp fresh selection");
        g.Advance(20);Need(g.locker.Count(Item.Ration)==2&&g.locker.Count(Item.Fish)==2&&g.locker.FreshFishCount(g.MealNow)==0,"cooked only eligible fish");
        Console.WriteLine("Raw fish freshness: individual deadlines, split/swap, transfer failures, legacy, spoilage, ground and mixed cooking verified");
    }
    static void RefrigerationChecks()
    {
        var g=Start();var fridge=g.shelter.Find(Fixture.Fridge);
        At(g,fridge.X,fridge.Z+.67f);float now=g.MealNow;
        int loot=fridge.state.stock;
        Need(g.HomeFridge(fridge)&&g.ColdStorageCooling,"actual starter fridge powered and closed");
        g.bag.AddFish(now+60);g.bag.AddFish(now-1);g.bag.AddMeal(now+120);
        int fish=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish),meal=g.bag.OldestMealSlot();
        g.Act(fridge,"Store chilled food",fish);Need(g.coldStorage.Load==0,"closed door prevents transfer");
        g.Act(fridge,"Open");Need(!g.ColdStorageCooling,"open door stops cooling");
        g.Act(fridge,"Store chilled food",fish);g.Act(fridge,"Store chilled food",fish);g.Act(fridge,"Store chilled food",meal);
        Need(g.coldStorage.Load==3&&g.bag.Count(Item.Fish)==0&&g.bag.Count(Item.Ration)==0&&fridge.state.stock==loot&&!fridge.state.searched,"cold storage separate from searchable loot");
        int coldFish=Array.FindIndex(g.coldStorage.ids,id=>id==(int)Item.Fish),coldMeal=g.coldStorage.OldestMealSlot();
        g.Advance(10);Need(g.coldStorage.FishDeadline(coldFish)==now-1&&g.coldStorage.MealDeadline(coldMeal)==now+120,"open fridge ages normally");
        g.Act(fridge,"Close");g.Advance(40);
        Need(g.coldStorage.FreshFishCount(g.MealNow)==1&&g.coldStorage.FishDeadline(coldFish)==now-1&&g.coldStorage.MealDeadline(coldMeal)==now+140,"closed powered fridge halves aging without reviving stale food");
        var panel=g.shelter.Find(Fixture.Panel);At(g,panel.X+.67f,panel.Z);g.Act(panel,"Switch off");
        Need(!g.ColdStorageCooling,"real breaker switches cooling off");
        g.Advance(31);Need(g.coldStorage.FreshFishCount(g.MealNow)==0&&g.coldStorage.MealDeadline(coldMeal)==now+140,"power loss resumes normal spoilage");
        g.Act(panel,"Switch on");Need(g.ColdStorageCooling,"real mains restores cooling");
        g.Advance(120);Need(g.coldStorage.FreshFishCount(g.MealNow)==0&&g.coldStorage.MealDeadline(coldMeal)==now+199&&!g.coldStorage.MealFresh(coldMeal,g.MealNow),"long cooling cannot create unlimited freshness");
        g.Advance(5);Need(g.coldStorage.MealDeadline(coldMeal)==now+199,"expired food not revived by sustained cold");
        At(g,fridge.X,fridge.Z+.67f);g.Act(fridge,"Open");g.Act(fridge,"Take chilled food",coldFish);
        fish=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish);
        Need(g.bag.FishDeadline(fish)==now-1&&g.coldStorage.Count(Item.Fish)==1,"retrieval preserves age and exact count");
        g.bag.AddFish(g.MealNow+100,6);for(int i=0;i<12;i++)while(g.bag.ids[i]==(int)Item.Fish&&g.bag.counts[i]>0&&g.coldStorage.Load<Expedition.ColdStorageCapacity)g.Act(fridge,"Store chilled food",i);
        fish=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish&&g.bag.Count(Item.Fish)>0);
        int remaining=g.bag.Count(Item.Fish);g.Act(fridge,"Store chilled food",fish);
        Need(g.coldStorage.Load==Expedition.ColdStorageCapacity&&g.bag.Count(Item.Fish)==remaining,"hard capacity no duplicate or lost food");
        g.bag.limit=g.bag.Load;int original=g.coldStorage.Load;g.Act(fridge,"Take chilled food",coldMeal);Need(g.coldStorage.Load==original,"full backpack fails atomically");
        Need(g.parcels.Exists(h=>h!=g.shelter&&h.Find(Fixture.Fridge)!=null&&!g.HomeFridge(h.Find(Fixture.Fridge))),"other refrigerators remain ordinary loot fixtures");
        var legacy=Start();legacy.coldStorage=null;Need(legacy.RestoreCounty()&&legacy.coldStorage.Load==0&&legacy.coldStorage.limit==Expedition.ColdStorageCapacity,"legacy save creates empty compartment");
        Console.WriteLine("Home refrigeration: actual fridge, independent loot, hard capacity, physical breaker/door, finite aging and atomic transfers passed");
    }
    public static void Run()
    {
        var g=Start();g.bag.Add(Item.Wood);g.Craft(3);
        Need(!g.fishingRig&&g.bag.Count(Item.Wood)==1,"incomplete crafting doesn't charge");
        g.bag.Add(Item.Cloth);g.bag.Add(Item.Parts);g.Craft(3);
        Need(g.fishingRig&&g.bag.Count(Item.Wood)==0&&g.bag.Count(Item.Cloth)==0&&g.bag.Count(Item.Parts)==0,"rig consumes actual materials once");
        At(g,ForestGoods.FishX,ForestGoods.FishZ);
        Need(Reedwater.Pier(g.X,g.Z)&&g.ForestPrompt.Contains("Cast"),"boardwalk fishing station");
        Begin(g);Need(g.ForestFishingWork&&g.bag.Count(Item.Fish)==0,"real time cast");
        g.Step(1,0,false,false,false,.05f);Need(!g.ForestBusy&&g.FishRemaining==2,"movement cancels");
        At(g,ForestGoods.FishX,ForestGoods.FishZ);g.bag.limit=g.bag.Load;Begin(g);Wait(g);
        Need(g.FishRemaining==2&&g.bag.Count(Item.Fish)==0,"full pack releases fish without consuming daily stock");
        g.bag.limit=24;Begin(g);Wait(g);
        Need(g.bag.Count(Item.Fish)==1&&g.FishRemaining==1,"first real catch");
        Begin(g);Wait(g);Begin(g);Wait(g);
        Need(g.bag.Count(Item.Fish)==2&&g.FishRemaining==0,"daily catch cap");
        Need(g.bag.FreshFishCount(g.MealNow)==2,"actual catch has finite lifetime");
        g.hunger=60;g.Consume(Item.Fish);Need(g.hunger==60&&g.bag.Count(Item.Fish)==2,"raw fish not edible directly");
        var shelter=g.shelter;var oven=shelter.Find(Fixture.Microwave);
        At(g,oven.X,oven.Z+.67f);g.Act(oven,"Cook fish");
        Need(g.bag.Count(Item.Fish)==1&&g.bag.Count(Item.Ration)==1,"powered microwave cooks actual raw catch");
        At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;
        var stove=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(stove);
        int rawSlot=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Fish);Need(g.bag.TransferOne(g.locker,rawSlot),"actual remaining catch stored without refreshing");g.locker.Add(Item.Wood);g.camp.water=1;
        Need(g.ProcessFish(stove)=="Batch started"&&g.locker.Count(Item.Fish)==0&&g.camp.water==0&&g.locker.Count(Item.Wood)==0,"camp cooking uses raw fish and real inputs");
        g.Advance(20);Need(g.locker.Count(Item.Ration)==2,"camp hearth produces meals");
        g.day++;Need(g.FishRemaining==2,"renewal on new game day");
        g=Start();At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;
        stove=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(stove);
        var cook=g.camp.people[4];cook.seen=cook.joined=true;cook.level=0;cook.x=5;cook.z=0;cook.job=Duty.Cook;
        g.locker.AddFish(g.MealNow+Expedition.RawFishLifetime);g.locker.Add(Item.Wood);g.camp.water=1;
        g.Advance(25);Need(g.locker.Count(Item.Fish)==0&&g.locker.Count(Item.Ration)==2,"resident cooks actually prepare fish from stores");
        FreshnessChecks();RefrigerationChecks();
        Console.WriteLine("Pond fishing: actual rig, timed catch, cancellation, full pack, daily stock, raw item and oven/hearth cooking passed");
    }
}
