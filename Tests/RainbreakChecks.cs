using System;
using Greywood;

public static class RainbreakChecks
{
    static void Need(bool valid,string why){if(!valid)throw new Exception("Rainbreak: "+why);}
    public static void Run()
    {
        var g=new Expedition{X=-90,Z=49,day=1,minutes=780,scares=true};
        g.enemies.Clear();g.explored.Add(6);
        g.Refresh(true);g.Travel(0);
        Need(!g.Raining&&!g.RainbreakSeen,"dry trip doesn't trigger the encounter");
        g.minutes=450;g.Travel(0);
        Need(g.Raining&&g.RainbreakSupplies,"rain encounter is armed and cache stocked");
        var inbox=ObjectiveInbox.Build(g);var calls=ObjectiveInbox.Filter(inbox,ObjectiveInboxFilter.Calls);
        Need(calls.Count==1&&calls[0].Kind==ObjectiveInboxKind.Storm&&ObjectiveInbox.FilterCount(inbox,ObjectiveInboxFilter.Story)==1&&ObjectiveInbox.FilterCount(inbox,ObjectiveInboxFilter.Reports)==0,"real storm call shown only in call category and campaign remains separate");
        Need(g.enemies.FindAll(e=>Rainbreak.IsWalker(e.id)).Count==Rainbreak.Count,"three distinct walkers");
        foreach(var e in g.enemies)if(Rainbreak.IsWalker(e.id))
        {
            Need(g.Range(e.x,e.z)>=13.8f,"walker not placed at player");
            Need(e.intent==Intent.Investigate && Expedition.Distance(e.tx,e.tz,Rainbreak.X,Rainbreak.Z)<2,"walkers seek the overhang");
        }
        var cache=g.RainbreakCache;
        // Leave safely, search through the real cache flow, and restore the rain: no second payout.
        g.enemies.Clear();g.X=cache.X-1.2f;g.Z=cache.Z;
        g.Refresh(true);g.Travel(0);
        g.Act(cache,"Open");g.Act(cache,"Search");g.Travel(4);
        Need(cache.state.searched,"search completes at the physical crate");
        g.Act(cache,"Take");g.Act(cache,"Take");
        Need(g.bag.Count(Item.Antiseptic)==2&&!g.RainbreakSupplies,"authored reward collected exactly once");
        g.X=-90;g.Z=49;g.Refresh();g.Travel(0);
        Need(cache.state.stock==0&&g.enemies.FindAll(e=>Rainbreak.IsWalker(e.id)).Count==0,"no stock or enemy respawn");
        Console.WriteLine("Rainbreak: rain-gated walkers seek cover, safe activation range, search and persistent one-time reward passed");
        var dusk=new Expedition{X=-90,Z=-83,day=2,minutes=1030,scares=true};
        dusk.enemies.Clear();dusk.explored.Add(0);dusk.Refresh(true);dusk.Travel(0);
        Need(!dusk.DuskWatchSeen,"dusk porch stays quiet in the afternoon");
        dusk.minutes=1154;dusk.Travel(0);
        Need(dusk.DuskWatchClattering && dusk.DuskWatchSupplies,"dusk lights and arms the chime");
        int rings=0;dusk.Sound=(key,x,z)=>{if(key=="chime")rings++;};
        dusk.Travel(4);
        Need(rings==1 && dusk.enemies.Exists(e=>e.id==DuskWatch.First||e.id==DuskWatch.First+1),"dusk cue and walkers");
        var chime=dusk.DuskWatchChime;
        dusk.enemies.Clear();dusk.X=chime.X-.55f;dusk.Z=chime.Z+.7f;dusk.Refresh(true);dusk.Travel(0);
        dusk.Act(chime,"Muffle chime");
        dusk.Travel(12);
        Need(rings==1 && !dusk.DuskWatchClattering && dusk.DuskWatchSupplies,"muffling stops the noise without removing loot");
        var batteries=dusk.DuskWatchCache;
        dusk.X=batteries.X-1.25f;dusk.Z=batteries.Z;dusk.Refresh(true);dusk.Travel(0);
        dusk.Act(batteries,"Open");dusk.Act(batteries,"Search");dusk.Travel(4);
        for(int i=0;i<3;i++)dusk.Act(batteries,"Take");
        Need(dusk.bag.Count(Item.Cell)==3&&!dusk.DuskWatchSupplies,"single battery reward acquired");
        dusk.X=-90;dusk.Z=-83;dusk.Refresh();dusk.Travel(20);
        Need(!dusk.DuskWatchClattering&&!dusk.DuskWatchSupplies&&!dusk.enemies.Exists(e=>e.id==DuskWatch.First||e.id==DuskWatch.First+1),"quieted chime and empty cache cannot reactivate");
        Console.WriteLine("Last Light: dusk arrival, audible distraction, chime muffling and one-time batteries passed");

    }
}

