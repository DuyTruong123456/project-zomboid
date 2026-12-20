using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class InfectedGazeTests
{
    [Test] public void GazePersistsAndOldHeadingIsRebuilt()
    {
        var g=new Expedition();g.enemies.Clear();
        g.enemies.Add(new Infected(981,30,25){gazeX=-.6f,gazeZ=.8f});
        g.enemies.Add(new Infected(982,32,25));
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(-.6f,copy.enemies[0].gazeX,.001);Assert.AreEqual(.8f,copy.enemies[0].gazeZ,.001);
            var e=copy.enemies[1];Assert.AreEqual(1,Expedition.Distance(e.gazeX,e.gazeZ,0,0),.001);
        } finally{File.Delete(f);}
    }
}
