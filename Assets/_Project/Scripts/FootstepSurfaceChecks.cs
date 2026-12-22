using System;
namespace Greywood
{
    public static class FootstepSurfaceChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Footstep surfaces: "+why);}
        public static Expedition At(float x,float z,float minute=600)
        {
            var g=new Expedition{X=x,Z=z,CameraX=x,CameraZ=z,Open=true,minutes=minute,scares=false,silence=999};
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(!g.obstacles.Exists(b=>b.Overlaps(x,z)),"actual free authored surface");
            return g;
        }
        static string OneStep(Expedition g)
        {
            string cue=null;float nx=0,nz=0,oldX=g.X,oldZ=g.Z;
            g.Sound=(name,x,z)=>{if(name.StartsWith("step")||name=="splash"){cue=name;nx=x;nz=z;}};
            g.Step(1,1,false,false,false,.05f);
            Need(cue!=null&&nx==g.X&&nz==g.Z&&g.Range(oldX,oldZ)>.001f,"actual post-movement source, not old position or keyboard intent");
            return cue;
        }
        static int Count(int fps,bool sprint,bool crouch)
        {
            var g=At(8,10);int count=0;g.Sound=(name,x,z)=>{if(name.StartsWith("step"))count++;};
            for(int i=0;i<fps*2;i++)g.Step(1,1,sprint,crouch,false,1f/fps);
            return count;
        }
        public static Expedition Frost()
        {
            var g=CountySeasonChecks.Outside(CountySeasonChecks.FrostDay(),325);
            if(g.CurrentFootGround!=FootGround.FrostGrass)throw new Exception("Frost footsteps: actual exposed frosted grass unavailable");
            return g;
        }
        public static void FrostChecks()
        {
            var g=Frost();string cue=null;float x=0,z=0;g.Sound=(key,a,b)=>{if(key=="stepFrost"){cue=key;x=a;z=b;}};
            g.Step(1,1,false,false,false,.05f);
            if(cue!="stepFrost"||Expedition.Distance(x,z,g.X,g.Z)>.001f)throw new Exception("Frost footsteps: real post-movement source expected");
            if(FootstepSurfaces.Radius(FootGround.FrostGrass,false,false,1)<=FootstepSurfaces.Radius(FootGround.Grass,false,false,1))throw new Exception("Frost footsteps: audible bounded difference");
            g.minutes=390;if(g.CurrentFootGround!=FootGround.Grass)throw new Exception("Frost footsteps: melted/light frost restores old grass");
            Console.WriteLine("Frost footsteps: confirmed actual cold ground, distinct positional crunch, bounded hearing and dry restoration passed");
        }
        public static Expedition FrostPrints()
        {
            var g=Frost();g.minutes=310;Need(g.CurrentFootGround==FootGround.FrostGrass,"actual heavy frost before warming");
            Need(OneStep(g)=="stepFrost"&&g.mudTracks.Count==1&&g.mudTracks[0].frost&&g.mudBootSteps==0&&g.mudTracks[0].exposed,"actual compressed frost mark without carried mud");
            return g;
        }
        public static Expedition FrostTrail()
        {
            var g=FrostPrints();var first=g.mudTracks[0];
            for(int i=0;i<40&&(g.mudTracks.Count<3||g.Range(first.x,first.z)<1.5f);i++)g.Step(1,1,false,false,false,.05f);
            Need(g.mudTracks.Count>=3&&g.mudTracks.Contains(first)&&g.CurrentFootGround==FootGround.FrostGrass&&g.Range(first.x,first.z)>1.35f,"actual multiple visible trailing frost marks");
            return g;
        }
        public static Expedition DaylightMud()
        {
            var g=At(-90,49,650);g.day=2;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(g.Raining&&(g.CurrentFootGround is FootGround.Mud or FootGround.WetGrass),"actual daytime wet grass");
            OneStep(g);Need(g.mudBootSteps==Expedition.MudCarryCap,"actual daylight carried dirt");
            return g;
        }
        public static void FrostPrintChecks()
        {
            FrostTrail();var g=FrostPrints();var mark=g.mudTracks[0];g.Advance(4);Need(Math.Abs(mark.life-4)<.01f,"actual finite frost print fading");
            g.X=g.CameraX=1;g.Z=g.CameraZ=0;g.Open=false;g.Refresh(true);g.Travel(0);g.Plant();int n=g.mudTracks.Count;
            for(int i=0;i<8;i++)g.Step(0,0,false,false,false,.05f);
            string indoor=null;float sx=0,sz=0;g.Sound=(key,x,z)=>{if(key.StartsWith("step")){indoor=key;sx=x;sz=z;}};
            for(int i=0;i<30&&indoor==null;i++)g.Step(1,1,false,false,false,.05f);
            Need(indoor=="stepIndoor"&&Math.Abs(sx-g.X)<.001f&&Math.Abs(sz-g.Z)<.001f&&g.mudTracks.Count==n&&g.mudBootSteps==0,"actual indoor footstep cannot carry frost");g.Advance(5);Need(g.mudTracks.Count==0,"actual dry frost track fades");
            var warm=FrostPrints();warm.minutes=329;warm.Advance(2);Need(warm.mudTracks.Count==0,"actual warming melts frost marks before lifetime");
            Console.WriteLine("Frost prints: actual footstep on heavy grass, finite fade, warming boundary and no indoor carry passed");
        }
        public static Expedition MudTracks()
        {
            var g=At(-90,49,450);
            Need(g.CurrentFootGround==FootGround.WetGrass&&OneStep(g)=="stepMud"&&g.mudBootSteps==Expedition.MudCarryCap&&g.mudTracks.Count==1,"actual wet ground load and one real mark");
            var outside=g.mudTracks[0];Need(outside.exposed,"outdoor mark is exposed");
            // Test fixtures relocate the player without creating a footprint.
            // Only actual movement at the new physical floor emits the next mark.
            g.X=g.CameraX=1;g.Z=g.CameraZ=0;g.Open=false;g.Refresh(true);g.Travel(0);g.Plant();
            int before=g.mudTracks.Count;for(int i=0;i<8;i++)g.Step(0,0,false,false,false,.05f);
            Need(g.mudTracks.Count==before,"relocation and standing do not make prints");
            for(int i=0;i<30&&g.mudTracks.Count==before;i++)g.Step(1,1,false,false,false,.05f);
            Need(g.mudTracks.Count==before+1&&g.CurrentFootGround==FootGround.Interior&&g.mudBootSteps==Expedition.MudCarryCap-1,"actual muddy footstep carried indoors");
            Need(!g.mudTracks[g.mudTracks.Count-1].exposed,"actual sheltered print");
            return g;
        }
        public static void MudChecks()
        {
            DaylightMud();var g=MudTracks();var outside=g.mudTracks[0];var inside=g.mudTracks[g.mudTracks.Count-1];
            float outdoorLife=outside.life,indoorLife=inside.life;g.Advance(4);
            Need(outside.life<outdoorLife-4&&Math.Abs(inside.life-(indoorLife-4))<.01f,"real outside rain accelerates fading, indoors ordinary clock");
            g.Advance(12);Need(g.mudTracks.Count==0,"finite marks expire on world clock");
            g.Advance(35);Need(g.mudBootSteps==0,"carried wet sole expires");
            g=At(-90,49,450);for(int i=0;i<450;i++)g.Step((i/80)%2==0?1:-1,(i/80)%2==0?1:-1,false,false,false,.05f);
            Need(g.mudTracks.Count<=Expedition.MudTrackCap,"bounded physical pool");
            var dry=At(8,10);OneStep(dry);Need(dry.mudTracks.Count==0,"dry boots never generate marks");
            Console.WriteLine("Mud tracks: actual wet-ground footstep, no teleport/idle marks, real indoor carry and weather fading, bounded pool and dry exclusion passed");
        }
        public static Expedition DeerTracks()
        {
            var g=new Expedition{scares=true,silence=999,minutes=500,X=-124,Z=73,CameraX=-124,CameraZ=73};
            g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);g.Refresh(true);g.Travel(0);
            g.enemies.RemoveAll(e=>!e.wildDeer);
            Need(g.enemies.Count==3&&g.Raining&&g.deerTracks.Count==0,"three living deer and actual rain, no initial marks");
            var deer=g.enemies[0];float x=deer.x,z=deer.z;
            g.X=g.CameraX=x+4;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);
            g.Noise(g.X,g.Z,28,"rustle");for(int i=0;i<35;i++)g.Think(.05f,false);
            Need(Expedition.Distance(x,z,deer.x,deer.z)>2&&g.deerTracks.Count>2&&g.deerTracks.Count<=Expedition.DeerTrackCap&&g.mudTracks.Count==0,"actual locomotion leaves bounded distinct deer trails");
            foreach(var m in g.deerTracks)Need(m.floor==0&&m.exposed&&Reedwater.InForest(m.x,m.z)&&County.StreetDistance(m.x,m.z)>3.90f&&!g.PondWet(m.x,m.z),"hoof mark on actual soft forest surface");
            return g;
        }
        public static void DeerTrackChecks()
        {
            var g=DeerTracks();float life=g.deerTracks[0].life;g.Advance(4);
            Need(g.deerTracks.Count>0&&g.deerTracks[0].life<life-4,"rain washes real tracks more quickly");
            g.Advance(22);Need(g.deerTracks.Count==0,"finite tracks expire on actual time");
            g.minutes=740;g.Noise(g.X,g.Z,28,"rustle");for(int i=0;i<35;i++)g.Think(.05f,false);
            Need(g.deerTracks.Count==0,"dry ordinary earth does not fabricate visible trail");
            Console.WriteLine("Wild deer hoof trails: actual accepted wet forest locomotion, bounded separate physical marks, rain fading, expiration and dry ground exclusion passed");
        }
        public static void DeerHerdRegroupChecks()
        {
            var g=new Expedition{scares=true,silence=999,minutes=740,X=-124,Z=73,CameraX=-124,CameraZ=73};
            g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
            g.Refresh(true);g.Travel(0);g.enemies.RemoveAll(e=>!e.wildDeer);
            Need(g.enemies.Count==3,"actual resident forest herd");
            var a=g.enemies[0];var b=g.enemies[1];var c=g.enemies[2];
            // Isolate a quiet pair in the actual forest; the third remains a
            // real but deceased herd member, never a regroup target.
            c.hp=0;c.wildDeathTime=g.WildlifeNow;
            // Find a real separated, visible approach on the authored woodland.
            bool found=false;
            for(float x=-139;x<=-129&&!found;x+=.5f)for(float z=73;z<=84&&!found;z+=.5f)
            {
                if(g.Range(x,z)<8||!g.Clear(x,z,x,z,movement:true)||g.PondWet(x,z)||g.PondMud(x,z)||
                   Foxglove.HutZone(x,z)||g.ByKey(Reedwater.Cabin)?.Contains(x,z)==true)continue;
                for(int i=0;i<16&&!found;i++)
                {
                    double angle=i*Math.PI/8;
                    float px=x+8*(float)Math.Cos(angle),pz=z+8*(float)Math.Sin(angle);
                    if(px< -145||px> -118||pz<70||pz>87||g.Range(px,pz)<8||g.Range(px,pz)>22||
                       !g.Clear(px,pz,px,pz,movement:true)||g.PondWet(px,pz)||g.PondMud(px,pz)||Foxglove.HutZone(px,pz)||
                       g.ByKey(Reedwater.Cabin)?.Contains(px,pz)==true||!g.Clear(x,z,px,pz)||
                       !g.Clear(x,z,x+2.7f*(float)Math.Cos(angle),z+2.7f*(float)Math.Sin(angle),movement:true,padding:.22f))continue;
                    a.x=a.wildGoalX=x;a.z=a.wildGoalZ=z;b.x=b.wildGoalX=px;b.z=b.wildGoalZ=pz;
                    found=true;
                }
            }
            Need(found,"real forest line of approach for separated deer");
            a.wildPause=0;b.wildPause=10;c.x=a.x-1;c.z=a.z;
            float before=Expedition.Distance(a.x,a.z,b.x,b.z);
            for(int i=0;i<64;i++)g.Think(.05f,true);
            Need(a.wildFear==0&&Expedition.Distance(a.x,a.z,b.x,b.z)<before-1.7f&&g.Clear(a.x,a.z,a.x,a.z,movement:true),
                "calm deer physically closes the herd gap through actual terrain");
            Need(c.hp==0&&g.enemies.Count==3&&g.kills==0,"no revival, new animal or combat reward");
            // Real noise must still interrupt the social behavior immediately.
            g.Noise(a.x,a.z,28,"rustle");g.Think(.05f,true);
            Need(a.wildFear>0&&b.wildFear>0,"real audible fear overrides calm regrouping");
            Console.WriteLine("Forest herd: real separated deer regroup movement, corpse exclusion, unchanged actor counts, and noise interruption passed");
        }
        public static Expedition InfectedTrail()
        {
            var g=At(-90,49,450);var e=new Infected(9934,g.X+4,g.Z){intent=Intent.Hunt,memory=30,tx=g.X,tz=g.Z};
            g.enemies.Add(e);Need(g.Raining&&g.infectedTracks.Count==0,"actual wet ground and no initial impression");
            for(int i=0;i<45;i++)g.Think(.05f,false);
            Need(g.infectedTracks.Count>=2&&g.infectedTracks.Count<=Expedition.InfectedTrackCap&&g.mudTracks.Count==0,"actual local walker leaves separate physical prints");
            foreach(var m in g.infectedTracks)Need(m.exposed&&m.floor==0&&County.StreetDistance(m.x,m.z)>3.90f&&!g.PondWet(m.x,m.z),"actual soft ground");
            return g;
        }
        public static void InfectedTrackChecks()
        {
            var g=InfectedTrail();var m=g.infectedTracks[0];float life=m.life;
            g.enemies.Clear();g.Advance(2);Need(m.life<life-2,"real rain washes prints");
            g.Advance(10);Need(g.infectedTracks.Count==0,"finite marks expire");
            g=At(-90,49,740);var e=new Infected(9934,g.X+4,g.Z){intent=Intent.Hunt,memory=30,tx=g.X,tz=g.Z};g.enemies.Add(e);
            for(int i=0;i<45;i++)g.Think(.05f,false);
            Need(g.infectedTracks.Count==0,"dry ordinary soil does not fabricate prints");
            g=Frost();g.minutes=310;e=new Infected(9934,g.X+4,g.Z){intent=Intent.Hunt,memory=30,tx=g.X,tz=g.Z};g.enemies.Add(e);
            for(int i=0;i<45;i++)g.Think(.05f,false);
            Need(g.infectedTracks.Count>=2&&g.infectedTracks.TrueForAll(mark=>mark.frost),"actual cold outdoor movement compresses frost");
            g.enemies.Clear();g.minutes=329;g.Advance(2);Need(g.infectedTracks.Count==0,"real warming clears cold impressions");

            Console.WriteLine("Infected trails: accepted nearby walking, separate bounded wet soil marks, real rain decay, expiry and dry exclusion passed");
        }
        public static Expedition DirtyClothes()
        {
            var g=At(-90,49,450);for(int i=0;i<180;i++)g.Step((i/30)%2==0?1:-1,(i/30)%2==0?1:-1,false,false,false,.05f);
            Need(g.playerGrime>=20,"actual repeated wet soil walking soils clothing");
            return g;
        }
        public static void GrimeChecks()
        {
            var g=DirtyClothes();float dirt=g.playerGrime;g.Advance(35);Need(g.playerGrime==dirt&&g.mudBootSteps==0,"lasting garment dirt independent of fading bootprints");
            var sink=g.shelter.Find(Fixture.Sink);Need(g.CleanClothes(sink)=="Find a safe reachable wash fixture","no remote washing");
            g.X=g.CameraX=sink.X;g.Z=g.CameraZ=sink.Z+.7f;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            while(g.bag.Take(Item.Water)){}Need(g.CleanClothes(sink)=="Need one clean water"&&g.playerGrime==dirt,"no free cleaning");
            g.bag.Add(Item.Water);float time=g.MealNow;Need(g.CleanClothes(sink)=="Clothes cleaned"&&g.bag.Count(Item.Water)==0&&g.playerGrime<dirt&&g.MealNow==time+8,"actual local paid washing and elapsed time");
            Console.WriteLine("Garment grime: actual wet walking, persistent dirt, safe local paid clean water and original boot carry passed");
        }
        public static void Run()
        {
            GrimeChecks();
            FrostChecks();FrostPrintChecks();MudChecks();DeerTrackChecks();DeerHerdRegroupChecks();InfectedTrackChecks();
            var g=At(8,10);Need(g.CurrentFootGround==FootGround.Pavement&&OneStep(g)=="step","actual dry road keeps base cue");
            g=At(-90,49);Need(g.CurrentFootGround==FootGround.Grass&&OneStep(g)=="stepGrass","actual soft outdoor ground");
            g=At(8,10,450);Need(g.CurrentFootGround==FootGround.WetPavement&&OneStep(g)=="stepWet","actual rain on roadway");
            g=At(-90,49,450);Need(g.CurrentFootGround==FootGround.WetGrass&&OneStep(g)=="stepMud","actual rain on exposed soft ground");
            g=At(1,0);Need(g.CurrentFootGround==FootGround.Interior&&OneStep(g)=="stepIndoor","actual shelter flooring");
            g=At(Reedwater.PierStart+.55f,Reedwater.Z);Need(g.CurrentFootGround==FootGround.Boardwalk&&OneStep(g)=="stepBoardwalk","actual wooden boardwalk");
            g=At(Reedwater.X+8.7f,Reedwater.Z+1.64f);Need(g.CurrentFootGround==FootGround.Water&&OneStep(g)=="splash","existing actual wading splash retained");
            foreach(float x in new[]{8,-90})
            {
                g=At(x,x==8?10:49);var e=new Infected(9934,x,g.Z+3.6f){stagger=999};
                Need(g.Clear(g.X,g.Z,e.x,e.z)&&!g.obstacles.Exists(b=>b.Overlaps(e.x,e.z)),"actual unobstructed receiver position");
                g.enemies.Add(e);OneStep(g);
                if(x==8)Need(e.intent==Intent.Investigate&&e.tx==g.X&&e.tz==g.Z,"actual hard road footsteps reach nearby listener");
                else Need(e.intent==Intent.Idle,"same gap on real grass below hearing radius");
            }
            g=At(3.4f,0);g.Open=false;g.Refresh(true);int blocked=0;
            g.Sound=(name,x,z)=>{if(name.StartsWith("step"))blocked++;};
            for(int i=0;i<35;i++)g.Step(1,-1,false,false,false,.05f);
            float stopX=g.X,stopZ=g.Z;blocked=0;
            for(int i=0;i<40;i++)g.Step(1,-1,false,false,false,.05f);
            Need(g.Range(stopX,stopZ)<.001f&&blocked==0,"held movement into actual closed door emits no phantom footsteps");
            for(int mode=0;mode<3;mode++)
            {
                int a=Count(30,mode==1,mode==2),b=Count(60,mode==1,mode==2),c=Count(120,mode==1,mode==2);
                Need(a>0&&Math.Abs(a-b)<=1&&Math.Abs(a-c)<=1,"same actual two-second cadence across 30/60/120 fps: "+a+"/"+b+"/"+c);
            }
            Need(FootstepSurfaces.Radius(FootGround.Pavement,false,false,1)==4&&
                FootstepSurfaces.Radius(FootGround.Pavement,true,false,1)==13&&
                Math.Abs(FootstepSurfaces.Radius(FootGround.Pavement,false,true,1)-1.4f)<.001f,
                "legacy hard-road stealth radii unchanged");
            Need(FootstepSurfaces.Radius(FootGround.Water,false,true,.7f)<FootstepSurfaces.Radius(FootGround.Water,false,true,1)&&
                FootstepSurfaces.Radius(FootGround.Boardwalk,false,true,1)>FootstepSurfaces.Radius(FootGround.Grass,false,true,1),
                "skill and physical surfaces compose with crouching");
            Console.WriteLine("Footstep surfaces: actual dry/wet road, grass, interior, boardwalk and wading cues; real acoustic contrast, blocked silence and stable 30/60/120FPS cadence passed");
        }
    }
}
