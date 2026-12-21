using System;
using System.Collections.Generic;
namespace Greywood
{
    public sealed partial class Expedition
    {
        static readonly string[] Bearings={"N","NE","E","SE","S","SW","W","NW"};
        float WatchNow=>day*1440+minutes;
        public bool WatchAccessible(Settlement b)=>b!=null&&((level==0&&Range(b.X,b.Z)<24)||transmitted&&b.Levels(Facility.Beacon)>0);
        public bool WatchRecent(Settlement b)=>WatchAccessible(b)&&b.watchAt>0&&WatchNow-b.watchAt<=90;
        public string GuardWatchLabel(Settlement b)
        {
            if(!WatchAccessible(b))return "No radio watch report";
            if(!WatchRecent(b))return "No recent guard report";
            int age=Math.Max(0,(int)(WatchNow-b.watchAt));
            return b.watchCount==0?$"Watch clear • {age} min ago":
                $"{b.watchCount} infected {Bearings[Math.Max(0,Math.Min(7,b.watchDirection))]} • {age} min ago";
        }
        void ScanGuardWatch(Settlement b,bool remote)
        {
            if(!b.claimed)return;
            // Only a healthy, physically stationed guard can observe the route.
            var guards=new List<Resident>(3);
            foreach(var p in camp.people)
                if(p.joined&&!p.team&&!p.escort&&!p.courier.Active&&!p.ride.Active&&p.hp>=35&&p.level==0&&p.homeId==b.id&&
                    p.job==Duty.Guard&&p.Gap(b.GateX,b.GateZ)<8&&CareReason(p)==null)guards.Add(p);
            if(guards.Count==0)return;
            if(remote)MigrationObstacles();
            float visibility=(Night?8.5f:14f)*(Raining?.78f:1)+Math.Min(4,b.Levels(Facility.Beacon)*1.6f);
            int count=0;float sumX=0,sumZ=0;
            foreach(var e in enemies)
            {
                if(e.hp<=0||e.level!=0||e.zooHealthy||e.Hidden||e.stair.InFlight||Distance(e.x,e.z,b.GateX,b.GateZ)>visibility+8)continue;
                bool spotted=false;
                foreach(var p in guards)
                {
                    if(p.Gap(e.x,e.z)>visibility)continue;
                    bool clear=remote?MigrationClear(p.x,p.z,e.x,e.z):VisualClear(p.x,p.z,e.x,e.z);
                    if(clear){spotted=true;break;}
                }
                if(!spotted)continue;
                count++;sumX+=e.x-b.X;sumZ+=e.z-b.Z;
            }
            int direction=count==0?-1:((int)Math.Round(Math.Atan2(sumX,sumZ)*4/Math.PI)+8)%8;
            int previous=WatchNow-b.watchAt>90?0:b.watchCount,oldDirection=b.watchDirection;
            b.watchAt=WatchNow;b.watchCount=count;b.watchDirection=direction;
            MarcusWatchSignal(b,guards,visibility,remote);
            bool noteworthy=count>=2&&(previous<2||count>=previous+2||count>=3&&oldDirection!=direction&&WatchNow-b.watchAlertAt>=45);
            if(noteworthy&&WatchAccessible(b)&&(previous<2||WatchNow-b.watchAlertAt>=20))
            {
                b.watchAlertAt=WatchNow;
                string signal=Range(b.X,b.Z)<24?"Guard watch":"Radio watch";
                string report=$"{signal} • {b.Name}: {count} infected {Bearings[direction]}";
                Milestone(report);
            }
        }
        void RestoreGuardWatch()
        {
            void Valid(Settlement b)
            {
                b.watchCount=Math.Max(0,Math.Min(512,b.watchCount));
                if(b.watchDirection<0||b.watchDirection>7)b.watchDirection=b.watchCount>0?0:-1;
                if(!(b.watchAt>=0&&b.watchAt<=WatchNow+1)){b.watchAt=0;b.watchCount=0;b.watchDirection=-1;}
                if(!(b.watchAlertAt>=0&&b.watchAlertAt<=WatchNow+1))b.watchAlertAt=0;
            }
            Valid(camp);foreach(var b in outposts)Valid(b);
        }
    }
}
