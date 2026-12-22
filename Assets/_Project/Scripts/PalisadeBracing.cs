using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const float PalisadeWeatherExposure=360;
        bool CrewRepairNeeded(Installation s)=>s.hp<s.MaxHealth&&
            (s.kind!=Facility.Fence||s.weatherDamage>=8||s.MaxHealth-s.hp>s.weatherDamage+.01f);
        void WeatherPalisade(Installation s,float hours)
        {
            // Modest, delayed maintenance only on real completed exposed
            // timber. No collapse or raid loss is invented by the weather.
            if(day<14||s.kind!=Facility.Fence||!s.Ready||!Raining||hours<=0||Current.physicalRaid||
                SoundRoofed(s.X,s.Z,0)||Current.house?.Contains(s.X,s.Z)==true)return;
            float threshold=PalisadeWeatherExposure*(s.braced?2:1);
            s.weatherMinutes+=hours*60*(1+.5f*CountySeasons.ColdLoad(CalendarDay(day)));
            while(s.weatherMinutes>=threshold)
            {
                s.weatherMinutes-=threshold;
                float wear=Math.Min(2,Math.Min(Math.Max(0,s.hp-30),Math.Max(0,s.MaxHealth*.3f-s.weatherDamage)));
                if(wear<=0)continue;
                s.hp-=wear;s.weatherDamage+=wear;
            }
        }
        void RestorePalisadeWeather()
        {
            void Check(Settlement c)
            {
                foreach(var s in c.sites)
                {
                    if(s.kind!=Facility.Garden||s.crop<0||s.crop==3||s.Stage!=5)s.ripeMinutes=0;
                    else s.ripeMinutes=float.IsNaN(s.ripeMinutes)?0:Math.Clamp(s.ripeMinutes,0,Installation.HarvestAgeCap);
                    if(s.kind!=Facility.Fence){s.weatherMinutes=s.weatherDamage=0;continue;}
                    float threshold=PalisadeWeatherExposure*(s.braced?2:1);
                    s.weatherMinutes=float.IsNaN(s.weatherMinutes)?0:Math.Clamp(s.weatherMinutes,0,threshold-.01f);
                    s.weatherDamage=float.IsNaN(s.weatherDamage)?0:Math.Clamp(s.weatherDamage,0,Math.Max(0,Math.Min(s.MaxHealth*.3f,s.MaxHealth-s.hp)));
                }
            }
            Check(camp);foreach(var b in outposts)Check(b);
        }
        public const int BraceWood=2,BraceScrap=1,BraceMinutes=20,BraceIntegrity=40;
        public const string BraceAction="Brace palisade";
        public string CheckBrace(Installation s)
        {
            if(s==null||s.kind!=Facility.Fence||!Current.claimed||!Current.sites.Contains(s))return "Choose a completed palisade";
            if(s.braced)return "Already cross-braced";
            if(!s.Ready||s.hp<s.MaxHealth)return "Repair the palisade fully first";
            if(!AtCamp||Combat||driver!=0||boarding!=0||WalkingStairs||HandsBusy||PhysicalRaidActive(Current)||
                enemies.Exists(e=>e.hp>0&&e.level==0&&!e.zooHealthy&&Range(e.x,e.z)<5))
                return "Return to a safe camp";
            var b=s.Bounds;
            if(Range(s.X,s.Z)>2.6f||b.Overlaps(X,Z))return "Stand beside the actual palisade";
            // The existing fully reserved construction footprint must not be
            // treated as a new opening. Check a point just outside its nearest
            // face, rejecting work through other structures or solid walls.
            float a=Math.Clamp(X,b.x-b.w*.5f-.12f,b.x+b.w*.5f+.12f);
            float z=Math.Clamp(Z,b.z-b.d*.5f-.12f,b.z+b.d*.5f+.12f);
            if(!Clear(X,Z,a,z,movement:true))return "Clear the approach to the palisade";
            if(Stock(Item.Wood)<BraceWood||Stock(Item.Parts)<BraceScrap)return "Need 2 planks and 1 scrap";
            return "";
        }
        public const string ReclaimAction="Reclaim structure";
        public const int ReclaimMinutes=10;
        public int ReclaimPlanks(Installation s)=>s!=null&&s.hp>=s.MaxHealth*.5f?1:0;
        public string CheckReclaim(Installation s)
        {
            // First allow only the two low-risk, individually replaceable
            // garden/palisade types. Never remove storage, water, mission
            // buildings or a real growing crop through this action.
            if(s==null||!Current.claimed||!Current.sites.Contains(s)||s.kind is not (Facility.Garden or Facility.Fence)||s.work>0)
                return "Choose a built raised bed or palisade";
            if(s.kind==Facility.Garden&&s.crop>=0)return "Harvest or clear the crop first";
            if(s.raidRecoveryPending)return "Finish the raid recovery first";
            if(!AtCamp||Combat||driver!=0||boarding!=0||WalkingStairs||HandsBusy||PhysicalRaidActive(Current)||
                enemies.Exists(e=>e.hp>0&&e.level==0&&!e.zooHealthy&&Range(e.x,e.z)<5))return "Return to a safe camp";
            if(camp.people.Exists(p=>p.joined&&p.hp>0&&p.homeId==Current.id&&(p.bay==s.bay||p.target==s)))
                return "Reassign the structure's workers first";
            var b=s.Bounds;
            if(Range(s.X,s.Z)>2.6f||b.Overlaps(X,Z))return "Stand beside the actual structure";
            if(camp.people.Exists(p=>p.hp>0&&p.level==0&&b.Overlaps(p.x,p.z))||drops.Exists(p=>b.Overlaps(p.X,p.Z)))
                return "Clear this area first";
            float a=Math.Clamp(X,b.x-b.w*.5f-.12f,b.x+b.w*.5f+.12f);
            float z=Math.Clamp(Z,b.z-b.d*.5f-.12f,b.z+b.d*.5f+.12f);
            if(!Clear(X,Z,a,z,movement:true))return "Clear the approach to the structure";
            if(ReclaimPlanks(s)>0)
            {
                if(Stores.Load+Pack.Weight[(int)Item.Wood]>Stores.limit)return "Free locker space";
                bool room=false;
                for(int i=0;i<Stores.counts.Length;i++)
                    if(Stores.counts[i]==0||Stores.ids[i]==(int)Item.Wood&&Stores.counts[i]<Pack.Stack(Item.Wood)){room=true;break;}
                if(!room)return "Free locker space";
            }
            return "";
        }
        public string ReclaimStructure(Installation s)
        {
            string problem=CheckReclaim(s);if(problem!="")return problem;
            int planks=ReclaimPlanks(s);
            if(planks>0&&!Stores.Add(Item.Wood,planks))return "Free locker space";
            Current.sites.Remove(s);Refresh(true);
            Noise(s.X,s.Z,11,"knock");Advance(ReclaimMinutes);
            return planks>0?"Structure reclaimed • 1 plank":"Wreck cleared • no reusable wood";
        }
        public string BracePalisade(Installation s)
        {
            string reason=CheckBrace(s);if(reason!="")return reason;
            Pay(Item.Wood,BraceWood);Pay(Item.Parts,BraceScrap);
            s.braced=true;s.hp+=BraceIntegrity;
            Noise(s.X,s.Z,12,"knock");Advance(BraceMinutes);
            // No separate XP or mission reward: this is a real optional
            // structural investment, not completion of the raid-repair appeal.
            return "Cross-bracing installed";
        }
    }
    public static class PalisadeWeatherChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Palisade weather: "+why);}
        static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Plant();}
        public static Expedition Built(out Installation fence)
        {
            var g=new Expedition{scares=false,silence=999,minutes=450};g.enemies.Clear();g.Refresh(true);g.Claim();g.Claim();g.camp.nextRaid=99;
            g.locker.Add(Item.Wood,6);g.locker.Add(Item.Parts,3);At(g,-2,-6);
            fence=new Installation{kind=Facility.Fence,bay=0};
            Need(g.CheckSite(fence)==""&&g.PlaceSite(fence).StartsWith("Materials committed"),"actual finite fence placement");
            g.Construct(fence,"Work");g.Construct(fence,"Work");Need(fence.Ready&&fence.hp==100,"actual original construction");
            At(g,-4.6f,-7);return g;
        }
        public static Expedition Aged(out Installation fence)
        {
            var g=Built(out fence);g.day=14;g.minutes=0;g.clockResidual=0;g.camp.nextRaid=999;g.scares=false;
            g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.health=100;g.enemies.Clear();
            g.Advance(2880);Need(fence.weatherDamage>0&&fence.hp<fence.MaxHealth,"actual two days rain wear");
            return g;
        }
        public static void Run()
        {
            var plain=Built(out var a);var reinforced=Built(out var b);var split=Built(out var c);
            Need(reinforced.BracePalisade(b)=="Cross-bracing installed","paid brace before actual exposure");
            foreach(var g in new[]{plain,reinforced,split})
            {
                g.day=14;g.minutes=0;g.clockResidual=0;g.camp.nextRaid=999;g.scares=false;
                g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.health=100;g.enemies.Clear();
            }
            plain.Advance(2880);reinforced.Advance(2880);for(int i=0;i<576;i++)split.Advance(5);
            Need(a.weatherDamage>0&&b.weatherDamage<a.weatherDamage&&a.hp==a.MaxHealth-a.weatherDamage&&b.hp==b.MaxHealth-b.weatherDamage,"real sustained rain and paid bracing reduce physical timber deterioration");
            Need(Math.Abs(a.hp-c.hp)<.001f&&Math.Abs(a.weatherMinutes-c.weatherMinutes)<.01f,"same actual elapsed exposure under long and short clocks");
            At(plain,-4.6f,-7);plain.locker.Add(Item.Parts);int scrap=plain.Stock(Item.Parts);
            Need(plain.Construct(a,"Repair")=="Repaired"&&a.hp==a.MaxHealth&&a.weatherDamage==0&&plain.Stock(Item.Parts)==scrap-1,"actual paid restoration removes weather damage without immediate rewear");
            var dry=Built(out var d);dry.day=1;dry.minutes=500;dry.camp.nextRaid=99;dry.Advance(150);
            Need(d.hp==100&&d.weatherDamage==0&&d.weatherMinutes==0,"early survival remains unchanged");
            dry.day=14;dry.minutes=60;dry.clockResidual=0;d.hp=31;d.weatherMinutes=Expedition.PalisadeWeatherExposure-1;
            Need(dry.Raining,"actual rainy day14 interval for floor guard");
            dry.Advance(15);Need(d.hp==30&&d.weatherDamage==1&&d.Ready,"weather alone cannot collapse genuine existing physical fence");
            var visiblyAged=Aged(out var visiblyWorn);visiblyAged.Advance(7*1440);
            Need(visiblyWorn.weatherDamage>=8&&CampConstructionAppearance.Look(visiblyWorn)==CampBuildLook.Worn,"actual long-term rain produces visible worn wood finish");
            var staffed=Built(out var staffedFence);var worker=staffed.camp.people[0];
            worker.joined=worker.seen=true;worker.hp=100;worker.homeId=0;worker.team=false;worker.job=Duty.Builder;worker.bay=staffedFence.bay;worker.x=-4.6f;worker.z=-7;
            staffedFence.hp=98;staffedFence.weatherDamage=2;int stored=staffed.locker.Count(Item.Parts);
            staffed.Advance(10);
            Need(staffedFence.hp==98&&staffed.locker.Count(Item.Parts)==stored,"crew saves scarce scrap on slight ordinary weather wear");
            staffedFence.hp=90;staffed.Advance(10);
            Need(staffedFence.hp==100&&staffedFence.weatherDamage==0&&staffed.locker.Count(Item.Parts)==stored-1,"crew still performs actual paid repair of other structural damage");


            Console.WriteLine("Palisade maintenance: actual delayed rain exposure, paid bracing/repair, equal elapsed clocks and early game protection passed");
        }
    }
}
