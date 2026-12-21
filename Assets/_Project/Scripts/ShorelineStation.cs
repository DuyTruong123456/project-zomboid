using System;
namespace Greywood
{
    // A single original game-only resource station at a fixed boardwalk edge.
    // The abstract paid set has no real-world mechanism or construction recipe.
    public static class ShorelineStation
    {
        public const float X=Reedwater.PierStart+2.55f,Z=Reedwater.Z+.87f;
        public const int Task=123,WaitMinutes=90;
        public const int Idle=0,Waiting=1,Caught=2,Empty=3;
    }
    public sealed partial class Expedition
    {
        public bool shorelineStationBuilt;
        public int shorelineStationState;
        public float shorelineStationDue;
        [NonSerialized] int shorelineAction;
        public bool ShorelineStationWork=>ForestBusy&&forestTask==ShorelineStation.Task;
        public int ShorelineStationMinutes=>shorelineStationState==ShorelineStation.Waiting?Math.Max(0,(int)Math.Ceiling(shorelineStationDue-MealNow)):0;
        public float ShorelineCatchDeadline=>shorelineStationState==ShorelineStation.Caught?shorelineStationDue+RawFishLifetime:0;
        bool ShorelineStationNear()=>ForestArea&&Reedwater.Pier(X,Z)&&Range(ShorelineStation.X,ShorelineStation.Z)<.82f&&Clear(X,Z,ShorelineStation.X,ShorelineStation.Z);
        bool ShorelineStationSafe=>health>0&&!Combat&&!LocalCampDanger(5)&&grab<=0&&boarding==0;
        public string ShorelineStationPrompt
        {
            get
            {
                if(!ShorelineStationSafe)return "Shoreline station unsafe";
                if(!shorelineStationBuilt)return !fishingRig?"Fishing rig needed":"E   Prepare station (plank + scrap)";
                if(shorelineStationState==ShorelineStation.Waiting)return "E   Cancel set • "+ShorelineStationMinutes+" min left";
                if(shorelineStationState==ShorelineStation.Caught)return "E   Retrieve station fish";
                if(shorelineStationState==ShorelineStation.Empty)return "E   Clear empty station";
                return FishRemaining<=0?"Fish scarce • try tomorrow":"E   Set station (1 herb)";
            }
        }
        void StartShorelineStation()
        {
            if(!ShorelineStationSafe||!ShorelineStationNear())return;
            if(!ShorelineStationPrompt.StartsWith("E   ")){Tell(ShorelineStationPrompt);return;}
            if(!shorelineStationBuilt&&(bag.Count(Item.Wood)<1||bag.Count(Item.Parts)<1)){Tell("Need one plank and scrap");return;}
            if(shorelineStationBuilt&&shorelineStationState==ShorelineStation.Idle&&bag.Count(Item.Herbs)<1){Tell("Need one herb");return;}
            shorelineAction=shorelineStationBuilt?shorelineStationState+1:0;
            forestTask=ShorelineStation.Task;forestTotal=forestLeft=shorelineAction==0?2.8f:1.8f;Plant();
        }
        void CompleteShorelineStation()
        {
            if(!ShorelineStationSafe||!ShorelineStationNear())return;
            if(shorelineAction!=(shorelineStationBuilt?shorelineStationState+1:0)){Tell("Station changed • check again");return;}
            switch(shorelineAction)
            {
                case 0:
                    var after=bag.Copy();
                    if(!fishingRig||!after.Take(Item.Wood)||!after.Take(Item.Parts)){Tell("Need one plank and scrap");return;}
                    bag.Apply(after);shorelineStationBuilt=true;Noise(ShorelineStation.X,ShorelineStation.Z,4,"rustle");Tell("Shoreline station prepared");break;
                case 1:
                    if(FishRemaining<=0){Tell("Fish scarce • try tomorrow");return;}
                    if(!bag.Take(Item.Herbs)){Tell("Need one herb");return;}
                    shorelineStationState=ShorelineStation.Waiting;shorelineStationDue=MealNow+ShorelineStation.WaitMinutes;
                    Noise(ShorelineStation.X,ShorelineStation.Z,3,"splash");Tell("Station set • check after 90 min");break;
                case 2:ClearShorelineStation();Tell("Station cancelled • herb spent");break;
                case 3:
                    if(ShorelineCatchDeadline<=MealNow){shorelineStationState=ShorelineStation.Empty;Tell("Station catch spoiled");return;}
                    if(!bag.AddFish(ShorelineCatchDeadline)){Tell("Pack full • station catch remains");return;}
                    ClearShorelineStation();Noise(ShorelineStation.X,ShorelineStation.Z,4,"splash");Tell("Retrieved one station fish");break;
                case 4:ClearShorelineStation();Tell("Station cleared");break;
            }
        }
        void ClearShorelineStation(){shorelineStationState=ShorelineStation.Idle;shorelineStationDue=0;}
        void ShorelineStationClock()
        {
            if(!shorelineStationBuilt||shorelineStationState==ShorelineStation.Idle||shorelineStationState==ShorelineStation.Empty)return;
            if(shorelineStationState==ShorelineStation.Waiting&&MealNow>=shorelineStationDue)
            {
                // Resolve once on the historical due day, not on the day a
                // player happens to collect or the end of a long time skip.
                // Manual casting and this station share these exact same seasonal
                // fish count fields; no replacement or extra pool exists.
                int dueDay=(int)Math.Floor(shorelineStationDue/1440d);
                if(dueDay<1||dueDay>day||fishDay>dueDay||fishDay==dueDay&&fishCaught>=FishDailyLimit(dueDay))
                {shorelineStationState=ShorelineStation.Empty;return;}
                if(fishDay!=dueDay){fishDay=dueDay;fishCaught=0;}
                fishCaught++;shorelineStationState=ShorelineStation.Caught;
            }
            if(shorelineStationState==ShorelineStation.Caught&&MealNow>=shorelineStationDue+RawFishLifetime)shorelineStationState=ShorelineStation.Empty;
        }
        void RestoreShorelineStation()
        {
            shorelineAction=0;
            if(!shorelineStationBuilt||shorelineStationState<0||shorelineStationState>ShorelineStation.Empty)
            {ClearShorelineStation();return;}
            if(shorelineStationState==ShorelineStation.Idle||shorelineStationState==ShorelineStation.Empty){shorelineStationDue=0;return;}
            // Normal saved waiting actions are strictly future; an overdue or
            // corrupt pending timestamp cannot manufacture a new catch on load.
            if(float.IsNaN(shorelineStationDue)||float.IsInfinity(shorelineStationDue)||shorelineStationDue<=0||
               shorelineStationState==ShorelineStation.Waiting&&(shorelineStationDue<=MealNow||shorelineStationDue>MealNow+ShorelineStation.WaitMinutes+.02f)||
               shorelineStationState==ShorelineStation.Caught&&(shorelineStationDue>MealNow||shorelineStationDue+RawFishLifetime<=MealNow))
            {shorelineStationState=ShorelineStation.Empty;shorelineStationDue=0;}
        }
    }
}
