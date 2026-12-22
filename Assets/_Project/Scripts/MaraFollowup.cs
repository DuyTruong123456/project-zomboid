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

        // Fourth original story is a field-response receipt, not another
        // make-believe patient or another free source of supplies.
        public const int MaraFieldTracking=42;
        public int maraFieldPatient=-1,maraFieldItem=-1;
        public bool maraFieldBleedingStopped;
        public float maraFieldAt,maraFieldFiledAt,maraFieldX,maraFieldZ;
        bool MaraFieldEligible=>MaraFollowEligible&&maraFollowStatus==MaraFollowFiled;
        public bool MaraFieldDiscovered=>MaraFieldEligible&&maraFieldAt>0;
        public bool MaraFieldActive=>MaraFieldDiscovered&&maraFieldFiledAt<=0;
        public bool MaraFieldCanFile=>MaraFieldActive&&MaraFollowAdmissionNear(MaraFollowAdmissions);
        public int MaraFieldRow=>MorganReadingRow+(MorganReadingDiscovered?1:0);
        public string MaraFieldPatientName=>maraFieldPatient>=0&&maraFieldPatient<camp.people.Count?camp.people[maraFieldPatient].Name:"";
        public string MaraFieldLabel=>maraFieldFiledAt>0?"Field aid report filed":"RETURN";
        public string MaraFieldObjective=>MaraFieldActive?"File the field-aid receipt at Mercy admissions":MaraFieldLabel;
        public string MaraFieldInstruction=>maraFieldFiledAt>0?
            "Mara recorded one genuine roadside treatment. The companion's later condition can change, but the paid care is part of the county's history.":
            "Outside the safety of the settlement, Mara used real medical supplies to help an injured companion in person. Return to Mercy admissions to record the actual field treatment.";
        void ObserveMaraFieldCare(Resident p,Item item,float oldHealth,float oldWound,float oldBleed)
        {
            if(!MaraFieldEligible||MaraFieldDiscovered||p==null||!p.team||p.hp<=0||level!=0||inside!=null||AtCamp||
                Combat||LocalCampDanger(4)||driver!=0||boarding!=0||p.level!=level||Range(p.x,p.z)>=3||!Clear(X,Z,p.x,p.z)||
                item is not (Item.Bandage or Item.Antiseptic or Item.Kit)||!(p.hp>oldHealth||p.woundSeverity<oldWound||p.bleedRate<oldBleed))return;
            maraFieldPatient=p.id;maraFieldItem=(int)item;maraFieldBleedingStopped=oldBleed>0&&p.bleedRate==0;
            maraFieldX=X;maraFieldZ=Z;maraFieldAt=MealNow;LogEntry("Mara treated a real wounded companion in the field");
        }
        public bool TrackMaraField()
        {
            if(!MaraFieldActive)return false;tracking=MaraFieldTracking;pin=-1;ClearGuide();return true;
        }
        public bool MaraFieldDestination(out float x,out float z)
        {
            x=z=0;if(!MaraFieldActive)return false;
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):MaraFollowAdmissions;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileMaraField()
        {
            if(maraFieldFiledAt>0)return "Field aid report already filed";
            if(!MaraFieldCanFile)return "Return safely to Mercy admissions";
            maraFieldFiledAt=MealNow;if(tracking==MaraFieldTracking)tracking=0;LogEntry(MaraFieldLabel);return MaraFieldLabel;
        }
        public void RestoreMaraField()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            if(!MaraFieldEligible||!Stamp(maraFieldAt)||maraFieldAt<maraFollowFiledAt||maraFieldPatient<0||maraFieldPatient>=camp.people.Count||
                maraFieldItem!=(int)Item.Bandage&&maraFieldItem!=(int)Item.Antiseptic&&maraFieldItem!=(int)Item.Kit||
                !(Math.Abs(maraFieldX)<=County.Edge&&Math.Abs(maraFieldZ)<=County.Edge))
            {maraFieldAt=maraFieldX=maraFieldZ=0;maraFieldPatient=maraFieldItem=-1;maraFieldBleedingStopped=false;}
            if(maraFieldAt<=0||!Stamp(maraFieldFiledAt)||maraFieldFiledAt<maraFieldAt)maraFieldFiledAt=0;
            if(!MaraFieldActive&&tracking==MaraFieldTracking)tracking=0;
        }

        // Fifth original chapter: a real bandage shipment from Mercy to a
        // working community infirmary, only when actually witnessed locally.
        public const int MaraSupplyTracking=48;
        public int maraSupplyCourier=-1,maraSupplyDestination=-1,maraSupplyAmount;
        public float maraSupplyAt,maraSupplyFiledAt;
        bool MaraSupplyEligible=>MaraFieldEligible&&maraFieldFiledAt>0;
        public bool MaraSupplyDiscovered=>MaraSupplyEligible&&maraSupplyAt>0;
        public bool MaraSupplyActive=>MaraSupplyDiscovered&&maraSupplyFiledAt<=0;
        public bool MaraSupplyCanFile=>MaraSupplyActive&&MaraFollowAdmissionNear(MaraFollowAdmissions);
        public int MaraSupplyRow=>EliBackupRow+(EliBackupDiscovered?1:0);
        public string MaraSupplyPlace=>Base(maraSupplyDestination)?.Name??"Greywood";
        public string MaraSupplyCourierName=>maraSupplyCourier>=0&&maraSupplyCourier<camp.people.Count?camp.people[maraSupplyCourier].Name:"";
        public string MaraSupplyLabel=>maraSupplyFiledAt>0?"Medical delivery filed":"RETURN";
        public string MaraSupplyObjective=>MaraSupplyActive?"File Mercy's medical delivery at admissions":MaraSupplyLabel;
        public string MaraSupplyInstruction=>maraSupplyFiledAt>0?
            "Mara recorded a real witnessed shipment of bandages from Mercy to a working community infirmary. The bandages reached its stores; later patient care is a separate event.":
            "A survivor carried actual bandages from Mercy to a claimed settlement with a working aid station. Mara witnessed the arrival at the destination. Return to Mercy admissions to record this medical supply link.";
        void ObserveMaraSupply(Resident courier,Settlement receiver,Item item,int amount)
        {
            if(!MaraSupplyEligible||MaraSupplyDiscovered||courier==null||courier.courier.origin!=Parcel.Mercy||item!=Item.Bandage||
                amount<1||amount>2||receiver==null||receiver.id==Parcel.Mercy||!receiver.claimed||receiver.physicalRaid||
                receiver.Levels(Facility.Infirmary)<=0||!MaraWardOnFoot||LocalCampDanger(4)||courier.level!=0||
                Range(courier.x,courier.z)>6||!Clear(X,Z,courier.x,courier.z))return;
            maraSupplyCourier=courier.id;maraSupplyDestination=receiver.id;maraSupplyAmount=amount;maraSupplyAt=MealNow;
            LogEntry("Mara witnessed an actual bandage delivery from Mercy");
        }
        public bool TrackMaraSupply()
        {
            if(!MaraSupplyActive)return false;tracking=MaraSupplyTracking;pin=-1;ClearGuide();return true;
        }
        public bool MaraSupplyDestination(out float x,out float z)
        {
            x=z=0;if(!MaraSupplyActive)return false;var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):MaraFollowAdmissions;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public string FileMaraSupply()
        {
            if(maraSupplyFiledAt>0)return "Medical delivery already filed";
            if(!MaraSupplyCanFile)return "Return safely to Mercy admissions";
            maraSupplyFiledAt=MealNow;if(tracking==MaraSupplyTracking)tracking=0;LogEntry(MaraSupplyLabel);return MaraSupplyLabel;
        }
        public void RestoreMaraSupply()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            if(!MaraSupplyEligible||!Stamp(maraSupplyAt)||maraSupplyAt<maraFieldFiledAt||maraSupplyCourier<0||maraSupplyCourier>=camp.people.Count||
                maraSupplyDestination<0||maraSupplyDestination==Parcel.Mercy||maraSupplyDestination>0&&ByKey(maraSupplyDestination)==null||maraSupplyAmount<1||maraSupplyAmount>2)
            {maraSupplyAt=0;maraSupplyCourier=maraSupplyDestination=-1;maraSupplyAmount=0;}
            if(maraSupplyAt<=0||!Stamp(maraSupplyFiledAt)||maraSupplyFiledAt<maraSupplyAt)maraSupplyFiledAt=0;
            if(!MaraSupplyActive&&tracking==MaraSupplyTracking)tracking=0;
        }
    }
    public static class MaraFieldChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Mara field: "+why);}
        static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
        public static void ObserveSupply(Expedition g)
        {
            Need(g.maraFieldFiledAt>0&&!g.MaraSupplyDiscovered,"fifth hidden until actual medical delivery");
            g.scares=false;g.health=100;g.hunger=g.thirst=g.fatigue=0;g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;g.Energy=1;
            var h=g.ByKey(Parcel.Mercy);var source=g.MercyClinicSource;var receiver=g.camp;
            if(source==null)
            {
                var note=h.Find(Fixture.Note);At(g,note.X+.65f,note.Z);
                var door=h.Find(Fixture.Door);Need(!door.state.open&&!door.state.broken,"actual secure Mercy entrance");
                Need(g.Establish().Contains("claimed"),"actual original Mercy claim");source=g.MercyClinicSource;
            }
            Need(source?.claimed==true&&receiver.claimed&&receiver.Levels(Facility.Infirmary)>0,"real two settlements with working destination aid station");
            source.nextRaid=receiver.nextRaid=999;
            // A separate real resident is made available by the test fixture.
            var courier=g.camp.people.Find(p=>p.id!=g.maraFieldPatient&&p.id!=g.maraFollowMedic&&!p.joined);
            if(courier==null)courier=g.camp.people.Find(p=>p.id!=g.maraFieldPatient&&p.id!=g.maraFollowMedic&&!p.courier.Active&&!p.ride.Active);
            Need(courier!=null,"available actual resident");
            courier.joined=courier.seen=true;courier.homeId=source.id;courier.level=0;
            void Gate()
            {
                g.selectedCamp=source.id;At(g,source.GateX+.65f,source.GateZ);
                courier.x=source.GateX;courier.z=source.GateZ;courier.hp=100;courier.hunger=courier.thirst=courier.fatigue=5;
                courier.woundSeverity=courier.bleedRate=0;courier.team=courier.escort=false;courier.job=Duty.Rest;
            }
            Gate();Need(source.stores.Add(Item.Bandage,2),"fixture finite Mercy stock");
            int origin=source.stores.Count(Item.Bandage),deliveries=receiver.courierDeliveries;
            Need(g.DispatchCourier(courier,receiver.id,Item.Bandage,1)=="Courier dispatched"&&source.stores.Count(Item.Bandage)==origin-1,"actual paid bandage shipment");
            At(g,100,100);for(int n=0;n<120&&courier.courier.Active;n++)g.Advance(5);
            Need(!courier.courier.Active&&receiver.courierDeliveries==deliveries+1&&!g.MaraSupplyDiscovered,"actual off-screen shipment is not a witnessed story");
            Gate();Need(g.DispatchCourier(courier,receiver.id,Item.Bandage,1)=="Courier dispatched"&&source.stores.Count(Item.Bandage)==origin-2,"actual second paid shipment");
            At(g,receiver.GateX+.8f,receiver.GateZ);
            for(int n=0;n<2500&&courier.courier.Active&&!g.MaraSupplyActive;n++)g.Step(0,0,false,false,false,.05f);
            Need(g.MaraSupplyActive&&g.maraSupplyCourier==courier.id&&g.maraSupplyDestination==receiver.id&&g.maraSupplyAmount==1&&receiver.courierDeliveries==deliveries+2,"actual locally witnessed bandage arrival");
            Need(g.TrackMaraSupply()&&ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.MaraSupply&&row.Tracked&&row.Selection==g.MaraSupplyRow)&&g.FileMaraSupply()=="Return safely to Mercy admissions","actual tracked report and no remote filing");
        }
        public static void Observe(Expedition g)
        {
            Need(g.maraFollowStatus==Expedition.MaraFollowFiled&&!g.MaraFieldDiscovered,"fourth hidden before actual field care");
            var patient=g.camp.people[g.maraFollowPatient];g.selectedCamp=0;g.scares=false;
            g.health=100;g.hunger=g.thirst=g.fatigue=0;g.Energy=1;
            At(g,8,20);patient.hp=100;patient.team=true;patient.order=Order.Stay;patient.level=0;patient.x=8;patient.z=24;
            g.obstacles.Clear();g.enemies.Add(new Infected(999,8,24.6f){brute=true});g.Think(.05f,false);
            Need(patient.hp<100&&patient.bleedRate>0&&!g.MaraFieldDiscovered,"actual hostile contact wounds existing companion without quest credit");
            At(g,8.7f,24);g.bag.Add(Item.Bandage);int bandages=g.bag.Count(Item.Bandage);
            Need(g.inside==null&&!g.AtCamp&&g.Range(patient.x,patient.z)<3&&g.Clear(g.X,g.Z,patient.x,patient.z),"actual nearby safe outdoor treatment point");
            g.Supply(patient,Item.Bandage);
            Need(g.bag.Count(Item.Bandage)==bandages-1&&patient.bleedRate==0,"actual finite paid field treatment and bleeding stopped");
            Need(g.MaraFieldActive&&g.maraFieldPatient==patient.id&&g.maraFieldBleedingStopped&&g.TrackMaraField(),"actual nearby treatment triggers historical field receipt");
            Need(ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.MaraField&&row.Tracked&&row.Selection==g.MaraFieldRow)&&g.FileMaraField()=="Return safely to Mercy admissions","real tracked and no remote filing");
        }
    }
}
