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
        public static Expedition ImpactScene(out Infected victim)
        {
            var g=Start(8,16);g.obstacles.Clear();g.Energy=1;
            victim=new Infected(9956,g.X,g.Z+1.1f){hp=250,stagger=0};g.enemies.Add(victim);
            return g;
        }
        public static Expedition BiteScene(out Infected biter)
        {
            var g=Start(8,16);g.obstacles.Clear();biter=new Infected(9957,g.X,g.Z+.76f){intent=Intent.Hunt,aimZ=-1};g.enemies.Add(biter);
            return g;
        }
        public static void CombatImpactEvents()
        {
            var g=ImpactScene(out var victim);float x=victim.x,z=victim.z;int hp=victim.hp;
            g.Attack(false,0,1,ZoneHit.Torso);
            Need(victim.hp<hp&&g.combatImpacts.Count==1&&g.combatImpacts[0].TargetId==victim.id&&g.combatImpacts[0].Kind==CombatImpactKind.Melee&&
                g.combatImpacts[0].X==x&&g.combatImpacts[0].Z==z&&g.combatImpacts[0].DirZ>.99f&&victim.z>z&&victim.stagger>0,"actual accepted melee contact emitted before physical displacement");
            Need(g.bloodTraceSerial==0&&g.bloodTraces.Count==0,"actual impact does not invent player scent trails");
            g.Attack(false,0,1);Need(g.combatImpacts.Count==1,"cooldown cannot emit duplicate impact");
            g.weaponDelay=0;victim.stagger=0;hp=victim.hp;int rounds=g.rounds;
            g.Attack(true,0,1,ZoneHit.Torso);
            Need(g.rounds==rounds-1&&victim.hp<hp&&g.combatImpacts.Count==2&&g.combatImpacts[1].Kind==CombatImpactKind.Shot,"actual successful fictional shot emits contact once");
            g=ImpactScene(out victim);g.obstacles.Add(new Block(g.X,g.Z+.5f,2,.16f));hp=victim.hp;
            g.Attack(false,0,1);Need(victim.hp==hp&&g.combatImpacts.Count==0,"wall-blocked attack never invents blood");
            g=ImpactScene(out victim);var neighbor=new Infected(9959,victim.x,victim.z+.64f);
            g.enemies.Add(neighbor);int neighborHealth=neighbor.hp;g.Attack(false,0,1);
            Need(Expedition.Distance(victim.x,victim.z,neighbor.x,neighbor.z)>=.60f&&neighbor.stagger>=.13f&&
                neighbor.hp==neighborHealth&&g.combatImpacts.Count==1,"actual body contact stops push-through, adjacent non-damaging physical stagger without fake blood");
            g=ImpactScene(out victim);float wallZ=victim.z+.27f;
            g.obstacles.Add(new Block(victim.x,wallZ,2,.12f));g.Attack(false,0,1);
            Need(victim.z<wallZ-.06f&&g.combatImpacts.Count==1,"actual hit remains accepted while displacement stops at the physical wall");
            g=ImpactScene(out victim);victim.level=Parcel.WardFloor;g.Attack(true,0,1);Need(g.combatImpacts.Count==0,"different floor never emits false hit");
            g=BiteScene(out var biter);
            for(int i=0;i<60&&g.combatImpacts.Count==0;i++)g.Think(.05f,false);
            Need(g.health<100&&g.bleeding>0&&g.combatImpacts.Count==1&&g.combatImpacts[0].Kind==CombatImpactKind.PlayerBite&&
                g.combatImpacts[0].TargetId==-1&&g.combatImpacts[0].DirZ<-.5f,"actual accepted bite and direction emits player impact");
            g=ImpactScene(out victim);
            for(int i=0;i<35;i++)
            {
                g.weaponDelay=0;g.Energy=1;g.clubWear=0;victim.hp=250;victim.stagger=0;victim.x=g.X;victim.z=g.Z+1.1f;g.Attack(false,0,1);
            }
            Need(g.combatImpactSerial==35&&g.combatImpacts.Count==Expedition.MaxCombatImpacts&&g.combatImpacts[0].Id==12&&g.combatImpacts[23].Id==35,"strict bounded sequential accepted-contact event buffer");
            Console.WriteLine("Combat contact stream: actual accepted melee/shot/bite, pre-displacement source point, floor and wall exclusion, cooldown and bounded events passed.");
        }
        public static void Run()
        {
            CombatImpactEvents();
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
