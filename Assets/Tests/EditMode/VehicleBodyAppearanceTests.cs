using Greywood;
using NUnit.Framework;
public sealed class VehicleBodyAppearanceTests
{
    [Test] public void ActualBodyConditionAndWreckDetermineWearWithoutGameplayChanges()
    {
        var v=Vehicle.Create(900,2,0,0,0,10);
        foreach(var c in new[]{100,89,60,59,20,0})
        {
            v.parts[(int)CarPart.Body]=c;
            Assert.AreEqual(c==0?VehicleBodyLook.Ruined:c<60?VehicleBodyLook.Battered:c<90?VehicleBodyLook.Weathered:VehicleBodyLook.Clean,VehicleBodyAppearance.Look(v));
        }
        v.parts[(int)CarPart.Body]=100;v.wreck=Wreck.Burnt;Assert.AreEqual(VehicleBodyLook.Ruined,VehicleBodyAppearance.Look(v));
        Assert.AreEqual(0.18f,VehicleBodyAppearance.BaseLift(2));Assert.AreEqual(.39f,VehicleBodyAppearance.WheelRadius(2));
        Assert.AreEqual(.323f,VehicleBodyAppearance.WheelRadius(0));Assert.AreEqual(0,VehicleBodyAppearance.BaseLift(0));
    }
    [Test] public void DistinctDamagedProfilesPreserveActualFleet()
    {
        var g=new Expedition();var flip=g.fleet[3];var body=flip.parts[(int)CarPart.Body];
        Assert.True(flip.Ruined&&VehicleWreckAppearance.Underbody(flip));
        Assert.That(VehicleWreckAppearance.RootLift(flip),Is.InRange(1.1f,1.4f));
        Assert.That(VehicleWreckAppearance.MissingWheel(flip),Is.InRange(2,3));
        Assert.AreEqual(1,VehicleWreckAppearance.MissingWheel(g.fleet[2]));
        Assert.True(VehicleWreckAppearance.IntactTrim(g.fleet[0]));
        Assert.False(VehicleWreckAppearance.IntactTrim(flip));
        Assert.AreEqual(body,flip.parts[(int)CarPart.Body]);
        Assert.AreEqual(WindowLook.Missing,VehicleConditionAppearance.Windows(flip));
    }
}
