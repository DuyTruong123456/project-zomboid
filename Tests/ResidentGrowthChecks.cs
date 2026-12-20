using System;
using Greywood;
public static class ResidentGrowthChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Resident development: "+msg);}
    static Expedition Start(out Resident p)
    {
        var g=new Expedition{X=6,Z=0,Open=true,scares=false,minutes=750,silence=999};
        g.enemies.Clear();for(int n=0;n<9;n++)g.explored.Add(n);
        g.camp.claimed=true;g.camp.nextRaid=99;
        p=g.camp.people[1];p.x=5.5f;p.z=.35f;p.seen=p.joined=true;p.job=Duty.Builder;
        p.hunger=p.thirst=5;p.fatigue=10;
        g.Refresh(true);g.Travel(0);return g;
    }
    static void Tick(Expedition g,int n){for(int i=0;i<n;i++)g.Step(0,0,false,false,false,.05f);}
    public static void Run()
    {
        var g=Start(out var p);
        var work=new Installation{kind=Facility.Fence,bay=0,work=100};g.camp.sites.Add(work);
        Need(p.Skill(Duty.Guard)==3&&p.Skill(Duty.Builder)==1,"natural specialization preserved");
        g.Advance(25);
        Need(p.Practice(Duty.Builder)==3&&p.PracticeToday(Duty.Builder,g.day)==3&&p.Skill(Duty.Builder)==1,"actual paid-in work gives capped practice");
        float before=work.work;
        g.day++;g.Advance(10);
        Need(p.Practice(Duty.Builder)==5&&p.Skill(Duty.Builder)==2&&Math.Abs(before-work.work-11)<.02f,"work improves with learned rank");
        p.job=Duty.Cook;g.Advance(15);
        Need(p.Practice(Duty.Cook)==0,"waiting or failed job no practice");
        Need(!p.PracticeOnce(Duty.Guard,g.day)&&p.Skill(Duty.Guard)==3,"natural specialty remains capped");
        g=Start(out p);p.x=11;p.z=-3;p.fatigue=90;g.Refresh(true);
        Tick(g,200);
        Need(p.resting&&p.job==Duty.Builder&&p.Gap(0,0)<7,"actual tired worker walks back to shelter ("+p.activity+" "+p.x+","+p.z+")");
        g.Advance(370);Tick(g,1);
        Need(!p.resting&&p.fatigue<50&&p.job==Duty.Builder&&!p.activity.StartsWith("Recovery break"),"after resting resumes original assignment");
        g=Start(out p);g.Open=false;p.x=5.5f;p.z=1;p.fatigue=90;g.Refresh(true);
        Tick(g,20);
        Need(p.activity.Contains("open entrance")&&p.x>4,"closed shelter matters, no teleport");
        g.Open=true;g.Refresh(true);Tick(g,200);
        Need(p.x<4&&p.resting,"open entrance permits rest indoors");
        g=Start(out p);p.x=19;p.z=6;p.thirst=92;g.Refresh(true);
        Tick(g,100);
        Need(p.Gap(0,0)<17&&p.activity.StartsWith("Needs clean water")&&p.job==Duty.Builder,"thirsty worker returns rather than standing idle ("+p.activity+" at "+p.x+","+p.z+")");
        g.camp.water=1;g.Advance(5);Tick(g,1);
        Need(p.thirst<65&&g.camp.water==0&&!p.activity.StartsWith("Needs clean water"),"care consumes actual stock, then resumes");
        g=Start(out p);p.fatigue=90;p.resting=true;p.x=5.5f;p.z=0;
        var inside=g.camp.people[0];inside.joined=inside.seen=true;inside.x=0;inside.z=1;inside.job=Duty.Rest;inside.fatigue=90;inside.resting=true;g.Open=false;
        g.Advance(5);Need(inside.fatigue<p.fatigue-.2f,"shelter recovers faster than waiting outside");
        g=Start(out p);p.fatigue=88;p.resting=true;p.team=true;p.order=Order.Hold;
        float tired=p.fatigue;g.Advance(5);Need(p.fatigue>=tired,"expedition members do not gain phantom rest");
        Console.WriteLine("Resident development: successful duty practice, specialization, caps, physical recovery, door access, real supplies, and expedition fatigue passed");
    }
}
