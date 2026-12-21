using System;
using System.Linq;
using Greywood;
public static class StaggeredFeederChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Staggered feeder: "+why);}
    static Expedition Fresh(int day,float minute)
    {
        var g=new Expedition{day=day,minutes=minute,scares=false,silence=999};g.enemies.Clear();g.camp.nextRaid=999;
        g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;return g;
    }
    static void At(Expedition g,float x,float z,int level=0)
    {g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
    static void At(Expedition g,Fitting o)=>At(g,o.X+1.1f,o.Z,o.house.Level);
    public static void Schedule()
    {
        var g=Fresh(30,420);var ids=new[]{19,21,23,43,45,47};
        var homes=g.parcels.Where(h=>ids.Contains(h.id)).ToArray();Need(homes.Length==6&&homes.All(h=>h.plan<=Plan.Flat&&h.Find(Fixture.Oven)!=null&&h.Find(Fixture.Lamp)!=null&&h.Find(Fixture.Panel)!=null),"six actual ordinary houses");
        var a=g.ByKey(19);var w=g.ByKey(43);var pa=a.Find(Fixture.Panel);var pw=w.Find(Fixture.Panel);
        Need(homes.All(h=>h.Power&&h.MainsAvailable)&&g.LocalMainsNextDay(pa)==31&&g.LocalMainsNextTime(pa)=="07:00"&&g.LocalMainsNextTime(pw)=="13:00","complete first month and forecast");
        g.day=31;g.minutes=420;
        Need(!a.Power&&w.Power&&pa.state.on&&g.LocalMainsNextTime(pa)=="09:00","Ash outage Willow live");
        g.minutes=540;Need(a.Power&&w.Power,"Ash restored");
        g.minutes=780;Need(a.Power&&!w.Power&&pw.state.on&&g.LocalMainsNextTime(pw)=="15:00","Willow stagger");
        g.minutes=900;Need(a.Power&&w.Power,"Willow restored");
        g.day=45;g.minutes=540;Need(!a.Power&&w.Power&&g.LocalMainsNextTime(pa)=="11:00","Ash longer later");
        g.minutes=780;Need(a.Power&&!w.Power&&g.LocalMainsNextTime(pw)=="17:00","Willow longer later");
        Need(g.parcels.Where(h=>!ids.Contains(h.id)).All(h=>h.MainsAvailable),"all other parcels exempt including all story buildings");
        At(g,pw);g.Act(pw,"Switch off");g.minutes=1020;Need(!w.Power&&!pw.state.on&&w.MainsAvailable,"manual switch remains off after recovery");
        g.Act(pw,"Switch on");Need(w.Power,"real switch resumes");
        Need(ResidentialMains.Continuous(ResidentialMains.AshTerracesFeeder,31*1440+410,10)&&!ResidentialMains.Continuous(ResidentialMains.AshTerracesFeeder,31*1440+410.0001,10),"exact half-open forecast boundary");
        var sliced=Fresh(31,415);var skipped=Fresh(31,415);skipped.Advance(140);for(int i=0;i<140;i++)sliced.Advance(1);
        Need(sliced.day==skipped.day&&sliced.minutes==skipped.minutes&&sliced.ByKey(19).Power==skipped.ByKey(19).Power,"time skip/slice phase equivalent");
    }
    public static void Cooking()
    {
        var g=Fresh(31,400);At(g,0,-6);g.DrawWater();
        var oven=g.ByKey(19).Find(Fixture.Oven);At(g,oven);
        g.minutes=415;g.bag.AddFish(g.MealNow+300);g.bag.AddVenison(g.MealNow+300);
        int beans=g.bag.Count(Item.Food),water=g.bag.Count(Item.Water);float now=g.MealNow;
        foreach(var action in new[]{"Cook","Cook fish","Cook game"}){g.Act(oven,action);Need(g.MealNow==now&&g.bag.Count(Item.Food)==beans&&g.bag.Count(Item.Fish)==1&&g.bag.Count(Item.Venison)==1&&g.bag.Count(Item.Ration)==0,"actual interrupted cooking refuses finite inputs");}
        Need(g.PreviewCraft(CraftRecipeId.TravelWater).Reason=="Oven needs continuous power"&&g.ExecuteCraft(CraftRecipeId.TravelWater)=="Oven needs continuous power"&&g.camp.jug==4&&g.bag.Count(Item.Water)==water,"real ledger prevents interrupted water cooking");
        g.minutes=410;Need(g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"exact finish-on-failure boundary accepted");
        g.Act(oven,"Cook");Need(g.minutes==420&&g.bag.Count(Item.Ration)==1&&!oven.house.Power,"beans completed exactly at start");
        g.Act(oven,"Cook fish");Need(g.bag.Count(Item.Fish)==1&&g.minutes==420,"no power no input");
        g.minutes=540;Need(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.camp.jug==3&&g.bag.Count(Item.Water)==water+1,"actual recovery enables ledger");
        g.Act(oven,"Cook fish");Need(g.bag.Count(Item.Fish)==0&&g.bag.Count(Item.Ration)==2,"actual recovery meal");
    }
    public static void OutpostAndGenerator()
    {
        var g=Fresh(31,420);At(g,0,0);g.Claim();g.Claim();
        var home=g.ByKey(19);At(g,home.x,home.z);Need(g.Establish().Contains("claimed")&&g.Current.id==19&&!home.Power,"claimed home does not magically restore feeder");
        var garage=g.ByKey(22);var gen=garage.Find(Fixture.Generator);var panel=garage.Find(Fixture.Panel);
        Need(garage.MainsAvailable&&gen!=null,"actual unaffiliated garage and original generator");
        At(g,panel);g.Act(panel,"Switch off");Need(!garage.Power,"real garage breaker off");
        At(g,gen);if(gen.state.broken){g.bag.Add(Item.Parts);g.Act(gen,"Repair");}
        int fuel=gen.state.fuel;g.bag.Add(Item.Fuel);g.Act(gen,"Refuel");g.Act(gen,"Switch on");
        Need(garage.Power&&gen.state.on&&gen.state.fuel==fuel+3&&g.bag.Count(Item.Fuel)==0,"actual finite physical generator alternative");
    }
    public static void Run(){Schedule();Cooking();OutpostAndGenerator();Console.WriteLine("Staggered feeders: six actual ordinary homes, first month unchanged, distinct recovery, exact clock and cooking/ledger guards, claim and finite real generator independence passed");}
}
