using System;
namespace Greywood
{
    // Optional, local scenario. Actual actors, doors, alarms, supplies and
    // settlement services remain the authoritative existing game state.
    public sealed partial class Expedition
    {
        public const int LastShiftTracking=50;
        public const string LastShiftRead="Read the last shift ledger",LastShiftEvacuate="Plan quiet evacuation",LastShiftWard="Plan local ward recovery",LastShiftManual="Manual pharmacy release";
        public int lastShiftPlan,lastShiftReleasePath,lastShiftOutcome,lastShiftBase=-1;
        public bool lastShiftDiscovered,lastShiftReservedKit;
        public float lastShiftFiledAt,lastShiftReserveUsedAt;
        public int lastShiftReservePatient=-1;
        [NonSerialized] bool lastShiftManualWorking,mercyFrontBreachHeard;
        public const string MercyBreachCue="Mercy front breach heard • keep the divider closed";
        public const string MercyRearScoutAdvice="Keep both exits closed. Give Emily time to move away if possible; check the rear exit from inside.";
        public const string MercyBreachJournalAdvice="Front breach heard. Keep the divider closed; inspect the rear exit before crossing.";
        // Local knowledge is acquired only by the real nearby breach sound.
        // No enemy position, remote damage check, immunity or saved quest flag.
        bool MercyRearPatientPartition(Resident p)
        {
            if(!LastShiftActive||p==null||p!=LastShiftEmily||p.hp<=0||(!p.joined&&!p.escort)||
                p.homeId!=Parcel.Mercy||level!=0||p.level!=0)return false;
            var h=ByKey(Parcel.Mercy);var d=h?.items.Find(f=>f.id==Parcel.MercyTriageDoor);
            return h!=null&&Base(h.id)?.claimed==true&&h.Contains(X,Z)&&h.Contains(p.x,p.z)&&
                h.Room(X,Z)>0&&h.Room(p.x,p.z)>0&&d!=null&&d.Solid&&!d.state.broken;
        }
        internal bool ObserveMercyFrontBreach(Fitting door)
        {
            if(door==null||door.house?.id!=Parcel.Mercy||door.kind!=Fixture.Door||
                level!=0||Range(door.X,door.Z)>=12||!door.state.broken)return false;
            mercyFrontBreachHeard=true;
            return MercyRearPatientPartition(LastShiftEmily);
        }
        internal void ClearMercyFrontBreach(Fitting door)
        {
            if(door?.house?.id==Parcel.Mercy&&door.kind==Fixture.Door&&!door.state.broken&&door.Solid)
                mercyFrontBreachHeard=false;
        }
        public bool MercyRearHoldScoutAdvice(Resident p)=>p?.EscortScouting==true&&MercyRearPatientPartition(p);
        public bool MercyRearBreachRisk=>mercyFrontBreachHeard&&MercyRearPatientPartition(LastShiftEmily);
        public const string MercyInspectRearObjective="Inspect the rear exit before crossing";
        // A local advisory waypoint ends inside the actual rear window, not
        // through it. Never substitute an enemy position or promise clearance.
        // Explicit scouting/resupply navigation retains its existing priority.
        bool MercyRearRiskInspection(out float x,out float z)
        {
            x=z=0;
            if(!MercyRearBreachRisk||LastShiftEmily?.joined!=true||LastShiftCanFile)return false;
            var h=ByKey(Parcel.Mercy);var rear=h?.Find(Fixture.Window);
            if(rear==null||rear.state.removed)return false;
            x=rear.X;z=rear.Z-1.15f;
            return h.Contains(x,z)&&h.Room(x,z)>0;
        }
        public bool MercyDividerBreachWarning(Fitting door)=>MercyRearBreachRisk&&door?.id==Parcel.MercyTriageDoor&&
            door.house?.id==Parcel.Mercy&&!door.state.boarded&&!door.state.open&&Range(door.X,door.Z)<2;

        public const string MercyRearExitCue="Emily waits inside • check the rear exit first";
        [NonSerialized] float mercyRearImpactHeardAt=-1;
        internal void ObserveMercyRearImpact(Fitting target)
        {
            // Only a real local siege impact at the authored rear window.
            // Remember hearing, not the position/identity of unseen actors.
            if(!LastShiftActive||target?.kind!=Fixture.Window||target.house?.id!=Parcel.Mercy||
                target.house.Find(Fixture.Window)!=target||level!=target.house.Level||Range(target.X,target.Z)>=6)return;
            mercyRearImpactHeardAt=MealNow;
        }
        public bool MercyRearImpactRecent=>mercyRearImpactHeardAt>=0&&MealNow>=mercyRearImpactHeardAt&&MealNow-mercyRearImpactHeardAt<=18;
        public string MercyRearExitStatus=>MercyRearImpactRecent?"Rear impacts heard • Emily waits inside":MercyRearExitCue;
        // This warning is grounded in the physically exposed held or admitted patient,
        // not in knowledge of an unseen infected. No action is forbidden.
        public bool MercyRearExitChoice(Fitting o)
        {
            var patient=LastShiftEmily;
            return (MercyRearHoldScoutAdvice(patient)||patient?.joined==true&&MercyRearPatientPartition(patient))&&o?.kind==Fixture.Window&&o.house?.id==Parcel.Mercy&&
                o.house.Find(Fixture.Window)==o&&o.Solid&&(o.state.boarded||!o.state.broken)&&Range(o.X,o.Z)<2;
        }
        string MercyRearExitInspection(Fitting rear)=>MercyRearImpactRecent?
            "Recent impacts heard at the rear window. Do not assume it is clear.":rear.state.boarded?
            "Barricade blocks the view. Opening may expose Emily.": "A closed window is not clearance. Check what you see and hear.";
        // Original standing lamps are finite salvage alternatives. A player
        // chooses real loss of light in exchange for one carried scrap, not
        // an invented reward or a waiver of the hospital security conditions.
        public const string MercyLampSalvageAction="Salvage lamp";
        public bool MercyLampSalvageOffered(Fitting o)
        {
            if(!LastShiftActive||o?.house==null||o.kind!=Fixture.Lamp||o.state.removed||o.state.spent||o.state.broken||
                o.house.id is not (Parcel.Mercy or Parcel.WardFloor))return false;
            return ByKey(o.house.id)==o.house&&o.house.Find(Fixture.Lamp)==o;
        }
        bool MercyLampSalvageSafe(Fitting o)=>MercyLampSalvageOffered(o)&&!o.state.on&&health>0&&driver==0&&boarding==0&&
            !WalkingStairs&&climb<=0&&!HandsBusy&&!Combat&&o.house.Level==level&&o.house.Contains(X,Z)&&
            Range(o.X,o.Z)<1.9f&&o.house.Sight(X,Z,o.X,o.Z)&&
            !enemies.Exists(e=>e.hp>0&&!BabyPassive(e)&&!e.zooHealthy&&e.level==level&&Range(e.x,e.z)<4);
        public string SalvageMercyLamp(Fitting o)
        {
            if(!MercyLampSalvageOffered(o))return "No salvageable Mercy lamp";
            if(o.state.on)return "Switch the lamp off first";
            if(!MercyLampSalvageSafe(o))return "Approach the lamp safely";
            if(!bag.Copy().Add(Item.Parts))return "Pack full";
            Noise(o.X,o.Z,8,"rustle");Advance(4);
            if(!MercyLampSalvageSafe(o))return "Lamp salvage interrupted";
            if(!bag.Add(Item.Parts))return "Pack full";
            o.state.spent=true;o.state.removed=true;Changed(o);Refresh(true);
            LogEntry("Mercy lamp salvaged • light lost");
            return "Recovered one scrap • lamp removed";
        }
        public bool LastShiftDiscovered=>lastShiftDiscovered;
        // A resident already inside a claimed hospital may check in at the
        // original admissions desk. Do not force them through the exterior
        // gate. This uses the same reserved bed and normal arrival transition.
        public bool MercyLocalAdmissions(Resident p)
        {
            if(p==null||p.id!=2||!p.escort||p.homeId!=Parcel.Mercy||p.hp<=0||
                level!=0||p.level!=0||!LastShiftActive||p!=LastShiftEmily)return false;
            var h=ByKey(Parcel.Mercy);
            return h!=null&&Base(h.id)?.claimed==true&&h.Contains(X,Z)&&h.Contains(p.x,p.z);
        }
        public bool MercyAdmissionsPosition(out float x,out float z)
        {
            x=z=0;var note=LastShiftAdmissions;if(note==null)return false;
            // Walkable aisle immediately east of the authored west desk.
            x=note.X+1.45f;z=note.Z+.35f;return true;
        }
        // Both intake paths share the exact local safety/reservation gate.
        // The rear alternative does not waive any danger or award extra supplies.
        string MercyIntakeBlocker(Resident p,Settlement home,bool heldReview=false)
        {
            if(!MercyLocalAdmissions(p)||p.EscortScouting&&!heldReview||p.stair.Active||p.ride.Active||
                WalkingStairs||driver!=0||boarding!=0||climb>0||health<=0||
                home==null||BedsUsed(home,true)>home.Capacity)return "Resume the local escort first";
            var door=home.house.Find(Fixture.Door);
            if(door==null||!door.Solid||door.state.broken)return "Secure the hospital entrance";
            if(fires.Exists(f=>f.Active&&f.building==home.house.id))return "Extinguish the hospital fire";
            if(Combat||enemies.Exists(e=>e.hp>0&&e.level==0&&
                (home.house.Contains(e.x,e.z)||Range(e.x,e.z)<4||p.Gap(e.x,e.z)<4)))
                return "Check-in paused: danger nearby";
            return "";
        }
        bool MercyAdmissionsArrival(Resident p,Settlement home)
        {
            if(MercyIntakeBlocker(p,home).Length>0||!MercyAdmissionsPosition(out float x,out float z))return false;
            return Range(x,z)<1.5f&&p.Gap(x,z)<2.25f&&Range(p.x,p.z)<2.6f&&
                Clear(X,Z,p.x,p.z)&&Clear(X,Z,x,z)&&Clear(p.x,p.z,x,z);
        }
        public string MercyRearIntakeBlocker(Resident p)=>MercyRearIntakeBlocker(p,false);
        string MercyRearIntakeBlocker(Resident p,bool heldReview)
        {
            var home=Base(Parcel.Mercy);
            if(!MercyLocalAdmissions(p)||!p.aided||home==null)return "Resume the local escort first";
            var h=home.house;
            // The original ledger names the rear treatment bay. Only the
            // actual ground-floor space around that bay can be used.
            float x=h.x-1.3f,z=h.z+2.58f;
            if(h.Room(X,Z)==0||h.Room(p.x,p.z)==0||Range(x,z)>2.3f||
                p.Gap(x,z)>2.75f||Range(p.x,p.z)>2.6f||
                !Clear(X,Z,p.x,p.z)||!Clear(X,Z,x,z)||!Clear(p.x,p.z,x,z))
                return "Return together to the rear treatment bay";
            var divider=h.items.Find(o=>o.id==Parcel.MercyTriageDoor);
            if(divider==null||!divider.Solid||divider.state.broken)return "Close the triage divider for rear intake";
            if(heldReview)
            {
                var rear=h.Find(Fixture.Window);
                if(rear==null||!rear.Solid||rear.state.broken)return "Secure the rear window before check-in";
            }
            return MercyIntakeBlocker(p,home,heldReview);
        }
        public bool MercyHeldReviewAvailable(Resident p)=>p?.EscortScouting==true&&MercyLocalAdmissions(p)&&p.aided;
        public string MercyHeldReviewBlocker(Resident p)=>MercyHeldReviewAvailable(p)?MercyRearIntakeBlocker(p,true):"Resume the local escort first";
        string ReviewHeldRearIntake(Resident p)
        {
            string blocker=MercyHeldReviewBlocker(p);if(blocker.Length>0)return blocker;
            // Same physical arrival and danger gate; the patient need not
            // follow into danger just to request this deliberate local check.
            EndCivilianCover(p);p.order=Order.Follow;
            FinishEscortArrival(p,Base(Parcel.Mercy),"Emily checked in at the rear ward");
            return "Emily checked in at the rear ward";
        }
        public bool MercyRearIntakeReady(Resident p)=>MercyRearIntakeBlocker(p).Length==0;
        // A reserved local bed does not itself settle Emily. In the real
        // rear room with the divider intact, guide both actors toward the
        // existing treatment bay instead of sending them to the exterior.
        public bool MercyLocalRearShelter(Resident p)
        {
            if(!MercyLocalAdmissions(p)||!p.aided)return false;
            var h=ByKey(Parcel.Mercy);var divider=h.items.Find(o=>o.id==Parcel.MercyTriageDoor);
            var door=h.Find(Fixture.Door);
            return h.Room(X,Z)>0&&h.Room(p.x,p.z)>0&&divider!=null&&divider.Solid&&!divider.state.broken&&door!=null&&door.Solid&&!door.state.broken;
        }
        public bool MercyRearIntakeApproach(Resident p)=>MercyLocalRearShelter(p)&&
            MercyIntakeBlocker(p,Base(Parcel.Mercy)).Length==0&&MercyRearIntakeBlocker(p)=="Return together to the rear treatment bay";
        string MercyRearCheckIn(Resident p)
        {
            string blocker=MercyRearIntakeBlocker(p);if(blocker.Length>0)return blocker;
            var home=Base(Parcel.Mercy);
            FinishEscortArrival(p,home,"Emily checked in at the rear ward");
            return "Emily checked in at the rear ward";
        }
        public string MercyIntakeAdvice(Resident p)
        {
            var home=Base(Parcel.Mercy);
            if(!MercyLocalAdmissions(p))return "Scout the exit before bringing Emily outside.";
            string blocker=MercyIntakeBlocker(p,home);
            if(blocker=="Check-in paused: danger nearby")return "Check-in paused: danger nearby. Scout without Emily.";
            if(blocker.Length>0)return blocker;
            if(MercyRearIntakeApproach(p))return "Move together to the rear treatment bay; stay inside.";
            return "Use admissions, or close the triage divider for rear intake.";
        }
        public bool CanScoutMercyEscort(Resident p)=>LastShiftActive&&p==LastShiftEmily&&p.escort&&!p.EscortScouting&&
            p.hp>0&&p.level==level&&!p.stair.Active&&!p.ride.Active&&health>0&&driver==0&&boarding==0&&!WalkingStairs&&
            Range(p.x,p.z)<2.6f&&Clear(X,Z,p.x,p.z)&&!Combat;
        string PauseMercyEscort(Resident p)
        {
            if(!CanScoutMercyEscort(p))return "Scout only from a safe place beside Emily";
            mercyResupply=false;p.order=Order.Stay;p.delayed=0;p.civilianRetry=0;p.activity="Waiting while you scout";
            return "Emily will wait here; her bed is reserved";
        }
        // A rescue can genuinely fail. Actor death is already persisted in
        // resident state; never invent a completion, respawn, or new save flag.
        public bool LastShiftFailed=>lastShiftDiscovered&&lastShiftOutcome==0&&LastShiftEmily?.hp<=0;
        public bool LastShiftActive=>lastShiftDiscovered&&lastShiftOutcome==0&&!LastShiftFailed;
        const string LastShiftLoss="Mercy: Emily did not survive";
        public bool LastShiftManualWorking=>lastShiftManualWorking&&searching!=null;
        public int LastShiftRow=>IrisReturnRow+(IrisReturnDiscovered?1:0);
        Fitting LastShiftAdmissions=>ByKey(Parcel.Mercy)?.Find(Fixture.Note);
        Resident LastShiftEmily=>camp.people.Find(p=>p.id==2);
        public bool LastShiftNote(Fitting o)=>o!=null&&o.kind==Fixture.Note&&o.house?.id==Parcel.Mercy&&o==LastShiftAdmissions;
        public bool LastShiftManualOffered(Fitting o)=>lastShiftDiscovered&&lastShiftOutcome==0&&staffPass&&o!=null&&o==ByKey(Parcel.WardFloor)?.Find(Fixture.Medicine)&&o.state.locked&&!o.state.removed&&!o.house.Power;
        public string LastShiftLabel=>LastShiftFailed?LastShiftLoss:lastShiftOutcome switch{1=>"Emily evacuated to a settlement",2=>"Emily supports the Mercy ward",_=>lastShiftPlan==1?"Evacuation planned":lastShiftPlan==2?"Ward recovery planned":"Open"};
        // An initial plan is historical intention, not a constraint on a
        // rescue destination actually chosen through the survivor dialogue.
        // Once escorting/settled, guide the real path and retain the plan.
        bool LastShiftActualWard
        {
            get
            {
                var p=LastShiftEmily;
                return p!=null&&(p.joined||p.escort)?p.homeId==Parcel.Mercy:lastShiftPlan==2;
            }
        }
        public string LastShiftObjective
        {
            get
            {
                if(!LastShiftActive)return LastShiftLabel;
                if(lastShiftPlan==0)return "Choose a response at Mercy admissions";
                if(LastShiftCanFile)return "Record the shift with Emily";
                var p=LastShiftEmily;
                var home=p==null?null:Base(p.homeId);
                if(p?.EscortScouting==true)return "Return to Emily after scouting";
                if(MercyRearRiskInspection(out _,out _))return MercyInspectRearObjective;
                if(p?.escort==true&&home!=null)
                    return MercyLocalAdmissions(p)?
                        (MercyRearIntakeReady(p)?"Check Emily in at the rear ward":MercyRearIntakeApproach(p)?"Approach the rear treatment bay together":"Escort Emily to Mercy admissions"):
                        "Escort Emily to "+home.Name;
                if(p?.joined==true&&home!=null&&!LastShiftActualWard)return "Meet Emily safely at "+home.Name;
                if(LastShiftActualWard)return LastShiftWardObjective;
                if(p==null||!p.talked)return "Speak with Emily in the rear ward";
                if(!p.aided)return "Bring a bandage to Emily";
                return "Choose a claimed evacuation shelter";
            }
        }
        public string LastShiftInboxStatus
        {
            get
            {
                var p=LastShiftEmily;
                if(!LastShiftActive||lastShiftPlan==0)return LastShiftLabel;
                if(p?.EscortScouting==true)return "Escort paused for scouting";
                if(p?.escort==true)return "Evacuation under way";
                if(p?.joined==true)return LastShiftActualWard?"Ward resident settled":"Evacuation reached shelter";
                return LastShiftLabel;
            }
        }
        public string LastShiftInstruction
        {
            get
            {
                if(lastShiftOutcome!=0)return lastShiftReservedKit?"Emily made it to shelter. You left a medical kit in the settlement supplies for the next emergency.":"Emily made it to shelter. You kept the medical supplies for the road ahead.";
                if(LastShiftFailed)return "Emily was lost before the rescue could be recorded. You can still explore and restore Mercy, but there is no completed rescue or medical reserve to claim.";
                if(lastShiftPlan==0)return "The admissions ledger names Emily in the rear ward. Choose a quiet evacuation or a local ward response; do not assume the front corridor is safe.";
                var p=LastShiftEmily;
                if(MercyRearHoldScoutAdvice(p))return MercyRearScoutAdvice;
                if(MercyRearBreachRisk&&p?.joined==true)return MercyBreachJournalAdvice;
                if(p?.EscortScouting==true)return MercyLocalRearShelter(p)?
                    "Mercy bed reserved. Resume together toward the rear treatment bay when safe. Emily can still be injured.":
                    "Scout the exit or return home for supplies. Emily may seek cover, but can still be injured. Her reserved bed remains until the escort ends.";
                if(p?.escort==true)return MercyLocalAdmissions(p)?
                    (MercyRearIntakeReady(p)?"Stay close to Emily. Rear ward check-in is available in the resident panel. Do not leave the building.":
                    MercyRearIntakeApproach(p)?"Move together to the rear treatment bay; stay inside.":
                    "Stay close to Emily. Use admissions or close the triage divider for rear ward check-in. Scout ahead if unsafe."):
                    "Stay close to Emily. Open doors and walk stairs together. Stop somewhere safe to treat injuries before continuing to the reserved shelter gate.";
                if(LastShiftCanFile&&LastShiftActualWard)return "The ward has produced medical supplies. Meet Emily safely at Mercy to record the recovery and decide whether to reserve a kit.";
                if(LastShiftCanFile||p?.joined==true&&!LastShiftActualWard)return "Emily has reached her shelter. Meet her safely to record the actual rescue; decide whether to keep or reserve a medical kit.";
                if(!LastShiftActualWard)return "Use the rear window or front entrance, treat Emily with a bandage and escort her to a claimed settlement. Meet her safely there to record the outcome; you may keep or donate a kit.";
                // The short journal follows the same real prerequisite that
                // drives the objective and map; never direct a settled
                // resident back through a completed admissions/pharmacy step.
                return LastShiftWardObjective switch {
                    "Enter Mercy Hospital" or "Return to ground floor" or "Take the east stairs" or "Open the ICU corridor door" or "Cross the ICU corridor door" or
                    "Restore the ICU breaker upstairs" or "Release the pharmacy lock" or "Manual release or restore power" or "Recover the pharmacy and staff Mercy" =>
                        "Use the east stairs and the ICU corridor door. Restore power or spend scrap on the manual release if offered.",
                    "Isolate the pharmacy security alarm" =>
                        "The pharmacy alarm is active. Return through the ICU door to the isolator before the ward can recover.",
                    "Claim Mercy Hospital ground floor" =>
                        "Return to the ground floor. Secure the front entrance and claim Mercy from inside.",
                    "Secure the hospital entrance"=>bag.Count(Item.Parts)==0&&ByKey(Parcel.Mercy)?.Find(Fixture.Door)?.state.broken==true&&
                       (MercyLampSalvageOffered(ByKey(Parcel.Mercy)?.Find(Fixture.Lamp))||MercyLampSalvageOffered(ByKey(Parcel.WardFloor)?.Find(Fixture.Lamp)))?
                       "Repair needs scrap. Salvage a switched-off Mercy lamp if safe, or bring scrap; the light will be lost.":
                       "Mercy is not secure yet. Secure the front entrance before restoring the medical service.",
                    "Close the upper ward door"=>"Mercy is not secure yet. Return through the stairs and close the ICU corridor door.",
                    "Clear infected from Mercy and the ward"=>"Mercy is not secure yet. Check the yards and both floors. Choose a scouting location or return later.",
                    "Extinguish the hospital fire"=>"Mercy is not secure yet. Deal with the fire before restarting the medical service.",
                    "Settle Emily at claimed Mercy" =>
                        "Find Emily in the rear ward. Give her the required aid and choose claimed Mercy as her shelter; walk to its gate together.",
                    "Install the medical workbench at an aid station" or "Build and fuel a hospital generator" or "Queue a medical supply batch" =>
                        LastShiftMissingSupplyWeight>Math.Max(0,bag.limit-bag.Load)?
                            "The missing supplies will not all fit in your pack. Stage materials in the claimed Mercy locker over several trips.":
                            "Use the carried or Mercy locker supplies to build and fuel the service. Pay only for the unfinished steps.",
                    "Repair or rebuild the medical workbench's aid station" =>
                        "Repair the existing aid station or rebuild it before resuming the ward service.",
                    "Assign a healthy medic to the aid station" or "Wait for medic to reach the workbench" or "Medic is treating wounded residents first" =>
                        "The clinic needs a healthy available medic at the workbench. Let urgent resident care finish before production.",
                    "Await the staffed medical batch" =>
                        "The batch has been paid for. Keep Mercy secure and powered while the medic works.",
                    "Make room for 2 bandages and 1 salve" =>
                        "The paid medical batch is ready. Make space in Mercy storage for the whole batch; do not pay again.",
                    "Receive the completed medical batch" =>
                        "The paid medical batch is ready to be delivered to Mercy storage.",
                    "Meet Emily safely at Mercy" =>
                        "The medical service has produced a batch. Find a safe moment to meet Emily at Mercy and record the recovery.",
                    _ => "Follow Mercy's current service requirement. Any completed steps stay recorded."
                };
            }
        }
        // Preparation counts only carried supplies and the existing Mercy
        // settlement stores, never the player's distant Greywood locker.
        // Materials already committed to placed facilities aren't charged again.
        public bool LastShiftShowPreparation=>LastShiftActive&&lastShiftPlan!=0&&LastShiftActualWard&&LastShiftEmily?.escort!=true&&mercyClinicBatches==0;
        // The local overview helps stage one real expedition load at a time.
        // Never show a Mercy supply board inside another settlement or after
        // the real rescue has switched away from ward recovery.
        public bool LastShiftShowWardSupplyOverview=>LastShiftShowPreparation&&Current.id==Parcel.Mercy&&Current.claimed&&AtCamp;
        public int LastShiftFreePackWeight=>Math.Max(0,bag.limit-bag.Load);
        public (int plank,int scrap,int fuel,int cloth,int herbs,int water) LastShiftPreparation
        {
            get
            {
                if(!LastShiftShowPreparation)return (0,0,0,0,0,0);
                var site=MercyClinicSource;int wood=0,parts=0;
                foreach(var kind in new[]{Facility.Infirmary,Facility.Generator})
                {
                    if(site?.sites.Exists(s=>s.kind==kind)==true)continue;
                    var cost=PlanCost.All[(int)kind];wood+=cost.wood;parts+=cost.scrap;
                }
                if(!mercyClinicInstalled){wood++;parts+=2;}
                int Available(Item item)=>bag.Count(item)+(site?.stores.Count(item)??0);
                int Missing(Item item,int needed)=>Math.Max(0,needed-Available(item));
                int fuel=Missing(Item.Fuel,site?.diesel>0?0:1);
                bool batchPaid=mercyClinicPending;
                return (Missing(Item.Wood,wood),Missing(Item.Parts,parts),fuel,
                    Missing(Item.Cloth,batchPaid?0:2),Missing(Item.Herbs,batchPaid?0:1),
                    Math.Max(0,(batchPaid?0:1)-(site?.water??0)-Available(Item.Water)));
            }
        }
        // A conservative weight-only lower bound for the still missing
        // supplies. Stack slots or additional survival gear can require more
        // trips; do not promise that a load will fit just because weight does.
        public int LastShiftMissingSupplyWeight
        {
            get
            {
                var n=LastShiftPreparation;
                return n.plank*Pack.Weight[(int)Item.Wood]+n.scrap*Pack.Weight[(int)Item.Parts]+
                    n.fuel*Pack.Weight[(int)Item.Fuel]+n.cloth*Pack.Weight[(int)Item.Cloth]+
                    n.herbs*Pack.Weight[(int)Item.Herbs]+n.water*Pack.Weight[(int)Item.Water];
            }
        }
        public string LastShiftReleaseLabel=>lastShiftReleasePath==2?"Manual release used":lastShiftReleasePath==1?"Powered release used":"Pharmacy route not recorded";
        public string LastShiftCompactReleaseLabel=>lastShiftReleasePath==2?"Release: manual":lastShiftReleasePath==1?"Release: power":"Release: unrecorded";
        bool LastShiftNear(Fitting o)=>o!=null&&o.house?.Level==level&&health>0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&Range(o.X,o.Z)<2&&!o.state.removed&&
            (!LastShiftNote(o)||o.house.Contains(X,Z)&&o.house.Sight(X,Z,o.X,o.Z));
        void ReadLastShift(Fitting o)
        {
            if(!LastShiftNote(o)||!LastShiftNear(o)||lastShiftDiscovered)return;
            Act(o,"Inspect"); // preserve the existing staff pass, personal and field-lead hooks
            lastShiftDiscovered=true;
            LogEntry("Mercy last shift • Emily was sheltering near the rear ward");
            if(LastShiftFailed)ObserveLastShiftCasualty(LastShiftEmily);
            else Tell("Mercy last shift • choose evacuation or ward recovery");
        }
        void ObserveLastShiftCasualty(Resident p)
        {
            if(p!=LastShiftEmily||!LastShiftFailed)return;
            if(tracking==LastShiftTracking)tracking=0;
            LogEntry(LastShiftLoss);Tell(LastShiftLoss);
        }
        void PlanLastShift(Fitting o,int plan)
        {
            if(!LastShiftActive||!LastShiftNote(o)||!LastShiftNear(o)||(plan!=1&&plan!=2))return;
            lastShiftPlan=plan;Tell(LastShiftLabel);
        }
        void BeginLastShiftManual(Fitting o)
        {
            if(!LastShiftManualOffered(o)||!LastShiftNear(o)||HandsBusy)return;
            if(bag.Count(Item.Parts)<1){Tell("Need one scrap for the manual release");return;}
            lastShiftManualWorking=true;searching=o;period=remaining=4.5f;
            // Local mechanical disturbance: no free quiet lock bypass.
            Noise(o.X,o.Z,10,"knock");Tell("Working on the manual pharmacy release");
        }
        void CompleteLastShiftManual(Fitting o)
        {
            lastShiftManualWorking=false;
            if(!LastShiftManualOffered(o)||!LastShiftNear(o)||damageFlash>0){Tell("Manual release interrupted");return;}
            if(!bag.Take(Item.Parts)){Tell("Need one scrap for the manual release");return;}
            o.state.locked=false;o.state.open=true;Changed(o);Refresh(true);
            pharmacyOpened=true;lastShiftReleasePath=2;
            // The same alarm circuit is armed. It is silent only as long as
            // this real ward stays unpowered; restoring power can wake it.
            ArmAlarm(Parcel.WardFloor);Noise(o.X,o.Z,12,"knock");
            LogEntry("Mercy pharmacy manually released • alarm armed, power off");
            Tell("Manual release complete • one scrap used");
        }
        void ObserveLastShiftPoweredRelease(){if(lastShiftDiscovered&&lastShiftOutcome==0&&lastShiftReleasePath==0)lastShiftReleasePath=1;}
        int LastShiftReadyOutcome()
        {
            if(!LastShiftActive||HandsBusy||Combat||level!=0||driver!=0||boarding!=0||WalkingStairs)return 0;
            var p=LastShiftEmily;var b=p==null?null:Base(p.homeId);
            if(p==null||!p.joined||p.hp<=0||p.level!=0||p.team||p.escort||p.ride.Active||p.courier.Active||
                b==null||!b.claimed||p.Gap(b.X,b.Z)>13||Range(p.x,p.z)>=2.6f||!Clear(X,Z,p.x,p.z))return 0;
            if(b.id!=Parcel.Mercy)return 1;
            return mercyClinicBatches>0&&MercyClinicBlocker.Length==0?2:0;
        }
        public bool LastShiftCanFile=>LastShiftReadyOutcome()!=0;
        public string FileLastShift(bool reserve)
        {
            if(lastShiftOutcome!=0)return "Last shift already recorded";
            if(LastShiftFailed)return LastShiftLoss;
            int result=LastShiftReadyOutcome();if(result==0)return "Meet Emily safely at her shelter";
            var b=Base(LastShiftEmily.homeId);
            if(reserve)
            {
                // Copy both real stores before any debit; never duplicate loot,
                // assume a different settlement, or eat the item on failure.
                var dst=b==camp?locker:b.stores;var from=bag.Copy();var to=dst.Copy();
                if(!from.Take(Item.Kit))return "Need a medical kit to reserve";
                if(!to.Add(Item.Kit))return "Make room in the settlement locker";
                bag.Apply(from);dst.Apply(to);
            }
            lastShiftOutcome=result;lastShiftBase=b.id;lastShiftReservedKit=reserve;lastShiftFiledAt=MealNow;
            if(tracking==LastShiftTracking)tracking=0;
            LogEntry(LastShiftLabel);
            if(reserve)LogEntry("Left a medical kit in the settlement supplies");
            return reserve?"Last shift recorded • medical kit reserved":"Last shift recorded • supplies kept";
        }
        // The contribution is fungible stock, not an independently spawned item.
        // Only a later, real appeal in the same settlement can use this choice.
        Pack LastShiftReserveStore
        {
            get
            {
                var b=Base(lastShiftBase);
                return b==null||!b.claimed?null:b==camp?locker:b.stores;
            }
        }
        public bool LastShiftReserveUsed=>lastShiftReserveUsedAt>0&&lastShiftReservePatient>=0&&lastShiftReservePatient<camp.people.Count;
        public string LastShiftReserveResident=>LastShiftReserveUsed?camp.people[lastShiftReservePatient].Name:"";
        public bool LastShiftReserveAvailable=>lastShiftOutcome!=0&&lastShiftReservedKit&&!LastShiftReserveUsed&&
            medicalAppealOpenedAt>lastShiftFiledAt&&medicalAppealOpenedAt<=MealNow&&MedicalAppealActive&&
            medicalAppealBase==lastShiftBase&&MedicalSettled(MedicalPatient,MedicalAppealBase)&&MedicalCritical(MedicalPatient)&&
            LastShiftReserveStore?.Count(Item.Kit)>0;
        public string UseLastShiftReserve()
        {
            if(!LastShiftReserveAvailable)return "Last Shift reserve unavailable";
            var p=MedicalPatient;var b=MedicalAppealBase;var store=LastShiftReserveStore;
            // The ordinary appeal also permits pack-funded care outside camp.
            // A reserve action must instead debit this exact local settlement.
            if(simulation!=null||!AtCamp||Current!=b||Stores!=store||health<=0||HandsBusy)
                return "Return to the settlement to use its reserve";
            if(level!=p.level||driver!=0||boarding!=0||WalkingStairs||climb>0||Range(p.x,p.z)>2.6f||!Clear(X,Z,p.x,p.z))
                return "Approach the injured resident";
            if(Combat||CourierThreat(p.x,p.z,3))return "Clear threats before treating the resident";
            int stock=store.Count(Item.Kit),pack=bag.Count(Item.Kit);
            float hp=p.hp,wound=p.woundSeverity,bleed=p.bleedRate;
            string result=TreatMedicalAppeal(Item.Kit);
            // Reuse the usual paid care/relationship/practice path; never award
            // a new resource or an extra quest reward for the historical record.
            if(store.Count(Item.Kit)!=stock-1||bag.Count(Item.Kit)!=pack||
                !(p.hp>hp||p.woundSeverity<wound||p.bleedRate<bleed))return result;
            lastShiftReservePatient=p.id;lastShiftReserveUsedAt=MealNow;
            LogEntry("Mercy reserve helped an injured resident");
            return "Last Shift reserve used";
        }
        // Optional physical scouting: player chooses a known authored place,
        // not an enemy locator. The ordinary clinic/escort guards remain the
        // sole authority; a recorded observation is not a security clearance.
        [NonSerialized] int mercyInspection;
        [NonSerialized] bool mercyResupply;
        // Optional navigation only. No free supplies, new bed, remote rescue or immunity.
        public bool MercyResupplyAvailable=>LastShiftActive&&lastShiftPlan!=0&&LastShiftEmily?.EscortScouting==true&&camp.claimed&&health>0;
        public bool MercyResupplyActive=>tracking==LastShiftTracking&&mercyResupply&&MercyResupplyAvailable;
        public bool TrackMercyResupply(){if(!MercyResupplyAvailable)return false;TrackLastShift();mercyResupply=true;return true;}
        public const int MercyInspectionCount=5;
        static readonly string[] mercyInspectionNames={"","Admissions aisle","Rear treatment bay","Front courtyard","Rear service yard","Upper ICU corridor"};
        public bool MercyInspectionAvailable
        {
            get
            {
                var h=ByKey(Parcel.Mercy);var p=LastShiftEmily;
                if(!LastShiftActive||lastShiftPlan==0||LastShiftCanFile||h==null||
                   Range(h.x,h.z)>25||health<=0||p==null||p.escort&&!p.EscortScouting)return false;
                if(p.EscortScouting)return p.Gap(h.x,h.z)<20;
                return LastShiftActualWard&&(MercyClinicBlocker is
                    "Claim Mercy Hospital ground floor" or "Clear infected from Mercy and the ward" or
                    "Secure the hospital entrance" or "Close the upper ward door" or "Extinguish the hospital fire");
            }
        }
        public bool MercyInspectionActive=>tracking==LastShiftTracking&&mercyInspection>=1&&
            mercyInspection<=MercyInspectionCount&&MercyInspectionAvailable;
        public string MercyInspectionName=>MercyInspectionActive?mercyInspectionNames[mercyInspection]:"Scout locations";
        public string LastShiftTrackedObjective=>MercyResupplyActive?"Return home for supplies":MercyInspectionActive?"Scout • "+MercyInspectionName:LastShiftObjective;
        public bool CycleMercyInspection()
        {
            if(!MercyInspectionAvailable)return false;
            int next=MercyInspectionActive?mercyInspection+1:1;
            TrackLastShift();mercyInspection=next>MercyInspectionCount?0:next;return true;
        }
        bool MercyInspectionPoint(out float x,out float z,out int floor)
        {
            x=z=0;floor=0;
            if(!MercyInspectionActive)return false;
            var h=ByKey(Parcel.Mercy);var ward=ByKey(Parcel.WardFloor);
            switch(mercyInspection)
            {
                case 1:return MercyAdmissionsPosition(out x,out z);
                case 2:x=h.x-1.3f;z=h.z+2.58f;return true;
                case 3:var entrance=h.Find(Fixture.Door);if(entrance==null)return false;x=entrance.X;z=entrance.Z-1.45f;return true;
                case 4:var window=h.Find(Fixture.Window);if(window==null)return false;x=window.X;z=window.Z+1.45f;return true;
                case 5:if(ward==null)return false;floor=ward.Level;x=ward.x;z=ward.Divider-1.05f;return true;
                default:return false;
            }
        }
        public bool MercyInspectionCanRecord
        {
            get
            {
                if(!MercyInspectionPoint(out float x,out float z,out int floor)||level!=floor||Range(x,z)>1.25f||
                   driver!=0||boarding!=0||WalkingStairs||climb>0||Combat)return false;
                return Clear(X,Z,x,z);
            }
        }
        public string RecordMercyInspection()
        {
            if(!MercyInspectionCanRecord)return "Observe this location on foot when safe";
            LogEntry("Mercy scout observation • "+MercyInspectionName+" • Observation only, not clearance");
            mercyInspection=0;
            return "Observation recorded; return to the mission";
        }
        bool MercyInspectionDestination(out float x,out float z)
        {
            if(!MercyInspectionPoint(out x,out z,out int floor))return false;
            if(level==floor)return true;
            var h=ByKey(Parcel.Mercy);
            Fitting access=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                h.Contains(X,Z)?h.Find(Fixture.Stairs):h.Find(Fixture.Door);
            if(access==null)return false;x=access.X;z=access.Z;return true;
        }
        public bool TrackLastShift(){if(!LastShiftActive)return false;mercyInspection=0;mercyResupply=false;tracking=LastShiftTracking;pin=-1;ClearGuide();return true;}
        // Guidance follows actual existing geometry and state, not a new
        // quest flag. The player can ignore it and use the other release.
        bool LastShiftWardPrerequisites(Parcel ward)=>!pharmacyOpened||ward?.Power!=true||AlarmLive(AlarmAt(Parcel.WardFloor));
        string LastShiftWardObjective
        {
            get
            {
                if(LastShiftWardPrerequisites(ByKey(Parcel.WardFloor)))
                {LastShiftWardWaypoint(out string objective);return objective;}
                string blocker=MercyClinicBlocker;
                // Service recovery is a real sequence, not a vague loot goal.
                // First secure the location, then settle the existing medic,
                // then expose the actual current workbench/fuel/patient blocker.
                if(LastShiftSiteSecurityBlocker(blocker))return blocker;
                var p=LastShiftEmily;
                if(p!=null&&(!p.joined||p.homeId!=Parcel.Mercy||p.escort))return "Settle Emily at claimed Mercy";
                if(mercyClinicBatches==0&&MercyClinicAwaitingDelivery)
                {
                    string delivery=MercyClinicDeliveryBlocker;
                    return delivery.Length>0?delivery:"Receive the completed medical batch";
                }
                if(blocker.Length>0)return blocker;
                if(mercyClinicBatches==0)return mercyClinicPending?"Await the staffed medical batch":"Queue a medical supply batch";
                return "Meet Emily safely at Mercy";
            }
        }
        static bool LastShiftSiteSecurityBlocker(string blocker)=>blocker is
            "Claim Mercy Hospital ground floor" or "Secure the hospital entrance" or
            "Close the upper ward door" or "Clear infected from Mercy and the ward" or "Extinguish the hospital fire";
        // No hidden infected position is revealed: direct the player to the
        // actual clinical threshold or known location, never to an unseen actor.
        Fitting LastShiftSecurityWaypoint(Parcel h,Parcel ward,string blocker)
        {
            if(h==null||ward==null)return null;
            if(blocker=="Close the upper ward door")
            {
                if(level==ward.Level)return ward.Find(Fixture.InnerDoor);
                if(level!=0)return ByKey(level)?.Find(Fixture.Stairs);
                return h.Contains(X,Z)?h.Find(Fixture.Stairs):h.Find(Fixture.Door);
            }
            if(level!=0)return ByKey(level)?.Find(Fixture.Stairs);
            return h.Find(Fixture.Door);
        }
        Fitting LastShiftWardWaypoint(out string objective)
        {
            var h=ByKey(Parcel.Mercy);var ward=ByKey(Parcel.WardFloor);
            objective="Recover the pharmacy and staff Mercy";
            if(h==null||ward==null)return null;
            if(level!=ward.Level)
            {
                if(level!=0){objective="Return to ground floor";return ByKey(level)?.Find(Fixture.Stairs);}
                if(!h.Contains(X,Z)){objective="Enter Mercy Hospital";return h.Find(Fixture.Door);}
                objective="Take the east stairs";return h.Find(Fixture.Stairs);
            }
            var med=ward.Find(Fixture.Medicine);var panel=ward.Find(Fixture.Panel);var door=ward.Find(Fixture.InnerDoor);
            Fitting target;
            if(AlarmLive(AlarmAt(ward.id)))
            {target=AlarmAt(ward.id);objective="Isolate the pharmacy security alarm";}
            else if(!ward.Power&&(pharmacyOpened||!LastShiftManualOffered(med)||bag.Count(Item.Parts)<1))
            {target=panel;objective="Restore the ICU breaker upstairs";}
            else
            {target=med;objective=ward.Power?"Release the pharmacy lock":"Manual release or restore power";}
            if(target!=null&&door!=null&&(Z<door.Z)!=(target.Z<door.Z))
            {
                objective=door.Solid?"Open the ICU corridor door":"Cross the ICU corridor door";
                return door;
            }
            return target;
        }
        public bool LastShiftDestination(out float x,out float z)
        {
            x=z=0;if(!LastShiftActive)return false;
            if(MercyResupplyActive)
            {
                if(level!=0){var stairs=ByKey(level)?.Find(Fixture.Stairs);if(stairs==null)return false;x=stairs.X;z=stairs.Z;return true;}
                x=camp.GateX;z=camp.GateZ;return true;
            }
            if(MercyInspectionActive&&MercyInspectionDestination(out x,out z))return true;
            var p=LastShiftEmily;var h=ByKey(Parcel.Mercy);var ward=ByKey(Parcel.WardFloor);
            if(lastShiftPlan==0){var note=LastShiftAdmissions;x=note.X;z=note.Z;return true;}
            if(MercyRearRiskInspection(out x,out z))return true;
            // Guide an active escort to the actual reserved gate before
            // asking the player to backtrack for clinical service work.
            if(p?.escort==true)
            {
                if(level!=0){var stairs=ByKey(level)?.Find(Fixture.Stairs);if(stairs==null)return false;x=stairs.X;z=stairs.Z;return true;}
                if(p.EscortScouting){x=p.x;z=p.z;return true;}
                var shelter=Base(p.homeId);if(shelter==null)return false;
                if(MercyLocalAdmissions(p))
                {
                    var entrance=shelter.house.Find(Fixture.Door);
                    if(entrance!=null&&!entrance.Solid){x=entrance.X;z=entrance.Z;return true;}
                    if((MercyRearIntakeReady(p)||MercyRearIntakeApproach(p))&&h!=null){x=h.x-1.3f;z=h.z+2.58f;return true;}
                    return MercyAdmissionsPosition(out x,out z);
                }
                x=shelter.GateX;z=shelter.GateZ;return true;
            }
            if(LastShiftActualWard&&LastShiftWardPrerequisites(ward))
            {
                var f=LastShiftWardWaypoint(out _);
                if(f==null)return false;x=f.X;z=f.Z;return true;
            }
            if(LastShiftActualWard&&LastShiftSiteSecurityBlocker(MercyClinicBlocker))
            {
                var f=LastShiftSecurityWaypoint(h,ward,MercyClinicBlocker);
                if(f==null)return false;x=f.X;z=f.Z;return true;
            }
            if(level!=0){var f=ByKey(level)?.Find(Fixture.Stairs);if(f==null)return false;x=f.X;z=f.Z;return true;}
            if(LastShiftActualWard&&p?.joined==true&&p.homeId==Parcel.Mercy&&!LastShiftCanFile){x=h.x;z=h.z;return true;}
            if(p==null||p.hp<=0)return false;
            if(p.joined||p.escort){var b=Base(p.homeId);if(b==null)return false;x=b.GateX;z=b.GateZ;if(p.joined&&Range(p.x,p.z)<16){x=p.x;z=p.z;}return true;}
            // Ledger gives authored rear-ward clue, not omniscient tracking.
            x=p.seen?p.x:h.x-1.3f;z=p.seen?p.z:h.z+2.58f;return true;
        }
        void RestoreLastShift()
        {
            lastShiftManualWorking=false;mercyInspection=0;mercyResupply=false;mercyRearImpactHeardAt=-1;
            if(!lastShiftDiscovered||lastShiftPlan<0||lastShiftPlan>2||lastShiftReleasePath<0||lastShiftReleasePath>2||lastShiftOutcome<0||lastShiftOutcome>2||
                lastShiftOutcome!=0&&(lastShiftBase<0||float.IsNaN(lastShiftFiledAt)||float.IsInfinity(lastShiftFiledAt)||lastShiftFiledAt<=0))
            {lastShiftDiscovered=false;lastShiftPlan=lastShiftReleasePath=lastShiftOutcome=0;lastShiftBase=-1;lastShiftReservedKit=false;lastShiftFiledAt=0;}
            if(lastShiftOutcome==0){lastShiftBase=-1;lastShiftReservedKit=false;lastShiftFiledAt=0;}
            if(lastShiftOutcome==0||!lastShiftReservedKit||lastShiftReservePatient<0||lastShiftReservePatient>=camp.people.Count||
                float.IsNaN(lastShiftReserveUsedAt)||float.IsInfinity(lastShiftReserveUsedAt)||
                lastShiftReserveUsedAt<=lastShiftFiledAt||lastShiftReserveUsedAt>MealNow)
            {lastShiftReserveUsedAt=0;lastShiftReservePatient=-1;}
            if(!LastShiftActive&&tracking==LastShiftTracking)tracking=0;
        }
    }
}
