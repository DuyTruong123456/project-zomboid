using Greywood;
using NUnit.Framework;
public sealed class MorganLunchTests
{
    [Test] public void FourthSharedBookMemoryRequiresRealPriorStory()
    {
        var old=new Expedition{tracking=Expedition.MorganReadingTracking,morganReadingAt=400};
        old.RestoreMorganReading();Assert.False(old.MorganReadingDiscovered);Assert.Zero(old.tracking);
        foreach(string k in new[]{"The school lives on","Library memory filed","Shared book • actual reading break","File library memory"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
    [Test] public void ExactStoredMealDeadlineRemainsObservableUntilConsumed()
    {
        var bag=new Pack();Assert.True(bag.AddMeal(1800,2));Assert.True(bag.AddMeal(1840));
        Assert.True(bag.HasMealDeadline(1800));Assert.True(bag.Take(Item.Ration,2));Assert.False(bag.HasMealDeadline(1800));Assert.True(bag.HasMealDeadline(1840));
    }
    [Test] public void OldSaveAndRemoteRecordDoNotCreateAWillowMeal()
    {
        var g=new Expedition();g.RestoreMorganLunch();Assert.False(g.MorganLunchDiscovered);Assert.False(g.MorganLunchCanFile);
        Assert.AreEqual("Return to the secure Willow principal's file after the meal",g.FileMorganLunch());
    }
    [Test] public void WillowLunchIsBilingual()
    {
        foreach(string k in new[]{"Lunch at Willow","Queue a paid meal at the Willow hearth","Witness a resident eat a fresh Willow serving","File Willow lunch record","Willow lunch recorded"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
