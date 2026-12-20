using System;
using Greywood;
public static class SecurityAlarmChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Security alarms: "+msg);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z,int level)
    {g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static void Use(Expedition g,Fitting o,string action)
    {
        float x=o.X,z=o.Z+(SecurityAlarms.Is(o)?.65f:-.65f);
        if(!o.house.Contains(x,z)){x=o.X+(o.X>o.house.x?-.65f:.65f);z=o.Z;}
        At(g,x,z,o.house.Level);g.Act(o,action);
    }
    static void Tick(Expedition g,int num){for(int i=0;i<num;i++)g.Think(.05f,false);}
    static void TestFloor(bool police)
    {
        var g=Start();int level=police?Parcel.PoliceFloor:Parcel.WardFloor;
        var h=g.ByKey(level);var switcher=h.Find(Fixture.Panel);var o=g.AlarmAt(level);
        Need(o!=null && !o.state.on&&!o.state.spent,"new or old save starts quiet");
        if(police)
        {
            Use(g,g.ByKey(Parcel.Police).Find(Fixture.Note),"Inspect");Use(g,switcher,"Switch on");
            Use(g,h.Find(Fixture.Computer),"Inspect");
            Use(g,h.items.Find(v=>v.label==Parcel.HoldingGate),"Release");
        }
        else
        {
            Use(g,g.ByKey(Parcel.Mercy).Find(Fixture.Note),"Inspect");Use(g,switcher,"Switch on");
            Use(g,h.Find(Fixture.Medicine),"Release");
        }
        Need(g.AlarmLive(o)&&g.AlarmStatus!=null,"actual release starts alarm");
        var local=new Infected(9801,o.X,o.Z+1.7f){level=level,stagger=100};
        var remote=new Infected(9802,o.X,o.Z+1.7f){level=0,stagger=100};
        g.enemies.Add(local);g.enemies.Add(remote);
        int calls=0;g.Sound=(key,x,z)=>{if(key=="alarm")calls++;};
        Tick(g,60);
        Need(calls==1&&local.intent==Intent.Investigate && Math.Abs(local.tx-o.X)<.01f &&
            remote.intent==Intent.Idle,"periodic cue affects only existing local infected");
        Use(g,switcher,"Switch off");Tick(g,100);
        Need(calls==1&&o.state.on&&!g.AlarmLive(o),"breaker silences without disarming");
        Use(g,switcher,"Switch on");Tick(g,24);
        Need(calls==2&&g.AlarmLive(o),"restoring electricity resumes alarm");
        At(g,0,0,0);Tick(g,100);Need(calls==2,"unloaded floor not repeatedly simulated");
        Use(g,o,"Isolate alarm");Tick(g,100);
        Need(o.state.spent&&!o.state.on&&calls==2&&g.AlarmStatus==null,"reachable isolator ends persistent cue");
        if(police)
        {
            Use(g,h.items.Find(v=>v.label==Parcel.EvidenceGate),"Release");Tick(g,100);
            Need(calls==2&&!g.AlarmLive(o),"later release never rearms isolated system");
        }
        Need(g.enemies.FindAll(e=>e.id>=9801&&e.id<=9802).Count==2,"no extra infected spawned");
    }
    public static void Run()
    {
        TestFloor(false);TestFloor(true);
        Console.WriteLine("Security alarms: both releases, same-floor cues, temporary power cut, permanent isolation and old-save silence passed");
    }
}
