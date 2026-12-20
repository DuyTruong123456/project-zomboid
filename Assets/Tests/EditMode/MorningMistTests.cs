using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class MorningMistTests
{
    [Test] public void LocalMistDeterministicAfterReload()
    {
        var g=new Expedition{minutes=385,X=Reedwater.PierEnd-.5f,Z=Reedwater.Z};g.Refresh(true);g.Travel(0);
        string f=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try {
            Assert.Greater(g.Mist,.8f);Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(g.Mist,copy.Mist,.001f);copy.minutes=780;Assert.AreEqual(0,copy.Mist);
            Assert.NotNull(Resources.Load<Shader>("Art/Mist"));
        } finally{File.Delete(f);}
    }
}
