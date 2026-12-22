using Greywood;
using NUnit.Framework;
public sealed class IrisExitTests
{
    [Test] public void FourthWitnessedHandoverRejectsLegacyAndLocalizes()
    {
        var old=new Expedition{tracking=Expedition.IrisHandoverTracking,irisHandoverAt=700,irisHandoverCourier=0,irisHandoverAmount=1};
        old.RestoreIrisHandover();Assert.False(old.IrisHandoverDiscovered);Assert.Zero(old.tracking);Assert.False(old.TrackIrisHandover());
        foreach(string k in new[]{"A road for everyone","Road handover filed","Road handover unfinished","File road handover"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
    [Test] public void OldSaveAndRemoteIrisCannotGrantRoute()
    {
        var g=new Expedition();g.RestoreIrisExit();Assert.False(g.IrisExitDiscovered);Assert.False(g.TrackIrisExit());Assert.False(g.IrisExitCanFile);
        Assert.AreEqual("Meet Iris safely outside the public doors",g.FileIrisExit());
    }
    [Test] public void ActualMallExitHasSeparateGroundFloorPassages()
    {
        var g=new Expedition();var h=g.ByKey(Parcel.Mall);var a=h.Find(Fixture.Door);var b=h.items.Find(o=>o.label=="Outfitters shutter");
        Assert.NotNull(a);Assert.NotNull(b);Assert.Greater(b.Z,a.Z);
        Assert.AreEqual(2,h.Room(b.X,b.Z+2.8f));Assert.False(h.Contains(a.X,a.Z-3.9f));
    }
    [Test] public void IrisExitLabelsAreBilingual()
    {
        foreach(string k in new[]{"Back through the front doors","Ask Iris to follow","Lead Iris through the Outfitters shutter","Lead Iris through the public doors","Iris’s exit route filed"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
