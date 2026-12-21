using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Fictional survival stress, not a diagnosis. It affects only passive
        // stamina recovery, and never changes damage, attack, movement or death.
        public float playerStress,stressPursuitMinutes;
        const float StressHold=12;
        [NonSerialized] float stressLastHealth=-1;
        [NonSerialized] bool stressResting;
        public string StressState=>playerStress<20?"Calm":playerStress<40?"Uneasy":playerStress<60?"Tense":playerStress<80?"High stress":"Severe stress";
        public float StressRecovery=>1-.12f*Math.Max(0,Math.Min(45,playerStress-55))/45;
        float StressViewRange(Infected e,float gap)
        {
            float radius=Night?(inside?.Power==true?8f:4.8f):10.5f;
            if(flashlight&&battery>0&&gap>.001f)
            {
                float dot=((e.x-X)*FaceX+(e.z-Z)*FaceZ)/gap;
                if(dot>.25f)radius=Math.Max(radius,11);
            }
            if(driver!=0&&Car is Vehicle v&&v.lights&&gap>.001f)
            {
                float dot=((e.x-X)*v.Sin+(e.z-Z)*v.Cos)/gap;
                if(dot>.25f)radius=Math.Max(radius,9);
            }
            if(level==0&&!Indoors){if(Raining)radius*=.85f;radius*=MistSight(e.x,e.z);}
            return radius;
        }
        float PerceivedThreatRate(out bool pursuit)
        {
            pursuit=false;if(health<=0||WalkingStairs||climb>0)return 0;
            float rate=0;
            foreach(var e in enemies)
            {
                if(e.hp<=0||e.level!=level||e.zooHealthy||e.wildDeer||e.Hidden||e.stair.InFlight)continue;
                float gap=Range(e.x,e.z);if(gap>11)continue;
                float view=StressViewRange(e,gap);
                if(gap>view||!VisualClear(X,Z,e.x,e.z)||!VisibleAt(e.x,e.z))continue;
                // Visual observation of a threat, plus a stronger response to
                // a visibly committed pursuit of this player, never a hidden
                // actor's intent, alert state or remote acoustic information.
                bool hunting=e.intent==Intent.Hunt&&(e.FieldSearch?e.quarry==-1:Distance(e.tx,e.tz,X,Z)<1.8f);
                pursuit|=hunting;
                float near=1-Math.Min(1,gap/Math.Max(1,view));
                rate+=.20f+.55f*near+(hunting?.31f:0);
                if(rate>=1.35f&&pursuit)break;
            }
            return Math.Min(1.35f,rate);
        }
        float CalmStressRecovery()
        {
            // Shelter provides comfort without reading the positions of unseen
            // enemies. A closed door or actual rest makes perceived calm more
            // reassuring; hidden danger is still handled by ordinary gameplay.
            if(stressResting)return 1.05f;
            bool secure=Home&&!Open||inside!=null&&inside.Find(Fixture.Door)?.Solid==true;
            return secure?.72f:RainCover?.46f:.27f;
        }
        void ThreatStressClock(float amount,float healthAtStart)
        {
            if(amount<=0)return;
            if(stressLastHealth<0)stressLastHealth=healthAtStart;
            float harm=Math.Max(0,stressLastHealth-health);stressLastHealth=health;
            if(health<=0)return;
            float rate=PerceivedThreatRate(out bool pursuit);
            if(rate>0)
            {
                playerStress=ValidPercent(playerStress+rate*amount);
                stressPursuitMinutes=pursuit?StressHold:Math.Max(0,stressPursuitMinutes-amount);
            }
            else
            {
                // Remember only an actually perceived recent pursuit or
                // accepted bite. Behind cover, known fear can linger, but
                // no invisible enemy ever causes further threat stress.
                float hold=Math.Min(amount,stressPursuitMinutes);
                stressPursuitMinutes=Math.Max(0,stressPursuitMinutes-hold);
                playerStress=ValidPercent(playerStress-hold*.10f-(amount-hold)*CalmStressRecovery());
            }
            // Actual health loss from fire, crashes, exhaustion, etc. is
            // independent of unseen infected. Accepted bites register their
            // own immediate response and update this baseline, not twice.
            if(harm>0)playerStress=ValidPercent(playerStress+Math.Min(12,harm*.58f));
        }
        void StressFromActualWound(float woundAmount)
        {
            playerStress=ValidPercent(playerStress+Math.Min(13,5+Math.Max(0,woundAmount)*.20f));
            stressPursuitMinutes=StressHold;
            stressLastHealth=health;
        }
        void AdvanceStressRest(float minutesPassed)
        {
            bool before=stressResting;stressResting=true;
            try{Advance(minutesPassed);}finally{stressResting=before;}
        }
        internal void RestoreThreatStress()
        {
            playerStress=ValidPercent(playerStress);
            stressPursuitMinutes=float.IsNaN(stressPursuitMinutes)?0:Math.Max(0,Math.Min(StressHold,stressPursuitMinutes));
            stressLastHealth=health;stressResting=false;
        }
    }
}
