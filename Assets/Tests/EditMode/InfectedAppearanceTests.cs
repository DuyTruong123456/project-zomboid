using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class InfectedAppearanceTests
{
    [Test] public void StableIndividualWardrobes()=>InfectedIndividualChecks.Run();
    [Test] public void StableIndividualPostureVariants()=>InfectedIndividualChecks.Postures();
    [Test] public void ClassicEncounterRolesAndPalettes()
    {
        foreach(int offset in new[]{0,400})
        foreach(int campus in new[]{Parcel.School,Parcel.Prison,Parcel.Mall})
        {
            int id=9000+(campus+offset)*10;
            var expected=campus==Parcel.School?InfectedAttire.Academic:campus==Parcel.Prison?InfectedAttire.Detention:InfectedAttire.Retail;
            for(int n=0;n<(campus==Parcel.Mall?6:campus==Parcel.Prison?3:1);n++)
                Assert.AreEqual(expected,InfectedAppearance.Attire(id+n,false,false,InfectedVariant.Classic));
        }
        Assert.AreEqual(InfectedAttire.Officer,InfectedAppearance.Attire(Parcel.PoliceOfficer,true,false,InfectedVariant.Classic));
        Assert.AreEqual(InfectedAttire.FireCrew,InfectedAppearance.Attire(Parcel.BurnedFirefighter,false,true,InfectedVariant.Classic));
        Assert.AreEqual(InfectedAttire.Authored,InfectedAppearance.Attire(Parcel.CinderSoldier,true,false,InfectedVariant.Classic));
        var colors=new HashSet<int>();
        for(int id=1;id<=100;id++)colors.Add(InfectedAppearance.Tint(InfectedAttire.Civilian,id,"Cloth_shirt"));
        Assert.AreEqual(10,colors.Count);
        foreach(InfectedVariant variant in Enum.GetValues(typeof(InfectedVariant)))
        {
            var attire=InfectedAppearance.Attire(16100,false,false,variant);
            Assert.That(InfectedAppearance.TrimCount(attire),Is.InRange(0,2));
            if(variant!=InfectedVariant.Classic)Assert.AreEqual(0,InfectedAppearance.TrimCount(attire));
            if(variant!=InfectedVariant.Classic)Assert.AreEqual(-1,InfectedAppearance.Tint(attire,16100,"Skin"));
            else Assert.GreaterOrEqual(InfectedAppearance.Tint(attire,16100,"Skin"),0);
        }
    }
}
