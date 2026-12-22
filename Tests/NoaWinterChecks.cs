using System;
using System.Linq;
using Greywood;
public static class NoaWinterChecks
{
    static void Need(bool b,string s){if(!b)throw new Exception("Noa winter: "+s);}
    static void At(Expedition g,float x,float z){g.climb=g.level=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
    static Fitting Ranger(Expedition g)=>g.ByKey(Reedwater.Cabin).Find(Fixture.Note);
    static void Use(Expedition g,Fitting o,string s){At(g,o.X,o.Z-.65f);g.Act(o,s);}
    public static void Frost(Expedition g)
    {
        g.startChallenge=(int)StartChallenge.WinterArrival;
        for(int d=g.day+1,last=g.day+14;d<last;d++){g.day=d;g.minutes=355;if(g.NoaWinterFrost)return;}
        throw new Exception("No dry frost");
    }
    public static Expedition Prepare()
    {
        var g=NoaWaystationChecks.Prepared();NoaWaystationChecks.Boil(g);NoaWaystationChecks.File(g,true);
        Need(!g.NoaWinterDiscovered,"does not replace original report");
        Use(g,g.ByKey(Foxglove.Hut).Find(Fixture.Note),"Inspect");
        Need(g.NoaWinterActive&&g.TrackNoaWinter(),"actual crew reopening");
        Need(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.NoaWinter&&r.Tracked&&r.Selection==g.NoaWinterRow),"world inbox");
        var note=Ranger(g);Use(g,note,Expedition.NoaWinterPrepareAction);Need(g.noaWinterPreparedAt<=0,"missing cloth no preparation");
        var locker=g.ByKey(Foxglove.Hut).items.Find(o=>o.kind==Fixture.Case&&o.loot==Item.Cloth);
        Use(g,locker,"Open");Use(g,locker,"Search");for(int i=0;i<160&&g.searching!=null;i++)g.Step(0,0,false,false,false,.05f);
        Need(locker.state.searched&&locker.state.stock==1,"finite original case search");Use(g,locker,"Take");Need(locker.state.stock==0&&g.bag.Count(Item.Cloth)==1,"finite real cloth recovered");
        Use(g,note,Expedition.NoaWinterPrepareAction);Need(g.bag.Count(Item.Cloth)==0&&g.noaWinterPreparedAt>0,"actual finite cloth debit");
        return g;
    }
    static void Walk(Expedition g,float x,float z)
    {
        for(int n=0;n<300&&Expedition.Distance(g.X,g.Z,x,z)>.12f;n++)
        {
            float dx=x-g.X,dz=z-g.Z,len=(float)Math.Sqrt(dx*dx+dz*dz),speed=Math.Min(1,len*4);
            dx=dx/len*speed;dz=dz/len*speed;g.Step((dx+dz)*.707107f,(dz-dx)*.707107f,false,false,false,.05f);
        }
        Need(Expedition.Distance(g.X,g.Z,x,z)<.18f,"actual traversable point "+x+","+z+" at "+g.X+","+g.Z);
    }
    public static void Survey(Expedition g)
    {
        var p=Expedition.NoaWinterPosts[0];At(g,p.x+1.25f,p.z);Walk(g,p.x,p.z);
        Need(g.NoaWinterChecks==1,"east trail actual start");
        for(int n=1;n<Expedition.NoaWinterPosts.Length;n++)
        {p=Expedition.NoaWinterPosts[n];Walk(g,p.x,p.z);Need(g.NoaWinterChecks==n+1,"actual frost bend "+n+" phase "+g.NoaWinterChecks);}
        Need(g.NoaWinterSurveyed&&!g.NoaWinterCanFile,"physical return still required");
    }
    public static void AtReport(Expedition g)=>Use(g,Ranger(g),"Inspect");
    public static void WildEvidence(Expedition g)=>NoaWildChecks.Observe(g);
    public static void Run()
    {
        var g=Prepare();var p=Expedition.NoaWinterPosts[0];At(g,p.x+1.25f,p.z);Walk(g,p.x,p.z);Need(g.NoaWinterChecks==0,"summer no credit");
        Frost(g);At(g,p.x+1.25f,p.z);Walk(g,p.x,p.z);Need(g.NoaWinterChecks==1,"real winter start");
        At(g,Expedition.NoaWinterPosts[1].x,Expedition.NoaWinterPosts[1].z);g.Step(0,0,false,false,false,.05f);
        Need(g.NoaWinterChecks==0&&!g.NoaWinterSurveyed&&g.noaWinterPreparedAt>0,"physical discontinuity no credit and paid flags remain");
        At(g,p.x+1.25f,p.z);Walk(g,p.x,p.z);Need(g.NoaWinterChecks==1,"restart after discontinuity");
        g.minutes=700;g.Step(0,0,false,false,false,.05f);Need(g.NoaWinterChecks==0,"actual thaw cancels attempt");
        Frost(g);Survey(g);AtReport(g);int pts=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Trailcraft);
        Need(g.FileNoaWinter()=="Winter survey filed"&&g.MissionSkillPoints==pts&&g.SkillXP(PlayerSkill.Trailcraft)==xp&&g.tracking==0,"final historical no rewards");
        g.RestoreNoaWinter();Need(g.noaWinterStatus==Expedition.NoaWinterFiled&&g.FileNoaWinter()=="Winter survey already filed","persist historical no repeat");
        WildEvidence(g);AtReport(g);pts=g.MissionSkillPoints;xp=g.SkillXP(PlayerSkill.Trailcraft);
        Need(g.NoaWildCanFile&&g.FileNoaWild()=="Wildlife record filed"&&g.tracking==0&&g.MissionSkillPoints==pts&&g.SkillXP(PlayerSkill.Trailcraft)==xp,"actual optional fourth local report without new currency");
        g.RestoreNoaWild();Need(g.NoaWildDiscovered&&!g.NoaWildActive&&g.FileNoaWild()=="Wildlife record already filed","historical optional report persists");
        NoaWildChecks.ObserveInfected(g);AtReport(g);pts=g.MissionSkillPoints;xp=g.SkillXP(PlayerSkill.Trailcraft);
        Need(g.NoaTraceCanFile&&g.FileNoaTrace()=="Infected trace filed"&&g.MissionSkillPoints==pts&&g.SkillXP(PlayerSkill.Trailcraft)==xp&&g.tracking==0,"actual fifth local record without reward");
        g.RestoreNoaTrace();Need(g.NoaTraceDiscovered&&!g.NoaTraceActive&&g.FileNoaTrace()=="Infected trace already filed","durable fifth historical report");
        Console.WriteLine("Noa infected trace: original authored forest actor moves on wet ground, no remote observation, real local walking and safe historical fifth report passed");
        Console.WriteLine("Noa tracks in the silence: two actual distinct physical hoof trails, local journal tracking, no remote record, no reward and safe ranger filing passed");
        Console.WriteLine("Noa before the thaw: genuine second report, distinct crew reopening, finite cloth and real forest frost, sequential contiguous east trail, safe original ranger report, no extra rewards passed");
    }
}
