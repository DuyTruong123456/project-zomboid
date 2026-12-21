using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class OriginFaceGeometryTests
{
    [Test] public void OriginalMorganAndFiveDistinctBoundedFaceProfiles()
    {
        var profiles=new HashSet<(float,float,float,float)>();
        foreach(SurvivorOrigin origin in Enum.GetValues(typeof(SurvivorOrigin)))
        {
            var p=OriginFaceGeometry.Profile(origin);
            Assert.That(p.narrow,Is.InRange(0,1));Assert.That(p.broad,Is.InRange(0,1));Assert.That(p.weathered,Is.InRange(0,1));
            Assert.LessOrEqual(p.narrow+p.broad+p.weathered,1.001f);
            Assert.That(p.adultSoft,Is.InRange(0,1));Assert.AreEqual(origin is SurvivorOrigin.ClinicAide or SurvivorOrigin.Projectionist,p.adultSoft>0);
            Assert.AreEqual(origin==SurvivorOrigin.Morgan,p.Original);
            Assert.True(profiles.Add((p.narrow,p.broad,p.weathered,p.adultSoft)));
        }
        Assert.AreEqual(6,profiles.Count);
    }
}
