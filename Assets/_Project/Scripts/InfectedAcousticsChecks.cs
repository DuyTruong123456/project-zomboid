using System;
namespace Greywood
{
    public static class InfectedAcousticsChecks
    {
        static void Need(bool value,string detail){if(!value)throw new Exception("Infected acoustics: "+detail);}
        static Expedition Scene(float listenerX,float listenerZ,out Infected e,float playerX=40,float playerZ=35)
        {
            var g=new Expedition{X=playerX,Z=playerZ,Open=true,scares=false,minutes=780};
            g.enemies.Clear();g.obstacles.Clear();e=new Infected(9805,listenerX,listenerZ);g.enemies.Add(e);
            return g;
        }
        static Block Wall(float x)=>new Block(x,25,.2f,4);
        public static Expedition MuffledScene(out Infected e)
        {
            var g=Scene(33.2f,25,out e);g.obstacles.Add(Wall(31));g.obstacles.Add(Wall(32));
            g.Noise(30,25,12,"step");return g;
        }
        public static Expedition ActualPoliceScene(out Infected e)
        {
            var g=new Expedition{level=Parcel.PoliceFloor,X=-15.84f,Z=-78.08f,Open=true,minutes=780,scares=false};
            g.Refresh(true);g.enemies.Clear();e=new Infected(9806,-12.9821167f,-76.43f){level=Parcel.PoliceFloor};g.enemies.Add(e);
            g.Noise(g.X,g.Z,12,"step");return g;
        }
        public static void Run()
        {
            var g=Scene(35,25,out var e);g.obstacles.Add(Wall(32));
            g.Noise(30,25,12,"step");
            Need(e.intent==Intent.Investigate && e.tx==30,"single wall retains existing audible cue");
            g=Scene(35,25,out e);g.obstacles.Add(Wall(31));g.obstacles.Add(Wall(33));
            g.Noise(30,25,12,"step");
            Need(e.intent==Intent.Idle,"two separately spaced walls muffle a medium cue that one would pass");
            g.Noise(30,25,24,"alarm");
            Need(e.intent==Intent.Investigate && e.tx==30,"loud alarm remains audible and attracts toward source");
            g=Scene(35,25,out e);g.obstacles.Add(Wall(32));g.obstacles.Add(Wall(32));g.obstacles.Add(Wall(32.1f));
            g.Noise(30,25,12,"step");
            Need(e.intent==Intent.Investigate && e.tx==30,"overlapping and duplicate footprints don't double-count walls");
            g=Scene(35,25,out e);g.obstacles.Add(Wall(32));g.obstacles.Add(new Block(33,25,.18f,4,true));
            g.Noise(30,25,12,"step");
            Need(e.intent==Intent.Investigate&&e.tx==30,"movement-only geometry isn't sound insulation");
            g=Scene(35,25,out e);g.obstacles.Add(new Block(31,25,.7f,.8f));g.obstacles.Add(new Block(33,25,.7f,.8f));
            g.Noise(30,25,12,"step");
            Need(e.intent==Intent.Investigate&&e.tx==30,"furniture does not falsely become two building walls");

            g=MuffledScene(out e);
            Need(e.intent==Intent.Investigate && e.tx>32.3f && e.tx<=e.x && e.tz==25,"muffled audible cue estimates listener side, not hidden coordinates");
            float priorX=e.x,priorZ=e.z;bool listened=false;int before=g.enemies.Count;
            for(int i=0;i<140;i++)
            {
                g.Think(.05f,true);listened|=e.listenTime>0;
                Need(Expedition.Distance(priorX,priorZ,e.x,e.z)<.35f,"sweep is actual bounded movement");
                Need(!(e.tx==30&&e.tz==25),"muffled listener cannot learn exact source without a new cue");
                priorX=e.x;priorZ=e.z;
            }
            Need(g.enemies.Count==before&&listened&&e.intent==Intent.Idle,"bounded local sweep settles without extra actors");
            g=MuffledScene(out e);g.Noise(30,25,24,"alarm");
            Need(e.tx==30&&e.intent==Intent.Investigate,"stronger real cue replaces uncertain estimate");

            // Weather sound is attributed to the true source and listener, not
            // whether the player happens to be indoors when a remote cue lands.
            g=Scene(33.7f,25,out e,0,0);g.minutes=450;
            Need(g.Raining&&g.Indoors,"rain while player sheltered");
            g.Noise(30,25,4,"step");Need(e.intent==Intent.Idle,"outdoor cue masked even when player indoors");
            g.minutes=780;g.Noise(30,25,4,"step");Need(e.intent==Intent.Investigate,"same exposed cue carries when dry");
            g=Scene(1,0,out e,40,35);g.minutes=450;
            Need(g.Raining&&!g.Indoors,"rain while player outside");
            g.Noise(-1,0,2.4f,"step");Need(e.intent==Intent.Investigate,"both roofed endpoints retain quiet hearing");
            g=Scene(6.4f,0,out e,0,0);g.minutes=450;g.Noise(2.8f,0,4,"step");
            Need(e.intent==Intent.Idle,"exposed listener hears less despite roofed sound origin");
            // Real authored police detention geometry, not merely synthetic blocks.
            g=ActualPoliceScene(out e);
            Need(!g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)||b.Overlaps(e.x,e.z))&&!g.Clear(e.x,e.z,g.X,g.Z),"real station points are reachable with obstructed sightline");
            Need(e.intent==Intent.Investigate&&Expedition.Distance(e.tx,e.tz,g.X,g.Z)>.7f&&Expedition.Distance(e.tx,e.tz,e.x,e.z)>.3f&&
                Expedition.Distance(e.tx,e.tz,-13.347084f,-76.64072f)<.025f,"real police walls produce the expected reachable approximate sound cue");
            Console.WriteLine("Infected acoustics: single/multilayer walls, duplicate bounds, uncertain cue, bounded sweep, source/listener rain and actual police detention walls passed");
        }
    }
}
