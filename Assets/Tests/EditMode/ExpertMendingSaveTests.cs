using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ExpertMendingSaveTests
{
    [Test] public void ActualMasteryAndExpertRepairedConditionRoundTripWithoutNewReward()
    {
        var g=ExpertMendingTests.TrainActualMastery();ExpertMendingTests.AtTable(g);
        g.gear[1]=(int)Item.Coat+1;g.damage[1]=80;Assert.True(g.bag.Add(Item.Cloth));
        int earned=g.SkillPointsEarned,spent=g.SkillPointsSpent;
        string file=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.AreEqual(20,loaded.SkillXP(PlayerSkill.Workshop));Assert.True(loaded.ExpertMendingUnlocked);
            ExpertMendingTests.AtTable(loaded);
            Assert.AreEqual("Expert mending complete",loaded.ExpertMendWornGarment(1));
            Assert.True(SaveSlots.Write(file,loaded));loaded=SaveSlots.Read(file);Assert.NotNull(loaded);
            Assert.True(loaded.ExpertMendingUnlocked);Assert.AreEqual(30,loaded.damage[1]);
            Assert.AreEqual(0,loaded.bag.Count(Item.Cloth));Assert.AreEqual(earned,loaded.SkillPointsEarned);
            Assert.AreEqual(spent,loaded.SkillPointsSpent);
        }
        finally{File.Delete(file);}
    }
}
