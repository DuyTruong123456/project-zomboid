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
