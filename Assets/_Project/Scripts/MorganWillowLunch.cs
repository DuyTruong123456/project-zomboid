using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const int MorganLunchTracking=35,MorganLunchOpen=1,MorganLunchFiled=2;
        public int morganLunchStatus,morganLunchBay=-1,morganLunchDiner=-1;
        public float morganLunchStartedAt,morganLunchQueuedAt,morganLunchCookedAt,morganLunchExpiry,morganLunchDinedAt,morganLunchFiledAt;
        bool MorganLunchEligible=>Origin==SurvivorOrigin.Morgan&&PersonalStoryCompleted&&morganRefugeStatus is MorganRefugePrepared or MorganRefugeOccupied;
        public bool MorganLunchDiscovered=>MorganLunchEligible&&morganLunchStatus>0;
        public bool MorganLunchActive=>MorganLunchDiscovered&&morganLunchStatus==MorganLunchOpen;
        public int MorganLunchRow=>MaraFollowRow+(MaraFollowDiscovered?1:0);
        public string MorganLunchDinerName=>morganLunchDiner>=0&&morganLunchDiner<camp.people.Count?camp.people[morganLunchDiner].Name:"";
        bool MorganLunchSafe=>MorganOnFoot&&MorganRefugeBase?.claimed==true&&!MorganRefugeBase.physicalRaid&&MorganRefugeBase.warning<=0&&
            !enemies.Exists(e=>e.hp>0&&!e.zooHealthy&&(e.level==0||e.level==MorganSchool.above?.Level)&&MorganSchool.Contains(e.x,e.z));
        Installation MorganLunchHearth=>morganLunchBay>=0?MorganRefugeBase?.At(morganLunchBay):null;
        bool MorganLunchNearHearth(Installation s)
        {
            if(s?.kind!=Facility.Hearth||!s.Ready||Range(s.X,s.Z)>3.3f)return false;
            var b=s.Bounds;float dx=X-b.x,dz=Z-b.z;
            float k=Math.Max(Math.Abs(dx)/(b.w*.5f+.12f),Math.Abs(dz)/(b.d*.5f+.12f));
            return k>=1&&Clear(X,Z,b.x+dx/k,b.z+dz/k);
        }
        public bool MorganLunchCanFile=>MorganLunchActive&&morganLunchDinedAt>0&&MorganSchoolSafe&&MorganNearPrincipal;
        public string MorganLunchLabel=>morganLunchStatus==MorganLunchFiled?"Willow lunch recorded":morganLunchDinedAt>0?"RETURN":"Active";
        public string MorganLunchObjective=>!MorganLunchActive?MorganLunchLabel:
            morganLunchDinedAt>0?"File the lunch record at the principal's file":
            morganLunchQueuedAt<=0?"Queue a paid meal at the Willow hearth":
            morganLunchCookedAt<=0?"Wait for the actual Willow meal batch":
            "Witness a resident eat a fresh Willow serving";
        public string MorganLunchInstruction=>morganLunchStatus switch{
            MorganLunchFiled=>"A resident actually ate a fresh meal from the paid Willow batch during a local break. Morgan filed one meal, not a promise of permanent food.",
            MorganLunchOpen when morganLunchDinedAt>0=>"A settled resident finished a fresh serving in person. Secure the ground floor and return to the principal's original file to record Willow's lunch.",
            MorganLunchOpen when morganLunchCookedAt>0=>"On a dry day, stay near a hungry settled worker during their visible food break at an accessible locker or store. Witness a fresh serving from this batch; remote meals and meals from other batches do not count.",
            MorganLunchOpen when morganLunchQueuedAt>0=>"The genuine hearth is cooking with paid food, water and wood. Let it finish; the two normal servings go into the school locker.",
            MorganLunchOpen=>"Build or use a real Willow hearth. Clear both floors. Stand near the hearth and queue the ordinary meal with pantry beans, a plank and clean water.",
            _=>"After Morgan's classroom refuge report, reinspect the principal's original key file."};
        void ObserveMorganLunchNote(Fitting o)
        {
            if(!MorganLunchEligible||morganLunchStatus!=0||o!=MorganPrincipal||!MorganNearPrincipal)return;
            morganLunchStatus=MorganLunchOpen;morganLunchStartedAt=MealNow;LogEntry("Morgan opened the Willow lunch record");
        }
        void CheckMorganLunch()
        {
            if(!MorganLunchActive||morganLunchQueuedAt<=0||morganLunchDinedAt>0)return;
            if(morganLunchCookedAt<=0)
            {
                var s=MorganLunchHearth;
                if(s?.kind==Facility.Hearth&&s.recipe==2&&s.processing>0)return;
            }
            else if(morganLunchExpiry>MealNow&&MorganRefugeBase?.stores.HasMealDeadline(morganLunchExpiry)==true)return;
            morganLunchBay=-1;morganLunchQueuedAt=morganLunchCookedAt=morganLunchExpiry=0;
            LogEntry("No witnessed fresh serving remains • prepare another Willow meal");
        }
        void ObserveMorganLunchQueue(Settlement b,Installation s)
        {
            if(!MorganLunchActive||b!=MorganRefugeBase||!MorganLunchSafe||!MorganLunchNearHearth(s)||morganLunchDinedAt>0)return;
            CheckMorganLunch();
            if(morganLunchQueuedAt>0)return;
            morganLunchBay=s.bay;morganLunchQueuedAt=MealNow;
            LogEntry("Morgan paid for a real Willow meal batch");
        }
        void ObserveMorganLunchCooked(Settlement b,Installation s,float deadline)
        {
            if(!MorganLunchActive||b!=MorganRefugeBase||s!=MorganLunchHearth||morganLunchQueuedAt<=0||morganLunchCookedAt>0)return;
            morganLunchCookedAt=MealNow;morganLunchExpiry=deadline;LogEntry("Willow meal batch reached the real locker");
        }
        void ObserveMorganLunchDiner(Resident p,float deadline,float hunger)
        {
            if(!MorganLunchActive||morganLunchCookedAt<=0||morganLunchDinedAt>0||Current!=MorganRefugeBase||
                !(deadline>MealNow&&Math.Abs(deadline-morganLunchExpiry)<.01f)||!(p.hunger<hunger)||!MedicalSettled(p,Current)||
                !MorganLunchSafe||Range(p.x,p.z)>6||!Clear(X,Z,p.x,p.z))return;
            morganLunchDiner=p.id;morganLunchDinedAt=MealNow;LogEntry("Morgan witnessed a fresh Willow lunch");
        }
        public string FileMorganLunch()
        {
            if(morganLunchStatus==MorganLunchFiled)return "Willow lunch already recorded";
            if(!MorganLunchCanFile)return "Return to the secure Willow principal's file after the meal";
            morganLunchStatus=MorganLunchFiled;morganLunchFiledAt=MealNow;
            if(tracking==MorganLunchTracking)tracking=0;LogEntry(MorganLunchLabel);return MorganLunchLabel;
        }
        public bool TrackMorganLunch()
        {
            if(!MorganLunchActive)return false;tracking=MorganLunchTracking;pin=-1;ClearGuide();return true;
        }
        public bool MorganLunchDestination(out float x,out float z)
        {
            x=z=0;if(!MorganLunchActive)return false;
            if(level==0&&morganLunchDinedAt<=0)
            {
                var s=MorganLunchHearth??MorganRefugeBase?.sites.Find(o=>o.kind==Facility.Hearth&&o.Ready);
                if(s!=null){x=s.X;z=s.Z;return true;}
            }
            var o=level!=0?ByKey(level)?.Find(Fixture.Stairs):
                morganLunchDinedAt>0?MorganPrincipal:MorganSchool.Find(Fixture.Door);
            if(o==null)return false;x=o.X;z=o.Z;return true;
        }
        public void RestoreMorganLunch()
        {
            bool At(float t)=>t>0&&t<=MealNow+1;
            if(!MorganLunchEligible||morganLunchStatus<0||morganLunchStatus>MorganLunchFiled||
                morganLunchStatus>0&&!At(morganLunchStartedAt))morganLunchStatus=0;
            if(morganLunchStatus==0)morganLunchStartedAt=0;
            if(morganLunchStatus==0||!At(morganLunchQueuedAt)||morganLunchQueuedAt<morganLunchStartedAt||morganLunchBay is <0 or >=18)
            {morganLunchQueuedAt=0;morganLunchBay=-1;}
            if(morganLunchQueuedAt<=0||!At(morganLunchCookedAt)||morganLunchCookedAt<morganLunchQueuedAt||
                !(Math.Abs(morganLunchExpiry-(morganLunchCookedAt+720))<.1f))morganLunchCookedAt=morganLunchExpiry=0;
            if(morganLunchCookedAt<=0||!At(morganLunchDinedAt)||morganLunchDinedAt<morganLunchCookedAt||morganLunchDinedAt>=morganLunchExpiry||
                morganLunchDiner<0||morganLunchDiner>=camp.people.Count){morganLunchDiner=-1;morganLunchDinedAt=0;}
            if(morganLunchStatus==MorganLunchFiled&&(morganLunchDinedAt<=0||!At(morganLunchFiledAt)||morganLunchFiledAt<morganLunchDinedAt))morganLunchStatus=MorganLunchOpen;
            if(morganLunchStatus!=MorganLunchFiled)morganLunchFiledAt=0;
            if(!MorganLunchActive&&tracking==MorganLunchTracking)tracking=0;
        }
    }
}
