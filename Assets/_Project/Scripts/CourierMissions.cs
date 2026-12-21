using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        // A record belongs to one real dispatch; the next successfully dispatched
        // load may open another call. These fields never create or duplicate cargo.
        public int courierIncident,courierIncidentOrigin;
        public bool courierIncidentKnown,courierIncidentAided;
    }

    public sealed partial class Expedition
    {
        public const int CourierMissionTracking=4;
        public const int CourierNeedsAid=1,CourierStabilized=2,CourierFallen=3,
            CourierReturned=4,CourierCargoRecovered=5,CourierLost=6,CourierReturnedAlone=7;
        public int courierMissionTarget=-1;
        public bool CourierIncidentOpen(Resident p)=>p!=null&&p.courierIncidentKnown&&
            p.courierIncident is CourierNeedsAid or CourierStabilized or CourierFallen;
        public bool HasOpenCourierIncident=>camp.people.Exists(CourierIncidentOpen);
        public int CourierIncidentCount=>camp.people.FindAll(p=>p.courierIncidentKnown&&p.courierIncident!=0).Count;
        Resident CourierById(int id)=>camp.people.Find(p=>p.id==id);
        public Resident CourierIncidentSelected
        {
            get
            {
                var selected=CourierById(courierMissionTarget);
                if(selected!=null&&selected.courierIncidentKnown&&selected.courierIncident!=0)return selected;
                return camp.people.Find(CourierIncidentOpen)??camp.people.Find(p=>p.courierIncidentKnown&&p.courierIncident!=0);
            }
        }
        public void NextCourierIncident()
        {
            var current=CourierIncidentSelected;
            if(current==null)return;
            int start=camp.people.IndexOf(current);
            for(int i=1;i<=camp.people.Count;i++)
            {
                var p=camp.people[(start+i)%camp.people.Count];
                if(!p.courierIncidentKnown||p.courierIncident==0)continue;
                courierMissionTarget=p.id;
                // A tracked route stays with its former resident until the player
                // explicitly tracks this one, rather than silently changing bearing.
                if(tracking==CourierMissionTracking&&p!=current)tracking=0;
                return;
            }
        }
        public bool TrackCourierIncident()
        {
            var p=CourierIncidentSelected;
            if(!CourierIncidentOpen(p))return false;
            courierMissionTarget=p.id;tracking=CourierMissionTracking;pin=-1;ClearGuide();return true;
        }
        public string CourierIncidentLabel(Resident p)=>p?.courierIncident switch
        {
            CourierNeedsAid=>"Needs urgent aid",CourierStabilized=>"Heading home",CourierFallen=>"Cargo lost",CourierReturned=>"Returned with help",
            CourierCargoRecovered=>"Cargo recovered",CourierLost=>"Courier lost",CourierReturnedAlone=>"Returned without aid",_=>"Unheard"
        };
        public string CourierIncidentInstruction(Resident p)=>p?.courierIncident switch
        {
            CourierNeedsAid=>"A wounded courier is retreating. Find them, clear threats and use a bandage or first-aid kit before they bleed out.",
            CourierStabilized=>"Bleeding stopped. Stay nearby and protect the courier on the actual road back to the origin gate.",
            CourierFallen=>"The courier did not survive. Recover their original supplies at the actual location; no new cargo is added.",
            CourierReturned=>"The courier and any undelivered supplies are home. Your help mattered.",
            CourierReturnedAlone=>"The courier reached the origin gate without field treatment.",
            CourierCargoRecovered=>"The courier was lost, but the original cargo has been recovered.",
            CourierLost=>"The courier was lost without recoverable cargo.",
            _=>"Dispatch supplies between safe settlements. An injured courier may send a distress call."
        };
        public string CourierMissionObjective=>CourierIncidentSelected?.courierIncident switch
        {
            CourierNeedsAid=>"Reach the wounded courier",CourierStabilized=>"Protect the returning courier",CourierFallen=>"Recover the lost courier cargo",_=>"Courier distress"
        };
        public bool CourierMissionDestination(out float x,out float z)
        {
            x=z=0;var p=CourierById(courierMissionTarget);
            if(!CourierIncidentOpen(p))return false;
            x=p.x;z=p.z;return true;
        }
        void ClearCourierTracking(Resident p)
        {
            if(tracking==CourierMissionTracking&&courierMissionTarget==p.id)tracking=0;
        }
        void ResetCourierIncident(Resident p)
        {
            ClearCourierTracking(p);
            p.courierIncident=p.courierIncidentOrigin=0;
            p.courierIncidentKnown=p.courierIncidentAided=false;
        }
        bool CourierIncidentSight(Resident p,float range)=>level==p.level&&driver==0&&boarding==0&&!WalkingStairs&&climb<=0&&
            Range(p.x,p.z)<=range&&Clear(X,Z,p.x,p.z);
        bool CourierAidNear(Resident p)=>p!=null&&p.hp>0&&p.courier.Active&&CourierIncidentSight(p,2.6f);
        bool CourierAidSafe(Resident p)=>!Combat&&!CourierThreat(p.x,p.z,3);
        void RevealCourierIncident(Resident p)
        {
            if(p.courierIncident==0||p.courierIncidentKnown||!(transmitted||CourierIncidentSight(p,15)))return;
            // Radio repair allows distant route fixes; otherwise actual local sight is required.
            p.courierIncidentKnown=true;
            if(!CourierIncidentOpen(CourierById(courierMissionTarget)))courierMissionTarget=p.id;
            string title=p.courierIncident==CourierFallen?"Courier down • ":"Roadside distress • ";
            Milestone(title+p.Name);
            if(p.courierIncident==CourierFallen)LogEntry("A courier's actual cargo remains on the road.");
            else if(p.courierIncident==CourierNeedsAid)LogEntry("The wounded courier is returning to the origin. Bring medical supplies and clear the road.");
        }
        void CourierIncidentInjury(Resident p)
        {
            if(!p.courier.Active)return;
            if(p.hp<=0)
            {
                if(p.courierIncident==0)p.courierIncidentOrigin=p.courier.origin;
                bool changed=p.courierIncident!=(p.courier.HasCargo?CourierFallen:CourierLost);
                p.courierIncident=p.courier.HasCargo?CourierFallen:CourierLost;
                if(!changed)return;
                if(!p.courierIncidentKnown&&p.courierIncident==CourierFallen)RevealCourierIncident(p);
                else if(p.courierIncidentKnown)
                    Milestone((p.courierIncident==CourierFallen?"Courier down • ":"Courier lost • ")+p.Name);
                if(p.courierIncident==CourierLost)ClearCourierTracking(p);
                return;
            }
            if(p.bleedRate<=0)return;
            if(p.courierIncident==0&&p.hp<60)
            {
                p.courierIncidentOrigin=p.courier.origin;p.courierIncident=CourierNeedsAid;
                RecallRun(p);RevealCourierIncident(p);
            }
            else if(p.courierIncident==CourierStabilized)
            {
                // A fresh injury can reopen the same call, but never creates another payout or record.
                p.courierIncident=CourierNeedsAid;RecallRun(p);
                if(p.courierIncidentKnown)Milestone("Courier wounded again • "+p.Name);
            }
        }
        void CourierIncidentTreatment(Resident p,bool stoppedBleeding)
        {
            if(!stoppedBleeding||p.courierIncident!=CourierNeedsAid||!CourierAidNear(p)||!CourierAidSafe(p))return;
            RevealCourierIncident(p);p.courierIncidentAided=true;p.courierIncident=CourierStabilized;
            Milestone("Courier stabilized • "+p.Name);
        }
        public string TreatCourierMission()
        {
            var p=CourierIncidentSelected;
            if(p==null||!p.courierIncidentKnown||p.courierIncident!=CourierNeedsAid||!CourierAidNear(p))return "Approach the wounded courier";
            if(!CourierAidSafe(p))return "Clear the threats before treating the courier";
            if(p.bleedRate<=0)return "Courier is no longer bleeding";
            bool Have(Item item)=>AtCamp?Stock(item)>0:bag.Count(item)>0;
            if(!Have(Item.Bandage)&&!Have(Item.Kit))return "Need a bandage or first-aid kit";
            Item item=Have(Item.Bandage)?Item.Bandage:Item.Kit;
            string result=Supply(p,item);
            return p.courierIncident==CourierStabilized?"Courier stabilized":result;
        }
        void CourierIncidentReturned(Resident p)
        {
            if(p.courierIncident is not (CourierNeedsAid or CourierStabilized))return;
            p.courierIncident=p.courierIncidentAided?CourierReturned:CourierReturnedAlone;
            RelationshipCourierReturned(p);
            if(p.courierIncidentKnown)Milestone((p.courierIncidentAided?"Courier returned with help • ":"Courier returned without aid • ")+p.Name);
            ClearCourierTracking(p);
        }
        void CourierIncidentCargoRecovered(Resident p)
        {
            if(p.courierIncident==0)p.courierIncidentOrigin=p.courier.origin;
            if(!p.courierIncidentKnown)
            {
                p.courierIncident=CourierFallen;RevealCourierIncident(p);
            }
            p.courierIncident=CourierCargoRecovered;ObserveMissionSkillPoints();
            if(p.courierIncidentKnown)LogEntry("Courier cargo secured • "+p.Name);
            ClearCourierTracking(p);
        }
        public string RecoverCourierMissionCargo()
        {
            var p=CourierIncidentSelected;
            if(p==null||!p.courierIncidentKnown||p.courierIncident!=CourierFallen)return "No recoverable courier cargo";
            return RecoverCrewCargo(p);
        }
        void CourierMissionTick()
        {
            foreach(var p in camp.people)
            {
                // Legacy saves with a currently wounded courier enter the same actual situation.
                if(p.courier.Active&&p.courierIncident==0)CourierIncidentInjury(p);
                if(p.hp<=0&&p.courier.HasCargo&&p.courierIncident==0)
                {
                    p.courierIncidentOrigin=p.courier.origin;p.courierIncident=CourierFallen;
                }
                if(p.courierIncident==CourierNeedsAid&&p.hp>0&&p.courier.Active&&p.bleedRate<=0)
                {
                    p.courierIncident=CourierStabilized;
                    if(p.courierIncidentKnown)LogEntry("Courier bleeding stopped • "+p.Name);
                }
                if(!p.courierIncidentKnown&&p.courierIncident is CourierNeedsAid or CourierStabilized or CourierFallen)
                    RevealCourierIncident(p);
            }
            if(tracking==CourierMissionTracking&&!CourierIncidentOpen(CourierById(courierMissionTarget)))tracking=0;
        }
        void RestoreCourierIncidents()
        {
            foreach(var p in camp.people)
            {
                if(p.courierIncident<0||p.courierIncident>CourierReturnedAlone)
                {ResetCourierIncident(p);continue;}
                if(p.courierIncident==0){p.courierIncidentKnown=p.courierIncidentAided=false;continue;}
                if(Base(p.courierIncidentOrigin)==null)p.courierIncidentOrigin=p.homeId;
                if(p.courierIncident is CourierNeedsAid or CourierStabilized)
                {
                    if(p.hp<=0)p.courierIncident=p.courier.HasCargo?CourierFallen:CourierLost;
                    else if(!p.courier.Active)p.courierIncident=p.courierIncidentAided?CourierReturned:CourierReturnedAlone;
                    else if(p.courierIncident==CourierStabilized&&p.bleedRate>0&&p.hp<60)p.courierIncident=CourierNeedsAid;
                }
                if(p.courierIncident==CourierFallen&&!p.courier.HasCargo)p.courierIncident=CourierCargoRecovered;
            }
            if(CourierById(courierMissionTarget)==null)courierMissionTarget=-1;
            if(tracking==CourierMissionTracking&&!CourierIncidentOpen(CourierById(courierMissionTarget)))tracking=0;
        }
    }
}
