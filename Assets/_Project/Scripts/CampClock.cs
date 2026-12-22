using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        bool JobFor(Resident p,Installation s)
        {
            if(camp.people.Exists(v=>v!=p && v.hp>0 && !v.team && v.target==s && v.task>0))return false;
            if(p.bay>=0 && p.bay!=s.bay)return false;
            return p.job switch {
                Duty.Builder=>s.work>0 || CrewRepairNeeded(s) && Stores.Count(Item.Parts)>0,
                Duty.Mechanic=>CrewRepairNeeded(s) && Stores.Count(Item.Parts)>0,
                Duty.Farmer=>s.Ready && s.kind==Facility.Garden && (s.Stage==5 || s.crop<0 && camp.seeds>0 || s.wet<28 && Current.raw>0),
                Duty.Water=>s.Ready && s.processing<=0 && Current.raw>=2 && Current.water+2<=Current.Tank && (s.kind==Facility.Filter || s.kind==Facility.Hearth && Stores.Count(Item.Wood)>0),
                Duty.Cook=>s.Ready && s.kind==Facility.Hearth && s.processing<=0 && Current.water>0 && (Stores.Count(Item.Food)>0 || Stores.FreshFishCount(MealNow+15f/s.rank)>0 || Stores.FreshVenisonCount(MealNow+20f/s.rank)>0) && Stores.Count(Item.Wood)>0,
                Duty.Medic=>s.Ready && s.kind==Facility.Infirmary && TriagePatient(s,false)!=null,
                _=>false};
        }
        void DutyStep(Resident p,float dt,bool remote)
        {
            if(p.courier.Active){CancelResidentWash(p);return;}
            if(p.salvageLoad>0){CancelResidentWash(p);CrewScavenge(p,dt,remote);return;}
            if(RecoverResident(p,dt,remote)){CancelWaterBreak(p);CancelResidentWash(p);return;}
            if(MaintainGrid(p,dt,remote)||MaintainMercyClinic(p,dt,remote)){CancelWaterBreak(p);CancelResidentWash(p);return;}
            if(TryWaterBreak(p,dt,remote)){CancelResidentWash(p);return;}
            if(TryResidentWash(p,dt,remote))return;
            if(p.job==Duty.Scavenger){CrewScavenge(p,dt,remote);return;}
            if(p.job==Duty.Guard)
            {
                float side=p.patrol?3:-3;
                float xGuard=Current.GateX+(Current==camp?0:side);
                float z=Current.GateZ+(Current==camp?side:0);
                if(p.Gap(xGuard,z)<.8f)p.patrol=!p.patrol;
                if(!remote)Walk(p,xGuard,z,dt,.45f);p.activity="Front patrol";return;
            }
            if(p.job==Duty.Rest)
            {
                RestPath(p,dt,remote,Night?"Sleeping":"Resting");return;
            }
            p.wait-=dt;if(p.wait>0)return;
            if(p.target==null || !Current.sites.Contains(p.target) || !JobFor(p,p.target))
            {
                p.target=null;
                float best=float.MaxValue;
                foreach(var site in Current.sites)if(JobFor(p,site))
                {
                    float score=p.Gap(site.X,site.Z)-(site.Stage==5 || site.hp<35?25:0);
                    if(score<best){best=score;p.target=site;}
                }
            }
            var s=p.target;
            var well=Current.sites.Find(a=>a.kind==Facility.Well && a.Ready);
            float x=s?.X??well?.X??0,zGoal=s?.Z??well?.Z??-6;
            if(s==null && !(p.job==Duty.Water && (Current==camp || well!=null) && Current.raw<Current.Tank)){p.activity="Waiting for supplies or task";p.wait=2;p.task=0;return;}
            if(!remote && p.Gap(x,zGoal)>1.48f)
            {
                p.activity="Walking to "+(s?.Plan.name??(p.job==Duty.Water?(well!=null?"well":"standpipe"):"salvage"));
                Walk(p,x,zGoal,dt,1.14f);p.task=0;return;
            }
            p.faceX=x-p.x;p.faceZ=zGoal-p.z;p.activity=p.job.ToString();
            p.task+=dt*(.7f+.25f*p.Skill(p.job))*(p.id==0?1.15f:1)*(p.morale<35?.6f:1);
            if(!remote && p.task<3)return;
            p.task=0;p.wait=remote?0:4;
            bool worked=false;
            switch(p.job)
            {
                case Duty.Builder:case Duty.Mechanic:
                    if(s.work>0){float before=s.work;Work(s,4+p.Skill(Duty.Builder));worked=s.work<before;}
                    else if(Stores.Take(Item.Parts)){float previousStructureHp=s.hp;s.hp=Math.Min(s.MaxHealth,s.hp+35+p.Skill(p.job)*15);s.weatherMinutes=0;s.weatherDamage=Math.Max(0,s.weatherDamage-(s.hp-previousStructureHp));RaidRecoveryPaidRepair(Current,s);StorageSize();worked=true;}
                    break;
                case Duty.Farmer:
                    string result=s.soil<Seed.All[p.seed].soil && s.crop<0 && Stores.Count(Item.Herbs)>0?
                        Tend(s,p.seed,"Feed",p,remote):Tend(s,p.seed,s.Stage==5?"Harvest":s.crop<0?"Plant":"Water",p,remote);
                    worked=result.StartsWith("Planted")||result.StartsWith("Watered")||result.StartsWith("Stored")||result.StartsWith("Composted");
                    break;
                case Duty.Water:
                    if(s==null){int before=Current.raw;Current.raw=Math.Min(Current.Tank,Current.raw+2);p.activity="Collected 2 L";worked=Current.raw>before;}
                    else{p.activity=Process(s);worked=p.activity=="Batch started";}
                    break;
                case Duty.Cook:worked=(Stores.FreshVenisonCount(MealNow+20f/s.rank)>0?ProcessVenison(s):Stores.FreshFishCount(MealNow+15f/s.rank)>0?ProcessFish(s):Process(s,true))=="Batch started";break;
                case Duty.Medic:
                    var patient=TriagePatient(s,!remote);
                    float oldHp=patient?.hp??0,oldWound=patient?.woundSeverity??0,oldBleed=patient?.bleedRate??0;
                    worked=TreatTriagePatient(p,patient);
                    if(worked&&!remote)ObserveMaraFollowTreatment(Current,s,p,patient,oldHp,oldWound,oldBleed);
                    if(!worked){p.activity="Waiting for patient";p.wait=1;}
                    break;
            }
            if(worked)PracticeDuty(p,p.job);
        }
        void Needs(Resident p,float hours,bool remote)
        {
            if(p.fatigue>=85)p.resting=true;
            else if(p.fatigue<=45)p.resting=false;
            bool off=!p.team && !p.escort && (p.job==Duty.Rest || CareReason(p)!=null) && (remote?p.Gap(Current.X,Current.Z)<18:NearbyRest(p));
            p.hunger+=hours*3;p.thirst+=hours*4;
            bool fieldRest=FieldRestSafe(p);p.fatigue=Math.Max(0,p.fatigue+hours*(fieldRest?-6:off?(remote||ShelteredRest(p)?-8:-4):3));
            if(p.homeId==Current.id && p.joined && !p.team && p.Gap(Current.X,Current.Z)<17)
            {
                if(p.hunger>=50&&!DeferLocalMeal(p,remote))EatCommunityFood(p);
                if(p.thirst>=p.HydrationThreshold&&!DeferLocalWater(p,remote))DrinkCommunityWater(p);
            }
            bool hungry=p.hunger>=82 || p.thirst>=82;
            p.morale=Math.Max(0,Math.Min(100,p.morale+hours*(hungry?-5:p.hp<40?-2:(Current.Levels(Facility.Fence)>0?2:1)+RelationshipComfort(p,fieldRest))));
            if(p.hunger>=100 || p.thirst>=100)Injure(p,hours*6);
            p.hunger=Math.Min(100,p.hunger);p.thirst=Math.Min(100,p.thirst);
        }
        void ThreatClock(bool remote)
        {
            if(BabyMode)return;
            if(TickPhysicalRaid(Current,remote))return;
            if(Current.warning<=0)
            {
                if(day<Current.nextRaid || Current.heat<15 && minutes<1080)return;
                Current.warning=75+30*Current.Levels(Facility.Beacon);Milestone("Movement near "+Current.Name+" • rally guards");
                Sound?.Invoke("growl",Current.GateX,Current.GateZ);return;
            }
            Current.warning-=5;if(Current.warning>0)return;
            int strength=2+Math.Min(4,(int)(Current.heat/20));
            Current.heat=0;Current.nextRaid=day+2;
            foreach(var s in Current.sites)if(s.kind==Facility.Fence && s.Ready && strength>0)
            {
                int blocked=Math.Min(strength,Math.Min(s.rank,(int)Math.Ceiling(s.hp/30)));
                strength-=blocked;s.hp=Math.Max(0,s.hp-30*blocked);
            }
            if(!remote)
            {
                for(int i=0;i<strength && enemies.Count<500;i++)
                {
                    var e=new Infected(20000+day*10+i+Current.id*10000,Current.GateX+(Current==camp?3:i-2),Current.GateZ+(Current==camp?i-2:-3)){brute=i==0,raidHome=Current.id,tx=Current==camp?4.6f:Current.GateX,tz=Current.GateZ,memory=40,intent=Intent.Investigate};
                    if(!Free(e.x,e.z))
                    {
                        e.x=Current.GateX;e.z=Current.GateZ;
                        if(!Free(e.x,e.z))continue;
                    }
                    enemies.Add(e);
                }
                Milestone(strength>0?"Raid at the front door":"Palisade held");return;
            }
            foreach(var p in camp.people)if(p.homeId==Current.id && p.joined && !p.team && p.job==Duty.Guard && p.hp>30 && p.wear<100 && strength>0)
            {strength-=p.Skill(Duty.Guard);p.wear=Math.Min(100,p.wear+5);PracticeDuty(p,Duty.Guard);Injure(p,8,true);}
            if(strength<=0){Milestone("The night watch held");return;}
            if(Current==camp){if(boards>0)boards--;else Open=true;}
            else
            {
                var gate=Current.house.Find(Fixture.Door);
                if(gate.state.boarded)gate.state.boarded=false;else gate.state.open=true;
                Changed(gate);Refresh(true);
            }
            Stores.Take(Item.Food);
            foreach(var p in camp.people)if(p.homeId==Current.id && p.joined && !p.team && p.hp>0){Injure(p,10*strength,true);break;}
            foreach(var s in Current.sites)if(s.Ready){ObserveGardenDroughtRemoval(Current,s);s.hp=Math.Max(0,s.hp-25*strength);s.crop=-1;break;}
            StorageSize();Milestone("Raid damage • "+Current.Name);
        }
        void CampMinutes(float minutesPassed,bool skipping)
        {
            if(!camp.claimed)return;
            try
            {
                TickBase(camp,minutesPassed,skipping);
                foreach(var b in outposts)TickBase(b,minutesPassed,skipping);
            }
            finally{simulation=null;}
            CommunityRequestCheck();CheckRaidRecovery();AutoReliefTick();
        }
        void TickBase(Settlement b,float minutesPassed,bool skipping)
        {
            simulation=b;
            Current.carry+=minutesPassed;
            const float hours=5f/60;
            while(Current.carry>=5)
            {
                Current.carry-=5;Production(hours);
                bool remote=skipping || level!=0 || Range(b.X,b.Z)>23;
                foreach(var p in camp.people)if(p.Active && p.homeId==b.id)
                {
                    Needs(p,hours,remote);
                    if(p.hp>0 && p.joined && !p.team && p.Gap(Current.X,Current.Z)<18 && (skipping || level!=0 || Range(p.x,p.z)>33))DutyStep(p,5,true);
                }
                ScanGuardWatch(b,remote);ThreatClock(remote);CommunityShortageTick(b,5);
            }
        }
    }
}
