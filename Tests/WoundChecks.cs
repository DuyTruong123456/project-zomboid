using System;
using Greywood;

public static class WoundChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Wound care: "+msg);}
    static Expedition Hit(bool armor)
    {
        var g=new Expedition{X=0,Z=0,minutes=750,Open=true,scares=false};
        g.enemies.Clear();g.obstacles.Clear();
        if(armor)g.gear[1]=(int)Item.Coat+1;
        var walker=new Infected(991,.7f,0);g.enemies.Add(walker);
        for(int i=0;i<30;i++)g.Think(.02f,false);
        Need(g.bleeding==1 && g.woundLoad>0,"actual bite adds wound condition");
        g.enemies.Clear();return g;
    }
    public static void Run()
    {
        var g=Hit(false);var coat=Hit(true);
        Need(g.health==88 && coat.health>g.health && coat.woundLoad<g.woundLoad,"legacy immediate damage and armor distinction");
        g.Advance(110);
        Need(g.woundLoad>=35 && g.WoundState=="Irritated","untreated wound grows");
        float before=g.woundLoad;g.Consume(Item.Bandage);
        Need(g.bleeding==0 && g.dressing==100 && g.woundLoad<before && g.woundLoad>0,"bandage stops bleeding but does not instantly cure");
        before=g.woundLoad;g.Advance(60);
        Need(g.woundLoad<before-10 && g.dressing>0,"dressed rest recovers safely");
        var wet=new Expedition{X=-90,Z=49,minutes=450,wetness=100,woundLoad=30,bleeding=1};
        var dry=new Expedition{X=-90,Z=49,minutes=450,wetness=0,woundLoad=30,bleeding=1};
        wet.Advance(20);dry.Advance(20);Need(wet.woundLoad>dry.woundLoad+1,"soaked clothing worsens game wound pressure");
        g.woundLoad=85;before=g.fatigue;g.Advance(10);
        Need(g.fatigue>before && g.WoundRecovery<.8f,"severe fever impairs recovery");
        g.bag.Add(Item.Antiseptic);g.Consume(Item.Antiseptic);Need(g.woundLoad<40 && g.dressing>0,"salve lowers condition substantially");
        g.bag.Add(Item.Kit);g.Consume(Item.Kit);Need(g.woundLoad==0 && g.dressing==0 && g.bleeding==0,"medkit clears condition");
        g=new Expedition{X=0,Z=0,minutes=750,Open=true,scares=false,woundLoad=76,bleeding=1,health=60};
        g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        var station=new Installation{kind=Facility.Infirmary,bay=0};g.camp.sites.Add(station);
        g.locker.Add(Item.Bandage);g.camp.water=0;
        Need(g.InfirmaryCare(station).StartsWith("Need")&&g.locker.Count(Item.Bandage)==1,"no partial supply charge");
        g.camp.water=1;
        Need(g.InfirmaryCare(station)=="Infirmary treatment complete" && g.camp.water==0 &&
             g.locker.Count(Item.Bandage)==0 && g.bleeding==0 && g.health>=75 && g.woundLoad<35 &&
             Math.Abs(g.minutes-760)<.02f,"infirmary uses supplies and game time");
        Console.WriteLine("Wound care: actual bites, armor, wetness, dressing, fever, medical items and infirmary passed");
    }
}
