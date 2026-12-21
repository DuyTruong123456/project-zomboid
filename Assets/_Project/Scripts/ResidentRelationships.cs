using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Resident
    {
        public const int BondRescue=1,BondFood=2,BondWater=4,BondCare=8,BondCourier=16,BondEvidenceMask=31;
        public int relationshipEvidence,relationshipAidUntil;
        public bool relationshipRescuePending;
        public int RelationshipLevel
        {
            get{int count=0;for(int i=0;i<5;i++)if((relationshipEvidence&(1<<i))!=0)count++;return count;}
        }
        public string RelationshipLabel=>RelationshipLevel switch
        {0=>"Bond unformed",1=>"Grateful companion",2 or 3=>"Established bond",_=>"Close companion bond"};
        public string RelationshipEvidenceText
        {
            get
            {
                var notes=new List<string>(5);
                if((relationshipEvidence&BondRescue)!=0)notes.Add("Rescued to safety");
                if((relationshipEvidence&BondFood)!=0)notes.Add("Fed when hungry");
                if((relationshipEvidence&BondWater)!=0)notes.Add("Given needed water");
                if((relationshipEvidence&BondCare)!=0)notes.Add("Treated injury");
                if((relationshipEvidence&BondCourier)!=0)notes.Add("Courier rescued");
                return string.Join(" • ",notes);
            }
        }
    }
    public sealed partial class Expedition
    {
        public const int RelationshipAidCooldown=12*60;
        int RelationshipNow=>(int)(day*1440+minutes);
        void RecordRelationshipEvidence(Resident p,int evidence)
        {
            if(p==null||!p.joined||p.hp<=0||(p.relationshipEvidence&evidence)!=0)return;
            p.relationshipEvidence|=evidence;
            LogEntry("Personal bond strengthened • "+p.Name+" • "+p.RelationshipLabel);
        }
        // A player may genuinely aid a stranded survivor and leave them there.
        // Credit this memory only when the original physical escort joins.
        void RelationshipInitialHelp(Resident p)
        {
            if(p.aided&&!p.joined&&p.hp>0&&(p.relationshipEvidence&Resident.BondRescue)==0)
                p.relationshipRescuePending=true;
        }
        void RelationshipRescueArrived(Resident p)
        {
            if(!p.relationshipRescuePending)return;
            p.relationshipRescuePending=false;RecordRelationshipEvidence(p,Resident.BondRescue);
        }
        void RelationshipCourierReturned(Resident p)
        {
            // Called only after existing actual courier arrival at a safe
            // origin gate, after a real paid medical aid and return journey.
            if(p.courierIncident==CourierReturned&&p.courierIncidentAided)
                RecordRelationshipEvidence(p,Resident.BondCourier);
        }
        void RelationshipPaidSupply(Resident p,Item item,float oldHunger,float oldThirst,float oldHealth,float oldWound,float oldBleed)
        {
            // Only the player-initiated finite Supply transaction calls this.
            // Ordinary locker consumption, automatic relief and medics do not.
            // Courier medical aid is remembered at real return, not twice.
            if(!p.joined||p.hp<=0||p.courier.Active||RelationshipNow<p.relationshipAidUntil)return;
            int evidence=0;
            if(item==Item.Food&&oldHunger>=60&&p.hunger<=oldHunger-40)evidence=Resident.BondFood;
            else if(item==Item.Water&&oldThirst>=60&&p.thirst<=oldThirst-40)evidence=Resident.BondWater;
            else if((item is Item.Bandage or Item.Kit or Item.Antiseptic)&&
                (oldBleed>0&&p.bleedRate==0||oldWound>=25&&p.woundSeverity<oldWound-10||oldHealth<=60&&p.hp>=oldHealth+8))
                evidence=Resident.BondCare;
            if(evidence==0||(p.relationshipEvidence&evidence)!=0)return;
            p.relationshipAidUntil=RelationshipNow+RelationshipAidCooldown;
            RecordRelationshipEvidence(p,evidence);
        }
        float RelationshipComfort(Resident p,bool safeRest)
        {
            // Extra morale only through the already real, explicit Stay rest
            // state with the player physically close and able to communicate.
            if(!safeRest||health<=0||driver!=0||boarding!=0||p.ride.Active||p.RelationshipLevel<2||
                p.Gap(X,Z)>3.5f||!Clear(X,Z,p.x,p.z))return 0;
            return Math.Min(1.5f,(p.RelationshipLevel-1)*.5f);
        }
        internal void RestoreRelationshipRecords()
        {
            foreach(var p in camp.people)
            {
                if(p.relationshipEvidence<0||p.relationshipEvidence>Resident.BondEvidenceMask||!p.joined)p.relationshipEvidence=0;
                if(p.relationshipAidUntil<0||p.relationshipAidUntil>RelationshipNow+RelationshipAidCooldown+1)p.relationshipAidUntil=0;
                if(!p.aided||p.joined||p.hp<=0||(p.relationshipEvidence&Resident.BondRescue)!=0)p.relationshipRescuePending=false;
            }
        }
    }
}
