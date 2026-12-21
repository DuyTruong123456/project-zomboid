using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int ResponseEngineTracking=13,ResponseMateoId=8,ResponseOpen=1,ResponseFiled=2,ResponseLost=3;
        public const float ResponseTestMeters=8,ResponseParkingRange=18;
        public int responseEngineStatus,responseEngineBase=-1;
        public float responseEngineDriven;
        public Resident ResponseMateo=>camp.people[ResponseMateoId];
        public Settlement ResponseBase=>Base(ResponseMateo.homeId);
        public Vehicle ResponseEngine=>fleet.Find(v=>v.id==FireEngineId);
        bool ResponseRescue=>fireCrewCall&&fireWaterOnline&&ResponseMateo.joined&&ResponseMateo.aided&&
            ByKey(Parcel.FireTower)?.items.Find(o=>o.label==Parcel.Dormitory)?.state.locked==false;
        bool ResponseSettled=>ResponseRescue&&ResponseMateo.hp>0&&!ResponseMateo.team&&!ResponseMateo.escort&&!ResponseMateo.courier.Active&&
            !ResponseMateo.courier.HasCargo&&!ResponseMateo.stair.Active&&!ResponseMateo.ride.Active&&ResponseMateo.level==0&&
            ResponseBase?.claimed==true&&ResponseMateo.Gap(ResponseBase.X,ResponseBase.Z)<18;
        bool ResponseMeetSafe=>ResponseSettled&&health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat&&
            !ResponseBase.physicalRaid&&ResponseBase.warning<=0&&Range(ResponseMateo.x,ResponseMateo.z)<=2.6f&&
            Clear(X,Z,ResponseMateo.x,ResponseMateo.z)&&!CourierThreat(ResponseMateo.x,ResponseMateo.z,3);
        bool ResponseOperational(Vehicle v)=>v!=null&&!v.Ruined&&!v.locked&&v.parts[0]>=40&&v.parts[1]>=5&&
            v.parts[3]>=15&&v.parts[8]>0&&v.fuel>0;
        bool ResponseParked(Vehicle v)=>ResponseBase?.claimed==true&&ResponseOperational(v)&&driver!=v.id&&
            !v.running&&Math.Abs(v.speed)<=.35f&&Distance(v.x,v.z,ResponseBase.GateX,ResponseBase.GateZ)<=ResponseParkingRange&&
            !CourierThreat(v.x,v.z,4);
        public bool ResponseEngineActive=>responseEngineStatus==ResponseOpen&&ResponseMateo.hp>0&&ResponseEngine!=null&&!ResponseEngine.Ruined;
        public bool ResponseEngineReady=>ResponseEngineActive&&responseEngineDriven>=ResponseTestMeters&&ResponseParked(ResponseEngine)&&ResponseSettled;
        public int ResponseEngineStep=>!ResponseOperational(ResponseEngine)?1:responseEngineDriven<ResponseTestMeters?2:
            !ResponseParked(ResponseEngine)?3:!ResponseSettled?4:5;
        public string ResponseEngineLabel=>responseEngineStatus switch
        {ResponseOpen=>ResponseEngineReady?"RETURN":"Active",ResponseFiled=>"Engine report filed",ResponseLost=>"Response lost",_=>"Unheard"};
        public string ResponseEngineObjective=>ResponseEngineStep switch
        {1=>"Restore the original fire engine",2=>"Test-drive the fire engine",3=>"Park near Mateo's settlement gate",4=>"Wait for Mateo at his settlement",_=>"Report to Mateo"};
        public string ResponseEngineInstruction=>responseEngineStatus switch
        {
            ResponseFiled=>"The old crew's actual fire engine was made roadworthy, tested and returned to Mateo's settlement. It remains available to drive; no replacement supplies were granted.",
            ResponseLost=>"Mateo or the original fire engine was lost. This unfinished response remains recorded.",
            ResponseOpen=>ResponseEngineStep switch
            {
                1=>"Use the existing vehicle service and cargo panel. The fire engine needs at least 40 engine condition, a working battery, tires, doors and real fuel. Repair with actual materials; the tower has rescue tools and the truck has its original finite spare parts.",
                2=>"Board the original fire engine, start it and drive at least eight actual meters. Stationary wheels and repositioning do not count.",
                3=>"Drive the original engine near Mateo's current settlement gate. Park within eighteen meters, stop and exit the vehicle safely.",
                4=>"Mateo is not safely settled. Wait for him to return from his actual group or route before filing.",
                _=>"Meet Mateo safely at his settlement and report the genuine road test. The truck stays yours to use."
            },
            _=>"After Mateo's actual rescue from the powered fire station, meet him safely at his settlement to hear this optional request."
        };
        void CheckResponseEngine(bool reveal=true,bool notify=true)
        {
            if(responseEngineStatus==ResponseOpen)
            {
                if(ResponseMateo.hp<=0||ResponseEngine==null||ResponseEngine.Ruined)
                {
                    responseEngineStatus=ResponseLost;
                    if(tracking==ResponseEngineTracking)tracking=0;
                    if(notify)LogEntry("Mateo's response engine • Response lost");
                }
                return;
            }
            if(!reveal||responseEngineStatus!=0||!ResponseMeetSafe||ResponseEngine==null||ResponseEngine.Ruined)return;
            responseEngineStatus=ResponseOpen;
            if(notify)
            {
                LogEntry("Mateo asks to restore the original fire engine");
                if(noticeTime<=.1f)Tell("Mateo asks to restore the original fire engine");
            }
        }
        // Only actual accepted player-driven movement can advance the road
        // test. Boarding, loading a save or adjusting a map marker does not.
        void ResponseEngineDrive(Vehicle v,float oldX,float oldZ)
        {
            if(!ResponseEngineActive||v.id!=FireEngineId||driver!=v.id||!v.running||!ResponseOperational(v))return;
            float delta=Distance(oldX,oldZ,v.x,v.z);
            if(delta>0&&delta<=2)responseEngineDriven=Math.Min(ResponseTestMeters,responseEngineDriven+delta);
        }
        public bool TrackResponseEngine()
        {
            if(!ResponseEngineActive)return false;
            tracking=ResponseEngineTracking;pin=-1;ClearGuide();return true;
        }
        public bool ResponseEngineDestination(out float x,out float z)
        {
            x=z=0;if(!ResponseEngineActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            if(ResponseEngineStep<=2){x=ResponseEngine.x;z=ResponseEngine.z;return true;}
            if(ResponseEngineStep==5){x=ResponseMateo.x;z=ResponseMateo.z;return true;}
            var b=ResponseBase;
            if(b==null)return false;
            x=b.GateX;z=b.GateZ;return true;
        }
        public string FileResponseEngine()
        {
            CheckResponseEngine(false);
            if(responseEngineStatus==ResponseFiled)return "Engine report already filed";
            if(!ResponseEngineActive)return "No active response-engine request";
            if(!ResponseEngineReady)return "Complete the real road test and park the engine safely";
            if(!ResponseMeetSafe)return "Meet Mateo safely at his settlement";
            responseEngineStatus=ResponseFiled;responseEngineBase=ResponseMateo.homeId;
            ResponseMateo.morale=Math.Min(100,ResponseMateo.morale+3);
            if(tracking==ResponseEngineTracking)tracking=0;
            LogEntry("Fire engine returned and tested • "+ResponseBase.Name);
            LogEntry("Mateo remembers the crew's work. Their engine will serve the living again.");
            return "Engine report filed";
        }
        void RestoreResponseEngine()
        {
            if(!(responseEngineDriven>=0&&responseEngineDriven<=ResponseTestMeters))responseEngineDriven=0;
            if(responseEngineStatus<0||responseEngineStatus>ResponseLost||responseEngineStatus==ResponseOpen&&!ResponseRescue)
            {responseEngineStatus=0;responseEngineDriven=0;}
            if(responseEngineStatus!=ResponseFiled||Base(responseEngineBase)==null)responseEngineBase=-1;
            if(responseEngineStatus==0)responseEngineDriven=0;
            CheckResponseEngine(false,false);
            if(!ResponseEngineActive&&tracking==ResponseEngineTracking)tracking=0;
        }
    }
}
