using System;
namespace Greywood
{
    public static class StairTrafficChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Stair traffic: "+why);}
        static Expedition Setup(int id,out Fitting a,out Fitting b)
        {
            var g=new Expedition{scares=false,silence=999,minutes=780,Open=true,X=0,Z=0,CameraX=0,CameraZ=0};g.enemies.Clear();
            var h=g.ByKey(id);a=h.Find(Fixture.Stairs);b=h.above.Find(Fixture.Stairs);g.Refresh(true);g.Travel(0);g.Plant();return g;
        }
        static Infected Walker(int id,Fitting source)
        {
            var e=new Infected(id,source.X,source.Z){level=source.house.Level,intent=Intent.Investigate,memory=30};
            e.stair.Begin(source.house.id,55);return e;
        }
        public static Expedition MercyOpposed()
        {
            var g=Setup(Parcel.Mercy,out var a,out var b);
            g.enemies.Add(Walker(9911,a));
            var p=g.camp.people[0];p.joined=p.team=p.seen=true;p.order=Order.Follow;p.level=b.house.Level;p.x=b.X;p.z=b.Z;
            p.stair.Begin(b.house.id,55);
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        public static void Run()
        {
            var g=MercyOpposed();var e=g.enemies[0];var p=g.camp.people[0];
            float x=p.x,z=p.z;bool yielded=false,firstArrived=false,secondTraversed=false;
            for(int i=0;i<750&&(e.stair.Active||p.stair.Active);i++)
            {
                float ex=e.x,ez=e.z,px=p.x,pz=p.z;
                bool ef=e.stair.InFlight,pf=p.stair.InFlight;
                Tick(g);
                Need(!(e.stair.InFlight&&p.stair.InFlight),"opposite actors never enter same flight together");
                if(p.stair.Active&&!p.stair.InFlight&&p.Gap(x,z)>.75f)yielded=true;
                if(e.level!=0)firstArrived=true;
                if(p.stair.InFlight)secondTraversed=true;
                if(ef&&e.stair.InFlight)Need(Expedition.Distance(ex,ez,e.x,e.z)<.06f,"infected flight physical displacement");
                if(!pf&&p.stair.Active&&!p.stair.InFlight)Need(p.Gap(px,pz)<.09f,"resident physical yield displacement");
            }
            Need(yielded&&firstArrived&&secondTraversed&&p.level==0&&!p.stair.Active,"Mercy resident stages aside and both cross actual flight");
            g=Setup(Parcel.Police,out var a,out var b);var first=Walker(9912,a);var opposite=Walker(9913,b);var follower=Walker(9914,a);
            g.enemies.AddRange(new[]{first,opposite,follower});
            bool oppositeCrossed=false,followerCrossed=false;
            for(int i=0;i<900&&(first.stair.Active||opposite.stair.Active||follower.stair.Active);i++)
            {
                Tick(g);
                Need(!(opposite.stair.InFlight&&(first.stair.InFlight||follower.stair.InFlight)),"Police flight has no opposing overlap");
                if(opposite.stair.InFlight)oppositeCrossed=true;
                if(follower.stair.InFlight&&oppositeCrossed)followerCrossed=true;
            }
            Need(first.level==b.house.Level&&opposite.level==a.house.Level&&oppositeCrossed&&followerCrossed&&follower.stair.InFlight&&follower.stair.progress>.9f,
                "opposite queue obtains turn before later same-direction follower, which waits at occupied final landing");
            first.hp=0;for(int i=0;i<60&&follower.stair.Active;i++)Tick(g);
            Need(follower.level==b.house.Level&&!follower.stair.Active,"cleared landing allows the last walker to finish");

            g=Setup(Parcel.Mercy,out a,out b);first=Walker(9915,a);opposite=Walker(9916,a);g.enemies.AddRange(new[]{first,opposite});
            bool together=false;for(int i=0;i<180;i++){Tick(g);if(first.stair.InFlight&&opposite.stair.InFlight){together=true;Need(first.stair.progress>=opposite.stair.progress,"same direction queue ordered");}}
            Need(together,"same-direction use still allowed");

            g=Setup(Parcel.Mercy,out a,out b);first=Walker(9917,a);first.stair.progress=.25f;
            first.x=a.X+(b.X-a.X)*.25f;first.z=a.Z+(b.Z-a.Z)*.25f;g.enemies.Add(first);
            float dx=a.X-b.X,dz=a.Z-b.Z,length=Expedition.Distance(a.X,a.Z,b.X,b.Z);
            float r=(dx+dz)*.707107f/length,u=(dz-dx)*.707107f/length;
            g.level=b.house.Level;g.X=b.X-dx/length*.40f;g.Z=b.Z-dz/length*.40f;
            g.Refresh(true);g.Travel(0);g.Plant();g.noticeTime=0;
            for(int i=0;i<20;i++){g.Step(r,u,false,false,false,.05f);Need(!g.WalkingStairs,"player is not admitted against incoming flow");}
            Need(g.notice.Contains("stair flight to clear"),"visible player step-back guidance");
            for(int i=0;i<28;i++)g.Step(-1,1,false,false,false,.05f);
            Need(g.Range(b.X,b.Z)>.83f,"player can walk away from queued destination");
            for(int i=0;i<260&&first.stair.Active;i++)Tick(g);
            Need(!first.stair.Active&&first.level==b.house.Level,"player step-back releases incoming physical flight");
            var county=new Expedition();int routes=0;
            foreach(var h in county.parcels)if(h.above!=null)foreach(bool reverse in new[]{false,true})
            {
                g=Setup(h.id,out a,out b);
                first=Walker(9920,reverse?b:a);opposite=Walker(9921,reverse?a:b);
                g.enemies.AddRange(new[]{first,opposite});
                for(int i=0;i<600&&(first.stair.Active||opposite.stair.Active);i++)
                {
                    Tick(g);Need(!(first.stair.InFlight&&opposite.stair.InFlight),"no opposite overlap "+h.id+"/"+reverse);
                }
                Need(first.level==(reverse?a.house.Level:b.house.Level)&&opposite.level==(reverse?b.house.Level:a.house.Level),
                    "both clear authored route "+h.id+"/"+reverse+" state "+first.stair.progress+"/"+opposite.stair.progress);
                routes++;

                // Resume a physical player flight with an opposite queued
                // infected on the destination tread (old-save/noise edge).
                g=Setup(h.id,out a,out b);
                var src=reverse?b:a;var dst=reverse?a:b;
                dx=dst.X-src.X;dz=dst.Z-src.Z;length=Expedition.Distance(src.X,src.Z,dst.X,dst.Z);
                r=(dx+dz)*.707107f/length;u=(dz-dx)*.707107f/length;
                g.level=src.house.Level;g.stairSource=src.house.id;g.stairProgress=.25f;g.climb=.75f;
                g.X=src.X+dx*.25f;g.Z=src.Z+dz*.25f;g.Refresh(true);g.Travel(0);g.Plant();
                opposite=Walker(9922,dst);g.enemies.Add(opposite);
                for(int i=0;i<500&&g.WalkingStairs;i++)
                {
                    g.Step(r,u,false,false,false,.05f);
                    Need(!(g.WalkingStairs&&opposite.stair.InFlight),"opposite waiter never boards against resumed player "+h.id+"/"+reverse);
                }
                Need(!g.WalkingStairs&&g.level==dst.house.Level,"opposite waiter clears player landing safety radius "+h.id+"/"+reverse+" progress:"+g.stairProgress+" actor gap:"+Expedition.Distance(opposite.x,opposite.z,dst.X,dst.Z)+" actor:"+opposite.x+","+opposite.z+" landing:"+dst.X+","+dst.Z);
            }
            Need(routes==72,"all authored flights both directions");
            Console.WriteLine("Stair traffic: real Mercy/Police opposing crossings, collision-respecting yielding, fair waiting and same-direction following, player step-back and all 72 authored route directions passed");
        }
    }
}
