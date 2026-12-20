using Greywood;
using UnityEngine;
using NUnit.Framework;
using System.IO;
public class WorldSliceTests
{
    [Test] public void PreserveRescueFireTimeAndWard()
    {
        var g=new Expedition{scares=false};g.enemies.Clear();g.Claim();g.Claim();
        var p=g.camp.people[0];g.X=p.x;g.Z=p.z-.7f;g.Refresh(true);
        g.Recruit(p,"Talk");g.Recruit(p,"Help");g.Recruit(p,"Follow");
        Assert.True(p.escort);
        g.fires[0].charred=true;g.TickClock(25.51);g.staffPass=true;
        var walker=new Infected(901,8,5){prone=2,axisX=1};g.enemies.Add(walker);
        string path=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);
            Assert.NotNull(loaded);Assert.AreEqual(g.day,loaded.day);Assert.AreEqual(g.minutes,loaded.minutes);
            Assert.IsTrue(loaded.fires[0].charred && loaded.staffPass && loaded.camp.people[0].escort);
            Assert.AreEqual(0,loaded.camp.people[0].homeId);Assert.AreEqual(2,loaded.enemies[0].prone);
            Assert.AreEqual(p.x,loaded.camp.people[0].x);
        }
        finally{File.Delete(path);}
    }
}
