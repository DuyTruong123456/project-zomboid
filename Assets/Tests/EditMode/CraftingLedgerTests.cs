using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class CraftingLedgerTests
{
    static Expedition Fresh()
    {
        var g=new Expedition{scares=false,silence=999,minutes=750};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);At(g,0,0,0);return g;
    }
    static void At(Expedition g,int level,float x,float z)
    {g.level=level;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);}
    [Test] public void EnglishAndAccentInsensitiveVietnameseSearchUseActualIngredientsAndOutputs()
    {
        Assert.AreEqual(12,CraftingLedger.Search("").Count);Assert.AreEqual(4,CraftingLedger.Pages(12));
        Assert.True(CraftingLedger.Search("cloth").Exists(r=>r.Id==CraftRecipeId.FishingRig));
        Assert.AreEqual(CraftRecipeId.Dressing,CraftingLedger.Search("bandage").Single().Id);
        Assert.AreEqual(CraftRecipeId.TravelWater,CraftingLedger.Search("raw jug").Single().Id);
        Assert.AreEqual(CraftRecipeId.Dressing,CraftingLedger.Search("bang gac",s=>FieldLocalization.Translate(s,true)).Single().Id);
        Assert.AreEqual(CraftRecipeId.TravelWater,CraftingLedger.Search("nuoc tho",s=>FieldLocalization.Translate(s,true)).Single().Id);
        Assert.Zero(CraftingLedger.Search("no matching nonexistent recipe").Count);
        foreach(string label in new[]{"Crafting ledger","CRAFTING LEDGER","Search recipe, output or ingredient","Field dressing","Boiled travel water","Craft recipe","Recipe unavailable","Pack & jug / required"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
    [Test] public void ShortVietnameseRecipeNounsDoNotMatchUnrelatedEnglishTagPrefixes()
    {
        string Vi(string key)=>FieldLocalization.Translate(key,true);
        Assert.AreEqual(CraftRecipeId.PreserveFish,CraftingLedger.Search("suat ca bao quan",Vi).Single().Id);
        Assert.AreEqual(CraftRecipeId.PreserveVenison,CraftingLedger.Search("suat thit nai bao quan",Vi).Single().Id);
        Assert.AreEqual(CraftRecipeId.PreserveMixedFruit,CraftingLedger.Search("suat qua rung hon hop bao quan",Vi).Single().Id);
        FoodPreservationChecks.MixedForestPreserve();
        Assert.True(CraftingLedger.Search("campfire").Count>=2);
        Assert.True(CraftingLedger.Search("ca",Vi).Count>=1); // single-word partial searches still supported
    }
    [Test] public void SpareGarmentReclamationUsesMostWornAndNeverEquipped()
    {
        var g=Fresh();g.bag=new Pack();g.gear[1]=(int)Item.Coat+1;g.damage[1]=41;
        Assert.AreEqual("Need a spare garment in pack",g.ExecuteCraft(CraftRecipeId.SalvageCoat));
        Assert.True(g.bag.Insert(Item.Coat,14));Assert.True(g.bag.Insert(Item.Coat,91));
        float start=g.MealNow;Assert.AreEqual("Spare garment reclaimed as cloth",g.ExecuteCraft(CraftRecipeId.SalvageCoat));
        Assert.AreEqual(1,g.bag.Count(Item.Coat));Assert.AreEqual(1,g.bag.Count(Item.Cloth));Assert.AreEqual(14,g.bag.wear[Array.FindIndex(g.bag.ids,i=>i==(int)Item.Coat)]);
        Assert.AreEqual(41,g.damage[1]);Assert.AreEqual(12,g.MealNow-start,.01f);
        Assert.AreEqual(CraftRecipeId.SalvageCoat,CraftingLedger.Search("thu hoi vai tu ao khoac du phong",s=>FieldLocalization.Translate(s,true)).Single().Id);
    }
    [Test] public void AtomicLegacyAndUsefulNewRecipeOutputsPersist()
    {
        var g=Fresh();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g.bag.Add(Item.Cloth);g.bag.Add(Item.Herbs);g.bag.limit=g.bag.Load;float before=g.MealNow;
            Assert.True(g.PreviewCraft(CraftRecipeId.Salve).Ready);g.Craft(0);
            Assert.AreEqual(1,g.bag.Count(Item.Antiseptic));Assert.Zero(g.bag.Count(Item.Cloth));Assert.Zero(g.bag.Count(Item.Herbs));
            Assert.AreEqual(13,g.MealNow-before,.01f);Assert.AreEqual(1,g.crafts);
            g.bag.limit=50;g.bag.Add(Item.Radio);g.bag.Add(Item.Parts,2);
            Assert.False(g.PreviewCraft(CraftRecipeId.Signal).Ready);g.Craft(2);Assert.False(g.transmitted);Assert.AreEqual(1,g.bag.Count(Item.Radio));
            g.rested=true;g.Craft(2);Assert.True(g.transmitted);Assert.AreEqual(2,g.crafts);
            g.bag.Add(Item.Wood);g.bag.Add(Item.Cloth);g.bag.Add(Item.Parts);g.Craft(3);
            Assert.True(g.fishingRig);Assert.AreEqual(3,g.crafts);Assert.AreEqual(1,g.SkillXP(PlayerSkill.Workshop));
            g.bag.Add(Item.Cloth);int bands=g.bag.Count(Item.Bandage);
            Assert.AreEqual("Field dressing prepared",g.ExecuteCraft(CraftRecipeId.Dressing));Assert.AreEqual(bands+1,g.bag.Count(Item.Bandage));Assert.AreEqual(3,g.crafts);
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.True(g.transmitted);Assert.True(g.fishingRig);Assert.AreEqual(3,g.crafts);Assert.AreEqual(bands+1,g.bag.Count(Item.Bandage));
            Assert.False(g.PreviewCraft(CraftRecipeId.Signal).Ready);Assert.False(g.PreviewCraft(CraftRecipeId.FishingRig).Ready);
        }
        finally{File.Delete(path);}
    }
    [Test] public void ActualReachableOvenAndFueledFireConsumeFiniteRawWater()
    {
        var g=Fresh();At(g,0,0,-6);g.DrawWater();Assert.AreEqual(4,g.camp.jug);
        var oven=g.parcels.SelectMany(h=>h.items).First(o=>o.kind==Fixture.Oven&&o.house.Power);
        At(g,oven.house.Level,oven.X+1.1f,oven.Z);int water=g.bag.Count(Item.Water),limit=g.bag.limit;g.bag.limit=g.bag.Load;
        Assert.AreEqual("Free pack space for the result",g.ExecuteCraft(CraftRecipeId.TravelWater));Assert.AreEqual(4,g.camp.jug);Assert.AreEqual(water,g.bag.Count(Item.Water));
        g.bag.limit=limit;float time=g.MealNow;
        Assert.AreEqual("Travel water boiled",g.ExecuteCraft(CraftRecipeId.TravelWater));Assert.AreEqual(3,g.camp.jug);Assert.AreEqual(water+1,g.bag.Count(Item.Water));Assert.AreEqual(10,g.MealNow-time,.01f);
        g=Fresh();At(g,0,0,-6);g.DrawWater();g.bag.Add(Item.Wood);At(g,0,Foxglove.RingX+1.6f,Foxglove.RingZ);
        Assert.AreEqual("Campfire lit",g.TendFieldFire("Add fuel"));Assert.True(g.PreviewCraft(CraftRecipeId.TravelWater).Ready);
        Assert.AreEqual("Travel water boiled",g.ExecuteCraft(CraftRecipeId.TravelWater));Assert.Less(g.fieldFireFuel,120);Assert.AreEqual(3,g.camp.jug);
    }
    [Test] public void FullSlotsAreAtomicAndRealWorkbenchLocationIsRequired()
    {
        var g=Fresh();g.bag=new Pack{limit=90};g.bag.Add(Item.Bandage,4);g.bag.Add(Item.Cloth,2);
        foreach(var item in new[]{Item.Food,Item.Water,Item.Wood,Item.Parts,Item.Herbs,Item.Radio,Item.Axe,Item.Antiseptic,Item.Knife,Item.Hammer})g.bag.Add(item);
        Assert.AreEqual("Free pack space for the result",g.ExecuteCraft(CraftRecipeId.Dressing));Assert.AreEqual(2,g.bag.Count(Item.Cloth));Assert.AreEqual(4,g.bag.Count(Item.Bandage));
        g=Fresh();g.bag.Add(Item.Cloth);At(g,0,25,25);Assert.False(g.PreviewCraft(CraftRecipeId.Dressing).Ready);
        var bench=g.parcels.SelectMany(h=>h.items).First(o=>o.kind==Fixture.Workbench&&o.house.zone!=4);
        At(g,bench.house.Level,bench.X+1.1f,bench.Z);
        Assert.True(g.PreviewCraft(CraftRecipeId.Dressing).Ready);Assert.AreEqual("Field dressing prepared",g.ExecuteCraft(CraftRecipeId.Dressing));
    }
}
