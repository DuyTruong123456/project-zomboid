using System;
using System.Linq;
using Greywood;
public static class EliWeatherChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Eli weather: "+why);}
    static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static void Use(Expedition g,Fitting o,string a){At(g,o.X,o.Z-.65f);g.Act(o,a);}
    static Fitting Receiver(Expedition g)=>g.ByKey(Parcel.ObservationPost).Find(Fixture.Radio);
    static Fitting Note(Expedition g)=>g.ByKey(Parcel.ObservationPost).Find(Fixture.Note);
    static void WaitForecast(Expedition g)
    {
        for(int i=0;i<25&&WeatherCalendar.Outlook(g.day,g.minutes,g.CalendarOffset).Count<2;i++)g.Advance(30);
        Need(WeatherCalendar.Outlook(g.day,g.minutes,g.CalendarOffset).Count>=2,"natural upcoming transition");
    }
    public static Expedition Prepare()
    {
        var g=EliBackupShiftChecks.Trial();Need(g.FileEliShift(true)=="Backup shift recorded"&&!g.EliWeatherDiscovered,"genuine second choice only");
        Use(g,g.ByKey(RailYard.Id).Find(Fixture.Note),"Inspect");Need(g.EliWeatherActive&&g.TrackEliWeather(),"actual third manifest");
        Need(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.EliWeather&&r.Tracked&&r.Selection==g.EliWeatherRow),"actual tracked inbox");
        var battery=g.ByKey(80).items.Find(o=>o.loot==Item.Cell&&o.state.stock>0);
        Use(g,battery,"Open");Use(g,battery,"Search");for(int n=0;n<180&&g.searching!=null;n++)g.Step(0,0,false,false,false,.05f);
        Need(battery.state.searched,"actual battery drawer search");int stock=battery.state.stock;Use(g,battery,"Take");Need(battery.state.stock==stock-1&&g.bag.Count(Item.Cell)==1,"actual finite original cell");
        Use(g,Note(g),"Inspect");Need(g.eliWeatherLogAt>0&&g.TrainingSkillPoints==0,"original observation log without unrelated training credit");
        Use(g,Receiver(g),Expedition.EliWeatherListen);Need(g.eliWeatherPaidAt==0,"unpowered receiver no payment");
        Use(g,g.ByKey(Parcel.ObservationPost).Find(Fixture.Panel),"Switch on");Use(g,Receiver(g),"Switch on");
        WaitForecast(g);Use(g,Receiver(g),Expedition.EliWeatherListen);
        Need(g.notice=="Weather change recorded"&&g.eliWeatherPaidAt>0&&g.bag.Count(Item.Cell)==0&&g.eliWeatherBoundary>g.MealNow,"actual receipt and finite battery");
        Need(g.Destination(out float x,out float z)&&x==g.EliWeatherSampleX&&z==g.EliWeatherSampleZ,"actual exposed marker");
        return g;
    }
    public static void SampleBefore(Expedition g)
    {
        At(g,g.EliWeatherSampleX,g.EliWeatherSampleZ);
        Need(g.inside==null&&!g.RainCover&&g.SampleEliWeather()=="First weather reading recorded","actual exposed pretransition reading");
    }
    public static void Run()
    {
        var g=Prepare();Need(!g.EliWeatherCanSample,"inside cannot sample weather");
        SampleBefore(g);Need(!g.EliWeatherCanSample,"cannot claim before state twice");
        g.Advance(g.eliWeatherBoundary-g.MealNow+31);Need(g.EliWeatherExpired&&!g.EliWeatherCanSample,"actual expired forecast");
        float paid=g.eliWeatherPaidAt;WaitForecast(g);Use(g,Receiver(g),Expedition.EliWeatherListen);Need(g.eliWeatherPaidAt==paid&&g.eliWeatherBeforeAt==0,"actual retry without new battery");
        SampleBefore(g);g.Advance(g.eliWeatherBoundary-g.MealNow+1);
        Need(g.Raining==g.eliWeatherRainAfter&&g.SampleEliWeather()=="Weather change verified","verified actual clock boundary");
        Need(!g.EliWeatherCanFile,"outside cannot file");Use(g,Note(g),"Inspect");
        int points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);
        Need(g.FileEliWeather()=="Weather handover filed"&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.tracking==0,"actual final report no extra rewards");
        g.RestoreEliWeather();Need(g.eliWeatherStatus==Expedition.EliWeatherFiled&&g.FileEliWeather()=="Weather handover already filed","durable historical result");
        EliGridChecks.Observe(g);Use(g,Note(g),"Inspect");points=g.MissionSkillPoints;xp=g.SkillXP(PlayerSkill.Workshop);
        Need(g.EliGridCanFile&&g.FileEliGrid()=="Feeder comparison filed"&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.tracking==0,"actual local dated comparison, no reward");
        g.RestoreEliGrid();Need(g.EliGridDiscovered&&!g.EliGridActive&&g.FileEliGrid()=="Feeder comparison already filed","durable historical fourth");
        EliGridChecks.ObserveBackup(g);Use(g,Note(g),"Inspect");points=g.MissionSkillPoints;xp=g.SkillXP(PlayerSkill.Workshop);
        Need(g.EliBackupCanFile&&g.FileEliBackup()=="Backup test filed"&&g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.tracking==0,"actual local fifth backup report, no new reward");
        g.RestoreEliBackup();Need(g.EliBackupDiscovered&&!g.EliBackupActive&&g.FileEliBackup()=="Backup test already filed","durable fifth report");
        Console.WriteLine("Eli independent backup: real original generator, isolated mains, finite fuel, actual powered building, safe historical fifth report passed");
        Console.WriteLine("Eli across the rolling outages: real local outage, switch-off rejection, distinct live feeder, actual local dated report and no reward passed");
        Console.WriteLine("Eli weather handover: genuine second report and third manifest, original powered post receiver, finite battery, actual before/after exposed readings and expiry/retry, safe report and no bonus passed");
    }
}
