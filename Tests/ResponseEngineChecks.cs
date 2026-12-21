using System;
using Greywood;
public static class ResponseEngineChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Response engine: "+why);}
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.house.Level,o.X,o.Z-.65f);g.Act(o,action);}
    public static Expedition Rescue()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true};g.enemies.Clear();
        g.camp.claimed=true;g.camp.nextRaid=99;for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        var station=g.ByKey(Parcel.FireStation);var tower=station.above;
        Use(g,station.Find(Fixture.Note),"Inspect");Need(g.fireCrewCall,"actual station incident");
        Use(g,station.Find(Fixture.Panel),"Switch on");Use(g,station.items.Find(o=>o.label==Parcel.WaterManifold),"Charge water main");
        Need(g.fireWaterOnline&&!g.fires.Find(f=>f.building==Parcel.FireStation).Active,"actual fire suppression and water main");
        Use(g,tower.items.Find(o=>o.label==Parcel.Dormitory),"Release");
        Need(!tower.items.Find(o=>o.label==Parcel.Dormitory).Solid,"actual rescue gate released");
        At(g,0,station.x,station.z);g.Establish();var home=g.Current;home.nextRaid=99;
        Need(home.id==Parcel.FireStation&&home.claimed,"actual station claimed as Mateo home");
        var p=g.ResponseMateo;At(g,p.level,p.x,p.z-.35f);Need(g.TalkNear()==p,"actual Mateo in tower");
        g.Recruit(p,"Talk");int water=g.bag.Count(Item.Water);
        Need(g.Recruit(p,"Help")=="Ready to travel"&&g.bag.Count(Item.Water)==water-1&&!g.ResponseEngineActive,"actual paid help no premature request");
        g.Recruit(p,"Follow");Need(p.escort&&p.homeId==home.id,"actual escort assigned");
        p.level=0;p.x=home.GateX;p.z=home.GateZ;At(g,0,home.GateX,home.GateZ);
        for(int i=0;i<90&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
        Need(p.joined&&!p.escort,"real arrival registered");At(g,0,p.x+.7f,p.z);
        Need(g.ResponseEngineActive&&g.ResponseEngineStep==1,"safe personal request");
        return g;
    }
    public static void Repair(Expedition g)
    {
        var v=g.ResponseEngine;Need(g.TrackResponseEngine()&&g.Destination(out float x,out float z)&&x==v.x&&z==v.z,"real fire truck map");
        var tools=g.ByKey(Parcel.FireTower).items.Find(o=>o.label=="Rescue tools");
        Use(g,tools,"Open");Use(g,tools,"Search");g.Travel(4);Use(g,tools,"Take");
        Need(tools.state.stock==0&&g.bag.Count(Item.Hammer)==1,"actual original rescue tool");
        At(g,0,v.x+1.83f,v.z+.22f);
        Need(g.Service(v,"Fix",0)=="Need 2 scrap"&&v.parts[0]==16,"no free engine repair");
        int slot=Array.IndexOf(v.trunk.ids,(int)Item.Parts);
        Need(g.Cargo(v,true,slot)=="Took Scrap"&&g.Cargo(v,true,slot)=="Took Scrap"&&v.trunk.Count(Item.Parts)==0,"actual finite trunk cargo");
        Need(g.Service(v,"Fix",0).Contains("serviced")&&g.bag.Count(Item.Parts)==0&&v.parts[0]==56&&g.ResponseEngineStep==2,"real paid engine repair");
        Need(g.FileResponseEngine()=="Complete the real road test and park the engine safely","no repair-only completion");
    }
    public static void DriveAndPark(Expedition g)
    {
        var v=g.ResponseEngine;Need(g.Board(v),"actual fire engine boarding");
        for(int i=0;i<25;i++)g.Drive(0,0,false,.0333f);
        Need(g.boarding==0,"seat transition complete");g.Ignition();Need(v.running,"actual ignition");
        for(int i=0;i<20;i++)g.Drive(0,0,false,.05f);
        Need(g.responseEngineDriven==0,"stationary running does not pass test");
        float beforeX=v.x,beforeZ=v.z;
        for(int i=0;i<300&&g.responseEngineDriven<Expedition.ResponseTestMeters;i++)g.Drive(-1,0,false,.05f);
        Need(g.responseEngineDriven>=Expedition.ResponseTestMeters&&Expedition.Distance(beforeX,beforeZ,v.x,v.z)>7,"actual accepted engine movement "+v.x+","+v.z+" distance "+g.responseEngineDriven);
        for(int i=0;i<120&&Math.Abs(v.speed)>.2f;i++)g.Drive(0,0,true,.05f);
        Need(g.Disembark(),"actual safe parked disembark");
        for(int i=0;i<30&&g.boarding!=0;i++)g.Step(0,0,false,false,false,.0333f);
        Need(g.ResponseEngineReady,"real safe parking within Mateo's gate range "+v.x+","+v.z+" / "+g.ResponseBase.GateX+","+g.ResponseBase.GateZ);
    }
    public static void Run()
    {
        var g=Rescue();var p=g.ResponseMateo;
        Need(g.entries.FindAll(e=>e.EndsWith("Mateo asks to restore the original fire engine")).Count==1,"one request");
        Need(ObjectiveInbox.Build(g).Find(r=>r.Kind==ObjectiveInboxKind.ResponseEngine).Selection==13,"actual inbox row");
        Repair(g);DriveAndPark(g);var v=g.ResponseEngine;
        Need(g.responseEngineStatus==Expedition.ResponseOpen,"test and parking alone not filed");
        At(g,0,p.x+.7f,p.z);g.enemies.Add(new Infected(999,p.x,p.z+.6f));
        Need(g.FileResponseEngine()=="Meet Mateo safely at his settlement","unsafe report refusal");g.enemies.Clear();
        float morale=p.morale;int points=g.MissionSkillPoints,bond=p.RelationshipLevel,parts=v.parts[0];float fuel=v.fuel;
        Need(g.FileResponseEngine()=="Engine report filed"&&g.responseEngineStatus==Expedition.ResponseFiled&&g.responseEngineBase==Parcel.FireStation,"actual local response report");
        Need(v.owned&&v.parts[0]==parts&&v.fuel==fuel&&p.morale==Math.Min(100,morale+3)&&p.RelationshipLevel==bond&&g.MissionSkillPoints==points,
            "truck remains real, no extra loot/skill/bond");
        Need(g.FileResponseEngine()=="Engine report already filed"&&!g.ResponseEngineActive&&g.tracking==0,"one-time report");
        Need(g.RestoreCounty()&&g.responseEngineStatus==Expedition.ResponseFiled,"saved record remains");
        g=Rescue();Repair(g);g.responseEngineStatus=0;g.responseEngineDriven=0;g.responseEngineBase=-1;g.tracking=0;
        Need(g.RestoreCounty()&&!g.ResponseEngineActive,"legacy prior repair does not auto-trigger remotely");
        p=g.ResponseMateo;At(g,0,p.x+.7f,p.z);
        Need(g.ResponseEngineActive&&g.ResponseEngineStep==2&&g.responseEngineDriven==0,"actual old repair counts but new driving test required");
        var car=g.ResponseEngine;car.parts[6]=0;g.Progress();Need(g.responseEngineStatus==Expedition.ResponseLost&&!g.ResponseEngineActive,"actual destroyed truck closes without replacement");
        Console.WriteLine("Response engine: actual Mateo rescue, finite original repair, accepted vehicle drive and safe parking, one real report and legacy/loss passed");
    }
}
