using System;
namespace Greywood
{
    public static class InfectedFocusChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Infected focus: "+why);}
        public static Expedition Scene()
        {
            var g=new Expedition{X=13,Z=0,Open=true,minutes=780,scares=false,silence=999};
            g.camp.claimed=true;g.Refresh(true);g.enemies.Clear();
            var p=g.camp.people[0];p.joined=true;p.x=10;p.z=3.2f;p.level=0;p.armed=false;
            g.enemies.Add(new Infected(9911,10,0));
            return g;
        }
        static void Tick(Expedition g)
        {
            var e=g.enemies[0];float x=e.x,z=e.z;
            g.Think(.05f,false);
            Need(g.enemies.Count==1&&Expedition.Distance(x,z,e.x,e.z)<=.0716f,"no creation, teleport or overspeed");
        }
        public static void Run()
        {
            var g=Scene();var e=g.enemies[0];var p=g.camp.people[0];
            Need(g.Clear(e.x,e.z,g.X,g.Z)&&g.Clear(e.x,e.z,p.x,p.z),"authored shelter exterior sightlines");
            Tick(g);Need(e.quarry==-1&&e.x>10,"initial nearest player is genuinely pursued");
            for(int i=0;i<10;i++)
            {
                // Alternate a resident slightly nearer/farther, relative to the moving walker.
                p.x=e.x;p.z=e.z+g.Range(e.x,e.z)+(i%2==0?-.25f:.25f);
                Tick(g);Need(e.quarry==-1&&e.tx==g.X&&e.tz==g.Z,"tiny proximity changes cannot flip visible focus");
            }
            p.x=e.x;p.z=e.z+1.35f;
            Tick(g);Need(e.quarry==1&&e.tz==p.z,"meaningfully closer visible resident changes focus");
            g.X=e.x+1.15f;g.Z=e.z;
            Tick(g);Need(e.quarry==1,"slightly nearer player does not steal resident focus");
            p.level=Parcel.PoliceFloor;
            Tick(g);Need(e.quarry==-1&&e.tx==g.X,"off-floor resident immediately loses focus");
            g=Scene();e=g.enemies[0];p=g.camp.people[0];p.x=10;p.z=1.8f;
            Tick(g);Need(e.quarry==1,"resident nearest and selected without prior focus");
            // A new obstruction hides the last quarry; a still-visible player can take focus.
            g.obstacles.Add(new Block(e.x,e.z+.8f,1,.12f));
            float hp=p.hp;
            Tick(g);Need(e.quarry==-1&&p.hp==hp&&e.tx==g.X,"blocked resident not tracked or injured through wall");
            g=Scene();e=g.enemies[0];p=g.camp.people[0];p.z=1.8f;
            Tick(g);float lastX=e.tx,lastZ=e.tz;
            g.obstacles.Add(new Block(e.x,e.z+.8f,1,.12f));g.X=20;g.Z=0;p.x=10;p.z=4;
            Tick(g);Need(e.quarry==0&&e.intent==Intent.Search&&e.sweepX==lastX&&e.sweepZ==lastZ,"lost resident uses last seen location, never hidden coordinates");
            g=Scene();e=g.enemies[0];p=g.camp.people[0];p.z=1.8f;
            Tick(g);Need(e.quarry==1,"resident selected before losing viability");
            p.hp=0;Tick(g);Need(e.quarry==-1,"dead resident immediately loses focus");
            g=Scene();e=g.enemies[0];p=g.camp.people[0];p.z=1.8f;
            Tick(g);p.z=7.2f;g.X=e.x+6.8f;g.Z=e.z;
            Tick(g);Need(e.quarry!=1,"focus never extends resident perception beyond legacy radius");
            g=Scene();e=g.enemies[0];e.id=20001;p=g.camp.people[0];e.intent=Intent.Hunt;e.quarry=-1;
            p.z=2.75f;Tick(g);Need(e.tx==p.x&&e.tz==p.z,"scripted/raid hunters retain nearest-target policy");
            g=Scene();e=g.enemies[0];p=g.camp.people[0];p.z=.85f;
            hp=p.hp;Tick(g);Need(p.hp<hp,"close resident can still be injured");
            g=Scene();e=g.enemies[0];e.quarry=99;e.intent=Intent.Hunt;e.CheckSearchSave();Need(e.quarry==0,"invalid focus normalized");
            Console.WriteLine("Infected focus: bounded visible commitment, actual pursuit, clear target switching, obstruction/last-sighting, and contact passed");
        }
    }
}
