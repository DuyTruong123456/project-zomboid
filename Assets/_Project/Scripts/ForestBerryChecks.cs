using System;
namespace Greywood
{
    public static class ForestBerryChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Wild berry: "+why);}
        public static Expedition Starter()=>new Expedition{scares=false,silence=999,minutes=750,hungerPerHour=0,thirstPerHour=0,fatiguePerHour=0};
        public static void At(Expedition g,int i)
        {
            var n=ForestBerries.Nodes[i];
            for(int j=0;j<16;j++)
            {
                float a=j*(float)Math.PI/8,x=n.x+.86f*(float)Math.Cos(a),z=n.z+.86f*(float)Math.Sin(a);
                g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
                if(!g.obstacles.Exists(b=>b.Overlaps(x,z))&&g.inside==null&&!g.ShoreWading&&g.Clear(x,z,n.x,n.z)&&g.ForestPrompt.Contains("berries",StringComparison.OrdinalIgnoreCase))return;
            }
            throw new Exception($"Wild berry: no actual approach at {n.x},{n.z}; prompt {g.ForestPrompt}");
        }
        public static void Run()
        {
            var county=County.Generate();
            foreach(var n in ForestBerries.Nodes)Need(ForestBerries.ClearSite(county,n.x,n.z),$"actual clear legal riparian trail patch {n.x},{n.z}");
            var g=Starter();g.bag=new Pack();Need(!g.BerryPatchKnown(0)&&!g.BerryPatchKnown(1)&&g.BerryMapLabel(0)=="","undiscovered patches absent");At(g,0);Need(g.ForestPrompt=="E   Gather wild berries","actual summer harvest prompt");
            g.Step(0,0,false,false,true,.016f);Need(g.BerryGathering&&g.BerryPatchKnown(0)&&!g.BerryPatchKnown(1)&&g.BerryMapLabel(0)=="Berry patch • ripe","physical observation and actual timed gather");
            g.Step(1,0,false,false,false,.05f);Need(!g.BerryGathering&&g.bag.Count(Item.Berries)==0&&g.BerriesReady(0),"moving interrupts without finite harvest");
            At(g,0);g.Step(0,0,false,false,true,.016f);
            for(int i=0;i<120&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
            Need(g.bag.Count(Item.Berries)==2&&!g.BerriesReady(0)&&g.berryReady[0]==g.day+2&&g.BerryMapLabel(0)=="Berry patch • picked","two real summer servings and two-day regrowth");
            int slot=Array.IndexOf(g.bag.ids,(int)Item.Berries);
            Need(slot>=0&&g.bag.FreshPerishableCount(Item.Berries,g.MealNow)==2&&g.bag.PerishableDeadline(slot)>g.MealNow+Expedition.BerryLifetime-2,"exact actual finite freshness");
            g.hunger=50;g.thirst=50;g.Consume(Item.Berries,slot);
            Need(g.bag.Count(Item.Berries)==1&&g.hunger==38&&g.thirst==46,"actual one fresh serving consumed");
            var p=new Pack();Need(g.bag.TransferOne(p,slot)&&p.FreshPerishableCount(Item.Berries,g.MealNow)==1,"individual freshness transferred");
            var stale=Starter();stale.bag=new Pack();Need(stale.bag.AddPerishable(Item.Berries,stale.MealNow-1),"old berry fixture");stale.hunger=50;stale.Consume(Item.Berries);
            Need(stale.hunger==50&&stale.bag.Count(Item.Berries)==1,"spoiled fruit cannot be consumed");
            g.day+=2;Need(g.BerriesReady(0),"local game-day regrowth");At(g,1);g.Step(0,0,false,false,false,.05f);Need(g.ForestPrompt=="E   Gather wild berries"&&g.BerryPatchKnown(1),"second physical patch observed");
            g.day=108; // advance calendar to December in the default fictional start
            while(g.CalendarDate.Season!=CountySeason.Winter)g.day++;
            Need(!g.BerriesReady(1)&&g.ForestPrompt=="Berries out of season"&&g.BerryMapLabel(1)=="Berry patch • dormant","winter no artificial harvest");
            Console.WriteLine("Wild berries: two physical safe forest patches, real cancel, finite yield/regrowth, individual expiry, consumption and seasonal dormancy");
        }
    }
}
