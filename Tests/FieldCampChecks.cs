using System;
using Greywood;
public static class FieldCampChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Field camp: "+why);}
    static Expedition New()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);return g;
    }
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static void Step(Expedition g,int n){for(int i=0;i<n;i++)g.Step(0,0,false,false,false,.05f);}
    public static void Run()
    {
        var g=New();At(g,Foxglove.RingX,Foxglove.RingZ+1.2f);
        Need(g.CanUseFieldFire&&g.FieldFirePrompt.Contains("Use"),"reachable ring");
        Need(g.TendFieldFire("Add fuel")=="Need one plank","no free fuel");
        g.bag.Add(Item.Wood,2);Need(g.TendFieldFire("Add fuel")=="Campfire lit"&&g.fieldFireFuel==120&&g.bag.Count(Item.Wood)==1,"actual plank");
        g.bag.AddFish(g.MealNow-1);g.bag.AddFish(g.MealNow+9);
        Need(g.TendFieldFire("Cook fish")=="Need fish fresh enough to cook"&&g.fieldFireFuel==120&&g.bag.Count(Item.Fish)==2,"spoiled and soon spoiled fish cannot freshen on fire");
        g.bag.Take(Item.Fish,2);
        g.bag.AddFish(g.MealNow+Expedition.RawFishLifetime);Need(g.TendFieldFire("Cook fish")=="Cooked fish meal"&&g.bag.Count(Item.Ration)==1&&g.bag.Count(Item.Fish)==0,"raw fish cooks outdoors");
        Need(g.fieldFireFuel<120&&g.fieldFireFuel>90,"elapsed fire fuel");
        g.bag.AddVenison(g.MealNow-1);g.bag.AddVenison(g.MealNow+14);
        float fire=g.fieldFireFuel;
        Need(g.TendFieldFire("Cook game")=="Need venison fresh enough to cook"&&g.fieldFireFuel==fire&&g.bag.Count(Item.Venison)==2,"fire rejects spoiled venison before fuel or time use");
        g.bag.Take(Item.Venison,2);
        g.wetness=70;g.chill=75;Need(g.TendFieldFire("Warm up")=="Warmed by campfire"&&g.wetness<45&&g.chill<50,"warm and dry");
        g.minutes=1100;Need(g.Raining,"rain test day and clock");
        var left=g.fieldFireFuel;g.Advance(5);Need(g.fieldFireFuel<left-13,"rain accelerates burn");
        var e=new Infected(987,g.X+3,g.Z);g.enemies.Add(e);
        Need(!g.CanUseFieldFire&&g.TendFieldFire("Add fuel")=="Campfire unsafe • clear infected","unsafe ring");
        g.enemies.Clear();Need(g.TendFieldFire("Extinguish")=="Campfire out"&&!g.FieldFireLit,"extinguish");
        At(g,Foxglove.TentX,Foxglove.TentZ);g.fatigue=65;g.hunger=25;g.thirst=25;
        Need(g.ForestPrompt.Contains("Rest in tent") && g.RainCover,"actual tent shelter");
        g.Step(0,0,false,false,true,.05f);Need(g.ForestRestWork,"timed resting");
        g.Step(1,0,false,false,false,.05f);Need(!g.ForestBusy&&g.fatigue>64,"abort on movement");
        At(g,Foxglove.TentX,Foxglove.TentZ);g.Step(0,0,false,false,true,.05f);
        g.enemies.Add(new Infected(989,g.X+6,g.Z){stagger=40});Step(g,1);
        Need(!g.ForestBusy&&g.fatigue>64,"even nonattacking nearby infected interrupt");
        g.enemies.Clear();g.wetness=g.chill=0;var old=g.fatigue;float time=g.day*1440+g.minutes;
        g.Step(0,0,false,false,true,.05f);Step(g,175);
        Need(!g.ForestBusy&&g.fatigue<old-20&&g.day*1440+g.minutes>time+70&&g.Energy>.95,"actual rest and elapsed time");
        var q=New();q.minutes=1230;At(q,Foxglove.RingX,Foxglove.RingZ+1.2f);q.bag.Add(Item.Wood);
        Need(q.TendFieldFire("Add fuel")=="Campfire lit","night light");
        var walker=new Infected(987,Foxglove.RingX,Foxglove.RingZ-4);
        q.enemies.Add(walker);q.Think(.05f,true);
        Need(walker.intent==Intent.Investigate&&Math.Abs(walker.tx-Foxglove.RingX)<.1f,"fire's night noise draws infected");
        g.thirst=97;Need(g.ForestPrompt.Contains("Eat and drink"),"no unsafe long rest when thirsty");
        Console.WriteLine("Field camp: fuel, cooking, warmth, rain, threats, actual tent rest, cancellation and survival costs passed");
    }
}

