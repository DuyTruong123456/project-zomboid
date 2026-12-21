using Greywood;
using NUnit.Framework;
public sealed class PlayerFabricAppearanceTests
{
    [Test] public void MudLookUsesExistingFiniteActualSoleLoad()
    {
        var g=FootstepSurfaceChecks.MudTracks();Assert.AreEqual(3,PlayerFabricAppearance.MudLevel(g.mudBootSteps));
        g.Advance(35);Assert.Zero(PlayerFabricAppearance.MudLevel(g.mudBootSteps));
        Assert.AreEqual(0,PlayerFabricAppearance.MudLevel(-1));Assert.AreEqual(3,PlayerFabricAppearance.MudLevel(99));
        Assert.Less(PlayerFabricAppearance.MudBlend(1),PlayerFabricAppearance.MudBlend(3));Assert.AreEqual(.48f,PlayerFabricAppearance.MudBlend(3));
    }
    [Test] public void ActualExposureAndShelterControlVisualState()
    {
        var g=new Expedition{X=-90,Z=49,day=1,minutes=455,scares=false};
        Assert.AreEqual(FabricWetLook.Dry,PlayerFabricAppearance.Look(g.wetness));
        g.Advance(45);Assert.AreEqual(FabricWetLook.Damp,PlayerFabricAppearance.Look(g.wetness));
        g.Advance(45);Assert.AreEqual(FabricWetLook.Soaked,PlayerFabricAppearance.Look(g.wetness));
        g.X=g.Z=0;g.Refresh(true);g.Advance(180);Assert.AreEqual(FabricWetLook.Dry,PlayerFabricAppearance.Look(g.wetness));
    }
    [Test] public void WetFabricThresholdsAndRestrainedTintOnly()
    {
        Assert.AreEqual(FabricWetLook.Dry,PlayerFabricAppearance.Look(14.99f));
        Assert.AreEqual(FabricWetLook.Damp,PlayerFabricAppearance.Look(15f));
        Assert.AreEqual(FabricWetLook.Soaked,PlayerFabricAppearance.Look(55f));
        Assert.AreEqual(FabricWetLook.Dry,PlayerFabricAppearance.Look(float.NaN));
        foreach(bool boots in new[]{true,false})
        {
            Assert.Less(PlayerFabricAppearance.Shade(FabricWetLook.Soaked,boots),PlayerFabricAppearance.Shade(FabricWetLook.Damp,boots));
            Assert.Greater(PlayerFabricAppearance.Gloss(FabricWetLook.Soaked,.19f,boots),.19f);
            Assert.AreEqual(1,PlayerFabricAppearance.Shade(FabricWetLook.Dry,boots));
            Assert.AreEqual(.19f,PlayerFabricAppearance.Gloss(FabricWetLook.Dry,.19f,boots));
        }
        Assert.True(PlayerFabricAppearance.Fabric("Cloth_hoodie"));Assert.True(PlayerFabricAppearance.Fabric("Cloth_boots"));
        Assert.False(PlayerFabricAppearance.Fabric("Skin"));Assert.False(PlayerFabricAppearance.Fabric("Hair_short02"));
    }
}
