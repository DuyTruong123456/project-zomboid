using System;
namespace Greywood
{
    public static class ColdRoomChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Cold room: "+why);}
        public static Expedition Home(int day,float minute,bool switched=true)
        {
            var g=new Expedition{day=day,minutes=minute,X=0,Z=0,Open=false,scares=false,silence=999,chill=80,wetness=20};
            g.enemies.Clear();g.camp.nextRaid=999;g.shelter.Find(Fixture.Panel).state.on=switched;
            g.Refresh(true);g.Travel(0);return g;
        }
        public static void Run()
        {
            var live=Home(137,1050);var down=Home(137,1050,false);var open=Home(137,1050);open.Open=true;
            Need(live.ColdRoomStatus==""&&down.ColdRoomStatus=="Unheated room"&&open.ColdRoomStatus=="Drafty room","actual sealed and switched climate states");
            live.Advance(20);down.Advance(20);open.Advance(20);
            Need(live.chill<down.chill-3&&Math.Abs(down.chill-open.chill)<.01f&&down.chill<80,"actual slower indoor recovery, no new damage/cold accumulation");
            var whole=Home(137,1070);var sliced=Home(137,1070);
            whole.Advance(20);for(int i=0;i<20;i++)sliced.Advance(1);
            Need(!whole.ShelterMainsAvailable&&whole.ColdRoomStatus=="Unheated room"&&Math.Abs(whole.chill-sliced.chill)<.03f,"exact actual scheduled boundary equivalence");
            var powered=Home(1,1050);var powerless=Home(1,1050,false);
            powered.Advance(20);powerless.Advance(20);
            Need(Math.Abs(powered.chill-powerless.chill)<.001f&&powerless.ColdRoomStatus=="","original early start unchanged");
            var g=Home(137,740);var h=g.ByKey(43);g.X=g.CameraX=h.x;g.Z=g.CameraZ=h.z;g.Refresh(true);g.Travel(0);
            h.Find(Fixture.Panel).state.on=true;
            Need(g.ColdRoomStatus=="","actual alternate ordinary home on staggered grid");
            g.minutes=780;Need(g.ColdRoomStatus=="Unheated room","actual Willow separate outage state");
            Console.WriteLine("Cold rooms: actual sealed/unpowered/drafty rooms, modest winter recovery, exact time-slice boundary and unchanged warm-season start passed");
        }
    }
}
