using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int IrisDispatchTracking=25,IrisDispatchOpen=1,IrisDispatchDelivered=2,IrisDispatchRelief=3,IrisDispatchMaterials=4,IrisDispatchLost=5;
        public int irisDispatchStatus,irisDeliveryOrigin=-1,irisDeliveryDestination=-1,irisDeliveryItem=-1,irisDeliveryAmount;
        public float irisDispatchStartedAt,irisDeliveryAt,irisDispatchFiledAt;
        bool IrisDispatchEligible=>irisAuditStatus is IrisAuditReserved or IrisAuditRecovered&&AuditIris.aided&&AuditIris.joined;
        public bool IrisDispatchDiscovered=>IrisDispatchEligible&&irisDispatchStatus>0;
        public bool IrisDispatchActive=>IrisDispatchDiscovered&&AuditIris.hp>0&&irisDispatchStatus is IrisDispatchOpen or IrisDispatchDelivered;
        public bool IrisDispatchHasReceipt=>irisDeliveryAmount>0&&irisDeliveryItem>=0&&irisDeliveryItem<Pack.Labels.Length&&Base(irisDeliveryDestination)!=null;
        public bool IrisDispatchReady=>IrisDispatchActive&&irisDispatchStatus==IrisDispatchDelivered&&IrisAuditMeet&&!HandsBusy;
        static bool IrisReliefCargo(Item item)=>item is Item.Food or Item.Water or Item.Bandage;
        static bool IrisMaterialCargo(Item item)=>item is Item.Wood or Item.Parts;
        public bool IrisDispatchCanFile(bool relief)=>IrisDispatchReady&&IrisDispatchHasReceipt&&
            (relief?IrisReliefCargo((Item)irisDeliveryItem):IrisMaterialCargo((Item)irisDeliveryItem));
        public string IrisDispatchLabel=>irisDispatchStatus switch {
            IrisDispatchOpen=>"Active",IrisDispatchDelivered=>IrisDispatchReady?"RETURN":"Delivery recorded • awaiting Iris",
            IrisDispatchRelief=>"Relief delivery filed",IrisDispatchMaterials=>"Rebuilding delivery filed",IrisDispatchLost=>"Delivery ledger lost",_=>"Unheard"};
        public string IrisDispatchObjective=>irisDispatchStatus switch {
            IrisDispatchOpen=>AuditIris.courier.Active?(AuditIris.courier.returning?"Await Iris and retry the delivery":"Wait for Iris's actual delivered cargo"):"Dispatch Iris with relief or rebuilding supplies",
            IrisDispatchDelivered=>"Meet Iris safely to file her delivery ledger",_=>IrisDispatchLabel};
        public string IrisDispatchInstruction=>irisDispatchStatus switch {
            IrisDispatchOpen=>"From Iris's settlement, use Supply courier routes to send her to another claimed camp with 1–2 real locker supplies. Food, water or bandages are relief; planks or scrap rebuild. A recalled or blocked delivery does not count.",
            IrisDispatchDelivered=>"The receiving locker accepted Iris's actual cargo. Let her return safely, then meet her at her settlement and file the matching delivered supplies. No new supplies will be created by the report.",
            IrisDispatchRelief=>"Iris recorded a real relief delivery to another settlement. The supplies were moved from its origin locker and may since have been used.",
            IrisDispatchMaterials=>"Iris recorded a real delivery of rebuilding materials to another settlement. The supplies were moved from its origin locker and may since have been used.",
            IrisDispatchLost=>"Iris was lost before she could complete this delivery report. Any recorded actual delivery remains historical.",
            _=>"After filing Iris's original mall audit, meet her again safely at her settlement to discuss a real supply delivery."};
        void CheckIrisDispatch(bool reveal=true,bool notify=true)
        {
            if(irisDispatchStatus is IrisDispatchOpen or IrisDispatchDelivered&&AuditIris.hp<=0)
            {
                irisDispatchStatus=IrisDispatchLost;if(tracking==IrisDispatchTracking)tracking=0;
                if(notify)LogEntry("Iris's delivery ledger lost");return;
            }
            if(!reveal||irisDispatchStatus!=0||!IrisDispatchEligible||!IrisAuditMeet||HandsBusy)return;
            irisDispatchStatus=IrisDispatchOpen;irisDispatchStartedAt=MealNow;
            if(notify){LogEntry("Iris asks for a real settlement delivery");if(noticeTime<=.1f)Tell("Iris asks for a real settlement delivery");}
        }
        // Called strictly after an actual successful destination locker Add in
        // CourierArrive, exclusively outbound while still carrying this cargo.
        void ObserveIrisDelivery(Resident p,Settlement target,Item item,int amount)
        {
            if(!IrisDispatchActive||irisDispatchStatus!=IrisDispatchOpen||p!=AuditIris||target==null||
                p.courier.returning||p.courier.destination!=target.id||p.courier.origin==target.id||
                Base(p.courier.origin)?.claimed!=true||!target.claimed||amount<1||amount>2||
                !(IrisReliefCargo(item)||IrisMaterialCargo(item)))return;
            irisDeliveryOrigin=p.courier.origin;irisDeliveryDestination=target.id;irisDeliveryItem=(int)item;
            irisDeliveryAmount=amount;irisDeliveryAt=MealNow;irisDispatchStatus=IrisDispatchDelivered;
            LogEntry("Iris recorded the actual delivered supplies");
        }
        public bool TrackIrisDispatch()
        {
            if(!IrisDispatchActive)return false;tracking=IrisDispatchTracking;pin=-1;ClearGuide();return true;
        }
        public bool IrisDispatchDestination(out float x,out float z)
        {
            x=z=0;if(!IrisDispatchActive)return false;
            if(level!=0)
            {
                var stair=ByKey(level)?.Find(Fixture.Stairs);
                if(stair!=null){x=stair.X;z=stair.Z;return true;}
            }
            var p=AuditIris;var home=Base(p.homeId);var r=p.courier;
            if(p.level==0&&(Range(p.x,p.z)<=18||r.Active&&transmitted)){x=p.x;z=p.z;return true;}
            var known=r.Active?Base(r.returning?r.origin:r.destination):home;
            if(known==null)return false;x=known.GateX;z=known.GateZ;return true;
        }
        public string FileIrisDispatch(bool relief)
        {
            CheckIrisDispatch(false);
            if(irisDispatchStatus is IrisDispatchRelief or IrisDispatchMaterials)return "Iris delivery report already filed";
            if(!IrisDispatchCanFile(relief))return "Meet Iris safely after the matching real delivery";
            irisDispatchStatus=relief?IrisDispatchRelief:IrisDispatchMaterials;irisDispatchFiledAt=MealNow;
            if(tracking==IrisDispatchTracking)tracking=0;
            LogEntry(relief?"Iris filed her actual relief delivery":"Iris filed her actual rebuilding delivery");return IrisDispatchLabel;
        }
        void ClearIrisReceipt()
        {irisDeliveryOrigin=irisDeliveryDestination=irisDeliveryItem=-1;irisDeliveryAmount=0;irisDeliveryAt=0;}
        public void RestoreIrisDispatch()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool receipt=Stamp(irisDeliveryAt)&&irisDeliveryAt>=irisDispatchStartedAt&&IrisDispatchHasReceipt&&
                Base(irisDeliveryOrigin)?.claimed==true&&Base(irisDeliveryDestination)?.claimed==true&&
                irisDeliveryOrigin!=irisDeliveryDestination&&irisDeliveryAmount is 1 or 2&&
                (IrisReliefCargo((Item)irisDeliveryItem)||IrisMaterialCargo((Item)irisDeliveryItem));
            bool filed=receipt&&Stamp(irisDispatchFiledAt)&&irisDispatchFiledAt>=irisDeliveryAt;
            if(!IrisDispatchEligible||irisDispatchStatus<0||irisDispatchStatus>IrisDispatchLost||
                irisDispatchStatus!=0&&!Stamp(irisDispatchStartedAt)||
                irisDispatchStatus is IrisDispatchDelivered or IrisDispatchRelief or IrisDispatchMaterials&&!receipt||
                irisDispatchStatus==IrisDispatchRelief&&(!filed||!IrisReliefCargo((Item)irisDeliveryItem))||
                irisDispatchStatus==IrisDispatchMaterials&&(!filed||!IrisMaterialCargo((Item)irisDeliveryItem)))irisDispatchStatus=0;
            if(irisDispatchStatus==0){irisDispatchStartedAt=0;receipt=filed=false;}
            if(!receipt||irisDispatchStatus==IrisDispatchOpen)ClearIrisReceipt();
            if(!filed||irisDispatchStatus is not (IrisDispatchRelief or IrisDispatchMaterials))irisDispatchFiledAt=0;
            CheckIrisDispatch(false,false);
            if(!IrisDispatchActive&&tracking==IrisDispatchTracking)tracking=0;
        }
    }
}
