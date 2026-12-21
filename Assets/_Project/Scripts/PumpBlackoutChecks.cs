using System;
using System.Linq;
namespace Greywood
{
    public static class PumpBlackoutChecks
    {
        static void Need(bool ok,string message){if(!ok)throw new Exception("Pump blackout: "+message);}
        public static Expedition Setup(out Settlement source,out Resident worker,float fuel=65)
        {
            var g=new Expedition{scares=false,silence=999,minutes=740,transmitted=true,pump=true};
            g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
            var lot=g.ByKey(Expedition.PumpGridSource);
            g.X=lot.x;g.Z=lot.z;g.Refresh(true);g.Travel(0);g.Establish();
            source=g.Current;Need(source.id==Expedition.PumpGridSource,"actual pump property claimed");
            source.nextRaid=99;
            source.sites.Add(new Installation{kind=Facility.Generator,bay=0,placed=true,worldX=source.X+5,worldZ=source.Z+4});
            source.diesel=fuel;
            worker=g.camp.people[3];worker.joined=true;worker.homeId=source.id;worker.level=0;
            var sink=lot.Find(Fixture.Sink);worker.x=sink.X+1.25f;worker.z=sink.Z;g.Assign(worker,Duty.Water);
            AtHome(g);return g;
        }
        static void AtHome(Expedition g)
        {
            g.selectedCamp=0;g.X=g.Z=0;g.level=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();
        }
        static void AtPump(Expedition g,Settlement source)
        {
            g.X=source.X;g.Z=source.Z;g.level=0;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.SelectLocal();
            Need(g.Current==source && g.AtCamp,"selected actual claimed pump");
        }
        public static void Run()
        {
            var empty=Setup(out var emptySource,out _,0);
            empty.Advance(65);Need(empty.pumpBlackoutState==0&&!empty.waterGridIntroduced,"unfueled initial generator cannot trigger");
            emptySource.diesel=5;empty.Advance(5);
            Need(empty.pumpBlackoutState==0&&!empty.waterGridIntroduced,"fuel exhausted before first real flow is not a service outage");
            var idle=Setup(out var idleSource,out var idleWorker,65);idleWorker.job=Duty.Rest;
            idle.Advance(65);Need(idleSource.diesel<=.01f&&idle.pumpBlackoutState==0&&!idle.waterGridIntroduced,"inactive worker cannot trigger from generator fuel alone");

            var g=Setup(out var source,out var worker);
            Need(g.WaterGridReady,g.WaterGridBlocker);
            g.Advance(60);
            Need(g.waterGridIntroduced && g.waterGridDelivered>0 && source.diesel>0 && g.pumpBlackoutState==0,"previous actual supply before outage");
            g.Advance(5);
            Need(source.diesel<=.01f && g.pumpBlackoutState==Expedition.BlackoutNeedsFuel && g.pumpBlackoutDay==g.day && g.pumpBlackoutBay==0,"natural fuel exhaustion generates known radio call");
            Need(g.entries.Count(s=>s.Contains("Pump blackout call"))==1,"one radio announcement");
            Need(g.TrackPumpBlackout()&&g.tracking==Expedition.BlackoutMissionTracking&&g.Destination(out float x,out float z)
                && Expedition.Distance(x,z,source.At(0).X,source.At(0).Z)<.02f,"map tracks actual generator bay");
            int points=g.MissionSkillPoints;
            Need(g.bag.Add(Item.Fuel),"carry finite fuel");int fuel=g.bag.Count(Item.Fuel);
            g.selectedCamp=source.id;Need(g.WaterAction("Fuel")!="Generator fueled"&&g.bag.Count(Item.Fuel)==fuel&&g.pumpBlackoutState==Expedition.BlackoutNeedsFuel,"remote fueling rejected");
            AtPump(g,source);
            Need(g.WaterAction("Fuel")=="Generator fueled"&&g.bag.Count(Item.Fuel)==fuel-1&&source.diesel>=359&&g.pumpBlackoutState==Expedition.BlackoutAwaitingFlow,"existing physical Fuel action pays exactly one");
            Need(g.MissionSkillPoints==points&&!g.PumpBlackoutCompleted,"fuel alone not a restored service");

            int delivered=g.waterGridDelivered;worker.job=Duty.Rest;
            g.Advance(60);Need(g.waterGridDelivered==delivered&&g.pumpBlackoutState==Expedition.BlackoutAwaitingFlow,"worker absent prevents completion");
            var sink=source.house.Find(Fixture.Sink);worker.x=sink.X+1.25f;worker.z=sink.Z;worker.level=0;worker.job=Duty.Water;
            source.raw=source.Tank;source.water=0;g.Advance(60);
            Need(g.waterGridDelivered==delivered&&g.pumpBlackoutState==Expedition.BlackoutAwaitingFlow,"full raw tank prevents fake delivery");
            var filter=new Installation{kind=Facility.Filter,bay=1,placed=true,worldX=source.X+6,worldZ=source.Z+4};
            source.sites.Add(filter);Need(g.Process(filter)=="Batch started","normal filter creates tank space");
            g.Advance(60);
            Need(g.waterGridDelivered>delivered&&g.PumpBlackoutCompleted&&g.pumpBlackoutState==Expedition.BlackoutRestored,"actual municipal delivery completes relief");
            Need(g.MissionSkillPoints==points+2&&g.tracking==0&&!g.TrackPumpBlackout(),"one finite skill point mission reward and clear tracker");
            source.diesel=5;g.Advance(5);g.Progress();
            Need(g.PumpBlackoutCompleted && g.MissionSkillPoints==points+2 && g.entries.Count(s=>s.Contains("Pump blackout call"))==1,"second outage cannot repeat mission or reward");
            Need(g.RestoreCounty()&&g.PumpBlackoutCompleted&&g.MissionSkillPoints==points+2,"restoration and point state remain persistent");

            // Exercise the hidden-call branch with a persisted outage whose radio
            // is unavailable: remote observation is forbidden, actual locality reveals it.
            var hidden=Setup(out var hiddenSource,out _,65);hidden.Advance(65);
            hidden.pumpBlackoutState=Expedition.BlackoutUnheard;hidden.transmitted=false;AtHome(hidden);
            hidden.Progress();Need(hidden.pumpBlackoutState==Expedition.BlackoutUnheard&&!hidden.PumpBlackoutActive&&!hidden.TrackPumpBlackout(),"unheard remote blackout remains hidden without radio");
            AtPump(hidden,hiddenSource);hidden.Progress();
            Need(hidden.PumpBlackoutActive&&hidden.pumpBlackoutState==Expedition.BlackoutNeedsFuel,"nearby observation reveals previously unheard incident");
            Console.WriteLine("Pump blackout: genuine fuel exhaustion, radio/local reveal, physical refuel, real water delivery, finite reward and restore passed");
        }
    }
}
