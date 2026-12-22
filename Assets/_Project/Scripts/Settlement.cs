using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum Facility { Garden,Collector,Hearth,Store,Bunk,Fence,Filter,Workshop,Infirmary,Well,Generator,Pump,Beacon }
    public readonly struct PlanCost
    {
        public readonly string name,use;
        public readonly int wood,scrap,time;
        public PlanCost(string name,int wood,int scrap,int time,string use)
        {this.name=name;this.wood=wood;this.scrap=scrap;this.time=time;this.use=use;}
        public static readonly PlanCost[] All={
            new("Raised bed",2,0,25,"Plant crops • upgrades increase yield"),
            new("Rain barrel",1,1,25,"Captures untreated rain • 8 L per level"),
            new("Field stove",1,1,20,"Boil water or cook meals with wood"),
            new("Supply chest",2,1,30,"Yard locker access • +24 kg per level"),
            new("Bunk",3,1,45,"Shelters one extra resident per level"),
            new("Palisade",2,0,20,"Intercepts raids • extra durability per level"),
            new("Sand filter",1,2,40,"Treats water without fire • wears out"),
            new("Workshop",3,2,50,"Reduce work time • repair tools"),
            new("Aid station",2,2,45,"Medics can treat wounded residents"),
            new("Shallow well",3,3,60,"Manual draw • outdoor water source"),
            new("Generator",2,4,55,"One fuel powers the pumps for 6 hours"),
            new("Water pump",2,3,50,"Pumps from a well • needs power"),
            new("Radio",1,3,45,"Scout for survivors and warn of raids earlier")};
    }
    public readonly struct Seed
    {
        public readonly string name;
        public readonly int hours,water,yield,soil;
        public Seed(string n,int h,int w,int y,int s){name=n;hours=h;water=w;yield=y;soil=s;}
        public static readonly Seed[] All={new("Potatoes",18,3,4,25),new("Carrots",12,4,3,30),new("Tomatoes",24,5,6,45),
            new("Herbs",9,3,2,20),new("Corn",32,4,7,50),new("Cabbage",21,4,5,35),new("Beans",16,3,3,15),new("Pumpkins",36,5,9,60)};
    }
    [Serializable] public sealed class Installation
    {
        public int bay,turn,rank=1,crop=-1,recipe;
        public Facility kind;
        public float hp=100,work,wet,soil=55,growth,dry,processing;
        public float weatherMinutes,weatherDamage,ripeMinutes,mulchMinutes;
        public PlanCost Plan=>PlanCost.All[(int)kind];
        public bool placed,raidRecoveryPending,raidRecoveryPaid,braced;
        public float worldX,worldZ;
        public float X=>placed?worldX:-6-bay%3*2.5f;
        public float Z=>placed?worldZ:-7+bay/3*2.8f;
        public bool Ready=>work<=0 && hp>0;
        public float MaxHealth=>100+50*(rank-1)+(braced&&kind==Facility.Fence?Expedition.BraceIntegrity:0);
        public int Stage=>crop<0?0:growth>=1?5:1+(int)(growth*4);
        public bool Mulched=>kind==Facility.Garden&&mulchMinutes>0;
        public const float HarvestGrace=2880,HarvestLate=5760,HarvestAgeCap=5765;
        public int HarvestLoss=>kind!=Facility.Garden||crop<0||crop==3||Stage!=5?0:ripeMinutes>=HarvestLate-.01f?2:ripeMinutes>=HarvestGrace-.01f?1:0;
        public int ProjectedYield(int selected)=>Math.Max(1,Seed.All[selected].yield+rank-1-HarvestLoss);
        public Block Bounds=>new Block(X,Z,turn%2==0?1.62f:1.14f,turn%2==0?1.14f:1.62f);
    }
    [Serializable] public sealed class Settlement
    {
        public int id;
        [NonSerialized] public Parcel house;
        public Pack stores=new Pack{limit=90};
        public float X=>house?.x??0;
        public float Z=>house?.z??0;
        public string Name=>house?.name??"Greywood";
        public float GateX=>house==null?5:X;
        public float GateZ=>house==null?0:Z-house.d-1.15f;
        public bool inspected,claimed;
        public int salvage,seeds,raw,jug,water,foodToday,waterToday,dayStamp,nextRaid=2,teamLimit=2;
        public float carry,heat,diesel,warning;
        public int watchCount,watchDirection=-1;
        public int courierDeliveries,courierDeliveryDay;
        public int communityTrust,communityFoodShort,communityWaterShort,communityCooldownUntil,communityLastAidDay;
        public bool physicalRaid,autoRelief;
        public float waveStarted,raidGateDamage;
        public int raidBreachTicks;
        public float watchAt,watchAlertAt;
        public List<Installation> sites=new();
        public List<Resident> people=Resident.Create();
        public Installation At(int bay)=>sites.Find(s=>s.bay==bay);
        public int Levels(Facility kind)
        {
            int n=0;foreach(var s in sites)if(s.Ready && s.kind==kind)n+=s.rank;return n;
        }
        public int Capacity=>2+Levels(Facility.Bunk);
        public int Tank=>6+8*Levels(Facility.Collector);
        public int Population=>people.FindAll(p=>p.joined && p.hp>0).Count;
        public bool Valid()
        {
            if(raw<0 || water<0 || seeds<0 || sites==null || people==null || sites.Count>18 || people.Count!=(id==0?Resident.Names.Length:0) || teamLimit<1 || teamLimit>2 || !(carry>=0 && carry<5.001f) || jug<0 || jug>4)return false;
            int seen=0;
            foreach(var s in sites)
            {
                if(s==null || s.turn<0 || s.turn>3 || !(Math.Abs(s.X-X)<=12 && Math.Abs(s.Z-Z)<=12) || s.bay<0 || s.bay>=18 || (seen&(1<<s.bay))!=0 || s.rank<1 || s.rank>3 || (uint)s.kind>=PlanCost.All.Length || s.crop< -1 || s.crop>=Seed.All.Length)return false;
                if(s.braced&&(s.kind!=Facility.Fence||s.work>0||!(s.hp>=0&&s.hp<=s.MaxHealth)))return false;
                if(!(s.mulchMinutes>=0&&s.mulchMinutes<=Expedition.GardenMulchLifetime)||s.kind!=Facility.Garden&&s.mulchMinutes>0)return false;
                seen|=1<<s.bay;
            }
            for(int i=0;i<people.Count;i++)if(people[i]==null || people[i].id!=i || (uint)people[i].job>8 || (uint)people[i].order>7 || (uint)people[i].seed>=Seed.All.Length || people[i].level<0 || !(Math.Abs(people[i].x)<=County.Edge && Math.Abs(people[i].z)<=County.Edge))return false;
            return true;
        }
    }
    public sealed partial class Expedition
    {
        public Settlement camp=new();
        public bool AtSpout=>level==0 && Range(0,-6)<2;
        public static readonly (float x,float z,string label)[] caches={(-2,-6,"Yard timber"),(5,-4,"Road crew"),(0,9,"Mill offcuts"),(0,-9,"Seed shed"),(11,-12,"Engine parts"),(-11,11,"Pump spares"),(-11,-11,"Ranger stores")};
        public int CacheNear()
        {
            if(level==0)for(int i=0;i<caches.Length;i++)if((camp.salvage&(1<<i))==0 && Range(caches[i].x,caches[i].z)<2)return i;
            return -1;
        }
        public int Stock(Item i)=>(simulation==null?bag.Count(i):0)+Stores.Count(i);
        bool Pay(Item item,int count)
        {
            if(count<=0)return true;
            if(Stock(item)<count)return false;
            int from=Math.Min(count,Stores.Count(item));
            if(from>0)Stores.Take(item,from);
            if(count>from)bag.Take(item,count-from);
            return true;
        }
        public string Claim()
        {
            if(!Home || level!=0)return "Inspect the starting house from inside";
            if(camp.claimed)return "Already claimed";
            if(!camp.inspected){camp.inspected=true;return "One entrance • west yard • south standpipe • two beds";}
            if(Open || Combat || enemies.Exists(e=>e.hp>0 && e.level==0 && Math.Abs(e.x)<4 && Math.Abs(e.z)<4))return "Close the door and clear nearby threats";
            camp.claimed=true;camp.nextRaid=day+1;
            LogEntry("Greywood house claimed");return "Claimed • collect supplies south of the house";
        }
        public string Salvage()
        {
            int i=CacheNear();if(i<0)return "Move closer to supplies";
            var (planks,parts,seeds)=CacheLoot(i);
            if(!CarryCache(bag,i))return "Make room for the whole load";
            camp.salvage|=1<<i;camp.seeds+=seeds;
            Noise(X,Z,8,"rustle");return $"+{planks} planks   +{parts} scrap   +{seeds} seeds";
        }
        [NonSerialized] Installation lastPlan;
        [NonSerialized] int planHome;
        [NonSerialized] bool reachable;
        bool CanApproach(Installation s)
        {
            // The planning screen pauses the world. Reuse the last flood until geometry changes.
            if(lastPlan!=null && planHome==Current.id && lastPlan.X==s.X && lastPlan.Z==s.Z && lastPlan.turn==s.turn)return reachable;
            lastPlan=new Installation{placed=true,worldX=s.X,worldZ=s.Z,turn=s.turn};planHome=Current.id;
            var guide=new Infected(-1,Current.GateX,Current.GateZ){tx=s.X,tz=s.Z};
            return reachable=Route(guide,s.Bounds);
        }
        public string CheckSite(Installation s)
        {
            if(!Current.claimed || !AtCamp || Combat)return "Return to a safe camp";
            if(s.bay<0 || s.bay>=18 || Current.At(s.bay)!=null || s.braced || s.turn<0 || s.turn>3 || (uint)s.kind>=PlanCost.All.Length)return "Choose a new building";
            string reason=CheckGround(s);if(reason!="")return reason;
            var b=s.Bounds;
            foreach(var o in obstacles)if(Math.Abs(o.x-b.x)<(o.w+b.w)/2+.14f && Math.Abs(o.z-b.z)<(o.d+b.d)/2+.14f)return "Obstructed";
            if(b.Overlaps(X,Z) || enemies.Exists(e=>e.hp>0 && e.level==0 && b.Overlaps(e.x,e.z)) || camp.people.Exists(p=>p.level==0 && b.Overlaps(p.x,p.z)) || drops.Exists(d=>b.Overlaps(d.X,d.Z)))return "Clear this area first";
            if(!CanApproach(s))return "No walking route from the entrance";
            if(Stock(Item.Wood)<s.Plan.wood || Stock(Item.Parts)<s.Plan.scrap)return "Need materials in pack or locker";
            return "";
        }
        public string PlaceSite(Installation s)
        {
            string reason=CheckSite(s);if(reason!="")return reason;
            Pay(Item.Wood,s.Plan.wood);Pay(Item.Parts,s.Plan.scrap);
            s.work=s.Plan.time;Current.sites.Add(s);ObserveMorganRefugeBunk(Current,s);Refresh(true);Noise(s.X,s.Z,10,"knock");
            return "Materials committed • work here or assign a builder";
        }
        void StorageSize()=>Stores.limit=Math.Max(Stores.Load,90+24*Current.Levels(Facility.Store));
        void Work(Installation s,float amount)
        {
            if(s.work<=0)return;
            s.work=Math.Max(0,s.work-amount*(1+.2f*Current.Levels(Facility.Workshop)));
            if(s.work==0){StorageSize();LogEntry(s.Plan.name+" completed");}
        }
        public string Construct(Installation s,string action)
        {
            if(action==BraceAction)return BracePalisade(s);
            if(action==ReclaimAction)return ReclaimStructure(s);
            if(!AtCamp || !Current.sites.Contains(s) || Combat)return "Return to a safe camp";
            if(action=="Work" && s.work>0)
            {
                float time=Math.Min(15,s.work/WorkshopMultiplier);Work(s,time*WorkshopMultiplier);
                bool finished=s.Ready;Noise(s.X,s.Z,13,"knock");Advance(time);
                if(finished)GainSkill(PlayerSkill.Workshop,2);
                return s.Ready?"Construction complete":"Worked "+time.ToString("0")+" min";
            }
            if(action=="Cancel" && s.work>0)
            {
                int n=(int)(s.Plan.wood*s.work/s.Plan.time*.5f);
                if(n>0 && !Stores.Add(Item.Wood,n))return "Free locker space";
                foreach(var p in camp.people)if(p.homeId==Current.id && p.bay==s.bay){p.bay=-1;p.target=null;p.task=0;}
                Current.sites.Remove(s);ObserveMorganRefugeCancelled(Current,s);Refresh(true);return "Cancelled • recovered "+n+" planks";
            }
            if(action=="Repair" && s.hp<s.MaxHealth)
            {
                if(!Pay(Item.Parts,1))return "Need scrap";
                bool restoredBunk=s.kind==Facility.Bunk&&s.hp<=0&&s.work<=0;
                float actualWeatherDamage=s.weatherDamage;s.hp=s.MaxHealth;s.weatherMinutes=s.weatherDamage=0;ObserveCalderWeatherRepair(Current,s,actualWeatherDamage);if(restoredBunk)ObserveMorganRefugeBunk(Current,s);RaidRecoveryPaidRepair(Current,s);StorageSize();Advance(10);GainSkill(PlayerSkill.Workshop,1);return "Repaired";
            }
            if(action=="Upgrade" && s.Ready && s.rank<3)
            {
                if(Stock(Item.Wood)<s.rank || !Pay(Item.Parts,1))return "Need planks and scrap";
                Pay(Item.Wood,s.rank);s.rank++;s.hp+=50;ObserveMorganRefugeBunk(Current,s);StorageSize();Advance(15*s.rank);GainSkill(PlayerSkill.Workshop,2);return "Upgraded";
            }
            return "Unavailable";
        }
        public string DrawWater()
        {
            if(!AtSpout || Combat)return "Use the standpipe south of the house";
            if(camp.jug==4)return "Jug full";
            camp.jug=4;Advance(4);Noise(X,Z,7,"rustle");return "Jug filled • untreated";
        }
        public string WaterAction(string action)
        {
            if(action=="Risk" && camp.jug>0){camp.jug--;thirst=Math.Max(0,thirst-25);health=Math.Max(0,health-12);return "Contaminated water • lost 12 health";}
            if(!Current.claimed || !AtCamp || Combat)return "Return to a safe camp";
            if(action=="Pour")
            {
                int n=Math.Min(camp.jug,Math.Max(0,Current.Tank-Current.raw));Current.raw+=n;camp.jug-=n;return "Poured "+n+" L";
            }
            if(action=="Drink" && Current.water>0){Current.water--;thirst=Math.Max(0,thirst-55);return "Drank 1 L";}
            if(action=="Bottle" && Current.water>0 && bag.Add(Item.Water)){Current.water--;return "Packed water";}
            if(action=="Deposit" && Current.water<Current.Tank && Pay(Item.Water,1)){Current.water++;return "Stored 1 L";}
            if(action=="Well" && Current.Levels(Facility.Well)>0 && Current.raw<Current.Tank){Current.raw=Math.Min(Current.Tank,Current.raw+3);Advance(8);return "Well water collected";}
            if(action=="Fuel" && Current.Levels(Facility.Generator)>0 && Pay(Item.Fuel,1)){Current.diesel+=360;PumpBlackoutFuelDelivered(Current);return "Generator fueled";}
            return "Check supplies, storage and equipment";
        }
        public string Process(Installation s,bool meal=false)
        {
            if(!Current.sites.Contains(s) || !s.Ready || s.processing>0 || !(s.kind==Facility.Hearth || s.kind==Facility.Filter))return "Station unavailable";
            if(meal)
            {
                if(s.kind!=Facility.Hearth || Current.water<1 || Stores.Count(Item.Food)<1 || !Pay(Item.Wood,1))return "Need food in locker, clean water and wood";
                Current.water--;Stores.Take(Item.Food);s.recipe=2;
            }
            else
            {
                if(Current.raw<2 || Current.water+2>Current.Tank)return "Need 2 L raw water and clean tank space";
                if(s.kind==Facility.Hearth && !Pay(Item.Wood,1))return "Need one plank";
                Current.raw-=2;s.recipe=1;
            }
            s.processing=15f/s.rank;if(meal)ObserveMorganLunchQueue(Current,s);return "Batch started";
        }
        public const string CompostAppleAction="Compost old apples";
        public const int CompostApples=2,CompostSoil=18,CompostMinutes=10;
        int StaleApples(Pack p)=>p.Count(Item.Apple)-p.FreshAppleCount(MealNow);
        public string CheckAppleCompost(Installation plot,Resident worker=null,bool remote=false)
        {
            if(plot==null||plot.kind!=Facility.Garden||!Current.sites.Contains(plot)||!plot.Ready)return "Prepare a garden first";
            if(plot.crop>=0)return "Compost only an empty garden bed";
            if(plot.soil>=100)return "Soil is already full";
            if(!ManualGardenPractice(plot,worker,remote)||HandsBusy||PhysicalRaidActive(Current))return "Stand beside a safe garden bed";
            // Same reserved footprint as manual construction. Stand outside
            // it and require an actual clear approach, not a menu-only grant.
            var b=plot.Bounds;if(b.Overlaps(X,Z))return "Stand beside a safe garden bed";
            float x=Math.Clamp(X,b.x-b.w*.5f-.12f,b.x+b.w*.5f+.12f),z=Math.Clamp(Z,b.z-b.d*.5f-.12f,b.z+b.d*.5f+.12f);
            if(!Clear(X,Z,x,z,movement:true))return "Clear the approach to the structure";
            return StaleApples(Stores)+StaleApples(bag)>=CompostApples?"":"Need 2 stale apples";
        }
        public string CompostOldApples(Installation plot,Resident worker=null,bool remote=false)
        {
            string why=CheckAppleCompost(plot,worker,remote);if(why!="")return why;
            int stored=Math.Min(CompostApples,StaleApples(Stores)),carried=CompostApples-stored;
            // Pack.Take removes individual oldest servings. The stale-count
            // preflight guarantees that a fresh apple can never be consumed.
            if(stored>0)Stores.Take(Item.Apple,stored);
            if(carried>0)bag.Take(Item.Apple,carried);
            plot.soil=Math.Min(100,plot.soil+CompostSoil);
            Noise(plot.X,plot.Z,3,"rustle");Advance(CompostMinutes);
            return "Old apples composted • soil restored";
        }
        public const string GardenMulchAction="Apply garden mulch";
        public const int GardenMulchCost=2,GardenMulchLifetime=2880,GardenMulchMinutes=8;
        public string CheckGardenMulch(Installation plot,Resident worker=null,bool remote=false)
        {
            if(plot==null||plot.kind!=Facility.Garden||!Current.sites.Contains(plot)||!plot.Ready)return "Prepare a garden first";
            if(plot.Mulched)return "Mulch is still effective";
            if(!ManualGardenPractice(plot,worker,remote)||HandsBusy||PhysicalRaidActive(Current))return "Stand beside a safe garden bed";
            var b=plot.Bounds;if(b.Overlaps(X,Z))return "Stand beside a safe garden bed";
            float x=Math.Clamp(X,b.x-b.w*.5f-.12f,b.x+b.w*.5f+.12f),z=Math.Clamp(Z,b.z-b.d*.5f-.12f,b.z+b.d*.5f+.12f);
            if(!Clear(X,Z,x,z,movement:true))return "Clear the approach to the structure";
            return Stock(Item.Herbs)>=GardenMulchCost?"":"Need 2 herbs for mulch";
        }
        public string ApplyGardenMulch(Installation plot,Resident worker=null,bool remote=false)
        {
            string why=CheckGardenMulch(plot,worker,remote);if(why!="")return why;
            if(!Pay(Item.Herbs,GardenMulchCost))return "Need 2 herbs for mulch";
            Noise(plot.X,plot.Z,3,"rustle");Advance(GardenMulchMinutes);
            plot.mulchMinutes=GardenMulchLifetime;
            return "Mulched • slower moisture loss";
        }
        // Age even empty/damaged beds, and prorate the reduction if the mulch
        // expires during a production period. Water uptake and crop yield are untouched.
        internal static float AgeGardenMulch(Installation plot,float hours)
        {
            if(!plot.Mulched||hours<=0)return 1;
            float elapsed=hours*60,protectedMinutes=Math.Min(elapsed,plot.mulchMinutes);
            plot.mulchMinutes=Math.Max(0,plot.mulchMinutes-elapsed);
            return 1-.30f*protectedMinutes/elapsed;
        }
        public string Tend(Installation s,int seed,string action,Resident worker=null,bool remote=false,bool automatic=false)
        {
            if(action==CompostAppleAction)return CompostOldApples(s,worker,remote);
            if(action==GardenMulchAction)return ApplyGardenMulch(s,worker,remote);
            if(!Current.sites.Contains(s) || (uint)seed>=Seed.All.Length || s.kind!=Facility.Garden || !s.Ready)return "Prepare a garden first";
            if(action=="Plant" && s.crop<0 && camp.seeds>0 && s.soil>=Seed.All[seed].soil)
            {camp.seeds--;s.crop=seed;s.growth=s.dry=s.ripeMinutes=0;LinhGardenPlant(Current,s,seed,worker,remote);if(ManualGardenPractice(s,worker,remote))GainGardeningPractice();return "Planted "+Seed.All[seed].name;}
            if(action=="Water" && s.wet<100 && (Current.raw>0 || Current.water>0))
            {if(Current.raw>0)Current.raw--;else Current.water--;s.wet=Math.Min(100,s.wet+65);ObserveGardenDroughtWater(Current,s,worker,remote,automatic);return "Watered • 1 L";}
            if(action=="Feed" && s.soil<100 && Pay(Item.Herbs,1)){s.soil=Math.Min(100,s.soil+45);return "Composted herbs";}
            if(action=="Harvest" && s.Stage==5)
            {
                int n=s.ProjectedYield(s.crop);
                if(!Stores.Add(s.crop==3?Item.Herbs:Item.Food,n))return "Free locker space";
                camp.seeds+=2;Current.foodToday+=s.crop==3?0:n;
                bool manual=ManualGardenPractice(s,worker,remote);
                int harvestedCrop=s.crop,harvestedLoss=s.HarvestLoss;s.soil=Math.Min(100,Math.Max(15,s.soil-(s.crop==6?-10:manual?GardeningSoilCost:12)));s.crop=-1;s.growth=s.ripeMinutes=0;
                LinhGardenHarvest(Current,s,harvestedCrop,n,worker,remote);ObserveMorganGardenHarvest(Current,harvestedCrop,n,harvestedLoss,manual);if(manual)GainGardeningPractice();return "Stored "+n+" • recovered two seeds";
            }
            return "Check soil, seed, water or growth";
        }
        void Production(float hours)
        {
            if(Current.dayStamp!=day){Current.dayStamp=day;Current.waterToday=Current.foodToday=0;}
            bool power=Current.diesel>0 && Current.Levels(Facility.Generator)>0;
            if(power){Current.diesel=Math.Max(0,Current.diesel-hours*60);Current.heat+=hours*2;}
            foreach(var s in Current.sites)
            {
                float moistureFactor=AgeGardenMulch(s,hours);
                if(!s.Ready)continue;
                WeatherPalisade(s,hours);
                if(s.kind==Facility.Collector && Raining || s.kind==Facility.Pump && power && Current.Levels(Facility.Well)>0)
                {
                    s.growth+=hours*s.rank*(s.kind==Facility.Pump?4:2);
                    while(s.growth>=1){s.growth--;if(Current.raw<Current.Tank)Current.raw++;}
                }
                if(s.processing>0 && (s.processing-=hours*60)<=.001f)
                {
                    if(s.recipe==1 && Current.water+2>Current.Tank || s.recipe==2 && !Stores.AddMeal(MealNow+720,2)){s.processing=.01f;continue;}
                    if(s.recipe==2)ObserveMorganLunchCooked(Current,s,MealNow+720);
                    if(s.recipe==1){Current.water+=2;Current.waterToday+=2;}
                    if(s.kind==Facility.Filter)s.hp=Math.Max(0,s.hp-8);
                    s.recipe=0;s.processing=0;
                }
                if(s.kind!=Facility.Garden || s.crop<0)continue;
                if(s.Stage==5)
                {
                    // Ripe food crops cannot wait forever, but a modest
                    // generous window preserves early/tutorial harvests.
                    if(s.crop!=3)s.ripeMinutes=Math.Min(Installation.HarvestAgeCap,s.ripeMinutes+hours*60);
                    continue;
                }
                s.ripeMinutes=0;
                var seed=Seed.All[s.crop];
                if(Raining)s.wet=Math.Min(100,s.wet+hours*24);
                if(s.rank==3 && s.wet<20 && Current.raw>0)Tend(s,0,"Water",automatic:true);
                if(s.wet>0)
                {
                    s.growth=Math.Min(1,s.growth+hours/seed.hours*(s.soil<seed.soil?.45f:1)*CountySeasons.GardenGrowthRate(CalendarDay(day),s.crop));
                    s.wet=Math.Max(0,s.wet-hours*seed.water*CountySeasons.GardenMoistureRate(CalendarDay(day))*moistureFactor);s.dry=0;
                    ObserveGardenDroughtGrowth(Current,s);
                }
                else if((s.dry+=hours)>24)
                {ObserveGardenDroughtDeath(Current,s);s.crop=-1;s.growth=s.ripeMinutes=0;LogEntry("A dry crop died");}
                DiscoverGardenDrought(Current,s);
            }
        }
    }
}
