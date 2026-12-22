using System;
using System.Collections.Generic;
namespace Greywood
{
    public static class InfectedTemperamentChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Infected temperament: "+why);}
        public static Expedition CueRoad(int id,out Infected e)
        {
            var g=InfectedVoiceChecks.Road(out e,21);e.id=id;
            Need(g.Clear(e.x,e.z,8,16)&&g.Clear(e.x,e.z,11,21)&&!g.obstacles.Exists(b=>b.Overlaps(8,16)||b.Overlaps(11,21)),"actual road sound source points");
            g.Noise(8,16,6,"step");return g;
        }
        public static int LostSight(int id)
        {
            var g=InfectedVoiceChecks.Road(out var e,15);e.id=id;
            g.Think(.05f,false);
            Need(e.intent==Intent.Hunt&&e.tx==8&&e.tz==10,"actual current player sight");
            float memory=e.memory;
            g.X=8;g.Z=0;g.Refresh(true);g.Travel(0);
            int frames=0;
            while(e.intent!=Intent.Idle&&frames<140)
            {
                float x=e.x,z=e.z;g.Think(.05f,true);frames++;
                Need(g.enemies.Count==1&&Expedition.Distance(x,z,e.x,e.z)<.11f&&!g.obstacles.Exists(b=>b.Overlaps(e.x,e.z)),
                    "actual bounded movement and one existing actor");
                Need(!(e.tx==g.X&&e.tz==g.Z),"never learns hidden/out-of-range current survivor location");
                if(frames==1)Need(e.sweeping&&e.sweepX==8&&e.sweepZ==10&&e.memory<memory,"actual last sighting, not fabricated target");
            }
            Need(e.intent==Intent.Idle,"finite memory expires");return frames;
        }
        public static void WalkingPaces()
        {
            var samples=new Dictionary<float,int>();
            for(int id=1000;id<1180;id++)
                if(InfectedTemperament.OrdinaryIdentity(id)&&AmbientPopulationRules.OrdinarySlot((id-1000)/20,(id-1000)%20))
                    samples[InfectedTemperament.WalkingPace(id)]=id;
            Need(samples.Count==3,"all three paces in the actual ordinary county population");
            var travelled=new Dictionary<float,float>();
            foreach(var pair in samples)
            {
                var g=InfectedVoiceChecks.Road(out var e,16);e.id=pair.Value;
                float start=e.z;
                for(int i=0;i<20;i++)g.Think(.05f,false);
                float distance=start-e.z;
                Need(e.intent==Intent.Hunt&&g.enemies.Count==1&&distance>1&&distance<1.6f&&
                    Math.Abs(distance-1.43f*pair.Key)<.015f,"actual road pursuit uses bounded individual movement: "+distance);
                travelled[pair.Key]=distance;
                Need(e.LocalWalkingPace==pair.Key,"stable identity while moving");
                e.injury=Affliction.Limping;Need(e.LocalWalkingPace==1,"limp remains original");
                e.injury=Affliction.Normal;e.limp=.25f;Need(e.LocalWalkingPace==1,"acute injury overrides pace");
                e.limp=0;e.regional.Begin(new[]{8f,24f},4);Need(e.LocalWalkingPace==1,"regional route remains original");e.regional.Clear();
                e.stair.Begin(Parcel.Mercy,20);Need(e.LocalWalkingPace==1,"stair route remains original");
            }
            Need(travelled[.92f]<travelled[1f]&&travelled[1f]<travelled[1.08f],"three distinct real movements");
            int fast=samples[1.08f];
            foreach(var special in new[]{new Infected(fast,8,16,true),new Infected(fast,8,16){brute=true},
                new Infected(fast,8,16){crawler=true},new Infected(fast,8,16){armored=true},
                new Infected(fast,8,16){firefighter=true},Infected.Wild(fast,8,16,InfectedVariant.Listener),
                new Infected(fast,8,16){raidAssignment=1},new Infected(fast,8,16){procession=true},
                new Infected(1,8,16),new Infected(16550,8,16),new Infected(fast,8,16){injury=Affliction.Pinned}})
                Need(special.LocalWalkingPace==1,"special, authored and pinned movement unchanged");
            Console.WriteLine("Ordinary infected local walking paces: 3 actual physical pursuit distances, bounded +/-8%, all protected routes and actors unchanged");
        }
        public static void Run()
        {
            WalkingPaces();
            Need(InfectedTemperament.Disposition(1)==SearchDisposition.Steady&&
                InfectedTemperament.Disposition(3)==SearchDisposition.Persistent&&
                InfectedTemperament.Disposition(6)==SearchDisposition.Distractible,"three stable original ordinary town identities");
            var g=CueRoad(3,out var e);float old=e.memory;
            g.Noise(11,21,3.5f,"step");
            Need(e.tx==8&&e.tz==16&&e.memory==old,"persistent actual accepted source resists moderate competing cue");
            g.Noise(11,21,3.6f,"step");Need(e.tz==16,"persistent resists 82 percent competing sound");
            g.Noise(11,21,8,"step");Need(e.tz==21&&e.tx==11,"stronger real audible source redirects even persistent");
            g=CueRoad(1,out e);g.Noise(11,21,3.5f,"step");Need(e.tz==16,"steady original weighting rejects weaker 80 percent cue");
            g.Noise(11,21,3.6f,"step");Need(e.tz==21,"steady original weighting accepts 82 percent cue");
            g=CueRoad(6,out e);g.Noise(11,21,3.5f,"step");Need(e.tz==21&&e.tx==11,"distractible walker follows still genuine moderately weaker source");
            g=CueRoad(6,out e);g.Noise(11,21,2.8f,"step");Need(e.tz==16,"even distractible cannot hear an out-of-range source");
            int patient=LostSight(3),steady=LostSight(1),brief=LostSight(6);
            Need(patient>steady&&steady>brief&&patient<=111&&brief>=89,"actual physical search duration varies mildly: "+patient+"/"+steady+"/"+brief);
            g=InfectedVoiceChecks.Road(out e,16);e.id=3;g.camp.claimed=true;var p=g.camp.people[0];p.joined=true;p.x=8;p.z=17.8f;
            g.Think(.05f,true);Need(e.quarry==1&&Math.Abs(e.memory-3.3f)<.001f&&e.tz==p.z,"actual visible resident pursuit uses same bounded disposition");
            p.level=Parcel.PoliceFloor;g.Think(.05f,true);Need(e.quarry==0&&e.sweepZ==17.8f,"resident last sight remains fair after floor change");
            var ordinary=new Infected(3,8,16);float factor=ordinary.ObservedMemory(5);
            ordinary.x=140;ordinary.z=-70;ordinary.hp=9;ordinary.injury=Affliction.Limping;
            Need(ordinary.ObservedMemory(5)==factor,"identity independent from damage/location");
            var traits=new HashSet<SearchDisposition>();
            for(int i=1000;i<1180;i++)if(InfectedTemperament.OrdinaryIdentity(i))traits.Add(InfectedTemperament.Disposition(i));
            Need(traits.Count==3,"actual county reserve population has all dispositions");
            foreach(var special in new[]{new Infected(3,8,16,true),new Infected(3,8,16){brute=true},
                new Infected(3,8,16){crawler=true},new Infected(3,8,16){armored=true},
                Infected.Wild(3,8,16,InfectedVariant.Listener),new Infected(3,8,16){raidAssignment=1},
                new Infected(Parcel.CinderSoldier,8,16),new Infected(16550,8,16),new Infected(7,8,16),
                new Infected(3,8,16){procession=true}})
                Need(special.ObservedMemory(5)==5&&Math.Abs(special.AcceptedCueThreshold-.82f)<.001f,"special and authored behavior unchanged");
            ordinary.regional.Begin(new[]{8f,24f},4);
            Need(ordinary.ObservedMemory(5)==5,"active region migration unchanged");ordinary.regional.Clear();
            ordinary.stair.Begin(Parcel.Mercy,20);
            Need(ordinary.ObservedMemory(5)==5,"actual active stair route unchanged");
            Console.WriteLine("Infected temperament: same classic identities, real acoustic competition, physical last-sighting duration "+patient+"/"+steady+"/"+brief+" frames, actual resident focus and all special exclusions passed");
        }
    }
}
