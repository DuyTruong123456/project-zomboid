using Greywood;
using NUnit.Framework;
public sealed class CrewPortraitAppearanceTests
{
    [Test] public void CloserRealHeadPhotoAndNativeVisibleBobSideKeepExistingTextureBudget()
    {
        Assert.AreEqual(256,CrewPortraitAppearance.Width(false,false));
        Assert.AreEqual(128,CrewPortraitAppearance.Width(true,false));
        Assert.AreEqual(128,CrewPortraitAppearance.Width(false,true));
        Assert.That(CrewPortraitAppearance.HeadSize(false),Is.InRange(.26f,.30f));
        Assert.That(CrewPortraitAppearance.HeadSize(true),Is.InRange(.30f,.32f));
        Assert.GreaterOrEqual(.49f/CrewPortraitAppearance.HeadSize(false),1.7f);
        Assert.AreEqual(-32,CrewPortraitAppearance.Orbit(OriginHairStyle.LayeredBob,1,false));
        Assert.AreEqual(-32,CrewPortraitAppearance.Orbit(OriginHairStyle.LayeredBob,7,false));
        Assert.That(CrewPortraitAppearance.Orbit(OriginHairStyle.LayeredBob,1,true),Is.InRange(-10,10));
        Assert.AreNotEqual(28,CrewPortraitAppearance.Layer);Assert.AreEqual(1<<CrewPortraitAppearance.Layer,CrewPortraitAppearance.LightMask);
    }
}
