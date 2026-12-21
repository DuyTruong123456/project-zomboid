using System;
using Greywood;
using NUnit.Framework;
public sealed class OriginPhysiqueAppearanceTests
{
    [Test] public void NaturalProfilesBoundedAndAttachmentShiftMatchesFittedFabric()
    {
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            var p=OriginPhysiqueAppearance.Profile(origin);
            Assert.That(p.lean,Is.InRange(0,1));Assert.That(p.stocky,Is.InRange(0,1));
            Assert.LessOrEqual(p.lean+p.stocky,1);
            Assert.That(p.fittedAdult,Is.InRange(0,1));
            Assert.AreEqual(origin is SurvivorOrigin.ClinicAide or SurvivorOrigin.Projectionist,p.fittedAdult>0);
            Assert.AreEqual(origin==SurvivorOrigin.Morgan,p.Original);
            foreach(var anchor in new[]{OriginAnchor.Waist,OriginAnchor.Chest,OriginAnchor.Neck,OriginAnchor.LeftUpperArm})
            {
                float shift=OriginPhysiqueAppearance.ForwardShift(p,anchor);
                Assert.That(shift,Is.InRange(-.0041f,.0041f));
                if(anchor==OriginAnchor.Neck||anchor==OriginAnchor.LeftUpperArm)Assert.AreEqual(0,shift);
            }
        }
        Assert.Less(OriginPhysiqueAppearance.ForwardShift(OriginPhysiqueAppearance.Profile(SurvivorOrigin.Projectionist),OriginAnchor.Chest),0);
        Assert.Greater(OriginPhysiqueAppearance.ForwardShift(OriginPhysiqueAppearance.Profile(SurvivorOrigin.RailTechnician),OriginAnchor.Waist),0);
    }
}
