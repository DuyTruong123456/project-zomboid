using System;
namespace Greywood
{
    // Append-only persisted IDs; absent legacy fields are standard starts.
    public enum StartChallenge { Standard, LeanSupplies, ExhaustedArrival }
    public static class ChallengeStarts
    {
        public const int Count=3;
        public static bool Valid(StartChallenge value)=>(uint)value<Count;
        public static string Name(StartChallenge value)=>value switch
        {
            StartChallenge.LeanSupplies=>"Lean supplies",
            StartChallenge.ExhaustedArrival=>"Exhausted arrival",
            _=>"Standard start"
        };
        public static string Description(StartChallenge value)=>value switch
        {
            StartChallenge.LeanSupplies=>"One less food and bandage, up to two fewer loaded rounds. Keep your water and origin extras.",
            StartChallenge.ExhaustedArrival=>"Start with +18 hunger, +18 thirst, +20 fatigue and 65% stamina. Health and gear are intact.",
            _=>"Original shelter start. Keep all standard supplies and your survivor's background."
        };
    }
    public sealed partial class Expedition
    {
        public int startChallenge;
        public bool startChallengeApplied;
        public StartChallenge StartPreset=>ChallengeStarts.Valid((StartChallenge)startChallenge)?(StartChallenge)startChallenge:StartChallenge.Standard;
        // Only accept a newly selected origin, before first entry or game time.
        // No choices modify calendar, world stock, difficulty, NPCs or mission state.
        public bool ChooseStartChallenge(StartChallenge value)
        {
            if(!originChosen||startChallengeApplied||elapsed!=0||entries.Count!=0||Stage!=0||!ChallengeStarts.Valid(value))return false;
            startChallenge=(int)value;startChallengeApplied=true;
            switch(value)
            {
                case StartChallenge.LeanSupplies:
                    bag.Take(Item.Food);bag.Take(Item.Bandage);
                    rounds=Math.Max(Math.Min(1,rounds),rounds-2);break;
                case StartChallenge.ExhaustedArrival:
                    hunger=Math.Min(80,hunger+18);thirst=Math.Min(80,thirst+18);fatigue=Math.Min(80,fatigue+20);
                    Energy=Math.Min(Energy,.65f);break;
            }
            return true;
        }
        // Existing saves have no preset; loading any save closes the only
        // creation-time hook. Loading never applies starter effects a second time.
        public void RestoreStartChallenge()
        {
            startChallenge=(int)StartPreset;startChallengeApplied=true;
        }
    }
}
