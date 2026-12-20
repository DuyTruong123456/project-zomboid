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
        Pick(g);Need(g.bag.Count(Item.Apple)==2,"no same-day exploit");
        At(g,OrchardFruit.TreeX-.89f,OrchardFruit.TreeZ(1));Need(g.ForestPrompt.Contains("apples"),"west approach");
        Pick(g);Need(!g.AppleAvailable(1)&&g.bag.Count(Item.Apple)==4,"second tree");
        At(g,OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(2));Pick(g);
        Need(!g.AppleAvailable(2)&&g.bag.Count(Item.Apple)==6,"third tree");
        g.day++;Need(!g.AppleAvailable(0),"not ripe tomorrow");g.day++;Need(g.AppleAvailable(0),"regrowth on second later day");
        g.hunger=60;g.thirst=50;g.Consume(Item.Apple);
        Need(g.hunger==42&&g.thirst==43&&g.bag.Count(Item.Apple)==5,"distinct food and hydration");
        g=New();At(g,0,0);g.camp.claimed=true;g.camp.nextRaid=99;g.locker.Add(Item.Apple,2);
        var p=g.camp.people[0];p.joined=p.seen=true;p.level=0;p.homeId=g.camp.id;p.x=0;p.z=0;p.hunger=62;p.thirst=38;
        g.Advance(10);Need(g.locker.Count(Item.Apple)<2&&p.hunger<50&&p.thirst<38,"crew uses real fallback fruit");
        Console.WriteLine("Orchard fruit: timed picking from both sides, finite regrowth, inventory, food hydration and crew consumption passed");
    }
}

