using Greywood;
using NUnit.Framework;
public sealed class CalderMillTests
{
    [Test] public void AuthoredMillFireActuallyBurnsOriginalStock()
    {
        var g=new Expedition();var crate=g.ByKey(81).Find(Fixture.Box);
        Assert.Greater(crate.state.stock,0);Assert.False(g.CalderMillCold);
        g.Advance(450);Assert.True(g.CalderMillCold);Assert.AreEqual(0,crate.state.stock);Assert.AreEqual(0,crate.state.condition);
        Assert.False(g.CalderMillDiscovered);
    }
    [Test] public void FourthMaintenanceReceiptRejectsLegacyAndHasLocalizedLabels()
    {
        var g=new Expedition{tracking=Expedition.CalderWeatherTracking,calderWeatherRepairAt=300,calderWeatherRepairedDamage=4};
        g.RestoreCalderWeather();Assert.False(g.CalderWeatherDiscovered);Assert.Zero(g.tracking);Assert.False(g.TrackCalderWeather());
        foreach(string k in new[]{"Before the next storm","Storm maintenance filed","Rain damage repaired","File storm maintenance"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
    [Test] public void LegacyAndRemoteColdMillAreUnavailable()
    {
        var g=new Expedition();g.RestoreCalderMill();Assert.False(g.CalderMillDiscovered);Assert.False(g.TrackCalderMill());
        Assert.AreEqual("Reach the original storage bay safely",g.InspectCalderMillBay());
        Assert.AreEqual("Return safely to the cold timber yard log",g.FileCalderMill());
    }
    [Test] public void ColdMillLabelsAreBilingual()
    {
        foreach(string k in new[]{"The cold mill","Wait for the timber yard fire to go out","Inspect storage bay","Make a field dressing at the mill workbench","Spread aftermath filed","Contained aftermath filed"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
