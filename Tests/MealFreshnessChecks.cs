using System;
using Greywood;
public static class MealFreshnessChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Meal freshness: "+why);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.Refresh(true);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static void Upset()
    {
        var a=Start();var b=Start();var baseline=Start();
        foreach(var g in new[]{a,b,baseline})
        {g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.thirst=g.fatigue=20;g.health=100;g.hunger=90;}
        foreach(var g in new[]{a,b})
        {
            g.bag.AddMeal(g.MealNow-600);int slot=g.bag.OldestMealSlot();
            Need(g.MealUpsetRisk(g.bag,slot),"known long-stale serving risk visible before consuming");
            g.Consume(Item.Ration);
            Need(g.mealUpset==32&&g.hunger==71&&g.bag.Count(Item.Ration)==0,"actual consumed finite stale meal, existing hunger relief and bounded upset");
            g.bag.AddMeal(g.MealNow+240);g.Consume(Item.Ration);
            Need(g.mealUpset==32&&g.hunger==3,"fresh serving has no upset, still costs real food");
        }
        a.Advance(60);for(int i=0;i<60;i++)b.Advance(1);baseline.Advance(60);
        Need(Math.Abs(a.mealUpset-b.mealUpset)<.001f&&Math.Abs(a.thirst-b.thirst)<.001f&&Math.Abs(a.fatigue-b.fatigue)<.001f,"actual time skip and minute slices agree");
        Need(a.mealUpset==23&&a.thirst>baseline.thirst&&a.fatigue>baseline.fatigue&&a.health==baseline.health,"temporary extra needs; no direct injury");
        a.Advance(200);Need(a.mealUpset<.001f,"elapsed recovery");
        var legacy=Start();legacy.bag.Add(Item.Ration);legacy.Consume(Item.Ration);Need(legacy.mealUpset==0,"unknown old expiry does not invent risk");
        legacy.bag.AddMeal(legacy.MealNow-1);legacy.Consume(Item.Ration);Need(legacy.mealUpset==0,"just expired meal only retains original nutrition penalty");
        for(int i=0;i<8;i++){legacy.bag.AddMeal(legacy.MealNow-800);legacy.Consume(Item.Ration);}
        Need(legacy.mealUpset==Expedition.MealUpsetCap,"repeated stale serving capped");
        Console.WriteLine("Known stale meals: actual finite serving, older-age warning, bounded need effects, no direct damage, deterministic clock, fresh and legacy exemptions");
    }
    public static void Run()
    {
        var g=Start();g.bag.AddMeal(g.MealNow+5);g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime);
        var oven=g.shelter.Find(Fixture.Microwave);At(g,oven.X,oven.Z+.67f);
        g.Act(oven,"Cook fish");
        int slot=g.bag.OldestMealSlot();Need(g.bag.Count(Item.Ration)==2&&g.bag.Count(Item.Fish)==0&&g.bag.FreshMeals(slot,g.MealNow)==1,"older meal expired while real new fish cooked");
        Need(g.MealStatus(g.bag,slot)=="Mixed freshness","mixed label");
        var original=g.bag.MealDeadline(slot);g.bag.Move(slot,11,true);
        Need(g.bag.FreshMeals(11,g.MealNow)==0&&g.bag.MealDeadline(11)==original&&g.bag.FreshMeals(slot,g.MealNow)==1,"split preserves serving ages");
        int swap=Array.FindIndex(g.bag.ids,i=>i==(int)Item.Food);g.bag.Move(11,swap,false);
        Need(g.bag.MealDeadline(swap)==original&&g.bag.FreshMeals(swap,g.MealNow)==0,"slot swap preserves age");
        Need(g.bag.TransferOne(g.locker,swap)&&g.locker.Count(Item.Ration)==1,"actual locker transfer");
        Need(g.locker.MealDeadline(g.locker.OldestMealSlot())==original,"locker stale age");
        Need(g.bag.TransferOne(g.locker,slot)&&g.locker.Count(Item.Ration)==2&&g.locker.FreshMeals(g.locker.OldestMealSlot(),g.MealNow)==1,"new meal merged independently");
        g.bag.limit=g.bag.Load;Need(!g.locker.TransferOne(g.bag,g.locker.OldestMealSlot())&&g.locker.Count(Item.Ration)==2,"full pack preserves exact source");g.bag.limit=24;
        Need(g.locker.TransferOne(g.bag,g.locker.OldestMealSlot()),"move oldest");
        int staleSlot=g.bag.OldestMealSlot();g.Drop(staleSlot);
        var drop=g.drops.Find(o=>o.state.item==(int)Item.Ration);
        Need(drop!=null&&drop.state.mealDeadline==original,"drop metadata");
        g.Act(drop,"Pick up");
        Need(g.bag.MealDeadline(g.bag.OldestMealSlot())==original&&g.bag.Count(Item.Ration)==1,"pickup cannot refresh");
        g.hunger=95;g.Consume(Item.Ration);Need(g.hunger==76,"stale consumption benefit");
        Need(g.locker.TransferOne(g.bag,g.locker.OldestMealSlot()),"fresh transfer");
        g.hunger=95;g.Consume(Item.Ration);Need(g.hunger==27,"fresh consumption benefit");
        g=Start();g.bag.AddMeal(g.MealNow+5);var car=g.fleet[0];At(g,5.1f,6);
        slot=g.bag.OldestMealSlot();original=g.bag.MealDeadline(slot);
        Need(g.Cargo(car,false,slot)=="Stored Meal"&&car.trunk.MealDeadline(car.trunk.OldestMealSlot())==original,"actual car trunk transfer");
        g.Advance(6);Need(g.Cargo(car,true,car.trunk.OldestMealSlot())=="Took Meal"&&g.bag.MealDeadline(g.bag.OldestMealSlot())==original&&!g.bag.MealFresh(g.bag.OldestMealSlot(),g.MealNow),"car transfer after time remains stale");
        var house=g.parcels.Find(h=>h.Find(Fixture.Freezer)?.loot==Item.Ration&&h.Find(Fixture.Freezer).state.stock>=2);
        Need(house!=null,"real ration freezer");var freezer=house.Find(Fixture.Freezer);
        At(g,freezer.X,freezer.Z+.65f);freezer.state.searched=freezer.state.open=true;
        int initial=freezer.state.stock;g.Act(freezer,"Take");Need(freezer.state.stock==initial-1&&freezer.state.mealDeadline==g.MealNow+480,"first sealed cache serving fixes the lot deadline");
        original=freezer.state.mealDeadline;g.Advance(481);g.Act(freezer,"Take");
        Need(freezer.state.stock==initial-2&&freezer.state.mealDeadline==original&&g.bag.FreshMeals(g.bag.OldestMealSlot(),g.MealNow)==0,"later cache pickup cannot refresh remainder");
        g=Start();At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;
        g.locker.AddMeal(g.MealNow+1);g.locker.AddFish(g.MealNow+Expedition.RawFishLifetime);g.locker.Add(Item.Wood);g.camp.water=1;
        var hearth=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(hearth);
        Need(g.ProcessFish(hearth)=="Batch started","actual batch inputs");g.Advance(20);
        slot=g.locker.OldestMealSlot();Need(g.locker.Count(Item.Ration)==3&&g.locker.FreshMeals(slot,g.MealNow)==2,"batch ages independent of old locker meal");
        var resident=g.camp.people[0];resident.joined=resident.seen=true;resident.homeId=0;resident.level=0;resident.x=5;resident.z=0;resident.hunger=70;
        g.Advance(5);Need(resident.hunger>49&&resident.hunger<52&&g.locker.Count(Item.Ration)==2,"resident stale meal used from actual local locker");
        g.Advance(5);Need(resident.hunger<5&&g.locker.Count(Item.Ration)==1,"resident next fresh serving");
        g.bag.Add(Item.Ration);g.mealExpiry=g.MealNow+720;g.bag.mealDeadlines=null;
        Need(g.RestoreCounty()&&g.bag.MealDeadline(g.bag.OldestMealSlot())==0,"legacy global timer never makes unknown meal fresh");
        Upset();
        Console.WriteLine("Meal freshness: cooking old/new, slot split/swap, locker, full pack, drop, pickup, player/resident nutrition and legacy migration passed");
    }
}
