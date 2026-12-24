using System;
using Greywood;
public static class CompanionNeedsChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Companion needs: "+why);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,minutes=750,silence=999};g.enemies.Clear();
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);return g;
    }
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static Resident Ally(Expedition g,float x,float z)
    {var p=g.camp.people[0];p.seen=p.joined=p.armed=p.team=true;p.homeId=g.camp.id;p.level=0;p.x=x;p.z=z;p.order=Order.Follow;return p;}
    static float Move(bool tired)
    {
        var g=Start();At(g,8,20);g.obstacles.Clear();var p=Ally(g,8,28);
        p.fatigue=tired?95:10;p.thirst=tired?93:24;float x=p.x,z=p.z;
        for(int i=0;i<20;i++)g.Step(0,0,false,false,false,.05f);
        return p.Gap(x,z);
    }
    public static void Run()
    {
        float fresh=Move(false),tired=Move(true);Need(fresh>3&&tired>1&&tired<fresh*.85f,"physically slower, not immobilized");
        var g=Start();At(g,8,20);g.obstacles.Clear();var p=Ally(g,8,22);
        p.thirst=78;g.noticeTime=0;g.Step(0,0,false,false,false,.05f);
        Need(g.FieldNeedLabel(p)=="Needs water"&&g.notice.Contains("Needs water"),"actual local request");
        int water=g.bag.Count(Item.Water);Need(water>0,"has actual water");
        g.noticeTime=0;g.Step(0,0,false,false,false,.05f);Need(g.noticeTime<=0&&g.bag.Count(Item.Water)==water,"no repeated request or forced spending");
        g.Supply(p,Item.Water);Need(p.thirst<30&&g.bag.Count(Item.Water)==water-1,"manual supply");
        g=Start();At(g,Foxglove.TentX,Foxglove.TentZ);g.camp.claimed=true;g.camp.nextRaid=99;
        p=Ally(g,Foxglove.TentX+.35f,Foxglove.TentZ);p.fatigue=75;p.order=Order.Stay;
        Need(g.FieldRestSafe(p)&&g.FieldNeedLabel(p)=="Resting under cover","actual tent and Stay");
        g.Advance(60);Need(p.fatigue<70&&p.order==Order.Stay,"real slow rest, orders unchanged");
        float old=p.fatigue;g.enemies.Add(new Infected(999,p.x+3,p.z));g.Advance(60);Need(!g.FieldRestSafe(p)&&p.fatigue>old,"threat interrupts rest");
        g.enemies.Clear();At(g,p.x+2,p.z);p.order=Order.Follow;old=p.fatigue;g.Advance(60);Need(p.fatigue>old,"following cannot rest");
        // Controlled local unjoined escort in open road. Actual ordinary
        // movement, injury and delay warning; no fake health/resource grant.
        g=Start();At(g,8,20);g.obstacles.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
        p=g.camp.people[2];p.seen=p.aided=p.escort=true;p.joined=p.team=false;
        p.homeId=g.camp.id;p.level=0;p.x=8;p.z=28;p.hp=32;p.woundSeverity=0;p.bleedRate=0;
        Need(g.FieldNeedLabel(p)=="Needs bandage","helped weak evacuee has actual care need");
        int beforeBandage=g.bag.Count(Item.Bandage);bool warned=false;
        for(int i=0;i<90;i++){g.Step(1,-1,true,false,false,.05f);if(g.notice.Contains("is falling behind")){warned=true;break;}}
        Need(warned&&p.escort&&!p.joined&&g.bag.Count(Item.Bandage)==beforeBandage&&p.hp==32,"actual earlier physical lag warning without forced aid or teleport");
        Console.WriteLine("Companion needs: physical endurance, rate-limited requests, manual supplies and safe field rest passed");
    }
}
