using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Greywood;

public sealed class SceneTests
{
    static void VerifySources()
    {
        var voices=Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        var oneShots=System.Array.FindAll(voices,v=>!v.loop);
        Assert.AreEqual(16+InfectedVocalDirector.MaxLiveVoices,oneShots.Length);
        Assert.AreEqual(16,System.Array.FindAll(oneShots,v=>v.gameObject.name=="Spatial voice").Length);
        for(int i=0;i<InfectedVocalDirector.MaxLiveVoices;i++)
            Assert.AreEqual(1,System.Array.FindAll(oneShots,v=>v.gameObject.name=="Infected individual voice "+i).Length);
        var loops=System.Array.FindAll(voices,v=>v.loop);
        CollectionAssert.AreEquivalent(new[]{"wind","rain","breath","engine","rolling","blaze","roofRain","nightLife","poweredHum","woodlandDay"},System.Array.ConvertAll(loops,v=>v.clip.name));
    }
    [UnityTest]
    public IEnumerator ReloadSceneAndReuseVoices()
    {
        for(int i=0;i<2;i++)
        {
            yield return SceneManager.LoadSceneAsync("Greywood");
            yield return null;
            Assert.IsNotNull(Object.FindFirstObjectByType<GameBootstrapper>());
            Assert.AreEqual(1,Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length);
            VerifySources();
            Assert.IsTrue(Object.FindFirstObjectByType<Camera>().orthographic);
        }
        var sim=Object.FindFirstObjectByType<GameBootstrapper>().Current;
        for(int i=0;i<64;i++) sim.Noise(0,0,3,"step");
        VerifySources();
        yield return SceneManager.LoadSceneAsync("Greywood");
        LogAssert.NoUnexpectedReceived();
    }
}
