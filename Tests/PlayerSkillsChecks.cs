using System;
using Greywood;
public static class PlayerSkillsChecks
{
    static void Need(bool ok,string msg){if(!ok)throw new Exception("Player skills: "+msg);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750,Done=true};
        g.enemies.Clear();return g;
    }
    static void At(Expedition g,float x,float z)
    {g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();}
    public static void Run()
    {
        var g=Start();
        for(int n=0;n<6;n++)At(g,(n%3-1)*60,(n/3-1)*60);
        Need(g.SkillXP(PlayerSkill.Trailcraft)==5&&g.SkillDaily(PlayerSkill.Trailcraft)==5&&g.SkillRank(PlayerSkill.Trailcraft)==1,"first discoveries count, daily cap applies");
        At(g,0,0);Need(g.SkillXP(PlayerSkill.Trailcraft)==5,"revisit cannot award");
        g.day++;At(g,0,60);
        Need(g.SkillXP(PlayerSkill.Trailcraft)==6&&g.SkillDaily(PlayerSkill.Trailcraft)==1&&g.GatherMultiplier<1&&g.QuietFootMultiplier<1,"new day and real trail benefits");
        g=Start();for(int n=0;n<9;n++)g.explored.Add(n);
        var f=ForestGoods.All[0];At(g,f.x+.65f,f.z);
        g.Step(0,0,false,false,true,.016f);g.Step(1,0,false,false,false,.05f);
        Need(g.SkillXP(PlayerSkill.Trailcraft)==0,"aborted gathering no XP");
        At(g,f.x+.65f,f.z);g.Step(0,0,false,false,true,.016f);
        for(int i=0;i<70;i++)g.Step(0,0,false,false,false,.05f);
        Need(g.SkillXP(PlayerSkill.Trailcraft)==1&&!g.ForestNodeReady(0),"actual herbal harvest awards once");
        At(g,0,0);Need(g.StartFieldLead(Expedition.RangerLead),"lead accepted");g.fieldLeadStep=2;
        Need(g.TurnInFieldLead()&&g.SkillXP(PlayerSkill.Trailcraft)==3&&!g.TurnInFieldLead(),"report XP once");
        g=Start();g.Consume(Item.Bandage);
        Need(g.SkillXP(PlayerSkill.Care)==0,"healthy supply use no XP");
        for(int n=0;n<6;n++)
        {
            g.health=70;g.bleeding=1;g.woundLoad=40;g.bag.Add(Item.Bandage);g.Consume(Item.Bandage);
        }
        Need(g.SkillXP(PlayerSkill.Care)==5&&g.SkillRank(PlayerSkill.Care)==1&&g.woundLoad==32,"real treatment ranks up and improves wound care, capped daily");
        g=Start();for(int n=0;n<9;n++)g.explored.Add(n);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var a=new Installation{kind=Facility.Hearth,bay=0,work=4};
        var b=new Installation{kind=Facility.Bunk,bay=1,work=4};
        g.camp.sites.Add(a);g.camp.sites.Add(b);
        Need(g.Construct(a,"Work")=="Construction complete"&&g.SkillXP(PlayerSkill.Workshop)==2,"manual structure complete awards");
        g.Construct(a,"Work");Need(g.SkillXP(PlayerSkill.Workshop)==2,"finished construction cannot award");
        g.Construct(b,"Work");Need(g.SkillRank(PlayerSkill.Workshop)==1&&g.WorkshopMultiplier>1,"workshop improves");
        var c=new Installation{kind=Facility.Filter,bay=2,work=15};g.camp.sites.Add(c);
        float start=g.minutes;g.Construct(c,"Work");
        Need(c.Ready&&g.minutes-start<14 && g.SkillXP(PlayerSkill.Workshop)==5,"faster actual work and workshop limit");
        g.day++;g.Construct(c,"Upgrade"); // no materials
        Need(g.SkillXP(PlayerSkill.Workshop)==5,"failed upgrade no XP");
        Console.WriteLine("Player skills: real discoveries, timed harvest, filed reports, useful care, completed building, caps and bonuses passed");
    }
}
