using System;
using System.Collections.Generic;

namespace Greywood
{
    public sealed class Fitting:IInteractable
    {
        public int id,yaw;
        public Parcel house;
        public Fixture kind;
        public Item loot;
        public float x,z,height;
        public Change state;
        public float X=>x+state.x;
        public float Z=>z+state.z;
        public string label;
        public string Title=>label??(kind==Fixture.Note&&id==Parcel.Mercy*100+5&&house?.id==Parcel.Mercy?"Admissions ledger":null)??RegionalFacilityArchitecture.WarehouseTitle(this)??( MedicalCampusAppearance.TheatreTable(this)?"Operating table":MedicalCampusAppearance.TheatreCase(this)?"Surgical supply case":MedicalCampusAppearance.DispensingRack(this)?"Dispensing records rack":MedicalCampusAppearance.LabBench(this)?"Diagnostic lab bench":kind==Fixture.Drop?Pack.Labels[state.item]:kind switch {
            Fixture.InnerDoor=>"Room door",Fixture.Stairs=>house.above==null?"Go downstairs":"Go upstairs",Fixture.TV=>"Television",Fixture.Panel=>"Circuit breaker",Fixture.Medicine=>"Medicine cabinet",
            Fixture.Box=>"Supply crate",Fixture.Microwave=>"Microwave",Fixture.Note=>"Handwritten note",Fixture.FoodTin=>"Lunch tin",
            Fixture.Radio=>"Emergency radio",Fixture.Case=>ResidentialIdentity.TrunkName(this),Fixture.Desk=>"Writing desk",Fixture.Tools=>"Toolbox",
            Fixture.Fridge=>"Refrigerator",Fixture.Bin=>"Waste bin",Fixture.Laundry=>"Laundry basket",_=>kind.ToString()});
        public bool Container=>kind is Fixture.Fridge or Fixture.Freezer or Fixture.Cupboard or Fixture.Drawer or Fixture.Bin or Fixture.Bookcase or Fixture.Wardrobe or Fixture.Desk or Fixture.Case or Fixture.Medicine or Fixture.Laundry or Fixture.Tools or Fixture.Box or Fixture.FoodTin or Fixture.Fuel;
        public bool Passage=>kind is Fixture.Door or Fixture.Window or Fixture.InnerDoor;
        public bool Solid=>!state.removed && (Passage?state.boarded || !state.open && !state.broken:
            height==0 && kind is not (Fixture.Stairs or Fixture.Drop or Fixture.Radio or Fixture.Lamp or Fixture.Fuel));
        public Block Bounds
        {
            get
            {
                float w=kind switch {Fixture.Door or Fixture.InnerDoor=>2,Fixture.Window=>1.56f,Fixture.Sofa or Fixture.Bed=>2.1f,Fixture.Table=>1.16f,Fixture.Workbench or Fixture.Bath=>1.78f,Fixture.Chair=>.52f,_=>.88f};
                float d=Passage?.16f:kind is Fixture.Bed or Fixture.Sofa?.93f:.65f;
                if(id==Parcel.MercyTriageDoor&&kind==Fixture.InnerDoor&&house?.id==Parcel.Mercy)w=2.60f;
                // One genuine full-length surgery table replaces the small
                // generic table; retain its ID, stock, interactions and place.
                if(MedicalCampusAppearance.TheatreTable(this)){w=2f;d=.70f;}
                if(PoliceInteriorAppearance.PublicReception(this)){w=1.60f;d=.72f;}
                if(AirportAppearance.Checkin(this)){w=2.02f;d=.72f;}
                if(AirportAppearance.BaggageTransfer(this)){w=2.18f;d=.86f;}
                return Math.Abs(yaw)==90?new Block(X,Z,d,w):new Block(X,Z,w,d);
            }
        }
        public IEnumerable<string> Actions(Expedition g)
        {
            var s=state;
            if(g.Secured(this)){yield return "Release";if(g.LastShiftManualOffered(this))yield return Expedition.LastShiftManual;yield break;}
            if(kind==Fixture.Stairs)
            {
                yield return house.id is Parcel.Graveyard or Parcel.TestBunker?"Descend":house.id is Parcel.Crypt or Parcel.CinderBunker?"Climb":house.above==null?"Descend":"Climb";
                if(house.below!=null && house.Level==g.level && g.WaitingEscort()!=null)
                    yield return "Leave behind";
                yield break;
            }
            if(kind==Fixture.Drop) { yield return "Pick up";yield break; }
            if(kind==Fixture.Radio && label==Parcel.DispatchRadio){yield return "Broadcast";yield break;}
            if(kind==Fixture.Radio && label==Parcel.AirportDispatch){yield return Parcel.AirportBroadcast;yield break;}
            if(g.RadioLureActive(this)){yield return "Stop battery lure";yield return "Inspect";yield break;}
            if(id==RailYard.Signal)
            {
                yield return "Test freight signal";if(g.EliTrialAvailable(this))yield return Expedition.EliTrialAction;yield return "Inspect";yield break;
            }
            if(SecurityAlarms.Is(this))
            {
                if(s.on && !s.spent)yield return "Isolate alarm";
                yield return "Inspect";yield break;
            }
            if(id==DuskWatch.Chime)
            {
                yield return g.DuskWatchClattering?"Muffle chime":"Inspect";yield break;
            }
            if(label==Parcel.WaterManifold){yield return "Charge water main";yield break;}
            if(Passage && s.boarded) {yield return "Unboard";if(s.barricadeIntegrity<100)yield return "Reinforce";if(g.MercyRearExitChoice(this))yield return "Inspect";yield break;}
            if(s.broken)
            {
                if(Expedition.SharpWindow(this))yield return Expedition.ClearWindowGlassAction;
                yield return "Repair";
                if(Passage) yield return "Board";
                yield break;
            }
            if(Passage || Container || kind is Fixture.Oven or Fixture.Microwave or Fixture.Curtain)
            {
                if(Container && s.open && !s.searched) yield return "Search";
                if(Container && s.open && s.searched && s.stock>0) yield return "Take";
                if(!s.locked) yield return s.open?"Close":"Open";
                if(g.HomeFridge(this)&&s.open)
                {
                    if(g.bag.Count(Item.Fish)>0||g.bag.Count(Item.Ration)>0||g.bag.Count(Item.Venison)>0||g.bag.Count(Item.Apple)>0||g.bag.Count(Item.Berries)>0)yield return "Store chilled food";
                    if(g.coldStorage.Load>0)yield return "Take chilled food";
                }
                if(Passage && !s.open)
                {
                    yield return "Board";
                    if(kind==Fixture.Door) yield return s.locked?"Unlock":"Lock";
                    yield return "Break";
                    if(s.condition<100)yield return "Repair";
                }
            }
            switch(kind)
            {
                case Fixture.Oven:case Fixture.Microwave:if(!s.open){if(g.bag.Count(Item.Fish)>0)yield return "Cook fish";if(g.bag.Count(Item.Venison)>0)yield return "Cook game";yield return "Cook";}break;
                case Fixture.Bed:case Fixture.Sofa:yield return "Sleep";yield return Expedition.NapAction;if(Expedition.CanPadReliefCot(this))yield return Expedition.PadReliefCotAction;break;
                case Fixture.Table:if(s.stock>0) yield return "Take";else yield return "Place";break;
                case Fixture.Chair:yield return "Rest";break;
                case Fixture.Shower:if(!g.RestrictedResidentialTap(this))yield return "Wash";break;
                case Fixture.Bath:if(g.BathWaterAvailable(this))yield return "Recover bathwater";break;
                case Fixture.Washer:
                    if(Expedition.HouseholdWasher(this))
                    {
                        yield return s.open?"Close":"Open";
                        if(!s.spent)yield return Expedition.SalvageWasherClothAction;
                        else if(g.playerGrime>=20)yield return Expedition.MachineWashAction;
                    }
                    break;
                case Fixture.Workbench:yield return "Repair gear";yield return "Craft spear";break;
                case Fixture.Generator:yield return "Refuel";goto case Fixture.Panel;
                case Fixture.Sink:if(s.on&&(!g.RestrictedResidentialTap(this)||g.WaterTapCanFill(this))) yield return "Fill";goto case Fixture.Panel;
                case Fixture.TV:case Fixture.Radio:case Fixture.Lamp:case Fixture.Panel:yield return s.on?"Switch off":"Switch on";break;
            }
            foreach(string action in g.RidgeWaterActions(this))yield return action;
            if(g.playerGrime>=20&&g.CleanClothesFixture(this))yield return Expedition.CleanClothesAction;
            if(Expedition.SalvageableCurtain(this))yield return Expedition.SalvageCurtainAction;
            if(g.MercyLampSalvageOffered(this))yield return Expedition.MercyLampSalvageAction;
            if(kind==Fixture.Radio && s.on) yield return "Tune";
            if(g.BatteryRadio(this)&&!s.on)yield return "Start battery lure";
            if(kind is Fixture.Chair or Fixture.Sofa or Fixture.Table or Fixture.Box)
            {yield return "Move";yield return "Dismantle";}
            if(g.EliWeatherCanListen(this))yield return Expedition.EliWeatherListen;
            if(g.TrainingNoteAvailable(this))yield return "Study training notes";
            if(g.NoaWinterCanPrepare(this))yield return Expedition.NoaWinterPrepareAction;
            // The actual authored wall ledger should be discoverable by
            // normal quick-use, not hidden behind generic Inspect.
            if(g.LastShiftNote(this)&&!g.LastShiftDiscovered)yield return Expedition.LastShiftRead;
            yield return "Inspect";
            if(g.LastShiftNote(this)&&g.LastShiftActive){yield return Expedition.LastShiftEvacuate;yield return Expedition.LastShiftWard;}
        }
    }
    public sealed partial class Expedition
    {
        public List<Change> changes=new List<Change>();
        // Append-only optional save field, not a new ID in the legacy
        // changes list. The previous signed release ignores these two
        // fields and retains its original open corridor on a rollback.
        public int mercyTriageDoorVersion;
        public Change mercyTriageDoorState;
        public List<Mark> marks=new List<Mark>();
        public List<int> visited=new List<int>{0};
        public List<int> explored=new List<int>{4};
        public int nextDrop=100000;
        public int[] gear=new int[9],damage=new int[9];
        public int clubWear,defenses;
        [NonSerialized] public readonly Parcel shelter=County.Shelter();
        [NonSerialized] public readonly List<Parcel> parcels=County.Generate();
        [NonSerialized] public readonly List<Fitting> local=new List<Fitting>();
        [NonSerialized] public readonly List<Fitting> drops=new List<Fitting>();
        [NonSerialized] public Parcel inside;
        [NonSerialized] public Fitting searching;
        [NonSerialized] public float remaining,period;
        [NonSerialized] float lastX=999,lastZ=999,remote;
        [NonSerialized] public int revision;
        [NonSerialized] public Fitting scare;
        [NonSerialized] public float scareTime;
        public bool RestoreCounty()
        {
            if(!ValidFieldArsenal()||!RestoreResidentialIdentity())return false;
            if(!(cordonDose>=0 && cordonDose<=100 && cordonFilterWear>=0 && cordonFilterWear<1.001f))return false;
            if(enemies==null || enemies.Exists(e=>e==null || (uint)e.zooAnimal>7 || (uint)e.missing>31 || e.hp>0 && (e.missing&16)!=0))return false;
            if(camp?.people?.Count is 4 or 7 or 8 or 9)
            {int n=camp.people.Count;camp.people.AddRange(Resident.Create().GetRange(n,Resident.Names.Length-n));}
            if(fires?.Count==4)fires.Add(StationBlaze());
            if(fleet!=null && fleet.Count>0 && fleet.Count<100 && !fleet.Exists(v=>v?.id==FireEngineId))fleet.Add(StationEngine());
            if(fires==null || fires.Count!=5 || fires.Exists(f=>f==null || !(f.age>=0 && f.intensity>=0 && f.intensity<=1)))return false;
            if(!(Math.Abs(clockResidual)<.001 && hungerPerHour>=0 && thirstPerHour>=0 && fatiguePerHour>=0) || !ValidFleet() || !ValidBases() || !ValidCrewCargo())return false;
            bag.RestoreMealDeadlines(MealNow);locker.RestoreMealDeadlines(MealNow);
            if(!RestoreColdStorage())return false;
            foreach(var b in outposts)b.stores.RestoreMealDeadlines(MealNow);
            foreach(var v in fleet)v.trunk.RestoreMealDeadlines(MealNow);
            if(gear==null || gear.Length!=9 || damage==null || damage.Length!=9 || nextDrop<100000 || changes==null || marks==null || visited==null || explored==null) return false;
            for(int i=0;i<9;i++) if(gear[i]!=0 && (gear[i]<1 || gear[i]>Pack.Labels.Length || Pack.Gear((Item)(gear[i]-1))!=i || damage[i]<0 || damage[i]>100)) return false;
            var ids=new HashSet<int>();
            if(rooms==null || cleared==null || surveyed==null || repeat==null || repeat.Length!=6 || level!=0 && (ByKey(level)?.below==null || !ByKey(level).Contains(X,Z)))return false;
            drops.Clear();
            foreach(var c in changes)
            {
                if(c!=null&&c.boarded&&c.barricadeIntegrity==0)c.barricadeIntegrity=100;
                if(c==null || c.barricadeIntegrity<0||c.barricadeIntegrity>100 || !ids.Add(c.id) || c.stock<0 || c.stock>12 || c.item<0 || c.item>=Pack.Labels.Length || c.condition<0 || c.condition>100 || !(Math.Abs(c.x)<=County.Edge && Math.Abs(c.z)<=County.Edge)) return false;
                if(!(c.mealDeadline>=-1&&c.mealDeadline<=MealNow+Pack.PerishableLifetime((Item)c.item)))c.mealDeadline=-1;
                if(c.id>=100000)
                {
                    if(c.id>=nextDrop) return false;
                    drops.Add(new Fitting{id=c.id,kind=Fixture.Drop,state=c});
                    continue;
                }
                var p=ByKey(c.id/100);
                var obj=p?.items.Find(o=>o.id==c.id);
                if(obj==null) return false;
                c.rawWaterRecovered=Math.Max(0,Math.Min(BathWater.Capacity(obj),c.rawWaterRecovered));
                // A pre-metadata save with a partially looted old cache may not
                // restart aging for the remainder after migration.
                if(obj.loot==Item.Ration&&c.mealDeadline==0&&c.stock<obj.state.stock)c.mealDeadline=-1;
                if(obj.Passage&&c.broken)c.condition=0;
                obj.state=c;
            }
            if(!RestoreMercyTriageDoor()||climb<0 || climb>1)return false;
            if(!RestoreStairWalk() || !RestoreAgentStairs() || !RestorePassengerRides())return false;
            RestoreHiker();RestoreWaterGrid();RestoreRidgeRawReserve();RestoreMercyClinic();RestoreGuardWatch();if(!RestoreCouriers())return false;
            ApplyLegacySites();
            RestorePondHydrology();RestoreWildlife();Refresh(true);RestoreFortPosition();ReedwaterRestore();RestoreRailYard();RestoreTrader();RestoreFieldCamp();RestoreDistrictReserves();RestoreRegional();RestorePhysicalRaids();RestoreRecovery();RestoreProcessions();RestoreStoryMissions();RestoreLastShift();if(!RestorePersonalStory()||!RestorePumpBlackout())return false;RestoreCommunityAid();RestoreAutoRelief();RestoreRaidRecovery();RestorePalisadeWeather();RestoreFlightRelief();RestoreRecoveryEpilogue();RestoreReadingCorner();RestoreResponseEngine();RestorePondSurvey();RestorePrisonReview();RestoreRegentVigil();RestoreLinhGarden();RestoreIrisAudit();RestoreMarcusWatch();RestoreFortMission();RestoreSkillPoints();RestoreRadioLure();RestoreBloodTraces();RestoreMudTracks();return true;
        }
        void ApplyLegacySites()
        {
            for(int i=0;i<Site.All.Length;i++)
            {
                var house=parcels.Find(h=>h.id==81+i);
                if(house==null || collected[i]<=0) continue;
                bool saved=false;
                foreach(var o in house.items) if(changes.Exists(c=>c.id==o.id)) saved=true;
                if(saved) continue;
                if(collected[i]>=Site.All[i].loot.Length)
                {
                    foreach(var o in house.items) if(o.Container){o.state.stock=0;o.state.searched=true;}
                    continue;
                }
                int remain=collected[i];
                foreach(var o in house.items)
                {
                    if(!o.Container || o.state.stock<=0) continue;
                    while(remain>0 && o.state.stock>0){o.state.stock--;remain--;o.state.searched=true;}
                    if(remain<=0) break;
                }
            }
        }
        bool RestoreMercyTriageDoor()
        {
            var door=ByKey(Parcel.Mercy)?.items.Find(o=>o.id==Parcel.MercyTriageDoor);
            if(door==null||changes.Exists(c=>c.id==Parcel.MercyTriageDoor))return false;
            if(mercyTriageDoorVersion==0){mercyTriageDoorState=null;return true;}
            var s=mercyTriageDoorState;
            if(mercyTriageDoorVersion!=1||s==null||s.id!=door.id||s.condition<0||s.condition>100||
               s.barricadeIntegrity<0||s.barricadeIntegrity>100||s.stock!=0||s.item!=0||s.removed||s.x!=0||s.z!=0)return false;
            if(s.boarded&&s.barricadeIntegrity==0)s.barricadeIntegrity=100;
            if(s.broken)s.condition=0;
            door.state=s;return true;
        }
        void Changed(Fitting o)
        {
            if(o.id==Parcel.MercyTriageDoor&&o.house?.id==Parcel.Mercy)
            {
                mercyTriageDoorVersion=1;mercyTriageDoorState=o.state;
            }
            else if(!changes.Contains(o.state)) changes.Add(o.state);
            revision++;
        }
        [NonSerialized] public readonly List<Parcel> nearby=new List<Parcel>();
        public void Refresh(bool force=false)
        {
            if(!force && Distance(X,Z,lastX,lastZ)<4) return;
            lastPlan=null;lastX=X;lastZ=Z;local.Clear();nearby.Clear();obstacles.Clear();Neighborhood.Build(obstacles);ParkedBlocks();
            foreach(var o in shelter.items)if(!o.state.removed)
            {
                if(Range(0,0)<16)local.Add(o);
                if(o.Solid)obstacles.Add(o.Bounds);
            }
            foreach(var baseHouse in parcels)
            {
                var h=Active(baseHouse);
                if(level!=h.Level)continue;
                if(Math.Abs(X-h.x)>40 || Math.Abs(Z-h.z)>40) continue;
                nearby.Add(baseHouse);obstacles.AddRange(h.walls);obstacles.AddRange(h.grounds);
                if(h.Find(Fixture.Stairs) is Fitting stair)
                {
                    float start=h.z-h.d+1.06f,end=h.Divider-1.13f;
                    obstacles.Add(new Block(stair.X,(start+end)*.5f,1.35f,end-start-.86f));
                }
                if(h.plan<=Plan.Flat)obstacles.Add(new Block(h.x-h.w-1,h.z,.12f,8.9f));
                if(h.plan==Plan.Depot || h.plan==Plan.Garage)obstacles.Add(new Block(h.x-h.w-1,h.z-1.5f,.76f,1.82f));
                if(h.plan==Plan.Depot)obstacles.Add(new Block(h.x+h.w-1.12f,h.z+1.2f,1.08f,3.38f));
                if(h.Parking)obstacles.Add(new Block(h.x+h.w+1.68f,h.z-1,1.88f,4));
                if(h.zone==2)obstacles.Add(new Block(h.x-2.15f,h.z-h.d-1,.91f,.64f));
                if(h.id%3==1)obstacles.Add(new Block(h.x+2.87f,h.z-h.d-1.31f,.15f,.15f));
                foreach(var o in h.items) if(!o.state.removed)
                {
                    local.Add(o); if(o.Solid) obstacles.Add(o.Bounds);
                }
            }
            if(level==0)
            {
                foreach(var site in camp.sites)obstacles.Add(site.Bounds);
                foreach(var b in outposts)foreach(var site in b.sites)if(Range(site.X,site.Z)<50)obstacles.Add(site.Bounds);
            }
            RefreshCurtainScreens();ReedwaterBlocks();RailYardBlocks();TradeBlocks();HenBlocks();
            foreach(var o in drops) if(o.state.level==level && Range(o.X,o.Z)<16) local.Add(o);
            Array.Clear(passable,0,Cells);
        }
        public void Travel(float dt)
        {
            Refresh();inside=null;
            int n=County.Zone(X,Z);
            if(!explored.Contains(n))
            {
                explored.Add(n);GainSkill(PlayerSkill.Trailcraft,1);LogEntry("Entered "+County.Names[n]); Tell("Entering "+County.Names[n]);
                DiscoverDistrictPopulation(n);
                PopulateSupplementalDistrict(n);
            }
            foreach(var h in nearby)
            {
                if(level==0 && scares && h.id>=150 && h.id%3==0 && !surveyed.Contains(-h.id))
                {
                    float px=h.x+1.6f,pz=h.z-h.d-2.45f;
                    float range=Range(px,pz);
                    if(range>23 && range<31 && Free(px,pz) && !enemies.Exists(e=>Distance(px,pz,e.x,e.z)<1))
                    {
                        surveyed.Add(-h.id);
                        if(Roll(100)<(h.zone==2?90:63))enemies.Add(new Infected(2000+h.id,px,pz,h.id%4==0));
                    }
                }
                if(h.Contains(X,Z)) inside=Active(h);
                if(Range(h.x,h.z)<h.w+8 && !visited.Contains(h.id)) {visited.Add(h.id);LogEntry(h.name);}
            }
            if(Range(16,0)<11 && !visited.Contains(-1)) visited.Add(-1);
            for(int i=0;i<Site.All.Length;i++) if(Range(Site.All[i].x,Site.All[i].z)<10 && !visited.Contains(-2-i)) visited.Add(-2-i);
            if(inside!=null)
            {
                int room=inside.id*4+inside.Room(X,Z);
                if(!rooms.Contains(room))rooms.Add(room);
                if(scares && inside.Split)CheckHouse(inside);
            }
            FortTravel();ReedwaterTravel();CheckPondSurvey();HikerTravel();
            RainbreakTravel();FoxgloveTravel();RailYardTravel();TradeTravel(dt);HenStep(dt);
            DuskWatchTravel(dt);ProcessionTravel();ShadeTravel();MireTravel();WildlifeTravel();
            ObserveExplorationSkillPoints();
            remote+=dt;
            if(remote>=2)
            {
                remote=0;PopulateSupplementalDistrict(n);
                foreach(var e in enemies) if(!BabyPassive(e)&&e.id>=1000 && e.id<2000 && e.hp>0 && !e.regional.Active && Range(e.x,e.z)>24)
                {
                    e.memory=Math.Max(0,e.memory-2);e.cooldown=Math.Max(0,e.cooldown-2);e.stagger=0;
                    if(e.memory==0) e.intent=Intent.Idle;
                    int zone=(e.id-1000)/20;
                    if(Math.Abs(e.x-((zone%3-1)*60+3))<.5f && Math.Abs(e.z-(zone/3-1)*60)<23)
                    {e.phase+=.35f;e.z+=(float)Math.Sin(e.phase+e.id)*.54f;}
                }
            }
            scareTime=Math.Max(0,scareTime-dt);
            if(searching==null){lastShiftManualWorking=false;return;}
            if(Range(searching.X,searching.Z)>2 || damageFlash>0 || health<=0) { searching=null;lastShiftManualWorking=false;Tell("Search interrupted");return; }
            remaining-=dt;
            if(remaining>0) return;
            var obj=searching;searching=null;
            if(lastShiftManualWorking){CompleteLastShiftManual(obj);return;}
            obj.state.searched=true;Changed(obj);IrisAuditObserve(obj);Tell(obj.state.stock>0?"Found "+Pack.Labels[(int)obj.loot]+" × "+obj.state.stock:"Empty");
            if(scares && health>=32 && !Combat && silence<=0 && !obj.state.spent && (obj.kind==Fixture.Wardrobe || obj.id%13==0))
            {
                obj.state.spent=true;scare=obj;scareTime=1.6f;silence=32;
                var panel=obj.house.Find(Fixture.Panel);
                if(panel!=null){panel.state.on=false;Changed(panel);}
                Noise(obj.X,obj.Z,12,"glass");Tell("A crash inside the wall. The breaker tripped.");
            }
        }
        public void Drop(int slot)
        {
            if(slot<0 || bag.counts[slot]==0) return;
            var c=new Change{id=nextDrop++,level=level,x=X,z=Z,item=bag.ids[slot],condition=100-bag.wear[slot],stock=1,mealDeadline=Pack.Perishable((Item)bag.ids[slot])?(bag.PerishableDeadline(slot)==0?-1:bag.PerishableDeadline(slot)):0};
            int before=ColdChainCarriedBeforeMove();
            bag.RemoveAt(slot);changes.Add(c);drops.Add(new Fitting{id=c.id,state=c,kind=Fixture.Drop});
            ColdChainAfterInventoryMove(before);
            revision++;Refresh(true);Tell("Dropped "+Pack.Labels[c.item]);
        }
        public void Act(Fitting o,string action,int slot=-1)
        {
            if(climb>0 || o==null || (o.house?.Level??o.state.level)!=level || o.state.removed || Range(o.X,o.Z)>2 || searching!=null) return;
            bool allowed=false;foreach(var a in o.Actions(this)) if(a==action) allowed=true;
            if(!allowed) return;
            if(action=="Inspect"&&ReadAlderPaper(o))return;
            if(action=="Inspect")ObserveInezRouteInspect(o);
            if(DuskWatchAction(o,action) || LocalExpansionAction(o,action) || AirportAction(o,action) || ZooAction(o,action) || ZooAnnexAction(o,action))return;
            var s=o.state;var h=o.house;
            if(o.kind==Fixture.Table && (action=="Place" || action=="Move" || action=="Dismantle") &&
                h.items.Exists(v=>v.kind==Fixture.FoodTin && !v.state.removed && o.Bounds.Overlaps(v.X,v.Z)))
            {Tell("Clear the lunch tin first");return;}
            bool Busy(Block b)=>b.Overlaps(X,Z)||enemies.Exists(e=>e.level==level && e.hp>0 && b.Overlaps(e.x,e.z));
            void Need(string what)=>Tell("Need "+what);
            switch(action)
            {
                case "Climb":case "Descend":Climb(o);return;
                case "Leave behind":Climb(o,true);return;
                case "Release":ReleaseLock(o);return;
                case LastShiftRead:ReadLastShift(o);return;
                case LastShiftEvacuate:PlanLastShift(o,1);return;
                case LastShiftWard:PlanLastShift(o,2);return;
                case LastShiftManual:BeginLastShiftManual(o);return;
                case "Isolate alarm":IsolateAlarm(o);return;
                case "Test freight signal":TestRailSignal(o);return;
                case EliTrialAction:Tell(RunEliBackupTrial(o));return;
                case "Study training notes":StudyTrainingNote(o);return;
                case EliWeatherListen:Tell(TuneEliWeather(o));return;
                case NoaWinterPrepareAction:Tell(PrepareNoaWinter(o));return;
                case "Inspect":
                    if(MercyRearExitChoice(o)){Tell(MercyRearExitInspection(o));return;}
                    FieldLeadInspect(o);PersonalStoryInspect(o);ObserveNoaWinterNote(o);ObserveEliWeatherNote(o);ObserveEliGridPanel(o);ObserveCalderMillNote(o);ObserveMaraFollowNote(o);ObserveMorganLunchNote(o);
                    if(RainbreakClue(o) || InspectAlarm(o) || ReadFoxglove(o) || ReadRailManifest(o))return;
                    if(InspectFortMission(o) || InspectIrisAudit(o) || InspectRegentVigil(o) || InspectPrisonReview(o) || ReadCampus(o) || ReadPolice(o) || ReadFireLog(o))return;
                    if(o.kind==Fixture.Note && h.id==Parcel.Mercy)staffPass=true;
                    Tell(o.kind switch {
                        Fixture.Curtain=>s.open?"Curtain open • no visual screen":"Curtain closed • blocks sight, not sound",
                        Fixture.Clock=>"Clock reads "+(int)(minutes/60)+":"+((int)minutes%60).ToString("00"),
                        Fixture.Mirror=>"A tired face. Health "+(int)health+" • Fatigue "+(int)fatigue,
                        Fixture.Sink=>s.stock+" draws left in the cistern",Fixture.Generator=>"Fuel "+s.fuel+" cycles",
                        Fixture.Phone=>"No dial tone. A number is scratched out.",Fixture.TV or Fixture.Computer=>"An evacuation map is taped to the screen.",
                        Fixture.Bath=>BathWaterInspect(o),Fixture.Toilet=>"The tank is dry.",Fixture.Washer=>WasherInspect(o),
                        _=>h.clue});LogEntry(notice);return;
                case "Pick up":
                    if(!(Pack.Perishable((Item)s.item)?bag.AddPerishable((Item)s.item,s.mealDeadline):bag.Insert((Item)s.item,100-s.condition))){Tell("Pack full");return;}
                    changes.Remove(s);drops.Remove(o);s.removed=true;revision++;Refresh(true);return;
                case "Search":
                    lastShiftManualWorking=false;period=remaining=SearchTime(o.kind)*SearchDurationMultiplier;searching=o;Noise(o.X,o.Z,o.kind is Fixture.Wardrobe or Fixture.Bookcase or Fixture.Box?9:6,"rustle");return;
                case "Take":
                    var loot=o.kind==Fixture.Table?(Item)s.item:o.loot;
                    // Original sealed cache meals begin aging on first successful
                    // opening; placed or dropped unknown-age meals stay stale.
                    float deadline=s.mealDeadline==0&&o.kind!=Fixture.Table?MealNow+480:s.mealDeadline;
                    if(s.stock<=0 || !(Pack.Perishable(loot)?bag.AddPerishable(loot,loot==Item.Ration?deadline:s.mealDeadline):bag.Insert(loot,100-s.condition))){Tell("Pack full");return;}
                    if(loot==Item.Ration)s.mealDeadline=deadline==0?-1:deadline;
                    s.stock--;IrisAuditTake(o);RainMissionTake(o);PersonalStoryTake(o);if(o.kind==Fixture.FoodTin && s.stock==0)s.removed=true;break;
                case "Store chilled food":MoveColdFood(o,false,slot);return;
                case "Take chilled food":MoveColdFood(o,true,slot);return;
                case "Place":
                    if(slot<0 || bag.counts[slot]==0){Tell("Select an item to place");return;}
                    s.item=bag.ids[slot];s.condition=100-bag.wear[slot];s.stock=1;s.mealDeadline=Pack.Perishable((Item)s.item)?(bag.PerishableDeadline(slot)==0?-1:bag.PerishableDeadline(slot)):0;bag.RemoveAt(slot);break;
                case "Lock":case "Unlock":s.locked=!s.locked;break;
                case "Open":case "Close":
                    if(s.open && o.Passage && Busy(o.Bounds)){Tell(o.Bounds.Overlaps(X,Z)?"Step clear of the opening first":"Clear the opening");return;}
                    s.open=!s.open;ClearMercyFrontBreach(o);ObserveCalderStationBay(o);Noise(o.X,o.Z,5,"door");break;
                case "Board":if(Busy(o.Bounds)){Tell("Step back first");return;}if(!bag.Take(Item.Wood)){Need("a plank");return;}s.boarded=true;s.barricadeIntegrity=100;ObserveCalderStationBoard(o);Noise(o.X,o.Z,12,"knock");break;
                case "Unboard":if(s.barricadeIntegrity>=50&&!bag.Add(Item.Wood)){Tell("Pack full");return;}s.boarded=false;break;
                case "Reinforce":if(!bag.Take(Item.Wood)){Need("a plank");return;}s.barricadeIntegrity=Math.Min(100,s.barricadeIntegrity+50);ObserveCalderStationBoard(o);Noise(o.X,o.Z,12,"knock");break;
                case "Break":s.broken=true;s.glassCleared=false;s.locked=false;if(o.Passage)s.condition=0;Noise(o.X,o.Z,18,"glass");break;
                case "Repair":if(o.Passage && Busy(o.Bounds))return;if(!bag.Take(Item.Parts)){Need("scrap");return;}s.broken=false;s.glassCleared=false;if(o.Passage)s.condition=100;ClearMercyFrontBreach(o);break;
                case "Refuel":if(!bag.Take(Item.Fuel)){Need("fuel");return;}int priorFuel=s.fuel;s.fuel+=3;ObserveEliShiftFuel(o);ObserveEliBackupFuel(o,priorFuel);break;
                case "Switch off":s.on=false;break;
                case "Switch on":
                    if(o.kind==Fixture.Generator)
                    {
                        if(s.fuel<=0){Need("fuel");return;}s.expires=day*1440+minutes+180;Noise(o.X,o.Z,20,"knock");
                    }
                    else if(o.kind!=Fixture.Panel && o.kind!=Fixture.Sink && !h.Power){Need("electricity");return;}
                    s.on=true;
                    if(o.kind==Fixture.Generator)ObserveEliBackupStart(o);
                    if(o.kind is Fixture.Radio or Fixture.TV){Noise(o.X,o.Z,15,"interference");Tell("Emergency broadcast • Avoid the southeast cordon");LogEntry(notice);}
                    break;
                case "Start battery lure":StartRadioLure(o);return;
                case "Stop battery lure":StopRadioLure(o);return;
                case "Broadcast":PoliceRadio(o);return;
                case "Charge water main":ChargeFireMain(o);return;
                case "Tune":
                    s.item=(s.item+1)%3;Noise(o.X,o.Z,14,"interference");
                    Tell(s.item==0?"Channel 9 • Hold the shelter until dawn":s.item==1?"Channel 4 • Mercy annex still has medicine":"Static. Someone is breathing on the line.");LogEntry(notice);
                    break;
                case "Fill":
                    if(!WaterTapCanFill(o)){if(RestrictedResidentialTap(o))Tell("The household cistern is dry");else Need("the pump restored");return;}
                    if(!bag.Add(Item.Water)){Tell("Pack full");return;}if(s.stock>0)s.stock--;break;
                case "Cook fish":CookCaughtFish(o);break;
                case "Cook game":CookVenison(o);break;
                case "Cook":
                    int cookMinutes=CookingMinutes(10);
                    if(!UtilityCookingPower(o,cookMinutes))return;
                    if(bag.Count(Item.Food)<1 || !bag.AddMeal(MealNow+720+cookMinutes)){Need("beans and a free slot");return;}
                    bag.Take(Item.Food);Advance(cookMinutes);GainCookingPractice();Noise(o.X,o.Z,5,"knock");break;
                case RidgeWaterService.Inspect:case RidgeWaterService.PumpDraw:case RidgeWaterService.Store:case RidgeWaterService.Draw:
                    Tell(RidgeWaterAction(o,action));return;
                case "Recover bathwater":Tell(RecoverBathWater(o));return;
                case CleanClothesAction:Tell(CleanClothes(o));return;
                case ClearWindowGlassAction:Tell(ClearWindowGlass(o));return;
                case SalvageCurtainAction:Tell(SalvageCurtain(o));return;
                case MercyLampSalvageAction:Tell(SalvageMercyLamp(o));return;
                case SalvageWasherClothAction:Tell(RecoverWasherCloth(o));return;
                case MachineWashAction:Tell(MachineWash(o));return;
                case "Wash":Tell(TakeShower(o));return;
                case "Rest":
                    if(Combat)return;
                    bool regentRest=RegentRestStart(o);float regentStart=MealNow;
                    AdvanceStressRest(10);Energy=1;RegentRestFinished(o,regentRest,regentStart);break;
                case NapAction:Tell(TakeNap(o));return;
                case PadReliefCotAction:Tell(PadReliefCot(o));return;
                case "Sleep":
                    if(o.kind==Fixture.Sofa && h==shelter){Sleep();return;}
                    if(!(h.below??h).Safe || Combat || bleeding>0 || enemies.Exists(e=>e.hp>0 && !BabyPassive(e) && e.level==level && h.Contains(e.x,e.z))){Tell("Board door and window. Clear threats and bleeding");return;}
                    FullSleep(240,o.kind==Fixture.Sofa,o);Tell(lastSleepQuality==1?"Rested four hours":"Rested, but sleep was uncomfortable");break;
                case "Craft spear":
                    if(bag.Count(Item.Wood)<1 || bag.Count(Item.Parts)<1 || !bag.Add(Item.Spear)){Need("plank, scrap and room");return;}
                    bag.Take(Item.Wood);bag.Take(Item.Parts);Advance(10);GainSkill(PlayerSkill.Workshop,1);break;
                case "Repair gear":if(FirearmDrawn){if(FirearmWear==0){Tell("Already in good condition");return;}if(!bag.Take(Item.Parts)){Need("scrap");return;}if(RifleDrawn)rifleWear=0;else pistolWear=0;GainSkill(PlayerSkill.Workshop,1);break;}if(Wear==0){Tell("Already in good condition");return;}if(!bag.Take(Item.Parts)){Need("scrap");return;}if(gear[5]>0)damage[5]=0;else clubWear=0;GainSkill(PlayerSkill.Workshop,1);break;
                case "Move":
                    float dx=s.x,dz=s.z;
                    s.x+=(X>o.X?-.55f:.55f);s.z+=(Z>o.Z?-.55f:.55f);
                    var moved=o.Bounds;
                    bool blocked=!h.Contains(o.X,o.Z)||Busy(moved);
                    foreach(var wall in h.walls) if(Overlap(moved,wall)) blocked=true;
                    if(h.Find(Fixture.Stairs) is Fitting stair && Math.Abs(o.X-stair.X)<1.7f && o.Z<h.Divider)blocked=true;
                    foreach(var other in h.items) if(other!=o && (other.Solid||other.Passage) && Overlap(moved,other.Bounds)) blocked=true;
                    if(blocked){s.x=dx;s.z=dz;Tell("Blocked • push from another side");return;}break;
                case "Dismantle":if(s.stock>0){Tell("Empty it first");return;}if(!bag.Add(Item.Wood)){Tell("Pack full");return;}s.removed=true;Noise(o.X,o.Z,15,"knock");Tell("Recovered one plank • object dismantled");break;
            }
            Changed(o);Refresh(true);
        }
        static float SearchTime(Fixture kind)=>kind switch
        {
            Fixture.Drawer or Fixture.Bin or Fixture.FoodTin or Fixture.Medicine=>1.35f,
            Fixture.Fridge or Fixture.Cupboard or Fixture.Case or Fixture.Laundry or Fixture.Desk=>2.4f,
            Fixture.Freezer or Fixture.Tools or Fixture.Fuel=>2.8f,
            Fixture.Wardrobe or Fixture.Bookcase or Fixture.Box=>3.4f,
            _=>1.6f
        };
        static bool Overlap(Block a,Block b)=>Math.Abs(a.x-b.x)<(a.w+b.w)*.5f && Math.Abs(a.z-b.z)<(a.d+b.d)*.5f;
    }
}
