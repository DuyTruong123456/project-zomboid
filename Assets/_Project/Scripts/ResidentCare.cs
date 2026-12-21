using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        string CareReason(Resident p)
        {
            if(p.bleedRate>0 || p.woundSeverity>=50 || p.hp<30)return "Awaiting medical care";
            if(p.thirst>=83)return "Needs clean water";
            if(p.hunger>=83)return "Needs food";
            if(p.resting || p.fatigue>=85)return "Recovery break";
            if(p.morale<15)return "Low morale • taking a break";
            return null;
        }

        bool ShelteredRest(Resident p)
        {
            if(Current==camp?Math.Abs(p.x)<3.75f&&Math.Abs(p.z)<3.75f:Current.house.Contains(p.x,p.z))return true;
            foreach(var site in Current.sites)
                if(site.kind==Facility.Bunk && site.Ready && p.Gap(site.X,site.Z)<2)return true;
            return false;
        }
        bool NearbyRest(Resident p)=>p.Gap(Current.X,Current.Z)<7 || ShelteredRest(p);

        void RestPath(Resident p,float dt,bool remote,string reason)
        {
            bool wasResting=p.activity=="Resting";
            p.activity=reason;
            if(remote)return;
            if(TryRainRest(p,dt,reason))return;
            if(TrySocialRest(p,dt,reason,wasResting))return;
            bool shelter=Current==camp;
            bool indoors=shelter?Math.Abs(p.x)<3.75f&&Math.Abs(p.z)<3.75f:Current.house.Contains(p.x,p.z);
            bool access=shelter?Open:Current.house.Find(Fixture.Door).state.open;
            // A built bunk closer to the resident is an actual rest destination.
            Installation bunk=null;float best=18;
            foreach(var site in Current.sites)
                if(site.kind==Facility.Bunk&&site.Ready&&p.Gap(site.X,site.Z)<best)
                {best=p.Gap(site.X,site.Z);bunk=site;}
            if(bunk!=null)
            {
                if(best>1.48f){p.activity=reason+" • going to bunk";Walk(p,bunk.X,bunk.Z,dt,1.23f);}
                return;
            }
            if(!indoors&&!access)
            {
                float side=p.id%2==0?1:-1;
                float x=shelter?Current.GateX+.7f:Current.GateX+side*1.15f;
                float z=shelter?Current.GateZ+side*1.25f:Current.GateZ-.65f;
                p.activity=reason+" • open entrance";
                if(p.Gap(x,z)>.72f)Walk(p,x,z,dt,.58f);
                return;
            }
            // Use stable open positions so multiple residents don't choose the same bed tile.
            float bx=Current.X,bz=Current.Z;
            float w=shelter?2.6f:Math.Min(2.6f,Current.house.w-.7f);
            float d=shelter?2.2f:Math.Min(2.2f,Current.house.d-.7f);
            for(int n=0;n<12;n++)
            {
                int i=(p.id*5+n)%12;
                float a=Current.X+w*(i%3-1)*.58f,b=Current.Z+d*((i/3%4)-1.5f)*.55f;
                if(!Free(a,b))continue;bx=a;bz=b;break;
            }
            if(p.Gap(bx,bz)>.70f){p.activity=reason+" • returning to shelter";Walk(p,bx,bz,dt,.52f);}
        }

        bool RecoverResident(Resident p,float dt,bool remote)
        {
            if(p.fatigue>=85)p.resting=true;
            if(p.fatigue<=45)p.resting=false;
            var station=TriageStation(p);
            if(station!=null)
            {
                // A medic with a manageable injury may treat themselves or the
                // highest priority patient; others wait physically by the bed.
                if(p.job!=Duty.Medic||p.bleedRate>0||p.woundSeverity>=50)
                {
                    p.activity="Seeking aid station";p.target=null;p.task=p.wait=0;p.salvageRun=0;
                    if(!remote&&p.Gap(station.X,station.Z)>2.1f){Walk(p,station.X,station.Z,dt,1.5f);return true;}
                    p.activity="Waiting for medic";
                    if(p.job==Duty.Medic&&TreatTriagePatient(p,p))PracticeDuty(p,Duty.Medic);
                    return true;
                }
            }
            string reason=CareReason(p);if(reason==null)return false;
            p.target=null;p.task=0;p.wait=0;p.salvageRun=0;
            RestPath(p,dt,remote,reason);
            return true;
        }
    }
}
