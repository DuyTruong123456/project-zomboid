using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int IrisExitTracking=33,IrisExitOpen=1,IrisExitFiled=2,IrisExitLost=3;
        public int irisExitStatus;
        public float irisExitOpenedAt,irisExitShopAt,irisExitShutterAt,irisExitStreetAt,irisExitFiledAt;
        bool IrisExitEligible=>IrisDispatchEligible&&irisDispatchStatus is IrisDispatchRelief or IrisDispatchMaterials;
        public bool IrisExitDiscovered=>IrisExitEligible&&irisExitStatus>0;
        public bool IrisExitActive=>IrisExitDiscovered&&irisExitStatus==IrisExitOpen&&AuditIris.hp>0;
        public int IrisExitRow=>CalderMillRow+(CalderMillDiscovered?1:0);
        Fitting IrisFront=>AuditMall?.Find(Fixture.Door);
        public int IrisExitStep=>irisExitStreetAt>0?3:irisExitShutterAt>0?2:irisExitShopAt>0?1:0;
        bool IrisExitTeam=>AuditIris.joined&&AuditIris.hp>=40&&AuditIris.team&&AuditIris.order==Order.Follow&&!AuditIris.escort&&
            AuditIris.level==0&&!AuditIris.stair.Active&&!AuditIris.ride.Active&&!AuditIris.courier.Active&&!AuditIris.courier.HasCargo;
        bool IrisExitSafe=>IrisAuditOnFoot&&level==0&&!HandsBusy&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&e.level==0&&(AuditMall.Contains(e.x,e.z)||Range(e.x,e.z)<3.2f||
                Distance(e.x,e.z,AuditIris.x,AuditIris.z)<3.2f))&&!fires.Exists(f=>f.Active&&f.building==Parcel.Mall);
        bool IrisPassable(Fitting o)=>o!=null&&!o.state.locked&&!o.state.boarded&&(o.state.open||o.state.broken);
        bool IrisOutfitters(float x,float z)=>AuditMall.Contains(x,z)&&AuditMall.Room(x,z)==2;
        bool IrisApron(float x,float z)=>!AuditMall.Contains(x,z)&&Distance(x,z,IrisFront.X,IrisFront.Z-2.2f)<=4.3f&&z<IrisFront.Z-.2f;
        public bool IrisExitCanFile=>IrisExitActive&&IrisExitStep==3&&IrisExitTeam&&IrisExitSafe&&IrisApron(X,Z)&&
            IrisApron(AuditIris.x,AuditIris.z)&&Range(AuditIris.x,AuditIris.z)<=2.65f&&Clear(X,Z,AuditIris.x,AuditIris.z);
        public string IrisExitLabel=>irisExitStatus switch{
            IrisExitFiled=>"Iris’s exit route filed",IrisExitLost=>"Iris’s exit route unfinished",_=>IrisExitStep==3?"RETURN":"Active"};
        public string IrisExitObjective=>!IrisExitActive?IrisExitLabel:!IrisExitTeam?"Ask Iris to follow":
            IrisExitStep switch {0=>"Meet Iris inside Outfitters",1=>"Lead Iris through the Outfitters shutter",
                2=>"Lead Iris through the public doors",_=>"File with Iris on the mall’s front apron"};
        public string IrisExitInstruction=>irisExitStatus switch{
            IrisExitFiled=>"Iris returned to her old shop and walked out to the street through the original shutter and public doors. This records one actual passage, not a promise that the mall will stay safe.",
            IrisExitLost=>"Iris died before the mall exit route was filed. No record of a safe passage was added.",
            IrisExitOpen when IrisExitStep==3=>"Iris reached the street on her own feet. Meet beside her on the front apron while she is following and the area is clear, then file the route.",
            IrisExitOpen=>"After her delivery, Iris wants to return to Outfitters on her own terms. Use Follow. Clear the ground floor and open the storefront shutter and public doors. Go into the shop together, then let her walk out through both openings. Leaving her behind, taking another order, or danger resets an unfinished walk.",
            _=>"After Iris's genuine delivery report, meet her safely again at her settlement."};
        void CheckIrisExit()
        {
            if(irisExitStatus==IrisExitOpen&&AuditIris.hp<=0)
            {irisExitStatus=IrisExitLost;if(tracking==IrisExitTracking)tracking=0;LogEntry(IrisExitLabel);return;}
            if(irisExitStatus!=0||!IrisExitEligible||!IrisAuditMeet||HandsBusy)return;
            irisExitStatus=IrisExitOpen;irisExitOpenedAt=MealNow;LogEntry("Iris asked to revisit the mall exit");
        }
        void ResetIrisExitWalk()
        {
            if(IrisExitStep is 1 or 2)
            {irisExitShopAt=irisExitShutterAt=0;LogEntry("Iris’s walk was interrupted");}
        }
        void ObserveIrisExit(float oldX,float oldZ)
        {
            if(!IrisExitActive||IrisExitStep==3)return;
            var p=AuditIris;
            if(!IrisExitTeam||!IrisAuditOnFoot||level!=0||Range(p.x,p.z)>9||Range(AuditMall.x,AuditMall.z)>22)
            {ResetIrisExitWalk();return;}
            if(!IrisExitSafe){ResetIrisExitWalk();return;}
            if(IrisExitStep==0)
            {
                if(!IrisOutfitters(X,Z)||!IrisOutfitters(p.x,p.z)||Range(p.x,p.z)>2.9f||!Clear(X,Z,p.x,p.z))return;
                irisExitShopAt=MealNow;LogEntry("Iris reached her old Outfitters shop");return;
            }
            Fitting door=IrisExitStep==1?AuditShutter:IrisFront;
            if(!IrisPassable(door)||oldZ<door.Z||p.z>=door.Z)return;
            float dz=oldZ-p.z,d=Distance(oldX,oldZ,p.x,p.z);
            if(dz<.0001f||d>.55f)return;
            float cross=oldX+(p.x-oldX)*(oldZ-door.Z)/dz;
            if(Math.Abs(cross-door.X)>.9f)return;
            if(IrisExitStep==1)
            {irisExitShutterAt=MealNow;LogEntry("Iris walked through the original Outfitters shutter");}
            else
            {irisExitStreetAt=MealNow;LogEntry("Iris walked through the original public doors");}
        }
        public string FileIrisExit()
        {
            if(irisExitStatus==IrisExitFiled)return "Iris’s exit route already filed";
            if(!IrisExitCanFile)return "Meet Iris safely outside the public doors";
            irisExitStatus=IrisExitFiled;irisExitFiledAt=MealNow;if(tracking==IrisExitTracking)tracking=0;
            LogEntry(IrisExitLabel);return IrisExitLabel;
        }
        public bool TrackIrisExit()
        {
            if(!IrisExitActive)return false;tracking=IrisExitTracking;pin=-1;ClearGuide();return true;
        }
        public bool IrisExitDestination(out float x,out float z)
        {
            x=z=0;if(!IrisExitActive)return false;
            if(level!=0){var stair=ByKey(level)?.Find(Fixture.Stairs);if(stair==null)return false;x=stair.X;z=stair.Z;return true;}
            if(!IrisExitTeam)
            {
                var home=Base(AuditIris.homeId);if(home==null)return false;
                x=AuditIris.level==0&&Range(AuditIris.x,AuditIris.z)<18?AuditIris.x:home.GateX;
                z=AuditIris.level==0&&Range(AuditIris.x,AuditIris.z)<18?AuditIris.z:home.GateZ;return true;
            }
            if(IrisExitStep>=2){x=IrisFront.X;z=IrisFront.Z-2.8f;return true;}
            x=AuditShutter.X;z=AuditShutter.Z+(IrisExitStep==0?2.1f:-2.5f);return true;
        }
        public void RestoreIrisExit()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!IrisExitEligible||irisExitStatus<0||irisExitStatus>IrisExitLost||
                irisExitStatus>0&&(!At(irisExitOpenedAt)||irisExitOpenedAt<irisDispatchFiledAt))irisExitStatus=0;
            if(irisExitStatus==0)irisExitOpenedAt=0;
            if(irisExitStatus==0||!At(irisExitShopAt)||irisExitShopAt<irisExitOpenedAt||
                !At(irisExitShutterAt)||irisExitShutterAt<irisExitShopAt||!At(irisExitStreetAt)||irisExitStreetAt<irisExitShutterAt)
                irisExitShopAt=irisExitShutterAt=irisExitStreetAt=0;
            if(irisExitStatus==IrisExitFiled&&(irisExitStreetAt<=0||!At(irisExitFiledAt)||irisExitFiledAt<irisExitStreetAt))irisExitStatus=IrisExitOpen;
            if(irisExitStatus!=IrisExitFiled)irisExitFiledAt=0;
            if(irisExitStatus==IrisExitOpen&&AuditIris.hp<=0)irisExitStatus=IrisExitLost;
            if(!IrisExitActive&&tracking==IrisExitTracking)tracking=0;
        }
    }
}
