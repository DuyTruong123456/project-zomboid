using System;

namespace Greywood
{
    public static class SecurityAlarms
    {
        public const int MercyIsolator=Parcel.WardFloor*100+95, PoliceIsolator=Parcel.PoliceFloor*100+95;
        public const string Isolator="Security alarm isolator";
        public static bool Is(Fitting f)=>f!=null && (f.id==MercyIsolator || f.id==PoliceIsolator);
        public static void Install(Parcel h)
        {
            if(h.id!=Parcel.WardFloor && h.id!=Parcel.PoliceFloor)return;
            int id=h.id==Parcel.WardFloor?MercyIsolator:PoliceIsolator;
            float a=h.id==Parcel.WardFloor?h.w-.9f:-h.w+2.36f;
            h.items.Add(new Fitting{id=id,house=h,kind=Fixture.Panel,label=Isolator,x=h.x+a,z=h.z-h.d+.24f,
                yaw=0,height=1.26f,state=new Change{id=id}});
        }
    }
    public sealed partial class Expedition
    {
        [NonSerialized] float alarmPulse;
        public Fitting AlarmAt(int floor)
        {
            int key=floor==Parcel.WardFloor?SecurityAlarms.MercyIsolator:floor==Parcel.PoliceFloor?SecurityAlarms.PoliceIsolator:0;
            return key==0?null:ByKey(floor)?.items.Find(o=>o.id==key);
        }
        public Fitting CurrentAlarm=>AlarmAt(level);
        public bool AlarmIsolated(int floor)=>AlarmAt(floor)?.state.spent==true;
        public bool AlarmLive(Fitting o)=>SecurityAlarms.Is(o) && o.state.on && !o.state.spent && o.house.Power;
        public string AlarmStatus=>CurrentAlarm is Fitting o && o.state.on && !o.state.spent?
            AlarmLive(o)?"Alarm active • find isolator":"Alarm quiet • power cut":null;
        void ArmAlarm(int floor)
        {
            var o=AlarmAt(floor);
            if(o==null || o.state.spent || o.state.on)return;
            o.state.on=true;Changed(o);alarmPulse=2.35f;
        }
        void IsolateAlarm(Fitting o)
        {
            if(!SecurityAlarms.Is(o) || !o.state.on)return;
            o.state.on=false;o.state.spent=true;Changed(o);
            alarmPulse=0;Milestone("Security alarm isolated");Tell("Security alarm isolated");
        }
        bool InspectAlarm(Fitting o)
        {
            if(!SecurityAlarms.Is(o))return false;
            Tell(o.state.spent?"Alarm permanently isolated":o.state.on?
                "Cut the breaker or isolate the alarm here":"Security alarm standing by");
            return true;
        }
        void AlarmStep(float dt)
        {
            var o=CurrentAlarm;
            if(dt<=0)return;
            if(!AlarmLive(o)){alarmPulse=.4f;return;}
            alarmPulse-=dt;
            if(alarmPulse>0)return;
            // A local alarm is an ongoing sound source, not a spawn trigger.
            alarmPulse=3.8f;Sound?.Invoke("alarm",o.X,o.Z);
            foreach(var e in enemies)if(e.level==level)HearCue(e,o.X,o.Z,19);
        }
    }
}
