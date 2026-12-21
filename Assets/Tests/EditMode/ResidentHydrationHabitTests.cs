using Greywood;
using NUnit.Framework;
using System.IO;
using UnityEngine;
public sealed class ResidentHydrationHabitTests
{
    [Test] public void ActualIndividualRoutine(){ResidentHydrationHabitChecks.Run();}
    [Test] public void AuthoredHabitsRemainStableThroughSave()
    {
        var g=ResidentHydrationHabitChecks.Worksite(out var early,out var late);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);
            Assert.AreEqual(48,copy.camp.people[early.id].HydrationThreshold);Assert.AreEqual(55,copy.camp.people[late.id].HydrationThreshold);
            Assert.AreNotEqual("Early water breaks",FieldLocalization.Translate("Early water breaks",true));
            Assert.AreNotEqual("Later water breaks",FieldLocalization.Translate("Later water breaks",true));
        }
        finally{File.Delete(path);}
    }
}
