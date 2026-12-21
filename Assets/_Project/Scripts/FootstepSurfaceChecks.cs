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
        public static void Run()
        {
            FrostChecks();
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
