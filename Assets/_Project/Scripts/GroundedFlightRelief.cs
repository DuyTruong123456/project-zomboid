using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int FlightReliefTracking=10,FlightReportFiled=1,FlightReportDonated=2;
        public int flightReliefResolution,flightReliefReportBase=-1;
        Fitting FlightFixture(string label)=>ByKey(Parcel.AirportCabin)?.items.Find(o=>o.label==label);
        Fitting FlightBandages=>FlightFixture("Cabin first-aid pouch");
        Fitting FlightKits=>FlightFixture("Cockpit emergency kit");
        Fitting FlightBulkhead=>FlightFixture(Parcel.CockpitDoor);
        // Both authored containers hold exactly two of these supplies. Existing
        // Take decrements the actual stock only after a legal successful add.
        // Derive this evidence rather than duplicate the stock in mission state.
        public int FlightRecoveredBandages=>FlightBandages?.state.searched==true?Math.Max(0,Math.Min(2,2-FlightBandages.state.stock)):0;
        public int FlightRecoveredKits=>FlightKits?.state.searched==true?Math.Max(0,Math.Min(2,2-FlightKits.state.stock)):0;
        bool FlightReliefEvidence=>airportBroadcast&&airportManifestRead&&airportRecorderRead&&
            FlightBulkhead?.state.locked==false&&FlightRecoveredBandages>0&&FlightRecoveredKits>0;
        public bool FlightReliefActive=>airportBroadcast&&flightReliefResolution==0;
        public bool FlightReliefReady=>FlightReliefActive&&FlightReliefEvidence;
        public int FlightReliefStep=>!airportBroadcast?0:flightReliefResolution!=0?7:
            !airportManifestRead?1:FlightRecoveredBandages==0?2:FlightBulkhead?.state.locked!=false?3:
            !airportRecorderRead?4:FlightRecoveredKits==0?5:6;
        public string FlightReliefObjective=>FlightReliefStep switch
        {
            1=>"Read the grounded flight manifest",2=>"Recover a cabin bandage",3=>"Release the cockpit bulkhead",
            4=>"Read the flight recorder notes",5=>"Recover a cockpit emergency kit",6=>"Return to a safe settlement depot",
            7=>"Grounded flight report filed",_=>"Power the airfield evacuation radio"
        };
        public string FlightReliefInstruction=>FlightReliefStep switch
        {
            1=>"The rescue flight never departed. Board the existing aircraft from the north apron and read its manifest.",
            2=>"Recover at least one bandage from the original cabin first-aid pouch. Its supplies are finite.",
            3=>"Use the release earned by the powered terminal evacuation call to open the cockpit bulkhead.",
            4=>"The captain stayed behind. Read the notes inside the cockpit to learn why the evacuation failed.",
            5=>"Recover at least one actual medical kit from the cockpit cabinet. The reserve will not replenish.",
            6=>"Bring the report to any safe claimed settlement depot. File without donation, or transfer one real bandage from your pack to the local locker for its medic.",
            7=>flightReliefResolution==FlightReportDonated?
                "The flight report is filed. One bandage was deposited in the settlement locker; its residents can use the existing medical supplies.":
                "The flight report is filed without a donation. There is no rescue aircraft coming; the county must rebuild its own relief network.",
            _=>"Restore the terminal breaker and transmit from the evacuation radio to find the grounded relief flight."
        };
        Settlement FlightReturnBase()
        {
            Settlement best=camp;float nearest=camp.claimed?Range(camp.GateX,camp.GateZ):float.MaxValue;
            foreach(var b in outposts)
            {
                if(!b.claimed)continue;float distance=Range(b.GateX,b.GateZ);
                if(distance>=nearest)continue;nearest=distance;best=b;
            }
            return best;
        }
        public bool TrackFlightRelief()
        {
            if(!FlightReliefActive)return false;
            tracking=FlightReliefTracking;pin=-1;ClearGuide();return true;
        }
        public bool FlightReliefDestination(out float x,out float z)
        {
            x=z=0;if(!FlightReliefActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            if(FlightReliefStep==6)
            {
                var b=FlightReturnBase();x=b.GateX;z=b.GateZ;return true;
            }
            var target=FlightReliefStep switch
            {
                1=>FlightFixture(Parcel.CabinManifest),2=>FlightBandages,3=>FlightBulkhead,
                4=>FlightFixture(Parcel.PilotLog),5=>FlightKits,_=>null
            };
            if(target==null)return false;
            x=target.X;z=target.Z;return true;
        }
        public string FileFlightRelief(bool donate)
        {
            if(flightReliefResolution!=0)return "Flight report already filed";
            if(!FlightReliefReady)return "Complete the grounded flight evidence first";
            var b=Current;
            if(health<=0||!b.claimed||!Depot||level!=0||driver!=0||boarding!=0||WalkingStairs||climb>0||
                Combat||b.physicalRaid||b.warning>0||CourierThreat(X,Z,4)||CourierThreat(b.GateX,b.GateZ,3))
                return "Return to a safe claimed settlement depot";
            if(donate)
            {
                if(bag.Count(Item.Bandage)==0)return "Need one bandage in your pack";
                var locker=CourierStore(b);
                // The destination must accept the actual pack serving first.
                if(!locker.Add(Item.Bandage))return "Free local locker space before donating";
                bag.Take(Item.Bandage);
            }
            flightReliefReportBase=b.id;flightReliefResolution=donate?FlightReportDonated:FlightReportFiled;
            if(tracking==FlightReliefTracking)tracking=0;
            LogEntry((donate?"Flight report filed • Bandage donated":"Flight report filed without donation")+" • "+b.Name);
            LogEntry("No rescue aircraft is coming. Greywood must build its own relief network.");
            return donate?"Flight report filed • Bandage donated":"Flight report filed without donation";
        }
        void RestoreFlightRelief()
        {
            if(flightReliefResolution<0||flightReliefResolution>FlightReportDonated||
                flightReliefResolution!=0&&(!FlightReliefEvidence||Base(flightReliefReportBase)?.claimed!=true))
            {flightReliefResolution=0;flightReliefReportBase=-1;}
            if(flightReliefResolution==0)flightReliefReportBase=-1;
            if(!FlightReliefActive&&tracking==FlightReliefTracking)tracking=0;
        }
    }
}
