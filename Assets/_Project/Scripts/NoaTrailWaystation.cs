using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int NoaWaystationTracking=26,NoaWaystationOpen=1,NoaWaystationWater=2,NoaWaystationRest=3;
        public int noaWaystationStatus;
        public float noaWaystationStartedAt,noaWaystationLogAt,noaWaystationFuelAt,noaWaystationWaterAt,noaWaystationRestAt,noaWaystationRestGain,noaWaystationFiledAt;
        bool NoaWaystationEligible=>Origin==SurvivorOrigin.ForestSurveyor&&PersonalStoryCompleted;
        public bool NoaWaystationDiscovered=>NoaWaystationEligible&&noaWaystationStatus>0;
        public bool NoaWaystationActive=>NoaWaystationDiscovered&&noaWaystationStatus==NoaWaystationOpen;
        Fitting NoaRangerNote=>ByKey(Reedwater.Cabin)?.Find(Fixture.Note);
        Fitting NoaCrewLog=>ByKey(Foxglove.Hut)?.Find(Fixture.Note);
        bool NoaOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&!LocalCampDanger(3);
        bool NoaNearNote(Fitting o)=>o!=null&&NoaOnFoot&&o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&o.house.Sight(X,Z,o.X,o.Z);
        bool NoaCampSecure=>!enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&Foxglove.Clearing(e.x,e.z));
        public bool NoaWaterEvidence=>noaWaystationWaterAt>0;
        public bool NoaRestEvidence=>noaWaystationRestAt>0;
        public bool NoaWaystationReady=>NoaWaystationActive&&(NoaWaterEvidence||NoaRestEvidence)&&!FieldFireLit;
        public bool NoaCanFileWater=>NoaWaystationReady&&NoaWaterEvidence&&NoaNearNote(NoaCrewLog)&&NoaCampSecure;
        public bool NoaCanFileRest=>NoaWaystationReady&&NoaRestEvidence&&NoaNearNote(NoaCrewLog)&&NoaCampSecure;
        public string NoaWaystationLabel=>noaWaystationStatus switch {
            NoaWaystationOpen=>NoaWaystationReady?"RETURN":"Active",NoaWaystationWater=>"Water waystation report filed",NoaWaystationRest=>"Rest waystation report filed",_=>"Unheard"};
        public string NoaWaystationObjective=>!NoaWaystationActive?NoaWaystationLabel:
            noaWaystationLogAt<=0?"Inspect the Foxglove crew log":
            noaWaystationFuelAt<=0?"Fuel the Foxglove campfire with one plank":
            !NoaWaterEvidence&&!NoaRestEvidence?"Boil water or complete a safe tent rest":
            FieldFireLit?"Extinguish the Foxglove campfire before departure":"File the waystation report in the crew log";
        public string NoaWaystationInstruction=>noaWaystationStatus switch {
            NoaWaystationOpen when noaWaystationLogAt<=0=>"Noa reopened the ranger notebook. Follow the trail to the real Foxglove crew log, then examine how the abandoned camp can support another traveler.",
            NoaWaystationOpen when noaWaystationFuelAt<=0=>"Use the existing campfire and pay one real plank after reading the crew log. Gather finite trail boards nearby or bring wood you already carry.",
            NoaWaystationOpen when !NoaWaterEvidence&&!NoaRestEvidence=>"Prove one useful service: use Boiled travel water in the crafting ledger at the fueled Foxglove fire with raw jug water, or finish a real safe rest in a Foxglove tent when tired.",
            NoaWaystationOpen=>"The campsite served its purpose. Extinguish the real fire and clear nearby infected, then return to the Foxglove crew log. File either actual water or rest evidence.",
            NoaWaystationWater=>"Noa recorded real travel water boiled at Foxglove and a cold fire ring on departure. The report is historical, not a promise of permanent supplies or safety.",
            NoaWaystationRest=>"Noa recorded a real completed tent rest that eased fatigue and a cold fire ring on departure. The report is historical, not a promise of permanent supplies or safety.",
            _=>"After filing Noa's original report, inspect the ranger cabin notebook again to begin a second chapter."
        };
        void ObserveNoaWaystationNotes(Fitting o)
        {
            if(NoaWaystationEligible&&noaWaystationStatus==0&&o==NoaRangerNote&&NoaNearNote(o))
            {
                noaWaystationStatus=NoaWaystationOpen;noaWaystationStartedAt=MealNow;
                LogEntry("Noa reopened the forest notebook for a waystation");
            }
            if(NoaWaystationActive&&noaWaystationLogAt<=0&&o==NoaCrewLog&&NoaNearNote(o))
            {noaWaystationLogAt=MealNow;LogEntry("Noa inspected the original Foxglove crew log");}
        }
        void ObserveNoaWaystationFuel()
        {
            // Called strictly after real Add fuel consumed one actual plank.
            if(!NoaWaystationActive||noaWaystationLogAt<=0||noaWaystationFuelAt>0||!NoaOnFoot||!AtFieldFire)return;
            noaWaystationFuelAt=MealNow;LogEntry("Noa paid real wood into the Foxglove fire");
        }
        bool NoaWaystationWaterSource(int duration)
        {
            if(!NoaWaystationActive||noaWaystationFuelAt<=0||NoaWaterEvidence||!NoaOnFoot||!CanUseFieldFire||
                !FieldFireLit||fieldFireFuel<duration*3)return false;
            // Existing recipe first chooses a reachable continuous oven. Record
            // the fire only if that is the actual source selected by the action.
            foreach(var o in local)if(o.kind==Fixture.Oven&&CraftFixtureNear(o)&&!o.state.open&&CraftOvenPowered(o,duration))return false;
            return true;
        }
        void ObserveNoaWaystationWater()
        {
            // Called after the authorized recipe really debited the jug,
            // created a Water unit, and advanced its normal cooking time.
            if(!NoaWaystationActive||noaWaystationFuelAt<=0||NoaWaterEvidence||!NoaOnFoot||!AtFieldFire)return;
            noaWaystationWaterAt=MealNow;LogEntry("Noa recorded real travel water boiled at Foxglove");
        }
        void ObserveNoaWaystationRest(float fatigueBefore)
        {
            if(!NoaWaystationActive||noaWaystationFuelAt<=0||NoaRestEvidence||!NoaOnFoot||TentRestNear()==0||
                !TentRestSafe||!(fatigue<fatigueBefore))return;
            noaWaystationRestAt=MealNow;noaWaystationRestGain=fatigueBefore-fatigue;
            LogEntry("Noa recorded actual restorative Foxglove tent rest");
        }
        public string FileNoaWaystation(bool water)
        {
            if(noaWaystationStatus is NoaWaystationWater or NoaWaystationRest)return "Trail waystation report already filed";
            if(!(water?NoaCanFileWater:NoaCanFileRest))return "Return to the safe crew log with verified evidence and the fire out";
            noaWaystationStatus=water?NoaWaystationWater:NoaWaystationRest;noaWaystationFiledAt=MealNow;
            if(tracking==NoaWaystationTracking)tracking=0;
            LogEntry(water?"Noa filed the real waystation water report":"Noa filed the real waystation rest report");
            return NoaWaystationLabel;
        }
        public bool TrackNoaWaystation()
        {
            if(!NoaWaystationActive)return false;tracking=NoaWaystationTracking;pin=-1;ClearGuide();return true;
        }
        public bool NoaWaystationDestination(out float x,out float z)
        {
            x=z=0;if(!NoaWaystationActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            if(noaWaystationLogAt<=0||NoaWaystationReady)
            {var note=NoaCrewLog;if(note==null)return false;x=note.X;z=note.Z;return true;}
            if(noaWaystationFuelAt<=0||NoaWaterEvidence||NoaRestEvidence||camp.jug>0&&FieldFireLit)
            {x=Foxglove.RingX;z=Foxglove.RingZ;return true;}
            x=Foxglove.TentX;z=Foxglove.TentZ;return true;
        }
        public void RestoreNoaWaystation()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool log=Stamp(noaWaystationLogAt)&&noaWaystationLogAt>=noaWaystationStartedAt;
            bool fuel=log&&Stamp(noaWaystationFuelAt)&&noaWaystationFuelAt>=noaWaystationLogAt;
            bool water=fuel&&Stamp(noaWaystationWaterAt)&&noaWaystationWaterAt>=noaWaystationFuelAt+10-.01f;
            bool rest=fuel&&Stamp(noaWaystationRestAt)&&noaWaystationRestAt>=noaWaystationFuelAt+55-.01f&&noaWaystationRestGain>0&&noaWaystationRestGain<=25;
            bool filed=Stamp(noaWaystationFiledAt)&&noaWaystationFiledAt>=noaWaystationStartedAt;
            if(!NoaWaystationEligible||noaWaystationStatus<0||noaWaystationStatus>NoaWaystationRest||
                noaWaystationStatus!=0&&!Stamp(noaWaystationStartedAt)||
                noaWaystationStatus==NoaWaystationWater&&(!water||!filed||noaWaystationFiledAt<noaWaystationWaterAt)||
                noaWaystationStatus==NoaWaystationRest&&(!rest||!filed||noaWaystationFiledAt<noaWaystationRestAt))noaWaystationStatus=0;
            if(noaWaystationStatus==0){noaWaystationStartedAt=0;log=fuel=water=rest=filed=false;}
            if(!log)noaWaystationLogAt=0;if(!fuel)noaWaystationFuelAt=0;
            if(!water)noaWaystationWaterAt=0;if(!rest){noaWaystationRestAt=0;noaWaystationRestGain=0;}
            if(!filed||noaWaystationStatus<NoaWaystationWater)noaWaystationFiledAt=0;
            if(!NoaWaystationActive&&tracking==NoaWaystationTracking)tracking=0;
        }
    }
}
