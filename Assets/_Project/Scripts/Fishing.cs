using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
        public const float RawFishLifetime=360;
        // A single real starter-shelter fridge. Existing sealed search loot is
        // separate from this bounded player-owned compartment.
        public const int ColdStorageCapacity=6;
        public Pack coldStorage=new Pack{limit=ColdStorageCapacity};
        public bool HomeFridge(Fitting o)=>o!=null&&o.house==shelter&&o.kind==Fixture.Fridge&&o.id==8001;
        public bool ColdStorageCooling
        {
            get
            {
                var fridge=shelter?.Find(Fixture.Fridge);
                var panel=shelter?.Find(Fixture.Panel);
                // This appliance is on the existing starter-house mains circuit;
                // that authored house has no fuel-driven generator.
                return HomeFridge(fridge)&&!fridge.state.open&&!fridge.state.broken&&!fridge.state.removed&&
                    panel!=null&&panel.state.on&&!panel.state.broken&&!panel.state.removed&&shelter.Power;
            }
        }
        public string ColdStorageStatus=>ColdStorageCooling?"Cooling • slower spoilage":"Not cooling • normal spoilage";
        void ColdStorageClock(float elapsed)
        {
            if(coldStorage!=null&&ColdStorageCooling)coldStorage.ChillPerishables(MealNow,elapsed);
        }
        bool RestoreColdStorage()
        {
            if(coldStorage==null)coldStorage=new Pack{limit=ColdStorageCapacity};
            if(coldStorage.limit!=ColdStorageCapacity||!coldStorage.Valid())return false;
            for(int i=0;i<12;i++)
                if(coldStorage.counts[i]>0&&!Pack.Perishable((Item)coldStorage.ids[i]))return false;
            coldStorage.RestoreMealDeadlines(MealNow);return true;
        }
        void MoveColdFood(Fitting o,bool take,int slot)
        {
            if(!HomeFridge(o)||!o.state.open||o.state.broken||o.state.removed)return;
            var from=take?coldStorage:bag;
            if((uint)slot>=12||from.counts[slot]<=0||!Pack.Perishable((Item)from.ids[slot]))
            {Tell("Select raw fish or a meal");return;}
            if(!from.TransferOne(take?bag:coldStorage,slot))
            {Tell(take?"Pack full":"Refrigerator full");return;}
            Tell(take?"Took chilled food":"Stored chilled food");
        }
        public bool fishingRig;
        public int fishDay,fishCaught;
        public int FishRemaining=>fishDay==day?Math.Max(0,2-fishCaught):2;
        public bool ForestFishingWork=>ForestBusy && forestTask==ForestGoods.FishTask;
        void RestoreFishing()
        {
            if(fishDay!=day){fishDay=day;fishCaught=0;}
            fishCaught=Math.Max(0,Math.Min(2,fishCaught));
        }
        bool MakeFishingRig()
        {
            if(fishingRig){Tell("Fishing rig already prepared");return false;}
            if(bag.Count(Item.Wood)<1||bag.Count(Item.Cloth)<1||bag.Count(Item.Parts)<1)
            {Tell("Need a plank, cloth and scrap");return false;}
            bag.Take(Item.Wood);bag.Take(Item.Cloth);bag.Take(Item.Parts);
            fishingRig=true;GainSkill(PlayerSkill.Workshop,1);Tell("Fishing rig ready");return true;
        }
        void LandFish()
        {
            if(FishRemaining<=0){Tell("Fish scarce • try tomorrow");return;}
            if(!bag.AddFish(MealNow+RawFishLifetime)){Tell("Pack full • fish released");return;}
            if(fishDay!=day){fishCaught=0;fishDay=day;}
            fishCaught++;GainSkill(PlayerSkill.Trailcraft,1);
            Noise(X,Z,4,"splash");Tell("Caught a fish • cook it before eating");
        }
        void CookCaughtFish(Fitting o)
        {
            if(!o.house.Power){Tell("Need electricity");return;}
            if(bag.FreshFishCount(MealNow+10)<1){Tell("Need fish fresh enough to cook");return;}
            var after=bag.Copy();
            if(!after.TakeFreshFish(MealNow+10)||!after.AddMeal(MealNow+730)){Tell("Need raw fish and a free slot");return;}
            bag.Apply(after);Advance(10);
            Noise(o.X,o.Z,5,"knock");Tell("Cooked fish meal");
        }
        public string ProcessFish(Installation s)
        {
            if(s==null||s.kind!=Facility.Hearth||!s.Ready||s.processing>0||!Current.sites.Contains(s))return "Station unavailable";
            if(Stores.FreshFishCount(MealNow+15f/s.rank)<1)return "Need fish fresh enough to cook";
            if(Current.water<1||!Pay(Item.Wood,1))return "Need raw fish in locker, clean water and wood";
            Current.water--;Stores.TakeFreshFish(MealNow+15f/s.rank);s.recipe=2;s.processing=15f/s.rank;
            return "Batch started";
        }
    }
}
