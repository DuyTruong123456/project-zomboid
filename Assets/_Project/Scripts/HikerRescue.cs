using System;
namespace Greywood
{
    public static class HikerRescue
    {
        // Append-only survivor ID. Foxglove hut has a measured free spot by the bed.
        public const int Index=9;
        public const float X=Foxglove.X-1.15f,Z=85.8f;
        public const int AidWindow=18*60;
    }
    public sealed partial class Expedition
    {
        public bool hikerSignal;
        public int hikerDeadline;
        public Resident Hiker=>camp?.people?.Count>HikerRescue.Index?camp.people[HikerRescue.Index]:null;
        public bool HikerExposed=>hikerSignal && Hiker is Resident p && p.hp>0&&!p.joined;
        public bool HikerUrgent=>HikerExposed && !Hiker.aided;
        float HikerNow=>day*1440+minutes;
        public string HikerTimeLabel=>HikerUrgent?"Urgent • approximately "+Math.Max(1,(int)Math.Ceiling((hikerDeadline-HikerNow)/60))+" hours to treat the wound":"";
        void HikerTravel()
        {
            if(hikerSignal || Hiker==null || Hiker.hp<=0 || Hiker.joined || level!=0 || Range(Foxglove.X,Foxglove.Z)>24)return;
            hikerSignal=true;hikerDeadline=(int)HikerNow+HikerRescue.AidWindow;
            LogEntry("A voice from Foxglove hut • Injured hiker needs a bandage or first-aid kit. Aid within eighteen hours.");
            Tell("Distress at Foxglove • someone needs first aid");
            // A local warning is audible but not a magically pinpointed enemy cue.
            Sound?.Invoke("knock",HikerRescue.X,HikerRescue.Z);
        }
        void HikerClock(float elapsed)
        {
            if(elapsed<=0 || !HikerUrgent)return;
            var p=Hiker;
            p.hp=Math.Max(0,p.hp-elapsed*.035f);
            if(HikerNow<hikerDeadline && p.hp>0)return;
            p.hp=0;p.seen=true;p.escort=false;
            LogEntry("Nora's distress signal fell silent. The untreated wound was fatal.");
            if(Range(Foxglove.X,Foxglove.Z)<30)Tell("The hiker did not survive");
        }
        string AidHiker(Resident p)
        {
            if(p.id!=HikerRescue.Index||p.hp<=0||p.aided)return "No treatment needed";
            bool kit=false;
            if(!bag.Take(Item.Bandage))
            {
                if(!bag.Take(Item.Kit))return "Need a bandage or first-aid kit";
                kit=true;
            }
            p.aided=true;p.hp=kit?100:Math.Min(100,p.hp+45);TreatResidentTrauma(p,kit?Item.Kit:Item.Bandage);p.morale=Math.Max(p.morale,85);RelationshipInitialHelp(p);
            GainSkill(PlayerSkill.Care,2);
            LogEntry("Nora's wound was treated. Escort her to a claimed shelter with a spare bed.");
            return "Bleeding stopped • choose a safe shelter and escort Nora";
        }
        void HikerArrived()
        {
            GainSkill(PlayerSkill.Trailcraft,3);
            LogEntry("Nora survived the trail. Her scavenging skills are available to the community.");
        }
        void RestoreHiker()
        {
            if(!hikerSignal){hikerDeadline=0;return;}
            if(hikerDeadline<=0 || hikerDeadline>HikerNow+HikerRescue.AidWindow+1)hikerDeadline=(int)HikerNow+HikerRescue.AidWindow;
        }
    }
}
