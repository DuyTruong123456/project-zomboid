using System;
namespace Greywood
{
    public static class NapChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Nap: "+why);}
        public static Expedition Shelter(bool damp=false)
        {
            var g=new Expedition{minutes=750,X=-2.9f,Z=1.8f,CameraX=-2.9f,CameraZ=1.8f,Open=false,boards=2,scares=false,silence=999,
                fatigue=65,health=78,hunger=15,thirst=15,Energy=.2f,wetness=damp?70:0,chill=damp?65:0};
            g.enemies.Clear();g.camp.nextRaid=99;g.Refresh(true);g.Travel(0);g.Plant();return g;
        }
        public static bool Stand(Expedition g,Fitting f)
        {
            for(float r=.75f;r<1.9f;r+=.15f)for(int k=0;k<24;k++)
            {
                float a=k*(float)Math.PI/12,x=f.X+r*(float)Math.Cos(a),z=f.Z+r*(float)Math.Sin(a);
                if(!f.house.Contains(x,z))continue;
                g.level=f.house.Level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.enemies.Clear();
                if(g.inside==f.house&&f.house.Sight(x,z,f.X,f.Z)&&!g.obstacles.Exists(o=>o.Overlaps(x,z)))return true;
            }
            return false;
        }
        public static Expedition FortCot(out Fitting cot)
        {
            var g=Shelter();var site=g.ByKey(Parcel.MilitaryAidStore);cot=site.Find(Fixture.Bed);
            site.Find(Fixture.Door).state.boarded=true;site.Find(Fixture.Window).state.boarded=true;
            Need(Stand(g,cot),"actual safe reachable Fort aid cot");g.fatigue=65;g.wetness=g.chill=0;
            return g;
        }
        static void FortPadding()
        {
            var baseline=FortCot(out var raw);float before=baseline.MealNow;
            Need(Expedition.NapBaseRelief(raw)==26&&baseline.TakeNap(raw)=="One-hour nap complete"&&Math.Abs(baseline.MealNow-before-60)<.01f,"actual unpadded aid cot rest");
            var g=FortCot(out var cot);g.bag=new Pack();before=g.MealNow;
            Need(g.PadReliefCot(cot)=="Need one cloth for padding"&&g.MealNow==before&&!cot.state.padded,"missing material no mutation");
            g.bag.Add(Item.Cloth);int points=g.SkillPointsEarned;
            Need(g.PadReliefCot(cot)=="Relief cot padded"&&cot.state.padded&&g.bag.Count(Item.Cloth)==0&&Math.Abs(g.MealNow-before-8)<.01f&&g.SkillPointsEarned==points,"actual paid local cot upgrade");
            before=g.MealNow;Need(g.PadReliefCot(cot)=="Cot already padded or unavailable"&&g.MealNow==before,"no repeated padding");
            g.fatigue=65;g.wetness=g.chill=0;
            Need(Expedition.NapBaseRelief(cot)==32&&g.TakeNap(cot)=="One-hour nap complete"&&g.fatigue<baseline.fatigue-5&&g.health==78,"actual padded mattress improves finite rest only");
            Need(g.RestoreCounty()&&g.ByKey(Parcel.MilitaryAidStore).Find(Fixture.Bed).state.padded,"existing fixture change restored exactly");
            Console.WriteLine("Fort relief cot padding: one actual cloth, eight safe minutes, visible-state save, no duplicate, real improved rest and original health economy passed");
        }
        static void BabyRest()
        {
            var home=Shelter();home.minutes=240;
            var nearby=new Infected(60000,-2.6f,2.4f);
            home.enemies.Add(nearby);float start=home.MealNow;
            Need(home.TakeNap().StartsWith("Secure")&&home.MealNow==start,"ordinary nearby infected still prevent a nap");
            home.Sleep();
            Need(!home.rested&&home.MealNow==start&&home.boards==2,"ordinary nearby infected still prevent sleeping");
            home.difficulty=Expedition.BabyDifficulty;home.MaintainBabyNeeds();
            Need(home.TakeNap()=="One-hour nap complete"&&Math.Abs(home.MealNow-start-60)<.01f&&home.hunger==0&&home.thirst==0,
                "real stationary Baby infected do not prevent a safe timed nap");
            home.Sleep();
            Need(home.rested&&home.boards==2&&home.hunger==0&&home.thirst==0&&
                home.enemies.Count==1&&nearby.x==-2.6f&&nearby.z==2.4f&&home.notice=="Dawn · The barricade is intact",
                "real Baby dawn advances tutorial without phantom claw damage or attacker");
            var g=Shelter();var h=g.ByKey(19);var bed=h.Find(Fixture.Bed);
            h.Find(Fixture.Door).state.boarded=true;h.Find(Fixture.Window).state.boarded=true;
            Need(Stand(g,bed),"ordinary safe bed with real nearby actor");
            var e=new Infected(60001,bed.X,bed.Z){level=h.Level};g.enemies.Add(e);start=g.MealNow;
            Need(g.TakeNap(bed).StartsWith("Secure"),"ordinary bedroom infected still block nap");
            g.Act(bed,"Sleep");Need(g.MealNow==start,"ordinary bedroom infected still block full sleep");
            g.difficulty=Expedition.BabyDifficulty;g.MaintainBabyNeeds();g.fatigue=65;
            Need(g.TakeNap(bed)=="One-hour nap complete"&&Math.Abs(g.MealNow-start-60)<.01f,"real ordinary bed allows Baby nap");
            start=g.MealNow;g.Act(bed,"Sleep");
            Need(Math.Abs(g.MealNow-start-240)<.01f&&g.hunger==0&&g.thirst==0&&e.hp>0&&e.x==bed.X&&e.z==bed.Z,
                "real Baby bedroom sleep advances normal four hours, passive actor unchanged");
            h.Find(Fixture.Door).state.boarded=false;h.Find(Fixture.Door).state.open=true;start=g.MealNow;
            g.fatigue=65;Need(g.TakeNap(bed).StartsWith("Secure")&&g.MealNow==start,"Baby still requires safe secure bed");
            Console.WriteLine("Baby rest: actual ordinary and tutorial beds, stationary infected, no phantom dawn damage, no need loss, genuine hazards preserved.");
        }
        public static void Run()
        {
            FortPadding();BabyRest();
            var dry=Shelter();var wet=Shelter(true);
            float before=dry.MealNow;
            Need(dry.TakeNap()=="One-hour nap complete"&&Math.Abs(dry.MealNow-before-60)<.01f,"actual one-hour safe nap");
            Need(dry.health==78&&dry.Energy>=.75f&&dry.fatigue<40&&dry.hunger>15&&dry.thirst>15&&!dry.rested&&dry.boards==2&&dry.enemies.Count==0,"real metabolism, relief, no dawn spawn or health reward");
            Need(wet.TakeNap()=="One-hour nap complete"&&wet.fatigue>dry.fatigue+8,"damp cold nap less restorative");
            var blocked=Shelter();blocked.Open=true;before=blocked.MealNow;
            Need(blocked.TakeNap().StartsWith("Secure")&&blocked.MealNow==before,"open unsafe house refused");
            blocked.Open=false;blocked.bleeding=1;Need(blocked.TakeNap().StartsWith("Secure"),"bleeding unsafe");
            blocked.bleeding=0;blocked.thirst=94;Need(blocked.TakeNap()=="Eat and drink before napping"&&blocked.MealNow==before,"cannot sleep into dehydration");
            blocked.thirst=15;blocked.fatigue=5;Need(blocked.TakeNap()=="Not tired enough to nap"&&blocked.MealNow==before,"no spam when rested");
            var g=Shelter();var h=g.ByKey(19);var bed=h.Find(Fixture.Bed);var couch=h.Find(Fixture.Sofa);
            Need(g.TakeNap(bed).StartsWith("Secure"),"remote furniture refused");
            h.Find(Fixture.Door).state.boarded=true;h.Find(Fixture.Window).state.boarded=true;
            Need(Stand(g,bed),"actual reachable proper bed");
            g.fatigue=65;before=g.MealNow;g.Act(bed,Expedition.NapAction);
            Need(g.notice=="One-hour nap complete"&&Math.Abs(g.MealNow-before-60)<.01f,"actual fixture action secured bed");
            float bedFatigue=g.fatigue;
            Need(Stand(g,couch),"actual reachable proper sofa");
            g.fatigue=65;g.wetness=g.chill=0;g.Act(couch,Expedition.NapAction);
            Need(g.notice=="One-hour nap complete"&&g.fatigue>bedFatigue+5,"actual sofa less restorative than bed");
            Console.WriteLine("Nap: actual safe bed and sofa, finite clock/metabolism, wetness comfort, guarded unsafe/rested/thirst and unchanged tutorial passed");
        }
    }
    public static class SleepQualityChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Sleep quality: "+why);}
        public static Expedition Home(bool cold)
        {
            var g=NapChecks.Shelter(cold);g.minutes=240;g.day=cold?137:1;
            if(cold){g.wetness=g.chill=100;g.shelter.Find(Fixture.Panel).state.on=false;}
            g.enemies.Clear();return g;
        }
        public static Expedition ColdSleep()
        {
            var g=Home(true);float time=g.MealNow;g.Sleep();
            Need(Math.Abs(g.MealNow-time-120)<.01f&&g.lastSleepQuality>=2&&g.fatigue>10&&g.fatigue<=28,"actual sustained cold/wet night gives bounded remaining fatigue "+g.lastSleepQuality+" / "+g.fatigue);
            Need(g.rested&&g.boards==1&&g.health==100&&g.Energy==1,"same original dawn milestone, healing, stamina and board cost");return g;
        }
        public static void Run()
        {
            var dry=Home(false);float time=dry.MealNow;dry.Sleep();Need(dry.lastSleepQuality==1&&dry.fatigue==0&&dry.rested&&dry.boards==1&&dry.health==100&&dry.Energy==1&&Math.Abs(dry.MealNow-time-120)<.01f,"ordinary warm original sleep identical");
            var cold=ColdSleep();int quality=cold.lastSleepQuality;time=cold.MealNow;
            cold.Open=true;cold.Sleep();Need(cold.lastSleepQuality==quality&&cold.MealNow==time,"unsafe retry cannot overwrite historical sleep");
            var away=NapChecks.Shelter(true);away.day=137;away.minutes=420;away.wetness=away.chill=100;
            var house=away.ByKey(19);var bed=house.Find(Fixture.Bed);house.Find(Fixture.Door).state.boarded=true;house.Find(Fixture.Window).state.boarded=true;house.Find(Fixture.Panel).state.on=false;
            Need(NapChecks.Stand(away,bed),"actual secured ordinary bed");time=away.MealNow;away.Act(bed,"Sleep");
            Need(Math.Abs(away.MealNow-time-240)<.01f&&away.lastSleepQuality>=2&&away.fatigue>0&&away.fatigue<=28&&!away.rested&&away.health==78&&away.Energy==1,"actual four-hour cold bedroom, no tutorial healing or board bonus");
            var warm=Home(false);warm.lastSleepQuality=0;warm.TakeNap();Need(warm.lastSleepQuality==0,"short nap remains separate from full sleep history");
            cold.lastSleepQuality=999;cold.RestorePlayerMood();Need(cold.lastSleepQuality==3,"bounded saved quality");
            Console.WriteLine("Sleep quality: measured actual full sleep exposure, bounded fatigue, unchanged warm/tutorial sleep, real ordinary bed, guarded unsafe and nap distinction passed");
        }
    }
    public static class MoodChatChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Mood chat: "+why);}
        public static Expedition Rescued()
        {
            var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();g.camp.claimed=true;g.camp.nextRaid=99;
            for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
            void At(float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
            var p=g.camp.people[0];p.x=2;p.z=-8;p.level=0;At(2,-7);g.Recruit(p,"Talk");
            while(g.bag.Take(Item.Water)){}g.bag.Add(Item.Water);
            Need(g.Recruit(p,"Help")=="Ready to travel","actual paid help");
            g.Recruit(p,"Follow");At(5,0);for(int i=0;i<180&&!p.joined;i++)g.Step(0,0,false,false,false,1f/30);
            Need(p.joined&&p.RelationshipLevel==1,"actual physical escort arrival");
            At(0,0);p.x=p.z=.8f;p.job=Duty.Rest;g.playerBoredom=75;
            g.enemies.Clear();return g;
        }
        public static void Run()
        {
            var g=Rescued();var p=g.camp.people[0];float time=g.MealNow;
            p.job=Duty.Farmer;Need(!g.MoodChatAvailable(p)&&g.ChatForComfort(p).StartsWith("Find")&&g.MealNow==time,"busy worker refused");
            p.job=Duty.Rest;p.level=449;Need(!g.MoodChatAvailable(p),"other floor refused");p.level=0;
            p.x=12;Need(!g.MoodChatAvailable(p),"remote survivor refused");p.x=.8f;
            p.team=true;Need(!g.MoodChatAvailable(p),"active teammate refused");p.team=false;
            g.Open=true;Need(!g.MoodChatAvailable(p),"open shelter refused");g.Open=false;
            int points=g.SkillPointsEarned,bond=p.RelationshipLevel,load=g.bag.Load;
            Need(g.MoodChatAvailable(p),"actual real rest and proximity");
            Need(g.ChatForComfort(p)=="Conversation eased your boredom"&&Math.Abs(g.MealNow-time-10)<.01f&&g.playerBoredom==51,"finite ten minute chat and relief");
            Need(g.SkillPointsEarned==points&&p.RelationshipLevel==bond&&g.bag.Load==load,"no invented rewards or player stock");
            time=g.MealNow;Need(g.ChatForComfort(p)=="Already chatted for comfort today"&&g.MealNow==time,"shared daily limit");
            g.moodChatDay=999;g.RestorePlayerMood();Need(g.moodChatDay==g.day,"legacy bounded restore");
            Console.WriteLine("Mood chat: real rescued resident, same room and rest, ten minute conversation, finite relief, daily guard and no rewards passed");
        }
    }

}
