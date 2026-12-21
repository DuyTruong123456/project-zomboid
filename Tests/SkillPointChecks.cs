using System;
using Greywood;

public static class SkillPointChecks
{
    static void Need(bool result,string label){if(!result)throw new Exception("Skill points: "+label);}
    static Expedition Start()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};
        g.enemies.Clear();return g;
    }
    static void At(Expedition g,float x,float z,int level=0)
    {
        g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;
        g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();g.Progress();
    }
    static void FirstClinic(Expedition g)
    {
        g.Open=true;At(g,14,0);g.Step(0,0,false,false,true,.016f);g.Progress();
        Need(g.Kit&&g.MissionSkillPoints==2,"actual starting kit is one completed mission");
    }
    public static void Run()
    {
        var g=Start();
        g.Progress();Need(g.SkillPointsAvailable==0&&g.ExplorationSkillPoints==0,"starting district is not a free discovery");
        g.tracking=1;g.Progress();Need(g.SkillPointsEarned==0,"tracking grants nothing");
        Need(!g.TrainTalent(PlayerSkill.Trailcraft)&&!g.TrainTalent((PlayerSkill)99),"no balance or invalid purchases");
        FirstClinic(g);
        Need(g.ExplorationSkillPoints==2&&g.SkillPointsAvailable==4,"clinic visit and actual mission supply first purchase: map="+g.ExplorationSkillPoints+" total="+g.SkillPointsAvailable+" landmarks="+g.skillPointLandmarks+" visited="+string.Join(",",g.visited));
        int oldXP=g.SkillXP(PlayerSkill.Trailcraft);
        Need(g.TrainTalent(PlayerSkill.Trailcraft)&&g.TalentRank(PlayerSkill.Trailcraft)==1&&g.SkillPointsAvailable==1,"first permanent talent costs three");
        Need(g.SkillXP(PlayerSkill.Trailcraft)==oldXP&&Math.Abs(g.GatherMultiplier-.96f)<.001f&&Math.Abs(g.QuietFootMultiplier-.96f)<.001f,"talent improves real modifiers without adding XP");
        At(g,14,0);Need(g.SkillPointsAvailable==1,"revisit and progress do not reaward");
        At(g,-40,-40);int after=g.SkillPointsEarned;
        Need((g.skillPointDistricts&(1<<County.Zone(-40,-40)))!=0&&after>4,"first real district visit credits once");
        At(g,0,0);At(g,-40,-40);Need(g.SkillPointsEarned==after,"district revisit no payout");
        var prison=g.ByKey(Parcel.Prison);int mapBefore=g.ExplorationSkillPoints;
        At(g,prison.x,prison.z-prison.d-1.2f);
        Need(g.visited.Contains(Parcel.Prison)&&g.ExplorationSkillPoints>mapBefore,"actual landmark discovery credits once");
        after=g.SkillPointsEarned;At(g,prison.x,prison.z-prison.d-1.2f);Need(g.SkillPointsEarned==after,"landmark repeat no payout");
        Need(g.AwardPersonalStoryOnce()&&!g.AwardPersonalStoryOnce()&&g.SkillPointsEarned==after+3,"personal-story hook is idempotent");
        Need(g.TrainTalent(PlayerSkill.Care)&&g.CareBonus==1,"care talent adds practical treatment");
        g.health=65;g.bleeding=1;g.woundLoad=40;g.Consume(Item.Bandage);
        Need(g.woundLoad==32,"actual bandage treatment gains extra wound reduction");
        // Save restoration re-reads genuine completion ledgers without duplicating their currency.
        int earned=g.SkillPointsEarned,spent=g.SkillPointsSpent;
        Need(g.RestoreCounty()&&g.SkillPointsEarned==earned&&g.SkillPointsSpent==spent,"restore preserves finite earned and spent currency");
        g.Progress();Need(g.SkillPointsEarned==earned,"progress after load cannot duplicate");

        var old=Start();FirstClinic(old);
        old.skillPointDistricts=old.skillPointLandmarks=old.skillPointMissions=old.skillPointLeads=0;
        Need(old.RestoreCounty()&&old.SkillPointsEarned==4&&old.SkillPointsAvailable==4,"legacy discovery and mission retroactive credit");
        Need(old.RestoreCounty()&&old.SkillPointsEarned==4,"legacy credit never repeats");
        old.skillPointTalents=new[]{8,-4,3};
        Need(old.RestoreCounty()&&old.SkillPointsSpent<=old.SkillPointsEarned&&old.TalentRank(PlayerSkill.Care)==0,"malformed talent bounds recovered");

        var lead=Start();FirstClinic(lead);lead.Open=false;At(lead,0,0);
        lead.Step(0,0,false,false,false,.016f);lead.Progress();
        Need(lead.Done,"real safe return");
        int missionBefore=lead.MissionSkillPoints;
        Need(lead.StartFieldLead(Expedition.RangerLead),"accept field lead");
        lead.Progress();Need(lead.MissionSkillPoints==missionBefore,"accepting or tracking optional lead does not grant points");
        void FileRanger()
        {
            At(lead,Reedwater.PierStart+.46f,Reedwater.Z);
            var note=lead.ByKey(Reedwater.Cabin).Find(Fixture.Note);
            At(lead,note.X,note.Z-.62f,note.house.Level);lead.Act(note,"Inspect");
            Need(lead.FieldLeadReady,"physically surveyed boardwalk and inspected ranger note");
            At(lead,0,0);Need(lead.TurnInFieldLead(),"actual report filing");
        }
        FileRanger();Need(lead.MissionSkillPoints==missionBefore+1&&!lead.TurnInFieldLead(),"first report earns point, duplicate blocked");
        lead.day++;Need(lead.StartFieldLead(Expedition.RangerLead),"repeatable lead available next day");
        FileRanger();Need(lead.MissionSkillPoints==missionBefore+1,"repeat lead has supplies/XP but no point farming");

        var rain=new Expedition{X=-90,Z=49,day=1,minutes=450,scares=true};rain.enemies.Clear();
        At(rain,rain.X,rain.Z);Need(rain.rainMission==1,"actual rain mission trigger");
        int rainPoints=rain.MissionSkillPoints;
        var cache=rain.RainbreakCache;At(rain,cache.X-1.15f,cache.Z);
        rain.Act(cache,"Open");rain.Act(cache,"Search");rain.Travel(4);rain.Act(cache,"Take");rain.Progress();
        Need(rain.rainMission==2&&rain.MissionSkillPoints==rainPoints,"recovering cache alone not yet a completed report");
        At(rain,0,0);rain.locker.limit=0;
        Need(!rain.FileRainReport()&&rain.MissionSkillPoints==rainPoints,"blocked report grants nothing");
        rain.locker.limit=90;
        Need(rain.FileRainReport()&&rain.MissionSkillPoints==rainPoints+2&&!rain.FileRainReport(),"actual world event report rewards exactly once");
        var master=Start();
        for(int district=0;district<9;district++)At(master,(district%3-1)*60,(district/3-1)*60);
        foreach(int id in new[]{Parcel.Mercy,Parcel.Police,Parcel.FireStation,Parcel.School,Parcel.Prison,Parcel.Mall,Parcel.Cinema,Parcel.Graveyard,Parcel.AirportTerminal,Parcel.Zoo,Parcel.TestZone,RailYard.Id})
        {
            var landmark=master.ByKey(id);At(master,landmark.x,landmark.z-landmark.d-1.2f);
        }
        int reserve=master.SkillPointsAvailable;
        Need(reserve>=15&&master.TrainTalent(PlayerSkill.Workshop)&&master.SkillPointCost(PlayerSkill.Workshop)==5,"map-earned first workshop talent");
        Need(master.TrainTalent(PlayerSkill.Workshop)&&master.SkillPointCost(PlayerSkill.Workshop)==7,"rank two costs five and rank three costs seven");
        Need(master.TrainTalent(PlayerSkill.Workshop)&&master.TalentRank(PlayerSkill.Workshop)==3&&!master.TrainTalent(PlayerSkill.Workshop)&&master.SkillPointsAvailable==reserve-15,"rank cap and exact cumulative spend");
        At(master,0,0);master.camp.claimed=true;master.camp.nextRaid=99;
        var site=new Installation{kind=Facility.Hearth,bay=0,work=15};master.camp.sites.Add(site);
        float workStart=master.minutes;Need(master.Construct(site,"Work")=="Construction complete"&&master.minutes-workStart<14,"trained workshop speeds real construction");
        Console.WriteLine("Skill points: real map, completed missions, purchases and modifiers, legacy migration, repeat guard and world report passed.");
    }
}
