using System;
using System.IO;
using Greywood;
using NUnit.Framework;

public sealed class GardenDroughtTests
{
    [Test] public void ActualDryingAndTwoRecoverySourcesProduceDifferentReports()=>GardenDroughtChecks.Run();

    [Test] public void PaidWaterDoesNotTurnIntoAnImmediateOrRemoteReport()
    {
        var g=GardenDroughtChecks.Prepare();GardenDroughtChecks.NaturallyAlert(g,true);
        var plot=g.camp.At(0);
        Assert.True(g.TrackGardenDrought());
        Assert.False(g.GardenDroughtCanFile);
        GardenDroughtChecks.At(g,plot.X+1.25f,plot.Z);
        Assert.AreEqual("Watered • 1 L",g.Tend(plot,2,"Water"));
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);
            Assert.NotNull(copy);Assert.True(copy.gardenDroughtIrrigated);
            Assert.AreEqual(Expedition.GardenDroughtTracking,copy.tracking);Assert.False(copy.GardenDroughtCanFile);
            for(int i=0;i<50&&!copy.GardenDroughtCanFile;i++)copy.Advance(5);
            Assert.AreEqual("Irrigation recorded",copy.FileGardenDrought());
            Assert.True(SaveSlots.Write(file,copy));copy=SaveSlots.Read(file);
            Assert.NotNull(copy);Assert.True(copy.gardenDroughtFiled);
            Assert.AreEqual("Drought report already filed",copy.FileGardenDrought());
        }
        finally{if(File.Exists(file))File.Delete(file);if(File.Exists(file+".writing"))File.Delete(file+".writing");}
    }

    [Test] public void GardenDroughtIsBilingual()
    {
        foreach(string k in new[]{"Before the roots fail","Get water to the drying garden","File drought report","Soil moisture at the marked bed","Crop loss recorded","Irrigation recorded","Regrowth recorded"})
        {Assert.AreEqual(k,FieldLocalization.Translate(k,false));Assert.AreNotEqual(k,FieldLocalization.Translate(k,true));}
    }
}
