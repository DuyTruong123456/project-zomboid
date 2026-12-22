using System;
using System.Linq;
using Greywood;
public static class CalderMillChecks
{
    static void Need(bool b,string message){if(!b)throw new Exception("Calder cold mill: "+message);}
    static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static void Near(Expedition g,Fitting o)
    {
        for(int n=0;n<16;n++)
        {
            float a=n*(float)Math.PI/8;
            At(g,o.X+1.25f*(float)Math.Cos(a),o.Z+1.25f*(float)Math.Sin(a));
            if(o.house.Contains(g.X,g.Z)&&!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z))&&o.house.Sight(g.X,g.Z,o.X,o.Z))return;
        }
        throw new Exception("No interaction point "+o.kind);
    }
    static void Use(Expedition g,Fitting o,string s){Near(g,o);g.Act(o,s);g.Progress();}
    static void Douse(Expedition g)
    {
        var f=g.fires.Find(b=>b.building==81&&b.Active);Need(f!=null,"original active fire");
        At(g,-.5f,11.54f);int water=g.bag.Count(Item.Water);
        Need(g.ReachFire()==f&&water>=2,"legitimate extinguish position and real water");
        g.Douse();g.Douse();
        Need(g.bag.Count(Item.Water)==water-2&&g.CalderMillCold,"actual early suppression consumed two bottles");
    }
    public static void RunBranch(bool spread)
    {
        var g=CalderStationChecks.Prepare(spread?null:(Action<Expedition>)Douse);CalderStationChecks.File(g,false);
        Need(!g.CalderMillDiscovered,"does not auto-start on second report");Use(g,CalderStationChecks.Log(g),"Inspect");
        Need(g.CalderMillActive&&g.TrackCalderMill()&&ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.CalderMill&&r.Tracked),"genuine third dispatch and map/inbox");
        var h=g.ByKey(81);var log=h.Find(Fixture.Note);var crate=h.Find(Fixture.Box);
        if(spread){Need(!g.CalderMillCold,"actual yard still hot");Use(g,log,"Inspect");Need(g.calderMillNoteAt==0,"active blaze blocks log");At(g,0,0);g.Advance(450);Need(g.CalderMillCold&&crate.state.stock==0&&crate.state.condition==0,"real original spread burns stock and cools");}
        Use(g,log,"Inspect");Need(g.calderMillNoteAt>0,"physical cold entry");
        Near(g,crate);g.enemies.Add(new Infected(19999,g.X+.4f,g.Z));Need(!g.CalderMillCanSurvey,"real danger guard");g.enemies.Clear();
        Need(g.InspectCalderMillBay()==(spread?"Storage bay shows real fire spread":"Storage bay shows no fire spread"),"actual branch from fire evidence");
        var cloth=h.items.Find(o=>o.kind==Fixture.Drawer&&o.loot==Item.Cloth);
        Use(g,cloth,"Open");Use(g,cloth,"Search");for(int i=0;i<180&&g.searching!=null;i++)g.Step(0,0,false,false,false,.05f);
        int stock=cloth.state.stock;Use(g,cloth,"Take");Need(cloth.state.stock==stock-1&&g.bag.Count(Item.Cloth)==1,"actual finite yard cloth");
        At(g,0,0);Need(g.ExecuteCraft(CraftRecipeId.Dressing)=="Field dressing prepared"&&g.calderMillDressingAt==0,"other bench no credit");
        Use(g,cloth,"Take");Need(g.bag.Count(Item.Cloth)==1,"actual second finite cloth");
        Near(g,h.Find(Fixture.Workbench));int count=g.bag.Count(Item.Bandage),points=g.MissionSkillPoints;float time=g.MealNow;
        Need(g.ExecuteCraft(CraftRecipeId.Dressing)=="Field dressing prepared"&&g.CalderMillActive&&g.calderMillDressingAt==time+8&&g.bag.Count(Item.Bandage)==count+1&&g.bag.Count(Item.Cloth)==0,"actual cold mill bench receipt");
        Need(!g.CalderMillCanFile,"report requires actual note");Use(g,log,"Inspect");
        Need(g.FileCalderMill()==(spread?"Spread aftermath filed":"Contained aftermath filed")&&g.tracking==0&&g.MissionSkillPoints==points,"historical result no bonus");
        g.RestoreCalderMill();Need(g.calderMillStatus==Expedition.CalderMillFiled&&g.FileCalderMill()=="Cold mill report already filed","durable one time");
        CalderWeatherChecks.Observe(g);Use(g,log,"Inspect");points=g.MissionSkillPoints;
        Need(g.CalderWeatherCanFile&&g.FileCalderWeather()=="Storm maintenance filed"&&g.MissionSkillPoints==points&&g.tracking==0,"genuine fourth paid repair and actual cold mill report without bonus");
        g.RestoreCalderWeather();Need(g.CalderWeatherDiscovered&&!g.CalderWeatherActive&&g.FileCalderWeather()=="Storm maintenance already filed","actual historical fourth");
        CalderRoadChecks.Observe(g);Use(g,log,"Inspect");points=g.MissionSkillPoints;
        Need(g.CalderRoadCanFile&&g.FileCalderRoad()=="Road maintenance filed"&&g.MissionSkillPoints==points&&g.tracking==0,"actual fifth local road maintenance receipt without reward");
        g.RestoreCalderRoad();Need(g.CalderRoadDiscovered&&!g.CalderRoadActive&&g.FileCalderRoad()=="Road maintenance already filed","durable fifth story");

    }
    public static void Run()
    {
        RunBranch(true);RunBranch(false);
        Console.WriteLine("Calder roads: real local tank restoration and finite scrap, actual district, no free fuel or reward, tracked return and historical fifth report passed");
        Console.WriteLine("Calder before the next storm: actual finite fence construction, real delayed weather wear, locally paid repair, no remote report, safe original cold mill filing passed");
        Console.WriteLine("Calder cold mill: genuine station report, natural burned spread versus actual paid dousing, cold local bay, finite real workbench dressing, remote/danger rejection and saved historical outcome passed");
    }
}
