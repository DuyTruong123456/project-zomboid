using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int LinhGardenTracking=17,LinhGardenOpen=1,LinhGardenHarvested=2,LinhGardenFiled=3,LinhGardenReplanted=4,LinhGardenLost=5;
        public int linhGardenStatus,linhGardenHome=-1,linhGardenBay=-1,linhGardenCrop=-1,linhGardenYield,linhGardenNextCrop=-1;
        public Resident GardenLinh=>camp.people[0];
        public Settlement LinhGardenBase=>Base(linhGardenStatus==LinhGardenOpen?GardenLinh.homeId:linhGardenHome);
        bool LinhGardenRescued=>GardenLinh.aided&&GardenLinh.joined;
        bool LinhGardenSafe(Settlement b)=>b?.claimed==true&&!b.physicalRaid&&b.warning<=0;
        bool LinhGardenMeet
        {
            get
            {
                var p=GardenLinh;var b=Base(p.homeId);
                return health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat&&
                    LinhGardenRescued&&p.hp>0&&p.level==0&&!p.team&&!p.escort&&!p.courier.Active&&!p.courier.HasCargo&&
                    !p.ride.Active&&!p.stair.Active&&LinhGardenSafe(b)&&p.Gap(b.X,b.Z)<18&&Range(p.x,p.z)<=2.6f&&
                    Clear(X,Z,p.x,p.z)&&!CourierThreat(p.x,p.z,3);
            }
        }
        Installation LinhGardenTarget
        {
            get
            {
                var b=LinhGardenBase;if(b==null)return null;
                if(linhGardenStatus!=LinhGardenOpen)return b.At(linhGardenBay);
                Installation best=null;int score=-1;
                foreach(var s in b.sites)
                {
                    if(s.kind!=Facility.Garden||!s.Ready)continue;
                    int value=s.crop==3?0:s.Stage==5?3:s.crop>=0?2:1;
                    if(value>score){best=s;score=value;}
                }
                return best;
            }
        }
        public bool LinhGardenActive=>(linhGardenStatus==LinhGardenOpen||linhGardenStatus==LinhGardenHarvested)&&GardenLinh.hp>0;
        public bool LinhGardenReady=>linhGardenStatus==LinhGardenHarvested&&LinhGardenMeet;
        public string LinhGardenLabel=>linhGardenStatus switch
        {
            LinhGardenOpen=>"Active",LinhGardenHarvested=>"RETURN",LinhGardenFiled=>"Harvest report filed",LinhGardenReplanted=>"Harvest and sowing filed",LinhGardenLost=>"Harvest story lost",_=>"Unheard"
        };
        public string LinhGardenObjective=>linhGardenStatus==LinhGardenOpen?
            LinhGardenTarget==null?"Prepare a working garden at Linh's home":"Harvest real food at Linh's garden":
            linhGardenNextCrop<0?"Report to Linh or sow the next crop":"Report the harvest and new sowing to Linh";
        public string LinhGardenInstruction=>linhGardenStatus switch
        {
            LinhGardenOpen=>"Harvest a ripe food crop, not herbs, at Linh's current settlement. Use the ordinary garden action while standing near the plot, or assign Linh as gardener and let her finish the real task nearby. Full storage cannot receive the crop.",
            LinhGardenHarvested when linhGardenNextCrop<0=>"The food and recovered seeds are already in normal settlement storage. Meet Linh safely to file now, or spend one real seed to plant the same plot again before filing. The second crop does not need to grow.",
            LinhGardenHarvested=>"The original harvest and a new sowing are recorded. Meet Linh safely to file both observations.",
            LinhGardenFiled=>"Linh's record confirms an actual food harvest. All ordinary produce and seed recovery remain in the settlement economy; nothing extra was granted.",
            LinhGardenReplanted=>"Linh's record confirms a genuine food harvest and a new sowing in the same plot. It records past work, not a promise that the second crop survived.",
            LinhGardenLost=>"Linh was lost before this harvest story could be filed.",
            _=>"Rescue Linh and meet her safely at a claimed settlement with an actual completed garden to discover this request."
        };
        void CheckLinhGarden(bool reveal=true,bool notify=true)
        {
            if((linhGardenStatus==LinhGardenOpen||linhGardenStatus==LinhGardenHarvested)&&GardenLinh.hp<=0)
            {
                linhGardenStatus=LinhGardenLost;if(tracking==LinhGardenTracking)tracking=0;
                if(notify)LogEntry("Linh's harvest story lost");return;
            }
            if(!reveal||linhGardenStatus!=0||!LinhGardenMeet||!Base(GardenLinh.homeId).sites.Exists(s=>s.kind==Facility.Garden&&s.Ready))return;
            linhGardenStatus=LinhGardenOpen;LogEntry("Linh wants to record a real community harvest");
            if(noticeTime<=.1f)Tell("Linh wants to record a real community harvest");
        }
        bool LinhGardenPhysical(Settlement b,Installation plot,Resident worker,bool remote)
        {
            if(remote||!LinhGardenSafe(b)||!b.sites.Contains(plot)||!plot.Ready||CourierThreat(plot.X,plot.Z,3))return false;
            if(worker!=null)return worker==GardenLinh&&worker.joined&&worker.hp>0&&!worker.team&&!worker.escort&&
                !worker.courier.Active&&worker.homeId==b.id&&worker.level==0&&worker.job==Duty.Farmer&&worker.Gap(plot.X,plot.Z)<=1.6f;
            return simulation==null&&health>0&&level==0&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&!Combat&&
                Current==b&&AtCamp&&Range(plot.X,plot.Z)<=2.6f;
        }
        void LinhGardenHarvest(Settlement b,Installation plot,int crop,int amount,Resident worker,bool remote)
        {
            if(linhGardenStatus!=LinhGardenOpen||!LinhGardenActive||b.id!=GardenLinh.homeId||crop==3||
                !LinhGardenPhysical(b,plot,worker,remote))return;
            // The ordinary harvest has already stored all food and recovered
            // seeds atomically. This is only a one-time historical observation.
            linhGardenStatus=LinhGardenHarvested;linhGardenHome=b.id;linhGardenBay=plot.bay;
            linhGardenCrop=crop;linhGardenYield=amount;linhGardenNextCrop=-1;
            LogEntry("Linh's real garden harvest recorded");if(noticeTime<=.1f)Tell("Linh's real garden harvest recorded");
        }
        void LinhGardenPlant(Settlement b,Installation plot,int crop,Resident worker,bool remote)
        {
            if(linhGardenStatus!=LinhGardenHarvested||!LinhGardenActive||linhGardenNextCrop>=0||
                b.id!=linhGardenHome||plot.bay!=linhGardenBay||!LinhGardenPhysical(b,plot,worker,remote))return;
            linhGardenNextCrop=crop;LogEntry("Linh's next sowing recorded");if(noticeTime<=.1f)Tell("Linh's next sowing recorded");
        }
        public bool TrackLinhGarden()
        {
            if(!LinhGardenActive)return false;tracking=LinhGardenTracking;pin=-1;ClearGuide();return true;
        }
        public bool LinhGardenDestination(out float x,out float z)
        {
            x=z=0;if(!LinhGardenActive)return false;
            if(level!=0)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            if(linhGardenStatus==LinhGardenOpen)
            {
                var plot=LinhGardenTarget;if(plot!=null){x=plot.X;z=plot.Z;return true;}
            }
            var p=GardenLinh;var b=Base(p.homeId);if(b==null)return false;
            if(linhGardenStatus==LinhGardenHarvested&&p.level==0&&!p.team&&!p.escort&&!p.courier.Active&&p.Gap(b.X,b.Z)<18)
            {x=p.x;z=p.z;return true;}
            x=b.GateX;z=b.GateZ;return true;
        }
        public string FileLinhGarden()
        {
            CheckLinhGarden(false);
            if(linhGardenStatus==LinhGardenFiled||linhGardenStatus==LinhGardenReplanted)return "Harvest report already filed";
            if(!LinhGardenReady)return "Record the real harvest and meet Linh safely";
            linhGardenStatus=linhGardenNextCrop>=0?LinhGardenReplanted:LinhGardenFiled;
            if(tracking==LinhGardenTracking)tracking=0;
            LogEntry(linhGardenNextCrop>=0?"Linh filed the harvest and new sowing":"Linh filed the harvest");
            return LinhGardenLabel;
        }
        void RestoreLinhGarden()
        {
            if(linhGardenStatus<0||linhGardenStatus>LinhGardenLost||
                (linhGardenStatus==LinhGardenOpen||linhGardenStatus==LinhGardenHarvested)&&!LinhGardenRescued)linhGardenStatus=0;
            bool valid=Base(linhGardenHome)!=null&&linhGardenBay>=0&&linhGardenBay<18&&
                (uint)linhGardenCrop<Seed.All.Length&&linhGardenCrop!=3&&linhGardenYield>=Seed.All[linhGardenCrop].yield&&
                linhGardenYield<=Seed.All[linhGardenCrop].yield+2;
            if((linhGardenStatus==LinhGardenHarvested||linhGardenStatus==LinhGardenFiled||linhGardenStatus==LinhGardenReplanted)&&!valid)
                linhGardenStatus=0;
            if(linhGardenNextCrop< -1||linhGardenNextCrop>=Seed.All.Length)linhGardenNextCrop=-1;
            if(linhGardenStatus==LinhGardenReplanted&&linhGardenNextCrop<0)linhGardenStatus=LinhGardenFiled;
            if(linhGardenStatus==0||linhGardenStatus==LinhGardenOpen||linhGardenStatus==LinhGardenLost&&!valid)
            {linhGardenHome=linhGardenBay=linhGardenCrop=linhGardenNextCrop=-1;linhGardenYield=0;}
            CheckLinhGarden(false,false);
            if(!LinhGardenActive&&tracking==LinhGardenTracking)tracking=0;
        }
    }
}
