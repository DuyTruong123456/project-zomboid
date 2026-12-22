using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public float wetness, chill,playerGrime;
        public const string CleanClothesAction="Clean clothes • 1 L";
        public string GrimeState=>playerGrime<20?"Clean clothes":playerGrime<50?"Dusty clothes":playerGrime<80?"Dirty clothes":"Heavily soiled clothes";
        void GrimeFootstep(FootGround ground)
        {
            float add=ground is FootGround.Mud or FootGround.WetGrass?1.8f:ground==FootGround.Water?.55f:0;
            playerGrime=ValidPercent(playerGrime+add);
        }
        void GrimeBloodMark()=>playerGrime=ValidPercent(playerGrime+1.1f);
        public bool CleanClothesFixture(Fitting o)=>o?.house!=null&&o.kind is Fixture.Sink or Fixture.Shower or Fixture.Bath&&!o.state.removed&&!o.state.broken;
        public string CleanClothes(Fitting o)
        {
            if(!CleanClothesFixture(o)||health<=0||driver!=0||boarding!=0||WalkingStairs||HandsBusy||Combat||LocalCampDanger(4)||
                ByKey(o.house.id)!=o.house||!o.house.items.Contains(o)||o.house.Level!=level||!o.house.Contains(X,Z)||Range(o.X,o.Z)>1.95f||!o.house.Sight(X,Z,o.X,o.Z))return "Find a safe reachable wash fixture";
            if(playerGrime<20)return "Clothes are clean enough";
            if(!bag.Take(Item.Water))return "Need one clean water";
            Advance(8);if(health<=0)return "Cleaning interrupted";
            CleanGrime(65);Noise(o.X,o.Z,3,"splash");return "Clothes cleaned";
        }
        // A running shower is a real local timed action. Match the ordinary
        // wash-fixture geometry and reject unsafe/foreign uses. Passive Baby
        // infected remain harmless for this action without disabling other hazards.
        bool SafeShower(Fitting o)=>CleanClothesFixture(o)&&o.kind==Fixture.Shower&&health>0&&
            driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&
            ByKey(o.house.id)==o.house&&o.house.items.Contains(o)&&o.house.Level==level&&
            o.house.Contains(X,Z)&&Range(o.X,o.Z)<=1.95f&&o.house.Sight(X,Z,o.X,o.Z)&&
            !enemies.Exists(e=>e.hp>0&&!BabyPassive(e)&&!e.zooHealthy&&e.level==level&&Range(e.x,e.z)<4);
        public string TakeShower(Fitting o)
        {
            if(!SafeShower(o))return "Find a safe reachable wash fixture";
            if(!WaterTapCanWash(o))return RestrictedResidentialTap(o)?"No running water in this house":"Need running water";
            Advance(6);
            if(!SafeShower(o)||!WaterTapCanWash(o))return "Shower interrupted";
            fatigue=Math.Max(0,fatigue-15);CleanGrime(50);return "Shower finished";
        }
        public const string SalvageWasherClothAction="Recover trapped cloth";
        public const string MachineWashAction="Machine wash • 2 L";
        public static bool HouseholdWasher(Fitting o)=>o?.house!=null&&o.kind==Fixture.Washer&&
            o.label==null&&ResidentialIdentity.LayoutEligible(o.house);
        bool SafeWasher(Fitting o)=>HouseholdWasher(o)&&!o.state.removed&&!o.state.broken&&
            health>0&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&
            ByKey(o.house.id)==o.house&&o.house.items.Contains(o)&&o.house.Level==level&&
            o.house.Contains(X,Z)&&Range(o.X,o.Z)<=1.95f&&o.house.Sight(X,Z,o.X,o.Z)&&
            !enemies.Exists(e=>e.hp>0&&!BabyPassive(e)&&!e.zooHealthy&&e.level==level&&Range(e.x,e.z)<4);
        public string WasherInspect(Fitting o)=>HouseholdWasher(o)&&o.state.spent?"The drum is empty.":"A uniform is trapped behind the glass.";
        public string RecoverWasherCloth(Fitting o)
        {
            if(!SafeWasher(o))return "Find a safe reachable wash fixture";
            if(o.state.spent)return "The drum is empty.";
            // Actual finite abandoned garment already described by the
            // original washer. Nothing is generated if the action is unsafe,
            // storage is full, or this existing fixture was reclaimed earlier.
            if(!bag.Copy().Add(Item.Cloth))return "Pack full";
            Noise(o.X,o.Z,5,"rustle");Advance(3);
            if(!SafeWasher(o))return "Laundry interrupted";
            if(o.state.spent)return "The drum is empty.";
            if(!bag.Add(Item.Cloth))return "Pack full";
            o.state.spent=true;o.state.open=true;Changed(o);Refresh(true);return "Recovered one cloth";
        }
        public string MachineWash(Fitting o)
        {
            if(!SafeWasher(o))return "Find a safe reachable wash fixture";
            if(!o.state.spent)return "Clear the trapped cloth first";
            if(playerGrime<20)return "Clothes are clean enough";
            if(!o.house.Power)return "Need a powered washer";
            const int washMinutes=14;
            // Use the same real half-open utility interval as cooking. Warn
            // before consuming water if no existing source can finish a cycle.
            if(!ContinuousFixturePower(o,washMinutes))return "Power will fail before laundry finishes";
            double finish=UtilityNow+washMinutes;
            int feeder=ResidentialMains.Feeder(o.house.id);
            var generator=o.house.Find(Fixture.Generator);
            bool endsAtCut=o.house.Find(Fixture.Panel)?.state.on==true&&o.house.MainsAvailable&&
                Math.Abs(ResidentialMains.NextChange(feeder,UtilityNow)-finish)<.0001 ||
                generator?.state.on==true&&generator.state.fuel>0&&generator.state.expires>0&&
                Math.Abs(generator.state.expires+(generator.state.fuel-1)*180-finish)<.0001;
            // Use carried clean water even under finite household taps.
            // A more thorough wash takes longer and is noisier than hand
            // washing; actual consumed water is not refunded if interrupted.
            if(!bag.Take(Item.Water,2))return "Need two clean water";
            o.state.open=false;Changed(o);
            Noise(o.X,o.Z,10,"splash");Advance(washMinutes);
            // A cycle finishing on the exact scheduled off-edge used the
            // entire paid interval; never unfairly lose that completed wash.
            if(!SafeWasher(o)||!o.house.Power&&!endsAtCut)return "Laundry interrupted";
            CleanGrime(100);wetness=Math.Max(wetness,20);return "Machine wash complete";
        }
        public const string ClearWindowGlassAction="Clear sharp glass • 1 cloth";
        [NonSerialized] float sharpCrossingCooldown;
        // Original ordinary ground-floor windows only. Story sites, upper
        // level openings and intact/boarded passages retain their old rules.
        public static bool SharpWindow(Fitting o)=>o?.house!=null&&o.kind==Fixture.Window&&o.label==null&&
            o.house.Level==0&&ResidentialIdentity.LayoutEligible(o.house)&&FacadeConditionPlanner.Passage(o)&&
            o.state.broken&&!o.state.glassCleared&&!o.state.boarded&&!o.state.removed;
        bool SafeGlassAccess(Fitting o)=>SharpWindow(o)&&health>0&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&
            ByKey(o.house.id)==o.house&&o.house.items.Contains(o)&&level==o.house.Level&&Range(o.X,o.Z)<=1.8f&&
            Clear(X,Z,o.X,o.Z)&&!enemies.Exists(e=>e.hp>0&&!BabyPassive(e)&&!e.zooHealthy&&e.level==level&&Range(e.x,e.z)<4);
        public string ClearWindowGlass(Fitting o)
        {
            if(!SharpWindow(o))return "No sharp glass left";
            if(!SafeGlassAccess(o))return "Approach the broken window safely";
            if(!bag.Take(Item.Cloth))return "Need one cloth";
            Noise(o.X,o.Z,6,"glass");Advance(3);
            if(!SafeGlassAccess(o))return "Glass clearing interrupted";
            o.state.glassCleared=true;Changed(o);Refresh(true);return "Sharp glass cleared";
        }
        public static bool CrossesWindowPlane(Fitting o,float ax,float az,float bx,float bz)
        {
            if(!SharpWindow(o))return false;
            var bounds=o.Bounds;bool horizontal=bounds.w>bounds.d;
            float a=horizontal?az-o.Z:ax-o.X,b=horizontal?bz-o.Z:bx-o.X;
            if(!(a<0&&b>=0||a>0&&b<=0)||Math.Abs(a-b)<.000001f)return false;
            float t=a/(a-b),along=horizontal?ax+(bx-ax)*t-o.X:az+(bz-az)*t-o.Z;
            return Math.Abs(along)<(horizontal?bounds.w:bounds.d)*.5f-.12f;
        }
        void WindowRunContact(float ax,float az,bool fast,float dt)
        {
            sharpCrossingCooldown=Math.Max(0,sharpCrossingCooldown-dt);
            if(dt<=0||sharpCrossingCooldown>0||level!=0||Math.Abs(ax-X)+Math.Abs(az-Z)<.0001f)return;
            // A released sprint key does not instantly stop accepted physical
            // momentum. Only movement still faster than the ordinary 3.2 m/s
            // walking cap can carry an injury through the aperture without
            // active sprint input. Slow/coasted-down crossing remains safe.
            float dx=X-ax,dz=Z-az;
            if(!fast&&dx*dx+dz*dz<=3.35f*3.35f*dt*dt)return;
            foreach(var w in local)if(CrossesWindowPlane(w,ax,az,X,Z))
            {
                // Fictional small cut from actual accepted fast movement,
                // not a repeated stationary/blocked collision. Slow deliberate
                // crossing remains a viable choice without any free or forced item.
                float protection=GarmentProtection(2),amount=4+3*(1-protection);
                NormalizeWoundRegions();float before=woundLoad;
                woundLoad=Math.Min(100,woundLoad+amount);legWound+=woundLoad-before;NormalizeWoundRegions();dressing=0;
                health=Math.Max(0,health-2-2*(1-protection));
                if(protection<.65f)bleeding=Math.Min(3,bleeding+1);
                WearGarment(2,3);StressFromActualWound(amount);damageFlash=Math.Max(damageFlash,.18f);
                sharpCrossingCooldown=1;Noise(w.X,w.Z,7,"glass");Tell("Sharp glass cut your leg");break;
            }
        }
        void CleanGrime(float amount)
        {
            playerGrime=ValidPercent(playerGrime-amount);mudBootSteps=0;mudBootUntil=0;
        }
        // Original fictional exposure fatigue, distinct from infection and
        // ordinary chill. Existing saves start neutral; severe effects require
        // real sustained wet winter exposure rather than a single rainy step.
        public float exposureStrain,exposureCoughAt;
        public string ExposureState=>exposureStrain<20?"Clear":exposureStrain<45?"Exposure fatigue":exposureStrain<65?"Severe exposure fatigue":"Exposure cough";
        public float ExposureRecovery=>1-.08f*Math.Max(0,Math.Min(55,exposureStrain-45))/55;
        public string WetState=>wetness<15?"Dry":wetness<55?"Damp":"Soaked";
        public string ChillState=>chill<35?"Comfortable":chill<65?"Cold":"Shivering";
        public float WeatherRecovery=>(1-Math.Max(0,chill-25)*.0055f)*ExposureRecovery;

        public bool RainCover
        {
            get
            {
                if(driver!=0 || level!=0 || inside!=null || Home || Foxglove.Cover(X,Z))return true;
                // Only the physical tarp blocks rain, not the entire turnout.
                if(Math.Abs(X-Rainbreak.X)<2.18f && Math.Abs(Z-Rainbreak.Z)<5 && ByKey(Rainbreak.Lodge) is Parcel lodge)
                {
                    float dz=lodge.z-lodge.d-Z;
                    if(dz>.08f && dz<2.51f)return true;
                }
                return false;
            }
        }
        internal void RestoreWeather()
        {
            wetness=ValidPercent(wetness);chill=ValidPercent(chill);playerGrime=ValidPercent(playerGrime);exposureStrain=ValidPercent(exposureStrain);
            exposureCoughAt=float.IsNaN(exposureCoughAt)||exposureCoughAt<0?0:Math.Min(MealNow+90,exposureCoughAt);RestoreGarmentWear();
        }
        static float ValidPercent(float v)=>float.IsNaN(v)||v<0?0:Math.Min(100,v);

        bool HotHearth()
        {
            if(level!=0 || driver!=0 || wetness<.01f && chill<.01f)return false;
            if(FieldFireWarm)return true;
            bool Near(Settlement b)
            {
                if(!b.claimed || Range(b.X,b.Z)>18)return false;
                foreach(var s in b.sites)
                    if(s.kind==Facility.Hearth && s.Ready && s.processing>.02f && Range(s.X,s.Z)<=2.5f)return true;
                return false;
            }
            if(Near(camp))return true;
            foreach(var b in outposts)if(Near(b))return true;
            return false;
        }

        // Ordinary homes on the existing explicitly modeled residential
        // circuits have abstract electric heating. No invented portable heater
        // or fuel source: an actual closed room and working circuit matter.
        Parcel ClimateRoom()
        {
            if(driver!=0||boarding!=0)return null;
            if(Home&&level==0)return shelter;
            if(inside==null||inside==shelter)return null;
            var house=inside.below??inside;
            return ResidentialMains.Feeder(house.id)!=ResidentialMains.Unrestricted?house:null;
        }
        bool ClimateSealed(Parcel house)
        {
            if(house==shelter)return !Open;
            var door=house.Find(Fixture.Door);var window=house.Find(Fixture.Window);
            return door!=null&&!door.state.open&&!door.state.broken&&(window==null||!window.state.open&&!window.state.broken);
        }
        public string ColdRoomStatus
        {
            get
            {
                var h=ClimateRoom();
                if(h==null||CountySeasons.ColdLoad(CalendarDay(day))<.8f||HotHearth())return "";
                return !ClimateSealed(h)?"Drafty room":!h.Power?"Unheated room":"";
            }
        }
        void WeatherExposure(float amount)
        {
            if(amount<=0)return;
            bool cover=RainCover, wading=ShoreWading&&driver==0, hot=HotHearth();
            float cabin=VehicleRainIngress;
            var climateRoom=ClimateRoom();
            int climateFeeder=climateRoom==null?ResidentialMains.Unrestricted:ResidentialMains.Feeder(climateRoom.id);
            bool switched=climateRoom!=null&&ClimateSealed(climateRoom)&&climateRoom.Find(Fixture.Panel)?.state.on==true;

            // The weather schedule changes in 150-minute blocks; sampling at the start of
            // each short interval also works when resting over a weather or midnight boundary.
            double end=(day-1)*1440d+minutes+clockResidual;
            for(double t=end-amount;t<end-1e-6;)
            {
                double now=Math.Max(0,t),dayStart=Math.Floor(now/1440d)*1440d;
                int d=1+(int)(dayStart/1440d);
                float m=(float)(now-dayStart);int block=(int)((now-dayStart)/WeatherCalendar.BlockMinutes);
                // Land exactly on real rain and midnight boundaries even
                // during a long unclaimed-camp time skip.
                double boundary=dayStart+Math.Min(1440,(block+1)*WeatherCalendar.BlockMinutes);
                // The weather clock uses (day-1)*1440; residential utility
                // uses day*1440. Land on an actual feeder boundary exactly,
                // preserving the same result for sleep and minute slices.
                if(switched&&climateFeeder!=ResidentialMains.Unrestricted)
                    boundary=Math.Min(boundary,ResidentialMains.NextChange(climateFeeder,now+1440)-1440);
                float step=(float)Math.Min(5,Math.Min(end-t,Math.Max(.000001,boundary-t)));
                bool rain=WeatherCalendar.RainBlock(d,block,CalendarOffset), night=m<300 || m>=1140;
                float coat=GarmentProtection(1),boots=GarmentProtection(3);
                float ingress=rain?cabin:0;
                float wetRate=wading?1.28f-.42f*boots:rain&&!cover?.65f-.36f*coat:ingress>0?ingress*(.65f-.36f*coat)-.10f*(1-ingress):hot?-1.2f:cover?-.49f:night?-.095f:-.26f;
                float beforeWet=wetness,beforeChill=chill;
                wetness=ValidPercent(wetness+step*wetRate);
                float effect=.35f+wetness*.011f;
                float chillRate=hot?-.95f:ingress>0?(wetness>=35?effect*(1-.46f*coat)*ingress:0)-.46f*(1-ingress):cover&&!wading?-.46f:
                    wetness>=35 && (night || rain || wading)?effect*(1-.46f*coat)-(night?0:.20f):
                    -.24f;
                // Gradual cool-season outdoor chill, especially at night.
                // Warm shelters, intact vehicle roofs and coats retain their
                // existing protection. No freezing or new damage/route rule.
                if(!hot&&!cover&&driver==0)
                    chillRate+=CountySeasons.ColdLoad(CalendarDay(d))*(night?.42f:.20f)*(1-.55f*coat);
                if(!hot&&cover&&!wading&&climateFeeder!=ResidentialMains.Unrestricted&&CountySeasons.ColdLoad(CalendarDay(d))>=.8f&&
                    !(switched&&ResidentialMains.Available(climateFeeder,now+1440)))
                    chillRate+=.28f*CountySeasons.ColdLoad(CalendarDay(d))*(1-.4f*coat);
                chill=ValidPercent(chill+step*chillRate);
                ObserveSleep(step,beforeWet,beforeChill);
                if(CountySeasons.ColdLoad(CalendarDay(d))>=.5f&&wetness>=55&&chill>=65&&!hot)
                    exposureStrain=ValidPercent(exposureStrain+step*.17f*(cover?.45f:1));
                else if(hot||cover&&wetness<30&&chill<45)exposureStrain=ValidPercent(exposureStrain-step*.18f);
                else exposureStrain=ValidPercent(exposureStrain-step*.035f);
                if(chill>=70)fatigue=Math.Min(100,fatigue+step*(chill-65)*.0025f);
                GarmentWeatherWear(ingress>0?step*ingress:step,rain&&(!cover||ingress>0),wading);
                t+=step;
            }
        }
        void ExposureCough()
        {
            if(exposureStrain<65||MealNow<exposureCoughAt||health<=0||driver!=0||boarding!=0||WalkingStairs||climb>0)return;
            // Only a real unpaused on-foot simulation step can emit a cough.
            // Time skips never queue phantom sounds or multiple catch-up coughs.
            exposureCoughAt=MealNow+90;
            Noise(X,Z,3.8f,"coldCough");
            Tell("Cold exposure cough • infected may hear");
        }
        public string DryAtHearth(Installation s)
        {
            if(s==null || s.kind!=Facility.Hearth || !s.Ready || !Current.sites.Contains(s) ||
               !Current.claimed || !AtCamp || level!=0 || Combat)return "Return to a safe camp stove";
            if(wetness<15 && chill<35)return "Clothes are already dry";
            bool lit=s.processing>.02f;
            if(!lit && !Pay(Item.Wood,1))return "Need one plank to light the stove";
            Advance(WeatherCareMinutes);
            wetness=Math.Max(0,wetness-57);
            chill=Math.Max(0,chill-55);
            Sound?.Invoke("rustle",s.X,s.Z);
            return "Dried and warmed up";
        }
    }
}
