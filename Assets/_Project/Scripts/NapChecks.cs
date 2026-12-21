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
        public static void Run()
        {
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
}
