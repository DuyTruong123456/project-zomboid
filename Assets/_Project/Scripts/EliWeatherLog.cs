using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int EliWeatherTracking=31,EliWeatherOpen=1,EliWeatherFiled=2;
        public const string EliWeatherListen="Record the weather change";
        public int eliWeatherStatus;
        public bool eliWeatherRainAfter;
        public float eliWeatherStartAt,eliWeatherLogAt,eliWeatherPaidAt,eliWeatherTunedAt,eliWeatherBoundary,eliWeatherBeforeAt,eliWeatherAfterAt,eliWeatherFiledAt;
        bool EliWeatherEligible=>Origin==SurvivorOrigin.RailTechnician&&PersonalStoryCompleted&&eliShiftStatus is EliShiftBackup or EliShiftMains;
        public bool EliWeatherDiscovered=>EliWeatherEligible&&eliWeatherStatus>0;
        public bool EliWeatherActive=>EliWeatherDiscovered&&eliWeatherStatus==EliWeatherOpen;
        public int EliWeatherRow=>NoaWinterRow+(NoaWinterDiscovered?1:0);
        Parcel EliPost=>ByKey(Parcel.ObservationPost);
        Fitting EliObservationLog=>EliPost?.Find(Fixture.Note);
        Fitting EliReceiver=>EliPost?.items.Find(o=>o.kind==Fixture.Radio&&o.label=="Weather receiver");
        public float EliWeatherSampleX=>EliPost.x;
        public float EliWeatherSampleZ=>EliPost.z-EliPost.d-1.65f;
        bool EliWeatherNear(Fitting o)=>o!=null&&EliOnFoot&&level==o.house.Level&&o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&
            o.house.Sight(X,Z,o.X,o.Z);
        bool EliWeatherReceiverLive=>EliReceiver!=null&&EliPost.Power&&EliReceiver.state.on&&!EliReceiver.state.broken;
        public bool EliWeatherVerified=>eliWeatherAfterAt>0;
        public bool EliWeatherExpired=>eliWeatherBoundary>0&&!EliWeatherVerified&&
            (eliWeatherBeforeAt<=0?MealNow>=eliWeatherBoundary:MealNow>eliWeatherBoundary+30);
        bool EliAtSample=>EliOnFoot&&inside==null&&!RainCover&&Range(EliWeatherSampleX,EliWeatherSampleZ)<=1.8f&&
            Clear(X,Z,EliWeatherSampleX,EliWeatherSampleZ);
        public bool EliWeatherCanSample=>EliWeatherActive&&EliAtSample&&eliWeatherBoundary>0&&!EliWeatherVerified&&!EliWeatherExpired&&
            (eliWeatherBeforeAt<=0?MealNow<eliWeatherBoundary&&Raining!=eliWeatherRainAfter:MealNow>=eliWeatherBoundary&&Raining==eliWeatherRainAfter);
        public bool EliWeatherCanFile=>EliWeatherActive&&EliWeatherVerified&&EliWeatherNear(EliObservationLog);
        public bool EliWeatherCanListen(Fitting o)=>EliWeatherActive&&eliWeatherLogAt>0&&!EliWeatherVerified&&o==EliReceiver&&
            EliWeatherNear(o)&&(eliWeatherBoundary<=0||EliWeatherExpired);
        public string EliWeatherLabel=>eliWeatherStatus==EliWeatherFiled?"Weather handover filed":EliWeatherVerified?"RETURN":"Active";
        public string EliWeatherObjective=>!EliWeatherActive?EliWeatherLabel:
            eliWeatherLogAt<=0?"Inspect the observation log":
            EliWeatherVerified?"File the weather handover at the observation log":
            !EliWeatherReceiverLive&&(eliWeatherBoundary<=0||EliWeatherExpired)?"Power the observation weather receiver":
            eliWeatherBoundary<=0||EliWeatherExpired?"Record the next change at the weather receiver":
            eliWeatherBeforeAt<=0?"Take the before reading outside":
            "Verify the weather change outside";
        public string EliWeatherInstruction=>eliWeatherStatus switch{
            EliWeatherFiled=>"Eli matched a working receiver's forecast to two exposed observations at the post. This is a historical handover, not a permanent weather forecast.",
            EliWeatherOpen when eliWeatherLogAt<=0=>"The freight manifest referred to the listening crew at the Red Cordon Observation Post. Inspect their original log to continue the handover.",
            EliWeatherOpen when EliWeatherVerified=>"Both exposed readings match the original recorded forecast. File safely at the observation log.",
            EliWeatherOpen when eliWeatherBoundary<=0||EliWeatherExpired=>"Restore and switch on the post's weather receiver. Record the next real rain or dry boundary. The field logger costs one battery only; a missed window can be re-recorded without another.",
            EliWeatherOpen=>"Take the first reading just outside the post before the displayed time. Return to the same exposed marker during the first 30 minutes after the change and take the second reading.",
            _=>"After Eli's backup shift report, reread the Sawtooth freight manifest."};
        void ObserveEliWeatherNote(Fitting o)
        {
            if(EliWeatherEligible&&eliWeatherStatus==0&&o?.label==RailYard.Manifest&&EliNear(o))
            {eliWeatherStatus=EliWeatherOpen;eliWeatherStartAt=MealNow;LogEntry("Eli reopened the manifest for a weather handover");}
            if(EliWeatherActive&&eliWeatherLogAt<=0&&o==EliObservationLog&&EliWeatherNear(o))
            {eliWeatherLogAt=MealNow;LogEntry("Eli read the original observation log");}
        }
        string TuneEliWeather(Fitting o)
        {
            if(!EliWeatherCanListen(o)||!EliWeatherReceiverLive||!TryWeatherOutlook(out var outlook))return "Use the powered observation receiver safely";
            if(outlook.Count<2)return "No change in this outlook • listen later";
            if(eliWeatherPaidAt<=0)
            {
                if(!bag.Take(Item.Cell))return "Bring a battery for the weather logger";
                eliWeatherPaidAt=MealNow;
            }
            eliWeatherTunedAt=MealNow;eliWeatherBoundary=outlook[0].End+1440;eliWeatherRainAfter=outlook[1].Rain;
            eliWeatherBeforeAt=eliWeatherAfterAt=0;
            LogEntry("Eli recorded a real weather change from the receiver");return "Weather change recorded";
        }
        public string SampleEliWeather()
        {
            if(!EliWeatherCanSample)return "Return outside the post within the recorded window";
            if(eliWeatherBeforeAt<=0){eliWeatherBeforeAt=MealNow;LogEntry("Eli took the first exposed weather reading");return "First weather reading recorded";}
            eliWeatherAfterAt=MealNow;LogEntry("Eli verified the actual change outside");return "Weather change verified";
        }
        public string FileEliWeather()
        {
            if(eliWeatherStatus==EliWeatherFiled)return "Weather handover already filed";
            if(!EliWeatherCanFile)return "Return safely to the observation log";
            eliWeatherStatus=EliWeatherFiled;eliWeatherFiledAt=MealNow;if(tracking==EliWeatherTracking)tracking=0;
            LogEntry(EliWeatherLabel);return EliWeatherLabel;
        }
        public bool TrackEliWeather()
        {
            if(!EliWeatherActive)return false;tracking=EliWeatherTracking;pin=-1;ClearGuide();return true;
        }
        public bool EliWeatherDestination(out float x,out float z)
        {
            x=z=0;if(!EliWeatherActive)return false;
            if(level==0&&eliWeatherBoundary>0&&!EliWeatherExpired&&!EliWeatherVerified){x=EliWeatherSampleX;z=EliWeatherSampleZ;return true;}
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                eliWeatherLogAt<=0||EliWeatherVerified?EliObservationLog:!EliPost.Power?EliPost.Find(Fixture.Panel):EliReceiver;
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public void RestoreEliWeather()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!EliWeatherEligible||eliWeatherStatus<0||eliWeatherStatus>EliWeatherFiled||eliWeatherStatus>0&&!At(eliWeatherStartAt))eliWeatherStatus=0;
            if(eliWeatherStatus==0)eliWeatherStartAt=0;
            if(eliWeatherStatus==0||!At(eliWeatherLogAt)||eliWeatherLogAt<eliWeatherStartAt)eliWeatherLogAt=0;
            if(eliWeatherLogAt<=0||!At(eliWeatherPaidAt)||eliWeatherPaidAt<eliWeatherLogAt)eliWeatherPaidAt=0;
            if(eliWeatherPaidAt<=0||!At(eliWeatherTunedAt)||eliWeatherTunedAt<eliWeatherPaidAt||
                !(eliWeatherBoundary>eliWeatherTunedAt&&eliWeatherBoundary<=eliWeatherTunedAt+361))
            {eliWeatherTunedAt=eliWeatherBoundary=0;eliWeatherRainAfter=false;}
            if(eliWeatherBoundary<=0||!At(eliWeatherBeforeAt)||eliWeatherBeforeAt<eliWeatherTunedAt||eliWeatherBeforeAt>=eliWeatherBoundary)eliWeatherBeforeAt=0;
            if(eliWeatherBeforeAt<=0||!At(eliWeatherAfterAt)||eliWeatherAfterAt<eliWeatherBoundary||eliWeatherAfterAt>eliWeatherBoundary+30)eliWeatherAfterAt=0;
            if(eliWeatherStatus==EliWeatherFiled&&(eliWeatherAfterAt<=0||!At(eliWeatherFiledAt)||eliWeatherFiledAt<eliWeatherAfterAt))eliWeatherStatus=EliWeatherOpen;
            if(eliWeatherStatus!=EliWeatherFiled)eliWeatherFiledAt=0;
            if(!EliWeatherActive&&tracking==EliWeatherTracking)tracking=0;
        }
    }
}
