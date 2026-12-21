using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int InezRouteTracking=28,InezRouteOpen=1,InezRouteFiled=2;
        public int inezRouteStatus;
        public float inezRouteStartedAt,inezRouteDeskAt,inezRouteBatteryAt,inezRouteWalkAt,inezRouteMeters,inezRouteFiledAt;
        [NonSerialized] bool inezWalking,inezCrossed;
        [NonSerialized] float inezLastX,inezLastZ,inezWalkingMeters;
        bool InezEligible=>Origin==SurvivorOrigin.Projectionist&&PersonalStoryCompleted;
        public bool InezRouteDiscovered=>InezEligible&&inezRouteStatus>0;
        public bool InezRouteActive=>InezRouteDiscovered&&inezRouteStatus==InezRouteOpen;
        Fitting InezRegister=>ByKey(Parcel.Cinema)?.items.Find(o=>o.label==Parcel.CinemaLedger);
        Fitting InezDesk=>ByKey(Parcel.ProjectionBooth)?.items.Find(o=>o.label=="Projection desk");
        Fitting InezStage=>ByKey(Parcel.Cinema)?.items.Find(o=>o.label=="Stage supplies");
        Fitting InezGate=>ByKey(Parcel.Cinema)?.items.Find(o=>o.label==Parcel.ScreenGate);
        bool InezNear(Fitting o)=>o!=null&&health>0&&level==o.house.Level&&driver==0&&boarding==0&&!WalkingStairs&&!HandsBusy&&!Combat&&!LocalCampDanger(3)&&
            o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&o.house.Room(X,Z)==o.house.Room(o.X,o.Z)&&o.house.Sight(X,Z,o.X,o.Z);
        bool InezPeaceful=>health>0&&!Combat&&!enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&
            (e.level==Parcel.ProjectionBooth||e.level==0&&ByKey(Parcel.Cinema).Contains(e.x,e.z)))&&
            !fires.Exists(f=>f.Active&&(f.building==Parcel.Cinema||f.building==Parcel.ProjectionBooth));
        bool InezGroundDark=>!ByKey(Parcel.Cinema).Power;
        bool InezEquipped=>gear[8]==(int)Item.Torch+1;
        bool InezGateOpen=>InezGate!=null&&!InezGate.state.locked&&!InezGate.state.boarded&&(InezGate.state.open||InezGate.state.broken);
        bool InezWalkingValid=>InezRouteActive&&InezPeaceful&&driver==0&&boarding==0&&level==0&&!WalkingStairs&&!HandsBusy&&
            InezGroundDark&&InezEquipped&&flashlight&&battery>0&&InezGateOpen&&ByKey(Parcel.Cinema).Contains(X,Z);
        public bool InezRouteWalking=>inezWalking;
        public bool InezRouteEvidence=>inezRouteWalkAt>0;
        public bool InezRouteReady=>InezRouteActive&&InezRouteEvidence;
        public bool InezCanFile=>InezRouteReady&&InezPeaceful&&InezNear(InezRegister);
        public string InezRouteLabel=>inezRouteStatus switch{InezRouteOpen=>InezRouteReady?"RETURN":"Active",InezRouteFiled=>"Dark route report filed",_=>"Unheard"};
        public string InezRouteObjective=>!InezRouteActive?InezRouteLabel:
            inezRouteDeskAt<=0?"Inspect the projection desk upstairs":
            inezRouteBatteryAt<=0?"Use one real battery inside Regent":
            InezRouteEvidence?"File the dark route report at the register":
            !InezGroundDark?"Switch off the ground-floor breaker":
            !InezGateOpen?"Open the auditorium shutter":
            !InezEquipped?"Equip a torch from the pack":
            battery<=0?"Use a spare battery to recharge the flashlight":
            !flashlight?"Switch on the charged flashlight":
            !InezPeaceful?"Clear the cinema and booth of danger":
            inezWalking?"Walk the lit route to the showtime register":"Inspect the stage supplies to begin the walk";
        public string InezRouteInstruction=>inezRouteStatus switch{
            InezRouteOpen when inezRouteDeskAt<=0=>"Inez reopened the showtime register. Inspect the real upstairs projection desk to remember the crew's emergency arrangements.",
            InezRouteOpen when inezRouteBatteryAt<=0=>"Use one real battery from the pack while inside Regent. Bring a spare or recover finite batteries from the projection desk. Equip a torch.",
            InezRouteOpen when InezRouteEvidence=>"The portable light carried you through the dark auditorium shutter to concessions. Return safely to the showtime register to preserve this record. You may restore the breakers now.",
            InezRouteOpen when inezWalking=>"Walk continuously inside the dark ground floor, flashlight on, from the stage along the auditorium aisle through the open shutter to the showtime register. If interrupted, return to the stage and restart without paying for another battery if charge remains.",
            InezRouteOpen=>"Clear both floors of danger. Switch off the ground-floor breaker, open the auditorium shutter, equip a torch and turn on the charged flashlight. Inspect the original stage supplies to start the walking test.",
            InezRouteFiled=>"Inez recorded a real route from the stage through the open auditorium shutter to the register using portable light. The route was safe at the time; future dangers and power changes remain possible.",
            _=>"After filing Inez's original report, inspect the showtime register again to begin a second chapter."};
        void ObserveInezRouteInspect(Fitting o)
        {
            if(InezEligible&&inezRouteStatus==0&&o==InezRegister&&InezNear(o))
            {inezRouteStatus=InezRouteOpen;inezRouteStartedAt=MealNow;LogEntry("Inez reopened the original showtime register");}
            if(!InezRouteActive)return;
            if(inezRouteDeskAt<=0&&o==InezDesk&&InezNear(o))
            {inezRouteDeskAt=MealNow;LogEntry("Inez inspected the original projection desk");}
            if(!inezWalking&&!InezRouteEvidence&&inezRouteBatteryAt>0&&o==InezStage&&InezNear(o)&&InezWalkingValid)
            {
                inezWalking=true;inezCrossed=false;inezWalkingMeters=0;inezLastX=X;inezLastZ=Z;
                LogEntry("Inez began the actual portable light walkthrough");
            }
        }
        // Shared original Pack action, no change to normal battery capacity.
        public bool RechargeFlashlight()
        {
            if(!bag.Take(Item.Cell))return false;
            battery=100;Tell("High beam charged");
            if(InezRouteActive&&inezRouteDeskAt>0&&inezRouteBatteryAt<=0&&health>0&&!HandsBusy&&driver==0&&boarding==0&&
                (level==0&&ByKey(Parcel.Cinema).Contains(X,Z)||level==Parcel.ProjectionBooth&&ByKey(level).Contains(X,Z)))
            {inezRouteBatteryAt=MealNow;LogEntry("Inez used a real battery inside Regent");}
            return true;
        }
        public void CancelInezWalk()
        {
            if(!inezWalking)return;
            inezWalking=false;inezCrossed=false;inezWalkingMeters=0;
            if(InezRouteActive&&!InezRouteEvidence)LogEntry("Inez's dark route was interrupted");
        }
        void ObserveInezWalk(float oldX,float oldZ)
        {
            if(!inezWalking)return;
            if(!InezWalkingValid||!ByKey(Parcel.Cinema).Contains(oldX,oldZ)||Distance(oldX,oldZ,inezLastX,inezLastZ)>.08f)
            {CancelInezWalk();return;}
            float dist=Distance(oldX,oldZ,X,Z);
            if(dist>.42f){CancelInezWalk();return;}
            inezLastX=X;inezLastZ=Z;inezWalkingMeters=Math.Min(2000,inezWalkingMeters+dist);
            var cinema=ByKey(Parcel.Cinema);
            if(oldZ>=cinema.Divider&&Z<cinema.Divider&&dist>0&&Math.Abs(X-InezGate.X)<1&&InezGateOpen)inezCrossed=true;
            if(inezCrossed&&inezWalkingMeters>=8&&InezNear(InezRegister))
            {
                inezRouteWalkAt=MealNow;inezRouteMeters=inezWalkingMeters;inezWalking=false;
                LogEntry("Inez reached concessions through the real auditorium shutter");
            }
        }
        public string FileInezRoute()
        {
            if(inezRouteStatus==InezRouteFiled)return "Dark route report already filed";
            if(!InezCanFile)return "Return safely to the register after the completed walkthrough";
            inezRouteStatus=InezRouteFiled;inezRouteFiledAt=MealNow;
            if(tracking==InezRouteTracking)tracking=0;LogEntry("Inez filed the portable light route report");return InezRouteLabel;
        }
        public bool TrackInezRoute()
        {
            if(!InezRouteActive)return false;tracking=InezRouteTracking;pin=-1;ClearGuide();return true;
        }
        public bool InezRouteDestination(out float x,out float z)
        {
            x=z=0;if(!InezRouteActive)return false;
            Fitting target;
            if(inezRouteDeskAt<=0)target=level==Parcel.ProjectionBooth?InezDesk:ByKey(level==0?Parcel.Cinema:level)?.Find(Fixture.Stairs);
            else if(inezRouteBatteryAt<=0&&bag.Count(Item.Cell)==0)target=level==Parcel.ProjectionBooth?InezDesk:ByKey(level==0?Parcel.Cinema:level)?.Find(Fixture.Stairs);
            else if(level!=0)target=ByKey(level)?.Find(Fixture.Stairs);
            else if(InezRouteEvidence||inezWalking&&inezCrossed)target=InezRegister;
            else if(inezWalking)target=InezGate;
            else if(!InezGroundDark)target=ByKey(Parcel.Cinema).Find(Fixture.Panel);
            else if(!InezGateOpen)target=InezGate;
            else target=InezStage;
            if(target==null)return false;x=target.X;z=target.Z;return true;
        }
        public void RestoreInezRoute()
        {
            inezWalking=inezCrossed=false;inezWalkingMeters=0;
            bool Stamp(float t)=>t>0&&t<=MealNow+1;
            bool desk=Stamp(inezRouteDeskAt)&&inezRouteDeskAt>=inezRouteStartedAt;
            bool paid=desk&&Stamp(inezRouteBatteryAt)&&inezRouteBatteryAt>=inezRouteDeskAt;
            bool walk=paid&&Stamp(inezRouteWalkAt)&&inezRouteWalkAt>=inezRouteBatteryAt&&inezRouteMeters>=8&&inezRouteMeters<=2000;
            bool filed=Stamp(inezRouteFiledAt)&&inezRouteFiledAt>=inezRouteWalkAt;
            if(!InezEligible||inezRouteStatus<0||inezRouteStatus>InezRouteFiled||inezRouteStatus!=0&&!Stamp(inezRouteStartedAt)||
                inezRouteStatus==InezRouteFiled&&(!walk||!filed))inezRouteStatus=0;
            if(inezRouteStatus==0){inezRouteStartedAt=0;desk=paid=walk=filed=false;}
            if(!desk)inezRouteDeskAt=0;if(!paid)inezRouteBatteryAt=0;
            if(!walk){inezRouteWalkAt=0;inezRouteMeters=0;}if(!filed||inezRouteStatus!=InezRouteFiled)inezRouteFiledAt=0;
            if(!InezRouteActive&&tracking==InezRouteTracking)tracking=0;
        }
    }
}
