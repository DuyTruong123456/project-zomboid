using System.Linq;
using Greywood;
using NUnit.Framework;

public sealed class SkillPointLedgerTests
{
    static Expedition Clinic()
    {
        var g=new Expedition{scares=false,silence=999,Open=true};
        g.enemies.Clear();g.X=g.CameraX=14;g.Z=g.CameraZ=0;
        g.Refresh(true);g.Travel(0);g.Step(0,0,false,false,true,.016f);g.Progress();
        Assert.True(g.Kit);Assert.AreEqual(4,g.SkillPointsEarned);
        return g;
    }

    [Test] public void ActualDiscoveryMissionAndPurchaseAreExplainedWithoutMutatingBalance()
    {
        var g=Clinic();
        var earned=g.EarnedSkillLedger();
        Assert.AreEqual(4,earned.Sum(r=>r.Points));
        Assert.AreEqual(g.ExplorationSkillPoints,earned.Where(r=>r.Kind is SkillLedgerKind.District or SkillLedgerKind.Landmark).Sum(r=>r.Points));
        Assert.AreEqual(g.MissionSkillPoints,earned.Where(r=>r.Kind is SkillLedgerKind.Mission or SkillLedgerKind.FieldReport or SkillLedgerKind.Personal).Sum(r=>r.Points));
        Assert.True(earned.Any(r=>r.Title=="Clinic supplies"&&r.Points==2));
        Assert.True(earned.Any(r=>r.Title=="Clinic"&&r.Points==1));
        var prison=g.ByKey(Parcel.Prison);Assert.False(earned.Any(r=>r.Title==prison.name));
        Assert.True(g.TrainTalent(TalentPath.Endurance));
        var spent=g.SpentSkillLedger();Assert.AreEqual(Expedition.TalentPathCount,spent.Count);
        Assert.AreEqual(3,spent.Sum(r=>r.Points));Assert.AreEqual(1,spent.Single(r=>r.Title=="Endurance").Rank);
        int points=g.SkillPointsEarned,available=g.SkillPointsAvailable,claims=g.skillPointLandmarks;
        int xp=g.SkillXP(PlayerSkill.Trailcraft),known=g.visited.Count,logs=g.entries.Count;
        g.EarnedSkillLedger();g.SpentSkillLedger();
        Assert.AreEqual(points,g.SkillPointsEarned);Assert.AreEqual(available,g.SkillPointsAvailable);
        Assert.AreEqual(claims,g.skillPointLandmarks);Assert.AreEqual(known,g.visited.Count);
        Assert.AreEqual(logs,g.entries.Count);Assert.AreEqual(xp,g.SkillXP(PlayerSkill.Trailcraft));
        Assert.AreEqual(1,g.SkillPointsAvailable);
    }

    [Test] public void EveryClaimBitAndEveryTalentRankReconcileExactly()
    {
        var g=new Expedition();
        g.skillPointDistricts=511;g.skillPointLandmarks=(1<<20)-1;
        g.skillPointMissions=(1<<20)-1;g.skillPointLeads=(1<<6)-1;g.skillPersonalStoryRewarded=true;
        var earned=g.EarnedSkillLedger();
        Assert.AreEqual(8,earned.Count(r=>r.Kind==SkillLedgerKind.District));
        Assert.AreEqual(20,earned.Count(r=>r.Kind==SkillLedgerKind.Landmark));
        Assert.AreEqual(20,earned.Count(r=>r.Kind==SkillLedgerKind.Mission));
        Assert.AreEqual(6,earned.Count(r=>r.Kind==SkillLedgerKind.FieldReport));
        Assert.AreEqual(1,earned.Count(r=>r.Kind==SkillLedgerKind.Personal));
        Assert.AreEqual(g.SkillPointsEarned,earned.Sum(r=>r.Points));Assert.AreEqual(77,g.SkillPointsEarned);
        for(int rank=0;rank<=3;rank++)
        {
            g.skillPointTalents=new[]{rank,rank,rank,rank,rank,rank,rank};
            int expected=rank==0?0:rank==1?3:rank==2?8:15;
            var spent=g.SpentSkillLedger();
            Assert.True(spent.All(r=>r.Rank==rank&&r.Points==expected));
            Assert.AreEqual(expected*Expedition.TalentPathCount,g.SkillPointsSpent);
            Assert.AreEqual(g.SkillPointsSpent,spent.Sum(r=>r.Points));
        }
        g.skillPointDistricts|=int.MinValue;g.skillPointLandmarks|=int.MinValue;
        g.skillPointMissions|=int.MinValue;g.skillPointLeads|=int.MinValue;
        Assert.AreEqual(77,g.EarnedSkillLedger().Sum(r=>r.Points));
    }

    [Test] public void HistoricalMalformedDiscoveryClaimsDoNotExposeUndiscoveredTitles()
    {
        var g=new Expedition();
        g.skillPointDistricts=1<<8;g.skillPointLandmarks=1<<5; // prison bit
        var rows=g.EarnedSkillLedger();
        Assert.AreEqual(2,rows.Count);Assert.AreEqual(2,rows.Sum(r=>r.Points));
        Assert.True(rows.All(r=>r.Title=="Previously recorded discovery"));
        Assert.False(g.visited.Contains(Parcel.Prison));
        var prison=g.ByKey(Parcel.Prison);g.X=g.CameraX=prison.x;g.Z=g.CameraZ=prison.z-prison.d-1.25f;g.Refresh(true);g.Travel(0);g.enemies.Clear();
        Assert.True(g.visited.Contains(Parcel.Prison));
        Assert.True(g.EarnedSkillLedger().Any(r=>r.Title==prison.name));
    }

    [Test] public void LegacyThreeRankRecordAndEarnedSourcesRemainReadable()
    {
        var g=Clinic();g.skillPointTalents=new[]{1,0,0};
        Assert.True(g.RestoreCounty());
        Assert.AreEqual(Expedition.TalentPathCount,g.SpentSkillLedger().Count);
        Assert.AreEqual(3,g.SpentSkillLedger().Sum(r=>r.Points));
        Assert.AreEqual(1,g.SkillPointsAvailable);
        Assert.AreEqual(g.SkillPointsEarned,g.EarnedSkillLedger().Sum(r=>r.Points));
    }

    [Test] public void AllEarnedMissionTitlesAndCategoriesAreVietnameseAndEnglishPreserved()
    {
        var g=new Expedition();g.skillPointMissions=(1<<20)-1;g.skillPointLeads=(1<<6)-1;g.skillPersonalStoryRewarded=true;
        foreach(var row in g.EarnedSkillLedger().Concat(g.SpentSkillLedger()))
        foreach(string text in new[]{row.Title,row.Category})
        {
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true),text);
            Assert.AreEqual(text,FieldLocalization.Translate(text,false));
        }
        foreach(string text in new[]{"Point ledger","Earned points","Spent points","Reward claims","Previously recorded discovery","Discovered district","Discovered landmark","Each talent costs 3, 5, then 7 points. Practice XP is separate.","No reward claims yet.","Only earned claims appear here. Revisits and repeated reports do not grant more points."})
        {
            Assert.AreNotEqual(text,FieldLocalization.Translate(text,true),text);
            Assert.AreEqual(text,FieldLocalization.Translate(text,false));
        }
    }
}
