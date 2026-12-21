using System;
using Greywood;
public static class RegentVigilChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Regent vigil: "+why);}
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    public static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.7f);g.Act(o,action);g.Progress();}
    public static Expedition Open()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var cinema=g.ByKey(Parcel.Cinema);var booth=cinema.above;
        var register=cinema.items.Find(o=>o.label==Parcel.CinemaLedger);
        var control=booth.items.Find(o=>o.label==Parcel.CinemaControl);
        var gate=cinema.items.Find(o=>o.label==Parcel.ScreenGate);
        Use(g,register,"Inspect");Use(g,control,"Inspect");Need(!g.cinemaProjection&&!g.RegentVigilActive,"no premature projection or event");
        Use(g,booth.Find(Fixture.Panel),"Switch on");Use(g,control,"Inspect");
        Need(g.cinemaProjection&&cinema.Power&&booth.Power&&!g.RegentVigilActive,"actual powered projection before shutter");
        Use(g,gate,"Release");Need(g.RegentVigilActive&&g.TrackRegentVigil()&&g.Destination(out float x,out float z)&&x==cinema.Find(Fixture.Stairs).X&&z==cinema.Find(Fixture.Stairs).Z,"local actual unlocked trigger and stairs marker");
        Need(ObjectiveInbox.Build(g).Exists(o=>o.Kind==ObjectiveInboxKind.RegentVigil&&o.Selection==16&&o.Tracked),"actual inbox");
        return g;
    }
    public static void ObserveNote(Expedition g)
    {
        var booth=g.ByKey(Parcel.Cinema).above;var door=booth.Find(Fixture.InnerDoor);
        if(!door.state.open)Use(g,door,"Open");
        Use(g,booth.items.Find(o=>o.label=="Final screening"),"Inspect");Need(g.regentVigilChecks==1,"actual upstairs note");
    }
    public static void Rest(Expedition g)
    {
        var cinema=g.ByKey(Parcel.Cinema);var seat=cinema.items.Find(o=>o.label=="Auditorium seat");
        // Actual infected in auditorium blocks vigil even before pursuit.
        var e=new Infected(99992,seat.X+.5f,seat.Z+.5f);g.enemies.Add(e);
        Use(g,seat,"Rest");Need(g.regentVigilChecks==1,"uncleared live infected blocks vigil");e.hp=0;
        float start=g.MealNow;Use(g,seat,"Rest");
        Need(g.regentVigilChecks==3&&g.MealNow-start>=9.99f,"real ten-minute local rest");
    }
    public static void Run()
    {
        var g=Open();ObserveNote(g);
        var cinema=g.ByKey(Parcel.Cinema);var booth=cinema.above;var register=cinema.items.Find(o=>o.label==Parcel.CinemaLedger);
        Need(g.FileRegentVigil(true)!="Vigil filed","no early filing");
        Rest(g);int points=g.MissionSkillPoints,stock=g.bag.Count(Item.Food);
        Use(g,register,"Inspect");Need(g.RegentVigilCanFile(true)&&!g.RegentVigilCanFile(false),"actual powered choice only");
        Need(g.FileRegentVigil(true)=="Vigil filed"&&g.regentVigilStatus==Expedition.RegentVigilLit&&g.tracking==0&&cinema.Power&&booth.Power,"one-time actual lit outcome");
        Need(g.FileRegentVigil(false)=="Vigil already filed"&&g.MissionSkillPoints==points&&g.bag.Count(Item.Food)==stock,"no duplicate reward");
        g=Open();ObserveNote(g);Rest(g);cinema=g.ByKey(Parcel.Cinema);booth=cinema.above;
        Use(g,booth.Find(Fixture.Panel),"Switch off");Use(g,cinema.items.Find(o=>o.label==Parcel.CinemaLedger),"Inspect");
        Need(!g.RegentVigilCanFile(true)&&!g.RegentVigilCanFile(false),"mixed real power refused");
        Use(g,cinema.Find(Fixture.Panel),"Switch off");Use(g,cinema.items.Find(o=>o.label==Parcel.CinemaLedger),"Inspect");
        Need(g.FileRegentVigil(false)=="Vigil filed"&&g.regentVigilStatus==Expedition.RegentVigilDark&&!cinema.Power&&!booth.Power&&g.cinemaProjection,"dark outcome retains original progression");
        g=Open();ObserveNote(g);cinema=g.ByKey(Parcel.Cinema);
        var stage=cinema.items.Find(o=>o.label=="Stage supplies");
        Use(g,stage,"Inspect");Need(!g.RegentStandingVigilReady,"standing cannot bypass surviving seats");
        for(int i=0;i<cinema.items.Count;i++)
        {
            var o=cinema.items[i];if(o.label!="Auditorium seat")continue;
            // Existing dismantle consumes physical furniture; shed only our
            // recovered wood to retain ordinary finite pack capacity.
            while(g.bag.Count(Item.Wood)>0)g.Drop(Array.IndexOf(g.bag.ids,(int)Item.Wood));
            Use(g,o,"Dismantle");Need(o.state.removed,"actual dismantle "+i);
        }
        Use(g,stage,"Inspect");Need(g.RegentStandingVigilReady,"all original seats really removed");
        float begin=g.MealNow;Need(g.StandRegentVigil()=="Vigil recorded"&&g.regentVigilChecks==3&&g.MealNow-begin>=9.99f,"physical stand fallback same finite time");
        Console.WriteLine("Regent vigil: actual powered projection/release, upstairs note, cleared auditorium timed rest and both real breaker choices passed");
    }
}
