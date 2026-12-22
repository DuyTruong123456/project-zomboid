using System.Collections.Generic;
using UnityEngine;

namespace Greywood
{
    // Reusable mono voices. Waveforms and noise envelopes are built once at startup.
    public sealed class Soundscape
    {
        readonly Dictionary<string,AudioClip> clips=new();
        readonly AudioSource[] pool=new AudioSource[16];
        readonly AudioSource[] infectedPool=new AudioSource[InfectedVocalDirector.MaxLiveVoices];
        readonly int[] infectedPriority=new int[InfectedVocalDirector.MaxLiveVoices];
        readonly InfectedVoice[] infectedPlaying=new InfectedVoice[InfectedVocalDirector.MaxLiveVoices];
        readonly AudioClip[,] infectedClips=new AudioClip[System.Enum.GetValues(typeof(InfectedVocal)).Length,3];
        readonly AudioClip[,] infectedSurfaceClips=new AudioClip[10,3];
        readonly InfectedVocalDirector infectedDirector=new();
        readonly List<InfectedVoice> infectedStarts=new(InfectedVocalDirector.MaxStarts);
        readonly InfectedCaptionState infectedCaption=new();
        public bool InfectedCaptions;
        public string InfectedCaption=>InfectedCaptions?infectedCaption.Label:"";
        public IReadOnlyList<InfectedVoice> LastInfectedStarts=>infectedStarts;
        public AudioClip InfectedClip(InfectedVocal cue,int take)=>infectedClips[(int)cue,Mathf.Clamp(take,1,3)-1];

        public AudioClip InfectedClip(InfectedVoice cue)=>cue.Cue==InfectedVocal.Shamble&&cue.Ground!=FootGround.Pavement?
            infectedSurfaceClips[(int)cue.Ground,Mathf.Clamp(cue.Take,1,3)-1]:InfectedClip(cue.Cue,cue.Take);

        readonly AudioSource wind,rain,breath,engine,tires,fire,roof,nightLife,hum,dayLife;
        public AmbientMix Ambience{get;private set;}
        public float fireLevel;
        readonly Transform ear;
        Expedition run;
        int next;
        public float Volume=.65f,Effects=1,Ambient=1;
        public bool Spatial=true;
        public void Click()
        {
            var source=pool[next++%pool.Length];
            source.spatialBlend=0; source.volume=Volume*Effects*.26f;source.clip=clips["click"];source.Play();
        }
        public Soundscape()
        {
            ear=new GameObject("Listener").transform;
            ear.gameObject.AddComponent<AudioListener>();
            for(int i=0;i<pool.Length;i++)
            {
                var voice=new GameObject("Spatial voice").AddComponent<AudioSource>();
                voice.spatialBlend=.93f; voice.minDistance=3; voice.maxDistance=32;
                voice.rolloffMode=AudioRolloffMode.Linear; voice.dopplerLevel=0;
                pool[i]=voice;
            }
            for(int i=0;i<infectedPool.Length;i++)
            {
                var voice=new GameObject("Infected individual voice "+i).AddComponent<AudioSource>();
                voice.spatialBlend=.93f;voice.minDistance=4;voice.maxDistance=16;
                voice.rolloffMode=AudioRolloffMode.Linear;voice.dopplerLevel=0;
                voice.playOnAwake=false;voice.volume=0;infectedPool[i]=voice;
            }
            MakeInfectedClips();
            Make("alarm",1.16f,620,.05f,1);Make("pour",.8f,284,.88f,1);Make("repair",.61f,140,.63f,4);
            Make("thump",.21f,57,.29f,5);Make("starter",.74f,96,.46f,2);Make("horn",.9f,364,.04f,.8f);Make("crash",.62f,70,.93f,5);Make("stall",.5f,51,.72f,3);
            Make("draw",.31f,135,.94f,3); Make("click",.12f,705,.56f,6);
            Make("wind",4,58,.8f,0); Make("rain",4,0,1,0); Make("breath",2,90,.98f,0);
            Make("step",.13f,95,.56f,7);
            Make("stepGrass",.17f,82,.94f,8);
            Make("stepFrost",.19f,205,.96f,9);
            Make("stepMud",.21f,65,.83f,6);
            Make("stepWet",.16f,132,.82f,7);
            Make("stepIndoor",.15f,140,.46f,8);
            Make("stepBoardwalk",.19f,79,.35f,5); Make("splash",.19f,147,.92f,5); MakeInfectedSurfaceClips(); Make("gun",.55f,118,.8f,9);
            Make("rifle",.68f,83,.87f,7);Make("pulse",.94f,360,.38f,3);
            Make("chime",.94f,687,.11f,3.2f);MakeCrowCall();MakeHenCall(false);MakeHenCall(true);
            Make("door",.46f,66,.38f,6); Make("swing",.23f,170,.85f,5); Make("clatter",.52f,410,.79f,6);
            Make("coldCough",.42f,137,.86f,5);
            Make("bite",.41f,108,.45f,4); Make("hit",.25f,79,.7f,7);
            Make("growl",1.6f,68,.23f,2);Make("shade",.86f,95,.72f,2.7f); Make("caller",1.35f,128,.31f,2.2f); Make("glass",1,1540,.74f,6);
            Make("knock",1.25f,80,.36f,7);
            Make("scratch",1.45f,370,.86f,1.5f); Make("floorboards",2.1f,64,.49f,6);
            Make("interference",1.8f,875,.77f,1.8f);
            Make("rustle",1.31f,109,.94f,1.2f);
            Make("engine",2,48,.22f,0);Make("rolling",2,90,.91f,0);Make("blaze",3,56,.91f,0);
            engine=Loop("engine");tires=Loop("rolling");fire=Loop("blaze");
            wind=Loop("wind"); rain=Loop("rain"); breath=Loop("breath");
            MakeEnvironment(); roof=Loop("roofRain");nightLife=Loop("nightLife");hum=Loop("poweredHum");dayLife=Loop("woodlandDay");
        }
        void MakeInfectedClips()
        {
            foreach(InfectedVocal cue in System.Enum.GetValues(typeof(InfectedVocal)))
            for(int take=1;take<=3;take++)
            {
                string family=cue.ToString().ToLowerInvariant(),key=family+"_"+take.ToString("00");
                var clip=Resources.Load<AudioClip>("Art/Audio/Infected/"+key);
                if(!clip)
                {
                    // Fallback if a source pack is missing: distinct original
                    // procedural breath/growl/scuff envelopes, not silent clips.
                    string fallback="infected_"+key;
                    float duration=cue switch {InfectedVocal.Caller=>1.28f,InfectedVocal.Pursuit=>.66f,
                        InfectedVocal.Idle=>.85f,InfectedVocal.Noticed=>.94f,InfectedVocal.Collapse=>.74f,
                        InfectedVocal.Attack=>.36f,InfectedVocal.Hurt=>.47f,InfectedVocal.Listen=>.42f,InfectedVocal.Feeding=>.91f,_=>.19f};
                    float pitch=cue switch {InfectedVocal.Caller=>126,InfectedVocal.Attack=>108,InfectedVocal.Hurt=>94,
                        InfectedVocal.Listen=>49,InfectedVocal.Shamble=>61,InfectedVocal.Collapse=>44,InfectedVocal.Feeding=>58,_=>68};
                    Make(fallback,duration+take*.018f,pitch+take*7,cue==InfectedVocal.Shamble?.94f:.55f,3);
                    clip=clips[fallback];
                }
                infectedClips[(int)cue,take-1]=clip;
            }
        }
        void MakeInfectedSurfaceClips()
        {
            // Keep the original three individual shoe-drag takes. Blend the
            // actual terrain's sound as a short contact under each take;
            // same bounded pool, occlusion, gain, pitch and status priority.
            foreach(FootGround ground in System.Enum.GetValues(typeof(FootGround)))
            {
                if(ground==FootGround.Pavement)continue;
                var contact=clips[FootstepSurfaces.Sound(ground)];
                float[] surface=new float[contact.samples];contact.GetData(surface,0);
                for(int take=1;take<=3;take++)
                {
                    var source=InfectedClip(InfectedVocal.Shamble,take);
                    float[] shamble=new float[source.samples];source.GetData(shamble,0);
                    int count=Mathf.Max(Mathf.CeilToInt(source.length*22050),Mathf.CeilToInt(contact.length*22050));
                    var mixed=new float[count];
                    for(int i=0;i<count;i++)
                    {
                        int a=(int)(i*source.frequency/22050f),b=(int)(i*contact.frequency/22050f);
                        float drag=a<shamble.Length?shamble[a]:0,step=b<surface.Length?surface[b]:0;
                        mixed[i]=Mathf.Clamp(drag*.60f+step*.40f,-1,1);
                    }
                    string name="infected_contact_"+ground.ToString().ToLowerInvariant()+"_"+take;
                    var clip=AudioClip.Create(name,count,1,22050,false);clip.SetData(mixed,0);clips[name]=clip;
                    infectedSurfaceClips[(int)ground,take-1]=clip;
                }
            }
        }
        void StopInfectedVoices()
        {
            infectedDirector.Reset();infectedStarts.Clear();infectedCaption.Clear();
            foreach(var voice in infectedPool)if(voice){voice.Stop();voice.clip=null;voice.volume=0;}
            System.Array.Clear(infectedPriority,0,infectedPriority.Length);
        }
        // Only actual scheduled actor requests play on this independent pool;
        // weapons, ambient loops and UI sounds keep their original channels.
        public void TickInfected(float dt,bool active)
        {
            infectedStarts.Clear();
            if(!active||run==null||Volume*Effects<=.001f&&!InfectedCaptions){StopInfectedVoices();return;}
            infectedCaption.Tick(dt,InfectedCaptions);
            for(int i=0;i<infectedPool.Length;i++)
            {
                var voice=infectedPool[i];if(!voice.isPlaying){voice.volume=0;continue;}
                var playing=infectedPlaying[i];var actor=run.enemies.Find(e=>e.id==playing.Id);
                float y=1,gain=actor==null?0:run.InfectedVoiceGain(actor,InfectedVocalDirector.HearingRadius(playing.Cue),out y);
                if(gain<=.025f||actor.hp<=0&&playing.Cue!=InfectedVocal.Collapse||playing.Cue==InfectedVocal.Feeding&&(!actor.Feeding||run.BabyMode)){voice.Stop();voice.volume=0;continue;}
                voice.transform.position=new Vector3(actor.x,y,actor.z);
                voice.volume=Mathf.Clamp01(Volume*Effects*gain*InfectedVocalDirector.Strength(playing.Cue));
                voice.spatialBlend=Spatial?.93f:0;
            }
            foreach(var cue in infectedDirector.Tick(run,dt,true))
            {
                int slot=-1;bool duplicate=false;
                for(int i=0;i<infectedPool.Length;i++)
                    if(infectedPool[i].isPlaying&&infectedPlaying[i].Id==cue.Id&&
                       (infectedPlaying[i].Cue==InfectedVocal.Shamble)==(cue.Cue==InfectedVocal.Shamble))
                    {
                        if(cue.Priority>=7&&cue.Priority>=infectedPriority[i])slot=i;
                        else duplicate=true;
                        break;
                    }
                if(duplicate)continue;
                if(slot<0)for(int i=0;i<infectedPool.Length;i++)if(!infectedPool[i].isPlaying){slot=i;break;}
                if(slot<0&&cue.Priority>=7)
                {
                    int low=cue.Priority;
                    for(int i=0;i<infectedPool.Length;i++)if(infectedPriority[i]<low){low=infectedPriority[i];slot=i;}
                }
                if(slot<0)continue;
                var voice=infectedPool[slot];voice.Stop();infectedPriority[slot]=cue.Priority;infectedPlaying[slot]=cue;
                voice.transform.position=new Vector3(cue.X,cue.Y,cue.Z);
                voice.clip=InfectedClip(cue);voice.pitch=cue.Pitch;
                voice.volume=Mathf.Clamp01(Volume*Effects*cue.Gain);
                voice.spatialBlend=Spatial?.93f:0;
                voice.Play();infectedStarts.Add(cue);if(InfectedCaptions)infectedCaption.Accepted(cue);
            }
        }
        void Make(string name,float duration,float pitch,float noise,float decay)
        {
            int n=(int)(duration*22050);
            var samples=new float[n];
            var random=new System.Random(n);
            float low=0;
            for(int i=0;i<n;i++)
            {
                float t=(float)i/n,phase=6.28318f*pitch*duration*t;
                float hiss=(float)random.NextDouble()*2-1;
                low+=(hiss-low)*.09f;
                float env=decay==0?.52f+.38f*Mathf.Sin(6.28318f*t):
                    Mathf.Exp(-decay*(name=="knock" || name=="floorboards"?t*3%1:t))*Mathf.Min(1,i*.01f);
                float tone=Mathf.Sin(phase*(1-.24f*t)+Mathf.Sin(31*t)*2);
                if(name=="engine")
                {
                    samples[i]=.39f*Mathf.Sin(phase)+.2f*Mathf.Sin(phase*2)+.09f*Mathf.Sin(phase*4)+.1f*low;
                    continue;
                }
                if(name=="blaze")tone=hiss>.982f?hiss*5:low;
                if(name=="growl") tone*=.6f+.4f*Mathf.Sin(93*t);
                if(name=="shade")tone=(tone*.45f+.55f*Mathf.Sin(phase*.39f))*Mathf.Pow(Mathf.Sin(t*Mathf.PI),.7f);
                if(name=="caller")tone=(tone*.69f+.31f*Mathf.Sin(phase*.54f))*Mathf.Pow(Mathf.Sin(t*Mathf.PI),.65f);
                if(name=="interference")
                {
                    float burst=Mathf.Clamp01(Mathf.Sin(t*46)+Mathf.Sin(t*23)*.65f);
                    samples[i]=env*(.56f*burst*(hiss-low)+.23f*Mathf.Sin(phase)*Mathf.Clamp01(1-6*Mathf.Abs(t-.43f)));
                    continue;
                }
                if(name=="rustle" || name=="scratch")env*=.18f+.72f*Mathf.Pow(Mathf.Abs(Mathf.Sin(13*t)),4);
                samples[i]=env*((1-noise)*tone+noise*(name=="rain" || name=="glass" || name=="gun" || name=="rifle"?hiss:low*2));
            }
            var clip=AudioClip.Create(name,n,1,22050,false);
            clip.SetData(samples,0); clips[name]=clip;
        }
        void MakeCrowCall()
        {
            const int rate=22050;float[] data=new float[(int)(rate*1.12f)];var rng=new System.Random(438);
            float phase=0;
            for(int n=0;n<data.Length;n++)
            {
                float t=(float)n/rate,local=t%.34f;
                if(local>.23f || t>1.0f)continue;
                float bend=625-145*local/.23f+25*Mathf.Sin(t*21);
                phase+=2*Mathf.PI*bend/rate;
                float env=Mathf.Sin(Mathf.PI*local/.23f);
                float rasp=.6f+.4f*Mathf.Sin(phase*.17f);
                data[n]=env*rasp*(.37f*Mathf.Sin(phase)+.22f*Mathf.Sin(phase*2.03f)+.09f*Mathf.Sin(phase*3.01f)+.18f*((float)rng.NextDouble()*2-1));
            }
            var clip=AudioClip.Create("crow",data.Length,1,rate,false);clip.SetData(data,0);clips["crow"]=clip;
        }
        // Two distinct original, short synthesized animal calls. The
        // actual animal supplies its position and status; no ambient loop.
        void MakeHenCall(bool alarm)
        {
            const int rate=22050;
            int count=alarm?5:2;float gap=alarm?.145f:.24f,length=alarm?.112f:.13f;
            var data=new float[(int)(rate*(count*gap+.06f))];var rng=new System.Random(alarm?578:412);
            float phase=0;
            for(int i=0;i<data.Length;i++)
            {
                float t=i/(float)rate;int syllable=(int)(t/gap);float local=t-syllable*gap;
                if(syllable>=count||local>=length)continue;
                float u=local/length,frequency=(alarm?880:570)+(alarm?320:175)*Mathf.Sin(Mathf.PI*u)-100*u+syllable*(alarm?28:-24);
                phase+=2*Mathf.PI*frequency/rate;
                float env=Mathf.Pow(Mathf.Sin(Mathf.PI*u),.72f)*(1-.31f*u);
                data[i]=env*(.36f*Mathf.Sin(phase)+.20f*Mathf.Sin(phase*2.02f)+.10f*Mathf.Sin(phase*3.1f)+.11f*((float)rng.NextDouble()*2-1));
            }
            string key=alarm?"henAlarm":"henCluck";var clip=AudioClip.Create(key,data.Length,1,rate,false);clip.SetData(data,0);clips[key]=clip;
        }
        public AudioClip HenClip(bool alarm)=>clips[alarm?"henAlarm":"henCluck"];
        // Distinct seamless, deterministic loops, synthesized once rather than streaming or allocating per frame.
        void MakeEnvironment()
        {
            const int rate=22050, seconds=8;int size=rate*seconds;
            var rainDrops=new float[size];var insects=new float[size];var current=new float[size];
            var woodland=new float[size];
            var rng=new System.Random(1107);float low=0,drop=0;
            for(int i=0;i<size;i++)
            {
                float t=i/(float)rate;float noise=(float)rng.NextDouble()*2-1;
                low+=(noise-low)*.035f;
                if(rng.NextDouble()<.004)drop=.3f+(float)rng.NextDouble()*.5f;
                drop*=.994f;
                rainDrops[i]=.36f*low+drop*(.55f*noise+.22f*Mathf.Sin(t*1300));
                float pulse=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*2*Mathf.PI*1.25f)),7);
                float answer=Mathf.Pow(Mathf.Max(0,Mathf.Sin((t+.52f)*2*Mathf.PI*.75f)),10);
                insects[i]=.32f*pulse*Mathf.Sin(t*2*Mathf.PI*2120)*(.6f+.4f*Mathf.Sin(t*2*Mathf.PI*16))+.18f*answer*Mathf.Sin(t*2*Mathf.PI*2830);
                current[i]=.36f*Mathf.Sin(t*2*Mathf.PI*60)+.14f*Mathf.Sin(t*2*Mathf.PI*120)+.025f*low;
            }
            // Original gentle bird-like distant whistles. Separate calls
            // have varied pitch bends, durations and harmonic weight, with
            // gaps rather than an incessant repeating insect-like tone.
            float[] calls={.72f,2.08f,4.42f,6.28f,6.72f};
            float[] lengths={.24f,.38f,.29f,.19f,.23f};
            float[] pitches={2080,2580,1840,2360,2140};
            for(int n=0;n<calls.Length;n++)
            {
                int start=Mathf.RoundToInt(calls[n]*rate),count=Mathf.RoundToInt(lengths[n]*rate);
                float phase=0;
                for(int j=0;j<count&&start+j<size;j++)
                {
                    float q=j/(float)count;
                    float pitch=pitches[n]*(1+.17f*Mathf.Sin(q*Mathf.PI)-.10f*q);
                    phase+=2*Mathf.PI*pitch/rate;
                    float envelope=Mathf.Pow(Mathf.Sin(q*Mathf.PI),1.5f);
                    woodland[start+j]+=envelope*(.29f*Mathf.Sin(phase)+.047f*Mathf.Sin(2.01f*phase))*(n%2==0?1f:.78f);
                }
            }
            // Fade loop edges only enough to eliminate a seam/click.
            for(int i=0;i<512;i++)
            {
                float a=i/512f;int j=size-1-i;
                rainDrops[i]*=a;rainDrops[j]*=a;insects[i]*=a;insects[j]*=a;current[i]*=a;current[j]*=a;
            }
            void Clip(string name,float[] samples){var c=AudioClip.Create(name,size,1,rate,false);c.SetData(samples,0);clips[name]=c;}
            Clip("roofRain",rainDrops);Clip("nightLife",insects);Clip("poweredHum",current);Clip("woodlandDay",woodland);
        }
        static void Fade(AudioSource source,float volume,bool paused)
        {
            source.volume=paused?0:Mathf.Lerp(source.volume,volume,1-Mathf.Exp(-5*Mathf.Max(.001f,Time.unscaledDeltaTime)));
        }
        AudioSource Loop(string name)
        {
            var source=ear.gameObject.AddComponent<AudioSource>();
            source.clip=clips[name]; source.loop=true; source.volume=0; source.Play();
            return source;
        }
        public void Release()
        {
            if(run!=null)run.Sound=null;
            StopInfectedVoices();
            run=null;
            foreach(var voice in pool)if(voice){voice.Stop();Object.Destroy(voice.gameObject);}
            foreach(var voice in infectedPool)if(voice){voice.Stop();Object.Destroy(voice.gameObject);}
            if(ear)Object.Destroy(ear.gameObject);
            foreach(var clip in clips.Values)if(clip)Object.Destroy(clip);
            clips.Clear();
        }
        public void Attach(Expedition game)
        {
            if(run!=null) run.Sound=null;
            StopInfectedVoices();
            run=game; game.Sound=Play;
        }
        void Play(string key,float x,float z)
        {
            if(key=="motor")return;
            // A nearby actual actor now supplies its own vocal start and
            // cadence. Keep physical impact/bite, ambient growls and all
            // original gameplay Sound events for other subscribers intact.
            if((key=="growl"||key=="shade"||key=="caller")&&run.enemies.Exists(e=>e.zooAnimal==0&&e.level==run.level&&
                !e.Hidden&&e.hp>0&&Expedition.Distance(e.x,e.z,x,z)<.11f))return;
            var voice=pool[next++%pool.Length];
            voice.transform.position=new Vector3(x,1,z);
            voice.clip=clips[key];
            voice.spatialBlend=Spatial?.93f:0;voice.volume=Volume*Effects*(run.Clear(x,z,run.X,run.Z)?1:.38f)*(key.StartsWith("step")?.18f:key=="splash"?.31f:key=="crow"?.39f:key=="henCluck"?.22f:key=="henAlarm"?.36f:.72f);
            voice.Play();
        }
        public void Tick(bool paused,bool active=true)
        {
            ear.SetPositionAndRotation(new Vector3(run.X,1,run.Z),Quaternion.Euler(0,-45,0));
            TickInfected(Time.unscaledDeltaTime,active&&!paused);
            var car=run.Car;
            float v=paused?0:Volume*Ambient;
            fire.volume=v*fireLevel*.71f;
            if(car!=null && !paused)
            {
                float speed=Mathf.Abs(car.speed);
                float rpm=1+speed*.102f-Mathf.Floor(speed/7)*.33f;
                engine.pitch=car.Spec.pitch*rpm*(1+(100-car.parts[0])*.0006f*Mathf.Sin(Time.unscaledTime*27));
                engine.volume=car.running?Volume*Effects*.62f:0;
                tires.pitch=car.braking?2.7f:.6f+speed*.07f;
                tires.volume=Volume*Effects*Mathf.Clamp01(speed*.14f)*(car.braking?.72f:.24f);
            }
            else engine.volume=tires.volume=0;
            Ambience=AmbientMix.At(run,paused);
            Fade(wind,v*Ambience.Wind,paused);Fade(rain,v*Ambience.Rain,paused);
            Fade(roof,v*Ambience.Roof,paused);Fade(nightLife,v*Ambience.NightLife,paused);Fade(dayLife,v*Ambience.DayLife,paused);
            Fade(hum,v*Ambience.Hum,paused);Fade(breath,v*Ambience.Breath,paused);
        }
    }
}
