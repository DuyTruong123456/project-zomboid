using System;
namespace Greywood
{
    public sealed partial class Resident
    {
        // Transient weather navigation, not a saved job or forced order.
        [NonSerialized] public bool rainRestGoal;
        [NonSerialized] public int rainRestHome;
        [NonSerialized] public float rainRestX,rainRestZ,rainRestRetry;
    }
    public enum ResidentShelterPose { Standing, RainRest, ColdHuddle }
    public static class ResidentShelterPoseAppearance
    {
        public static ResidentShelterPose Look(Expedition world,Resident person,bool conflictingMotion)
        {
            if(world==null||person==null||conflictingMotion||!person.joined||person.job!=Duty.Rest||person.team||
               person.escort||person.courier.Active||person.stair.Active||person.ride.Active||person.level!=0||
               person.hp<75||person.bleedRate>0||person.woundSeverity>15||person.task>0||person.swing>0||person.reload>0||person.hurt>0||
               world.Combat)return ResidentShelterPose.Standing;
            // Exactly the already existing arrived weather-shelter activity;
            // merely seeking a room or being nearby in bad weather is not rest.
            if(person.activity=="Sheltering from cold"&&world.ColdRestWeather&&!world.Raining)return ResidentShelterPose.ColdHuddle;
            if(person.activity=="Sheltering from rain"&&world.Raining)return ResidentShelterPose.RainRest;
            return ResidentShelterPose.Standing;
        }
        public static float ShoulderPitch(ResidentShelterPose pose)=>pose==ResidentShelterPose.ColdHuddle?13:6;
        public static float Asymmetry(int id)=>(id&1)==0?-1:1;
    }
    public sealed partial class Expedition
    {
        static void ClearRainRest(Resident p)
        {p.rainRestGoal=false;p.rainRestHome=0;p.rainRestRetry=0;}
        static bool UnderHomeRoof(Parcel h,float x,float z)
            =>h!=null&&Math.Abs(x-h.x)<h.w-.25f&&Math.Abs(z-h.z)<h.d-.25f;
        bool RainRestSpot(Resident p,Parcel h,float x,float z)
        {
            if(!UnderHomeRoof(h,x,z)||!Free(x,z)||FireNear(x,z,ResidentHeatPlan)||
               (Car?.Contains(x,z,.44f)??false))return false;
            foreach(var q in camp.people)
            {
                if(q==p||!q.Active||q.level!=p.level||q.stair.InFlight||q.ride.Seated)continue;
                if(q.Gap(x,z)<.82f)return false;
                if(q.joined&&!q.team&&!q.escort&&q.job==Duty.Rest&&q.rainRestGoal&&
                   q.rainRestHome==Current.id&&Distance(q.rainRestX,q.rainRestZ,x,z)<.90f)return false;
            }
            foreach(var e in enemies)
                if(e.hp>0&&!e.zooHealthy&&e.level==p.level&&!e.stair.InFlight&&
                   Distance(e.x,e.z,x,z)<2.5f&&VisualClear(p.x,p.z,e.x,e.z))return false;
            return true;
        }
        bool RainRestReachable(Resident p,float x,float z)
        {
            if(Clear(p.x,p.z,x,z,movement:true,padding:.29f)&&!HeatOnRoute(p.x,p.z,x,z,ResidentHeatPlan))return true;
            var check=new Infected(-1,p.x,p.z){tx=x,tz=z};
            // The existing bounded local route respects actual doors, solid
            // furniture and active fire. Never create/teleport a resident.
            return Route(check,avoidHeat:true);
        }
        public bool ColdRestWeather=>CountySeasons.ColdLoad(CalendarDay(day))>=.80f&&(minutes<450||minutes>=1140);
        bool TryRainRest(Resident p,float dt,string reason)
        {
            bool cold=!Raining&&ColdRestWeather;
            if(!Raining&&!cold||p.job!=Duty.Rest||reason is not ("Resting" or "Sleeping" or "Recovery break" or "Low morale • taking a break")||
               !p.joined||p.team||p.escort||p.courier.Active||p.stair.Active||
               p.ride.Active||p.level!=0||!Current.claimed||p.Gap(Current.X,Current.Z)>18)
            {ClearRainRest(p);return false;}
            var h=Current==camp?shelter:Current.house;
            var gate=Current==camp?null:h?.Find(Fixture.Door);
            bool covered=UnderHomeRoof(h,p.x,p.z);
            bool access=Current==camp?Open:gate!=null&&!gate.Solid;
            if(!covered&&!access){ClearRainRest(p);return false;}
            if(p.rainRestGoal&&(p.rainRestHome!=Current.id||!RainRestSpot(p,h,p.rainRestX,p.rainRestZ)))ClearRainRest(p);
            if(!p.rainRestGoal&&covered)
            {p.activity=cold?"Sheltering from cold":"Sheltering from rain";return true;}
            p.rainRestRetry=Math.Max(0,p.rainRestRetry-dt);
            if(!p.rainRestGoal&&p.rainRestRetry<=0)
            {
                // Actual entry-room anchors, safely behind the open threshold.
                // Rotate by resident ID so several idle residents don't clump.
                for(int n=0;n<9;n++)
                {
                    int i=(p.id*4+n)%9;
                    float depth=1.8f+(i/3)*.48f,side=(i%3-1)*1.04f;
                    float x=Current==camp?shelter.x+shelter.w-depth:gate.X+side;
                    float z=Current==camp?shelter.z+side:gate.Z+depth;
                    if(!RainRestSpot(p,h,x,z)||!RainRestReachable(p,x,z))continue;
                    p.rainRestGoal=true;p.rainRestHome=Current.id;p.rainRestX=x;p.rainRestZ=z;p.waitRoute=0;
                    break;
                }
                if(!p.rainRestGoal)p.rainRestRetry=2;
            }
            if(!p.rainRestGoal)return false;
            if(p.Gap(p.rainRestX,p.rainRestZ)<=.70f&&covered)
            {p.activity=cold?"Sheltering from cold":"Sheltering from rain";return true;}
            p.activity=cold?"Seeking shelter from cold":"Seeking shelter from rain";
            Walk(p,p.rainRestX,p.rainRestZ,dt,.52f);
            if(p.activity=="Route blocked"){ClearRainRest(p);p.rainRestRetry=2;}
            return true;
        }
    }
}
