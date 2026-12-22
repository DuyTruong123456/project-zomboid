using System;
namespace Greywood
{
    public enum Item { Food,Water,Bandage,Wood,Ammo,Kit,Cloth,Parts,Herbs,Radio,Axe,Antiseptic,Knife,Spear,Hammer,Journal,Fuel,Coat,Rucksack,Helmet,Jeans,Boots,Belt,Torch,Ration,Cell,Fish,Apple,Venison,Rifle,RifleAmmo,SignalCharge,Berries }
    [Serializable]
    public sealed partial class Pack
    {
        public int[] ids=new int[12],counts=new int[12];
        public int limit=24;
        public int[] wear=new int[12];
        // Four independent perishable deadlines per slot (meals, fish, venison or apples). Zero is unknown/legacy
        // and deliberately stale, never refreshed by transfers or recooking.
        public float[] mealDeadlines=new float[48];
        public static bool Perishable(Item item)=>item is Item.Ration or Item.Fish or Item.Venison or Item.Apple or Item.Berries;
        public float PerishableDeadline(int slot)=>counts[slot]>0&&Perishable((Item)ids[slot])?mealDeadlines[slot*4]:0;
        public float LatestPerishableDeadline(int slot)=>counts[slot]>0&&Perishable((Item)ids[slot])?mealDeadlines[slot*4+counts[slot]-1]:0;
        public float MealDeadline(int slot)=>ids[slot]==(int)Item.Ration?PerishableDeadline(slot):0;
        public float FishDeadline(int slot)=>ids[slot]==(int)Item.Fish?PerishableDeadline(slot):0;
        public float VenisonDeadline(int slot)=>ids[slot]==(int)Item.Venison?PerishableDeadline(slot):0;
        public float AppleDeadline(int slot)=>ids[slot]==(int)Item.Apple?PerishableDeadline(slot):0;
        public const int PreservedMealLifetime=2160; // fictional game minutes, normal meals still 720
        public static float PerishableLifetime(Item item)=>item switch {Item.Fish=>Expedition.RawFishLifetime,Item.Venison=>Expedition.RawVenisonLifetime,Item.Apple=>Expedition.AppleLifetime,Item.Berries=>Expedition.BerryLifetime,Item.Ration=>PreservedMealLifetime,_=>720};
        public bool AddPerishable(Item item,float deadline,int n=1)=>Perishable(item)&&AddCore(item,n,ValidMealDeadline(deadline));
        public bool AddVenison(float deadline,int n=1)=>AddPerishable(Item.Venison,deadline,n);
        public bool AddApple(float deadline,int n=1)=>AddPerishable(Item.Apple,deadline,n);
        public bool AddFish(float deadline,int n=1)=>AddCore(Item.Fish,n,ValidMealDeadline(deadline));
        public int FreshFish(int slot,float now)=>ids[slot]==(int)Item.Fish?FreshPerishables(slot,now):0;
        public int FreshFishCount(float now)=>FreshPerishableCount(Item.Fish,now);
        public int FreshVenison(int slot,float now)=>ids[slot]==(int)Item.Venison?FreshPerishables(slot,now):0;
        public int FreshVenisonCount(float now)=>FreshPerishableCount(Item.Venison,now);
        public int FreshAppleCount(float now)=>FreshPerishableCount(Item.Apple,now);
        public int FreshPerishableCount(Item item,float now)
        {
            if(!Perishable(item))return 0;
            int count=0;for(int i=0;i<12;i++)if(ids[i]==(int)item)count+=FreshPerishables(i,now);return count;
        }
        int OldestPerishable(Item item)
        {
            int slot=-1;
            for(int i=0;i<12;i++)if(counts[i]>0&&ids[i]==(int)item&&(slot<0||PerishableDeadline(i)<PerishableDeadline(slot)))slot=i;
            return slot;
        }
        public bool TakeFreshFish(float minimumDeadline,int amount=1)=>TakeFreshPerishable(Item.Fish,minimumDeadline,amount);
        public bool TakeFreshVenison(float minimumDeadline,int amount=1)=>TakeFreshPerishable(Item.Venison,minimumDeadline,amount);
        public bool TakeFreshApple(float minimumDeadline,int slot=-1)=>TakeFreshPerishable(Item.Apple,minimumDeadline,1,slot);
        public bool TakeFreshPerishable(Item item,float minimumDeadline,int amount=1,int slot=-1)
        {
            if(!Perishable(item)||amount<=0||slot>=12)return false;
            int available=slot<0?FreshPerishableCount(item,minimumDeadline):ids[slot]==(int)item?FreshPerishables(slot,minimumDeadline):0;
            if(available<amount)return false;
            while(amount-->0)
            {
                int best=-1,index=-1;float deadline=float.PositiveInfinity;
                for(int i=0;i<12;i++)if((slot<0||slot==i)&&ids[i]==(int)item)
                    for(int j=0;j<counts[i];j++)
                    {
                        float d=mealDeadlines[i*4+j];
                        if(d>minimumDeadline&&d<deadline){best=i;index=j;deadline=d;}
                    }
                // Remove this individual fresh perishable, leaving older ones intact.
                int offset=best*4+index;
                Array.Copy(mealDeadlines,offset+1,mealDeadlines,offset,counts[best]-index-1);
                mealDeadlines[best*4+--counts[best]]=0;
            }
            return true;
        }
        public bool HasMealDeadline(float deadline)
        {
            for(int i=0;i<12;i++)if(ids[i]==(int)Item.Ration)
                for(int j=0;j<counts[i];j++)if(Math.Abs(mealDeadlines[i*4+j]-deadline)<.01f)return true;
            return false;
        }
        public bool MealFresh(int slot,float now)=>MealDeadline(slot)>now;
        public int OldestMealSlot()
        {
            return OldestPerishable(Item.Ration);
        }
        public int FreshMeals(int slot,float now)
        {
            return ids[slot]==(int)Item.Ration?FreshPerishables(slot,now):0;
        }
        public int FreshPerishables(int slot,float now)
        {
            if(!Perishable((Item)ids[slot]))return 0;
            int fresh=0;for(int i=0;i<counts[slot];i++)if(mealDeadlines[slot*4+i]>now)fresh++;
            return fresh;
        }
        void ClearMealSlot(int slot)=>Array.Clear(mealDeadlines,slot*4,4);
        void SortMeals(int slot)=>Array.Sort(mealDeadlines,slot*4,counts[slot]);
        // Powered cold storage halves the aging rate of unexpired individual units.
        // Stop extending at the exact time the item would expire if left chilled.
        // No new life is granted when a stale unit is inserted or power returns.
        public void ChillPerishables(float start,float elapsed)
        {
            if(!(elapsed>0))return;
            for(int i=0;i<12;i++)
            {
                if(!Perishable((Item)ids[i]))continue;
                for(int j=0;j<counts[i];j++)
                {
                    int index=i*4+j;
                    float remaining=mealDeadlines[index]-start;
                    if(remaining>0)mealDeadlines[index]+=Math.Min(elapsed*.5f,remaining);
                }
            }
        }
        public Pack Copy()=>new Pack{limit=limit,ids=(int[])ids.Clone(),counts=(int[])counts.Clone(),wear=(int[])wear.Clone(),mealDeadlines=(float[])mealDeadlines.Clone()};
        public void Apply(Pack source){ids=source.ids;counts=source.counts;wear=source.wear;mealDeadlines=source.mealDeadlines;}
        public bool AddMeal(float deadline,int n=1)=>AddCore(Item.Ration,n,ValidMealDeadline(deadline));
        static float ValidMealDeadline(float value)=>value>0&&!float.IsInfinity(value)&&!float.IsNaN(value)?value:0;
        public bool RemoveAt(int slot,int amount=1)
        {
            if((uint)slot>=12||amount<=0||counts[slot]<amount)return false;
            if(Perishable((Item)ids[slot]))
            {
                Array.Copy(mealDeadlines,slot*4+amount,mealDeadlines,slot*4,counts[slot]-amount);
                Array.Clear(mealDeadlines,slot*4+counts[slot]-amount,amount);
            }
            counts[slot]-=amount;
            return true;
        }
        public bool TransferOne(Pack to,int slot)
        {
            if(to==null||to==this||(uint)slot>=12||counts[slot]==0)return false;
            var item=(Item)ids[slot];
            if(!(Perishable(item)?to.AddPerishable(item,PerishableDeadline(slot)):to.Insert(item,wear[slot])))return false;
            return RemoveAt(slot);
        }
        public int TransferStack(Pack to,int slot)
        {
            if(to==null||to==this||(uint)slot>=12)return 0;
            int total=counts[slot],moved=0;
            // Each existing atomic one-unit transfer preserves age and wear.
            // Capacity failure ends the loop without removing remaining items.
            while(moved<total&&TransferOne(to,slot))moved++;
            return moved;
        }
        // Timed recipe staging validates capacity before any inputs are spent;
        // anchor only the newly staged serving to the actual completion clock.
        public void AnchorPreservedServing(float planned,float finished)
        {
            if(planned==finished)return;
            for(int i=0;i<12;i++)if(ids[i]==(int)Item.Ration)
                for(int j=counts[i]-1;j>=0;j--)if(mealDeadlines[i*4+j]==planned)
                {mealDeadlines[i*4+j]=finished;SortMeals(i);return;}
        }
        public void RestoreMealDeadlines(float now)
        {
            if(mealDeadlines==null||mealDeadlines.Length!=48)mealDeadlines=new float[48];
            for(int i=0;i<12;i++)
            {
                int n=Perishable((Item)ids[i])?counts[i]:0;
                for(int j=0;j<4;j++)
                {
                    float value=mealDeadlines[i*4+j];
                    float max=now+PerishableLifetime((Item)ids[i]);
                    // Rounded game minutes and JSON floats may differ by an
                    // ULP. Clamp that tiny excess rather than spoiling a real
                    // full-fresh serving on save/load; larger invalid values
                    // remain stale and can never gain freshness.
                    float tolerance=Math.Max(.001f,Math.Abs(max)*1.2e-7f);
                    mealDeadlines[i*4+j]=j<n&&value>0&&value<=max+tolerance?Math.Min(value,max):0;
                }
                if(n>0)SortMeals(i);
            }
        }
        public static int Gear(Item i)=>i switch {
            Item.Helmet=>0,Item.Coat=>1,Item.Jeans=>2,Item.Boots=>3,Item.Rucksack=>4,
            Item.Axe or Item.Spear or Item.Knife or Item.Hammer=>5,Item.Belt=>7,Item.Torch=>8,_=>-1};
        public bool Insert(Item item,int used)
        {
            if(Gear(item)<0) return Add(item);
            int slot=Array.IndexOf(counts,0);
            if(slot<0 || !Add(item)) return false;
            wear[slot]=used;return true;
        }
        public static readonly string[] Labels={"Beans","Water","Bandage","Plank","Rounds","Med kit","Cloth","Scrap","Herbs","Radio","Axe","Salve","Knife","Spear","Hammer","Book","Fuel","Coat","Trail pack","Helmet","Jeans","Boots","Belt","Torch","Meal","Battery","Raw fish","Apple","Raw venison","Rifle","Rifle rounds","Signal charge","Wild berries"};
        public static readonly int[] Weight={1,1,1,2,0,2,1,1,1,2,3,1,1,2,1,1,2,2,2,1,1,1,1,1,1,1,1,1,2,4,0,1,1};
        public static int Stack(Item item)=>item is Item.Ammo or Item.RifleAmmo?12:item is Item.Fish or Item.Venison or Item.SignalCharge?2:item==Item.Rifle || Gear(item)>=0?1:4;
        public int Load
        {
            get { int n=0; for(int i=0;i<12;i++) n+=Weight[ids[i]]*counts[i]; return n; }
        }
        public int Count(Item item)
        {
            int n=0;
            for(int i=0;i<12;i++) if(ids[i]==(int)item) n+=counts[i];
            return n;
        }
        public bool Add(Item item,int n=1)=>AddCore(item,n,0);
        bool AddCore(Item item,int n,float deadline)
        {
            if(n<=0 || Load+n*Weight[(int)item]>limit) return false;
            int room=0;
            for(int i=0;i<12;i++) if(counts[i]==0 || ids[i]==(int)item) room+=Stack(item)-counts[i];
            if(room<n) return false;
            for(int pass=0;pass<2;pass++)
            for(int i=0;i<12 && n>0;i++)
            {
                if(pass==0 ? counts[i]==0 || ids[i]!=(int)item : counts[i]!=0) continue;
                int amount=Math.Min(n,Stack(item)-counts[i]);
                if(counts[i]==0){wear[i]=0;ClearMealSlot(i);}
                ids[i]=(int)item;
                if(Perishable(item))for(int j=0;j<amount;j++)mealDeadlines[i*4+counts[i]+j]=deadline;
                counts[i]+=amount;n-=amount;
                if(Perishable(item))SortMeals(i);
            }
            return true;
        }
        public bool Take(Item item,int n=1)
        {
            if(n<=0 || Count(item)<n) return false;
            if(Perishable(item))
            {
                while(n-->0)RemoveAt(OldestPerishable(item));
                return true;
            }
            for(int i=0;i<12 && n>0;i++) if(ids[i]==(int)item)
            {
                int amount=Math.Min(n,counts[i]); counts[i]-=amount; n-=amount;
            }
            return true;
        }
        public void Move(int from,int to,bool split)
        {
            if(from==to || counts[from]==0) return;
            if(counts[to]>0 && (ids[to]!=ids[from] || Stack((Item)ids[from])==1))
            {
                if(split) return;
                (ids[to],ids[from])=(ids[from],ids[to]);
                (wear[to],wear[from])=(wear[from],wear[to]);
                (counts[to],counts[from])=(counts[from],counts[to]);
                for(int j=0;j<4;j++)(mealDeadlines[to*4+j],mealDeadlines[from*4+j])=(mealDeadlines[from*4+j],mealDeadlines[to*4+j]);
                return;
            }
            int amount=Math.Min(split?(counts[from]+1)/2:counts[from],Stack((Item)ids[from])-counts[to]);
            if(amount<=0)return;
            if(counts[to]==0)ClearMealSlot(to);
            wear[to]=wear[from];ids[to]=ids[from];
            if(Perishable((Item)ids[from]))Array.Copy(mealDeadlines,from*4,mealDeadlines,to*4+counts[to],amount);
            counts[to]+=amount;RemoveAt(from,amount);
            if(Perishable((Item)ids[to]))SortMeals(to);
        }
        public bool Valid()
        {
            if(wear==null || wear.Length!=12 || ids==null || counts==null || ids.Length!=12 || counts.Length!=12) return false;
            for(int i=0;i<12;i++)
                if(wear[i]<0 || wear[i]>100 || ids[i]<0 || ids[i]>=Labels.Length || counts[i]<0 || counts[i]>Stack((Item)ids[i])) return false;
            return Load<=limit;
        }
    }

    public sealed partial class Expedition
    {
        public Pack bag=new Pack(),locker=new Pack{limit=90};
        public float hunger=32,thirst=37,fatigue=22,minutes=16*60,footTimer;
        // Fictional, temporary stomach upset from known long-expired cooked
        // food. It is not the wound/infection system or real medical advice.
        public float mealUpset;
        public const float MealUpsetCap=80,MealUpsetDecay=.15f,KnownStaleRiskMinutes=30;
        public bool MealUpsetRisk(Pack pack,int slot)=>pack!=null&&slot>=0&&slot<12&&pack.ids[slot]==(int)Item.Ration&&
            pack.counts[slot]>0&&pack.MealDeadline(slot)>0&&MealNow-pack.MealDeadline(slot)>=KnownStaleRiskMinutes;
        bool AddMealUpset(float deadline)
        {
            float age=MealNow-deadline;
            if(!(deadline>0)||age<KnownStaleRiskMinutes)return false;
            mealUpset=Math.Min(MealUpsetCap,mealUpset+Math.Min(32,4+(age-KnownStaleRiskMinutes)*.05f));
            return true;
        }
        void MealUpsetClock(float amount)
        {
            if(amount<=0||mealUpset<=0)return;
            // Integrate a linear decline over the actual elapsed time. Same
            // result from an ordinary step or sleep/clock advance; no direct
            // damage, no randomness, no fictitious food from empty stacks.
            float time=Math.Min(amount,mealUpset/MealUpsetDecay);
            float next=Math.Max(0,mealUpset-time*MealUpsetDecay);
            float area=(mealUpset+next)*.5f*time;
            if(!BabyMode)thirst=Math.Min(100,thirst+area*.003f);
            fatigue=Math.Min(100,fatigue+area*.001f);
            mealUpset=next;
        }
        internal void RestoreMealUpset()=>mealUpset=float.IsNaN(mealUpset)||mealUpset<0?0:Math.Min(MealUpsetCap,mealUpset);

        public int day=1;
        public const double DaySeconds=600;
        public double clockResidual;
        public float hungerPerHour=2.5f,thirstPerHour=3.6f,fatiguePerHour=2.4f;
        public void TickClock(double seconds)
        {
            if(seconds<=0 || health<=0)return;
            TickScrap(seconds);TickSkillPointNotice(seconds);AdvanceMinutes(seconds*(1440/DaySeconds));TickRadioLure();
        }
        public bool hardcore,flashlight;
        public string notice="";
        public float noticeTime;
        public void Tell(string text) { notice=text; noticeTime=3.5f; }
        public void Advance(float amount)=>AdvanceMinutes(amount);
        void AdvanceMinutes(double amount)
        {
            if(camp.claimed && amount>5)
            {
                while(amount>0){double part=Math.Min(5,amount);AdvanceSlice(part,true);amount-=part;}
                return;
            }
            AdvanceSlice(amount,false);
        }
        void AdvanceSlice(double delta,bool skipping)
        {
            MaintainBabyNeeds();float stressHealthAtStart=health;
            ColdStorageClock(delta);VehicleGlassFrostClock(delta);VehicleBodyWeatherClock(delta);
            int henFromDay=day;double henFromMinute=minutes+clockResidual;
            double exact=minutes+clockResidual+delta;
            // Round only the midnight boundary, before day-dependent effects run.
            while(exact>=1440-1e-8){exact=Math.Max(0,exact-1440);day++;}
            minutes=Math.Min(1439.99988f,(float)exact);
            clockResidual=exact-minutes;
            float amount=(float)delta;
            ExpireRadioLure();AgeBloodTraces(amount);AgeMudTracks(amount);
            foreach(var c in changes)
                if(c.expires>0 && c.on && day*1440+minutes>=c.expires)
                {
                    int used=1+(int)((day*1440+minutes-c.expires)/180);
                    c.fuel=Math.Max(0,c.fuel-used);
                    c.on=c.fuel>0;c.expires=c.on?c.expires+used*180:0;
                }
            Heat(amount);FieldFireClock(amount);MerchantClock(amount);CordonExposure(amount);WeatherExposure(amount);PondClock(amount);WoundClock(amount);ResidentTraumaClock(amount);MotorTime(amount);WaterGridClock(amount);MercyClinicClock(amount);CampMinutes(amount,skipping);MedicalAppealTick(amount);PumpBlackoutAfterClock();CourierClock(amount,skipping);RegionalClock(amount,skipping);HikerClock(amount);WildlifeClock();HenClock(amount,henFromDay,henFromMinute);ShorelineStationClock();RecoveryClock(amount);RainMissionTick();CheckReadingCorner(false);CheckResponseEngine(false);CheckPrisonReview(false);CheckLinhGarden(false);CheckIrisAudit(false);CheckIrisDispatch(false);CheckMarcusWatch();
            MealUpsetClock(amount);
            if(!BabyMode)
            {
                hunger=Math.Min(100,hunger+pressure*amount*hungerPerHour/60);
                thirst=Math.Min(100,thirst+pressure*amount*thirstPerHour/60);
            }
            else MaintainBabyNeeds();
            fatigue=Math.Min(100,fatigue+amount*fatiguePerHour/60);
            health=Math.Max(0,health-amount*(bleeding*.14f+(hunger>=100?.08f:0)+(thirst>=100?.15f:0)));
            ThreatStressClock(amount,stressHealthAtStart);PopulationRenewalClock();
        }
        public float MealNow=>day*1440+minutes;
        public string MealStatus(Pack pack,int slot)
        {
            int fresh=pack.FreshPerishables(slot,MealNow);
            return fresh==0?"Stale":fresh==pack.counts[slot]?"Fresh":"Mixed freshness";
        }
        public void Consume(Item item,int selectedSlot=-1)
        {
            if(bag.Count(item)==0) { Tell("No "+Pack.Labels[(int)item]+" left"); return; }
            bool meaningfulCare=(item==Item.Bandage || item==Item.Antiseptic || item==Item.Kit) &&
                (bleeding>0 || woundLoad>=12 || health<=75);
            switch(item)
            {
                case Item.Ration:
                    int meal=selectedSlot>=0&&selectedSlot<12&&bag.ids[selectedSlot]==(int)Item.Ration&&bag.counts[selectedSlot]>0?selectedSlot:bag.OldestMealSlot();
                    hunger=Math.Max(0,hunger-(bag.MealFresh(meal,MealNow)?FreshMealHungerRelief:19));
                    float eatenDeadline=bag.MealDeadline(meal);
                    bool upset=AddMealUpset(eatenDeadline);
                    if(bag.RemoveAt(meal))RecordColdChainMealUse(eatenDeadline);
                    Tell(upset?"Stale meal • stomach upset":"Used Meal");return;
                case Item.Food: hunger=Math.Max(0,hunger-44); break;
                case Item.Water: thirst=Math.Max(0,thirst-55); break;
                case Item.Kit: bleeding=0; health=Math.Min(100,health+56); break;
                case Item.Bandage: bleeding=0; health=Math.Min(100,health+8); break;
                case Item.Antiseptic: bleeding=0; health=Math.Min(100,health+24); break;
                case Item.Fish:Tell("Cook fish before eating");return;
                case Item.Venison:Tell("Cook venison before eating");return;
                case Item.Apple:
                    int apple=selectedSlot>=0&&selectedSlot<12&&bag.ids[selectedSlot]==(int)Item.Apple&&bag.counts[selectedSlot]>0?selectedSlot:-1;
                    if(!bag.TakeFreshApple(MealNow,apple)){Tell("Apple spoiled • cannot eat");return;}
                    hunger=Math.Max(0,hunger-18);thirst=Math.Max(0,thirst-7);Tell("Used Apple");return;
                case Item.Berries:
                    int berry=selectedSlot>=0&&selectedSlot<12&&bag.ids[selectedSlot]==(int)Item.Berries&&bag.counts[selectedSlot]>0?selectedSlot:-1;
                    if(!bag.TakeFreshPerishable(Item.Berries,MealNow,1,berry)){Tell("Berries spoiled • cannot eat");return;}
                    hunger=Math.Max(0,hunger-12);thirst=Math.Max(0,thirst-4);Tell("Ate wild berries");return;
                default: Tell("Use at the shelter workbench"); return;
            }
            WoundCare(item);bag.Take(item);if(meaningfulCare)GainSkill(PlayerSkill.Care,1); Tell("Used "+Pack.Labels[(int)item]);
        }
        public void Reload()
        {
            if(RifleDrawn){int amount=Math.Min(RifleCapacity-rifleRounds,bag.Count(Item.RifleAmmo));if(amount>0 && bag.Take(Item.RifleAmmo,amount)){rifleRounds+=amount;weaponDelay=.7f;Tell("Rifle loaded");}else Tell(rifleRounds>=RifleCapacity?"Magazine full":"Out of spare rounds");return;}
            int n=Math.Min(6-rounds,bag.Count(Item.Ammo));
            if(n>0 && bag.Take(Item.Ammo,n)) { rounds+=n; weaponDelay=.7f; Tell("Pistol loaded"); }
            else Tell(rounds==6?"Magazine full":"Out of spare rounds");
        }
        void Metabolism(float dt,float magnitude,bool fast,bool crouch)
        {
            if(flashlight)
            {
                battery=Math.Max(0,battery-dt*(gear[8]>0?.22f:.34f));
                if(battery<=0){flashlight=false;Tell("Flashlight battery empty");}
            }
            noticeTime-=dt; footTimer=Math.Max(-dt,footTimer-dt);
        }
    }
}
