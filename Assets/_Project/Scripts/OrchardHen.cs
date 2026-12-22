using System;
namespace Greywood
{
    public static class OrchardHen
    {
        public const float X=-55.5f,Z=-68f,Half=1.24f,DayCare=1440,LayMinutes=1200;
        public const float RoostX=X-.66f,RoostZ=Z+.64f;
        public const int FeedTask=120,WaterTask=121,CookTask=122;
        public static readonly Block[] Fence={
            new(X-Half,Z,.10f,2*Half,true),new(X+Half,Z,.10f,2*Half,true),
            new(X,Z-Half,2*Half,.10f,true),new(X,Z+Half,2*Half,.10f,true),
            new(X+Half+.48f,Z,.42f,.42f)};
        public static (float x,float z) Station(int task)=>task switch {
            FeedTask=>(X-Half-.48f,Z),WaterTask=>(X,Z-Half-.48f),
            _=>(X+Half+1.0f,Z)};
        public static bool Task(int id)=>id>=FeedTask&&id<=CookTask;
        public static bool InPen(float x,float z)=>Math.Abs(x-X)<Half-.15f&&Math.Abs(z-Z)<Half-.15f;
    }
    public sealed partial class Expedition
    {
        // One actual resident hen, already present in the same orchard pen.
        // Grazing/background water sustain her when neglected, but eggs
        // require finite paid feed and water; no actor respawns or free yields.
        public float henX=OrchardHen.X,henZ=OrchardHen.Z,henFeed,henWater,henProgress;
        public int henEggs;
        [NonSerialized] public float henFacingX=0,henFacingZ=1;
        [NonSerialized] public bool henPecking;
        [NonSerialized] float henAlarmTime,henCallCooldown;
        public bool HenAlert=>henAlarmTime>0;
        public float HenLayingRate=>HenRate(day);
        float HenRate(int d)=>1-(.24f-.04f*SkillRank(PlayerSkill.Husbandry))*CountySeasons.ColdLoad(CalendarDay(d));
        public bool HenSeeksRoost=>HenAlert||Raining||minutes<330||minutes>=1320;
        public bool HenAtRoost=>Distance(henX,henZ,OrchardHen.RoostX,OrchardHen.RoostZ)<.12f;
        public bool HenCaredFor=>henFeed>0&&henWater>0;
        public bool HenActionBusy=>ForestBusy&&OrchardHen.Task(forestTask);
        public void RestoreHen()
        {
            if(!OrchardHen.InPen(henX,henZ)){henX=OrchardHen.X;henZ=OrchardHen.Z;}
            henFeed=CareValue(henFeed,OrchardHen.DayCare);henWater=CareValue(henWater,OrchardHen.DayCare);
            henEggs=Math.Max(0,Math.Min(2,henEggs));henProgress=CareValue(henProgress,OrchardHen.LayMinutes-.01f);
            if(henEggs==2)henProgress=0;
        }
        static float CareValue(float n,float max)=>float.IsNaN(n)?0:Math.Max(0,Math.Min(max,n));
        void HenBlocks()
        {
            if(level==0&&Range(OrchardHen.X,OrchardHen.Z)<48)obstacles.AddRange(OrchardHen.Fence);
        }
        void HenClock(float amount,int fromDay,double fromMinute)
        {
            if(amount<=0)return;
            float productive=Math.Min(amount,Math.Min(henFeed,henWater));
            henFeed=Math.Max(0,henFeed-amount);henWater=Math.Max(0,henWater-amount);
            if(henEggs>=2){henProgress=0;return;}
            // Paid care stays finite. Integrate the actual day boundaries
            // instead of using the season at the end of a long sleep/skip.
            double left=productive,at=Math.Max(0,Math.Min(1440,fromMinute));
            int d=fromDay;
            while(left>1e-7)
            {
                if(at>=1440){d++;at=0;}
                double part=Math.Min(left,1440-at);
                henProgress+=(float)(part*HenRate(d));
                left-=part;at+=part;
                while(henProgress>=OrchardHen.LayMinutes-.001f&&henEggs<2)
                {henProgress=Math.Max(0,henProgress-OrchardHen.LayMinutes);henEggs++;ObserveHenReportEgg();}
                if(henEggs==2){henProgress=0;return;}
            }
            henProgress=Math.Max(0,henProgress-(amount-productive)*.20f);
        }
        void HenStep(float dt)
        {
            if(dt<=0||level!=0||Range(OrchardHen.X,OrchardHen.Z)>24)return;
            // A wire fence blocks movement but not sight. Only a nearby
            // actual visible infected actor frightens this one existing hen.
            bool alarmBefore=HenAlert;
            henAlarmTime=Math.Max(0,henAlarmTime-dt);henCallCooldown=Math.Max(0,henCallCooldown-dt);
            foreach(var threat in enemies)
                if(threat.hp>0&&threat.level==0&&!threat.wildDeer&&!threat.zooHealthy&&!threat.Hidden&&
                   Distance(henX,henZ,threat.x,threat.z)<4.5f&&Clear(henX,henZ,threat.x,threat.z))
                {henAlarmTime=2.4f;break;}
            if(HenAlert&&(!alarmBefore||henCallCooldown<=0))
            {
                if(Range(henX,henZ)<15)Sound?.Invoke("henAlarm",henX,henZ);
                henCallCooldown=5;
            }
            // Stable physical spot choice, no random/wildlife or enemy changes.
            int phase=(int)(MealNow/12)%5;
            float tx=OrchardHen.X,tz=OrchardHen.Z;
            if(HenSeeksRoost){tx=OrchardHen.RoostX;tz=OrchardHen.RoostZ;}
            else switch(phase)
            {
                case 0:tx-=.67f;break;
                case 1:tz-=.68f;break;
                case 2:tx+=.35f;tz+=.42f;break;
                case 3:tx-=.32f;tz+=.58f;break;
                default:tx+=.56f;tz-=.31f;break;
            }
            float dx=tx-henX,dz=tz-henZ,d=Distance(0,0,dx,dz);
            henPecking=d<.09f&&!HenSeeksRoost;
            if(henPecking&&henCallCooldown<=0&&Range(henX,henZ)<15)
            {Sound?.Invoke("henCluck",henX,henZ);henCallCooldown=8.5f;}
            if(d<.09f)return;
            henFacingX=dx/d;henFacingZ=dz/d;
            float k=Math.Min(d,dt*(HenAlert?1.15f:.63f));
            float x=henX+henFacingX*k,z=henZ+henFacingZ*k;
            if(OrchardHen.InPen(x,z)&&Free(x,z)){henX=x;henZ=z;}
        }
        int HenNear()
        {
            if(level!=0||driver!=0||inside!=null||OrchardHen.InPen(X,Z)||Range(OrchardHen.X,OrchardHen.Z)>4)return 0;
            int result=0;float best=1.17f;
            for(int task=OrchardHen.FeedTask;task<=OrchardHen.CookTask;task++)
            {
                var s=OrchardHen.Station(task);float d=Range(s.x,s.z);
                if(d<best&&Clear(X,Z,s.x,s.z)){result=task;best=d;}
            }
            return result;
        }
        bool HenSafe=>!Combat&&!LocalCampDanger(5)&&health>0;
        string HenPrompt(int task)
        {
            if(!HenSafe)return "Hen pen unsafe • clear infected";
            if(task==OrchardHen.FeedTask)return henFeed>240?"Hen has feed":"E   Feed hen (1 apple)";
            if(task==OrchardHen.WaterTask)return henWater>240?"Hen has water":"E   Water hen (1 bottle)";
            if(henEggs>0)return "E   Cook egg meal (1 plank)";
            return HenCaredFor?(HenLayingRate<.94f?"Cold slows laying • keep feed and water supplied":"Hen laying • check nest tomorrow"):"Hen needs apple and water to lay";
        }
        void StartHenAction(int task)
        {
            if(!HenSafe||!HenPrompt(task).StartsWith("E   ")){Tell(HenPrompt(task));return;}
            if(task==OrchardHen.FeedTask&&bag.Count(Item.Apple)<1){Tell("Need one apple");return;}
            if(task==OrchardHen.FeedTask&&bag.FreshAppleCount(MealNow)<1){Tell("Need one fresh apple");return;}
            if(task==OrchardHen.WaterTask&&bag.Count(Item.Water)<1){Tell("Need one water bottle");return;}
            if(task==OrchardHen.CookTask&&bag.Count(Item.Wood)<1){Tell("Need one plank");return;}
            forestTask=task;forestTotal=forestLeft=task==OrchardHen.CookTask?3.2f:1.6f;Plant();
        }
        void CompleteHenAction(int task)
        {
            if(!HenSafe||HenNear()!=task)return;
            if(task==OrchardHen.FeedTask)
            {
                if(henFeed>240||!bag.TakeFreshApple(MealNow)){Tell("Need one fresh apple");return;}
                henFeed=OrchardHen.DayCare;GainHusbandryPractice();ObserveHenReportCare();Tell("Fed hen • one day of feed");Sound?.Invoke("rustle",X,Z);return;
            }
            if(task==OrchardHen.WaterTask)
            {
                if(henWater>240||!bag.Take(Item.Water)){Tell("Need one water bottle");return;}
                henWater=OrchardHen.DayCare;GainHusbandryPractice();ObserveHenReportCare();Tell("Watered hen • one day of water");Sound?.Invoke("pour",X,Z);return;
            }
            if(henEggs<=0){Tell("Nest empty");return;}
            var after=bag.Copy();
            if(!after.Take(Item.Wood)||!after.AddMeal(MealNow+720+10)){Tell("Need one plank and pack space");return;}
            bool recordMeal=henReportStatus==HenReportEgg;
            bag.Apply(after);henEggs--;Advance(10);if(recordMeal)ObserveHenReportMeal();Noise(X,Z,3,"rustle");Tell("Cooked orchard egg meal");
        }
    }
}
