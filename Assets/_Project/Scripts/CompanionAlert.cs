using System;
namespace Greywood
{
    public sealed partial class Expedition
    {
        // Transient group conversation, not a saved event or map intelligence.
        // Only reported while actor and player can physically communicate.
        [NonSerialized] bool companionThreatSeen,companionAlerted;
        [NonSerialized] float companionAlertDelay,companionQuiet;
        [NonSerialized] Resident companionSpeaker;
        [NonSerialized] Infected companionThreatTarget;
        [NonSerialized] bool companionRequestsRetreat;
        [NonSerialized] float companionCareDelay;
        [NonSerialized] int companionCareLast;
        int PlayerCareCode()
        {
            if(bleeding>0)return 1;
            if(health<=40)return 2;
            if(thirst>=82)return 3;
            if(fatigue>=85)return 4;
            if(hunger>=85)return 5;
            if(mealUpset>=35)return 6;
            return 0;
        }
        static string PlayerCareLine(int code)=>code switch
        {
            1=>"You need to stop that bleeding",
            2=>"Let's get you somewhere safe",
            3=>"You should drink some water",
            4=>"You need a rest",
            5=>"We should find something to eat",
            6=>"Let's slow down for a while",
            _=>""
        };
        void CompanionCareAdvice(float dt)
        {
            companionCareDelay=Math.Max(0,companionCareDelay-dt);
            int code=PlayerCareCode();
            if(code==0){companionCareLast=0;return;}
            if(health<=0||driver!=0||boarding!=0||WalkingStairs||climb>0||Combat||companionThreatSeen||
                noticeTime>.1f||companionCareLast==code||companionCareDelay>0)return;
            Resident speaker=null;float nearest=4.8f;
            foreach(var p in camp.people)
            {
                float distance=p.Gap(X,Z);
                if(!FormationPresent(p)||distance>5.5f||!Clear(X,Z,p.x,p.z))continue;
                // Never suppress a real teammate's own urgent need.
                if(FieldNeedCode(p)!=0)return;
                if(p.RelationshipLevel<1||p.hp<45||p.morale<25||p.order is not (Order.Follow or Order.Avoid or Order.Regroup))continue;
                if(distance<nearest||(speaker!=null&&Math.Abs(distance-nearest)<.001f&&p.id<speaker.id))
                {nearest=distance;speaker=p;}
            }
            if(speaker==null)return;
            Tell(speaker.Name+" • "+PlayerCareLine(code));
            companionCareLast=code;companionCareDelay=30;
        }
        void BeginCompanionAlert()
        {companionThreatSeen=false;companionSpeaker=null;companionThreatTarget=null;companionRequestsRetreat=false;}
        void ConsiderCompanionAlert(Resident p,Infected target,float gap)
        {
            if(health<=0||driver!=0||!FormationPresent(p)||gap>6||target.Hidden||
               p.order is not (Order.Follow or Order.Avoid or Order.Regroup)||
               p.Gap(X,Z)>5.5f||!Clear(X,Z,p.x,p.z))return;
            // Fight's target is selected on the companion's direct sightline.
            companionThreatSeen=true;
            if(companionAlerted||companionAlertDelay>0)return;
            bool retreat=p.morale<=28&&gap<=3.6f;
            if(!retreat&&VisualClear(X,Z,target.x,target.z))return;
            if(companionSpeaker==null||retreat&&!companionRequestsRetreat)
            {companionSpeaker=p;companionThreatTarget=target;companionRequestsRetreat=retreat;}
        }
        void FinishCompanionAlert(float dt)
        {
            companionAlertDelay=Math.Max(0,companionAlertDelay-dt);
            companionQuiet=companionThreatSeen?0:Math.Min(3,companionQuiet+dt);
            if(companionQuiet>=3)companionAlerted=false;
            if(companionSpeaker==null||companionThreatTarget.hp<=0||companionAlerted||noticeTime>.1f)return;
            // Existing notices and reachable teammates' real needs take precedence.
            foreach(var p in camp.people)
                if(p.Active&&p.level==level&&!p.stair.Active&&!p.ride.Active&&
                   FieldNeedCode(p)!=0&&p.Gap(X,Z)<8&&Clear(X,Z,p.x,p.z))return;
            Tell(companionSpeaker.Name+" • "+(companionRequestsRetreat?"We should fall back":"Infected around the corner"));
            companionAlerted=true;companionAlertDelay=25;
        }
    }
}
