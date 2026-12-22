using System;
namespace Greywood
{
    public sealed partial class Infected
    {
        // Save the alert/search state; navigation stalls and the visual attention vector can be rebuilt.
        public float heardWeight, sweepX, sweepZ, listenTime;
        public int sweepProbe;
        // The current visible quarry: 0 none/legacy save, -1 player, -2 merchant,
        // resident id + 1. Only used while Hunting; never supplies hidden coordinates.
        public int quarry;
        public float QuarryScore(int code,float distance)
            => FieldSearch && intent==Intent.Hunt && quarry==code?distance-.75f:distance;
        public bool sweeping;
        [NonSerialized] public float attentionX,attentionZ,searchStall;
        public bool FieldSearch=>zooAnimal==0 && raidHome==0 && raidAssignment==0 && id<20000;
        public void ResetSweep()
        {
            sweeping=false;sweepProbe=0;listenTime=0;searchStall=0;
        }
        public void CheckSearchSave()
        {
            EnsureGaze();
            if(!FieldSearch || intent!=Intent.Hunt || quarry< -2 || quarry>Resident.Names.Length)quarry=0;
            if(!(heardWeight>=0 && heardWeight<=80))heardWeight=0;
            if(!FieldSearch || intent!=Intent.Search || (uint)sweepProbe>4 ||
               !(Math.Abs(sweepX)<=County.Edge && Math.Abs(sweepZ)<=County.Edge) ||
               !(listenTime>=0 && listenTime<=1.5f))ResetSweep();
        }
    }

    public sealed partial class Expedition
    {
        void HearCue(Infected e,float x,float z,float radius)
        {
            if(HearWildlife(e,x,z,radius)||BabyPassive(e)||e.hp<=0 || e.intent==Intent.Hunt)return;
            if(MireInWater(e)&&PondWet(x,z))radius=Math.Min(34,radius*1.20f);
            if(e.variant==InfectedVariant.Listener && e.level==level)radius=Math.Min(34,radius*1.55f);
            float gap=Distance(x,z,e.x,e.z);
            if(gap>radius)return;
            float limit=radius;
            if(e.level!=level)limit=Math.Min(limit,radius*.4f);
            float nearWall=float.PositiveInfinity;
            int layers=e.FieldSearch && e.level==level?SoundLayers(e,x,z,out nearWall):Clear(x,z,e.x,e.z)?0:1;
            if(layers>0)limit=Math.Min(limit,radius*(layers==2?.31f:.52f));
            if(e.FieldSearch && radius<8 && MaskedByRain(e,x,z))limit*=.77f;
            if(gap>limit)return;
            if(passageNoise&&struckPassage?.id==e.breachTarget&&e.breachInterest>0)return;
            e.breachTarget=0;e.breachInterest=0;
            e.EndFeeding();
            QueueHeardStair(e,x,z,radius);
            if(!e.FieldSearch)
            {
                e.tx=x;e.tz=z;e.memory=5;e.intent=Intent.Investigate;e.pathDelay=0;return;
            }
            float weight=Math.Min(80,limit/(1+.43f*gap));
            if((e.intent==Intent.Investigate || e.intent==Intent.Search) && weight<e.heardWeight*e.AcceptedCueThreshold)return;
            ConsiderListenerCue(e,gap,layers,radius);
            e.heardWeight=weight;e.ResetSweep();e.FaceCue(x-e.x,z-e.z);
            if(layers==2 && radius<16 && e.level==level)MuffledCueTarget(e,x,z,nearWall,out e.tx,out e.tz);
            else {e.tx=x;e.tz=z;}
            e.memory=e.ObservedMemory(Math.Max(3.8f,Math.Min(8.8f,3.7f+gap*.18f+radius*.09f)));
            e.intent=Intent.Investigate;e.pathDelay=0;
        }
        void StartFieldSweep(Infected e)
        {
            e.intent=Intent.Search;e.sweeping=true;e.sweepProbe=0;
            e.sweepX=e.tx;e.sweepZ=e.tz;e.listenTime=0;
        }
        // A short, deterministic scan around a cue or last sighting. Each probe must have a
        // walkable line from the infected's position, so no repeated grid search for the sweep itself.
        bool FollowFieldSweep(Infected e,float dt)
        {
            if(!e.FieldSearch || e.intent!=Intent.Search || !e.sweeping)return false;
            if(e.listenTime>0)
            {
                e.listenTime=Math.Max(0,e.listenTime-dt);
                float turn=e.id*.73f+e.listenTime*4.8f+e.sweepProbe*1.37f;
                e.attentionX=(float)Math.Cos(turn);e.attentionZ=(float)Math.Sin(turn);e.FaceCue(e.attentionX,e.attentionZ);
                if(e.listenTime>0)return true;
                for(int n=0;n<10 && e.sweepProbe<3;n++)
                {
                    float angle=e.id*2.39996f+e.sweepProbe*2.36f+n*.737f;
                    float dist=2.05f+e.sweepProbe*.64f;
                    float x=e.sweepX+dist*(float)Math.Cos(angle),z=e.sweepZ+dist*(float)Math.Sin(angle);
                    if(Distance(x,z,e.x,e.z)<.95f || !Free(x,z) || !Clear(e.x,e.z,x,z,movement:true))continue;
                    e.sweepProbe++;e.tx=x;e.tz=z;e.pathDelay=0;e.searchStall=0;
                    return false;
                }
                e.ResetSweep();e.memory=0;e.intent=Intent.Idle;return true;
            }
            bool blocked=e.searchStall>.96f;
            if(!blocked && Distance(e.x,e.z,e.tx,e.tz)>.52f)return false;
            if(blocked && e.sweepProbe==0)
            {
                e.sweepX=e.x;e.sweepZ=e.z;
                if(e.cooldown<=0)
                {
                    if(!Open && Distance(e.x,e.z,door.x,door.z)<1.5f)
                    { Sound?.Invoke("knock",door.x,door.z);e.cooldown=2.8f; }
                    else foreach(var o in local)
                    {
                        if(!o.Passage || !o.Solid || Distance(e.x,e.z,o.X,o.Z)>1.35f)continue;
                        Sound?.Invoke("knock",o.X,o.Z);e.cooldown=2.8f;break;
                    }
                }
            }
            e.searchStall=0;e.listenTime=e.sweepProbe==0?.62f:.38f;
            return true;
        }
    }
}

