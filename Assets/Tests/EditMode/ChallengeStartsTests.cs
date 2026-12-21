using Greywood;
using NUnit.Framework;
public sealed class ChallengeStartsTests
{
    static Expedition Run(SurvivorOrigin id)
    {
        var g=new Expedition{difficulty=2,pressure=1.5f,scares=false,hardcore=true};
        Assert.True(g.ChooseOrigin(id));return g;
    }
    static int WorldStock(Expedition g)
    {
        int sum=0;foreach(var p in g.parcels){foreach(var o in p.items)sum+=o.state.stock;
            if(p.above!=null)foreach(var o in p.above.items)sum+=o.state.stock;}return sum;
    }
    [Test] public void EveryOriginRetainsDefaultOrGetsOnlyExplicitBoundedStartEffects()
    {
        for(int i=0;i<SurvivorBackground.Count;i++)
        {
            var id=(SurvivorOrigin)i;var basis=Run(id);
            foreach(StartChallenge preset in new[]{StartChallenge.Standard,StartChallenge.LeanSupplies,StartChallenge.ExhaustedArrival})
            {
                var g=Run(id);Assert.True(g.ChooseStartChallenge(preset));Assert.AreEqual(preset,g.StartPreset);
                Assert.False(g.ChooseStartChallenge(StartChallenge.Standard));Assert.False(g.ChooseOrigin(id));
                Assert.AreEqual(id,g.Origin);Assert.True(g.HasPersonalStory);
                Assert.AreEqual(0,g.Stage);Assert.AreEqual(0,g.PersonalStoryStage);Assert.True(g.Home);
                Assert.AreEqual(basis.health,g.health);Assert.AreEqual(basis.day,g.day);Assert.AreEqual(basis.minutes,g.minutes);
                Assert.AreEqual(basis.pressure,g.pressure);Assert.AreEqual(basis.difficulty,g.difficulty);Assert.AreEqual(basis.hardcore,g.hardcore);
                Assert.AreEqual(basis.Primary,g.Primary);Assert.AreEqual(basis.SkillPointsEarned,g.SkillPointsEarned);
                foreach(PlayerSkill s in new[]{PlayerSkill.Care,PlayerSkill.Trailcraft,PlayerSkill.Workshop})Assert.AreEqual(basis.SkillXP(s),g.SkillXP(s));
                Assert.AreEqual(WorldStock(basis),WorldStock(g));Assert.AreEqual(basis.enemies.Count,g.enemies.Count);
                foreach(Item item in System.Enum.GetValues(typeof(Item)))
                {
                    int expected=basis.bag.Count(item);
                    if(preset==StartChallenge.LeanSupplies&&(item is Item.Food or Item.Bandage))expected--;
                    Assert.AreEqual(expected,g.bag.Count(item),item.ToString());
                }
                Assert.AreEqual(preset==StartChallenge.LeanSupplies?System.Math.Max(1,basis.rounds-2):basis.rounds,g.rounds);
                Assert.AreEqual(preset==StartChallenge.ExhaustedArrival?basis.hunger+18:basis.hunger,g.hunger);
                Assert.AreEqual(preset==StartChallenge.ExhaustedArrival?basis.thirst+18:basis.thirst,g.thirst);
                Assert.AreEqual(preset==StartChallenge.ExhaustedArrival?basis.fatigue+20:basis.fatigue,g.fatigue);
                Assert.AreEqual(preset==StartChallenge.ExhaustedArrival?.65f:basis.Energy,g.Energy);
                if(preset==StartChallenge.ExhaustedArrival)
                {
                    float before=g.thirst;g.Consume(Item.Water);Assert.Less(g.thirst,before);
                    before=g.hunger;g.Consume(Item.Food);Assert.Less(g.hunger,before);
                }
            }
        }
    }
    [Test] public void ScavengedHomesAreOptInAndPreserveActualOriginAndMissionStock(){ScavengedHomesChecks.Run();}
    [Test] public void PresetRejectsUnchosenOrPlayedGamesAndRestoreNeverReapplies()
    {
        var raw=new Expedition();Assert.False(raw.ChooseStartChallenge(StartChallenge.LeanSupplies));
        var g=Run(SurvivorOrigin.Morgan);
        Assert.False(g.ChooseStartChallenge((StartChallenge)99));
        g.LogEntry("A real entry");Assert.False(g.ChooseStartChallenge(StartChallenge.LeanSupplies));
        var old=Run(SurvivorOrigin.Morgan);int rounds=old.rounds;
        old.RestoreStartChallenge();Assert.AreEqual(StartChallenge.Standard,old.StartPreset);
        Assert.False(old.ChooseStartChallenge(StartChallenge.LeanSupplies));Assert.AreEqual(rounds,old.rounds);
        old.startChallenge=99;old.RestoreStartChallenge();Assert.AreEqual(StartChallenge.Standard,old.StartPreset);
    }
}
