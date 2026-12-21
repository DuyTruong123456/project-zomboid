using System;
namespace Greywood
{
    public static class ListenerOrientChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Listener orientation: "+why);}
        public static Expedition RoadListener(out Infected e,bool listener=true)
        {
            var g=new Expedition{X=8,Z=10,CameraX=8,CameraZ=10,Open=true,minutes=600,scares=false,silence=999};
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            e=listener?Infected.Wild(9961,8,21,InfectedVariant.Listener):new Infected(9961,8,21);
            Need(!g.obstacles.Exists(b=>b.Overlaps(8,21)||b.Overlaps(8,16))&&g.Clear(e.x,e.z,8,16),
                "actual clear road and distant audible cue");
            g.enemies.Add(e);g.Noise(8,16,6,"step");return g;
        }
        public static Expedition PoliceListener(out Infected e)
        {
            var g=new Expedition{level=Parcel.PoliceFloor,X=-15.84f,Z=-78.08f,Open=true,minutes=780,scares=false};
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            e=Infected.Wild(9962,-12.9821167f,-76.43f,InfectedVariant.Listener,Parcel.PoliceFloor);
            g.enemies.Add(e);g.Noise(g.X,g.Z,8,"step");return g;
        }
        public static void Run()
        {
            var g=RoadListener(out var e);float x=e.x,z=e.z,life=e.memory,initial=e.listenerOrientTime;
            Need(e.intent==Intent.Investigate&&e.ListeningForCue&&e.tx==8&&e.tz==16&&initial>.35f,"actual weak/distant road cue starts bounded initial orientation");
            float firstGaze=e.gazeX;bool turned=false;
            for(int i=0;i<4;i++)
            {
                g.Think(.05f,true);
                Need(e.x==x&&e.z==z&&e.intent==Intent.Investigate&&e.ListeningForCue,"orientation remains planted on actual road");
                turned|=Math.Abs(e.gazeX-firstGaze)>.02f;
            }
            Need(turned&&e.memory<life-.15f,"visible direction scan consumes existing memory budget");
            float remaining=e.listenerOrientTime;g.Noise(8,16,6,"step");
            Need(e.listenerOrientTime==remaining,"same accepted cue does not extend pause");
            g.Noise(8,15.5f,8,"step");
            Need(e.tx==8&&e.tz==15.5f&&e.listenerOrientTime==remaining,"stronger accepted weak cue redirects without extending");
            for(int i=0;i<18;i++)g.Think(.05f,true);
            Need(!e.ListeningForCue&&e.intent==Intent.Investigate&&Expedition.Distance(x,z,e.x,e.z)>.35f,"after short pause listener physically follows real cue");

            g=RoadListener(out e,false);x=e.x;z=e.z;
            Need(!e.ListeningForCue&&e.intent==Intent.Investigate,"ordinary infected audible behavior unchanged");
            g.Think(.05f,true);Need(Expedition.Distance(x,z,e.x,e.z)>.04f,"classic immediately moves");
            g=RoadListener(out e);g.Noise(8,16,24,"alarm");x=e.x;z=e.z;
            Need(!e.ListeningForCue&&e.intent==Intent.Investigate,"strong accepted alarm immediately releases orientation");
            g.Think(.05f,true);Need(Expedition.Distance(x,z,e.x,e.z)>.04f,"strong cue actual movement immediately");

            g=PoliceListener(out e);x=e.x;z=e.z;
            Need(e.ListeningForCue&&Math.Abs(e.listenerOrientTime-Infected.ListenerOrientMax)<.001f&&
                Expedition.Distance(e.tx,e.tz,-13.347084f,-76.64072f)<.025f&&
                !g.VisualClear(g.X,g.Z,e.x,e.z),"actual two-wall police cue remains approximate and starts longer orientation");
            float tx=e.tx,tz=e.tz;
            for(int i=0;i<10;i++)
            {
                g.Think(.05f,true);Need(e.ListeningForCue&&e.intent==Intent.Investigate&&e.x==x&&e.z==z&&e.tx==tx&&e.tz==tz,"muffled cue preserves initial planted phase");
            }
            bool swept=false;
            for(int i=0;i<60;i++){g.Think(.05f,true);swept|=e.sweeping;Need(!(e.tx==g.X&&e.tz==g.Z),"no exact hidden player target through police walls");}
            Need(!e.ListeningForCue&&swept,"ordinary bounded post-arrival search remains separate");

            g=RoadListener(out e);bool found=false;
            for(int i=0;i<12&&!found;i++)
            {
                float angle=i*(float)Math.PI/6,a=e.x+1.7f*(float)Math.Cos(angle),b=e.z+1.7f*(float)Math.Sin(angle);
                if(g.obstacles.Exists(o=>o.Overlaps(a,b))||!g.VisualClear(e.x,e.z,a,b))continue;
                g.X=a;g.Z=b;found=true;
            }
            Need(found,"actual free point for current direct sight");
            g.Refresh(true);g.Think(.05f,false);Need(!e.ListeningForCue&&e.intent==Intent.Hunt&&e.tx==g.X&&e.tz==g.Z,"current player sight immediately wins over pause");
            g=RoadListener(out e);g.camp.claimed=true;
            var p=g.camp.people[0];p.joined=true;p.x=e.x;p.z=e.z-1.5f;p.level=0;
            Need(g.VisualClear(e.x,e.z,p.x,p.z)&&!g.obstacles.Exists(o=>o.Overlaps(p.x,p.z)),"real nearby resident sightline");
            g.Think(.05f,true);Need(!e.ListeningForCue&&e.intent==Intent.Hunt&&e.quarry==p.id+1,"real resident pursuit immediately wins");

            g=BloodTraceChecks.NearbyClue(out e);e.variant=InfectedVariant.Listener;g.Think(.05f,true);
            Need(e.lastBloodTrace>0&&e.intent==Intent.Investigate&&!e.ListeningForCue,"actual bleeding trace is not misclassified as a sound");
            g.Noise(e.x,e.z,8,"step");Need(!e.ListeningForCue&&e.heardWeight>0&&e.tx==e.x&&e.tz==e.z,
                "real sound supersedes existing weak trace without needless initial orientation");
            g=new Expedition{Open=true,minutes=600,scares=false,silence=999};g.enemies.Clear();
            var lower=g.ByKey(Parcel.Mercy);var aStair=lower.Find(Fixture.Stairs);var bStair=lower.above.Find(Fixture.Stairs);
            g.level=lower.above.Level;g.X=bStair.X-.7f;g.Z=bStair.Z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            e=Infected.Wild(9964,aStair.X-.85f,aStair.Z,InfectedVariant.Listener);g.enemies.Add(e);
            g.Noise(g.X,g.Z,32,"interference");Need(e.stair.Active&&!e.ListeningForCue,"actual strong other-floor cue retains real stair queue without orient pause");

            g=RoadListener(out e);e.intent=Intent.Idle;e.listenerOrientTime=e.listenerOrientCooldown=0;
            g.Noise(8,20,6,"step");
            Need(e.intent==Intent.Investigate&&!e.ListeningForCue,"very near sound requires no distant orienting");
            g=RoadListener(out e);e.intent=Intent.Idle;e.listenerOrientTime=e.listenerOrientCooldown=0;e.regional.Begin(new[]{8f,24f},4);
            g.Noise(8,16,6,"step");Need(!e.ListeningForCue,"scripted regional movement avoids new pause");
            e.listenerOrientTime=99;e.listenerOrientCooldown=99;e.NormalizeVariant();
            Need(e.listenerOrientTime==0&&e.listenerOrientCooldown==0,"invalid saved pause and cooldown sanitized");
            Console.WriteLine("Listener orientation: actual road and muffled police cue, planted scan, bounded memory, repeated/strong cue priority, classic/near/visible/escort/regional and save guards passed");
        }
    }
}
