using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public class FieldTests
{
    [Test] public void JournalAndWeaponPersist()
    {
        string file=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            var g=new Expedition{callsign="An",difficulty=2,pressure=1.5f};
            g.Draw(-1);g.Hands(.4f);g.pistolWear=17;g.LogEntry("Relay");
            g.marks.Add(new Mark{x=12,z=17,text="Camp"});g.pin=0;
            Assert.True(SaveSlots.Write(file,g));
            var saved=SaveSlots.Read(file);
            Assert.AreEqual("An",saved.callsign);Assert.AreEqual(-1,saved.Drawn);Assert.AreEqual(83,saved.Condition(-1));
            Assert.AreEqual(1.5f,saved.pressure);Assert.AreEqual("Camp",saved.Objective);Assert.AreEqual(1,saved.entries.Count);
        } finally {File.Delete(file);}
    }
    [Test] public void WeaponDrawGuards()
    {
        var g=new Expedition();
        g.bag.Insert(Item.Axe,26);int key=(int)Item.Axe+1;
        Assert.True(g.Draw(key));g.Hands(.12f);g.grab=.3f;g.Hands(.3f);
        Assert.AreEqual(0,g.Drawn);Assert.False(g.Draw(-1));
        g.grab=0;Assert.True(g.Draw(key));g.Hands(.4f);
        Assert.AreEqual(74,g.Condition(key));Assert.False(g.StartReload());
        Assert.True(g.Draw(0));g.Hands(.4f);Assert.AreEqual(74,g.Condition(key));
    }
}
