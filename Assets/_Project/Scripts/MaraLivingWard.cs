using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int MaraWardTracking=22,MaraWardOpen=1,MaraWardBatch=2,MaraWardStocked=3,MaraWardTreated=4;
        public int maraWardStatus,maraWardStartBatches,maraWardBatchNumber,maraWardPatient=-1,maraWardTreatmentItem=-1;
        public float maraWardStartedAt,maraWardQueuedAt,maraWardBatchAt,maraWardTreatmentAt,maraWardFiledAt;
        bool MaraWardEligible=>Origin==SurvivorOrigin.ClinicAide&&PersonalStoryCompleted;
        public bool MaraWardDiscovered=>MaraWardEligible&&maraWardStatus>0;
        public bool MaraWardActive=>MaraWardDiscovered&&maraWardStatus is MaraWardOpen or MaraWardBatch;
        public string MaraWardLabel=>maraWardStatus switch
        {MaraWardOpen=>"Active",MaraWardBatch=>"RETURN",MaraWardStocked=>"Ward supplies recorded",MaraWardTreated=>"Ward treatment recorded",_=>"Unheard"};
        public string MaraWardObjective=>maraWardStatus==MaraWardOpen?
            !mercyClinicInstalled||MercyClinicStation?.Ready!=true?"Restore Mercy's medical workbench":
            maraWardQueuedAt<=0?"Queue a new paid Mercy supply batch":"Complete the new powered Mercy batch":
            maraWardStatus==MaraWardBatch?"Record the working ward at Mercy":MaraWardLabel;
        public string MaraWardInstruction=>maraWardStatus switch
        {
            MaraWardOpen=>"Mara found the old admissions record again. Restore the real Mercy medical workbench, assign a healthy medic and fuel a generator. Queue a new batch with actual cloth, herbs and clean water; previously prepared supplies do not count.",
            MaraWardBatch=>"The ward produced a new paid batch. Return to the actual medical workbench. Record supplies kept in Mercy's locker, or personally use real medical supplies to help a wounded resident at Mercy and record the actual treatment.",
            MaraWardStocked=>"Mara recorded a new batch and verified bandages and salve remained in Mercy's locker at filing. Their present stock may change as residents use them.",
            MaraWardTreated=>"Mara recorded a new batch and genuine paid treatment of a resident at Mercy. The record does not guarantee the patient's later health.",
            _=>"After recording Mara's original story, return to the real Mercy admissions note and inspect it to begin a second chapter."
        };
        // Called only by an authorized physical inspection; the first origin
        // report remains the original one-time reward and cannot reopen.
        void ObserveMaraWardStart(Fitting o)
        {
            if(!MaraWardEligible||maraWardStatus!=0||o?.house?.id!=Parcel.Mercy||o!=o.house.Find(Fixture.Note))return;
            maraWardStatus=MaraWardOpen;maraWardStartBatches=mercyClinicBatches;maraWardStartedAt=MealNow;
            LogEntry("Mara reopened the Mercy admissions record");
        }
        // Only a paid queue after this chapter opens may qualify; an older
        // in-progress batch that finishes afterwards is not this evidence.
        void ObserveMaraWardQueue()
        {
            if(MaraWardActive&&maraWardStatus==MaraWardOpen)maraWardQueuedAt=MealNow;
        }
        void ObserveMaraWardBatch()
        {
            if(!MaraWardActive||maraWardStatus!=MaraWardOpen||maraWardQueuedAt<maraWardStartedAt||
                maraWardQueuedAt<=0||mercyClinicBatches<=maraWardStartBatches)return;
            maraWardStatus=MaraWardBatch;maraWardBatchAt=MealNow;maraWardBatchNumber=mercyClinicBatches;
            LogEntry("Mara recorded a new paid Mercy batch");
        }
        bool MaraWardOnFoot=>health>0&&level==0&&driver==0&&boarding==0&&climb<=0&&!WalkingStairs&&!HandsBusy&&!Combat;
        bool MaraWardAtMercy=>MercyClinicSource?.claimed==true&&Range(MercyClinicSource.X,MercyClinicSource.Z)<=13;
        void ObserveMaraWardTreatment(Resident patient,Item item,float hp,float wound,float bleed)
        {
            if(!MaraWardActive||maraWardStatus!=MaraWardBatch||maraWardPatient>=0||!MaraWardOnFoot||!MaraWardAtMercy||
                !patient.joined||patient.hp<=0||patient.homeId!=Parcel.Mercy||patient.level!=0||patient.team||patient.escort||
                patient.ride.Active||patient.stair.Active||patient.courier.Active||Range(patient.x,patient.z)>2.6f||
                !Clear(X,Z,patient.x,patient.z)||item is not (Item.Bandage or Item.Antiseptic or Item.Kit)||
                !(patient.hp>hp||patient.woundSeverity<wound||patient.bleedRate<bleed))return;
            maraWardPatient=patient.id;maraWardTreatmentItem=(int)item;maraWardTreatmentAt=MealNow;
            LogEntry("Mara recorded actual paid patient treatment");
        }
        public bool MaraWardNearStation
        {
            get
            {
                var station=MercyClinicStation;
                if(!MaraWardOnFoot||!MaraWardAtMercy||station?.Ready!=true||Range(station.X,station.Z)>2.6f||LocalCampDanger(4))return false;
                // Target the near edge of the existing furniture, not a ray to
                // its solid center. Physical proximity cannot pass through walls.
                var b=station.Bounds;float dx=X-b.x,dz=Z-b.z;
                float scale=Math.Max(Math.Abs(dx)/(b.w*.5f+.12f),Math.Abs(dz)/(b.d*.5f+.12f));
                return scale>=1&&Clear(X,Z,b.x+dx/scale,b.z+dz/scale);
            }
        }
        public bool MaraWardCanFileStocked=>MaraWardActive&&maraWardStatus==MaraWardBatch&&MaraWardNearStation&&
            MercyClinicSource.stores.Count(Item.Bandage)>=2&&MercyClinicSource.stores.Count(Item.Antiseptic)>=1;
        public bool MaraWardCanFileTreated=>MaraWardActive&&maraWardStatus==MaraWardBatch&&MaraWardNearStation&&maraWardPatient>=0;
        public string FileMaraWard(bool treated)
        {
            if(maraWardStatus is MaraWardStocked or MaraWardTreated)return "Living ward report already filed";
            if(!(treated?MaraWardCanFileTreated:MaraWardCanFileStocked))return "Return to Mercy's workbench with verified evidence";
            maraWardStatus=treated?MaraWardTreated:MaraWardStocked;maraWardFiledAt=MealNow;
            if(tracking==MaraWardTracking)tracking=0;
            LogEntry(treated?"Mara filed the living ward treatment report":"Mara filed the living ward supply report");
            return MaraWardLabel;
        }
        public bool TrackMaraWard()
        {
            if(!MaraWardActive)return false;tracking=MaraWardTracking;pin=-1;ClearGuide();return true;
        }
        public bool MaraWardDestination(out float x,out float z)
        {
            x=z=0;if(!MaraWardActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            var station=MercyClinicStation;
            if(station?.Ready==true){x=station.X;z=station.Z;return true;}
            var entrance=ByKey(Parcel.Mercy)?.Find(Fixture.Door);
            if(entrance==null)return false;x=entrance.X;z=entrance.Z;return true;
        }
        public void RestoreMaraWard()
        {
            bool Stamp(float value)=>value>0&&value<=MealNow+1;
            bool queue=Stamp(maraWardQueuedAt)&&maraWardQueuedAt>=maraWardStartedAt;
            bool batch=queue&&Stamp(maraWardBatchAt)&&maraWardBatchAt>=maraWardQueuedAt&&
                maraWardBatchNumber>maraWardStartBatches&&maraWardBatchNumber<=mercyClinicBatches;
            bool patient=batch&&(uint)maraWardPatient<(uint)camp.people.Count&&
                maraWardTreatmentItem is (int)Item.Bandage or (int)Item.Antiseptic or (int)Item.Kit&&
                Stamp(maraWardTreatmentAt)&&maraWardTreatmentAt>=maraWardBatchAt;
            bool filed=batch&&Stamp(maraWardFiledAt)&&maraWardFiledAt>=maraWardBatchAt;
            if(!MaraWardEligible||maraWardStatus<0||maraWardStatus>MaraWardTreated||
                maraWardStatus!=0&&(!Stamp(maraWardStartedAt)||maraWardStartBatches<0||maraWardStartBatches>mercyClinicBatches)||
                maraWardStatus>=MaraWardBatch&&!batch||maraWardStatus>=MaraWardStocked&&!filed||
                maraWardStatus==MaraWardTreated&&(!patient||maraWardTreatmentAt>maraWardFiledAt))maraWardStatus=0;
            if(maraWardStatus==0){maraWardStartedAt=0;maraWardStartBatches=0;queue=batch=patient=filed=false;}
            if(!queue)maraWardQueuedAt=0;
            if(!batch||maraWardStatus<MaraWardBatch){maraWardBatchAt=0;maraWardBatchNumber=0;patient=filed=false;}
            if(!patient){maraWardPatient=maraWardTreatmentItem=-1;maraWardTreatmentAt=0;}
            if(!filed||maraWardStatus<MaraWardStocked)maraWardFiledAt=0;
            if(!MaraWardActive&&tracking==MaraWardTracking)tracking=0;
        }
    }
}
