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
        public static Expedition CareScene()
        {
            var g=CornerScene();g.enemies.Clear();var p=g.camp.people[0];
            p.relationshipEvidence=Resident.BondRescue;g.thirst=92;g.hungerPerHour=g.thirstPerHour=g.fatiguePerHour=0;
            return g;
        }
        static bool Care(Expedition g)=>g.noticeTime>0&&g.notice.Contains("You should drink some water");
        public static void CareChecks()
        {
            var g=CareScene();var p=g.camp.people[0];int water=g.bag.Count(Item.Water);float thirst=g.thirst;
            Tick(g);Need(Care(g)&&g.notice=="Linh • You should drink some water"&&p.order==Order.Follow&&g.bag.Count(Item.Water)==water&&g.thirst==thirst,"bonded actual nearby follower notices real player thirst, no free aid or order change");
            g.noticeTime=0;Tick(g);Need(!Care(g),"no spam while need persists");
            g.thirst=30;Tick(g);g.hunger=90;g.noticeTime=0;Tick(g);
            Need(g.noticeTime<=.1f||!g.notice.Contains("find something to eat"),"changed condition respects group cooldown");
            bool heard=false;
            for(int i=0;i<660&&!heard;i++){Tick(g);heard=g.noticeTime>0&&g.notice.Contains("We should find something to eat");}
            Need(heard,"new actual need may be raised after quiet group cooldown");
            g=CareScene();g.Tell("Existing urgent notice");Tick(g);Need(g.notice=="Existing urgent notice","never overwrites actual notice");
            g.noticeTime=0;Tick(g);Need(Care(g),"deferred group advice");
            g=CareScene();g.camp.people[0].relationshipEvidence=0;Tick(g);Need(!Care(g),"not an unbonded stranger");
            g=CareScene();g.camp.people[0].thirst=90;Tick(g);Need(!Care(g),"companion urgent own needs precede player advice");
            g=CareScene();g.camp.people[0].order=Order.Stay;Tick(g);Need(!Care(g),"explicit stay respected");
            g=CareScene();g.camp.people[0].level=Parcel.PoliceFloor;Tick(g);Need(!Care(g),"another floor not heard");
            g=CareScene();g.Open=false;g.Refresh(true);Tick(g);Need(!Care(g),"closed actual wall and door prevent advice");
            g=CareScene();g.bleeding=1;Tick(g);Need(g.notice=="Linh • You need to stop that bleeding","important actual injury takes precedence over thirst");
            g=CareScene();g.thirst=30;g.mealUpset=45;Tick(g);Need(g.notice=="Linh • Let's slow down for a while","actual known food discomfort prompts supportive advice");
            g=CareScene();g.enemies.Add(new Infected(9922,5.8f,3.2f));Tick(g);Need(!Care(g),"actual combat/threat takes precedence");
            Console.WriteLine("Companion advice: actual bonded nearby follower responds to player needs without free aid, occlusion/floor/orders, group priority and real meal upset");
        }
        public static Expedition QuietScene(out Resident follower,out Infected enemy,bool front=false)
        {
            var g=new Expedition{X=8,Z=10,CameraX=8,CameraZ=10,Open=true,minutes=780,scares=false,silence=999};
            g.camp.claimed=true;g.camp.nextRaid=99;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            follower=g.camp.people[0];follower.joined=follower.seen=follower.team=true;follower.x=8;follower.z=13;
            follower.level=0;follower.armed=false;follower.order=Order.Avoid;
            enemy=new Infected(9938,8,front?16:18){gazeX=0,gazeZ=front?-1:1};g.enemies.Add(enemy);
            var resident=follower;var infected=enemy;
            Need(g.Clear(resident.x,resident.z,infected.x,infected.z)&&!g.obstacles.Exists(b=>b.Overlaps(resident.x,resident.z)||b.Overlaps(infected.x,infected.z)),
                "real exposed road and ordinary infected direct sightline");
            return g;
        }
        public static void QuietChecks()
        {
            var g=QuietScene(out var p,out var e);
            g.Step(0,0,false,true,false,.05f);
            Need(g.QuietCompanion(p)&&e.intent!=Intent.Hunt&&p.order==Order.Avoid&&p.activity=="Moving quietly",
                "actual crouching Avoid follower outside close detection is quiet without changing explicit order");
            g.Step(0,0,false,false,false,.05f);
            Need(!g.QuietCompanion(p)&&e.intent==Intent.Hunt&&e.quarry==p.id+1,"standing player restores original follower perception");
            g.Step(0,0,false,true,false,.05f);
            Need(e.intent==Intent.Hunt&&e.quarry==p.id+1,"already acquired real hunter is not magically forgotten");
            g=QuietScene(out p,out e,true);g.Step(0,0,false,true,false,.05f);
            Need(e.intent==Intent.Hunt&&e.quarry==p.id+1,"actual nearby frontal danger detects quiet companion");
            g=QuietScene(out p,out e);p.order=Order.Follow;g.Step(0,0,false,true,false,.05f);
            Need(!g.QuietCompanion(p)&&e.intent==Intent.Hunt,"explicit Follow retains original AI visibility");
            g=QuietScene(out p,out e);p.order=Order.Attack;g.Step(0,0,false,true,false,.05f);
            Need(!g.QuietCompanion(p),"explicit attack never reduced to quiet stealth");
            Console.WriteLine("Quiet companion: actual Avoid formation/crouch, rear/distance perception, real front and existing hunt, Follow/Attack preservation passed");
        }
        public static void Run()
        {
            QuietChecks();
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
            CareChecks();
            Console.WriteLine("Companion warnings: authored corner LOS, low morale, bounded group conversation, urgent needs, hidden/dead/floor and explicit orders passed");
        }
    }
}
