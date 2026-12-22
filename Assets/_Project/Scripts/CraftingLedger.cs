using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace Greywood
{
    public enum CraftRecipeId { Salve,Frame,Signal,FishingRig,Dressing,TravelWater,PreserveFish,PreserveVenison,PreserveApple,PreserveMixedFruit,SalvageCoat,SalvageJeans }
    public readonly struct CraftIngredient
    {
        public readonly Item Item;
        public readonly int Count;
        public CraftIngredient(Item item,int count){Item=item;Count=count;}
    }
    public sealed class CraftRecipe
    {
        public readonly CraftRecipeId Id;
        public readonly string Title,Category,Output,Location,Tool;
        public readonly CraftIngredient[] Ingredients;
        public readonly Item? OutputItem;
        public readonly int RawWater,FixedMinutes;
        public bool Preservation=>Id is CraftRecipeId.PreserveFish or CraftRecipeId.PreserveVenison or CraftRecipeId.PreserveApple or CraftRecipeId.PreserveMixedFruit;
        public bool GarmentSalvage=>Id is CraftRecipeId.SalvageCoat or CraftRecipeId.SalvageJeans;
        public bool ShelterRecipe=>(int)Id<=(int)CraftRecipeId.FishingRig;
        public CraftRecipe(CraftRecipeId id,string title,string category,string output,string location,string tool,Item? outputItem,int rawWater,int fixedMinutes,params CraftIngredient[] ingredients)
        {Id=id;Title=title;Category=category;Output=output;Location=location;Tool=tool;OutputItem=outputItem;RawWater=rawWater;FixedMinutes=fixedMinutes;Ingredients=ingredients;}
    }
    public static class CraftingLedger
    {
        public const int PageSize=3;
        static CraftIngredient I(Item item,int count=1)=>new CraftIngredient(item,count);
        public static readonly CraftRecipe[] Recipes={
            new CraftRecipe(CraftRecipeId.Salve,"Healing salve","Care","Salve","Shelter interior","No separate tool",Item.Antiseptic,0,0,I(Item.Cloth),I(Item.Herbs)),
            new CraftRecipe(CraftRecipeId.Frame,"Door frame reinforcement","Shelter","Stronger shelter frame","Shelter interior","No separate tool",null,0,0,I(Item.Wood,2),I(Item.Parts)),
            new CraftRecipe(CraftRecipeId.Signal,"Shelter signal","Shelter","Repaired shelter radio","Shelter interior","No separate tool",null,0,0,I(Item.Radio),I(Item.Parts,2)),
            new CraftRecipe(CraftRecipeId.FishingRig,"Fishing rig","Exploration","Fishing rig ready","Shelter interior","No separate tool",null,0,0,I(Item.Wood),I(Item.Cloth),I(Item.Parts)),
            new CraftRecipe(CraftRecipeId.Dressing,"Field dressing","Care","Bandage","Shelter or nearby workshop","Hands or workbench",Item.Bandage,0,8,I(Item.Cloth)),
            new CraftRecipe(CraftRecipeId.TravelWater,"Boiled travel water","Water","Water","Nearby oven or field fire","Powered oven or fueled campfire",Item.Water,1,10),
            new CraftRecipe(CraftRecipeId.PreserveFish,"Preserved fish meal","Preservation","Meal • 36 game hours freshness","Foxglove field fire","Continuously fueled campfire",Item.Ration,0,30,I(Item.Fish),I(Item.Cloth)),
            new CraftRecipe(CraftRecipeId.PreserveVenison,"Preserved venison meal","Preservation","Meal • 36 game hours freshness","Foxglove field fire","Continuously fueled campfire",Item.Ration,0,35,I(Item.Venison),I(Item.Cloth)),
            new CraftRecipe(CraftRecipeId.PreserveApple,"Dried orchard meal","Preservation","Meal • 36 game hours freshness","Foxglove field fire","Continuously fueled campfire",Item.Ration,0,32,I(Item.Apple,4),I(Item.Cloth)),
            new CraftRecipe(CraftRecipeId.PreserveMixedFruit,"Preserved mixed forest fruit meal","Preservation","Meal • 36 game hours freshness","Foxglove field fire","Continuously fueled campfire",Item.Ration,0,36,I(Item.Berries,2),I(Item.Apple,3),I(Item.Cloth)),
            new CraftRecipe(CraftRecipeId.SalvageCoat,"Salvage spare coat","Care","Cloth","Shelter or nearby workshop","Most worn spare first",Item.Cloth,0,12,I(Item.Coat)),
            new CraftRecipe(CraftRecipeId.SalvageJeans,"Salvage spare jeans","Care","Cloth","Shelter or nearby workshop","Most worn spare first",Item.Cloth,0,10,I(Item.Jeans))
        };
        public static CraftRecipe Find(CraftRecipeId id)=>(uint)id<Recipes.Length?Recipes[(int)id]:null;
        public static string Normalize(string value)
        {
            if(string.IsNullOrWhiteSpace(value))return "";
            var b=new StringBuilder();
            foreach(char ch in value.Normalize(NormalizationForm.FormD))
            {
                if(CharUnicodeInfo.GetUnicodeCategory(ch)==UnicodeCategory.NonSpacingMark)continue;
                b.Append(ch=='đ'||ch=='Đ'?'d':char.ToLowerInvariant(ch));
            }
            return b.ToString();
        }
        // Short words in a multi-token query can be meaningful Vietnamese
        // nouns (e.g. "cá" / "ca"). Match them as real tokens, not as the
        // first two letters of unrelated English tags such as campfire.
        static bool SearchToken(string text,string word,bool exact)
        {
            if(!exact)return text.Contains(word);
            for(int start=text.IndexOf(word,StringComparison.Ordinal);start>=0;start=text.IndexOf(word,start+word.Length,StringComparison.Ordinal))
            {
                int end=start+word.Length;
                if((start==0||!char.IsLetterOrDigit(text[start-1]))&&(end==text.Length||!char.IsLetterOrDigit(text[end])))return true;
            }
            return false;
        }
        public static List<CraftRecipe> Search(string query,Func<string,string> translate=null)
        {
            var rows=new List<CraftRecipe>();string[] words=Normalize(query).Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            foreach(var r in Recipes)
            {
                if(words.Length==0){rows.Add(r);continue;}
                var tags=new StringBuilder();
                void Add(string t){tags.Append(' ').Append(t);if(translate!=null)tags.Append(' ').Append(translate(t));}
                Add(r.Title);Add(r.Category);Add(r.Output);Add(r.Location);Add(r.Tool);
                foreach(var i in r.Ingredients)Add(Pack.Labels[(int)i.Item]);
                if(r.RawWater>0)Add("Raw jug water");
                string haystack=Normalize(tags.ToString());bool match=true;
                foreach(var word in words)if(!SearchToken(haystack,word,words.Length>1&&word.Length<=2)){match=false;break;}
                if(match)rows.Add(r);
            }
            return rows;
        }
        public static int Pages(int count)=>Math.Max(1,(count+PageSize-1)/PageSize);
    }
    public readonly struct CraftRecipePreview
    {
        public readonly CraftRecipe Recipe;
        public readonly string Reason;
        public readonly int Minutes;
        public bool Ready=>Recipe!=null&&Reason=="";
        public CraftRecipePreview(CraftRecipe recipe,string reason,int minutes)
        {Recipe=recipe;Reason=reason;Minutes=minutes;}
    }
    public sealed partial class Expedition
    {
        int CraftMinutes(CraftRecipe r)=>r.ShelterRecipe?Math.Max(4,13-crafts):r.FixedMinutes;
        bool CraftFixtureNear(Fitting o)=>o!=null&&!o.state.removed&&!o.state.broken&&o.house?.Level==level&&
            o.house.Contains(X,Z)&&Range(o.X,o.Z)<=2&&o.house.Sight(X,Z,o.X,o.Z);
        bool CraftWorkbenchNear()
        {
            if(Home&&level==0)return true;
            foreach(var o in local)if(o.kind==Fixture.Workbench&&CraftFixtureNear(o))return true;
            bool Working(Settlement b)=>b.claimed&&Range(b.X,b.Z)<=16&&b.sites.Exists(s=>s.kind==Facility.Workshop&&s.Ready&&Range(s.X,s.Z)<=2.5f);
            if(level==0)
            {
                if(Working(camp))return true;
                foreach(var b in outposts)if(Working(b))return true;
            }
            return false;
        }
        bool CraftOvenPowered(Fitting o,int duration)=>ContinuousFixturePower(o,duration);
        string TravelWaterHeat(int duration)
        {
            bool oven=false,openOven=false;
            foreach(var o in local)
            {
                if(o.kind!=Fixture.Oven||!CraftFixtureNear(o))continue;
                if(o.state.open){openOven=true;continue;}
                oven=true;if(CraftOvenPowered(o,duration))return "";
            }
            if(AtFieldFire)
            {
                if(!CanUseFieldFire)return "Campfire unsafe • clear infected";
                if(!FieldFireLit||fieldFireFuel<duration*3)return "Need enough campfire fuel";
                return "";
            }
            return oven?"Oven needs continuous power":openOven?"Close the oven first":"Approach a powered oven or lit campfire";
        }
        CraftRecipePreview PrepareRecipe(CraftRecipeId id,out Pack staged)
        {
            staged=null;var r=CraftingLedger.Find(id);
            if(r==null)return new CraftRecipePreview(null,"Unknown recipe",0);
            int duration=CraftMinutes(r);
            CraftRecipePreview Blocked(string why)=>new CraftRecipePreview(r,why,duration);
            // The original four shelter recipes keep their exact existing
            // location, milestone, outcome and time/rank behavior.
            if(r.ShelterRecipe)
            {
                if(!Home)return Blocked("Craft at the shelter");
                if(id==CraftRecipeId.Frame&&reinforcement>=2)return Blocked("Door frame already reinforced");
                if(id==CraftRecipeId.Signal&&transmitted)return Blocked("Shelter radio already repaired");
                if(id==CraftRecipeId.Signal&&!rested)return Blocked("Survive the first night first");
                if(id==CraftRecipeId.FishingRig&&fishingRig)return Blocked("Fishing rig already prepared");
            }
            else
            {
                if(health<=0||driver!=0||boarding!=0||WalkingStairs||HandsBusy||Combat)return Blocked("Return to a safe crafting place");
                if((id==CraftRecipeId.Dressing||r.GarmentSalvage)&&!CraftWorkbenchNear())return Blocked("Approach a shelter or working workbench");
                if(r.Preservation)
                {
                    if(!AtFieldFire)return Blocked("Approach the Foxglove campfire");
                    if(!CanUseFieldFire)return Blocked("Campfire unsafe • clear infected");
                    if(!FieldFireLit||fieldFireFuel<duration*3)return Blocked("Need enough campfire fuel");
                }
                if(id==CraftRecipeId.TravelWater)
                {
                    string heat=TravelWaterHeat(duration);if(heat!="")return Blocked(heat);
                }
            }
            if(camp.jug<r.RawWater)return Blocked("Need raw water in the jug");
            var after=bag.Copy();
            foreach(var ingredient in r.Ingredients)
            {
                if(r.Preservation&&Pack.Perishable(ingredient.Item))
                {
                    if(!after.TakeFreshPerishable(ingredient.Item,MealNow+duration,ingredient.Count))return Blocked("Need raw food fresh through preservation");
                }
                else if(r.GarmentSalvage)
                {
                    // Only actual spare garments in the pack; prefer highest
                    // wear, stable slot-order tie. Equipped gear is untouched.
                    int slot=-1;
                    for(int i=0;i<after.ids.Length;i++)
                        if(after.counts[i]>0&&after.ids[i]==(int)ingredient.Item&&(slot<0||after.wear[i]>after.wear[slot]))slot=i;
                    if(slot<0||!after.RemoveAt(slot))return Blocked("Need a spare garment in pack");
                }
                else if(!after.Take(ingredient.Item,ingredient.Count))return Blocked("Missing ingredients in pack");
            }
            if(r.Preservation)
            {
                if(!after.AddMeal(MealNow+duration+Pack.PreservedMealLifetime))return Blocked("Free pack space for the result");
            }
            else if(r.OutputItem.HasValue&&!after.Add(r.OutputItem.Value))return Blocked("Free pack space for the result");
            staged=after;
            return new CraftRecipePreview(r,"",duration);
        }
        public CraftRecipePreview PreviewCraft(CraftRecipeId id)=>PrepareRecipe(id,out _);
        public string ExecuteCraft(CraftRecipeId id)
        {
            var result=PrepareRecipe(id,out var after);
            if(!result.Ready)return result.Reason;
            // Inputs, output and capacity validated on the same snapshot.
            // Nothing mutates if a recipe cannot complete.
            bool noaWater=id==CraftRecipeId.TravelWater&&NoaWaystationWaterSource(result.Minutes);
            bool calderDressing=id==CraftRecipeId.Dressing&&CalderMillCraftSite;
            float plannedPreservationExpiry=result.Recipe.Preservation?MealNow+result.Minutes+Pack.PreservedMealLifetime:0;
            bag.Apply(after);camp.jug-=result.Recipe.RawWater;
            string message;
            switch(id)
            {
                case CraftRecipeId.Salve:message="Healing salve ready";break;
                case CraftRecipeId.Frame:reinforcement++;if(boards>0)boards++;message="Door frame reinforced";break;
                case CraftRecipeId.Signal:transmitted=true;message="A voice answers. Hold out until dawn.";break;
                case CraftRecipeId.FishingRig:fishingRig=true;GainSkill(PlayerSkill.Workshop,1);message="Fishing rig ready";break;
                case CraftRecipeId.Dressing:message="Field dressing prepared";break;
                case CraftRecipeId.SalvageCoat:case CraftRecipeId.SalvageJeans:message="Spare garment reclaimed as cloth";break;
                case CraftRecipeId.PreserveFish:case CraftRecipeId.PreserveVenison:case CraftRecipeId.PreserveApple:case CraftRecipeId.PreserveMixedFruit:message="Preserved meal ready";break;
                default:message="Travel water boiled";break;
            }
            if(result.Recipe.ShelterRecipe)crafts++;
            Advance(result.Minutes);
            if(result.Recipe.Preservation)bag.AnchorPreservedServing(plannedPreservationExpiry,MealNow+Pack.PreservedMealLifetime);
            if(noaWater)ObserveNoaWaystationWater();if(calderDressing)ObserveCalderMillDressing();Noise(X,Z,result.Recipe.ShelterRecipe?9:id==CraftRecipeId.Dressing?3:5,result.Recipe.ShelterRecipe?"knock":"rustle");
            return message;
        }
    }
}
