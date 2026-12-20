using System;

namespace Greywood
{
    public sealed partial class Expedition
    {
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
            if(!bag.Add(Item.Fish)){Tell("Pack full • fish released");return;}
            if(fishDay!=day){fishCaught=0;fishDay=day;}
            fishCaught++;GainSkill(PlayerSkill.Trailcraft,1);
            Noise(X,Z,4,"splash");Tell("Caught a fish • cook it before eating");
        }
        void CookCaughtFish(Fitting o)
        {
            if(!o.house.Power){Tell("Need electricity");return;}
            if(bag.Count(Item.Fish)<1 || !bag.Add(Item.Ration)){Tell("Need raw fish and a free slot");return;}
            bag.Take(Item.Fish);mealExpiry=day*1440+minutes+720;Advance(10);
            Noise(o.X,o.Z,5,"knock");Tell("Cooked fish meal");
        }
        public string ProcessFish(Installation s)
        {
            if(s==null||s.kind!=Facility.Hearth||!s.Ready||s.processing>0||!Current.sites.Contains(s))return "Station unavailable";
            if(Current.water<1||Stores.Count(Item.Fish)<1||!Pay(Item.Wood,1))return "Need raw fish in locker, clean water and wood";
            Current.water--;Stores.Take(Item.Fish);s.recipe=2;s.processing=15f/s.rank;
            return "Batch started";
        }
    }
}
