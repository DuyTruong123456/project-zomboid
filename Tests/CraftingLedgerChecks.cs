using System;
using System.Linq;
using Greywood;
public static class CraftingLedgerChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Craft ledger: "+why);}
    public static Expedition Fresh()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);At(g,0,0,0);return g;
    }
    public static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
    public static void Legacy()
    {
        var g=Fresh();g.bag.Add(Item.Cloth);g.bag.limit=g.bag.Load;
        float before=g.MealNow;Need(!g.PreviewCraft(CraftRecipeId.Salve).Ready&&g.ExecuteCraft(CraftRecipeId.Salve)=="Missing ingredients in pack"&&g.bag.Count(Item.Cloth)==1&&g.MealNow==before&&g.crafts==0,"blocked recipe no partial consumption");
        g.bag.limit=24;g.bag.Add(Item.Herbs);g.bag.limit=g.bag.Load;
        Need(g.PreviewCraft(CraftRecipeId.Salve).Ready&&g.PreviewCraft(CraftRecipeId.Salve).Minutes==13,"preview stages real inputs freeing capacity");
        g.Craft(0);Need(g.bag.Count(Item.Antiseptic)==1&&g.bag.Count(Item.Cloth)==0&&g.bag.Count(Item.Herbs)==0&&g.crafts==1&&Math.Abs(g.MealNow-before-13)<.01f,"legacy real atomic output/time");
        g.bag.limit=50;g.bag.Add(Item.Wood,2);g.bag.Add(Item.Parts);g.boards=2;before=g.MealNow;g.Craft(1);
        Need(g.reinforcement==1&&g.boards==3&&g.crafts==2&&Math.Abs(g.MealNow-before-12)<.01f,"legacy door reinforcement preserved");
        g.bag.Add(Item.Radio);g.bag.Add(Item.Parts,2);Need(g.PreviewCraft(CraftRecipeId.Signal).Reason=="Survive the first night first","original signal milestone");
        g.Craft(2);Need(!g.transmitted&&g.bag.Count(Item.Radio)==1,"blocked mission craft no input cost");
        g.rested=true;g.Craft(2);Need(g.transmitted&&g.bag.Count(Item.Radio)==0&&g.bag.Count(Item.Parts)==0&&g.crafts==3,"original mission signal flag preserved");
        g.bag.Add(Item.Wood);g.bag.Add(Item.Cloth);g.bag.Add(Item.Parts);g.Craft(3);
        Need(g.fishingRig&&g.SkillXP(PlayerSkill.Workshop)==1&&g.crafts==4,"original fishing rig and practice exactly once");
        g.Craft(3);Need(g.crafts==4&&g.SkillXP(PlayerSkill.Workshop)==1,"already crafted no repeat");
    }
    public static void NewRecipes()
    {
        var g=Fresh();g.bag.Add(Item.Cloth);var r=g.PreviewCraft(CraftRecipeId.Dressing);
        Need(r.Ready&&r.Minutes==8&&g.bag.Count(Item.Cloth)==1,"read-only preview");
        float start=g.MealNow;int bandages=g.bag.Count(Item.Bandage);
        Need(g.ExecuteCraft(CraftRecipeId.Dressing)=="Field dressing prepared"&&g.bag.Count(Item.Bandage)==bandages+1&&g.bag.Count(Item.Cloth)==0&&Math.Abs(g.MealNow-start-8)<.01f&&g.crafts==0,"actual finite dressing");
        g=Fresh();g.bag=new Pack{limit=90};g.bag.Add(Item.Bandage,4);g.bag.Add(Item.Cloth,2);
        foreach(var item in new[]{Item.Food,Item.Water,Item.Wood,Item.Parts,Item.Herbs,Item.Radio,Item.Axe,Item.Antiseptic,Item.Knife,Item.Hammer})g.bag.Add(item);
        Need(g.bag.counts.All(n=>n>0),"full slots fixture");start=g.MealNow;
        Need(g.PreviewCraft(CraftRecipeId.Dressing).Reason=="Free pack space for the result"&&g.ExecuteCraft(CraftRecipeId.Dressing)=="Free pack space for the result"&&g.bag.Count(Item.Cloth)==2&&g.bag.Count(Item.Bandage)==4&&g.MealNow==start,"full pack atomic failure");
        g=Fresh();g.bag.Add(Item.Cloth);At(g,0,25,25);Need(!g.PreviewCraft(CraftRecipeId.Dressing).Ready,"no remote portable crafting");
        var bench=g.parcels.SelectMany(h=>h.items).First(o=>o.kind==Fixture.Workbench&&o.house.zone!=4);
        At(g,bench.house.Level,bench.X+1.1f,bench.Z);
        Need(g.PreviewCraft(CraftRecipeId.Dressing).Ready&&g.ExecuteCraft(CraftRecipeId.Dressing)=="Field dressing prepared","actual nearby world workbench");
        g=Fresh();At(g,0,0,-6);Need(g.DrawWater().Contains("Jug")&&g.camp.jug==4,"actual raw water");
        var oven=g.parcels.SelectMany(h=>h.items).First(o=>o.kind==Fixture.Oven&&o.house.Power);
        At(g,oven.house.Level,oven.X+1.1f,oven.Z);
        Need(g.PreviewCraft(CraftRecipeId.TravelWater).Ready,"actual powered oven recipe");
        int water=g.bag.Count(Item.Water),limit=g.bag.limit;g.bag.limit=g.bag.Load;start=g.MealNow;
        Need(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Free pack space for the result"&&g.camp.jug==4&&g.bag.Count(Item.Water)==water&&g.MealNow==start,"raw jug unaffected when output blocked");
        g.bag.limit=limit;Need(g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.camp.jug==3&&g.bag.Count(Item.Water)==water+1&&Math.Abs(g.MealNow-start-10)<.01f,"actual finite boiler conversion");
        var breaker=oven.house.Find(Fixture.Panel);At(g,breaker.house.Level,breaker.X-.7f,breaker.Z);g.Act(breaker,"Switch off");
        At(g,oven.house.Level,oven.X+1.1f,oven.Z);Need(g.PreviewCraft(CraftRecipeId.TravelWater).Reason=="Oven needs continuous power","real oven power loss");
        g=Fresh();At(g,0,0,-6);g.DrawWater();g.bag.Add(Item.Wood);
        At(g,0,Foxglove.RingX+1.6f,Foxglove.RingZ);
        Need(g.TendFieldFire("Add fuel")=="Campfire lit"&&g.fieldFireFuel==120,"actual fueled fire");
        water=g.bag.Count(Item.Water);start=g.MealNow;
        Need(g.PreviewCraft(CraftRecipeId.TravelWater).Ready&&g.ExecuteCraft(CraftRecipeId.TravelWater)=="Travel water boiled"&&g.fieldFireFuel<120&&g.camp.jug==3&&g.bag.Count(Item.Water)==water+1&&Math.Abs(g.MealNow-start-10)<.01f,"actual finite campfire fuel elapsed");
    }
    static void GarmentSalvage()
    {
        var g=Fresh();g.bag=new Pack();g.gear[1]=(int)Item.Coat+1;g.damage[1]=37;
        Need(g.ExecuteCraft(CraftRecipeId.SalvageCoat)=="Need a spare garment in pack"&&g.damage[1]==37,"equipped garment never consumed");
        Need(g.bag.Insert(Item.Coat,17)&&g.bag.Insert(Item.Coat,88)&&g.bag.Insert(Item.Jeans,65),"real distinct spare garments");
        float start=g.MealNow;var before=InventorySortChecks.Sequence(g.bag);int xp=g.SkillXP(PlayerSkill.Workshop);
        Need(g.PreviewCraft(CraftRecipeId.SalvageCoat).Ready&&InventorySortChecks.Sequence(g.bag)==before,"read-only reclamation preview");
        Need(g.ExecuteCraft(CraftRecipeId.SalvageCoat)=="Spare garment reclaimed as cloth"&&g.bag.Count(Item.Coat)==1&&g.bag.Count(Item.Cloth)==1&&
            g.bag.wear[Array.FindIndex(g.bag.ids,i=>i==(int)Item.Coat)]==17&&g.damage[1]==37&&g.SkillXP(PlayerSkill.Workshop)==xp&&Math.Abs(g.MealNow-start-12)<.01f,"actual most worn spare coat reclaimed, good spare/equipped preserved");
        start=g.MealNow;Need(g.ExecuteCraft(CraftRecipeId.SalvageJeans)=="Spare garment reclaimed as cloth"&&g.bag.Count(Item.Jeans)==0&&g.bag.Count(Item.Cloth)==2&&Math.Abs(g.MealNow-start-10)<.01f,"finite worn jeans output");
        At(g,-90,50,0);before=InventorySortChecks.Sequence(g.bag);start=g.MealNow;
        Need(!g.PreviewCraft(CraftRecipeId.SalvageCoat).Ready&&InventorySortChecks.Sequence(g.bag)==before&&start==g.MealNow,"remote reclamation refused with stock and time intact");
        Console.WriteLine("Spare garment reclamation: finite worst-wear-first pack-only coat and jeans, actual workshop/time, no equipped damage or free output passed");
    }
    public static void Run()
    {
        var results=CraftingLedger.Search("cloth");Need(results.Exists(r=>r.Id==CraftRecipeId.Salve)&&results.Exists(r=>r.Id==CraftRecipeId.Dressing)&&results.Exists(r=>r.Id==CraftRecipeId.FishingRig),"search actual ingredient");
        Need(CraftingLedger.Search("bandage").Single().Id==CraftRecipeId.Dressing&&CraftingLedger.Search("raw jug").Single().Id==CraftRecipeId.TravelWater,"search output and special raw input");
        Need(CraftingLedger.Search("   ").Count==12&&CraftingLedger.Pages(12)==4&&CraftingLedger.Search("not a recipe at all").Count==0,"browse and empty filter");
        Need(CraftingLedger.Normalize("BĂNG GẠC")=="bang gac","accent independent search");
        string TranslatePreservation(string t)=>t switch {"Preserved fish meal"=>"Suất cá bảo quản","Preserved venison meal"=>"Suất thịt nai bảo quản",_=>t};
        Need(CraftingLedger.Search("suat ca bao quan",TranslatePreservation).Single().Id==CraftRecipeId.PreserveFish&&CraftingLedger.Search("suat thit nai bao quan",TranslatePreservation).Single().Id==CraftRecipeId.PreserveVenison,"short Vietnamese noun must not match unrelated English campfire tag");
        Legacy();NewRecipes();GarmentSalvage();
        Console.WriteLine("Craft ledger: real metadata search, legacy signal/frame/rig/salve, atomic full-pack checks, reachable workbench dressing and actual powered oven/campfire water passed");
    }
}
