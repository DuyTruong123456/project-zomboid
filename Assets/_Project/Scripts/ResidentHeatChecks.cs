using System;
namespace Greywood
{
    public static class ResidentHeatChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Resident heat: "+why);}
        static Expedition Street(float x,float z)
        {
            var g=new Expedition{X=x,Z=z,CameraX=x,CameraZ=z,Open=true,scares=false,silence=999,minutes=780};g.enemies.Clear();
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();return g;
        }
        static Resident Ally(Expedition g,float x,float z,Order order,float tx,float tz)
        {
            var p=g.camp.people[0];p.joined=p.team=p.seen=true;p.x=x;p.z=z;p.level=g.level;p.order=order;p.aimX=tx;p.aimZ=tz;return p;
        }
        public static Expedition WreckDetour()
        {
            var g=Street(13.76f,-9);Ally(g,5.56f,-9,Order.Move,13.76f,-9);return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        static void Safe(Expedition g,Resident p,Blaze f,float x,float z)
        {
            Need(p.Gap(f.x,f.z)>=2.849f,"actual step remains beyond emergency heat boundary");
            Need(!g.obstacles.Exists(o=>o.Overlaps(p.x,p.z)),"resident does not clip authored geometry");
            Need(p.Gap(x,z)<=.34f,"physical movement only");
        }
        public static void Run()
        {
            int routes=0;float worst=99;
            for(int i=0;i<24;i++)
            {
                var g=Street(5,-5);var f=g.fires[0];
                float a=(float)Math.Cos(i*Math.PI/12),b=(float)Math.Sin(i*Math.PI/12);
                float sx=f.x+4.1f*a,sz=f.z+4.1f*b,tx=f.x-4.1f*a,tz=f.z-4.1f*b;
                g.X=tx;g.Z=tz;g.Refresh(true);g.Travel(0);g.Plant();
                if(g.obstacles.Exists(o=>o.Overlaps(sx,sz)||o.Overlaps(tx,tz)))continue;
                var p=Ally(g,sx,sz,Order.Move,tx,tz);
                for(int n=0;n<480&&p.Gap(tx,tz)>=.45f;n++)
                {
                    float x=p.x,z=p.z;Tick(g);Safe(g,p,f,x,z);
                    Need(p.activity!="Escaping heat","planned detour does not oscillate into emergency escape");
                    worst=Math.Min(worst,p.Gap(f.x,f.z));
                }
                Need(p.Gap(tx,tz)<.45f&&p.order==Order.Move&&p.aimX==tx&&p.aimZ==tz,"actual explicit Move reaches unaffected order destination");
                routes++;
            }
            Need(routes==18&&worst>=2.90f,"all 18 real free opposite directions keep a genuine clearance margin");

            var follow=WreckDetour();var friend=follow.camp.people[0];var fire=follow.fires[0];
            friend.order=Order.Follow;
            for(int n=0;n<360&&friend.Gap(follow.X,follow.Z)>3;n++)
            {
                float x=friend.x,z=friend.z;Tick(follow);Safe(follow,friend,fire,x,z);
            }
            Need(friend.order==Order.Follow&&friend.Gap(follow.X,follow.Z)<3,"actual formation follower reaches player around fire");

            var blocked=Street(12.66f,-9);fire=blocked.fires[0];friend=Ally(blocked,5.56f,-9,Order.Move,11.86f,-9);
            Need(!blocked.obstacles.Exists(o=>o.Overlaps(friend.aimX,friend.aimZ)),"goal is real free road, blocked only by active heat");
            for(int n=0;n<400;n++){float x=friend.x,z=friend.z;Tick(blocked);Safe(blocked,friend,fire,x,z);}
            Need(friend.Gap(friend.aimX,friend.aimZ)>.4f&&friend.order==Order.Move,"hazardous destination is legitimately held, not silently retargeted");
            blocked.camp.jug=2;
            Need(blocked.ReachFire()==fire,"actual player can reach blaze from safe nearby road");
            blocked.Douse();blocked.Douse();Need(fire.charred&&blocked.camp.jug==0,"actual paid suppression removes only active hazard");
            for(int n=0;n<220&&friend.Gap(friend.aimX,friend.aimZ)>.45f;n++)Tick(blocked);
            Need(friend.Gap(friend.aimX,friend.aimZ)<.45f&&friend.order==Order.Move,"same held destination becomes accessible when fire genuinely out");

            var escape=Street(8,-6);fire=escape.fires[0];friend=Ally(escape,8,-9,Order.Stay,8,-9);
            float first=friend.Gap(fire.x,fire.z),prior=first;
            for(int n=0;n<60&&friend.Gap(fire.x,fire.z)<2.85f;n++)
            {
                float x=friend.x,z=friend.z;Tick(escape);
                Need(friend.Gap(fire.x,fire.z)>=prior-.0002f&&friend.Gap(x,z)<=.151f,"existing emergency escape takes only legal outward steps");
                Need(!escape.obstacles.Exists(o=>o.Overlaps(friend.x,friend.z)),"escape does not enter wreck/structure");
                prior=friend.Gap(fire.x,fire.z);
            }
            Need(prior>=2.85f&&prior>first&&friend.order==Order.Stay,"urgent self-preservation leaves heat without cancelling Stay order");
            float px=friend.x,pz=friend.z;for(int n=0;n<25;n++)Tick(escape);
            Need(friend.Gap(px,pz)<.001f,"Stay resumes after danger is clear");
            var station=Street(16,-14);var house=station.ByKey(Parcel.FireStation);var log=house.Find(Fixture.Note);
            station.X=log.X+.6f;station.Z=log.Z;station.Refresh(true);station.Travel(0);
            station.Act(log,"Inspect");fire=station.fires.Find(f=>f.building==Parcel.FireStation);
            Need(fire.Active,"ordinary dispatch interaction activates real station fire");
            var upper=house.above;station.level=upper.Level;station.X=fire.x;station.Z=fire.z;station.Refresh(true);
            bool found=false;
            for(int n=0;n<16&&!found;n++)
            {
                float angle=n*(float)Math.PI/8,x=fire.x+2.05f*(float)Math.Cos(angle),z=fire.z+2.05f*(float)Math.Sin(angle);
                if(upper.Contains(x,z)&&!station.obstacles.Exists(o=>o.Overlaps(x,z)))
                {station.X=x;station.Z=z;found=true;}
            }
            Need(found,"actual free upper floor point above active ground blaze");
            station.Refresh(true);station.Travel(0);station.Plant();station.enemies.Clear();
            friend=Ally(station,station.X,station.Z,Order.Stay,station.X,station.Z);px=friend.x;pz=friend.z;
            Tick(station);Need(friend.activity!="Escaping heat"&&friend.Gap(px,pz)<.001f,"ground blaze does not magically alter upper-floor order");
            Console.WriteLine("Resident heat: "+routes+" authored wreck detours, minimum clearance "+worst+", follower, blocked order, real suppression and emergency release passed");
        }
    }
}
