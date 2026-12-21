using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        // Fictional survival simulation, independently tracked from hit points.
        public float woundSeverity,bleedRate,woundDressing;
        public bool NeedsTriage=>bleedRate>0||woundSeverity>=25||hp<85;
        public string TraumaLabel=>bleedRate>0?"Bleeding":woundSeverity>=65?"Severe wound":woundSeverity>=25?"Wounded":woundDressing>0?"Dressed wound":woundSeverity>0?"Healing":"Uninjured";
    }
    public sealed partial class Expedition
    {
        void MarkResidentTrauma(Resident p,float damage)
        {
            if(p.hp<=0||damage<3)return;
            p.woundSeverity=Math.Min(100,p.woundSeverity+damage*1.6f);
            p.bleedRate=Math.Min(3,p.bleedRate+damage*.06f);
            p.woundDressing=0;
        }
        void ResidentTraumaClock(float elapsed)
        {
            if(elapsed<=0)return;
            foreach(var p in camp.people)
            {
                if(p.hp<=0||p.woundSeverity<=0&&p.bleedRate<=0&&p.woundDressing<=0)continue;
                for(float left=elapsed;left>.0001f&&p.hp>0;)
                {
                    float n=Math.Min(5,left);left-=n;
                    if(p.bleedRate>0)
                    {
                        p.woundSeverity=Math.Min(100,p.woundSeverity+n*.07f*p.bleedRate);
                        Injure(p,n*p.bleedRate*.055f,false,false);
                    }
                    else
                    {
                        bool recovering=p.woundDressing>0;
                        p.woundSeverity=Math.Max(0,p.woundSeverity-n*(recovering?.18f:.035f));
                        if(p.woundSeverity>=75)Injure(p,n*.018f,false,false);
                    }
                    p.woundDressing=Math.Max(0,p.woundDressing-n);
                    if(p.woundSeverity==0&&p.bleedRate==0)p.woundDressing=0;
                }
            }
        }
        void TreatResidentTrauma(Resident p,Item item)
        {
            switch(item)
            {
                case Item.Bandage:
                    p.bleedRate=0;p.woundSeverity=Math.Max(0,p.woundSeverity-18);p.woundDressing=p.woundSeverity>0?120:0;break;
                case Item.Antiseptic:
                    p.woundSeverity=Math.Max(0,p.woundSeverity-45);p.woundDressing=p.woundSeverity>0&&p.bleedRate==0?120:0;break;
                case Item.Kit:
                    p.bleedRate=p.woundSeverity=p.woundDressing=0;break;
            }
        }
        internal void RestoreResidentTrauma()
        {
            foreach(var p in camp.people)
            {
                p.woundSeverity=ValidPercent(p.woundSeverity);
                p.bleedRate=float.IsNaN(p.bleedRate)?0:Math.Max(0,Math.Min(3,p.bleedRate));
                p.woundDressing=float.IsNaN(p.woundDressing)?0:Math.Max(0,Math.Min(120,p.woundDressing));
                if(p.hp<=0)p.bleedRate=p.woundDressing=0;
            }
        }
        bool CanTriage(Resident p)
        {
            return p.joined&&!p.team&&!p.escort&&!p.ride.Active&&p.hp>0&&p.level==0&&p.homeId==Current.id&&
                p.Gap(Current.X,Current.Z)<18&&p.NeedsTriage&&Stores.Count(Item.Bandage)>0&&
                (p.bleedRate==0&&p.woundSeverity==0||Current.water>0);
        }
        Resident TriagePatient(Installation station,bool arrived)
        {
            Resident best=null;float urgency=-1;
            foreach(var p in camp.people)
            {
                if(!CanTriage(p)||arrived&&p.Gap(station.X,station.Z)>2.6f)continue;
                float score=p.bleedRate*50+p.woundSeverity+(100-p.hp);
                if(score>urgency){best=p;urgency=score;}
            }
            return best;
        }
        Installation TriageStation(Resident patient)
        {
            if(!CanTriage(patient))return null;
            Installation best=null;float distance=float.MaxValue;
            foreach(var s in Current.sites)
            {
                if(s.kind!=Facility.Infirmary||!s.Ready)continue;
                // Respect an assigned facility rather than sending a patient to an unstaffed bed.
                if(!camp.people.Exists(p=>p.joined&&!p.team&&!p.escort&&!p.ride.Active&&p.level==0&&p.homeId==Current.id&&p.Gap(Current.X,Current.Z)<18&&p.hp>=30&&p.job==Duty.Medic&&
                    (p.bay<0||p.bay==s.bay)&&p.hunger<83&&p.thirst<83&&p.fatigue<85&&(p==patient||p.bleedRate==0&&p.woundSeverity<50)))continue;
                float d=patient.Gap(s.X,s.Z);
                if(d<distance){distance=d;best=s;}
            }
            return best;
        }
        bool TreatTriagePatient(Resident medic,Resident patient)
        {
            if(patient==null||!CanTriage(patient)||!Stores.Take(Item.Bandage))return false;
            bool trauma=patient.bleedRate>0||patient.woundSeverity>0;
            if(trauma)Current.water--;
            TreatResidentTrauma(patient,Item.Bandage);
            if(trauma)patient.woundSeverity=Math.Max(0,patient.woundSeverity-15-5*medic.Skill(Duty.Medic));
            patient.hp=Math.Min(100,patient.hp+20+10*medic.Skill(Duty.Medic));
            patient.activity="Treated by "+medic.Name;
            MedicalPaidTreatment(patient);
            if(trauma)LogEntry(medic.Name+" treated "+patient.Name+" at "+Current.Name+" aid station.");
            return true;
        }
    }
}
