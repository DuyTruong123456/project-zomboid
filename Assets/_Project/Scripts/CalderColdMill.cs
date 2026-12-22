using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int CalderMillTracking=32,CalderMillOpen=1,CalderMillFiled=2;
        const int CalderYard=81;
        public int calderMillStatus,calderMillEvidence;
        public float calderMillOpenedAt,calderMillNoteAt,calderMillBayAt,calderMillDressingAt,calderMillFiledAt;
        bool CalderMillEligible=>Origin==SurvivorOrigin.FireResponder&&PersonalStoryCompleted&&calderStationStatus is CalderStationShelter or CalderStationAccess;
        public bool CalderMillDiscovered=>CalderMillEligible&&calderMillStatus>0;
        public bool CalderMillActive=>CalderMillDiscovered&&calderMillStatus==CalderMillOpen;
        public int CalderMillRow=>EliWeatherRow+(EliWeatherDiscovered?1:0);
        Parcel CalderMillSite=>ByKey(CalderYard);
        Fitting CalderMillNote=>CalderMillSite?.Find(Fixture.Note);
        Fitting CalderMillCrate=>CalderMillSite?.items.Find(o=>o.kind==Fixture.Box);
        Fitting CalderMillBench=>CalderMillSite?.Find(Fixture.Workbench);
        // Heat already tracks the original fire and burn into the first crate.
        // Neither this mission nor its restore code can create a new fire.
        public bool CalderMillCold=>fires.Exists(b=>b.building==CalderYard&&b.charred)&&!fires.Exists(b=>b.building==CalderYard&&b.Active);
        bool CalderMillSafe=>CalderMillCold&&!LocalCampDanger(4)&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&CalderMillSite.Contains(e.x,e.z));
        bool CalderMillSpread=>CalderMillCrate?.state.condition==0||
            fires.Exists(b=>b.building==CalderYard&&Distance(b.x,b.z,-2.89f,12.83f)<.3f&&(b.age>0||b.charred));
        public bool CalderMillCanSurvey=>CalderMillActive&&calderMillNoteAt>0&&calderMillBayAt<=0&&CalderMillSafe&&CalderNear(CalderMillCrate);
        public bool CalderMillCanFile=>CalderMillActive&&calderMillDressingAt>0&&CalderMillSafe&&CalderNear(CalderMillNote);
        public string CalderMillLabel=>calderMillStatus==CalderMillFiled?
            calderMillEvidence==2?"Spread aftermath filed":"Contained aftermath filed":calderMillDressingAt>0?"RETURN":"Active";
        public string CalderMillObjective=>!CalderMillActive?CalderMillLabel:
            !CalderMillCold?"Wait for the timber yard fire to go out":
            calderMillNoteAt<=0?"Read the timber yard log":
            calderMillBayAt<=0?"Inspect the original storage bay":
            calderMillDressingAt<=0?"Make a field dressing at the mill workbench":"File the cold mill report at the timber yard log";
        public string CalderMillInstruction=>calderMillStatus switch{
            CalderMillFiled when calderMillEvidence==2=>"Calder recorded real evidence of spread into the storage bay, and made a dressing at the surviving mill workbench. Damaged stock was not replaced.",
            CalderMillFiled=>"Calder recorded a cold mill with no evidence of spread into the storage bay, and made a dressing at the surviving workbench. The report describes that visit, not permanent safety.",
            CalderMillOpen when !CalderMillCold=>"The original timber yard fire is still active. Wait outside while it burns down, or use the existing water carried in your jug or pack to douse it safely.",
            CalderMillOpen when calderMillBayAt<=0=>"When the yard is cold and clear, read the original entry note. Inspect the side storage bay by the first crate. An emptied or removed crate does not conceal the original fire evidence.",
            CalderMillOpen when calderMillDressingAt<=0=>"Use the crafting ledger's Field dressing recipe beside this mill's actual workbench. It consumes one cloth and makes an ordinary bandage; a dressing made elsewhere does not count.",
            CalderMillOpen=>"The cold yard, storage bay, and working bench are recorded. Return to the original timber yard note to file this historical report.",
            _=>"After filing the station readiness report, reopen the actual fire station dispatch log."};
        void ObserveCalderMillNote(Fitting o)
        {
            if(CalderMillEligible&&calderMillStatus==0&&o==CalderLog&&CalderNear(o))
            {calderMillStatus=CalderMillOpen;calderMillOpenedAt=MealNow;LogEntry("Calder reopened the dispatch for the cold mill");}
            if(CalderMillActive&&calderMillNoteAt<=0&&o==CalderMillNote&&CalderMillSafe&&CalderNear(o))
            {calderMillNoteAt=MealNow;LogEntry("Calder checked the cold timber yard log");}
        }
        public string InspectCalderMillBay()
        {
            if(!CalderMillCanSurvey)return "Reach the original storage bay safely";
            calderMillEvidence=CalderMillSpread?2:1;calderMillBayAt=MealNow;
            string m=calderMillEvidence==2?"Storage bay shows real fire spread":"Storage bay shows no fire spread";
            LogEntry(m);return m;
        }
        bool CalderMillCraftSite=>CalderMillActive&&calderMillBayAt>0&&calderMillDressingAt<=0&&CalderMillSafe&&
            CalderNear(CalderMillBench)&&CraftFixtureNear(CalderMillBench);
        void ObserveCalderMillDressing()
        {
            if(!CalderMillCraftSite)return;
            calderMillDressingAt=MealNow;LogEntry("Calder made a real dressing at the cold mill");
        }
        public string FileCalderMill()
        {
            if(calderMillStatus==CalderMillFiled)return "Cold mill report already filed";
            if(!CalderMillCanFile)return "Return safely to the cold timber yard log";
            calderMillStatus=CalderMillFiled;calderMillFiledAt=MealNow;if(tracking==CalderMillTracking)tracking=0;
            LogEntry(CalderMillLabel);return CalderMillLabel;
        }
        public bool TrackCalderMill()
        {
            if(!CalderMillActive)return false;tracking=CalderMillTracking;pin=-1;ClearGuide();return true;
        }
        public bool CalderMillDestination(out float x,out float z)
        {
            x=z=0;if(!CalderMillActive)return false;
            if(level==0&&!CalderMillCold){x=CalderMillSite.x;z=CalderMillSite.z-CalderMillSite.d-1.7f;return true;}
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                calderMillNoteAt<=0||calderMillDressingAt>0?CalderMillNote:calderMillBayAt<=0?CalderMillCrate:CalderMillBench;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public void RestoreCalderMill()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!CalderMillEligible||calderMillStatus<0||calderMillStatus>CalderMillFiled||calderMillStatus>0&&!At(calderMillOpenedAt))calderMillStatus=0;
            if(calderMillStatus==0)calderMillOpenedAt=0;
            if(calderMillStatus==0||!At(calderMillNoteAt)||calderMillNoteAt<calderMillOpenedAt)calderMillNoteAt=0;
            if(calderMillNoteAt<=0||!At(calderMillBayAt)||calderMillBayAt<calderMillNoteAt||calderMillEvidence is not (1 or 2))
            {calderMillBayAt=0;calderMillEvidence=0;}
            if(calderMillBayAt<=0||!At(calderMillDressingAt)||calderMillDressingAt<calderMillBayAt+7.99f)calderMillDressingAt=0;
            if(calderMillStatus==CalderMillFiled&&(calderMillDressingAt<=0||!At(calderMillFiledAt)||calderMillFiledAt<calderMillDressingAt))calderMillStatus=CalderMillOpen;
            if(calderMillStatus!=CalderMillFiled)calderMillFiledAt=0;
            if(!CalderMillActive&&tracking==CalderMillTracking)tracking=0;
        }

        // Fourth chapter follows the cold mill evidence with actual long-term
        // protection of the survivor's present community.
        public const int CalderWeatherTracking=40;
        public int calderWeatherOwner,calderWeatherBay;
        public float calderWeatherRepairAt,calderWeatherRepairedDamage,calderWeatherFiledAt;
        bool CalderWeatherEligible=>CalderMillEligible&&calderMillStatus==CalderMillFiled;
        public bool CalderWeatherDiscovered=>CalderWeatherEligible&&calderWeatherRepairAt>0;
        public bool CalderWeatherActive=>CalderWeatherDiscovered&&calderWeatherFiledAt<=0;
        public bool CalderWeatherCanFile=>CalderWeatherActive&&CalderMillSafe&&CalderNear(CalderMillNote);
        public int CalderWeatherRow=>EliGridRow+(EliGridDiscovered?1:0);
        public string CalderWeatherLabel=>calderWeatherFiledAt>0?"Storm maintenance filed":"RETURN";
        public string CalderWeatherObjective=>CalderWeatherActive?"File the timber maintenance record at the cold mill":CalderWeatherLabel;
        public string CalderWeatherInstruction=>calderWeatherFiledAt>0?
            "Calder recorded a real local repair to timber weakened by the weather. The paid repair preserved the shelter that the cold mill once supplied.":
            "The old mill is cold, but the county's timber still needs care. Calder repaired an exposed palisade beside its actual structure, using scrap to restore real rain damage. Return to the original mill log to record this maintenance.";
        void ObserveCalderWeatherRepair(Settlement owner,Installation s,float actualWeatherDamage)
        {
            if(!CalderWeatherEligible||CalderWeatherDiscovered||actualWeatherDamage<=0||s.kind!=Facility.Fence||!s.Ready||!owner.claimed||
                s.hp!=s.MaxHealth||!AtCamp||Combat||level!=0||driver!=0||boarding!=0||HandsBusy||PhysicalRaidActive(owner)||LocalCampDanger(4))return;
            var b=s.Bounds;if(Range(s.X,s.Z)>2.6f||b.Overlaps(X,Z))return;
            float x=Math.Clamp(X,b.x-b.w*.5f-.12f,b.x+b.w*.5f+.12f),z=Math.Clamp(Z,b.z-b.d*.5f-.12f,b.z+b.d*.5f+.12f);
            if(!Clear(X,Z,x,z,movement:true))return;
            calderWeatherOwner=owner.id;calderWeatherBay=s.bay;calderWeatherRepairedDamage=actualWeatherDamage;calderWeatherRepairAt=MealNow;
            LogEntry("Calder repaired real weathered timber beside the palisade");
        }
        public bool TrackCalderWeather()
        {
            if(!CalderWeatherActive)return false;tracking=CalderWeatherTracking;pin=-1;ClearGuide();return true;
        }
        public bool CalderWeatherDestination(out float x,out float z)
        {
            x=z=0;if(!CalderWeatherActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):CalderMillNote;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileCalderWeather()
        {
            if(calderWeatherFiledAt>0)return "Storm maintenance already filed";
            if(!CalderWeatherCanFile)return "Return safely to the cold timber yard log";
            calderWeatherFiledAt=MealNow;if(tracking==CalderWeatherTracking)tracking=0;LogEntry(CalderWeatherLabel);return CalderWeatherLabel;
        }
        public void RestoreCalderWeather()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            if(!CalderWeatherEligible||!Stamp(calderWeatherRepairAt)||calderWeatherRepairAt<calderMillFiledAt||
                !(calderWeatherRepairedDamage>0&&calderWeatherRepairedDamage<=90)||calderWeatherBay<0||calderWeatherBay>=18||
                calderWeatherOwner<0||calderWeatherOwner>0&&ByKey(calderWeatherOwner)==null)
            {calderWeatherRepairAt=calderWeatherRepairedDamage=0;calderWeatherOwner=calderWeatherBay=0;}
            if(calderWeatherRepairAt<=0||!Stamp(calderWeatherFiledAt)||calderWeatherFiledAt<calderWeatherRepairAt)calderWeatherFiledAt=0;
            if(!CalderWeatherActive&&tracking==CalderWeatherTracking)tracking=0;
        }

        // Fifth optional original chapter: a real road vehicle becomes
        // serviceable after a local paid tank repair. The fuel and vehicle
        // are never supplied or replenished by the story.
        public const int CalderRoadTracking=44;
        public int calderRoadVehicle,calderRoadBefore,calderRoadAfter;
        public float calderRoadX,calderRoadZ,calderRoadRepairAt,calderRoadFiledAt;
        bool CalderRoadEligible=>CalderWeatherEligible&&calderWeatherFiledAt>0;
        public bool CalderRoadDiscovered=>CalderRoadEligible&&calderRoadRepairAt>0;
        public bool CalderRoadActive=>CalderRoadDiscovered&&calderRoadFiledAt<=0;
        public bool CalderRoadCanFile=>CalderRoadActive&&CalderMillSafe&&CalderNear(CalderMillNote);
        public int CalderRoadRow=>IrisHandoverRow+(IrisHandoverDiscovered?1:0);
        public string CalderRoadDistrict=>County.Names[County.Zone(calderRoadX,calderRoadZ)];
        public string CalderRoadLabel=>calderRoadFiledAt>0?"Road maintenance filed":"RETURN";
        public string CalderRoadObjective=>CalderRoadActive?"File the vehicle maintenance record at the cold mill":CalderRoadLabel;
        public string CalderRoadInstruction=>calderRoadFiledAt>0?
            "Calder recorded a real paid repair to a damaged vehicle tank. That vehicle was no longer leaking at the time of the repair; its future condition can still change.":
            "The communities need reliable transport as well as shelter. Calder restored a real damaged vehicle tank beside the car, paying scrap and preventing further fuel loss. Return to the cold timber yard log to record where the work happened.";
        void ObserveCalderRoadRepair(Vehicle v,int previous)
        {
            if(!CalderRoadEligible||CalderRoadDiscovered||v==null||v.Ruined||previous<0||previous>=45||
                v.parts[(int)CarPart.Tank]<45||health<=0||level!=0||driver!=0||boarding!=0||HandsBusy||Combat||LocalCampDanger(4)||NearCar()!=v)return;
            calderRoadVehicle=v.id;calderRoadBefore=previous;calderRoadAfter=v.parts[(int)CarPart.Tank];
            calderRoadX=v.x;calderRoadZ=v.z;calderRoadRepairAt=MealNow;LogEntry("Calder restored a real damaged vehicle tank");
        }
        public bool TrackCalderRoad()
        {
            if(!CalderRoadActive)return false;tracking=CalderRoadTracking;pin=-1;ClearGuide();return true;
        }
        public bool CalderRoadDestination(out float x,out float z)
        {
            x=z=0;if(!CalderRoadActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):CalderMillNote;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileCalderRoad()
        {
            if(calderRoadFiledAt>0)return "Road maintenance already filed";
            if(!CalderRoadCanFile)return "Return safely to the cold timber yard log";
            calderRoadFiledAt=MealNow;if(tracking==CalderRoadTracking)tracking=0;LogEntry(CalderRoadLabel);return CalderRoadLabel;
        }
        public void RestoreCalderRoad()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            if(!CalderRoadEligible||!Stamp(calderRoadRepairAt)||calderRoadRepairAt<calderWeatherFiledAt||
                calderRoadBefore<0||calderRoadBefore>=45||calderRoadAfter!=Math.Min(100,calderRoadBefore+40)||calderRoadAfter<45||
                !fleet.Exists(v=>v.id==calderRoadVehicle)||!(Math.Abs(calderRoadX)<=County.Edge&&Math.Abs(calderRoadZ)<=County.Edge))
            {calderRoadRepairAt=calderRoadX=calderRoadZ=0;calderRoadVehicle=calderRoadBefore=calderRoadAfter=0;}
            if(calderRoadRepairAt<=0||!Stamp(calderRoadFiledAt)||calderRoadFiledAt<calderRoadRepairAt)calderRoadFiledAt=0;
            if(!CalderRoadActive&&tracking==CalderRoadTracking)tracking=0;
        }
    }
    public static class CalderRoadChecks
    {
        static void Need(bool b,string why){if(!b)throw new Exception("Calder road: "+why);}
        public static void Observe(Expedition g)
        {
            Need(g.calderWeatherFiledAt>0&&!g.CalderRoadDiscovered,"actual fifth remains hidden until paid work");
            var car=g.fleet.Find(v=>v.id==8);Need(car!=null&&!car.Ruined&&car.parts[(int)CarPart.Tank]<45,"actual original damaged roadside vehicle");
            g.level=0;g.climb=0;g.X=g.CameraX=car.AtX(car.Spec.width*.5f+.3f,0);g.Z=g.CameraZ=car.AtZ(car.Spec.width*.5f+.3f,0);
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(g.NearCar()==car&&!g.CalderRoadDiscovered,"actual local accessible car alone is not a receipt");
            if(g.bag.Count(Item.Hammer)==0&&g.Primary!=Item.Hammer)Need(g.bag.Add(Item.Hammer),"fixture hammer");
            Need(g.bag.Add(Item.Parts),"fixture finite scrap");
            int scrap=g.bag.Count(Item.Parts),before=car.parts[(int)CarPart.Tank],points=g.MissionSkillPoints;float fuel=car.fuel;
            Need(g.Service(car,"Fix",(int)CarPart.Tank)=="Tank serviced"&&g.bag.Count(Item.Parts)==scrap-1&&car.fuel<=fuel&&g.CalderRoadActive&&g.calderRoadVehicle==car.id&&g.calderRoadBefore==before&&g.calderRoadAfter==before+40,"actual paid nearby repair and no fuel gift");
            Need(g.TrackCalderRoad()&&ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.CalderRoad&&row.Tracked&&row.Selection==g.CalderRoadRow)&&g.FileCalderRoad()=="Return safely to the cold timber yard log"&&g.MissionSkillPoints==points,"actual tracking, no remote filing or bonus");
        }
    }
    public static class CalderWeatherChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Calder weather: "+why);}
        static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();}
        public static void Observe(Expedition g)
        {
            Need(g.calderMillStatus==Expedition.CalderMillFiled&&!g.CalderWeatherDiscovered,"Fourth chapter hidden before real local maintenance");
            g.health=100;g.hunger=g.thirst=g.fatigue=0;g.Energy=1;g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.scares=false;
            At(g,0,0);if(!g.camp.claimed){g.Claim();g.Claim();}
            Need(g.camp.claimed&&g.camp.At(0)==null,"actual available camp bay for disposable real construction");
            g.locker.Add(Item.Wood,6);g.locker.Add(Item.Parts,3);g.camp.nextRaid=999;
            At(g,-2,-6);var fence=new Installation{kind=Facility.Fence,bay=0};
            Need(g.CheckSite(fence)==""&&g.PlaceSite(fence).StartsWith("Materials committed"),"actual finite original fence placement");
            g.Construct(fence,"Work");g.Construct(fence,"Work");
            Need(fence.Ready&&fence.hp==100&&!g.CalderWeatherDiscovered,"actual built healthy fence no premature story");
            g.day=Math.Max(14,g.day+1);g.minutes=0;g.clockResidual=0;g.Advance(2880);
            Need(fence.weatherDamage>0&&fence.hp<fence.MaxHealth&&!g.CalderWeatherDiscovered,"actual accumulated rain and no hypothetical maintenance receipt");
            At(g,-4.6f,-7);int parts=g.Stock(Item.Parts);float wear=fence.weatherDamage;
            Need(g.Construct(fence,"Repair")=="Repaired"&&g.Stock(Item.Parts)==parts-1&&fence.hp==fence.MaxHealth&&fence.weatherDamage==0,"actual paid local restored fence");
            Need(g.CalderWeatherActive&&g.calderWeatherRepairedDamage==wear&&g.TrackCalderWeather(),"actual fourth story records paid physical repair");
            Need(ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.CalderWeather&&row.Tracked&&row.Selection==g.CalderWeatherRow)&&g.FileCalderWeather()=="Return safely to the cold timber yard log","tracked but no remote report");
        }
    }
}
