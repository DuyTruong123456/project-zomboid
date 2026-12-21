using System;
namespace Greywood
{
    public static class CallerRelayChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Caller relay: "+why);}
        public static Expedition ResidentRoad(out Infected caller,out Infected ally)
        {
            var g=new Expedition{X=8,Z=10,CameraX=8,CameraZ=10,Open=true,minutes=600,scares=false,silence=999};
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();g.camp.claimed=true;
            var p=g.camp.people[0];p.joined=true;p.x=8;p.z=17.8f;
            caller=Infected.Wild(9932,8,16,InfectedVariant.Caller);ally=new Infected(9933,8,27);
            g.enemies.Add(caller);g.enemies.Add(ally);
            float cx=caller.x,cz=caller.z,ax=ally.x,az=ally.z;
            Need(!g.obstacles.Exists(b=>b.Overlaps(cx,cz)||b.Overlaps(ax,az)||b.Overlaps(p.x,p.z))&&
                g.VisualClear(cx,cz,p.x,p.z)&&g.Clear(cx,cz,ax,az),"actual road resident and audible ally");
            return g;
        }
        public static Expedition PoliceCall(out Infected caller,out Infected ally)
        {
            var g=new Expedition{level=Parcel.PoliceFloor,X=-14.14f,Z=-78.08f,Open=true,minutes=780,scares=false};
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            caller=Infected.Wild(9932,-15.84f,-78.08f,InfectedVariant.Caller,Parcel.PoliceFloor);
            ally=new Infected(9933,-12.9821167f,-76.43f){level=Parcel.PoliceFloor};g.enemies.Add(caller);g.enemies.Add(ally);
            Need(g.VisualClear(caller.x,caller.z,g.X,g.Z)&&!g.VisualClear(ally.x,ally.z,g.X,g.Z)&&!g.VisualClear(ally.x,ally.z,caller.x,caller.z),"real detention walls separate ally and sighted player");
            return g;
        }
        public static void Run()
        {
            var g=ResidentRoad(out var c,out var a);var p=g.camp.people[0];int calls=0;
            g.Sound=(cue,x,z)=>{if(cue=="caller"){Need(x==c.x&&z==c.z,"actual source");calls++;}};
            float ax=a.x,az=a.z;g.Think(.05f,true);
            Need(c.intent==Intent.Hunt&&c.quarry==p.id+1&&c.Calling&&calls==1,"Caller reacts to actually visible resident, not hidden player");
            Need(a.intent==Intent.Investigate&&a.tx==8&&a.tz==16&&a.heardWeight>0&&a.tz!=p.z,"ally hears actual caller location, not resident position");
            Need(Expedition.Distance(ax,az,a.x,a.z)<.35f,"physical movement");
            for(int i=0;i<8;i++)g.Think(.05f,true);
            Need(calls==1&&c.callDelay>11,"existing bounded vocal cooldown prevents relay spam");
            g=PoliceCall(out c,out a);g.Think(.05f,false);
            Need(c.intent==Intent.Hunt&&c.callDelay==12&&a.heardWeight>0&&
                Expedition.Distance(a.tx,a.tz,-13.347084f,-76.64072f)<.025f&&
                Expedition.Distance(a.tx,a.tz,c.x,c.z)>.7f,"actual two-wall relay is approximate, not hidden actor coordinates");
            g=ResidentRoad(out c,out a);g.Noise(a.x,a.z,24,"alarm");float tx=a.tx,tz=a.tz;
            g.Think(.05f,true);Need(c.callDelay==12&&a.tx==tx&&a.tz==tz,"weaker distant call cannot overwrite stronger existing cue");
            g=ResidentRoad(out c,out a);a.level=Parcel.PoliceFloor;g.Think(.05f,true);
            Need(c.callDelay==12&&a.intent==Intent.Idle,"no omniscient other-floor relay");
            g=ResidentRoad(out c,out a);a.injury=Affliction.Ambush;g.Think(.05f,true);
            Need(a.Hidden&&a.intent==Intent.Idle,"hidden scripted ambush remains dormant");
            g=ResidentRoad(out c,out a);g.scares=true;a.regional.Begin(new[]{8f,29f},4);g.Think(.05f,true);
            Need(a.heardWeight==0&&a.regional.Active,"existing regional route not overridden");
            g=ResidentRoad(out c,out a);a.raidAssignment=1;g.Think(.05f,true);
            Need(a.heardWeight==0,"raid assignment not redirected by relay");
            g=ResidentRoad(out c,out a);g.camp.people[0].joined=false;g.Think(.05f,true);
            Need(c.callDelay==0&&a.heardWeight==0,"no call when survivor is not actually acquired");
            Console.WriteLine("Caller relay: actual resident sight, road source, precise acoustic priority, real two-wall detention estimate, cooldown, hidden/floor/region/raid negatives passed");
        }
    }
}
