using System;
namespace Greywood
{
    public enum Duty { Rest,Farmer,Builder,Guard,Water,Cook,Medic,Mechanic,Scavenger }
    public enum Order { Follow,Stay,Hold,Move,Return,Attack,Avoid,Regroup }
    [Serializable] public sealed partial class Resident
    {
        public static readonly string[] Names={"Linh","Marcus","Emily","Daniel","Maya","Owen","Iris","Leah","Mateo","Nora"};
        public static readonly string[] Traits={"Hardworking","Brave","Cautious","Independent","Patient","Quiet","Resourceful","Steady","Practical","Observant"};
        public static readonly string[] Stories={"I locked myself in the west bedroom. I need water before we leave.","I held the crossing for two nights. Spare a tin of food?","Glass went through my sleeve. Can you dress the cut?","I can fix a pump. Clear the walkers around this relay first.","I took the last register. Can I have water?","My arm needs a bandage before I can go.","I have been living on vending machine scraps. Any food?","Dispatch locked the cells when the power failed. Help me with this cut and I can get out.","The hose line failed. I kept the dormitory shut. Some drinking water and I can walk.","I fell on the trail and made it to the Foxglove hut. My leg won’t stop bleeding. Patch it and I can guide you through the woods."};
        public static readonly Item[] Gifts={Item.Water,Item.Food,Item.Bandage,Item.Parts,Item.Water,Item.Bandage,Item.Food,Item.Bandage,Item.Water,Item.Bandage};
        public static readonly Duty[] Trades={Duty.Farmer,Duty.Guard,Duty.Medic,Duty.Mechanic,Duty.Cook,Duty.Builder,Duty.Scavenger,Duty.Guard,Duty.Mechanic,Duty.Scavenger};
        public static System.Collections.Generic.List<Resident> Create()=>new(){
            new(){id=0,x=26.7f,z=44.5f},new(){id=1,x=17,z=15},new(){id=2,x=44.7f,z=44.6f,hp=54},new(){id=3,x=-16,z=1},
            new(){id=4,x=-30.8f,z=-53.2f,level=461},new(){id=5,x=26.8f,z=-68.2f,level=462,hp=61},
            new(){id=6,x=36,z=7},new(){id=7,x=-16.05f,z=-74.35f,level=Parcel.PoliceFloor,hp=57},new(){id=8,x=14.25f,z=-11.72f,level=Parcel.FireTower,hp=61},
            new(){id=HikerRescue.Index,x=HikerRescue.X,z=HikerRescue.Z,hp=45,thirst=72,hunger=47,fatigue=68,morale=48,armed=false}};
        // Individual workday habits are stable authored identity, not random
        // needs, stat buffs or a save field. Emergency/off-duty behavior keeps
        // the established threshold. The remote and local clock use this same value.
        public int HydrationHabit=>id switch{2=>48,3=>55,4=>52,5=>54,6=>56,7=>50,8=>49,9=>52,_=>50};
        public bool RoutineHydration=>joined&&!team&&!escort&&!courier.Active&&!courier.HasCargo&&salvageLoad==0&&
            !ride.Active&&!stair.Active&&!resting&&hp>=85&&bleedRate<=0&&woundSeverity<25&&fatigue<85&&morale>=15&&
            job is (Duty.Farmer or Duty.Builder or Duty.Mechanic or Duty.Water or Duty.Cook);
        public int HydrationThreshold=>RoutineHydration?HydrationHabit:50;
        public string HydrationHabitLabel=>HydrationHabit<50?"Early water breaks":HydrationHabit>50?"Later water breaks":"Regular water breaks";
        public string Name=>Names[id];
        public float x,z,hp=100,hunger=18,thirst=24,fatigue=10,morale=70,aimX,aimZ;
        public bool seen,talked,aided,escort,joined,team,patrol,armed=true;
        public Duty job;
        public Order order;
        public int homeId,id,level,wear,ammo,spare,bay=-1,seed,loads;
        public bool pistol;
        public int salvageRun,salvageLoad;
        [NonSerialized] public int salvageSkip;
        public float wait,cooldown,reload,swing,hurt,task,waitRoute;
        public bool resting;public float delayed;
        [NonSerialized] public float faceX,faceZ,repick;
        [NonSerialized] public Infected nav;
        [NonSerialized] public Installation target;
        [NonSerialized] public string activity;
        public bool Active=>hp>0 && (joined || escort);
        public int NaturalSkill(Duty role)=>role==Trades[id]?3:role==Duty.Builder && id==3 || role==Duty.Guard && id==2 || role==Duty.Cook && id==0?2:1;
        public float Gap(float a,float b)=>Expedition.Distance(x,z,a,b);
        // A locally requested Mercy scouting pause keeps the reservation and
        // the survivor in the world. It is not the existing cancel/Wait action.
        public bool EscortScouting=>id==2&&escort&&order==Order.Stay;
        public bool Following=>escort&&!EscortScouting || team && order is Order.Follow or Order.Avoid or Order.Regroup or Order.Attack;
    }
    public sealed partial class Expedition
    {
        public Resident TalkNear()
        {
            foreach(var p in camp.people)if(!p.joined && p.hp>0 && !p.ride.Active && p.level==level && Range(p.x,p.z)<2.6f && Clear(X,Z,p.x,p.z))return p;
            return null;
        }
        public string Recruit(Resident p,string action)
        {
            if(p.joined || p.hp<=0 || level!=p.level || Range(p.x,p.z)>2.6f || !Clear(X,Z,p.x,p.z))return "Walk up to this survivor";
            if(action=="Talk"){p.talked=p.seen=true;return Resident.Stories[p.id];}
            if(!p.talked)return "Ask what happened first";
            if(action=="Scout ahead")return PauseMercyEscort(p);
            if(action=="Rear ward check-in")return MercyRearCheckIn(p);
            if(action=="Recheck rear intake")return ReviewHeldRearIntake(p);
            if(action=="Wait"){p.escort=false;if(p.id==2)EndCivilianCover(p);return "Waiting here";}
            if(action=="Help" && !p.aided)
            {
                if(p.id==HikerRescue.Index)return AidHiker(p);
                if(p.id==3){if(enemies.Exists(e=>e.hp>0 && e.level==0 && p.Gap(e.x,e.z)<6))return "Clear the area first";}
                else if(!bag.Take(Resident.Gifts[p.id]))return "Need "+Pack.Labels[(int)Resident.Gifts[p.id]]+" in pack";
                p.aided=true;p.hp=100;p.morale=85;TreatResidentTrauma(p,Item.Kit);RelationshipInitialHelp(p);return "Ready to travel";
            }
            return RecruitTo(p,Current.id);
        }
        // A rescue destination is an explicit local choice, independent of
        // the settlement currently shown by the global camp panel.
        public int EscortVacancies(Resident p,Settlement b)
        {
            if(b==null||!b.claimed||Base(b.id)!=b)return 0;
            int reserved= p!=null&&p.hp>0&&p.escort&&p.homeId==b.id&&!p.joined?1:0;
            return Math.Max(0,b.Capacity-BedsUsed(b,true)+reserved);
        }
        public string RecruitTo(Resident p,int destination)
        {
            if(p==null||p.joined||p.hp<=0||level!=p.level||Range(p.x,p.z)>2.6f||!Clear(X,Z,p.x,p.z))return "Walk up to this survivor";
            if(!p.talked)return "Ask what happened first";
            if(!p.aided)return "Help them first";
            var b=Base(destination);
            if(EscortVacancies(p,b)==0)return "Claim the house or add a bunk";
            if(Combat)return "Lose your pursuers first";
            p.homeId=b.id;p.escort=true;if(p.id==2){EndCivilianCover(p);p.order=Order.Follow;p.delayed=0;}
            return MercyLocalAdmissions(p)?"Escort to Mercy admissions":"Escort to "+b.Name+" entrance";
        }
        // A deliberate change of reserved shelter while Emily stays held.
        // Validate every condition before changing the single existing homeId.
        // Do not resume the escort, end cover, grant a second bed or edit the
        // historical plan. Arrival remains the normal real local gate action.
        public string HeldMercyDestinationBlocker(Resident p,int destination)
        {
            if(p==null||p.joined||p!=LastShiftEmily||!LastShiftActive||!p.EscortScouting||!p.aided||!p.talked)
                return "Only change shelter while Emily is waiting";
            if(p.hp<=0||health<=0||level!=p.level||Range(p.x,p.z)>2.6f||!Clear(X,Z,p.x,p.z)||
                p.stair.Active||p.ride.Active||WalkingStairs||driver!=0||boarding!=0||climb>0)
                return "Walk up to this survivor";
            if(Combat)return "Lose your pursuers first";
            var b=Base(destination);
            if(EscortVacancies(p,b)==0)return "Claim the house or add a bunk";
            if(p.homeId==b.id)return "Reserved shelter unchanged";
            return "";
        }
        // A real claimed local alternative is worth pointing out before
        // a held patient is exposed by scouting another exit. This is only
        // a suggestion; the ordinary reserve and intake guards remain.
        public bool HeldMercyWardBedAvailable(Resident p)
        {
            if(p==null||p.homeId==Parcel.Mercy||HeldMercyDestinationBlocker(p,Parcel.Mercy).Length>0||level!=0)return false;
            var h=ByKey(Parcel.Mercy);
            if(h==null||!h.Contains(X,Z)||!h.Contains(p.x,p.z)||h.Room(X,Z)==0||h.Room(p.x,p.z)==0)return false;
            var divider=h.items.Find(f=>f.id==Parcel.MercyTriageDoor);var door=h.Find(Fixture.Door);
            return divider!=null&&divider.Solid&&!divider.state.broken&&door!=null&&door.Solid&&!door.state.broken;
        }
        public string ChangeHeldMercyDestination(Resident p,int destination)
        {
            string blocked=HeldMercyDestinationBlocker(p,destination);
            if(blocked.Length>0)return blocked;
            p.homeId=destination;
            LogEntry("Mercy: shelter reservation changed");
            return "New shelter reserved; Emily is still waiting";
        }
        void FinishEscortArrival(Resident p,Settlement home,string checkIn)
        {
            p.escort=false;p.joined=true;p.job=Duty.Rest;p.delayed=0;p.activity=null;
            RelationshipRescueArrived(p);Milestone(p.Name+" joined "+home.Name);
            if(checkIn!=null)LogEntry(checkIn);
            if(p.id==HikerRescue.Index)HikerArrived();
        }
        public string Assign(Resident p,Duty job,int bay=-1,int seed=0)
        {
            if(job==Duty.Guard || job==Duty.Rest || job==Duty.Scavenger)bay=-1;
            if(!p.joined || p.hp<=0 || p.team || p.courier.Active || !AtCamp || p.level!=0 || p.homeId!=Current.id || p.Gap(Current.X,Current.Z)>18)return "Worker unavailable";
            if(bay>=0){
                var facility=Current.At(bay);
                if(facility==null || !(job switch {Duty.Farmer=>facility.kind==Facility.Garden,Duty.Cook=>facility.kind==Facility.Hearth,Duty.Medic=>facility.kind==Facility.Infirmary,Duty.Water=>facility.kind==Facility.Filter || facility.kind==Facility.Hearth,_=>true}))return "Choose a compatible work area";
            }
            p.salvageRun=p.salvageSkip=0;p.job=job;p.bay=bay;p.seed=seed;p.wait=p.task=0;p.target=null;p.activity=null;
            return p.Name+" • "+job;
        }
        public string Command(Resident p,Order order)
        {
            if(!p.joined || p.hp<=0)return "Unavailable";
            if(p.courier.Active||p.courier.HasCargo)return "Finish or recall the courier route first";
            if(!p.team)
            {
                if(p.salvageLoad>0)return "Unload salvage at camp first";
                if(!AtCamp || p.level!=0 || p.homeId!=Current.id || p.Gap(Current.X,Current.Z)>18 || p.hp<40 || p.thirst>=80 || p.hunger>=80 || p.fatigue>=90 || p.wear>=100 || !p.armed)return "Rest, feed or equip before departure";
                if(camp.people.FindAll(n=>n.team).Count>=camp.teamLimit)return "Group full";
                p.team=true;p.salvageRun=0;p.task=p.wait=0;p.target=null;
            }
            if(order==Order.Move)
            {
                p.aimX=X+FaceX*4;p.aimZ=Z+FaceZ*4;
                if(!Free(p.aimX,p.aimZ)){p.aimX=X;p.aimZ=Z;}
            }
            p.order=order;p.waitRoute=0;return p.Name+" • "+order;
        }
        public string Supply(Resident p,Item item)
        {
            // After the first rescue gift, an injured, unjoined evacuee
            // can receive ordinary finite field aid before reaching camp.
            // Do not broaden the roster's remote supplies or first-help gate.
            if(p==null||p.hp<=0)return "Move closer";
            bool fieldAid=!p.joined;
            if(fieldAid)
            {
                if(!p.aided||!p.talked||item is not (Item.Bandage or Item.Kit))return "Help them first";
                if(health<=0||driver!=0||boarding!=0||WalkingStairs||climb>0||p.ride.Active||p.stair.Active||
                    p.level!=level||Range(p.x,p.z)>=2.6f||!Clear(X,Z,p.x,p.z))return "Walk up to this survivor";
                if(Combat||enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&!e.wildDeer&&!BabyPassive(e)&&e.level==level&&
                    (Range(e.x,e.z)<4||p.Gap(e.x,e.z)<4)))return "Clear the threats before treating the survivor";
            }
            else if(!(p.level==level && Range(p.x,p.z)<3 || AtCamp && !p.team && p.homeId==Current.id && p.Gap(Current.X,Current.Z)<18))return "Move closer";
            if(item==Item.Ammo && p.spare>=24)return "Reserve full";
            if(item is Item.Bandage or Item.Antiseptic or Item.Kit && p.hp>=100 && p.woundSeverity==0 && p.bleedRate==0)return "No treatment needed";
            if(p.courier.Active&&p.courierIncident==CourierNeedsAid&&(item is Item.Bandage or Item.Kit))
            {
                if(!CourierAidNear(p))return "Approach the wounded courier";
                if(!CourierAidSafe(p))return "Clear the threats before treating the courier";
            }
            float oldHunger=p.hunger,oldThirst=p.thirst,oldHealth=p.hp,oldWound=p.woundSeverity,oldBleed=p.bleedRate;
            // A roster delivery from across camp still works, but only hands-on,
            // same-floor care of a genuinely injured neighbor earns player practice.
            bool handsOnCare=item is Item.Bandage or Item.Antiseptic or Item.Kit &&
                simulation==null&&health>0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&
                !p.ride.Active&&p.level==level&&Range(p.x,p.z)<3&&Clear(X,Z,p.x,p.z)&&
                (oldBleed>0||oldWound>=12||oldHealth<=75);
            bool wasBleeding=p.bleedRate>0;
            if(!(fieldAid?bag.Take(item):AtCamp?Pay(item,1):bag.Take(item)))return "Need "+Pack.Labels[(int)item];
            switch(item){
                case Item.Ammo:p.pistol=true;p.armed=true;p.spare++;break;
                case Item.Parts:p.wear=0;break;
                case Item.Bandage:p.hp=Math.Min(100,p.hp+40);TreatResidentTrauma(p,item);break;
                case Item.Antiseptic:p.hp=Math.Min(100,p.hp+10);TreatResidentTrauma(p,item);break;
                case Item.Kit:p.hp=Math.Min(100,p.hp+56);TreatResidentTrauma(p,item);break;
                case Item.Water:p.thirst=Math.Max(0,p.thirst-55);break;
                case Item.Food:p.hunger=Math.Max(0,p.hunger-50);break;}
            CourierIncidentTreatment(p,wasBleeding&&p.bleedRate==0);
            if(item is Item.Bandage or Item.Kit or Item.Antiseptic)MedicalPaidTreatment(p);
            RelationshipPaidSupply(p,item,oldHunger,oldThirst,oldHealth,oldWound,oldBleed);
            ObserveMaraWardTreatment(p,item,oldHealth,oldWound,oldBleed);
            if(handsOnCare&&(p.hp>oldHealth||p.woundSeverity<oldWound||p.bleedRate<oldBleed))
            {
                GainSkill(PlayerSkill.Care,1);
                ObserveMaraFieldCare(p,item,oldHealth,oldWound,oldBleed);
            }
            return p.Name+" • "+Pack.Labels[(int)item];
        }
        void Walk(Resident p,float a,float b,float dt,float stop,bool formation=false)
        {
            float distance=p.Gap(a,b);if(distance<stop)return;
            var guide=p.nav??=new Infected(-1,0,0);
            guide.x=p.x;guide.z=p.z;guide.tx=a;guide.tz=b;
            float speed=(p.Following?(distance>4?6.35f:4.65f):2.25f)*(p.hp<40?.62f:1)*(p.salvageLoad>0?.85f:p.courier.HasCargo?.90f:1)*((p.team||p.escort)?p.FieldEndurance:1);
            if(p.level==0){if(PondWet(p.x,p.z))speed*=.59f;else if(PondMud(p.x,p.z))speed*=.82f;else speed*=ResidentFrostGrip(p);}
            if(formation&&QuietCompanion(p))speed=Math.Min(speed,2.25f);
            float k=Math.Min(dt*speed,distance-stop);
            float dx=(a-p.x)/distance*k,dz=(b-p.z)/distance*k;
            p.waitRoute-=dt;
            if(!Free(p.x+dx,p.z+dz) || !Clear(p.x,p.z,a,b,movement:true,padding:.29f) || p.level==0 && HeatOnRoute(p.x,p.z,a,b,ResidentHeatPlan))
            {
                if(p.waitRoute<=0 || p.Gap(guide.nx,guide.nz)<.08f && p.waitRoute<.15f)
                {Route(guide,avoidHeat:p.level==0,avoidCar:p.ride.stage==RideStage.Approach?Car:null);p.waitRoute=.16f;}
                float d=p.Gap(guide.nx,guide.nz);
                k=Math.Min(1,dt*speed/Math.Max(.01f,d));dx=(guide.nx-p.x)*k;dz=(guide.nz-p.z)*k;
            }
            foreach(var other in camp.people)
            {
                float d=p.Gap(other.x,other.z);
                if(other!=p && other.level==p.level && (!formation||other.hp>0&&!other.stair.InFlight&&!other.ride.Seated&&(other.Active||other.seen)) && d<.82f && d>.001f)
                {dx+=dt*5*(p.x-other.x)*(.82f-d)/d;dz+=dt*5*(p.z-other.z)*(.82f-d)/d;}
            }
            if(formation)
            {
                float gap=p.Gap(X,Z);
                if(gap>.001f&&gap<.93f){dx+=dt*5*(p.x-X)*(.93f-gap)/gap;dz+=dt*5*(p.z-Z)*(.93f-gap)/gap;}
                float length=Distance(0,0,dx,dz),budget=dt*speed;
                if(length>budget&&length>.001f){dx*=budget/length;dz*=budget/length;}
            }
            float oldX=p.x,oldZ=p.z;
            if(Free(p.x+dx,p.z) && ResidentHeatStep(p,p.x+dx,p.z) && !(Car?.Contains(p.x+dx,p.z,.44f)??false) && (!formation||FormationStepFree(p,p.x+dx,p.z)))p.x+=dx;
            if(Free(p.x,p.z+dz) && ResidentHeatStep(p,p.x,p.z+dz) && !(Car?.Contains(p.x,p.z+dz,.44f)??false) && (!formation||FormationStepFree(p,p.x,p.z+dz)))p.z+=dz;
            ResidentClothesContact(p,oldX,oldZ);
            p.repick=p.Gap(oldX,oldZ)<dt*.12f?p.repick+dt:0;
            if(p.repick>1.3f)
            {
                if(p.escort)p.delayed+=1.35f;
                p.activity="Route blocked";p.task=0;p.waitRoute=0;
                if(!p.team && !p.escort){p.wait=1;p.target=null;}
                p.repick=0;
            }
        }
        bool Fight(Resident p,float dt)
        {
            if(p.reload>0)
            {
                p.reload=Math.Max(0,p.reload-dt);
                if(p.reload==0){int n=Math.Min(6,p.spare);p.spare-=n;p.ammo+=n;}
            }
            bool guard=p.joined && !p.team && p.job==Duty.Guard;
            bool stand=p.team && p.order==Order.Hold;
            float near=guard || p.team && p.order==Order.Attack?10:p.team?6:2.6f;
            Infected target=null;
            foreach(var e in enemies)
            {
                if(e.level!=p.level || e.hp<=0 || e.zooHealthy || e.stair.InFlight)continue;
                float d=p.Gap(e.x,e.z);if(d>near || !VisualClear(p.x,p.z,e.x,e.z))continue;
                target=e;near=d;
            }
            if(guard && ResetWatch(p,target==null?12:near,dt))return true;
            if(target==null)return false;
            ConsiderCompanionAlert(p,target,near);
            p.faceX=target.x-p.x;p.faceZ=target.z-p.z;p.task=0;
            if(CriticalFollower(p))
            {
                // Following/attack-capable field teammates protect themselves
                // when critically wounded. Explicit Stay/Hold/Return are unaffected.
                if(near>2.45f)return false;
                FallBack(p,target,guard,dt);p.activity="Retreating to protect wound";return true;
            }
            if(p.hp<(p.id==2?37:22) || !p.armed || p.wear>=100 || p.team && p.order==Order.Avoid)
            {
                if(near>2)return false;
                FallBack(p,target,guard,dt);p.activity="Retreating";return true;
            }
            if(p.pistol && p.ammo==0 && p.spare>0 && p.reload==0){p.reload=1;return true;}
            if(p.reload>0)
            {
                if(near<2.8f && !stand)FallBack(p,target,guard,dt);
                p.activity="Reloading";return true;
            }
            if(p.pistol && p.ammo==0)p.pistol=false;
            if(near>(p.pistol?9:1.6f))
            {
                if(!guard && (!p.team || p.order==Order.Stay || stand || p.order==Order.Return))return false;
                if(guard && !ClearWatch(p,target.x,target.z)){p.activity="Holding the watch line";return true;}
                Walk(p,target.x,target.z,dt,1.2f);p.activity="Intercepting";return true;
            }
            if(p.pistol && !ClearFriendlyLane(p,target,p.x,p.z))
            {
                bool warned=p.activity=="Holding fire • ally in the way";
                bool moved=FindFiringLane(p,target,guard,dt);
                p.activity=moved?"Changing firing lane":"Holding fire • ally in the way";
                if(!moved && !warned && p.team && Range(p.x,p.z)<7)Tell(p.Name+" is holding fire • clear the lane");
                return true;
            }
            p.activity="Defending";
            if(p.cooldown<=0 && p.hurt<=0)
            {
                p.cooldown=1.3f-.15f*p.Skill(Duty.Guard);p.swing=.42f;p.wear=Math.Min(100,p.wear+2);
                if(p.pistol)p.ammo--;
                Noise(p.x,p.z,p.pistol?28:5,p.pistol?"gun":"swing");
                target.hp-=(int)((p.pistol?56:19+6*p.Skill(Duty.Guard))*(p.hp<50?.65f:1));target.stagger=.24f;target.wind=0;
                if(target.hp<=0){target.intent=Intent.Dead;RecordAmbientDeath(target);}
                if(guard)PracticeDuty(p,Duty.Guard);
            }
            return true;
        }
        void Injure(Resident p,float damage,bool trauma=false,bool flash=true)
        {
            if(p.hp<=0 || damage<=0)return;
            p.hp=Math.Max(0,p.hp-damage);if(flash)p.hurt=.34f;
            if(trauma)MarkResidentTrauma(p,damage);
            CourierIncidentInjury(p);
            if(p.hp<=0)
            {
                p.salvageRun=0;p.team=p.escort=false;if(p.id==HikerRescue.Index)p.seen=true;Milestone(p.Name+" died");
                ObserveLastShiftCasualty(p);
                foreach(var other in camp.people)if(other.joined)other.morale=Math.Max(0,other.morale-18);
            }
        }
        bool HuntResident(Infected e,float playerRange,bool seesPlayer)
        {
            Resident chosen=null;float best=7;
            // Prefer an incumbent only if it is still eligible and visibly near.
            // The radius remains seven units, even with the small focus preference.
            float score=seesPlayer&&playerRange<7?e.QuarryScore(-1,playerRange):7;
            if(camp.claimed||HikerExposed)foreach(var p in camp.people)
            {
                if(!(camp.claimed&&p.Active || p.id==HikerRescue.Index&&HikerExposed) || p.level!=e.level || p.stair.InFlight || p.ride.Seated)continue;
                float d=p.Gap(e.x,e.z);if(d>=7 || e.QuarryScore(p.id+1,d)>=score || !VisualClear(e.x,e.z,p.x,p.z))continue;
                // Quiet Avoid following uses the same existing crouched
                // acquisition radius and actual facing arc as the player.
                // Already alerted hunters, close frontal contacts, guards,
                // ordinary Follow/Attack and forced retreat remain unchanged.
                if(QuietCompanion(p)&&e.intent!=Intent.Hunt&&(d>=3.5f||!e.SeesQuietApproach(p.x-e.x,p.z-e.z,d)))continue;
                best=d;score=e.QuarryScore(p.id+1,d);chosen=p;
            }
            bool merchant=false;
            if(MerchantCanBeHunted && e.zooAnimal==0 && e.level==0 && trader.Gap(e.x,e.z)<7 && e.QuarryScore(-2,trader.Gap(e.x,e.z))<score && VisualClear(e.x,e.z,trader.x,trader.z))
            {chosen=trader;best=trader.Gap(e.x,e.z);merchant=true;}
            if(chosen==null)return false;
            if(e.FieldSearch){e.quarry=merchant?-2:chosen.id+1;e.ResetSweep();}
            e.tx=chosen.x;e.tz=chosen.z;e.intent=Intent.Hunt;e.memory=e.ObservedMemory(3);e.FaceCue(chosen.x-e.x,chosen.z-e.z);
            CallerRelay(e,best);
            if(!e.Calling && best<=1.08f && e.cooldown<=0)
            {if(merchant)HurtMerchant(e.brute?21:12);else Injure(chosen,e.brute?21:12,true);e.cooldown=1.55f;Sound?.Invoke("bite",e.x,e.z);}
            return true;
        }
        void People(float dt)
        {
            UpdateResidentSocial();
            UpdateWaterBreaks();
            foreach(var p in camp.people)if(p.washState!=0&&
                (!p.joined||p.job!=Duty.Rest||p.team||p.escort||p.hp<85||p.bleedRate>0||p.level!=level||p.courier.Active))CancelResidentWash(p);
            BeginCompanionAlert();
            UpdateFormation(dt);
            foreach(var p in camp.people)
            {
                if(p.hp<=0 || p.level!=level || p.stair.Active || p.ride.Active)continue;
                float range=Range(p.x,p.z);
                if(!p.seen && range<8 && VisualClear(X,Z,p.x,p.z)){p.seen=true;Milestone("Survivor spotted • "+p.Name);}
                if(p.id==HikerRescue.Index && !p.Active)p.hurt=Math.Max(0,p.hurt-dt);
                if(!p.Active || range>33 && !p.team && !p.escort)continue;
                p.hurt=Math.Max(0,p.hurt-dt);p.swing=Math.Max(0,p.swing-dt);p.cooldown-=dt;
                p.faceX=p.faceZ=0;
                var home=Base(p.homeId);
                bool localAdmission=p.escort&&p.id==2&&MercyAdmissionsArrival(p,home);
                if(p.escort && !p.EscortScouting && level==0 && (localAdmission||p.Gap(home.GateX,home.GateZ)<2.4f || home==camp && p.Gap(-6,0)<2.4f))
                FinishEscortArrival(p,home,localAdmission?"Emily checked in at Mercy admissions":null);
                if(EscapeHeat(p,dt) || Fight(p,dt)){EndCivilianCover(p);EndFollowerBreak(p);CancelResidentWash(p);continue;}
                if(TryCivilianCover(p,home,dt))continue;
                if(p.courier.Active){CourierLocal(p,dt);continue;}
                if(TryFollowerBreak(p,dt))continue;
                FieldNeedTick(p,dt,range);
                // Threats, fire and real wounds are processed above even
                // while asking Emily to wait. Never grant scripted immunity.
                if(p.EscortScouting){p.activity="Waiting while you scout";continue;}
                if(p.team && p.order!=Order.Return)p.activity=FieldRestSafe(p)?"Resting under cover":p.order.ToString();
                if(p.team && p.order==Order.Return)
                {
                    if(level!=0){p.activity="Waiting for stairs";continue;}
                    if(p.Gap(home.GateX,home.GateZ)<1.8f){p.team=false;p.order=Order.Follow;Milestone(p.Name+" returned");}
                    else Walk(p,home.GateX,home.GateZ,dt,1);
                }
                else if(p.Following)
                {
                    if(FormationFollower(p)){FollowFormation(p,dt);continue;}
                    if(p.escort)
                    {
                        p.activity="Escorting to "+home.Name;
                        // Hurt evacuees really move more slowly. Warn at a
                        // shorter physical gap while they are vulnerable, but
                        // do not teleport them, stop attacks or grant healing.
                        bool woundedLag=p.aided&&(p.hp<40||p.bleedRate>0||p.woundSeverity>=50)&&range>7;
                        if(range>16 || p.repick>1 || woundedLag)p.delayed+=dt;else if(range<4)p.delayed=0;
                        if(p.delayed>2){
                            Tell(p.Name+(woundedLag&&range<=16?" is falling behind • slow down":" needs help • check the map and open the route"));
                            p.delayed=-13;
                        }
                    }
                    float dx=X,dz=Z;
                    float flank=p.id%2==0?1:-1;
                    float a=X-FaceX*.95f+FaceZ*flank,b=Z-FaceZ*.95f-FaceX*flank;
                    if(range>2 && Free(a,b) && Clear(p.x,p.z,a,b) && Clear(X,Z,a,b))
                    {Walk(p,a,b,dt,.22f);continue;}
                    if(range<.8f){dx=p.x+(p.id%2==0?1:-1);dz=p.z+.5f;}
                    Walk(p,dx,dz,dt,range<.8f?.2f:1.25f+.27f*(p.id%2));
                }
                else if(p.team)
                {
                    if(p.order==Order.Move)Walk(p,p.aimX,p.aimZ,dt,.3f);
                }
                else if(p.joined)
                {
                    simulation=home;
                    try{DutyStep(p,dt,false);}finally{simulation=null;}
                }
            }
            FinishCompanionAlert(dt);
            CompanionCareAdvice(dt);
        }
    }
}
