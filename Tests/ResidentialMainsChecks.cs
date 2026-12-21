using System;
using Greywood;
public static class ResidentialMainsChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Residential mains: "+why);}
    public static Expedition Fresh(int day,float minute)
    {
        var g=new Expedition{scares=false,silence=999,day=day,minutes=minute};
        g.enemies.Clear();g.camp.nextRaid=999;g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;
        return g;
    }
    static void At(Expedition g,Fitting o){g.level=o.house.Level;g.X=g.CameraX=o.X+.55f;g.Z=g.CameraZ=o.Z;g.Plant();g.Refresh(true);}
    public static void Schedule()
    {
        var g=Fresh(14,1200);var panel=g.shelter.Find(Fixture.Panel);
        Need(g.shelter.Power&&g.ShelterNextMainsDay==15&&g.ShelterNextMainsTime=="18:00","first fortnight intact");
        g.day=15;g.minutes=1080;Need(!g.shelter.Power&&panel.state.on&&g.ShelterNextMainsTime=="20:00","outage independent of switch");
        foreach(var house in g.parcels)Need(house.MainsAvailable,"all other circuits exempt");
        g.minutes=1200;Need(g.shelter.Power&&g.ShelterNextMainsDay==16,"actual recovery");
        At(g,panel);g.Act(panel,"Switch off");g.day=22;g.minutes=1200;Need(!g.shelter.Power&&!panel.state.on&&g.ShelterNextMainsTime=="22:00","increasing outage");
        g.minutes=1320;Need(!g.shelter.Power&&!panel.state.on,"supply return does not flip breaker");
        g.Act(panel,"Switch on");Need(g.shelter.Power,"actual switch restored");
        g.day=29;g.minutes=1439;Need(!g.shelter.Power&&g.ShelterNextMainsDay==30&&g.ShelterNextMainsTime=="00:00","later midnight recovery");
        g.Advance(1);Need(g.day==30&&g.shelter.Power,"exact midnight boundary");
    }
    public static void Cooling()
    {
        var a=Fresh(15,1070);var b=Fresh(15,1070);
        foreach(var g in new[]{a,b}){Need(g.coldStorage.AddFish(g.MealNow+200),"fresh storage");Need(g.coldStorage.AddMeal(g.MealNow+15),"soon stale storage");}
        float start=a.MealNow;a.Advance(140);for(int i=0;i<140;i++)b.Advance(1);
        Need(a.shelter.Power&&b.shelter.Power,"outage crossed");
        Need(Math.Abs(a.coldStorage.FishDeadline(0)-(start+210))<.01f&&Math.Abs(a.coldStorage.FishDeadline(0)-b.coldStorage.FishDeadline(0))<.01f,"20 powered minutes halves only that aging, sliced equivalence");
        Need(Math.Abs(a.coldStorage.MealDeadline(1)-(start+20))<.01f&&a.coldStorage.MealDeadline(1)==b.coldStorage.MealDeadline(1),"stale not revived when supply returns");
        var off=Fresh(15,1070);off.shelter.Find(Fixture.Panel).state.on=false;off.coldStorage.AddFish(off.MealNow+200);off.Advance(140);
        Need(off.coldStorage.FishDeadline(0)==start+200&&!off.ColdStorageCooling,"manual breaker never chills");
        var open=Fresh(15,1070);open.shelter.Find(Fixture.Fridge).state.open=true;open.coldStorage.AddMeal(open.MealNow+200);open.Advance(140);
        Need(open.coldStorage.MealDeadline(0)==start+200&&!open.ColdStorageCooling,"open fridge never chills");
    }
    public static void Cooking()
    {
        var g=Fresh(15,1075);var microwave=g.shelter.Find(Fixture.Microwave);At(g,microwave);
        g.bag.AddFish(g.MealNow+300);g.bag.AddVenison(g.MealNow+300);
        float before=g.MealNow;int beans=g.bag.Count(Item.Food);
        foreach(var action in new[]{"Cook","Cook fish","Cook game"}){g.Act(microwave,action);Need(g.MealNow==before&&g.bag.Count(Item.Food)==beans&&g.bag.Count(Item.Fish)==1&&g.bag.Count(Item.Venison)==1&&g.bag.Count(Item.Ration)==0,"no interrupted cooking consumes finite ingredients");}
        g.minutes=1070;g.Act(microwave,"Cook");Need(g.minutes==1080&&g.bag.Count(Item.Ration)==1&&!g.shelter.Power,"cook ends exactly on outage");
        g.Act(microwave,"Cook fish");Need(g.bag.Count(Item.Fish)==1,"no fish cooking without mains");
        g.minutes=1200;g.Act(microwave,"Cook fish");Need(g.bag.Count(Item.Fish)==0&&g.bag.Count(Item.Ration)==2,"recovered microwave uses same actual switch");
    }
    public static void Run(){Schedule();Cooling();Cooking();Console.WriteLine("Residential mains: first fortnight, actual rolling outage and independent breaker, exact refrigeration slice equivalence, atomic cooking and recovery passed");}
}
