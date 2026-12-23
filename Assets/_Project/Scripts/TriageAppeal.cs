using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        public float medicalCriticalMinutes;
        public int medicalAppealCooldown;
    }
    public sealed partial class Expedition
    {
        public const int MedicalAppealTracking=9,MedicalAppealThreshold=10,MedicalAppealCooldown=120;
        public const int MedicalOpen=1,MedicalStabilized=2,MedicalLost=3,MedicalWithdrawn=4,MedicalIndependent=5;
        public int medicalAppealStatus,medicalAppealPatient=-1,medicalAppealBase=-1,medicalAppealCompleted;
        public bool medicalAppealTreated;
        // A legacy open appeal with no timestamp remains treatable, but cannot
        // be presented as a known later Last Shift consequence.
        public float medicalAppealOpenedAt;
        int MedicalNow=>(int)(day*1440+minutes);
        public Resident MedicalPatient=>medicalAppealPatient>=0&&medicalAppealPatient<camp.people.Count?camp.people[medicalAppealPatient]:null;
        public bool MedicalAppealActive=>medicalAppealStatus==MedicalOpen;
        public Settlement MedicalAppealBase=>medicalAppealBase>=0?Base(medicalAppealBase):null;
        public string MedicalAppealObjective=>"Reach the injured resident";
        public string MedicalAppealLabel=>medicalAppealStatus switch
        {
            MedicalOpen=>"Urgent treatment needed",MedicalStabilized=>"Patient stabilized",MedicalLost=>"Patient lost",
            MedicalWithdrawn=>"Patient left settlement",MedicalIndependent=>"Patient no longer critical",_=>"Unheard"
        };
        public string MedicalAppealInstruction=>medicalAppealStatus switch
        {
            MedicalOpen=>"Reach the actual wounded resident. Use a bandage or medical kit, or provide a working aid station, medic, bandage and clean water. Bleeding continues while you travel.",
            MedicalStabilized=>"The resident received actual treatment and is no longer in critical condition.",
            MedicalLost=>"The resident died from their actual condition or further harm. The appeal is closed.",
            MedicalWithdrawn=>"The resident left this settlement's local care. Treat them through their current group or route.",
            MedicalIndependent=>"The resident is no longer critically injured. No relief reward was issued.",
            _=>"A severely injured resident can call for help after ten minutes of unresolved injury. Listen by radio or visit the settlement."
        };
        bool MedicalCritical(Resident p)=>p.bleedRate>=.75f||p.woundSeverity>=65||p.hp<40&&(p.bleedRate>0||p.woundSeverity>=25);
        bool MedicalSettled(Resident p,Settlement b)=>p!=null&&b!=null&&b.claimed&&p.joined&&p.hp>0&&p.homeId==b.id&&p.level==0&&
            !p.team&&!p.escort&&!p.stair.Active&&!p.ride.Active&&!p.courier.Active&&!p.courier.HasCargo&&!CourierIncidentOpen(p)&&p.Gap(b.X,b.Z)<18;
        bool MedicalVisible(Resident p)=>transmitted||level==p.level&&driver==0&&boarding==0&&Range(p.x,p.z)<=13;
        void FinishMedicalAppeal(int state,bool notify)
        {
            if(!MedicalAppealActive)return;
            var p=MedicalPatient;
            medicalAppealStatus=state;
            if(tracking==MedicalAppealTracking)tracking=0;
            if(p!=null)
            {
                p.medicalCriticalMinutes=0;
                p.medicalAppealCooldown=MedicalNow+(state==MedicalWithdrawn?30:MedicalAppealCooldown);
                if(state==MedicalStabilized&&medicalAppealTreated)
                {
                    medicalAppealCompleted=Math.Min(999999,medicalAppealCompleted+1);
                    if(notify)p.morale=Math.Min(100,p.morale+3);
                }
                if(notify)Milestone(MedicalAppealLabel+" • "+p.Name);
            }
        }
        void CheckMedicalAppeal(bool allowNew=true,bool notify=true)
        {
            if(MedicalAppealActive)
            {
                var p=MedicalPatient;
                if(p==null||p.hp<=0){FinishMedicalAppeal(MedicalLost,notify);return;}
                if(!MedicalSettled(p,MedicalAppealBase)){FinishMedicalAppeal(MedicalWithdrawn,notify);return;}
                if(!MedicalCritical(p)&&p.bleedRate<=0&&p.hp>=40)
                {FinishMedicalAppeal(medicalAppealTreated?MedicalStabilized:MedicalIndependent,notify);return;}
                return;
            }
            if(!allowNew||!camp.claimed||health<=0)return;
            Resident best=null;float urgency=-1;
            foreach(var p in camp.people)
            {
                if(p.medicalCriticalMinutes<MedicalAppealThreshold||p.medicalAppealCooldown>MedicalNow||
                    !MedicalSettled(p,Base(p.homeId))||!MedicalCritical(p)||!MedicalVisible(p))continue;
                float score=p.bleedRate*50+p.woundSeverity+(100-p.hp);
                if(score<=urgency)continue;
                best=p;urgency=score;
            }
            if(best==null)return;
            medicalAppealStatus=MedicalOpen;medicalAppealPatient=best.id;medicalAppealBase=best.homeId;medicalAppealTreated=false;medicalAppealOpenedAt=MealNow;
            if(notify)Milestone("Medical appeal • "+best.Name);
        }
        void MedicalAppealTick(float elapsed)
        {
            foreach(var p in camp.people)
            {
                if(!MedicalSettled(p,Base(p.homeId))||!MedicalCritical(p)||p.medicalAppealCooldown>MedicalNow)
                {p.medicalCriticalMinutes=0;continue;}
                p.medicalCriticalMinutes=Math.Min(MedicalAppealThreshold,p.medicalCriticalMinutes+elapsed);
            }
            CheckMedicalAppeal();
        }
        // Call only after the ordinary medicine debit and real injury update.
        void MedicalPaidTreatment(Resident p)
        {
            if(!MedicalAppealActive||p!=MedicalPatient)return;
            medicalAppealTreated=true;CheckMedicalAppeal(false);
        }
        public bool TrackMedicalAppeal()
        {
            if(!MedicalAppealActive||MedicalPatient==null)return false;
            tracking=MedicalAppealTracking;pin=-1;ClearGuide();return true;
        }
        public bool MedicalAppealDestination(out float x,out float z)
        {
            x=z=0;var p=MedicalPatient;
            if(!MedicalAppealActive||p==null||p.hp<=0)return false;
            if(level!=p.level)
            {
                var stairs=ByKey(level)?.Find(Fixture.Stairs);
                if(stairs!=null){x=stairs.X;z=stairs.Z;return true;}
            }
            x=p.x;z=p.z;return true;
        }
        public string TreatMedicalAppeal(Item item)
        {
            CheckMedicalAppeal(false);
            var p=MedicalPatient;
            if(!MedicalAppealActive||p==null)return "No active medical appeal";
            if(item!=Item.Bandage&&item!=Item.Kit&&item!=Item.Antiseptic)return "Choose medical supplies";
            if(level!=p.level||driver!=0||boarding!=0||WalkingStairs||climb>0||Range(p.x,p.z)>2.6f||!Clear(X,Z,p.x,p.z))
                return "Approach the injured resident";
            if(Combat||CourierThreat(p.x,p.z,3))return "Clear threats before treating the resident";
            if(AtCamp&&Current!=MedicalAppealBase)return "Select the injured resident's settlement";
            return Supply(p,item);
        }
        internal void RestoreMedicalAppeal()
        {
            medicalAppealCompleted=Math.Max(0,Math.Min(999999,medicalAppealCompleted));
            if(float.IsNaN(medicalAppealOpenedAt)||float.IsInfinity(medicalAppealOpenedAt)||medicalAppealOpenedAt<0||medicalAppealOpenedAt>MealNow)medicalAppealOpenedAt=0;
            foreach(var p in camp.people)
            {
                p.medicalCriticalMinutes=float.IsNaN(p.medicalCriticalMinutes)?0:Math.Max(0,Math.Min(MedicalAppealThreshold,p.medicalCriticalMinutes));
                if(p.medicalAppealCooldown<0||p.medicalAppealCooldown>MedicalNow+MedicalAppealCooldown+1)p.medicalAppealCooldown=0;
            }
            if(medicalAppealStatus<0||medicalAppealStatus>MedicalIndependent||MedicalPatient==null||MedicalAppealBase==null)
            {medicalAppealStatus=0;medicalAppealPatient=medicalAppealBase=-1;medicalAppealTreated=false;medicalAppealOpenedAt=0;}
            // Restore only verifies the persisted appeal; no new event or morale
            // is issued merely because the game was loaded.
            CheckMedicalAppeal(false,false);
            if(!MedicalAppealActive&&tracking==MedicalAppealTracking)tracking=0;
        }
    }
}
