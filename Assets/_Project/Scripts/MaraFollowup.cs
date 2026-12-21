using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int MaraFollowTracking=34,MaraFollowOpen=1,MaraFollowFiled=2,MaraFollowMinutes=25;
        public int maraFollowStatus,maraFollowBase=-1,maraFollowBay=-1,maraFollowPatient=-1,maraFollowMedic=-1;
        public float maraFollowStartedAt,maraFollowRegisteredAt,maraFollowTreatedAt,maraFollowCheckedAt,maraFollowFiledAt;
        bool MaraFollowEligible=>Origin==SurvivorOrigin.ClinicAide&&PersonalStoryCompleted&&maraWardStatus is MaraWardStocked or MaraWardTreated;
        public bool MaraFollowDiscovered=>MaraFollowEligible&&maraFollowStatus>0;
        public bool MaraFollowActive=>MaraFollowDiscovered&&maraFollowStatus==MaraFollowOpen;
        public int MaraFollowRow=>IrisExitRow+(IrisExitDiscovered?1:0);
        Fitting MaraFollowAdmissions=>ByKey(Parcel.Mercy)?.Find(Fixture.Note);
        Settlement MaraFollowSite=>maraFollowBase>=0?Base(maraFollowBase):null;
        Resident MaraFollowPatient=>maraFollowPatient>=0&&maraFollowPatient<camp.people.Count?camp.people[maraFollowPatient]:null;
        bool MaraFollowAdmissionNear(Fitting o)=>o!=null&&MaraWardOnFoot&&o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&
            o.house.Sight(X,Z,o.X,o.Z)&&!LocalCampDanger(4);
        bool MaraFollowSafe(Settlement b)=>MaraWardOnFoot&&b?.claimed==true&&b.id!=Parcel.Mercy&&!b.physicalRaid&&b.warning<=0&&!LocalCampDanger(4);
        bool MaraFollowMedicalStaff(Resident p,Installation s,Settlement b)=>MedicalSettled(p,b)&&p.job==Duty.Medic&&
            (p.bay<0||p.bay==s.bay)&&p.hp>=30&&p.bleedRate==0&&p.woundSeverity<50&&p.hunger<83&&p.thirst<83&&p.fatigue<85;
        Installation MaraFollowFacility(Settlement b,int bay)=>b?.sites.Find(s=>s.kind==Facility.Infirmary&&s.Ready&&(bay<0||s.bay==bay));
        bool MaraFollowNearBed(Installation s)
        {
            if(s==null||Range(s.X,s.Z)>3.3f)return false;
            var box=s.Bounds;float dx=X-box.x,dz=Z-box.z;
            float factor=Math.Max(Math.Abs(dx)/(box.w*.5f+.12f),Math.Abs(dz)/(box.d*.5f+.12f));
            return factor>=1&&Clear(X,Z,box.x+dx/factor,box.z+dz/factor);
        }
        (Settlement site,Installation bed) MaraFollowLocalAid()
        {
            Settlement site=null;Installation bed=null;float closest=3.4f;
            void Check(Settlement b)
            {
                if(!MaraFollowSafe(b))return;
                foreach(var s in b.sites)
                    if(s.Ready&&s.kind==Facility.Infirmary&&MaraFollowNearBed(s)&&Range(s.X,s.Z)<closest&&
                        camp.people.Exists(p=>MaraFollowMedicalStaff(p,s,b)))
                    {site=b;bed=s;closest=Range(s.X,s.Z);}
            }
            Check(camp);foreach(var b in outposts)Check(b);return (site,bed);
        }
        public string MaraFollowPatientName=>MaraFollowPatient?.Name??"";
        public int MaraFollowRemaining=>maraFollowTreatedAt<=0?0:Math.Max(0,(int)Math.Ceiling(MaraFollowMinutes-(MealNow-maraFollowTreatedAt)));
        public bool MaraFollowCanRegister
        {
            get
            {
                if(!MaraFollowActive||maraFollowTreatedAt>0)return false;
                var place=MaraFollowLocalAid();
                return place.bed!=null&&(place.site.id!=maraFollowBase||place.bed.bay!=maraFollowBay);
            }
        }
        public bool MaraFollowCanCheck=>MaraFollowActive&&maraFollowTreatedAt>0&&maraFollowCheckedAt<=0&&
            MealNow-maraFollowTreatedAt>=MaraFollowMinutes&&MaraFollowSafe(MaraFollowSite)&&MedicalSettled(MaraFollowPatient,MaraFollowSite)&&
            MaraFollowPatient.hp>=60&&MaraFollowPatient.bleedRate==0&&MaraFollowPatient.woundSeverity<50&&
            Range(MaraFollowPatient.x,MaraFollowPatient.z)<=2.6f&&Clear(X,Z,MaraFollowPatient.x,MaraFollowPatient.z);
        public bool MaraFollowCanFile=>MaraFollowActive&&maraFollowCheckedAt>0&&MaraFollowAdmissionNear(MaraFollowAdmissions);
        public string MaraFollowLabel=>maraFollowStatus==MaraFollowFiled?"Follow-up round filed":maraFollowCheckedAt>0?"RETURN":"Active";
        public string MaraFollowObjective=>!MaraFollowActive?MaraFollowLabel:
            maraFollowCheckedAt>0?"File the follow-up at Mercy admissions":
            maraFollowTreatedAt>0?"Recheck the actual patient after twenty-five minutes":
            maraFollowBase<0?"Register a staffed infirmary outside Mercy":"Witness paid treatment by the local medic";
        public string MaraFollowInstruction=>maraFollowStatus switch{
            MaraFollowFiled=>"Mara witnessed local treatment and verified the patient later in person. This records one handover; it does not guarantee the patient's later health.",
            MaraFollowOpen when maraFollowCheckedAt>0=>"The follow-up confirmed a stable resident in person. Return to the original Mercy admissions note to file the historical care record.",
            MaraFollowOpen when maraFollowTreatedAt>0=>"Return to the same actual resident at least twenty-five in-game minutes after treatment. Check them safely when they are settled, stable and no longer bleeding.",
            MaraFollowOpen when maraFollowBase>=0=>"When a real wounded resident needs care, keep the selected aid station staffed and supplied with clean water and a bandage. Stay nearby while the actual medic treats them. The quest never creates injuries.",
            MaraFollowOpen=>"Choose a built, staffed infirmary in a claimed settlement outside Mercy. Register it while standing beside the actual bed. This is a local care round, not another production batch.",
            _=>"After Mara's Living Ward report, read the original Mercy admissions note again."};
        void ObserveMaraFollowNote(Fitting o)
        {
            if(!MaraFollowEligible||maraFollowStatus!=0||o!=MaraFollowAdmissions||!MaraFollowAdmissionNear(o))return;
            maraFollowStatus=MaraFollowOpen;maraFollowStartedAt=MealNow;LogEntry("Mara opened a community follow-up round");
        }
        public string RegisterMaraFollow()
        {
            if(!MaraFollowCanRegister)return "Find a safe staffed infirmary outside Mercy";
            var place=MaraFollowLocalAid();
            maraFollowBase=place.site.id;maraFollowBay=place.bed.bay;maraFollowRegisteredAt=MealNow;
            LogEntry("Mara registered a local staffed infirmary");return "Local infirmary registered";
        }
        // Only the local Duty.Medic action calls this after ordinary bandage
        // and clean water debits and a real positive injury-state change.
        void ObserveMaraFollowTreatment(Settlement b,Installation s,Resident medic,Resident patient,float hp,float wound,float bleed)
        {
            if(!MaraFollowActive||maraFollowRegisteredAt<=0||maraFollowTreatedAt>0||b?.id!=maraFollowBase||s?.bay!=maraFollowBay||
                !MaraFollowSafe(b)||!MaraFollowNearBed(s)||!MaraFollowMedicalStaff(medic,s,b)||!MedicalSettled(patient,b)||
                patient==medic||patient.Gap(s.X,s.Z)>2.6f||medic.Gap(s.X,s.Z)>1.6f||
                !(bleed>0||wound>0)||!(patient.hp>hp||patient.bleedRate<bleed||patient.woundSeverity<wound))return;
            maraFollowPatient=patient.id;maraFollowMedic=medic.id;maraFollowTreatedAt=MealNow;
            LogEntry("Mara witnessed actual treatment at the local aid station");
        }
        void CheckMaraFollow()
        {
            if(!MaraFollowActive||maraFollowTreatedAt<=0||maraFollowCheckedAt>0)return;
            var p=MaraFollowPatient;
            if(p!=null&&p.hp>0&&p.homeId==maraFollowBase)return;
            maraFollowPatient=maraFollowMedic=-1;maraFollowTreatedAt=0;
            LogEntry("The patient could not complete the follow-up");
        }
        public string CheckMaraPatient()
        {
            if(!MaraFollowCanCheck)return "Meet the stable patient safely after twenty-five minutes";
            maraFollowCheckedAt=MealNow;LogEntry("Mara checked the actual recovering patient");return "Patient follow-up recorded";
        }
        public string FileMaraFollow()
        {
            if(maraFollowStatus==MaraFollowFiled)return "Follow-up round already filed";
            if(!MaraFollowCanFile)return "Return safely to Mercy admissions with the follow-up";
            maraFollowStatus=MaraFollowFiled;maraFollowFiledAt=MealNow;
            if(tracking==MaraFollowTracking)tracking=0;LogEntry(MaraFollowLabel);return MaraFollowLabel;
        }
        public bool TrackMaraFollow()
        {
            if(!MaraFollowActive)return false;tracking=MaraFollowTracking;pin=-1;ClearGuide();return true;
        }
        public bool MaraFollowDestination(out float x,out float z)
        {
            x=z=0;if(!MaraFollowActive)return false;
            if(level!=0||maraFollowCheckedAt>0)
            {
                var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):MaraFollowAdmissions;
                if(o==null)return false;x=o.X;z=o.Z;return true;
            }
            if(maraFollowTreatedAt>0&&MaraFollowPatient is Resident p){x=p.x;z=p.z;return true;}
            var site=MaraFollowFacility(MaraFollowSite,maraFollowBay)??MaraFollowFacility(camp,-1);
            if(site==null)foreach(var b in outposts)if(b.claimed&&b.id!=Parcel.Mercy&&(site=MaraFollowFacility(b,-1))!=null)break;
            if(site==null){x=camp.GateX;z=camp.GateZ;return true;}x=site.X;z=site.Z;return true;
        }
        public void RestoreMaraFollow()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!MaraFollowEligible||maraFollowStatus<0||maraFollowStatus>MaraFollowFiled||maraFollowStatus>0&&!At(maraFollowStartedAt))maraFollowStatus=0;
            if(maraFollowStatus==0)maraFollowStartedAt=0;
            if(maraFollowStatus==0||!At(maraFollowRegisteredAt)||maraFollowRegisteredAt<maraFollowStartedAt||
                MaraFollowSite?.claimed!=true||maraFollowBase==Parcel.Mercy||maraFollowBay<0)
            {maraFollowBase=maraFollowBay=-1;maraFollowRegisteredAt=0;}
            if(maraFollowRegisteredAt<=0||!At(maraFollowTreatedAt)||maraFollowTreatedAt<maraFollowRegisteredAt||
                MaraFollowPatient==null||maraFollowMedic<0||maraFollowMedic>=camp.people.Count||maraFollowPatient==maraFollowMedic)
            {maraFollowPatient=maraFollowMedic=-1;maraFollowTreatedAt=0;}
            if(maraFollowTreatedAt<=0||!At(maraFollowCheckedAt)||maraFollowCheckedAt<maraFollowTreatedAt+MaraFollowMinutes)maraFollowCheckedAt=0;
            if(maraFollowStatus==MaraFollowFiled&&(maraFollowCheckedAt<=0||!At(maraFollowFiledAt)||maraFollowFiledAt<maraFollowCheckedAt))maraFollowStatus=MaraFollowOpen;
            if(maraFollowStatus!=MaraFollowFiled)maraFollowFiledAt=0;
            if(!MaraFollowActive&&tracking==MaraFollowTracking)tracking=0;
        }
    }
}
