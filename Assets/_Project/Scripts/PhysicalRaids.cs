using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Infected
    {
        // Settlement id plus one; zero means no physical siege assignment.
        public int raidAssignment;
    }
    public sealed partial class Expedition
    {
        public bool PhysicalRaidActive(Settlement b)=>b!=null&&b.physicalRaid;
        bool PhysicalRaidCandidate(Infected e,Settlement b)
        {
            return e.hp>0&&e.id>=1000&&e.id<2000&&e.level==0&&e.zooAnimal==0&&!e.Hidden&&!e.stair.Active&&!e.procession&&
                e.raidAssignment==0&&e.raidHome==0&&!e.regional.Active&&e.intent is Intent.Idle or Intent.Search&&
                Distance(e.x,e.z,b.GateX,b.GateZ)<48;
        }
        bool StartPhysicalRaid(Settlement b)
        {
            var candidates=enemies.FindAll(e=>PhysicalRaidCandidate(e,b));
            if(candidates.Count<2)return false;
            candidates.Sort((a,c)=>Distance(a.x,a.z,b.GateX,b.GateZ).CompareTo(Distance(c.x,c.z,b.GateX,b.GateZ)));
            MigrationObstacles();
            int size=Math.Min(4,2+(int)(b.heat/25));var accepted=new List<(Infected actor,float[] route)>();
            int attempted=0;
            foreach(var e in candidates)
            {
                if(attempted++>=7||accepted.Count>=size)break;
                float gx=b.GateX,gz=b.GateZ;
                // Spread the approach along the actual exterior gate approach
                // without creating additional actors at the player's feet.
                float lateral=(accepted.Count%2==0?-1:1)*(.45f+.20f*(accepted.Count/2));
                if(b==camp)gz+=lateral;else gx+=lateral;
                float[] route=MigrationClear(e.x,e.z,gx,gz)?new[]{e.x,e.z,gx,gz}:FineWorldPath(e.x,e.z,gx,gz);
                if(route==null||route.Length>54)continue;
                accepted.Add((e,route));
            }
            if(accepted.Count<2)return false;
            b.physicalRaid=true;b.waveStarted=day*1440+minutes;b.raidBreachTicks=0;
            b.heat=0;b.nextRaid=day+2;
            float far=0;
            foreach(var pair in accepted)
            {
                var e=pair.actor;e.raidAssignment=b.id+1;e.raidHome=b.id;
                e.regional.Begin(pair.route,County.Zone(b.GateX,b.GateZ));e.intent=Intent.Roam;
                e.tx=e.regional.X;e.tz=e.regional.Z;e.pathDelay=0;e.ResetSweep();
                far=Math.Max(far,Distance(e.x,e.z,b.GateX,b.GateZ));
            }
            b.warning=Math.Max(5,Math.Min(120,far*2.4f));
            Milestone("Real infected wave approaching "+b.Name+" • "+accepted.Count+" observed");
            return true;
        }
        void FinishPhysicalArrival(Infected e)
        {
            if(e.raidAssignment==0)return;
            var b=Base(e.raidAssignment-1);
            if(b==null||!b.physicalRaid||e.hp<=0||Distance(e.x,e.z,b.GateX,b.GateZ)>3)
            {
                e.raidAssignment=0;e.raidHome=0;return;
            }
            bool clear;
            if(level==0&&Range(e.x,e.z)<24)clear=Clear(e.x,e.z,b.GateX,b.GateZ,movement:true);
            else {MigrationObstacles();clear=MigrationClear(e.x,e.z,b.GateX,b.GateZ);}
            if(!clear){e.raidAssignment=0;e.raidHome=0;return;}
            e.intent=Intent.Investigate;e.memory=50;e.tx=b==camp?4.6f:b.X;e.tz=b==camp?0:b.Z;e.pathDelay=0;e.ResetSweep();
        }
        void EndPhysicalRaid(Settlement b)
        {
            foreach(var e in enemies)
                if(e.raidAssignment==b.id+1)
                {
                    e.raidAssignment=e.raidHome=0;EndRegional(e);
                    if(e.hp>0&&e.intent==Intent.Roam){e.intent=Intent.Idle;e.memory=0;}
                }
            b.physicalRaid=false;b.warning=0;b.raidBreachTicks=0;
        }
        void HitShelterBarrier(Settlement b,float damage)
        {
            if(Open)return;b.raidGateDamage+=damage;
            while(boards>0&&b.raidGateDamage>=30){boards--;b.raidGateDamage-=30;}
            if(boards==0&&b.raidGateDamage>=70){Open=true;b.raidGateDamage=0;Array.Clear(passable,0,Cells);Milestone("Infected breached the shelter entrance");}
        }
        bool HitRemoteGate(Settlement b,int damage)
        {
            if(b==camp){HitShelterBarrier(b,damage);return Open;}
            var gate=b.house.Find(Fixture.Door);if(gate==null)return false;var s=gate.state;
            if(!gate.Solid)return true;
            if(s.boarded)
            {
                s.barricadeIntegrity=Math.Max(0,s.barricadeIntegrity-damage);
                if(s.barricadeIntegrity==0)s.boarded=false;
            }
            else
            {
                s.condition=Math.Max(0,s.condition-damage);
                if(s.condition==0){s.broken=true;s.open=true;s.locked=false;}
            }
            Changed(gate);Refresh(true);return !gate.Solid;
        }
        void ResolveRemotePhysicalRaid(Settlement b,List<Infected> arrived)
        {
            // Existing attackers have real hit points; guards spend their labor
            // and weapon condition rather than reducing an imaginary raid count.
            foreach(var p in camp.people)
            {
                if(!p.joined||p.team||p.escort||p.courier.Active||p.homeId!=b.id||p.level!=0||p.job!=Duty.Guard||p.hp<30||
                    !p.armed||p.wear>=100||p.Gap(b.GateX,b.GateZ)>12||p.bleedRate>1.2f||p.woundSeverity>=65||p.hunger>=83||p.thirst>=83||p.fatigue>=85||p.morale<15)continue;
                Infected enemy=null;float best=9;
                foreach(var e in arrived)if(e.hp>0&&p.Gap(e.x,e.z)<best){enemy=e;best=p.Gap(e.x,e.z);}
                if(enemy==null)continue;
                enemy.hp-=16+7*p.Skill(Duty.Guard);p.wear=Math.Min(100,p.wear+4);PracticeDuty(p,Duty.Guard);
                if(enemy.hp<=0)enemy.intent=Intent.Dead;
                else if(best<3.2f)Injure(p,enemy.brute?12:6,true);
            }
            int strength=0;foreach(var e in arrived)if(e.hp>0)strength+=e.brute?22:10;
            if(strength==0)return;
            var fence=b.sites.Find(s=>s.kind==Facility.Fence&&s.Ready);
            if(fence!=null)
            {fence.hp=Math.Max(0,fence.hp-strength);return;}
            if(!HitRemoteGate(b,strength))return;
            b.raidBreachTicks++;
            if(!CourierStore(b).Take(Item.Food)&&b.water>0)b.water--;
            foreach(var p in camp.people)
                if(p.joined&&!p.team&&p.hp>0&&p.homeId==b.id&&p.Gap(b.GateX,b.GateZ)<7)
                {Injure(p,Math.Min(18,strength*.35f),true);break;}
            var site=b.sites.Find(s=>s.Ready&&Distance(s.X,s.Z,b.GateX,b.GateZ)<9);
            if(site!=null){site.hp=Math.Max(0,site.hp-strength*.45f);StorageSize();}
            if(b.raidBreachTicks==1)Milestone("Physical raiders breached "+b.Name+" • supplies lost");
        }
        bool TickPhysicalRaid(Settlement b,bool remote)
        {
            if(!b.physicalRaid)
            {
                // Legacy saves already mid-countdown retain their existing raid.
                // The deterministic non-scare mode retains its historical scripted
                // defense exercise, while default dynamic play uses finite actors.
                if(!scares||b.warning>0)return false;
                if(day<b.nextRaid||b.heat<15&&minutes<1080)return true;
                if(!StartPhysicalRaid(b)){b.nextRaid=day+1;b.heat*=.72f;}
                return true;
            }
            var arrived=new List<Infected>(4);int alive=0;float nearest=float.MaxValue;
            foreach(var e in enemies)
            {
                if(e.raidAssignment!=b.id+1||e.hp<=0)continue;
                alive++;float gap=Distance(e.x,e.z,b.GateX,b.GateZ);nearest=Math.Min(nearest,gap);
                if(!e.regional.Active&&(gap<3||b.house?.Contains(e.x,e.z)==true||b==camp&&Math.Abs(e.x)<4&&Math.Abs(e.z)<4))arrived.Add(e);
            }
            if(alive==0){Milestone("Physical wave stopped at "+b.Name);EndPhysicalRaid(b);return true;}
            b.warning=arrived.Count>0?0:Math.Max(5,Math.Min(120,nearest*2.4f));
            if(remote&&arrived.Count>0)ResolveRemotePhysicalRaid(b,arrived);
            if(b.raidBreachTicks>=3||day*1440+minutes-b.waveStarted>240)EndPhysicalRaid(b);
            return true;
        }
        void RestorePhysicalRaids()
        {
            foreach(var e in enemies)if(e.raidAssignment>0)
            {
                var b=Base(e.raidAssignment-1);
                if(b==null||!b.physicalRaid||e.hp<=0||e.level!=0||e.id<1000||e.id>=2000)
                {e.raidAssignment=e.raidHome=0;EndRegional(e);}
            }
            void Validate(Settlement b)
            {
                b.raidGateDamage=ValidPercent(b.raidGateDamage);
                if(!b.physicalRaid)return;
                if(!(b.waveStarted>=0&&b.waveStarted<=day*1440+minutes+1)||!enemies.Exists(e=>e.hp>0&&e.raidAssignment==b.id+1))
                {EndPhysicalRaid(b);return;}
                b.raidGateDamage=ValidPercent(b.raidGateDamage);b.raidBreachTicks=Math.Max(0,Math.Min(3,b.raidBreachTicks));
            }
            Validate(camp);foreach(var b in outposts)Validate(b);
        }
    }
}
