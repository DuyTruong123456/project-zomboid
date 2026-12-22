using System;
using System.Collections.Generic;
namespace Greywood
{
    public enum InfectedVocal { Idle, Noticed, Pursuit, Attack, Hurt, Collapse, Listen, Caller, Shamble, Feeding }
    public readonly struct InfectedVoice
    {
        public readonly int Id,Take,Priority;
        public readonly InfectedVocal Cue;
        public readonly FootGround Ground;
        public readonly float X,Z,Y,Pitch,Gain;
        public InfectedVoice(int id,InfectedVocal cue,int take,int priority,float x,float z,float y,float pitch,float gain,FootGround ground=FootGround.Pavement)
        {Id=id;Cue=cue;Take=take;Priority=priority;X=x;Z=z;Y=y;Pitch=pitch;Gain=gain;Ground=ground;}
        public string Family=>Cue.ToString().ToLowerInvariant();
    }
    // Optional accessibility caption for a real accepted sound. It contains
    // no exact distance, count, position, unseen intent or hidden actor data.
    public sealed class InfectedCaptionState
    {
        public const float MinimumGain=.12f,DisplaySeconds=1.7f;
        float remaining;int priority;
        public string Label{get;private set;}="";
        public static string SoundLabel(InfectedVocal cue)=>cue switch {
            InfectedVocal.Idle=>"Low moan",InfectedVocal.Noticed=>"Agitated rasp",
            InfectedVocal.Pursuit=>"Rough growl",InfectedVocal.Attack=>"Sharp snarl",
            InfectedVocal.Hurt=>"Harsh groan",InfectedVocal.Collapse=>"Heavy thud",
            InfectedVocal.Listen=>"Quiet raspy breath",InfectedVocal.Caller=>"Piercing infected cry",
            InfectedVocal.Feeding=>"Low rasping rustle",
            _=>"Dragging footstep"};
        public void Clear(){Label="";priority=0;remaining=0;}
        public void Tick(float dt,bool active)
        {
            if(!active){Clear();return;}
            if(dt>0)remaining=Math.Max(0,remaining-dt);
            if(remaining<=0)Clear();
        }
        public void Accepted(InfectedVoice cue)
        {
            if(cue.Gain<MinimumGain||float.IsNaN(cue.Gain)||remaining>0&&cue.Priority<priority)return;
            Label=SoundLabel(cue.Cue);priority=cue.Priority;remaining=DisplaySeconds;
        }
    }
    public static class InfectedVoiceIdentity
    {
        static uint Hash(int id,int salt)
        {
            unchecked{uint x=(uint)(id^salt)+0x9e3779b9u;x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;return x^(x>>16);}
        }
        public static float Unit(int id,int salt)=>(Hash(id,salt)&65535)/65535f;
        public static float Pitch(int id)=>.79f+Unit(id,0x173dfac5)*.43f;
        public static int Take(int id,InfectedVocal cue,int sequence)
            =>1+(int)((Hash(id,0x17cd8a31+(int)cue*961)+(uint)(sequence/2))%3);
        public static float Cadence(int id)=>.82f+Unit(id,0x34c98725)*.36f;
    }
    // Presentation-only, no writes to Infected/Expedition and no gameplay Noise.
    // Bounded nearby memory, rate and request budget independent of frame rate.
    public sealed class InfectedVocalDirector
    {
        public const int MaxTracked=24,MaxStarts=3,MaxLiveVoices=6;
        public const float MaxRange=15;
        sealed class Memory
        {
            public float x,z,nextVocal,nextStep,cooldown;
            public int hp,sequence;
            public Intent intent;
            public bool attack,listen,caller,feeding;
        }
        readonly Dictionary<int,Memory> memory=new();
        readonly List<Infected> nearby=new(MaxTracked);
        readonly List<int> expired=new(MaxTracked);
        readonly List<InfectedVoice> pending=new(MaxTracked);
        readonly List<InfectedVoice> ready=new(MaxStarts);
        float clock,tokens=3;
        public int Tracked=>memory.Count;
        public void Reset(){memory.Clear();nearby.Clear();expired.Clear();pending.Clear();ready.Clear();clock=0;tokens=3;}
        static bool Alert(Intent i)=>i is Intent.Hunt or Intent.Investigate or Intent.Search;
        public static float HearingRadius(InfectedVocal cue)=>cue switch {
            InfectedVocal.Idle=>6.8f,InfectedVocal.Noticed=>11,InfectedVocal.Pursuit=>12,
            InfectedVocal.Attack=>10,InfectedVocal.Hurt=>9,InfectedVocal.Collapse=>8,
            InfectedVocal.Listen=>4.5f,InfectedVocal.Caller=>14.5f,InfectedVocal.Feeding=>7f,_=>7.8f};
        public static float Strength(InfectedVocal cue)=>cue switch {
            InfectedVocal.Idle=>.38f,InfectedVocal.Noticed=>.80f,InfectedVocal.Pursuit=>.74f,
            InfectedVocal.Attack=>.95f,InfectedVocal.Hurt=>.83f,InfectedVocal.Collapse=>.72f,
            InfectedVocal.Listen=>.24f,InfectedVocal.Caller=>.93f,InfectedVocal.Feeding=>.43f,_=>.38f};
        static int Priority(InfectedVocal cue)=>cue switch {
            InfectedVocal.Collapse=>9,InfectedVocal.Attack=>8,InfectedVocal.Hurt=>8,
            InfectedVocal.Caller=>7,InfectedVocal.Noticed=>6,InfectedVocal.Pursuit=>5,
            InfectedVocal.Shamble=>3,InfectedVocal.Listen=>2,InfectedVocal.Feeding=>2,_=>1};
        void Request(Expedition run,Infected e,Memory m,InfectedVocal cue)
        {
            float gain=run.InfectedVoiceGain(e,HearingRadius(cue),out float y);
            if(gain<=.025f)return;
            int seq=m.sequence++;
            float pitch=InfectedVoiceIdentity.Pitch(e.id)*(cue==InfectedVocal.Pursuit?1.05f:cue==InfectedVocal.Collapse?.91f:1);
            pending.Add(new InfectedVoice(e.id,cue,InfectedVoiceIdentity.Take(e.id,cue,seq),Priority(cue),e.x,e.z,y,pitch,gain*Strength(cue),cue==InfectedVocal.Shamble?run.InfectedFootGround(e):FootGround.Pavement));
        }
        public IReadOnlyList<InfectedVoice> Tick(Expedition run,float dt,bool active)
        {
            ready.Clear();pending.Clear();nearby.Clear();
            if(!active||run==null||run.health<=0){Reset();return ready;}
            if(!(dt>0))return ready;
            dt=Math.Min(.1f,dt);clock+=dt;tokens=Math.Min(3,tokens+dt*7);
            // Only nearby, actual living or just-transitioned audible infected.
            // Nearest 24 are selected even in a 500-actor county.
            foreach(var e in run.enemies)
            {
                if(e.zooAnimal!=0||e.Hidden||e.hp<=0&&!memory.ContainsKey(e.id)||
                   e.level!=run.level&&!run.SeeStairAgent(e.stair))continue;
                float gap=run.Range(e.x,e.z);
                if(gap>MaxRange)continue;
                int i=nearby.Count;
                while(i>0&&run.Range(nearby[i-1].x,nearby[i-1].z)>gap)i--;
                if(i>=MaxTracked)continue;
                if(nearby.Count==MaxTracked)nearby.RemoveAt(MaxTracked-1);
                nearby.Insert(i,e);
            }
            // Prune before admitting new actors, keeping hard 24-state limit.
            expired.Clear();
            foreach(var kv in memory)
            {
                bool found=false;foreach(var actor in nearby)if(actor.id==kv.Key){found=true;break;}
                if(!found)expired.Add(kv.Key);
            }
            foreach(int id in expired)memory.Remove(id);
            foreach(var e in nearby)
            {
                if(!memory.TryGetValue(e.id,out var m))
                {
                    if(e.hp<=0)continue;
                    m=new Memory{x=e.x,z=e.z,hp=e.hp,intent=Intent.Idle,
                        nextVocal=clock+.15f+InfectedVoiceIdentity.Unit(e.id,0x527aa419)*2.4f,
                        nextStep=clock+.2f+InfectedVoiceIdentity.Unit(e.id,0x47c98761)*.5f};
                    memory[e.id]=m;
                }
                float moved=Expedition.Distance(m.x,m.z,e.x,e.z);
                bool moving=moved>.012f&&moved<1.5f;
                bool attack=e.wind>0||e.breachSwing>0||e.intent==Intent.Hunt&&e.quarry!=0&&e.quarry!=-1&&e.cooldown>=1.54f&&e.cooldown>m.cooldown+.25f;
                bool listen=e.ListeningForCue||e.listenTime>0,caller=e.Calling;
                bool feeding=e.Feeding&&!run.BabyMode&&!Alert(e.intent)&&!attack&&!caller&&!listen;
                bool hurt=e.hp<m.hp&&e.hp>0,collapsed=e.hp<=0&&m.hp>0;
                float cadence=InfectedVoiceIdentity.Cadence(e.id);
                if(collapsed)Request(run,e,m,InfectedVocal.Collapse);
                else if(e.hp>0)
                {
                    if(hurt){Request(run,e,m,InfectedVocal.Hurt);m.nextVocal=clock+1.0f;}
                    else if(caller&&!m.caller){Request(run,e,m,InfectedVocal.Caller);m.nextVocal=clock+2;}
                    else if(attack&&!m.attack){Request(run,e,m,InfectedVocal.Attack);m.nextVocal=clock+.8f;}
                    else if(listen&&!m.listen){Request(run,e,m,InfectedVocal.Listen);m.nextVocal=clock+1.4f;}
                    else if(!caller&&!attack&&!listen&&Alert(e.intent)&&(!Alert(m.intent)||e.intent==Intent.Hunt&&m.intent!=Intent.Hunt))
                    {Request(run,e,m,InfectedVocal.Noticed);m.nextVocal=clock+1.3f*cadence;}
                    else if(feeding&&(!m.feeding||clock>=m.nextVocal))
                    {
                        Request(run,e,m,InfectedVocal.Feeding);m.nextVocal=clock+2.4f*cadence;
                    }
                    else if(!feeding&&!caller&&!attack&&!listen&&clock>=m.nextVocal)
                    {
                        InfectedVocal cue=e.intent==Intent.Hunt?InfectedVocal.Pursuit:Alert(e.intent)?InfectedVocal.Noticed:InfectedVocal.Idle;
                        if(e.intent!=Intent.Hunt||moving)Request(run,e,m,cue);
                        m.nextVocal=clock+(cue==InfectedVocal.Pursuit?1.9f:cue==InfectedVocal.Noticed?3.8f:5.6f)*cadence;
                    }
                    else if(moving&&!feeding&&!caller&&!attack&&!listen&&e.prone<=0&&e.stagger<=0&&clock>=m.nextStep)
                    {
                        Request(run,e,m,InfectedVocal.Shamble);
                        m.nextStep=clock+(e.intent==Intent.Hunt?.52f:.94f)*cadence;
                    }
                }
                m.x=e.x;m.z=e.z;m.hp=e.hp;m.intent=e.intent;m.attack=attack;m.listen=listen;m.caller=caller;m.feeding=feeding;m.cooldown=e.cooldown;
            }
            pending.Sort((a,b)=>{int p=b.Priority.CompareTo(a.Priority);return p!=0?p:b.Gain.CompareTo(a.Gain);});
            foreach(var cue in pending)
            {
                if(ready.Count>=MaxStarts||tokens<1)break;
                ready.Add(cue);tokens-=1;
            }
            return ready;
        }
    }
    public sealed partial class Expedition
    {
        internal float InfectedVoiceGain(Infected e,float radius,out float y)
        {
            y=1;
            if(e.Hidden||e.zooAnimal!=0||radius<=0)return 0;
            bool flight=e.stair.InFlight&&SeeStairAgent(e.stair);
            if(e.level!=level&&!flight)return 0;
            if(flight)
            {
                float observer=WalkingStairs?StairHeight:inside?.Elevation??0;
                y=1+AgentStairHeight(e.stair)-observer;
            }
            float distance=(float)Math.Sqrt(Range(e.x,e.z)*Range(e.x,e.z)+(y-1)*(y-1));
            int layers=e.level==level?SoundLayers(e,X,Z,out _):1;
            float wall=layers==0?1:layers==1?.48f:.20f;
            float limit=radius*(layers==0?1:layers==1?.65f:.35f);
            if(Raining&&(!SoundRoofed(X,Z,level)||!SoundRoofed(e.x,e.z,e.level))){limit*=.87f;wall*=.84f;}
            if(distance>=limit)return 0;
            return wall*(.30f+.70f*(1-distance/limit));
        }
    }
}
