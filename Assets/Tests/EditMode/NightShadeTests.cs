using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class NightShadeTests
{
    [Test] public void ShadeTypeAndLightCooldownPersist()
    {
        var g=new Expedition();g.enemies.Clear();
        var e=Infected.Wild(16470,-125,75,InfectedVariant.Shade);e.shadeCooldown=2.3f;e.shadeRecoil=.4f;g.enemies.Add(e);
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(5,(int)InfectedVariant.Listener);Assert.AreEqual(6,(int)InfectedVariant.Shade);
            Assert.AreEqual(InfectedVariant.Shade,copy.enemies[0].variant);
            Assert.AreEqual(2.3f,copy.enemies[0].shadeCooldown,.001f);Assert.True(copy.enemies[0].ShadeShield);
        } finally{File.Delete(f);}
    }
}
