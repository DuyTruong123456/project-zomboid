using System;
using System.Collections.Generic;
namespace Greywood
{
    public readonly struct PracticeAction
    {
        public readonly string Description;
        public readonly int NominalXP;
        public PracticeAction(string description,int nominalXP){Description=description;NominalXP=nominalXP;}
    }
    public readonly struct PracticeProgress
    {
        public readonly int Rank,XP,Today,NextRankXP,XPToNext,CanEarnToday;
        public bool Mastered=>XP>=Expedition.SkillExperienceLimit;
        public bool CanRankToday=>!Mastered&&CanEarnToday>=XPToNext;
        public PracticeProgress(int rank,int xp,int today,int target)
        {
            Rank=rank;XP=xp;Today=today;NextRankXP=target;XPToNext=Math.Max(0,target-xp);
            CanEarnToday=Math.Max(0,Math.Min(Expedition.SkillDailyLimit-today,Expedition.SkillExperienceLimit-xp));
        }
    }
    // Read-only guidance about existing, successfully completed XP actions.
    // These descriptions are not an action dispatcher, quota or reward system.
    public static class SkillPracticeGuide
    {
        public const float ActionRowHeight=36,RequirementY=635;
        public static float ActionRowY(int row)=>441+row*38;
        static readonly PracticeAction[] trailcraft={
            new PracticeAction("Discover a new county sector",1),
            new PracticeAction("Finish gathering herbs, boards, apples or fish",1),
            new PracticeAction("Harvest wild venison from a carcass",2),
            new PracticeAction("File a field lead or storm report",2),
            new PracticeAction("Escort a rescued survivor home or file the network report",3)
        };
        static readonly PracticeAction[] care={
            new PracticeAction("Use bandage, salve or kit for meaningful self-treatment",1),
            new PracticeAction("Complete meaningful treatment at a working infirmary",2),
            new PracticeAction("Bandage an injured trader",1),
            new PracticeAction("Treat a stranded injured survivor",2),
            new PracticeAction("Personally treat a nearby injured companion",1)
        };
        static readonly PracticeAction[] workshop={
            new PracticeAction("Craft a spear or fishing rig",1),
            new PracticeAction("Repair worn gear or a broken freight signal",1),
            new PracticeAction("Finish a manual construction project",2),
            new PracticeAction("Repair a damaged settlement facility",1),
            new PracticeAction("Upgrade a settlement facility",2)
        };
        static readonly PracticeAction[] cooking={
            new PracticeAction("Cook beans at a powered oven or microwave",1),
            new PracticeAction("Cook fresh fish at a powered oven or microwave",1),
            new PracticeAction("Cook fresh venison at a powered oven or microwave",1),
            new PracticeAction("Cook fresh fish or venison at a lit campfire",1)
        };
        static readonly PracticeAction[] fitness={
            new PracticeAction("Cover 60 m through actual sprint movement",1)
        };
        static readonly PracticeAction[] gardening={
            new PracticeAction("Plant a paid seed in a nearby garden",1),
            new PracticeAction("Harvest a mature nearby crop into storage",1)
        };
        static readonly PracticeAction[] mechanics={
            new PracticeAction("Repair a damaged vehicle engine with real scrap",1),
            new PracticeAction("Repair another damaged vehicle part with real scrap",1)
        };
        static readonly PracticeAction[] husbandry={
            new PracticeAction("Feed the orchard hen with a fresh apple",1),
            new PracticeAction("Refill the orchard hen's water with a bottle",1)
        };
        public static IReadOnlyList<PracticeAction> Actions(PlayerSkill skill)=>skill switch
        {PlayerSkill.Trailcraft=>trailcraft,PlayerSkill.Care=>care,PlayerSkill.Workshop=>workshop,PlayerSkill.Cooking=>cooking,PlayerSkill.Fitness=>fitness,PlayerSkill.Gardening=>gardening,PlayerSkill.Mechanics=>mechanics,PlayerSkill.Husbandry=>husbandry,_=>Array.Empty<PracticeAction>()};
        public static PracticeProgress Progress(Expedition game,PlayerSkill skill)
        {
            int xp=Math.Max(0,Math.Min(Expedition.SkillExperienceLimit,game.SkillXP(skill)));
            int today=Math.Max(0,Math.Min(Expedition.SkillDailyLimit,game.SkillDaily(skill)));
            int rank=game.SkillRank(skill);
            int next=Expedition.SkillThresholds[Math.Min(rank+1,Expedition.SkillThresholds.Length-1)];
            return new PracticeProgress(rank,xp,today,next);
        }
        public static string RankEffect(PlayerSkill skill)=>skill switch
        {
            PlayerSkill.Trailcraft=>"Each practice rank: −6% gathering time and −7% crouched footstep noise.",
            PlayerSkill.Care=>"Each practice rank: bandages remove 2 more wound points; salve and infirmary care remove 3 more.",
            PlayerSkill.Workshop=>"Each practice rank: +8% manual construction speed.",
            PlayerSkill.Cooking=>"Each practice rank: cook beans, fish and venison one minute faster. No extra servings.",
            PlayerSkill.Fitness=>"Each practice rank: +3% passive stamina recovery.",
            PlayerSkill.Gardening=>"Each practice rank: save 2 soil points on your own harvest. Yield stays unchanged.",
            PlayerSkill.Mechanics=>"Each practice rank: one minute faster paid vehicle repairs, unchanged parts and condition.",
            PlayerSkill.Husbandry=>"Each practice rank: reduce the cold-season laying slowdown by up to four percentage points. No free feed or eggs.",
            _=>""
        };
        public static string MasteryUnlock(PlayerSkill skill)=>skill==PlayerSkill.Workshop?
            "Expert mending at a safe table or workshop: one cloth, up to 50 condition, eight minutes.":"";
        public static string Requirement(PlayerSkill skill)=>skill==PlayerSkill.Husbandry?"Successful paid animal care only. Cooking eggs or interrupted care give no XP.":skill==PlayerSkill.Mechanics?"Successful scrap repairs only. Battery replacement, fuel, failed or remote work give no XP.":skill==PlayerSkill.Gardening?"Nearby planting and harvest only. Crew work, water and failed actions give no XP.":skill==PlayerSkill.Fitness?"Real sprint movement only. Vehicles, blocked movement, stairs and time skips give no XP.":skill==PlayerSkill.Care?
            "Care XP: bleeding, wound ≥12 or health ≤75. No remote or crew treatment XP.":"Failed or interrupted actions give no XP. Repeatable actions must succeed again.";
    }
}
