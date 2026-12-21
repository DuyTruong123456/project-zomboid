using System;
namespace Greywood
{
    public readonly struct RecoveryEpilogueSummary
    {
        public readonly int stable,claims,residents,trusted;
        public readonly RecoveryService services;
        public RecoveryEpilogueSummary(int stable,int claims,int residents,int trusted,RecoveryService services)
        {this.stable=stable;this.claims=claims;this.residents=residents;this.trusted=trusted;this.services=services;}
        public int ServiceCount
        {
            get{int count=0;for(int i=0;i<7;i++)if(((int)services&(1<<i))!=0)count++;return count;}
        }
    }
    public sealed partial class Expedition
    {
        public const int RecoveryEpilogueTracking=11,RecoveryCountyCharter=1,RecoveryRefugeCharter=2;
        public int recoveryEpilogueChoice,recoveryEpilogueDay,recoveryEpilogueStable,recoveryEpilogueClaims,
            recoveryEpilogueResidents,recoveryEpilogueTrusted,recoveryEpilogueServices,recoveryEpilogueOrigin;
        public bool recoveryEpiloguePersonalKnown,recoveryEpiloguePersonalComplete;
        public bool RecoveryEpilogueActive=>recoveryGoalAchieved&&recoveryEpilogueChoice==0;
        public bool RecoveryEpilogueFiled=>recoveryEpilogueChoice==RecoveryCountyCharter||recoveryEpilogueChoice==RecoveryRefugeCharter;
        public string RecoveryEpilogueObjective=>"Return home to record the recovery charter";
        public string RecoveryEpilogueLabel=>recoveryEpilogueChoice switch
        {RecoveryCountyCharter=>"Mutual-aid charter",RecoveryRefugeCharter=>"Local refuge charter",_=>"Awaiting final report"};
        public string RecoveryEpilogueInstruction=>recoveryEpilogueChoice switch
        {
            RecoveryCountyCharter=>"You recorded a county that helps its neighbors. This is a promise of intent, not an automatic obligation. Free play continues.",
            RecoveryRefugeCharter=>"You recorded a refuge that keeps its people safe first. Existing friendships and trade remain open. Free play continues.",
            _=>recoveryGoalAchieved?
                "At the safe home radio, choose a county mutual-aid charter or a local refuge charter. Your story choice changes no supplies, trust or automatic policy. Free play continues.":
                "Complete the original water mission and genuinely stabilize three districts to earn this optional finale."
        };
        SurvivorOrigin EpilogueOrigin=>RecoveryEpilogueFiled?(SurvivorOrigin)recoveryEpilogueOrigin:HasPersonalStory?Origin:SurvivorOrigin.Morgan;
        public string RecoveryEpilogueReflection=>EpilogueOrigin switch
        {
            SurvivorOrigin.ClinicAide=>"Mara remembers the dark wards. No future is worth building without a place for the wounded.",
            SurvivorOrigin.RailTechnician=>"Eli remembers the silent freight signal. The next journey should carry living people and real supplies.",
            SurvivorOrigin.ForestSurveyor=>"Noa remembers the flooded trail. A new map matters only if there are people to walk it.",
            SurvivorOrigin.Projectionist=>"Inez remembers the interrupted screening. Keeping stories alive may be part of keeping people alive.",
            SurvivorOrigin.FireResponder=>"Calder remembers the final dispatch. The work of protecting a neighbor need not end with one crew.",
            _=>"Morgan remembers the first night and Willow Academy. A shelter is no longer just the place to survive until morning."
        };
        public string RecoveryEpiloguePersonalLabel
        {
            get
            {
                bool known=RecoveryEpilogueFiled?recoveryEpiloguePersonalKnown:HasPersonalStory;
                bool done=RecoveryEpilogueFiled?recoveryEpiloguePersonalComplete:PersonalStoryCompleted;
                return !known?"Personal history unrecorded":done?"Personal report completed":"Personal story remains open";
            }
        }
        // This overview deliberately reuses the real recovery computation.
        // No forecast, manufactured service, or mutation is introduced here.
        public RecoveryEpilogueSummary RecoveryEpilogueLive()
        {
            int stable=0,claims=0,residents=0,trusted=0;RecoveryService services=0;
            for(int i=0;i<9;i++)
            {
                var district=RecoveryDistrict(i);
                if(district.tier==5)stable++;
                claims+=district.bases;residents+=district.residents;services|=district.services;
            }
            foreach(var b in outposts)if(b.claimed&&b.communityTrust>0)trusted++;
            return new RecoveryEpilogueSummary(stable,claims,residents,trusted,services);
        }
        public RecoveryEpilogueSummary RecoveryEpilogueRecorded=>new RecoveryEpilogueSummary(
            recoveryEpilogueStable,recoveryEpilogueClaims,recoveryEpilogueResidents,recoveryEpilogueTrusted,(RecoveryService)recoveryEpilogueServices);
        public bool TrackRecoveryEpilogue()
        {
            if(!RecoveryEpilogueActive)return false;
            tracking=RecoveryEpilogueTracking;pin=-1;ClearGuide();return true;
        }
        public bool RecoveryEpilogueDestination(out float x,out float z)
        {
            x=z=0;if(!RecoveryEpilogueActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            return true; // the actual original shelter, including its radio
        }
        public string FileRecoveryEpilogue(int choice)
        {
            if(RecoveryEpilogueFiled)return "Recovery charter already recorded";
            if(!RecoveryEpilogueActive)return "Earn the regional recovery milestone first";
            if(choice!=RecoveryCountyCharter&&choice!=RecoveryRefugeCharter)return "Choose a recovery charter";
            if(!FieldLeadHome||!camp.claimed||!transmitted||Open||WalkingStairs||camp.physicalRaid||camp.warning>0||CourierThreat(0,0,7))
                return "Return to the safe home radio";
            // The earned milestone remains valid even if today's districts
            // have subsequently lost services. Record the truth on this day.
            var summary=RecoveryEpilogueLive();
            recoveryEpilogueDay=day;recoveryEpilogueStable=summary.stable;recoveryEpilogueClaims=summary.claims;
            recoveryEpilogueResidents=summary.residents;recoveryEpilogueTrusted=summary.trusted;recoveryEpilogueServices=(int)summary.services;
            recoveryEpilogueOrigin=(int)(HasPersonalStory?Origin:SurvivorOrigin.Morgan);
            recoveryEpiloguePersonalKnown=HasPersonalStory;recoveryEpiloguePersonalComplete=PersonalStoryCompleted;
            recoveryEpilogueChoice=choice;
            if(tracking==RecoveryEpilogueTracking)tracking=0;
            LogEntry("Recovery charter recorded • "+RecoveryEpilogueLabel);
            LogEntry(RecoveryEpilogueReflection);LogEntry(RecoveryEpilogueInstruction);
            return "Recovery charter recorded";
        }
        void RestoreRecoveryEpilogue()
        {
            // Old saves have no charter; the actual earned goal is never reset.
            bool valid=RecoveryEpilogueFiled&&recoveryGoalAchieved&&recoveryEpilogueDay>=1&&recoveryEpilogueDay<=day&&
                recoveryEpilogueStable>=0&&recoveryEpilogueStable<=9&&recoveryEpilogueClaims>=0&&recoveryEpilogueClaims<=5&&
                recoveryEpilogueResidents>=0&&recoveryEpilogueResidents<=camp.people.Count&&recoveryEpilogueTrusted>=0&&recoveryEpilogueTrusted<=4&&
                recoveryEpilogueServices>=0&&recoveryEpilogueServices<=127&&recoveryEpilogueOrigin>=0&&recoveryEpilogueOrigin<SurvivorBackground.Count;
            if(!valid)
            {
                recoveryEpilogueChoice=recoveryEpilogueDay=recoveryEpilogueStable=recoveryEpilogueClaims=recoveryEpilogueResidents=
                    recoveryEpilogueTrusted=recoveryEpilogueServices=recoveryEpilogueOrigin=0;
                recoveryEpiloguePersonalKnown=recoveryEpiloguePersonalComplete=false;
            }
            if(!RecoveryEpilogueActive&&tracking==RecoveryEpilogueTracking)tracking=0;
        }
    }
}
