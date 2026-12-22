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
            if(tracking==IrisHandoverTracking&&!IrisHandoverActive)tracking=0;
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

        // Fourth local story: observe another real courier deliver already
        // financed supplies in person. Off-screen clock arrivals never count.
        public const int IrisHandoverTracking=43;
        public int irisHandoverCourier=-1,irisHandoverOrigin=-1,irisHandoverDestination=-1,irisHandoverItem=-1,irisHandoverAmount;
        public float irisHandoverAt,irisHandoverFiledAt;
        bool IrisHandoverEligible=>IrisExitEligible&&irisExitStatus==IrisExitFiled;
        public bool IrisHandoverDiscovered=>IrisHandoverEligible&&irisHandoverAt>0;
        public bool IrisHandoverActive=>IrisHandoverDiscovered&&irisHandoverFiledAt<=0&&AuditIris.hp>0;
        public bool IrisHandoverCanFile=>IrisHandoverActive&&IrisAuditMeet&&!HandsBusy;
        public int IrisHandoverRow=>MaraFieldRow+(MaraFieldDiscovered?1:0);
        public string IrisHandoverCourierName=>irisHandoverCourier>=0&&irisHandoverCourier<camp.people.Count?camp.people[irisHandoverCourier].Name:"";
        public string IrisHandoverLabel=>irisHandoverFiledAt>0?"Road handover filed":AuditIris.hp<=0?"Road handover unfinished":"RETURN";
        public string IrisHandoverObjective=>IrisHandoverActive?"Meet Iris safely at her settlement to file the road handover":IrisHandoverLabel;
        public string IrisHandoverInstruction=>irisHandoverFiledAt>0?
            "Iris recorded the witnessed arrival of another courier's real supplies. One delivery does not guarantee the safety of every road.":
            "The mall's doors are only part of the route. Another survivor has carried real supplies between settlements, and you saw the delivery in person. Meet Iris safely at her settlement to record this community handover.";
        void ObserveIrisHandover(Resident courier,Settlement receiver,Item item,int amount)
        {
            if(!IrisHandoverEligible||IrisHandoverDiscovered||AuditIris.hp<=0||courier==null||courier==AuditIris||receiver==null||!receiver.claimed||
                !IrisAuditOnFoot||HandsBusy||level!=0||courier.level!=0||Range(courier.x,courier.z)>6||!Clear(X,Z,courier.x,courier.z)||amount<1||amount>2)return;
            irisHandoverCourier=courier.id;irisHandoverOrigin=courier.courier.origin;irisHandoverDestination=receiver.id;irisHandoverItem=(int)item;irisHandoverAmount=amount;
            irisHandoverAt=MealNow;LogEntry("Iris witnessed another real courier handover");
        }
        public bool TrackIrisHandover()
        {
            if(!IrisHandoverActive)return false;tracking=IrisHandoverTracking;pin=-1;ClearGuide();return true;
        }
        public bool IrisHandoverDestination(out float x,out float z)
        {
            x=z=0;if(!IrisHandoverActive)return false;
            if(level!=0){var stair=ByKey(level)?.Find(Fixture.Stairs);if(stair==null)return false;x=stair.X;z=stair.Z;return true;}
            var p=AuditIris;var home=Base(p.homeId);if(home==null)return false;
            x=p.level==0&&Range(p.x,p.z)<18?p.x:home.GateX;z=p.level==0&&Range(p.x,p.z)<18?p.z:home.GateZ;return true;
        }
        public string FileIrisHandover()
        {
            if(irisHandoverFiledAt>0)return "Road handover already filed";
            if(!IrisHandoverCanFile)return "Meet Iris safely at her settlement";
            irisHandoverFiledAt=MealNow;if(tracking==IrisHandoverTracking)tracking=0;LogEntry(IrisHandoverLabel);return IrisHandoverLabel;
        }
        public void RestoreIrisHandover()
        {
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool Site(int id)=>id==0||id>0&&ByKey(id)!=null;
            if(!IrisHandoverEligible||!Stamp(irisHandoverAt)||irisHandoverAt<irisExitFiledAt||irisHandoverCourier<0||
                irisHandoverCourier>=camp.people.Count||irisHandoverCourier==AuditIris.id||!Site(irisHandoverOrigin)||!Site(irisHandoverDestination)||
                irisHandoverOrigin==irisHandoverDestination||Array.IndexOf(CourierItems,(Item)irisHandoverItem)<0||irisHandoverAmount<1||irisHandoverAmount>2)
            {irisHandoverAt=0;irisHandoverCourier=irisHandoverOrigin=irisHandoverDestination=irisHandoverItem=-1;irisHandoverAmount=0;}
            if(irisHandoverAt<=0||!Stamp(irisHandoverFiledAt)||irisHandoverFiledAt<irisHandoverAt)irisHandoverFiledAt=0;
            if(!IrisHandoverActive&&tracking==IrisHandoverTracking)tracking=0;
        }
    }
    public static class IrisHandoverChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Iris handover: "+why);}
        static void At(Expedition g,float x,float z){g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.Progress();}
        public static void Observe(Expedition g)
        {
            Need(g.irisExitStatus==Expedition.IrisExitFiled&&!g.IrisHandoverDiscovered,"fourth chapter hidden after actual mall passage");
            g.scares=false;g.health=100;g.hunger=g.thirst=g.fatigue=0;g.Energy=1;g.hungerPerHour=g.thirstPerHour=0;
            var iris=g.AuditIris;var dest=g.Base(iris.homeId);Need(dest!=null&&dest.claimed&&g.camp.claimed&&dest.id!=0,"actual two previous-story settlements");
            g.camp.nextRaid=dest.nextRaid=999;
            g.selectedCamp=dest.id;At(g,dest.GateX,dest.GateZ);
            Need(g.Command(iris,Order.Return)=="Iris • Return","real explicit return after public exit");
            for(int n=0;n<220&&iris.team;n++)g.Step(0,0,false,false,false,.05f);
            Need(!iris.team&&iris.Gap(dest.X,dest.Z)<18,"Iris physically returns to original settlement");
            var courier=g.camp.people[0];Need(courier!=iris,"distinct real resident");
            courier.joined=courier.seen=true;courier.homeId=0;courier.level=0;
            void Gate()
            {
                g.selectedCamp=0;At(g,g.camp.GateX+.65f,g.camp.GateZ);
                courier.x=g.camp.GateX;courier.z=g.camp.GateZ;courier.hp=100;courier.hunger=courier.thirst=courier.fatigue=5;courier.team=courier.escort=false;
            }
            Gate();g.locker.Add(Item.Water,2);int receiver=dest.stores.Count(Item.Water),origin=g.locker.Count(Item.Water);
            Need(g.DispatchCourier(courier,dest.id,Item.Water,1)=="Courier dispatched"&&g.locker.Count(Item.Water)==origin-1,"actual first paid dispatch");
            At(g,100,100);for(int n=0;n<120&&courier.courier.Active;n++)g.Advance(5);
            Need(!courier.courier.Active&&dest.stores.Count(Item.Water)==receiver+1&&!g.IrisHandoverDiscovered,"ordinary remote fulfilled delivery is not a witnessed story");
            Gate();Need(g.DispatchCourier(courier,dest.id,Item.Water,1)=="Courier dispatched","actual second paid dispatch");
            At(g,dest.GateX+.8f,dest.GateZ);
            for(int n=0;n<2000&&courier.courier.Active&&!g.IrisHandoverActive;n++)g.Step(0,0,false,false,false,.05f);
            Need(g.IrisHandoverActive&&g.irisHandoverCourier==courier.id&&g.irisHandoverAmount==1&&dest.stores.Count(Item.Water)==receiver+2&&g.locker.Count(Item.Water)==origin-2,"actual local physical handover and exact finite stock");
            Need(g.TrackIrisHandover()&&ObjectiveInbox.Build(g).Exists(row=>row.Kind==ObjectiveInboxKind.IrisHandover&&row.Tracked&&row.Selection==g.IrisHandoverRow),"real tracked fourth story");
            At(g,100,100);Need(g.FileIrisHandover()=="Meet Iris safely at her settlement","no remote filing");AtIris(g);
        }
        public static void AtIris(Expedition g)
        {
            var p=g.AuditIris;var b=g.Base(p.homeId);g.selectedCamp=b.id;
            for(int i=0;i<16;i++)
            {
                double a=i*Math.PI/8;At(g,p.x+.8f*(float)Math.Cos(a),p.z+.8f*(float)Math.Sin(a));
                if(g.IrisHandoverCanFile)return;
            }
            throw new Exception("Iris handover: actual safe local report approach");
        }
    }
}
