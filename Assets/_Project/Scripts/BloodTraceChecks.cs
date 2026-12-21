using System;
namespace Greywood
{
    public static class BloodTraceChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Blood traces: "+why);}
        static Expedition Start(float x,float z,float minutes=600)
        {
            var g=new Expedition{X=x,Z=z,CameraX=x,CameraZ=z,Open=true,scares=false,silence=999,minutes=minutes};
            for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            return g;
        }
        public static Expedition RoadTrail()
        {
            var g=Start(8,16);g.bleeding=1;
            for(int i=0;i<70;i++)g.Step(1,1,false,false,false,.05f);
            Need(g.bloodTraces.Count>=6&&g.Z>22,"actual bleeding road walk leaves bounded traces");
            return g;
        }
        public static Expedition NearbyClue(out Infected walker)
        {
            var g=RoadTrail();
            foreach(var mark in g.bloodTraces)
            {
                if(g.Range(mark.x,mark.z)<4.5f||mark.life<5)continue;
                for(int i=0;i<12;i++)
                {
                    float angle=i*(float)Math.PI/6,x=mark.x+1.8f*(float)Math.Cos(angle),z=mark.z+1.8f*(float)Math.Sin(angle);
                    if(g.Range(x,z)<4.5f||g.obstacles.Exists(b=>b.Overlaps(x,z))||
                       !g.Clear(x,z,mark.x,mark.z,movement:true,padding:.05f))continue;
                    walker=new Infected(9952,x,z);g.enemies.Add(walker);return g;
                }
            }
            throw new Exception("No actual road point for nearby old mark");
        }
        static Expedition ShelterTrail()
        {
            var g=Start(1.0f,0);g.Open=false;g.Refresh(true);g.bleeding=1;
            for(int i=0;i<36;i++)g.Step(1,-1,false,true,false,.05f);
            Need(g.bloodTraces.Count>0&&!g.bloodTraces[0].exposed,"actual sheltered floor trace");
            return g;
        }
        public static void Run()
        {
            var g=RoadTrail();int serial=g.bloodTraceSerial;float last=float.NegativeInfinity;
            Need(g.bloodTraces.Count<=Expedition.MaxBloodTraces,"maximum bounded trace list");
            foreach(var mark in g.bloodTraces)
            {
                Need(mark.floor==0&&mark.exposed&&mark.life>0&&mark.life<=Expedition.BloodTraceLifetime&&!g.obstacles.Exists(b=>b.Overlaps(mark.x,mark.z)),
                    "real exposed free road positions and finite age");
                Need(mark.z>last,"marks follow actual walking direction");last=mark.z;
            }
            g.Plant();for(int i=0;i<20;i++)g.Step(0,0,false,false,false,.05f);
            Need(g.bloodTraceSerial==serial,"standing creates no scent");
            int bandages=g.bag.Count(Item.Bandage);g.Consume(Item.Bandage);
            for(int i=0;i<30;i++)g.Step(1,1,false,false,false,.05f);
            Need(g.bleeding==0&&g.bag.Count(Item.Bandage)==bandages-1&&g.bloodTraceSerial==serial,"real bandage stops new tracks, not free");
            g.Advance(20);Need(g.bloodTraces.Count==0,"all trails expire even on fast forward");

            g=RoadTrail();serial=g.bloodTraceSerial;g.X=30;g.Z=30;g.Plant();g.Refresh(true);
            g.Step(0,0,false,false,false,.05f);
            Need(g.bloodTraceSerial==serial,"unwalked reposition does not invent a trail");
            g=Start(8,16);
            for(int i=0;i<45;i++)g.Step(1,1,false,false,false,.05f);
            Need(g.bloodTraceSerial==0,"healthy actual walk does not mark ground");
            g=Start(8,16);g.bleeding=1;
            for(int leg=0;leg<5;leg++)for(int i=0;i<40;i++)g.Step(leg%2==0?1:-1,leg%2==0?1:-1,true,false,false,.05f);
            Need(g.bloodTraceSerial>Expedition.MaxBloodTraces&&g.bloodTraces.Count<=Expedition.MaxBloodTraces,"repeated actual walking keeps a strict maximum twelve marks");

            g=NearbyClue(out var e);float oldX=e.x,oldZ=e.z;
            g.Think(.05f,true);
            var seen=g.bloodTraces.Find(m=>m.id==e.lastBloodTrace);
            Need(seen!=null&&e.intent==Intent.Investigate&&e.heardWeight==0&&
                Expedition.Distance(oldX,oldZ,seen.x,seen.z)<2.8f,"only actual nearby older trace starts idle investigation");
            Need(Expedition.Distance(e.tx,e.tz,seen.x,seen.z)>.3f&&Expedition.Distance(e.tx,e.tz,seen.x,seen.z)<.7f&&
                g.Range(e.tx,e.tz)>3,"target is approximate actual clue, not live player coordinate");
            float gap=Expedition.Distance(oldX,oldZ,e.tx,e.tz);
            for(int i=0;i<12;i++)
            {
                float x=e.x,z=e.z;g.Think(.05f,true);
                Need(Expedition.Distance(x,z,e.x,e.z)<=.0716f,"existing physical infected movement budget");
            }
            Need(Expedition.Distance(e.x,e.z,e.tx,e.tz)<gap-.35f,"infected actually walks toward approximate clue");
            float cueX=e.x,cueZ=e.z;g.Noise(cueX,cueZ,12,"clatter");
            Need(e.intent==Intent.Investigate&&e.tx==cueX&&e.tz==cueZ&&e.heardWeight>0,"existing actual acoustic cue supersedes weak trace");
            int examined=e.lastBloodTrace;e.intent=Intent.Hunt;e.tx=g.X-1;e.tz=g.Z-1;e.memory=5;
            g.Think(.05f,true);Need(e.lastBloodTrace==examined,"active last-sight pursuit is not replaced by scent");
            e.intent=Intent.Idle;e.heardWeight=0;e.lastBloodTrace=g.bloodTraceSerial;e.traceSenseDelay=0;
            g.Think(.05f,true);Need(e.intent==Intent.Idle,"examined trace ID cannot repeatedly retrigger search");

            g=NearbyClue(out e);bool hasSight=false;
            for(int i=0;i<12&&!hasSight;i++)
            {
                float a=i*(float)Math.PI/6,x=e.x+1.7f*(float)Math.Cos(a),z=e.z+1.7f*(float)Math.Sin(a);
                if(g.obstacles.Exists(b=>b.Overlaps(x,z))||!g.VisualClear(e.x,e.z,x,z))continue;
                g.X=x;g.Z=z;hasSight=true;
            }
            Need(hasSight,"actual free point for direct visual priority");
            g.Refresh(true);g.Think(.05f,false);
            Need(e.intent==Intent.Hunt&&e.tx==g.X&&e.tz==g.Z&&e.lastBloodTrace==0,"direct current sight wins without considering older trace");

            g=ShelterTrail();var markInside=g.bloodTraces[g.bloodTraces.Count-1];
            e=new Infected(9953,4.85f,0);g.enemies.Add(e);
            Need(Expedition.Distance(e.x,e.z,markInside.x,markInside.z)<2.8f&&!g.Clear(e.x,e.z,markInside.x,markInside.z,movement:true),
                "nearby real closed shelter door interrupts trace path");
            g.Think(.05f,true);Need(e.intent==Intent.Idle&&e.lastBloodTrace==0,"no scent through closed physical wall/door");
            g.minutes=450;Need(g.Raining,"real rainy weather fixture");g.Advance(6);
            Need(g.bloodTraces.Count>0&&!g.bloodTraces[0].exposed,"roofed trace survives same rain interval");

            g=RoadTrail();g.Advance(6);Need(g.bloodTraces.Count>0,"dry recent outdoor trace survives short interval");
            g=RoadTrail();g.minutes=450;g.Advance(6);
            Need(g.Raining&&g.bloodTraces.Count==0,"real rain rapidly washes outdoor clues");
            g=RoadTrail();var latest=g.bloodTraces[g.bloodTraces.Count-1];float priorLife=latest.life;
            g.minutes=448;g.clockResidual=0;g.Advance(4);
            Need(Math.Abs(latest.life-(priorLife-4-2*2.4f))<.03f,"actual weather boundary ages only two rainy minutes");

            g=Start(Reedwater.X,Reedwater.Z-8.5f);
            for(int i=0;i<155;i++)g.Step(.7071f,.7071f,false,false,false,1f/60);
            Need(g.ShoreWading,"actual shallow Reedwater position");
            g.bleeding=1;g.Plant();float wetX=g.X,wetZ=g.Z;
            for(int i=0;i<22;i++)g.Step(1,-1,false,false,false,.05f);
            Need(g.ShoreWading&&Expedition.Distance(wetX,wetZ,g.X,g.Z)>.9f&&g.bloodTraceSerial==0,"actual wet movement leaves no blood traces");

            g=RadioLureChecks.MercyReceiver(out var receiver);g.bleeding=1;
            for(int i=0;i<28;i++)g.Step(1,1,false,false,false,.05f);
            Need(g.bloodTraces.Count>0&&g.bloodTraces[0].floor==Parcel.WardFloor,"real upper-floor walking leaves correctly tagged trace");
            var upperMark=g.bloodTraces[0];var ground=g.ByKey(Parcel.Mercy);g.level=0;
            g.X=ground.x+ground.w+3;g.Z=ground.z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            bool found=false;
            for(int i=0;i<16&&!found;i++)
            {
                float a=i*(float)Math.PI/8,x=upperMark.x+1.1f*(float)Math.Cos(a),z=upperMark.z+1.1f*(float)Math.Sin(a);
                if(g.Range(x,z)<4.5f||g.obstacles.Exists(b=>b.Overlaps(x,z)))continue;
                e=new Infected(9954,x,z);g.enemies.Add(e);found=true;
            }
            Need(found,"actual lower-floor nearby projected point is free");
            g.Think(.05f,true);Need(g.enemies[0].lastBloodTrace==0&&g.enemies[0].intent==Intent.Idle,"close coordinates on another actual floor never become a scent cue");

            g=NearbyClue(out e);e.intent=Intent.Idle;e.regional.Begin(new[]{e.x+3,e.z},0);
            g.Think(.05f,true);Need(e.lastBloodTrace==0,"regional route actor not overridden by trace");
            g=RoadTrail();g.bloodTraces[0].life=999;g.RestoreCounty();
            Need(!g.bloodTraces.Exists(m=>m.life>Expedition.BloodTraceLifetime),"bad saved trace age rejected");
            Console.WriteLine("Blood traces: actual road steps, finite age and bandage, approximate local pursuit, hearing/vision priority, closed door, roof/rain and restore passed");
        }
    }
}
