using System;
namespace Greywood
{
    public static class CompanionAlertChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Companion alert: "+why);}
        public static Expedition CornerScene()
        {
            var g=new Expedition{X=2,Z=0,CameraX=2,CameraZ=0,Open=true,minutes=780,scares=false,silence=999};
            g.camp.claimed=true;g.camp.nextRaid=99;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            var p=g.camp.people[0];p.joined=p.seen=p.team=true;p.x=5.8f;p.z=0;p.level=0;p.armed=false;p.order=Order.Follow;
            g.enemies.Add(new Infected(9921,5.8f,3.2f));g.noticeTime=0;
            return g;
        }
        static void Tick(Expedition g)=>g.Step(0,0,false,false,false,.05f);
        static bool Alert(Expedition g)=>g.noticeTime>0&&(g.notice.Contains("Infected around the corner")||g.notice.Contains("We should fall back"));
        public static void Run()
        {
            var g=CornerScene();var p=g.camp.people[0];var e=g.enemies[0];
            Need(g.Clear(g.X,g.Z,p.x,p.z)&&g.Clear(p.x,p.z,e.x,e.z)&&!g.Clear(g.X,g.Z,e.x,e.z),"authored open-door corner creates asymmetric direct sight");
            float x=p.x,z=p.z;Tick(g);
            Need(Alert(g)&&g.notice=="Linh • Infected around the corner","actual nearby follower warns of seen but occluded infected");
            Need(p.order==Order.Follow&&p.Gap(x,z)<.4f,"warning does not override explicit order or move actor unnaturally");
            g.noticeTime=0;Tick(g);Need(!Alert(g),"no repeated warning while same contact remains");
            g.enemies.Clear();for(int i=0;i<85;i++)Tick(g);
            // Restore the authored test positions after actual quiet simulation.
            p.x=5.8f;p.z=0;g.enemies.Add(new Infected(9922,5.8f,3.2f));g.noticeTime=0;Tick(g);
            Need(!Alert(g),"brief new sighting respects group cooldown");
            g.enemies.Clear();for(int i=0;i<510;i++)Tick(g);
            p.x=5.8f;p.z=0;g.enemies.Add(new Infected(9923,5.8f,3.2f));g.noticeTime=0;Tick(g);
            Need(Alert(g),"genuine new encounter after cooldown can be reported");
            g=CornerScene();p=g.camp.people[0];g.Tell("Existing urgent notice");Tick(g);Need(g.notice=="Existing urgent notice","never overwrites current notice");
            g.noticeTime=0;Tick(g);Need(Alert(g),"delayed warning can still be delivered while contact is visible");
            g=CornerScene();p=g.camp.people[0];p.thirst=78;Tick(g);Need(!Alert(g),"real water need takes priority");
            g=CornerScene();p=g.camp.people[0];p.bleedRate=.5f;Tick(g);Need(!Alert(g),"bleeding need takes priority");
            g=CornerScene();p=g.camp.people[0];p.level=Parcel.PoliceFloor;Tick(g);Need(!Alert(g),"no warning from another floor");
            g=CornerScene();p=g.camp.people[0];g.enemies[0].hp=0;Tick(g);Need(!Alert(g),"dead threat does not warn");
            g=CornerScene();p=g.camp.people[0];g.enemies[0].injury=Affliction.Ambush;Tick(g);Need(!Alert(g),"hidden ambush does not warn magically");
            foreach(var order in new[]{Order.Stay,Order.Hold,Order.Return,Order.Attack})
            {
                g=CornerScene();p=g.camp.people[0];p.order=order;Tick(g);Need(!Alert(g),"does not distract from explicit "+order+" order");
            }
            g=CornerScene();p=g.camp.people[0];p.morale=20;Tick(g);Need(g.notice=="Linh • We should fall back","low morale follower requests retreat only during direct threat");
            g=CornerScene();p=g.camp.people[0];p.morale=20;g.enemies.Clear();Tick(g);Need(!Alert(g),"no threat means no retreat request");
            Console.WriteLine("Companion warnings: authored corner LOS, low morale, bounded group conversation, urgent needs, hidden/dead/floor and explicit orders passed");
        }
    }
}
