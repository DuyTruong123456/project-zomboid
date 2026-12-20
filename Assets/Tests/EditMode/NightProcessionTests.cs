using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class NightProcessionTests
{
    [Test] public void ProcessionRouteAndDaySurviveSave()
    {
        var g=new Expedition{minutes=1100,day=2};g.enemies.Clear();
        g.processionDay[0]=2;g.processionSeenDay[0]=2;
        var e=new Infected(16450,60,40){procession=true,processionX=60,processionZ=72,intent=Intent.Roam};
        g.enemies.Add(e);
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(2,copy.processionDay[0]);Assert.AreEqual(2,copy.processionSeenDay[0]);
            Assert.True(copy.enemies[0].procession);Assert.AreEqual(72,copy.enemies[0].processionZ);
            Assert.AreEqual(Intent.Roam,copy.enemies[0].intent);
            copy.X=60;copy.Z=51;copy.Refresh(true);copy.Travel(0);Assert.AreEqual(1,copy.ProcessionAlive(0));
        } finally{File.Delete(f);}
    }
}
