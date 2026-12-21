using System;
namespace Greywood
{
    // Append-only persisted IDs; absent legacy fields are standard starts.
    public enum StartChallenge { Standard, LeanSupplies, ExhaustedArrival, ScavengedHomes, WinterArrival, AutumnArrival, SpringArrival }
    public static class ChallengeStarts
    {
        public const int Count=7, LayoutCodeMax=999999;
        public static int LayoutCode(int value)=>Math.Clamp(value,0,LayoutCodeMax);
        public static bool ScavengedStock(int code,int house,int fixture)
        {
            if(code==0)return (house+fixture)%2==0;
            unchecked
            {
                uint z=(uint)code*0x9E3779B9u^(uint)house*0x85EBCA6Bu^(uint)fixture*0xC2B2AE35u;
                z^=z>>16;z*=0x7FEB352Du;z^=z>>15;z*=0x846CA68Bu;z^=z>>16;
                return (z&1)==0;
            }
        }
        public static bool Valid(StartChallenge value)=>(uint)value<Count;
        public static string Name(StartChallenge value)=>value switch
        {
            StartChallenge.LeanSupplies=>"Lean supplies",
            StartChallenge.ExhaustedArrival=>"Exhausted arrival",
            StartChallenge.ScavengedHomes=>"Scavenged homes",
            StartChallenge.WinterArrival=>"Winter arrival",
            StartChallenge.AutumnArrival=>"Autumn arrival",StartChallenge.SpringArrival=>"Spring arrival",
            _=>"Standard start"
        };
        public static string Description(StartChallenge value)=>value switch
        {
            StartChallenge.LeanSupplies=>"One less food and bandage, up to two fewer loaded rounds. Keep your water and origin extras.",
            StartChallenge.ExhaustedArrival=>"Start with +18 hunger, +18 thirst, +20 fatigue and 65% stamina. Health and gear are intact.",
            StartChallenge.ScavengedHomes=>"Some food and medical supplies in ten ordinary homes are already taken. Shelter, starting kit and story supplies are unchanged.",
            StartChallenge.WinterArrival=>"Begin on 01/01 with winter cold, frost and seasonal rain. Survival day, starter gear, story and power schedules are unchanged.",
            StartChallenge.AutumnArrival=>"Begin on 01/09 with genuine autumn foliage and gradually cooler weather. Original survival day, gear, story and utilities are unchanged.",
            StartChallenge.SpringArrival=>"Begin on 01/04 with genuine spring regrowth and warming weather. Original survival day, gear, story and utilities are unchanged.",
            _=>"Original shelter start. Keep all standard supplies and your survivor's background."
        };
    }
    public sealed partial class Expedition
    {
        public int startChallenge, scavengedLayoutCode;
        public bool startChallengeApplied;
        public StartChallenge StartPreset=>ChallengeStarts.Valid((StartChallenge)startChallenge)?(StartChallenge)startChallenge:StartChallenge.Standard;
        // Only accept a newly selected origin, before first entry or game time.
        // Original presets remain unchanged. Scavenged Homes modifies only explicitly ordinary residential fixture stock.
        public bool ChooseStartChallenge(StartChallenge value,int layoutCode=0)
        {
            if(!originChosen||startChallengeApplied||elapsed!=0||entries.Count!=0||Stage!=0||!ChallengeStarts.Valid(value))return false;
            startChallenge=(int)value;startChallengeApplied=true;
            scavengedLayoutCode=value==StartChallenge.ScavengedHomes?ChallengeStarts.LayoutCode(layoutCode):0;
            switch(value)
            {
                case StartChallenge.LeanSupplies:
                    bag.Take(Item.Food);bag.Take(Item.Bandage);
                    rounds=Math.Max(Math.Min(1,rounds),rounds-2);break;
                case StartChallenge.ExhaustedArrival:
                    hunger=Math.Min(80,hunger+18);thirst=Math.Min(80,thirst+18);fatigue=Math.Min(80,fatigue+20);
                    Energy=Math.Min(Energy,.65f);break;
                case StartChallenge.ScavengedHomes:
                    // These ten explicitly authored ordinary residential houses are
                    // outside origin stories and the starting district. No named
                    // landmark stock, unique items, tools or access is altered.
                    foreach(var house in parcels)
                    {
                        if(!ScavengedHome(house.id))continue;
                        foreach(var f in house.items)
                        {
                            if(!f.Container||f.state.stock<=1||f.loot is not (Item.Food or Item.Bandage or Item.Antiseptic))continue;
                            if(f.kind!=Fixture.Fridge&&!ChallengeStarts.ScavengedStock(scavengedLayoutCode,house.id,f.id))continue;
                            f.state.stock--;Changed(f);
                        }
                    }
                    break;
            }
            return true;
        }
        // Existing saves have no preset; loading any save closes the only
        // creation-time hook. Loading never applies starter effects a second time.
        public static bool ScavengedHome(int id)=>id is 19 or 20 or 21 or 23 or 24 or 43 or 44 or 45 or 46 or 47;
        public void RestoreStartChallenge()
        {
            startChallenge=(int)StartPreset;startChallengeApplied=true;
            scavengedLayoutCode=StartPreset==StartChallenge.ScavengedHomes?ChallengeStarts.LayoutCode(scavengedLayoutCode):0;
        }
    }
}
