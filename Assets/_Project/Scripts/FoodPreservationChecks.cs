using System;
using System.Linq;
namespace Greywood
{
    public static class FoodPreservationChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Food preservation: "+why);}
        public static Expedition Fire()
        {
            var g=new Expedition{scares=false,silence=999,minutes=750};
            g.X=g.CameraX=Foxglove.RingX;g.Z=g.CameraZ=Foxglove.RingZ+1.2f;
            g.Refresh(true);g.Travel(0);g.Plant();g.enemies.Clear();
            Need(g.CanUseFieldFire,"actual Foxglove fire reachable");
            g.bag=new Pack();Need(g.bag.Add(Item.Wood)&&g.TendFieldFire("Add fuel")=="Campfire lit","actual finite plank for fuel");
            return g;
        }
        static void PayFish(Expedition g)
        {Need(g.bag.AddFish(g.MealNow+120)&&g.bag.Add(Item.Cloth),"real preservation input");}
        public static Expedition OrchardMeal()
        {
            var g=Fire();Need(g.bag.AddApple(g.MealNow+140,4)&&g.bag.AddApple(g.MealNow-1)&&g.bag.Add(Item.Cloth),"finite fresh and old apples plus cloth");
            Need(g.PreviewCraft(CraftRecipeId.PreserveApple).Ready,"four actual fresh apples through drying time");
            return g;
        }
        public static void OrchardPreserve()
        {
            var g=OrchardMeal();float now=g.MealNow,fuel=g.fieldFireFuel;
            Need(g.ExecuteCraft(CraftRecipeId.PreserveApple)=="Preserved meal ready"&&g.bag.Count(Item.Apple)==1&&g.bag.FreshAppleCount(g.MealNow)==0&&g.bag.Count(Item.Cloth)==0&&g.bag.Count(Item.Ration)==1&&g.MealNow==now+32&&g.fieldFireFuel<fuel,"actual four fresh servings and real fire become one preserved orchard meal");
            Need(g.bag.MealDeadline(g.bag.OldestMealSlot())==g.MealNow+Pack.PreservedMealLifetime,"actual individual preserved deadline");
            g=Fire();g.bag.AddApple(g.MealNow+120,3);g.bag.AddApple(g.MealNow+12);g.bag.Add(Item.Cloth);
            string before=InventorySortChecks.Sequence(g.bag);now=g.MealNow;fuel=g.fieldFireFuel;
            Need(g.ExecuteCraft(CraftRecipeId.PreserveApple)=="Need raw food fresh through preservation"&&InventorySortChecks.Sequence(g.bag)==before&&g.MealNow==now&&g.fieldFireFuel==fuel,"soon spoiled fourth apple cannot be laundered into fresh food");
            Console.WriteLine("Orchard preservation: actual four fresh apples, finite cloth/fuel, old fruit retained, exact new expiry and failed-recipe atomicity passed");
        }
        public static Expedition MixedForestMeal()
        {
            var g=Fire();Need(g.bag.AddPerishable(Item.Berries,g.MealNow+160,2)&&g.bag.AddPerishable(Item.Berries,g.MealNow-1)&&
                g.bag.AddApple(g.MealNow+140,3)&&g.bag.Add(Item.Cloth),"finite mixed fresh forest and orchard fruit");
            Need(g.PreviewCraft(CraftRecipeId.PreserveMixedFruit).Ready,"actual mixed fruit recipe ready at fire");return g;
        }
        public static void MixedForestPreserve()
        {
            var g=MixedForestMeal();float time=g.MealNow,fuel=g.fieldFireFuel;
            Need(g.ExecuteCraft(CraftRecipeId.PreserveMixedFruit)=="Preserved meal ready"&&g.bag.Count(Item.Berries)==1&&
                g.bag.FreshPerishableCount(Item.Berries,g.MealNow)==0&&g.bag.Count(Item.Apple)==0&&g.bag.Count(Item.Cloth)==0&&
                g.bag.Count(Item.Ration)==1&&g.MealNow==time+36&&g.fieldFireFuel<fuel,"finite forest fruit, orchard fruit, wrap, fire and time");
            Need(g.bag.MealDeadline(g.bag.OldestMealSlot())==g.MealNow+Pack.PreservedMealLifetime,"actual mixed preserved meal has finite deadline");
            g=Fire();g.bag.AddPerishable(Item.Berries,g.MealNow+120);g.bag.AddPerishable(Item.Berries,g.MealNow+35);
            g.bag.AddApple(g.MealNow+120,3);g.bag.Add(Item.Cloth);var before=InventorySortChecks.Sequence(g.bag);time=g.MealNow;fuel=g.fieldFireFuel;
            Need(g.ExecuteCraft(CraftRecipeId.PreserveMixedFruit)=="Need raw food fresh through preservation"&&InventorySortChecks.Sequence(g.bag)==before&&
                g.MealNow==time&&g.fieldFireFuel==fuel,"mixed fruit fails atomically if even one berry will spoil");
            g=MixedForestMeal();g.fieldFireFuel=107;before=InventorySortChecks.Sequence(g.bag);time=g.MealNow;
            Need(g.ExecuteCraft(CraftRecipeId.PreserveMixedFruit)=="Need enough campfire fuel"&&InventorySortChecks.Sequence(g.bag)==before&&g.MealNow==time,"no fuel bypass");
            Console.WriteLine("Mixed forest fruit: 2 fresh berries + 3 fresh apples, real fuel/time and cloth, exact serving deadline and atomic stale/fuel failure verified.");
        }
        public static void Run()
        {
            OrchardPreserve();MixedForestPreserve();
            var g=Fire();PayFish(g);Need(g.bag.AddFish(g.MealNow-1),"old stale serving beside fresh one");
            int xp=g.SkillXP(PlayerSkill.Cooking),points=g.SkillPointsEarned;float start=g.MealNow;
            string before=InventorySortChecks.Sequence(g.bag);float fuel=g.fieldFireFuel;
            Need(g.PreviewCraft(CraftRecipeId.PreserveFish).Ready&&g.PreviewCraft(CraftRecipeId.PreserveFish).Minutes==30&&
                before==InventorySortChecks.Sequence(g.bag)&&fuel==g.fieldFireFuel,"preview is read-only");
            Need(g.ExecuteCraft(CraftRecipeId.PreserveFish)=="Preserved meal ready"&&g.bag.Count(Item.Ration)==1&&g.bag.Count(Item.Fish)==1&&g.bag.FreshFishCount(g.MealNow)==0&&g.bag.Count(Item.Cloth)==0&&Math.Abs(g.MealNow-start-30)<.01f&&g.fieldFireFuel<fuel&&g.SkillXP(PlayerSkill.Cooking)==xp&&g.SkillPointsEarned==points,"actual eligible fish consumed, stale fish remains, one ration, cost/time and no extra XP");
            int slot=g.bag.OldestMealSlot();float preserved=g.bag.MealDeadline(slot);
            Need(Math.Abs(preserved-g.MealNow-Pack.PreservedMealLifetime)<.01f&&g.bag.MealFresh(slot,g.MealNow+721),"actual longer individual freshness");
            // A normal real cook keeps its original lifetime; preserved and
            // ordinary units can coexist in one stack with separate deadlines.
            Need(g.bag.AddFish(g.MealNow+120)&&g.TendFieldFire("Cook fish")=="Cooked fish meal","normal field cooking remains available");
            slot=g.bag.OldestMealSlot();
            Need(g.bag.Count(Item.Ration)==2&&Math.Abs(g.bag.MealDeadline(slot)-g.MealNow-720)<.01f&&g.bag.LatestPerishableDeadline(slot)==preserved&&g.bag.FreshMeals(slot,g.MealNow+721)==1,"ordinary and preserved servings independent");
            var receiving=new Pack();Need(g.bag.TransferOne(receiving,slot)&&receiving.MealDeadline(receiving.OldestMealSlot())<preserved,"oldest transfer retains exact short deadline");
            slot=g.bag.OldestMealSlot();Need(g.bag.TransferOne(receiving,slot)&&receiving.LatestPerishableDeadline(receiving.OldestMealSlot())==preserved,"preserved deadline follows exact individual transfer");
            receiving.RestoreMealDeadlines(g.MealNow);Need(receiving.LatestPerishableDeadline(receiving.OldestMealSlot())==preserved,"long deadline survives restore validation");
            receiving.RestoreMealDeadlines(preserved+1);Need(receiving.FreshMeals(receiving.OldestMealSlot(),preserved+1)==0,"actual preserved serving eventually expires");
            g=Fire();Need(g.bag.AddVenison(g.MealNow+120)&&g.bag.Add(Item.Cloth),"venison input");
            start=g.MealNow;Need(g.ExecuteCraft(CraftRecipeId.PreserveVenison)=="Preserved meal ready"&&g.bag.Count(Item.Venison)==0&&g.bag.Count(Item.Ration)==1&&Math.Abs(g.MealNow-start-35)<.01f,"actual finite venison preservation");
            g=Fire();PayFish(g);g.fieldFireFuel=89;before=InventorySortChecks.Sequence(g.bag);start=g.MealNow;
            Need(g.ExecuteCraft(CraftRecipeId.PreserveFish)=="Need enough campfire fuel"&&g.fieldFireFuel==89&&g.MealNow==start&&InventorySortChecks.Sequence(g.bag)==before,"insufficient continuous worst-case fuel is atomic");
            g=Fire();Need(g.bag.AddFish(g.MealNow+29)&&g.bag.Add(Item.Cloth),"soon stale input");
            before=InventorySortChecks.Sequence(g.bag);Need(g.ExecuteCraft(CraftRecipeId.PreserveFish)=="Need raw food fresh through preservation"&&InventorySortChecks.Sequence(g.bag)==before,"soon stale input blocked, cloth untouched");
            g=Fire();PayFish(g);g.bag.Take(Item.Cloth);before=InventorySortChecks.Sequence(g.bag);Need(g.ExecuteCraft(CraftRecipeId.PreserveFish)=="Missing ingredients in pack"&&InventorySortChecks.Sequence(g.bag)==before,"missing wrapping input atomic");
            g=Fire();PayFish(g);g.enemies.Add(new Infected(9950,g.X+2,g.Z){stagger=99});before=InventorySortChecks.Sequence(g.bag);
            Need(!g.PreviewCraft(CraftRecipeId.PreserveFish).Ready&&InventorySortChecks.Sequence(g.bag)==before,"actual nearby danger blocks");
            g=Fire();PayFish(g);g.X=0;g.Z=0;g.Refresh(true);g.Travel(0);Need(g.PreviewCraft(CraftRecipeId.PreserveFish).Reason=="Approach the Foxglove campfire","cannot preserve remotely or at ordinary oven");
            g=Fire();g.bag.limit=100;Need(g.bag.AddFish(g.MealNow+120,2)&&g.bag.Add(Item.Cloth,2),"two units keep both source slots occupied");
            foreach(var item in new[]{Item.Food,Item.Water,Item.Bandage,Item.Wood,Item.Parts,Item.Herbs,Item.Radio,Item.Knife,Item.Hammer,Item.Journal})Need(g.bag.Add(item),"fill 12 real slots");
            before=InventorySortChecks.Sequence(g.bag);start=g.MealNow;fuel=g.fieldFireFuel;
            Need(g.ExecuteCraft(CraftRecipeId.PreserveFish)=="Free pack space for the result"&&InventorySortChecks.Sequence(g.bag)==before&&g.MealNow==start&&g.fieldFireFuel==fuel,"full pack atomic staging never spends a serving");
            Need(CraftingLedger.Search("preserved fish").Single().Id==CraftRecipeId.PreserveFish&&CraftingLedger.Search("preserved venison").Single().Id==CraftRecipeId.PreserveVenison,"actual searchable metadata");
            g=Fire();g.minutes=750.037f;g.clockResidual=.000023;PayFish(g);
            Need(g.ExecuteCraft(CraftRecipeId.PreserveFish)=="Preserved meal ready"&&g.bag.LatestPerishableDeadline(g.bag.OldestMealSlot())==g.MealNow+Pack.PreservedMealLifetime,"actual first completed fractional-clock expiry");
            g.bag.Add(Item.Wood);g.TendFieldFire("Add fuel");g.bag.AddVenison(g.MealNow+120);g.bag.Add(Item.Cloth);
            Need(g.ExecuteCraft(CraftRecipeId.PreserveVenison)=="Preserved meal ready"&&g.bag.LatestPerishableDeadline(g.bag.OldestMealSlot())==g.MealNow+Pack.PreservedMealLifetime,"actual second completed fractional-clock expiry");
            var rounded=new Pack();float max=g.MealNow+Pack.PreservedMealLifetime;
            Need(rounded.AddMeal(max+.0005f)&&rounded.AddMeal(max+2),"two restored deadline fixtures");rounded.RestoreMealDeadlines(g.MealNow);
            Need(rounded.MealDeadline(rounded.OldestMealSlot())==0&&rounded.LatestPerishableDeadline(rounded.OldestMealSlot())==max,"roundoff is clamped, genuinely invalid future deadline stays stale");
            Console.WriteLine("Food preservation: actual Foxglove fire, distinct one-serving fish/venison transactions, longer saved deadline, normal cooking unchanged, raw freshness/fuel/danger/distance/full-pack atomic safeguards passed");
        }
    }
}
