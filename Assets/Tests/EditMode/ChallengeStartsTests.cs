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
    [Test] public void BabyModeFreezesInfectedAndNeedsButPreservesNormalDifficultyAndSave()
    {
        var baby=new Expedition{difficulty=Expedition.BabyDifficulty,scares=true,minutes=720,silence=999};
        Assert.True(baby.ChooseOrigin(SurvivorOrigin.RailTechnician));
        Assert.True(baby.ChooseStartChallenge(StartChallenge.ExhaustedArrival));
        Assert.AreEqual(0,baby.hunger);Assert.AreEqual(0,baby.thirst);
        baby.X=baby.CameraX=6.2f;baby.Z=baby.CameraZ=8.2f;baby.Refresh(true);baby.Travel(0);baby.Plant();
        var near=new Infected(50198,baby.X+.85f,baby.Z){intent=Intent.Hunt,wind=.01f,memory=8};
        var remote=new Infected(1000,-57,-60){intent=Intent.Roam};
        baby.enemies.Add(near);baby.enemies.Add(remote);
        float x=near.x,z=near.z,rx=remote.x,rz=remote.z,health=baby.health;
        baby.Noise(baby.X,baby.Z,30,"door");
        for(int i=0;i<80;i++)baby.Step(0,0,false,false,false,.05f);
        baby.Advance(360);
        Assert.AreEqual(x,near.x);Assert.AreEqual(z,near.z);Assert.AreEqual(rx,remote.x);Assert.AreEqual(rz,remote.z);
        Assert.AreEqual(Intent.Idle,near.intent);Assert.AreEqual(health,baby.health);
        Assert.AreEqual(0,baby.hunger);Assert.AreEqual(0,baby.thirst);Assert.True(baby.BabyMode);
        string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,baby));var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.True(copy.BabyMode);Assert.AreEqual(0,copy.hunger);Assert.AreEqual(0,copy.thirst);
            for(int difficulty=0;difficulty<=3;difficulty++)
            {
                var normal=new Expedition{difficulty=difficulty,scares=false,minutes=720};
                float h=normal.hunger,t=normal.thirst;normal.Advance(60);
                Assert.False(normal.BabyMode);Assert.Greater(normal.hunger,h);Assert.Greater(normal.thirst,t);
                Assert.True(SaveSlots.Write(path,normal));Assert.AreEqual(difficulty,SaveSlots.Read(path).difficulty);
            }
            var invalid=new Expedition{difficulty=5};Assert.True(SaveSlots.Write(path,invalid));Assert.IsNull(SaveSlots.Read(path));
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
    }
}
