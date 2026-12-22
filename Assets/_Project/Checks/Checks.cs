using System;
namespace Greywood
{
    public static class Checks
    {
        static void Require(bool ok,string name)
        {
            if(!ok) throw new Exception("Failed: "+name);
        }
        public static void Run()
        {
            FirstNight.Play();
            FirstNight.Play(StartChallenge.WinterArrival);FirstNight.Play(StartChallenge.AutumnArrival);FirstNight.Play(StartChallenge.SpringArrival);
            BathWaterChecks.Run();
            ForestBerryChecks.Run();
            CookingPracticeChecks.Run();FitnessPracticeChecks.Run();FatiguePoseChecks.Run();GardeningPracticeChecks.Run();MechanicsPracticeChecks.Run();
            FoodPreservationChecks.Run();
            WoodlandAmbienceChecks.Run();
            InventorySortChecks.Run();
            ResidentHydrationHabitChecks.Run();
            ResidentWaterBreakChecks.Hygiene();
            var medicalCounty=new Expedition();
            foreach(int id in new[]{MedicalCampusAppearance.Dispensary,MedicalCampusAppearance.Pharmacy})
            {
                var rack=medicalCounty.ByKey(id).Find(Fixture.Bookcase);
                Require(MedicalCampusAppearance.DispensingRack(rack)&&rack.Container&&rack.Solid&&rack.state.stock==3&&rack.loot==Item.Journal&&rack.Title=="Dispensing records rack","original dispensing records rack, loot and collision");
                Require(Math.Abs(rack.Bounds.w-.65f)<.001f&&Math.Abs(rack.Bounds.d-.88f)<.001f,"dispensing rack footprint");
            }
            Require(!MedicalCampusAppearance.DispensingRack(medicalCounty.ByKey(Parcel.Mercy).Find(Fixture.Bookcase)),"unrelated ward bookshelf unchanged");
            Console.WriteLine("Dispensing fixtures: exact two original journal racks, stock, search and footprint preserved");
            var labSite=medicalCounty.ByKey(MedicalCampusAppearance.OxygenLab);
            var labBench=labSite.items.Find(MedicalCampusAppearance.LabBench);
            Require(labBench!=null&&labBench.id==26913&&labBench.Container&&labBench.Solid&&labBench.state.stock==3&&labBench.Title=="Diagnostic lab bench","actual oxygen lab original storage fixture");
            Require(MedicalCampusAppearance.Clinical(labSite.id)&&!MedicalCampusAppearance.PatientBay(labSite.id)&&!MedicalCampusAppearance.DispensingRack(labSite.Find(Fixture.Bookcase)),"lab purpose distinct from treatment and pharmacy");
            Console.WriteLine("Oxygen lab: original diagnostic bench footprint, stock and independent role");
            foreach(int id in new[]{Parcel.Mercy,Parcel.WardFloor,50,51,52,53,269})
            {
                var h=medicalCounty.ByKey(id);var cabinet=h.Find(Fixture.Medicine);
                Require(MedicalCampusAppearance.DisplayYaw(cabinet)==(id==Parcel.WardFloor?-90:180),"clinical hinged cabinet points toward actual room");
                int drawers=0;
                foreach(var drawer in h.items)if(MedicalCampusAppearance.BedsideCabinet(drawer))
                {Require(drawer.kind==Fixture.Drawer&&drawer.Solid&&drawer.Container&&Math.Abs(drawer.Bounds.w-.88f)<.001f&&Math.Abs(drawer.Bounds.d-.65f)<.001f,"original clinical drawer footprint");drawers++;}
                Require(drawers>0,"actual bedside storage remains in every clinical site");
            }
            Console.WriteLine("Clinical cabinet correction: actual medicine leaf faces accessible room, original drawers retain footprints");
            var reception=medicalCounty.ByKey(Parcel.Police).Find(Fixture.Desk);
            Require(PoliceInteriorAppearance.PublicReception(reception)&&reception.Container&&reception.Solid&&reception.label=="Public reception"&&reception.Bounds.w==.72f&&reception.Bounds.d==1.60f,"actual expanded police public reception footprint");
            Console.WriteLine("Police public reception: dedicated counter footprint and original searchable fixture");
            var turnout=medicalCounty.ByKey(Parcel.FireTower).Find(Fixture.Wardrobe);
            Require(FireStationAppearance.TurnoutLocker(turnout)&&turnout.Container&&turnout.Solid&&turnout.loot==Item.Coat&&turnout.state.stock==1&&turnout.Bounds.w==.65f&&turnout.Bounds.d==.88f,"actual turnout locker original single coat and untouched footprint");
            Console.WriteLine("Firehouse turnout storage: original physical rack, original single coat, unchanged mission fixture");
            var cinema=medicalCounty.ByKey(Parcel.Cinema);var actualSeats=cinema.items.FindAll(CinemaAppearance.Seat);
            Require(actualSeats.Count==18&&actualSeats.TrueForAll(seat=>seat.yaw==0&&seat.Bounds.w==.52f&&seat.Bounds.d==.65f&&seat.Solid),"all eighteen original auditorium seats face the actual screen with unaltered collision");
            var projector=cinema.above.Find(Fixture.Computer);
            Require(CinemaAppearance.Projector(projector)&&CinemaAppearance.ProjectorYaw(projector)>0&&CinemaAppearance.ProjectorYaw(projector)<45,"actual projector control faces the real screen direction");
            Console.WriteLine("Cinema fitting correction: all eighteen real seat footprints, projector control and actual screen direction");
            var terminal=medicalCounty.ByKey(Parcel.AirportTerminal);var aircraft=medicalCounty.ByKey(Parcel.AirportCabin);
            var checkin=terminal.items.Find(AirportAppearance.Checkin);var waitingSeats=terminal.items.FindAll(AirportAppearance.DepartureSeat);var passengers=aircraft.items.FindAll(AirportAppearance.CabinSeat);
            Require(checkin!=null&&checkin.Container&&checkin.Solid&&checkin.Bounds.w==2.02f&&checkin.Bounds.d==.72f&&checkin.state.stock==1&&checkin.loot==Item.Journal,"real check-in counter retains original journal and new exact footprint");
            Require(waitingSeats.Count==3&&passengers.Count==10&&passengers.TrueForAll(f=>f.yaw==0&&f.Bounds.w==.52f&&f.Bounds.d==.65f),"original passenger seat count, exact aisle and now forward orientation");
            Console.WriteLine("Airfield fittings: actual check-in journal, three departures and ten grounded cabin seats");
            var transfer=terminal.items.Find(AirportAppearance.BaggageTransfer);
            Require(transfer!=null&&transfer.Container&&transfer.Solid&&transfer.loot==Item.Fuel&&transfer.state.stock==1&&transfer.Bounds.w==2.18f&&transfer.Bounds.d==.86f,"original ground service stores physically fit the baggage transfer fixture");
            var fittingsRack=medicalCounty.ByKey(Parcel.FireTower).items.Find(FireStationAppearance.HoseRack);
            Require(fittingsRack!=null&&fittingsRack.Container&&fittingsRack.Solid&&fittingsRack.loot==Item.Parts&&fittingsRack.state.stock==2&&fittingsRack.Bounds.w==.88f&&fittingsRack.Bounds.d==.65f,"original two hose fitting parts and physical storage rack");

            FieldArsenalChecks.Run();
            PumpBlackoutChecks.Run();
            InfectedAcousticsChecks.Run();
            InfectedCrowdChecks.Run();
            InfectedFocusChecks.Run();
            InfectedVoiceChecks.Run();
            InfectedTemperamentChecks.Run();
            AmbientPopulationChecks.Run();
            FootstepSurfaceChecks.Run();
            CountySeasonChecks.Run();
            OrchardHenChecks.Run();
            CompanionAlertChecks.Run();
            StairTrafficChecks.Run();
            RadioLureChecks.Run();
            CurtainSightChecks.Run();
            ResidentHeatChecks.Run();
            ResidentRainRestChecks.Run();
            CivilianCoverChecks.Run();
            MapRoadPlanChecks.Run();
            FollowerBreakChecks.Run();
            VehicleRainChecks.Run();
            FrostGripChecks.Run();
            ShorelineStationChecks.Run();
            CallerRelayChecks.Run();
            InfectedModelAppearanceChecks.Run();
            InfectedIndividualChecks.Run();
            var tension=new Expedition{X=8};
            tension.enemies.Clear();
            tension.Suspense(4);
            Require(tension.events==1 && tension.shock>0,"road cue");
            tension.X=12; tension.Suspense(1);
            Require(tension.events==1 && tension.shock==0,"cooldown and completion");
            tension.Suspense(8);
            Require(tension.events==3 && tension.enemies.Count==1,"clinic encounter");
            Require(tension.Range(tension.enemies[0].x,tension.enemies[0].z)>21,"clinic response off screen");
            tension.enemies[0].x=17;tension.enemies[0].z=2;
            tension.enemies[0].intent=Intent.Hunt;
            tension.Suspense(.05f);
            Require(tension.shock==0,"cancel during combat");
            tension.X=0; tension.Kit=true; tension.Suspense(9);
            Require(tension.events==7,"home event");
            var inv=new Pack();
            Require(inv.Add(Item.Wood,4),"stack");
            inv.Move(0,7,true);
            Require(inv.counts[0]==2 && inv.counts[7]==2,"split");
            inv.Move(7,0,false);
            Require(inv.counts[0]==4 && !inv.Add(Item.Wood,10) && inv.Load==8,"merge and weight");
            Require(inv.Take(Item.Wood,3) && inv.Count(Item.Wood)==1 && inv.Valid(),"remove");
            var g=new Expedition();
            g.enemies.Clear();
            var walker=new Infected(1,5,0);
            g.enemies.Add(walker);
            g.Think(.02f,false);
            Require(walker.intent==Intent.Idle,"door blocks vision");
            g.Noise(0,0,12,"gun");
            Require(walker.intent==Intent.Investigate,"hearing");
            walker.x=2;
            g.Think(.02f,false);
            Require(walker.intent==Intent.Hunt,"vision");
            walker.x=5;
            g.Think(.02f,false);
            Require(walker.intent==Intent.Search,"last known position");
            for(int i=0;i<270;i++) g.Think(.02f,false);
            Require(walker.intent==Intent.Idle,"lost target");
            walker.x=.7f; walker.z=0;
            g.Think(.02f,false);Require(g.health==100 && walker.wind>0,"bite anticipation");
            for(int i=0;i<22;i++)g.Think(.02f,false);
            Require(g.health==88 && g.bleeding>0,"bite cooldown");
            g.Advance(10);
            Require(g.health<88 && g.thirst>37 && g.fatigue>22 && g.hunger>32,"needs and bleeding");
            g.Consume(Item.Bandage); g.Consume(Item.Water); g.Consume(Item.Food);
            Require(g.bleeding==0 && g.hunger==0 && g.thirst==0,"treatment");
            g.Attack(false);
            for(int i=0;i<30;i++) g.Think(.02f,false);
            g.Attack(false);
            Require(walker.intent==Intent.Dead && g.kills==1,"melee death");
        }
    }
}
