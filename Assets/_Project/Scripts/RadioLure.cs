using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const float RadioLureMinutes=31.2f;
        const float RadioPulseMinutes=7.2f,RadioPulseRadius=12.8f;
        public int radioLureId;
        public float radioLureUntil,radioLureNext;
        // Ordinary decorative receivers only. Named mission receivers, alarms
        // and the wind chime retain their own complete interaction paths.
        public bool BatteryRadio(Fitting o)=>o!=null&&o.house!=null&&o.kind==Fixture.Radio&&
            o.label==null&&!o.state.broken&&!o.state.removed;
        Fitting LureFixture()=>radioLureId==0?null:ByKey(radioLureId/100)?.items.Find(o=>o.id==radioLureId);
        public bool RadioLureActive(Fitting o)=>BatteryRadio(o)&&!o.state.on&&o.id==radioLureId&&radioLureUntil>MealNow;
        bool LureReachable(Fitting o)=>BatteryRadio(o)&&ByKey(o.house.id)?.items.Contains(o)==true&&
            health>0&&driver==0&&boarding==0&&!HandsBusy&&level==o.house.Level&&
            Range(o.X,o.Z)<=2&&o.house.Contains(X,Z)&&o.house.Sight(X,Z,o.X,o.Z);
        void ClearRadioLure(){radioLureId=0;radioLureUntil=radioLureNext=0;}
        void ExpireRadioLure()
        {
            if(radioLureId!=0&&!RadioLureActive(LureFixture()))ClearRadioLure();
        }
        void StartRadioLure(Fitting o)
        {
            if(!LureReachable(o)||o.state.on){Tell("Approach an idle radio");return;}
            ExpireRadioLure();
            if(radioLureId!=0){Tell("Another battery lure is active");return;}
            if(!bag.Take(Item.Cell)){Tell("Need a battery for the lure");return;}
            radioLureId=o.id;radioLureUntil=MealNow+RadioLureMinutes;radioLureNext=MealNow+1.2f;
            Tell("Battery lure running • move away quietly");
        }
        void StopRadioLure(Fitting o)
        {
            if(!LureReachable(o)||!RadioLureActive(o))return;
            ClearRadioLure();Tell("Battery lure stopped");
        }
        void TickRadioLure()
        {
            if(radioLureId==0)return;
            ExpireRadioLure();
            if(radioLureId==0||MealNow<radioLureNext)return;
            var o=LureFixture();
            // Never use the player's current-floor acoustic geometry for an
            // unloaded floor. Missed pulses are not replayed when returning.
            radioLureNext=MealNow+RadioPulseMinutes;
            if(o.house.Level!=level||Range(o.X,o.Z)>22)return;
            Noise(o.X,o.Z,RadioPulseRadius,"interference");
        }
        void RestoreRadioLure()
        {
            if(radioLureId<=0||!RadioLureActive(LureFixture())||
                !(radioLureUntil>MealNow&&radioLureUntil<=MealNow+RadioLureMinutes+.01f&&
                  radioLureNext>=MealNow-RadioLureMinutes&&radioLureNext<=radioLureUntil+RadioPulseMinutes+.01f))
            {ClearRadioLure();return;}
            // Loading does not produce an extra immediate cue/refund.
            if(radioLureNext<MealNow)radioLureNext=MealNow+RadioPulseMinutes;
        }
    }
}
