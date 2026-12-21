using System;
namespace Greywood
{
    [Flags] public enum RecoveryService { None=0,Water=1,Food=2,Medical=4,Radio=8,Power=16,Logistics=32,Alliance=64 }
    public readonly struct RecoveryStatus
    {
        public readonly int tier,bases,residents,threats,serviceCount;
        public readonly bool defended,secure;
        public readonly RecoveryService services;
        public RecoveryStatus(int tier,int bases,int residents,int threats,bool defended,bool secure,RecoveryService services)
        {
            this.tier=tier;this.bases=bases;this.residents=residents;this.threats=threats;this.defended=defended;this.secure=secure;this.services=services;
            int count=0;for(int i=0;i<7;i++)if(((int)services&(1<<i))!=0)count++;serviceCount=count;
        }
    }
    public sealed partial class Expedition
    {
        public int[] recoveryPeak=new int[9];
        public float recoveryCarry;
        public bool recoveryGoalAchieved;
        public const int RecoveryGoal=3;
        static readonly string[] RecoveryNames={"Unknown","Surveyed","Claimed","Sheltered","Rebuilding","Stabilized"};
        public string RecoveryLabel(int district)=>RecoveryNames[RecoveryDistrict(district).tier];
        public string RecoveryServiceText(RecoveryService services)
        {
            if(services==RecoveryService.None)return "No functioning services yet";
            string result="";
            foreach(RecoveryService s in new[]{RecoveryService.Water,RecoveryService.Food,RecoveryService.Medical,RecoveryService.Radio,RecoveryService.Power,RecoveryService.Logistics,RecoveryService.Alliance})
                if((services&s)!=0)result+=(result.Length==0?"":" • ")+s;
            return result;
        }
        RecoveryService ServicesAt(Settlement b)
        {
            Pack stores=CourierStore(b);RecoveryService result=0;
            bool Staff(Duty duty)=>camp.people.Exists(p=>p.joined&&!p.team&&!p.escort&&!p.courier.Active&&!p.ride.Active&&p.level==0&&p.homeId==b.id&&
                p.hp>=35&&p.job==duty&&p.Gap(b.X,b.Z)<18&&CareReason(p)==null);
            if((b.water>0||stores.Count(Item.Water)>0)&&(b.Levels(Facility.Filter)>0||b.Levels(Facility.Well)>0||b.Levels(Facility.Hearth)>0||WaterGridConnected(b)&&WaterGridReady))result|=RecoveryService.Water;
            if(stores.Count(Item.Food)+stores.Count(Item.Ration)+stores.FreshAppleCount(MealNow)>0&&
                (b.sites.Exists(s=>s.kind==Facility.Garden&&s.Ready&&s.crop>=0)||b.foodToday>0||b.Levels(Facility.Hearth)>0&&Staff(Duty.Cook)))result|=RecoveryService.Food;
            if(b.Levels(Facility.Infirmary)>0&&Staff(Duty.Medic)&&(stores.Count(Item.Bandage)>0||stores.Count(Item.Kit)>0))result|=RecoveryService.Medical;
            if(transmitted&&(b==camp||b.Levels(Facility.Beacon)>0))result|=RecoveryService.Radio;
            if(b.diesel>0&&b.Levels(Facility.Generator)>0)result|=RecoveryService.Power;
            if(b.courierDeliveries>0&&day-b.courierDeliveryDay<=2)result|=RecoveryService.Logistics;
            return result;
        }
        public RecoveryStatus RecoveryDistrict(int district)
        {
            if(district<0||district>8||!explored.Contains(district))return new RecoveryStatus(0,0,0,0,false,false,0);
            int bases=0,residents=0;bool secure=false,defended=false;RecoveryService services=0;
            void Visit(Settlement b)
            {
                if(!b.claimed||County.Zone(b.X,b.Z)!=district)return;
                bases++;
                int present=camp.people.FindAll(p=>p.joined&&!p.team&&!p.escort&&!p.courier.Active&&p.hp>0&&p.level==0&&p.homeId==b.id&&p.Gap(b.X,b.Z)<18).Count;
                residents+=present;
                bool gate=b==camp?!Open&&boards>0:b.house.Find(Fixture.Door)?.Solid==true;
                if(!gate||b.physicalRaid||b.warning>0||CourierThreat(b.X,b.Z,9))return;
                if(present==0)return;
                secure=true;
                if(camp.people.Exists(p=>p.joined&&!p.team&&!p.courier.Active&&p.homeId==b.id&&p.level==0&&p.hp>=35&&p.job==Duty.Guard&&
                    p.Gap(b.GateX,b.GateZ)<12&&CareReason(p)==null))defended=true;
                services|=ServicesAt(b);
            }
            Visit(camp);foreach(var b in outposts)Visit(b);
            if(secure&&traderReliefDone&&!traderDead&&County.Zone(OrchardTrade.X,OrchardTrade.Z)==district)services|=RecoveryService.Alliance;
            int count=0;for(int i=0;i<7;i++)if(((int)services&(1<<i))!=0)count++;
            int threats=DistrictOutdoorInfected(district);
            int tier=bases==0?1:!secure||residents==0?2:!defended||count<2?3:count<4||threats>2||districtNoise[district]>=18?4:5;
            return new RecoveryStatus(tier,bases,residents,threats,defended,secure,services);
        }
        public string RecoveryNext(int district)
        {
            var r=RecoveryDistrict(district);
            if(r.tier==0)return "Explore this sector to survey its conditions.";
            if(r.tier==1)return "Claim a clear property and secure its entrance.";
            if(r.tier==2)return r.residents==0?"Bring a resident here; a staffed shelter is essential.":"Close or repair the gate and clear nearby threats.";
            if(!r.defended)return "Assign a healthy guard to patrol an actual settlement gate.";
            if(r.serviceCount<4)
            {
                if((r.services&RecoveryService.Water)==0)return "Store clean water and restore a filter, stove, well or working water link.";
                if((r.services&RecoveryService.Food)==0)return "Maintain a garden or staffed kitchen with food stored locally.";
                if((r.services&RecoveryService.Radio)==0)return "Repair the transmitter and install a radio at this outpost.";
                if((r.services&RecoveryService.Medical)==0)return "Build an aid station, stock bandages and assign a medic.";
                if((r.services&RecoveryService.Power)==0)return "Build and fuel the local generator.";
                return "Send a real supply courier here to establish a recent delivery link.";
            }
            if(r.threats>2)return "Reduce the remaining ground-level infected through actual combat or lure them away.";
            if(districtNoise[district]>=18)return "Reduce regional noise and wait for the district to quiet down.";
            return "Maintain supplies, services and defense; recovery can be lost during an outbreak.";
        }
        public int StabilizedDistricts
        {
            get{int count=0;for(int i=0;i<9;i++)if(RecoveryDistrict(i).tier==5)count++;return count;}
        }
        void RecoveryClock(float elapsed)
        {
            if(!camp.claimed||elapsed<=0)return;
            recoveryCarry+=Math.Min(240,elapsed);if(recoveryCarry<20)return;recoveryCarry%=20;
            int stable=0;
            for(int i=0;i<9;i++)
            {
                int tier=RecoveryDistrict(i).tier;if(tier==5)stable++;
                if(tier<=recoveryPeak[i])continue;
                recoveryPeak[i]=tier;
                if(tier>=3)LogEntry("Regional recovery • "+County.Names[i]+" reached "+RecoveryNames[tier]);
            }
            if(!recoveryGoalAchieved&&stable>=RecoveryGoal&&Stage>=5)
            {
                recoveryGoalAchieved=true;Milestone("Greywood recovery milestone • three districts stabilized");
                LogEntry("The regional aid network is working. Keep its people safe as the world changes.");
            }
        }
        void RestoreRecovery()
        {
            if(recoveryPeak==null||recoveryPeak.Length!=9)recoveryPeak=new int[9];
            for(int i=0;i<9;i++)recoveryPeak[i]=Math.Max(0,Math.Min(5,recoveryPeak[i]));
            if(!(recoveryCarry>=0&&recoveryCarry<20))recoveryCarry=0;
            void Validate(Settlement b)
            {
                b.courierDeliveries=Math.Max(0,Math.Min(9999,b.courierDeliveries));
                if(b.courierDeliveryDay<0||b.courierDeliveryDay>day){b.courierDeliveryDay=0;b.courierDeliveries=0;}
            }
            Validate(camp);foreach(var b in outposts)Validate(b);
        }
    }
}
