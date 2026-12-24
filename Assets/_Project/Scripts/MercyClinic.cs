using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Hospital recovery connects the existing pharmacy objective, settlement
        // workers, finite supplies and medical simulation. Fictional crafting recipe.
        public int mercyClinicBay=-1,mercyClinicBatches;
        public bool mercyClinicInstalled,mercyClinicPending;
        public float mercyClinicWork;
        public const float MercyClinicDuration=60;
        public Settlement MercyClinicSource=>Base(Parcel.Mercy);
        public Installation MercyClinicStation=>mercyClinicInstalled?MercyClinicSource?.At(mercyClinicBay):null;
        string MercySecurity()
        {
            var source=MercyClinicSource;var ward=ByKey(Parcel.WardFloor);
            if(!staffPass||!pharmacyOpened)return "Recover the staff pass and unlock the ICU pharmacy";
            if(source==null||!source.claimed)return "Claim Mercy Hospital ground floor";
            if(ward==null||!ward.Power)return "Restore the ICU breaker upstairs";
            if(AlarmLive(AlarmAt(Parcel.WardFloor)))return "Isolate the pharmacy security alarm";
            var entrance=source.house.Find(Fixture.Door);
            if(entrance==null||!entrance.Solid)return "Secure the hospital entrance";
            if(ward.Find(Fixture.InnerDoor)?.Solid!=true)return "Close the upper ward door";
            foreach(var e in enemies)
                if(e.hp>0&&!e.zooHealthy&&(e.level==Parcel.WardFloor||e.level==0&&Distance(e.x,e.z,source.X,source.Z)<12))
                    return "Clear infected from Mercy and the ward";
            if(fires.Exists(f=>f.Active&&(f.building==Parcel.Mercy||f.building==Parcel.WardFloor)))return "Extinguish the hospital fire";
            return "";
        }
        Resident MercyMedic()
        {
            var source=MercyClinicSource;var station=MercyClinicStation;
            if(source==null||station==null)return null;
            Resident waiting=null;
            foreach(var p in camp.people)
            {
                if(!p.joined||p.team||p.escort||p.ride.Active||p.hp<35||p.level!=0||p.homeId!=source.id||p.job!=Duty.Medic||
                    p.salvageLoad>0||CareReason(p)!=null||(p.bay>=0&&p.bay!=station.bay))continue;
                if(p.Gap(station.X,station.Z)<2.1f)return p;
                waiting??=p;
            }
            return waiting;
        }
        bool MercyPatients(Settlement source)
        {
            if(source==null||source.stores.Count(Item.Bandage)==0)return false;
            foreach(var p in camp.people)
            {
                if(!p.joined||p.team||p.escort||p.ride.Active||p.hp<=0||p.level!=0||p.homeId!=source.id||p.Gap(source.X,source.Z)>18||!p.NeedsTriage)continue;
                if(source.water>0||p.bleedRate==0&&p.woundSeverity==0)return true;
            }
            return false;
        }
        public string MercyClinicBlocker
        {
            get
            {
                string security=MercySecurity();if(security.Length>0)return security;
                if(!mercyClinicInstalled)return "Install the medical workbench at an aid station";
                var source=MercyClinicSource;var station=MercyClinicStation;
                if(station==null||station.kind!=Facility.Infirmary||!station.Ready)return "Repair or rebuild the medical workbench's aid station";
                if(source.Levels(Facility.Generator)==0||source.diesel<=0)return "Build and fuel a hospital generator";
                if(MercyPatients(source))return "Medic is treating wounded residents first";
                var medic=MercyMedic();
                if(medic==null)return "Assign a healthy medic to the aid station";
                if(medic.Gap(station.X,station.Z)>2.1f)return "Wait for medic to reach the workbench";
                return "";
            }
        }
        public string InstallMercyClinic(Installation station)
        {
            if(Current.id!=Parcel.Mercy||!AtCamp||Combat||level!=0)return "Return to a safe claimed Mercy Hospital";
            if(mercyClinicInstalled)return "Mercy medical workbench already installed";
            if(station==null||station.kind!=Facility.Infirmary||!station.Ready||!Current.sites.Contains(station))return "Build a working aid station first";
            string security=MercySecurity();if(security.Length>0)return security;
            if(Stock(Item.Parts)<2||Stock(Item.Wood)<1)return "Need 2 scrap and 1 plank";
            Pay(Item.Parts,2);Pay(Item.Wood,1);mercyClinicInstalled=true;mercyClinicBay=station.bay;
            LogEntry("Mercy Hospital medical workbench restored. Assign a medic and fuel a generator.");
            return "Medical workbench installed";
        }
        public string QueueMercyClinic(Installation station)
        {
            if(Current.id!=Parcel.Mercy||!AtCamp||level!=0||Combat)return "Return to a safe claimed Mercy Hospital";
            if(station!=MercyClinicStation||!mercyClinicInstalled)return "Select the restored medical workbench";
            if(mercyClinicPending)return "A batch is already in progress";
            string blocker=MercyClinicBlocker;if(blocker.Length>0)return blocker;
            if(Stock(Item.Cloth)<2||Stock(Item.Herbs)<1||Current.water<1)return "Need 2 cloth, 1 herb and 1 L clean water";
            Pay(Item.Cloth,2);Pay(Item.Herbs,1);Current.water--;
            mercyClinicPending=true;mercyClinicWork=0;ObserveMaraWardQueue();
            return "Medical supply batch queued • 60 powered minutes";
        }
        bool MaintainMercyClinic(Resident p,float dt,bool remote)
        {
            var station=MercyClinicStation;var source=MercyClinicSource;
            if(!mercyClinicInstalled||source==null||Current!=source||station==null||!station.Ready||p!=MercyMedic())return false;
            if(MercyPatients(source))
            {if(p.activity=="Preparing medical supplies")p.task=0;return false;}
            if(p.Gap(station.X,station.Z)>1.6f)
            {
                p.activity="Walking to Mercy workbench";p.task=0;
                if(!remote)Walk(p,station.X,station.Z,dt,1.4f);
            }
            else
            {
                bool working=mercyClinicPending&&MercyClinicBlocker.Length==0;
                p.activity=working?"Preparing medical supplies":mercyClinicPending?"Clinic waiting for power or security":"Mercy medical workbench";
                p.task=working?1+mercyClinicWork*.1f:0;p.faceX=station.X-p.x;p.faceZ=station.Z-p.z;
            }
            return true;
        }
        // Completed work remains paid even when the settlement cannot receive
        // the output. Report the exact delivery blocker, not a new crafting fee.
        public bool MercyClinicAwaitingDelivery=>mercyClinicPending&&mercyClinicWork>=MercyClinicDuration;
        public string MercyClinicDeliveryBlocker
        {
            get
            {
                if(!MercyClinicAwaitingDelivery)return "";
                string security=MercySecurity();if(security.Length>0)return security;
                if(MercyClinicStation?.Ready!=true)return "Repair or rebuild the medical workbench's aid station";
                return MercyClinicStagedOutput(MercyClinicSource)==null?"Make room for 2 bandages and 1 salve":"";
            }
        }
        Pack MercyClinicStagedOutput(Settlement source)
        {
            if(source==null)return null;
            // Stage in a snapshot so full storage never partially emits a batch.
            var staged=source.stores.Copy();
            return staged.Add(Item.Bandage,2)&&staged.Add(Item.Antiseptic)?staged:null;
        }
        bool MercyClinicOutput(Settlement source)
        {
            var staged=MercyClinicStagedOutput(source);
            if(staged==null)return false;
            source.stores.Apply(staged);return true;
        }
        void MercyClinicClock(float elapsed)
        {
            if(!mercyClinicPending||elapsed<=0)return;
            var source=MercyClinicSource;
            if(source==null)return;
            if(mercyClinicWork<MercyClinicDuration)
            {
                if(MercyClinicBlocker.Length>0)return;
                mercyClinicWork=Math.Min(MercyClinicDuration,mercyClinicWork+Math.Min(elapsed,Math.Max(0,source.diesel-source.carry)));
            }
            if(mercyClinicWork<MercyClinicDuration-.0001f)return;
            mercyClinicWork=MercyClinicDuration;
            if(MercySecurity().Length>0||MercyClinicStation?.Ready!=true||!MercyClinicOutput(source))return;
            mercyClinicPending=false;mercyClinicWork=0;mercyClinicBatches++;ObserveMaraWardBatch();
            if(MercyMedic() is Resident medic)PracticeDuty(medic,Duty.Medic);
            Milestone("Mercy medical supplies ready • 2 bandages and 1 salve");
        }
        void RestoreMercyClinic()
        {
            if(!mercyClinicInstalled||MercyClinicSource==null||mercyClinicBay<0||mercyClinicBay>=18)
            {mercyClinicInstalled=mercyClinicPending=false;mercyClinicBay=-1;mercyClinicWork=0;}
            if(!mercyClinicPending||float.IsNaN(mercyClinicWork)||mercyClinicWork<0)mercyClinicWork=0;
            mercyClinicWork=Math.Min(MercyClinicDuration,mercyClinicWork);mercyClinicBatches=Math.Max(0,mercyClinicBatches);
        }
    }
}
