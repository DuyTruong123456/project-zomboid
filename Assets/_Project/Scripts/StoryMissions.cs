using System;
namespace Greywood
{
    // The first five tutorial milestones remain stable for old saves and regional recovery.
    // Subsequent chapters reward the infrastructure the player has actually repaired.
    public sealed partial class Expedition
    {
        public bool storyReportFiled;
        public int rainMission,rainDeadline;
        public const int RainMissionTracking=3,RainMissionWindow=8*60;
        public int CampaignChapter=>Stage<5?Stage:storyReportFiled?9:
            !dispatchBroadcast?5:!fireCrewCall?6:!SignalReady?7:8;
        public static string CampaignTitle(int chapter)=>chapter switch
        {
            5=>"The last broadcast",6=>"The fire crew's trail",7=>"The green signal",8=>"A county worth saving",_=>"After the dawn"
        };
        public static string CampaignDescription(int chapter)=>chapter switch
        {
            5=>"The radio finally answers. Restore the upstairs police breaker and broadcast from County dispatch.",
            6=>"The dispatch recorded a final call from the fire crew. Read the fire station incident log and learn what happened.",
            7=>"The northbound freight line was Greywood's last supply route. Read the Sawtooth manifest, restore workshop power and repair its signal with scrap.",
            8=>"Bring the network report home to your shelter. The restored supply line has a fuel reserve for you.",
            _=>"Keep your settlements alive and rebuild the county."
        };
        public string CampaignObjective=>CampaignChapter switch
        {
            5=>ByKey(Parcel.PoliceFloor)?.Power==true?"Broadcast from County dispatch":"Restore the police breaker",
            6=>"Read the fire crew incident log",
            7=>!freightManifestRead?"Read the Sawtooth freight manifest":RailSignal?.house.Power!=true?"Restore the rail workshop power":"Repair and test the freight signal",
            8=>"Return home to file the network report",_=>"Water restored · Survive"
        };
        bool CampaignDestination(out float x,out float z)
        {
            x=z=0;Fitting target=null;
            switch(CampaignChapter)
            {
                case 5:
                    var police=ByKey(Parcel.PoliceFloor);target=police?.Find(police.Power?Fixture.Radio:Fixture.Panel);break;
                case 6:target=ByKey(Parcel.FireStation)?.Find(Fixture.Note);break;
                case 7:
                    var rail=ByKey(RailYard.Id);
                    target=!freightManifestRead?rail?.Find(Fixture.Note):rail?.Power==true?RailSignal:rail?.Find(Fixture.Panel);break;
                case 8:return true;
                default:return false;
            }
            if(target==null)return false;
            // When changing floors, point to the staircase rather than misleadingly marking an upstairs fixture.
            if(target.house.Level!=level)
            {
                var stairs=level==0?target.house.below?.Find(Fixture.Stairs):ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null)target=stairs;
            }
            x=target.X;z=target.Z;return true;
        }
        public bool FileNetworkReport()
        {
            if(CampaignChapter!=8 || !FieldLeadHome)return false;
            if(!locker.Add(Item.Fuel,2)){Tell("Make room in the shelter locker for the network reward");return false;}
            storyReportFiled=true;GainSkill(PlayerSkill.Trailcraft,3);
            Milestone("Network report filed • Two fuel in the shelter locker");
            LogEntry("Greywood answered the call. This is not an evacuation: it is the beginning of a home.");
            return true;
        }

        // One distinct, optional world mission follows the weather-driven Rainbreak encounter.
        // 0: unseen, 1: recovery window open, 2: real crate recovered, 3: report paid, 4: expired.
        public bool RainMissionActive=>rainMission==1||rainMission==2;
        public int RainMissionHours=>rainMission==1?Math.Max(0,(int)Math.Ceiling((rainDeadline-MissionNow)/60)):0;
        float MissionNow=>day*1440f+minutes;
        public string RainMissionObjective=>rainMission==2?"Return home to file the storm report":"Recover the Rainbreak aid crate";
        public string RainMissionInstruction=>rainMission switch
        {
            1=>"Recover medicine from the trail-crew crate at Bramble lodge. Rain drives walkers beneath the overhang. Work quickly before the crew moves on.",
            2=>"The crate has been recovered. Return safely to your shelter and file the report; keep the medicine for your own wounds.",
            3=>"The storm report is filed. Reward delivered to your shelter locker.",
            4=>"The recovery window closed. The supplies may remain, but the crew has moved on.",
            _=>"While scouting, listen for a trail-crew call during heavy rain."
        };
        public bool RainMissionDestination(out float x,out float z)
        {
            x=z=0;
            if(rainMission==2)return true;
            if(rainMission!=1||RainbreakCache is not Fitting cache||cache.state.removed)return false;
            x=cache.X;z=cache.Z;return true;
        }
        void StartRainMission()
        {
            if(rainMission!=0||!RainbreakSupplies||health<=0)return;
            rainMission=1;rainDeadline=(int)MissionNow+RainMissionWindow;
            Milestone("World event • The storm aid call");
            LogEntry("A trail crew needs confirmation of the Rainbreak medicine cache within eight hours. Recover medicine and report back.");
        }
        void RainMissionTick(bool silent=false)
        {
            if(rainMission!=1 || MissionNow<rainDeadline)return;
            rainMission=4;rainDeadline=0;
            if(tracking==RainMissionTracking)tracking=0;
            if(!silent)Milestone("Storm aid call expired • The crew has moved on");
        }
        void RainMissionTake(Fitting o)
        {
            // Called only AFTER an actual legal Take succeeded and reduced the real crate stock.
            if(o.id!=Rainbreak.Cache)return;
            RainMissionTick();
            if(rainMission!=1)return;
            rainMission=2;rainDeadline=0;
            Milestone("Rainbreak medicine recovered • Return to shelter");
        }
        public bool FileRainReport()
        {
            if(rainMission!=2||!FieldLeadHome)return false;
            if(!locker.Add(Item.Kit)){Tell("Make room in the shelter locker for the storm reward");return false;}
            rainMission=3;rainDeadline=0;
            if(tracking==RainMissionTracking)tracking=0;
            GainSkill(PlayerSkill.Trailcraft,2);
            Milestone("Storm report filed • First aid in the shelter locker");return true;
        }
        [NonSerialized] int lastCampaign=-1;
        void MissionProgress()
        {
            int chapter=CampaignChapter;
            if(lastCampaign>=0 && chapter!=lastCampaign && chapter>=5 && chapter<9)
                Milestone(CampaignTitle(chapter));
            lastCampaign=chapter;
            if(rainMission==0&&Raining&&level==0&&Range(Rainbreak.X,Rainbreak.Z)<=26)StartRainMission();
            RainMissionTick();CourierMissionTick();
        }
        void RestoreStoryMissions()
        {
            if(rainMission<0||rainMission>4||!RainbreakSeen)
            {
                rainMission=0;rainDeadline=0;
            }
            if(rainMission==1)
            {
                if(rainDeadline<=0||rainDeadline>MissionNow+RainMissionWindow+1)rainMission=4;
                else RainMissionTick(true);
            }
            if(rainMission!=1)rainDeadline=0;
            if(tracking==RainMissionTracking&&!RainMissionActive)tracking=0;
            RestoreCourierIncidents();
        }
    }
}
