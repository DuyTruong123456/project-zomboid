using Greywood;
using NUnit.Framework;
public sealed class MaraFollowTests
{
    [Test] public void ActualFirstAndSecondReportsThenSafeThirdAdmission()
    {
        var g=MaraLivingWardModelTests.Prepare();MaraLivingWardModelTests.Batch(g);MaraLivingWardModelTests.NearStation(g);
        Assert.AreEqual("Ward supplies recorded",g.FileMaraWard(false));Assert.False(g.MaraFollowDiscovered);
        var o=g.ByKey(Parcel.Mercy).Find(Fixture.Note);
        g.X=g.CameraX=o.X+.65f;g.Z=g.CameraZ=o.Z;g.Refresh(true);g.Travel(0);g.Act(o,"Inspect");
        Assert.True(g.MaraFollowActive);Assert.True(g.TrackMaraFollow());Assert.False(g.MaraFollowCanRegister);
    }
    [Test] public void OldSaveCannotInventCareOrAReport()
    {
        var g=new Expedition();g.RestoreMaraFollow();Assert.False(g.MaraFollowDiscovered);Assert.False(g.MaraFollowCanCheck);
        Assert.AreEqual("Return safely to Mercy admissions with the follow-up",g.FileMaraFollow());
    }
    [Test] public void FollowupRoundLabelsAreBilingual()
    {
        foreach(string k in new[]{"The follow-up round","Register local infirmary","Witness paid treatment by the local medic","Check recovering resident","Follow-up round filed"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
