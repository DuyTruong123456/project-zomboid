using Greywood;
using NUnit.Framework;
using UnityEngine;
using System.IO;
public class VehicleTests
{
    [Test] public void CatalogAndOccupiedSave()
    {
        var models=Resources.Load<VehicleCatalog>("MotorPool").models;
        Assert.AreEqual(2,models.Length);
        for(int i=0;i<models.Length;i++)Assert.AreEqual(JsonUtility.ToJson(VehicleDefinition.Types[i]),JsonUtility.ToJson(models[i]));
        var g=new Expedition{scares=false,X=5.1f,Z=6};g.enemies.Clear();g.Refresh(true);
        var v=g.fleet[0];Assert.True(g.Board(v));g.boarding=0;g.Ignition();g.Headlights();
        v.trunk.Insert(Item.Axe,32);v.parts[7]=13;
        g.fleet[1].parts[6]=0;
        for(int i=0;i<25;i++)g.Drive(1,.3f,false,.04f);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var r=SaveSlots.Read(path);Assert.NotNull(r);
            Assert.AreEqual(1,r.driver);Assert.AreEqual(v.x,r.Car.x);Assert.AreEqual(v.z,r.Car.z);
            Assert.AreEqual(v.yaw,r.Car.yaw);Assert.AreEqual(v.fuel,r.Car.fuel);
            Assert.AreEqual(13,r.Car.parts[7]);Assert.AreEqual(32,r.Car.trunk.wear[1]);
            Assert.True(r.Car.lights && r.Car.running && r.Car.owned && r.fleet[1].Ruined);
            Assert.AreEqual(Wreck.Burnt,r.fleet[2].wreck);
            r.fleet[2].id=1;Assert.False(r.RestoreCounty());
        }
        finally { File.Delete(path); }
    }
    [Test] public void LegacyDefaultsAndNoise()
    {
        var g=new Expedition{X=5.1f,Z=6};JsonUtility.FromJsonOverwrite("{\"day\":3}",g);
        g.enemies.Clear();g.Refresh(true);Assert.True(g.Board(g.fleet[0]));
        g.boarding=0;var e=new Infected(100,8,18);g.enemies.Add(e);g.Ignition();
        Assert.AreEqual(Intent.Investigate,e.intent);
        Assert.True(g.RestoreCounty());
    }
}
