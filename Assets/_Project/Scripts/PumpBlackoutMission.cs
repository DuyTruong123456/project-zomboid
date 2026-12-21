using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int BlackoutMissionTracking=6;
        public const int BlackoutUnheard=1,BlackoutNeedsFuel=2,BlackoutAwaitingFlow=3,BlackoutRestored=4;
        public int pumpBlackoutState,pumpBlackoutDay,pumpBlackoutBay=-1;
        [NonSerialized] bool pumpPoweredBeforeDebits;
        public bool PumpBlackoutActive=>pumpBlackoutState is BlackoutNeedsFuel or BlackoutAwaitingFlow;
        public bool PumpBlackoutCompleted=>pumpBlackoutState==BlackoutRestored;
        public string PumpBlackoutLabel=>pumpBlackoutState switch
        {
            BlackoutNeedsFuel=>"Fuel depleted",BlackoutAwaitingFlow=>"Waiting for water delivery",BlackoutRestored=>"Service restored",_=>"Unheard"
        };
        public string PumpBlackoutObjective
        {
            get
            {
                if(PumpBlackoutCompleted)return "Municipal pump service restored";
                if(pumpBlackoutState==BlackoutNeedsFuel)
                {
                    if(WaterGridSource==null || !WaterGridSource.claimed)return "Reclaim the municipal pump house";
                    if(WaterGridSource.Levels(Facility.Generator)<=0)return "Restore the pump generator";
                    return "Bring fuel to the municipal pump";
                }
                if(pumpBlackoutState==BlackoutAwaitingFlow)
                    return WaterGridReady?"Wait for a real water delivery":WaterGridBlocker;
                return "No pump blackout reported";
            }
        }
        public string PumpBlackoutInstruction=>pumpBlackoutState switch
        {
            BlackoutNeedsFuel=>"The municipal pump was supplying the county, but the generator ran out of fuel. Return to the claimed pump house and use Fuel generator in its Food & water menu. This consumes one real fuel.",
            BlackoutAwaitingFlow=>"Fuel delivered. Secure the pump, keep a healthy water worker at the controls, and allow a real distribution cycle. If the tanks are full, make space for raw water.",
            BlackoutRestored=>"The pump has delivered water again. The county recorded this once-only restoration. No supplies were created by the mission.",
            _=>"No blackout call yet. An actual working municipal pump must first deliver water, then run out of fuel."
        };
        // This is called only by the real municipal producer, after its readiness
        // checks and powered work. The persistent first-delivery flag is set by
        // that producer, never by this mission.
        void CapturePumpBeforeDebits()
        {
            pumpPoweredBeforeDebits=pumpBlackoutState==0 && waterGridIntroduced;
        }
        // After the ordinary camp clock debits fuel. Never creates an outage on
        // first construction, a pre-existing empty tank, or an inactive worker.
        void PumpBlackoutAfterClock()
        {
            if(pumpPoweredBeforeDebits && pumpBlackoutState==0)
            {
                var source=WaterGridSource;
                var generator=source?.sites.Find(s=>s.kind==Facility.Generator && s.Ready);
                if(source!=null && source.claimed && generator!=null && source.diesel<=0)
                {
                    pumpBlackoutState=BlackoutUnheard;
                    pumpBlackoutDay=day;pumpBlackoutBay=generator.bay;
                }
            }
            pumpPoweredBeforeDebits=false;
            ObservePumpBlackout();
        }
        bool ObservePumpBlackoutLocally()
        {
            var source=WaterGridSource;
            return source!=null && level==0 && driver==0 && boarding==0 && Range(source.X,source.Z)<=13;
        }
        void ObservePumpBlackout()
        {
            if(pumpBlackoutState==BlackoutUnheard && (transmitted || ObservePumpBlackoutLocally()))
            {
                pumpBlackoutState=BlackoutNeedsFuel;
                Milestone("Pump blackout call • Municipal water service stopped");
            }
            // If supplies were insufficient to produce a delivery, the same
            // single incident needs more fuel; do not issue a duplicate call.
            if(pumpBlackoutState==BlackoutAwaitingFlow && (WaterGridSource==null || WaterGridSource.diesel<=0))
                pumpBlackoutState=BlackoutNeedsFuel;
        }
        // Only called after WaterAction("Fuel") has actually paid and fueled the
        // selected nearby base. No inventory, generator or water mutation here.
        void PumpBlackoutFuelDelivered(Settlement source)
        {
            if(source==null || source.id!=PumpGridSource || Current!=source || !source.claimed ||
                !AtCamp || Combat || level!=0 || driver!=0 || boarding!=0 || source.diesel<=0)return;
            ObservePumpBlackout();
            if(pumpBlackoutState!=BlackoutNeedsFuel)return;
            pumpBlackoutState=BlackoutAwaitingFlow;
            Milestone("Pump relief delivered • Awaiting real water flow");
        }
        // Called only after waterGridDelivered is incremented by actual output.
        // This never adds water itself and cannot complete on fuel alone.
        void PumpBlackoutWaterDelivered(int delivered)
        {
            if(delivered<=0||pumpBlackoutState!=BlackoutAwaitingFlow||!WaterGridReady)return;
            pumpBlackoutState=BlackoutRestored;
            if(tracking==BlackoutMissionTracking)tracking=0;
            Milestone("Municipal pump service restored");
        }
        public bool TrackPumpBlackout()
        {
            if(!PumpBlackoutActive)return false;
            tracking=BlackoutMissionTracking;pin=-1;ClearGuide();return true;
        }
        public bool PumpBlackoutDestination(out float x,out float z)
        {
            x=z=0;if(!PumpBlackoutActive)return false;
            if(level!=0)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            var source=WaterGridSource;var house=ByKey(PumpGridSource);
            if(house==null)return false;
            if(pumpBlackoutState==BlackoutNeedsFuel)
            {
                var generator=source?.At(pumpBlackoutBay);
                if(generator==null||generator.kind!=Facility.Generator)
                    generator=source?.sites.Find(s=>s.kind==Facility.Generator);
                if(generator!=null){x=generator.X;z=generator.Z;return true;}
            }
            var sink=house.Find(Fixture.Sink);x=sink?.X??house.x;z=sink?.Z??house.z;return true;
        }
        bool RestorePumpBlackout()
        {
            pumpPoweredBeforeDebits=false;
            if(pumpBlackoutState<0 || pumpBlackoutState>BlackoutRestored)return false;
            if(pumpBlackoutState==0){pumpBlackoutDay=0;pumpBlackoutBay=-1;}
            else if(!waterGridIntroduced || pumpBlackoutDay<1 || pumpBlackoutDay>day || pumpBlackoutBay<0 || pumpBlackoutBay>=18)return false;
            if(tracking==BlackoutMissionTracking&&!PumpBlackoutActive)tracking=0;
            return true;
        }
    }
}
