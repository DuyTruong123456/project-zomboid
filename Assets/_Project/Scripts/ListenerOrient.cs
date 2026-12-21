using System;
namespace Greywood
{
    public sealed partial class Infected
    {
        // A Listener's brief initial orientation is independent from the
        // existing post-arrival search/listen loop; both retain the old cue.
        public const float ListenerOrientMax=.64f,ListenerOrientReset=3.2f;
        public float listenerOrientTime,listenerOrientCooldown;
        public bool ListeningForCue=>variant==InfectedVariant.Listener&&listenerOrientTime>0;
        public void RestoreListenerOrient()
        {
            if(variant!=InfectedVariant.Listener||!FieldSearch||crawler)
            {listenerOrientTime=listenerOrientCooldown=0;return;}
            if(!(listenerOrientTime>=0&&listenerOrientTime<=ListenerOrientMax)||intent!=Intent.Investigate||Hidden||stair?.Active==true)listenerOrientTime=0;
            if(!(listenerOrientCooldown>=0&&listenerOrientCooldown<=ListenerOrientReset))listenerOrientCooldown=0;
        }
        public void TickListenerOrient(float dt)
        {
            if(listenerOrientTime<=0&&listenerOrientCooldown<=0)return;
            listenerOrientTime=Math.Max(0,listenerOrientTime-dt);
            listenerOrientCooldown=Math.Max(0,listenerOrientCooldown-dt);
        }
    }
    public sealed partial class Expedition
    {
        void ConsiderListenerCue(Infected e,float gap,int layers,float radius)
        {
            if(e.variant!=InfectedVariant.Listener||!e.FieldSearch||e.crawler||e.Hidden||
               e.level!=level||e.stair.Active||e.regional.Active||e.prone>0||e.wind>0||e.stagger>0)
            {e.listenerOrientTime=0;return;}
            // Obvious loud accepted cues need no hesitation; a new strong
            // sound releases an existing pause. Repeated cues never extend it.
            if(radius>=20){e.listenerOrientTime=0;return;}
            if(e.listenerOrientCooldown>0||e.intent is not (Intent.Idle or Intent.Roam)||
               gap<2.2f||layers==0&&gap<4.5f)return;
            e.listenerOrientTime=layers>0?Infected.ListenerOrientMax:.44f;
            e.listenerOrientCooldown=Infected.ListenerOrientReset;
        }
        bool PauseListenerForCue(Infected e)
        {
            if(e.listenerOrientTime<=0)return false;
            // Sight/actual resident pursuit and existing close-contact or
            // scripted passage behavior always supersede the orientation.
            if(e.variant!=InfectedVariant.Listener||!e.FieldSearch||e.intent!=Intent.Investigate||
               e.Hidden||e.stair.Active||e.wind>0||e.breachInterest>0)
            {e.listenerOrientTime=0;return false;}
            float dx=e.tx-e.x,dz=e.tz-e.z;
            if(Distance(dx,dz,0,0)>.03f)
            {
                float turn=.31f*(float)Math.Sin((Infected.ListenerOrientMax-e.listenerOrientTime)*12);
                float a=(float)Math.Cos(turn),b=(float)Math.Sin(turn);
                e.FaceCue(dx*a-dz*b,dx*b+dz*a);
            }
            return true;
        }
    }
}
