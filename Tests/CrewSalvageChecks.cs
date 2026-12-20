using System;
using Greywood;

public static class CrewSalvageChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Crew salvage: "+msg);}
    static Expedition Setup(out Resident p)
    {
        var g=new Expedition{X=6,Z=1,Open=true,scares=false,minutes=700,silence=999};
        for(int i=0;i<9;i++)g.explored.Add(i);
        g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        p=g.camp.people[6];p.x=5.4f;p.z=.3f;p.seen=p.joined=true;p.job=Duty.Scavenger;
        p.salvageRun=2;
        g.Refresh(true);g.Travel(0);return g;
    }
    static void Tick(Expedition g,int frames){for(int n=0;n<frames;n++)g.Step(0,0,false,false,false,.05f);}
    static void Until(Expedition g,Func<bool> condition,int max=260)
    {for(int n=0;n<max && !condition();n++)Tick(g,1);}
    public static void Run()
    {
        var g=Setup(out var p);
        Tick(g,10);
        Need(p.Gap(5.4f,.3f)>.4f && p.salvageLoad==0 && g.locker.Count(Item.Wood)==0,"worker moves without instantly spawning loot");
        Until(g,()=>p.salvageLoad==2);
        Need(p.salvageLoad==2 && !g.CacheAvailable(1) && g.locker.Count(Item.Parts)==0,
            "physical pickup reserves shared cache but doesn't credit locker ("+p.activity+" "+p.x+","+p.z+" cargo "+p.salvageLoad+")");
        Until(g,()=>p.salvageLoad==0);
        Need(p.salvageLoad==0 && g.locker.Count(Item.Parts)==4 && g.locker.Count(Item.Wood)==1,"physical return deposits load");
        Need(g.camp.salvage==2,"one cache only");
        g=Setup(out p);g.Advance(180);
        Need(g.camp.salvage==0 && g.locker.Count(Item.Wood)==0 && p.x==5.4f,"no simulated teleports or free pickup away");
        g=Setup(out p);
        g.X=5;g.Z=-4;g.Refresh(true);g.Travel(0);
        Need(g.Salvage().StartsWith("+1") && p.salvageLoad==0,"manual pickup consumes shared cache");
        Tick(g,10);
        Need(p.salvageRun!=2,"crew doesn't revisit player-looted cache");
        g=Setup(out p);p.x=5;p.z=-4;g.camp.salvage=2;p.salvageRun=0;p.salvageLoad=2;
        g.locker.limit=1;
        Tick(g,100);
        Need(p.salvageLoad==2 && g.locker.Count(Item.Parts)==0,"full locker holds cargo without partial deposit");
        g.locker.limit=90;Until(g,()=>p.salvageLoad==0);
        Need(p.salvageLoad==0 && g.locker.Count(Item.Parts)==4,"load delivered when locker space is available");
        g=Setup(out p);
        g.camp.salvage=8;p.salvageLoad=4;p.salvageRun=0;p.hp=0;p.x=6;p.z=1;
        Need(g.RecoverCrewCargo()=="Salvage recovered" && g.camp.seeds==12 && g.bag.Count(Item.Wood)==1 && g.RecoverCrewCargo()!="Salvage recovered","dead worker's cargo recoverable once");
        for(int i=0;i<Expedition.caches.Length;i++)
        {
            g=Setup(out p);g.camp.salvage=127^(1<<i);p.salvageRun=i+1;
            Until(g,()=>p.salvageLoad==i+1,1250);
            Need(p.salvageLoad==i+1,"reach "+Expedition.caches[i].label+" ("+p.activity+" at "+p.x+","+p.z+")");
            Until(g,()=>p.salvageLoad==0,1250);
            var loot=Expedition.CacheLoot(i);
            Need(p.salvageLoad==0 && g.locker.Count(Item.Wood)==loot.wood && g.locker.Count(Item.Parts)==loot.parts && g.camp.seeds==loot.seeds,"deliver "+Expedition.caches[i].label+" ("+p.activity+" at "+p.x+","+p.z+" cargo "+p.salvageLoad+"; "+g.locker.Count(Item.Wood)+","+g.locker.Count(Item.Parts)+","+g.camp.seeds+")");
        }
        g=Setup(out p);p.x=5;p.z=-3;p.armed=false;
        g.enemies.Add(new Infected(901,5,-7){stagger=20,cooldown=20});
        Tick(g,8);
        Need(p.salvageRun==0 && p.z> -3 && g.CacheAvailable(1),"worker abandons unsafe pickup and heads home without spawning loot");
        Console.WriteLine("Crew salvage: all seven physical routes, shared stock, unsafe abort, away pause, full locker, and corpse recovery passed");
    }
}
