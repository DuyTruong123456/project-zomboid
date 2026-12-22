using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class InfectedVoiceChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Infected voices: "+why);}
        public static Expedition Road(out Infected e,float z=15)
        {
            var g=new Expedition{X=8,Z=10,CameraX=8,CameraZ=10,Open=true,minutes=600,scares=false,silence=999};
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();e=new Infected(9939,8,z);g.enemies.Add(e);
            Need(!g.obstacles.Exists(b=>b.Overlaps(8,z))&&g.Clear(g.X,g.Z,8,z),"actual clear authored road");
            return g;
        }
        static void Collect(Expedition g,InfectedVocalDirector d,HashSet<InfectedVocal> cues,bool crouch,int frames)
        {
            for(int i=0;i<frames;i++)
            {
                g.Think(.05f,crouch);
                foreach(var v in d.Tick(g,.05f,true))
                {
                    var e=g.enemies.Find(a=>a.id==v.Id);
                    Need(e!=null&&v.X==e.x&&v.Z==e.z&&v.Pitch>0&&v.Gain>0&&v.Take is >=1 and <=3,"actual actor position/identity and audible profile");
                    cues.Add(v.Cue);
                }
            }
        }
        public static void Captions()
        {
            var c=new InfectedCaptionState();
            InfectedVoice V(InfectedVocal cue,int priority,float gain)=>new(1,cue,1,priority,100,500,1,1,gain);
            c.Accepted(V(InfectedVocal.Idle,1,.01f));Need(c.Label=="","inaudible cue is silent");
            c.Accepted(V(InfectedVocal.Shamble,3,.3f));Need(c.Label=="Dragging footstep","real accepted sound label");
            c.Accepted(V(InfectedVocal.Attack,8,.7f));Need(c.Label=="Sharp snarl","urgent cue takes priority");
            c.Accepted(V(InfectedVocal.Idle,1,.9f));Need(c.Label=="Sharp snarl","crowd low-priority cue cannot overwrite urgent sound");
            c.Tick(2,true);Need(c.Label=="","finite expiration");
            c.Accepted(V(InfectedVocal.Caller,7,.5f));c.Tick(.01f,false);Need(c.Label=="","pause clears caption");
            var g=Road(out var e,12);var d=new InfectedVocalDirector();e.injury=Affliction.Ambush;
            for(int i=0;i<15;i++)foreach(var v in d.Tick(g,.1f,true))c.Accepted(v);
            Need(c.Label=="","actual hidden actors cannot produce captions");
            e.injury=Affliction.Normal;e.level=Parcel.PoliceFloor;
            for(int i=0;i<15;i++)foreach(var v in d.Tick(g,.1f,true))c.Accepted(v);
            Need(c.Label=="","actual separate floor cannot produce captions");
            Console.WriteLine("Infected captions: accepted audible only, bounded priority and duration, real hidden/floor exclusion, pause clear passed");
        }
        public static Expedition SurfaceRun(out Infected e,bool wet)
        {
            var g=FootstepSurfaceChecks.At(wet?-90:8,wet?49:10,wet?450:600);
            e=new Infected(9934,g.X+ (wet?4:0),g.Z+(wet?0:5)){intent=Intent.Hunt,memory=30,tx=g.X,tz=g.Z};
            g.enemies.Add(e);return g;
        }
        public static void SurfaceContacts()
        {
            foreach(bool wet in new[]{false,true})
            {
                var g=SurfaceRun(out var e,wet);var d=new InfectedVocalDirector();bool found=false;int heard=0;
                g.Sound=(key,x,z)=>{if(key.StartsWith("step"))heard++;};
                for(int i=0;i<90&&!found;i++)
                {
                    g.Think(.05f,false);
                    foreach(var v in d.Tick(g,.05f,true))
                    {
                        if(v.Cue!=InfectedVocal.Shamble)continue;
                        Need(v.Ground==(wet?FootGround.WetGrass:FootGround.Pavement)&&v.X==e.x&&v.Z==e.z,"actual moving individual ground and positional cue");found=true;
                    }
                }
                Need(found&&heard==0,"surface contact stays within presentation without new AI noise");
            }
            Console.WriteLine("Infected surface contacts: actual dry road and wet grass shamble, original individual source and no gameplay noise passed");
        }
        public static Expedition FeedingRun(out Infected e)
        {
            // Real previously authored scene, actual AI feeding transition.
            var g=AftermathChecks.Scene(out e,out var body);
            g.Think(.05f,true);Need(e.Feeding,"actual local feeding encounter before vocal check");
            float fx=body.TorsoX-e.x,fz=body.TorsoZ-e.z,dist=(float)Math.Sqrt(fx*fx+fz*fz),angle=(float)Math.Atan2(-fz,-fx);
            bool placed=false;
            for(int j=0;j<8&&!placed;j++)
            {
                float a=angle+(j%2==0?1:-1)*(j/2)*.20f,range=5.45f;
                g.X=g.CameraX=e.x+range*(float)Math.Cos(a);g.Z=g.CameraZ=e.z+range*(float)Math.Sin(a);
                g.Refresh(true);g.Travel(0);g.Plant();
                placed=!g.obstacles.Exists(o=>o.Overlaps(g.X,g.Z))&&g.Clear(g.X,g.Z,e.x,e.z)&&
                    g.InfectedVoiceGain(e,InfectedVocalDirector.HearingRadius(InfectedVocal.Feeding),out _)>.025f;
            }
            Need(placed,"actual audible safe behind-feeder viewpoint");
            g.Think(.05f,true);Need(e.Feeding,"sneaking observer behind actual feeder does not interrupt");
            return g;
        }
        public static void FeedingStatus()
        {
            var g=FeedingRun(out var e);var d=new InfectedVocalDirector();var cues=new HashSet<InfectedVocal>();
            int gameplayNoise=0;g.Sound=(a,x,z)=>gameplayNoise++;
            Collect(g,d,cues,true,10);
            Need(cues.Contains(InfectedVocal.Feeding)&&!cues.Contains(InfectedVocal.Idle)&&e.Feeding&&gameplayNoise==0,
                "actual feeding status emits a presentation-only individual sound, not generic idle or AI noise");
            g.Noise(e.x+1,e.z,8,"clatter");Need(!e.Feeding,"real accepted outside cue interrupts feeding");
            cues.Clear();Collect(g,d,cues,true,10);Need(!cues.Contains(InfectedVocal.Feeding),"interrupted actor ceases feeding sound");
            g=FeedingRun(out e);g.difficulty=Expedition.BabyDifficulty;d.Reset();cues.Clear();Collect(g,d,cues,true,10);
            Need(!e.Feeding&&!cues.Contains(InfectedVocal.Feeding),"actual Baby passive actor never feeding-vocalizes");
            Console.WriteLine("Infected feeding audio: actual finite body encounter, quiet individual positional cue, no gameplay noise, real interruption and Baby silence passed");
        }
        public static void Run()
        {
            FeedingStatus();
            Captions();SurfaceContacts();
            var g=Road(out var e,16);var d=new InfectedVocalDirector();var cues=new HashSet<InfectedVocal>();
            Collect(g,d,cues,true,160);
            Need(cues.Contains(InfectedVocal.Idle)&&!cues.Contains(InfectedVocal.Pursuit)&&e.intent!=Intent.Hunt,"idle non-pursuing actor has its own quiet cadence");
            g=Road(out e);d.Reset();cues.Clear();
            Collect(g,d,cues,false,150);
            Need(cues.Contains(InfectedVocal.Noticed)&&cues.Contains(InfectedVocal.Pursuit)&&cues.Contains(InfectedVocal.Shamble)&&cues.Contains(InfectedVocal.Attack),"real sight, physical approach, chase and attack each have distinct sound");
            g=Road(out e,11.2f);d.Reset();e.hp=180;d.Tick(g,.05f,true);
            int hp=e.hp;g.Attack(false,0,1);Need(e.hp<hp&&e.hp>0,"actual nonfatal hit");
            cues.Clear();foreach(var v in d.Tick(g,.05f,true))cues.Add(v.Cue);
            Need(cues.Contains(InfectedVocal.Hurt),"actual loss of health generates individual hurt cue");
            e.hp=1;g.weaponDelay=0;g.Energy=1;g.Attack(false,0,1);
            Need(e.hp<=0,"actual collapse from game combat");
            cues.Clear();foreach(var v in d.Tick(g,.05f,true))cues.Add(v.Cue);
            Need(cues.Contains(InfectedVocal.Collapse),"actual living to dead transition emits collapse");
            Need(d.Tick(g,.1f,true).Count==0,"dead actor does not repeat sound");
            d.Reset();Need(d.Tick(g,.1f,true).Count==0,"preexisting corpse stays silent");
            g=CallerRelayChecks.ResidentRoad(out var caller,out var ally);d.Reset();cues.Clear();
            Collect(g,d,cues,true,30);Need(cues.Contains(InfectedVocal.Caller),"actual Caller vocalized from visible resident cue");
            g=Road(out e,14);e.variant=InfectedVariant.Listener;g.Noise(8,20,6,"step");d.Reset();cues.Clear();
            Collect(g,d,cues,true,4);Need(e.ListeningForCue&&cues.Contains(InfectedVocal.Listen),"actual Listener initial listening state quiet cue");
            g=CallerRelayChecks.PoliceCall(out caller,out ally);g.X=caller.x;g.Z=caller.z;
            Need(g.InfectedVoiceGain(ally,6.8f,out _)<=.025f&&g.InfectedVoiceGain(ally,14.5f,out _)>0,"actual Police two-wall quiet attenuation but louder caller audible");
            g=Road(out e,12);d.Reset();e.injury=Affliction.Ambush;for(int i=0;i<40;i++)Need(d.Tick(g,.1f,true).Count==0,"hidden actor never vocalized");
            e.injury=Affliction.Normal;e.level=Parcel.PoliceFloor;
            for(int i=0;i<40;i++)Need(d.Tick(g,.1f,true).Count==0,"unconnected other-floor actor silent");
            e.level=0;e.zooAnimal=1;for(int i=0;i<40;i++)Need(d.Tick(g,.1f,true).Count==0,"ordinary wildlife never uses infected vocals");
            g=Road(out e);d.Reset();g.enemies.Clear();
            var ids=new HashSet<float>();for(int i=0;i<80;i++)
            {
                var z=new Infected(90000+i,8+(i%5)*.35f,12+(i%11)*.2f){intent=Intent.Hunt};
                g.enemies.Add(z);ids.Add(InfectedVoiceIdentity.Pitch(z.id));
            }
            int starts=0;for(int i=0;i<20;i++)
            {
                var played=d.Tick(g,.05f,true);Need(played.Count<=InfectedVocalDirector.MaxStarts&&d.Tracked<=InfectedVocalDirector.MaxTracked,"bounded concurrent candidate count and per-frame starts");
                starts+=played.Count;
            }
            Need(starts<=10&&ids.Count>=70,"bounded rate even in horde, stable diverse pitches");
            Need(d.Tick(g,.1f,false).Count==0&&d.Tracked==0,"pause/attach reset and silence");
            Console.WriteLine("Infected voices: real idle/alert/approach/chase/attack/hurt/collapse and special states, actual source/occlusion, stable identities, silent hidden/floor/wildlife, horde rate and pause passed");
        }
    }
}
