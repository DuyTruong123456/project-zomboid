using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        public const float WatchDuration=3;
        [NonSerialized] float watchSeconds;
        [NonSerialized] int watchRoute=-1;
        public float WatchProgress=>ActiveFieldLead==ReconLead&&!FieldLeadReady?Math.Min(1,watchSeconds/WatchDuration):0;
        void ResetWatch(){watchSeconds=0;watchRoute=-1;}
        bool WatchDestination(out float x,out float z)
        {
            // An expected road crossing, not a live omniscient enemy marker.
            x=z=0;float best=float.MaxValue;
            foreach(var route in NightProcession.Routes)
            {
                var p=route.Point((route.start+route.end)*.5f);
                float gap=Range(p.x,p.z);
                if(gap<best){best=gap;x=p.x;z=p.z;}
            }
            return best<float.MaxValue;
        }
        void WatchTick(float dt,bool crouch,float movement)
        {
            if(ActiveFieldLead!=ReconLead||FieldLeadReady||level!=0||driver!=0||boarding!=0||climb>0||
               !crouch||movement>.12f||Math.Abs(vx)+Math.Abs(vz)>.2f||flashlight||Combat||
               health<=0||damageFlash>.02f||grab>0||weaponDelay>0||ForestBusy||searching!=null||inside!=null)
            {ResetWatch();return;}
            int route=-1;
            for(int i=0;i<NightProcession.Routes.Length;i++)
            {
                var r=NightProcession.Routes[i];int count=0;
                foreach(var e in enemies)
                {
                    if(!r.Contains(e.id)||e.hp<=0||e.level!=0||e.intent==Intent.Hunt||e.intent==Intent.Dead)continue;
                    float gap=Range(e.x,e.z);
                    if(gap<4.6f||gap>13||!VisibleAt(e.x,e.z)||!Clear(X,Z,e.x,e.z))continue;
                    if(++count>=2)break;
                }
                if(count>=2){route=i;break;}
            }
            if(route<0){ResetWatch();return;}
            if(watchRoute!=route){watchRoute=route;watchSeconds=0;}
            watchSeconds+=dt;
            if(watchSeconds<WatchDuration)return;
            fieldLeadStep=FieldEnd(ReconLead);ResetWatch();Milestone("Night watch report ready • Return to shelter");
        }
    }
}

