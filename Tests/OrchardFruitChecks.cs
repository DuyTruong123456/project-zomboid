using System;
using Greywood;
public static class OrchardFruitChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Orchard fruit: "+why);}
    static Expedition New()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999};g.enemies.Clear();
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static void Pick(Expedition g){g.Step(0,0,false,false,true,.05f);for(int n=0;n<75;n++)g.Step(0,0,false,false,false,.05f);}
    static void Freshness()
    {
        var g=New();At(g,0,0);float now=g.MealNow;
        g.bag.AddApple(now-1,4);g.bag.AddApple(now+120);
        int stale=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Apple);
        g.hunger=60;g.thirst=50;g.Consume(Item.Apple,stale);
        Need(g.bag.Count(Item.Apple)==5&&g.hunger==60&&g.thirst==50&&g.notice=="Apple spoiled • cannot eat","selecting a stale stack never silently eats another");
        g.Consume(Item.Apple);Need(g.bag.Count(Item.Apple)==4&&g.hunger==42&&g.thirst==43&&g.bag.FreshAppleCount(now)==0,"only genuine fresh fruit grants normal benefits");
        g.bag.Take(Item.Apple,4);g.bag.AddApple(now-1);g.bag.AddApple(now+100);
        int slot=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Apple&&g.bag.Count(Item.Apple)>0);
        Need(g.MealStatus(g.bag,slot)=="Mixed freshness","actual mixed apple stack status");
        var copy=g.bag.Copy();copy.Move(slot,11,true);
        Need(copy.AppleDeadline(11)==now-1&&copy.AppleDeadline(slot)==now+100&&copy.Count(Item.Apple)==2,"copy/split age preserved");
        var locker=new Pack();Need(copy.TransferOne(locker,11)&&locker.AppleDeadline(0)==now-1,"locker transfer exact");
        var car=g.fleet[0];At(g,5.1f,6);
        Need(g.Cargo(car,false,slot)=="Stored Apple"&&car.trunk.AppleDeadline(Array.FindIndex(car.trunk.ids,id=>id==(int)Item.Apple))==now-1,"actual trunk no age reset");
        int trunk=Array.FindIndex(car.trunk.ids,id=>id==(int)Item.Apple);
        Need(g.Cargo(car,true,trunk)=="Took Apple"&&g.bag.AppleDeadline(slot)==now-1,"actual retrieval exact age");
        At(g,0,0);g.Drop(slot);var drop=g.drops.Find(o=>o.state.item==(int)Item.Apple);
        Need(drop!=null&&drop.state.mealDeadline==now-1,"actual ground exact age");
        g.Act(drop,"Pick up");Need(g.bag.FreshAppleCount(g.MealNow)==1&&g.bag.Count(Item.Apple)==2,"pickup never refreshes");
        var table=g.shelter.Find(Fixture.Table);At(g,table.X,table.Z+.67f);g.Act(table,"Place",slot);
        Need(table.state.mealDeadline==now-1&&table.state.item==(int)Item.Apple,"actual table exact age");
        g.Act(table,"Take");Need(g.bag.FreshAppleCount(g.MealNow)==1&&g.bag.Count(Item.Apple)==2,"table pickup never freshens");
        g.bag.Take(Item.Apple);
        var fridge=g.shelter.Find(Fixture.Fridge);At(g,fridge.X,fridge.Z+.67f);g.Act(fridge,"Open");
        g.Act(fridge,"Store chilled food",slot);g.Act(fridge,"Close");g.Advance(40);
        int cold=Array.FindIndex(g.coldStorage.ids,id=>id==(int)Item.Apple);
        Need(g.coldStorage.AppleDeadline(cold)==now+120&&g.coldStorage.Count(Item.Apple)==1,"actual fridge halves apple age decay");
        g.Act(fridge,"Open");g.Act(fridge,"Take chilled food",cold);g.Advance(81);
        Need(g.bag.FreshAppleCount(g.MealNow)==0&&g.bag.Count(Item.Apple)==1,"apple genuinely expires after withdrawal");
        g.bag.mealDeadlines=null;g.bag.RestoreMealDeadlines(g.MealNow);
        Need(g.bag.Count(Item.Apple)==1&&g.bag.FreshAppleCount(g.MealNow)==0,"old unknown inventory conservative, no item loss");
        g=New();At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;g.locker.AddApple(g.MealNow-1);
        var resident=g.camp.people[0];resident.joined=resident.seen=true;resident.level=0;resident.homeId=g.camp.id;resident.x=0;resident.z=0;resident.hunger=62;resident.thirst=38;
        g.Advance(10);Need(g.locker.Count(Item.Apple)==1&&resident.hunger>62,"resident refuses only spoiled apple");
        g.locker.AddApple(g.MealNow+60);g.Advance(10);Need(g.locker.Count(Item.Apple)==1&&resident.hunger<50,"resident eats genuine fresh apple and leaves spoiled");
        Console.WriteLine("Apple freshness: exact mixed selection, actual trunk/table/ground/fridge transfer, real expiry, legacy and resident fallback passed");
    }
    public static void Run()
    {
        var g=New();
        At(g,OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(0));
        Need(g.ForestPrompt.Contains("apples"),"real east approach");
        g.Step(0,0,false,false,true,.05f);Need(g.OrchardGathering,"timed gathering");
        g.Step(1,0,false,false,false,.05f);Need(!g.ForestBusy&&g.AppleAvailable(0),"movement cancels");
        At(g,OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(0));g.bag.limit=g.bag.Load;
        Pick(g);Need(g.AppleAvailable(0)&&g.bag.Count(Item.Apple)==0,"full pack leaves fruit");
        g.bag.limit=24;Pick(g);Need(!g.AppleAvailable(0)&&g.bag.Count(Item.Apple)==2,"two actual fruit");
        int actual=Array.FindIndex(g.bag.ids,id=>id==(int)Item.Apple);float initialDeadline=g.bag.AppleDeadline(actual);
        Need(g.bag.FreshAppleCount(g.MealNow)==2&&initialDeadline>=g.MealNow+Expedition.AppleLifetime-10&&initialDeadline<=g.MealNow+Expedition.AppleLifetime,"real harvest individual deadlines");
        Pick(g);Need(g.bag.Count(Item.Apple)==2,"no same-day exploit");
        At(g,OrchardFruit.TreeX-.89f,OrchardFruit.TreeZ(1));Need(g.ForestPrompt.Contains("apples"),"west approach");
        Pick(g);Need(!g.AppleAvailable(1)&&g.bag.Count(Item.Apple)==4,"second tree");
        At(g,OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(2));Pick(g);
        Need(!g.AppleAvailable(2)&&g.bag.Count(Item.Apple)==6,"third tree");
        g.day++;Need(!g.AppleAvailable(0),"not ripe tomorrow");g.day++;Need(g.AppleAvailable(0),"regrowth on second later day");
        g.hunger=60;g.thirst=50;g.Consume(Item.Apple);
        Need(g.hunger==42&&g.thirst==43&&g.bag.Count(Item.Apple)==5,"distinct food and hydration");
        g=New();At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;g.locker.AddApple(g.MealNow+Expedition.AppleLifetime,2);
        var p=g.camp.people[0];p.joined=p.seen=true;p.level=0;p.homeId=g.camp.id;p.x=0;p.z=0;p.hunger=62;p.thirst=38;
        g.Advance(10);Need(g.locker.Count(Item.Apple)<2&&p.hunger<50&&p.thirst<38,"crew uses real fallback fruit");
        Freshness();
        Console.WriteLine("Orchard fruit: timed picking from both sides, finite regrowth, inventory, food hydration and crew consumption passed");
    }
}

