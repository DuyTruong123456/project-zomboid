using System;
namespace Greywood
{
    public sealed partial class Infected
    {
        [NonSerialized] public int breachTarget;
        [NonSerialized] public float breachInterest,breachSwing;
    }
    public sealed partial class Expedition
    {
        [NonSerialized] public Fitting struckPassage;
        [NonSerialized] public float passageImpact;
        [NonSerialized] bool passageNoise;
        bool PassageAccessible(Infected e,Fitting o)
        {
            if(o==null||!o.Passage||!o.Solid||o.house==null||o.house.id==80||o.house.Level!=e.level||
                Secured(o)||Distance(e.x,e.z,o.X,o.Z)>1.63f)return false;
            var bounds=o.Bounds;
            bool vertical=bounds.w<bounds.d;
            float normal=vertical?e.x-o.X:e.z-o.Z;
            if(Math.Abs(normal)<.11f)return false;
            float x=vertical?o.X+Math.Sign(normal)*.26f:o.X+Math.Max(-.55f,Math.Min(.55f,e.x-o.X));
            float z=vertical?o.Z+Math.Max(-.55f,Math.Min(.55f,e.z-o.Z)):o.Z+Math.Sign(normal)*.26f;
            return Clear(e.x,e.z,x,z,movement:true,padding:.02f);
        }
        bool PassageBetween(Infected e,Fitting o)
        {
            var bounds=o.Bounds;bool vertical=bounds.w<bounds.d;
            float from=vertical?e.x-o.X:e.z-o.Z,to=vertical?e.tx-o.X:e.tz-o.Z;
            if(from*to>=0||Math.Abs(from-to)<.01f||Distance(e.tx,e.tz,o.X,o.Z)>9)return false;
            float t=from/(from-to);
            float across=vertical?e.z+(e.tz-e.z)*t-o.Z:e.x+(e.tx-e.x)*t-o.X;
            return Math.Abs(across)<(vertical?bounds.d:bounds.w)*.5f+.08f;
        }
        bool TryPassageSiege(Infected e)
        {
            // Feral animals, crawlers, quest-locked gates, and scripted shelter
            // raid mechanics keep their own behavior. Ordinary world doors and
            // windows can now be damaged by a sustained, audible pursuit.
            if(e.zooAnimal!=0||e.crawler||e.hp<=0||e.Hidden||e.Calling)return false;
            Fitting target=null;
            if(e.breachTarget!=0)
            {
                foreach(var o in local)if(o.id==e.breachTarget){target=o;break;}
                if(target==null||!target.Solid||Distance(e.x,e.z,target.X,target.Z)>2.8f)
                {e.breachTarget=0;e.breachInterest=0;target=null;}
                else if(e.breachInterest<=0||!PassageAccessible(e,target))return false;
            }
            if(target==null)
            {
                if(e.intent is not (Intent.Hunt or Intent.Investigate or Intent.Search)||e.memory<=0)return false;
                float best=1.64f;
                foreach(var o in local)
                {
                    if(!PassageAccessible(e,o)||!PassageBetween(e,o))continue;
                    float distance=Distance(e.x,e.z,o.X,o.Z);
                    if(distance<best){best=distance;target=o;}
                }
                if(target==null)return false;
                e.breachTarget=target.id;e.breachInterest=18;
            }
            e.intent=Intent.Investigate;e.memory=Math.Max(e.memory,Math.Min(2,e.breachInterest));
            e.FaceCue(target.X-e.x,target.Z-e.z);
            if(e.cooldown>0)return true;
            e.cooldown=e.brute?2.45f:e.runner?1.7f:2.2f;e.breachSwing=.48f;
            struckPassage=target;passageImpact=.4f;
            int damage=e.brute?22:e.runner?7:9;if(target.kind==Fixture.Window&&!target.state.boarded)damage+=7;
            var s=target.state;bool yielded=false;
            if(s.boarded)
            {
                s.barricadeIntegrity=Math.Max(0,s.barricadeIntegrity-damage);
                if(s.barricadeIntegrity==0){s.boarded=false;yielded=true;}
            }
            else
            {
                s.condition=Math.Max(0,s.condition-damage);
                if(s.condition==0){s.broken=true;s.glassCleared=false;s.open=true;s.locked=false;yielded=true;}
            }
            Changed(target);ObserveMercyRearImpact(target);
            if(yielded)
            {
                Refresh(true);passageNoise=true;
                try{Noise(target.X,target.Z,14,target.kind==Fixture.Window?"glass":"knock");}finally{passageNoise=false;}
                if(Range(target.X,target.Z)<12)Tell(ObserveMercyFrontBreach(target)?MercyBreachCue:
                    s.broken?"Infected breached "+target.Title:"Barricade torn down");
                e.pathDelay=0;
                if(!target.Solid){e.breachTarget=0;e.breachInterest=0;e.memory=Math.Max(4,e.memory);}
            }
            else
            {
                Sound?.Invoke("knock",target.X,target.Z);
                if(Range(target.X,target.Z)<6&&noticeTime<.8f)Tell(target.Title+" under attack • "+(s.boarded?s.barricadeIntegrity:s.condition)+"%");
            }
            return true;
        }
    }
}
