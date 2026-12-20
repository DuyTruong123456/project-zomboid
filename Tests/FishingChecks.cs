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
        g.day++;Need(g.FishRemaining==2,"renewal on new game day");
        g.hunger=60;g.Consume(Item.Fish);Need(g.hunger==60&&g.bag.Count(Item.Fish)==2,"raw fish not edible directly");
        var shelter=g.shelter;var oven=shelter.Find(Fixture.Microwave);
        At(g,oven.X,oven.Z+.67f);g.Act(oven,"Cook fish");
        Need(g.bag.Count(Item.Fish)==1&&g.bag.Count(Item.Ration)==1,"powered microwave cooks actual raw catch");
        At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;
        var stove=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(stove);
        g.bag.Take(Item.Fish);g.locker.Add(Item.Fish);g.locker.Add(Item.Wood);g.camp.water=1;
        Need(g.ProcessFish(stove)=="Batch started"&&g.locker.Count(Item.Fish)==0&&g.camp.water==0&&g.locker.Count(Item.Wood)==0,"camp cooking uses raw fish and real inputs");
        g.Advance(20);Need(g.locker.Count(Item.Ration)==2,"camp hearth produces meals");
        g=Start();At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;
        stove=new Installation{kind=Facility.Hearth,bay=0};g.camp.sites.Add(stove);
        var cook=g.camp.people[4];cook.seen=cook.joined=true;cook.level=0;cook.x=5;cook.z=0;cook.job=Duty.Cook;
        g.locker.Add(Item.Fish);g.locker.Add(Item.Wood);g.camp.water=1;
        g.Advance(25);Need(g.locker.Count(Item.Fish)==0&&g.locker.Count(Item.Ration)==2,"resident cooks actually prepare fish from stores");
        Console.WriteLine("Pond fishing: actual rig, timed catch, cancellation, full pack, daily stock, raw item and oven/hearth cooking passed");
    }
}
