using Greywood;
using System;
public static class WorldChecks
{
    static void Check(bool value,string label){if(!value)throw new Exception(label);}
    public static void Run()
    {
        foreach(bool single in new[]{true,false})
        foreach(int hz in new[]{10,30,60,120})
        {
            var g=new Expedition{minutes=0,scares=false};g.enemies.Clear();
            for(int i=0;i<600*hz;i++)g.TickClock(single?1f/hz:1d/hz);
            Check(g.day==2 && g.minutes<.001f,"Clock "+hz+" "+g.day+" "+g.minutes);
        }
        var r=new Expedition{scares=false,minutes=500};r.enemies.Clear();
        for(int i=0;i<100;i++)r.Step(0,0,i%2==0,false,false,.1f);
        Check(Math.Abs(r.minutes-524)<.001,"Capped movement clock");
        var lin=r.camp.people[0];r.X=r.Z=0;r.Claim();r.Claim();
        foreach(var p in r.camp.people)
        {
            r.level=p.level;r.X=p.x;r.Z=p.z;r.Refresh(true);r.Travel(0);
            Check(r.inside!=null && !r.obstacles.Exists(o=>o.Overlaps(p.x,p.z)),"Sheltered spawn "+p.Name);
        }
        r.level=lin.level;r.X=lin.x;r.Z=lin.z-.8f;r.Refresh(true);r.Travel(0);
        Check(r.TalkNear()==lin,"Discover bedroom");
        r.Recruit(lin,"Talk");r.Recruit(lin,"Help");r.Recruit(lin,"Follow");
        Check(lin.escort && lin.homeId==0,"Destination");
        var cottage=r.ByKey(130);
        foreach(var o in cottage.items)if(o.kind==Fixture.InnerDoor || o.kind==Fixture.Door)o.state.open=true;
        r.Refresh(true);
        void Escort(float x,float z)
        {
            r.X=x;r.Z=z;r.Refresh(true);
            for(int j=0;j<135;j++)r.Step(0,0,false,false,false,1f/30);
            Check(lin.joined || lin.Gap(x,z)<3.4f,$"Escort blocked at {lin.x} {lin.z} trying {x} {z}");
        }
        Escort(26.5f,41);Escort(29,38);Escort(29,35);
        Escort(23,31);Escort(17,28);Escort(11,25);Escort(8,19);Escort(8,13);Escort(9,8);Escort(8,3);r.Open=true;Escort(5,0);
        Check(lin.joined && !lin.escort,"Rally");
        Escort(1,0);Check(lin.x<4,"Enter shelter");
        r.enemies.Clear();r.X=8;r.Z=-6;r.Refresh(true);
        var sleeper=new Infected(93,8,-10){injury=Affliction.Ambush};
        r.enemies.Add(sleeper);r.Think(.05f,false);Check(sleeper.Hidden,"Ambush distance");
        r.Z=-8;r.Think(.05f,false);Check(!sleeper.Hidden && sleeper.cooldown>0,"Fair wake");
        var pinned=new Infected(94,8,-11){crawler=true,injury=Affliction.Pinned};
        r.enemies.Add(pinned);r.Think(.05f,false);Check(pinned.z==-11,"Pinned remains trapped");
        r.enemies.Clear();
        void Use(Fitting o,string action)
        {
            r.X=o.X;r.Z=o.Z;r.Refresh(true);r.Act(o,action);
        }
        var er=r.ByKey(Parcel.Mercy);var upper=er.above;
        Use(er.Find(Fixture.Note),"Inspect");Check(r.staffPass,"Pass");
        Use(er.Find(Fixture.Stairs),"Climb");Check(r.level==upper.id,"Hospital stairs");r.climb=0;
        var pharmacy=upper.Find(Fixture.Medicine);
        Use(pharmacy,"Release");Check(pharmacy.state.locked,"Unpowered door");
        Use(upper.Find(Fixture.Panel),"Switch on");Use(pharmacy,"Release");Check(r.pharmacyOpened,"Pharmacy");
        Use(upper.Find(Fixture.Stairs),"Descend");Check(r.level==0,"Descent");r.climb=0;
        var market=r.ByKey(Parcel.Market);
        Use(market.Find(Fixture.Panel),"Switch on");Use(market.Find(Fixture.InnerDoor),"Release");
        Check(r.coldOpened,"Cold store");
        var blaze=r.fires[0];r.X=blaze.x;r.Z=blaze.z;float initial=r.health;
        r.Advance(1);Check(r.health<initial && r.smokeDose>0,"Smoke and heat");
        r.camp.jug=2;r.Douse();r.Douse();Check(blaze.charred && r.camp.jug==0,"Suppression");
        r.Advance(46);Check(r.fires[2].Active && r.ByKey(81).Find(Fixture.Box).state.broken,"Limited spread");
        var street=new Expedition{X=8,Z=-6,minutes=710,scares=false};
        street.enemies.Clear();street.Refresh(true);
        var fire=street.fires[0];var friend=street.camp.people[0];
        friend.escort=true;friend.x=8;friend.z=-9;
        float gap=friend.Gap(fire.x,fire.z);
        street.Step(0,0,false,false,false,.05f);
        Check(friend.activity=="Escaping heat" && friend.Gap(fire.x,fire.z)>gap,"Move away from burning wreck");
        street.enemies.Clear();
        for(int i=0;i<24;i++)street.enemies.Add(new Infected(1400+i,7+i%4,-12-i/4){crawler=i%3==0});
        var timer=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<180;i++)street.Step(0,0,false,false,false,1f/60);
        timer.Stop();
        Check(street.health>0 && fire.Active && street.minutes>717,"Active street simulation");
        Console.WriteLine($"24 infected and burning wreck, 180 simulation steps in {timer.Elapsed.TotalMilliseconds:F2} ms");
        var sound=new Expedition{X=29,Z=38,scares=true,silence=0};
        sound.enemies.Clear();sound.Refresh(true);sound.Travel(0);sound.Suspense(.05f);
        Check((sound.events&32)!=0 && sound.silence>0,"Cottage rescue cue");
        Console.WriteLine("World checks passed");
    }
}
