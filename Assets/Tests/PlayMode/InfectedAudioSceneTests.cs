using System;
using System.Collections;
using System.Reflection;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class InfectedAudioSceneTests
{
    [UnityTest] public IEnumerator RealStatusClipsAndSpatialVoicePool()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var controller=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(controller);
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        var sound=(Soundscape)typeof(GameBootstrapper).GetField("sounds",Private).GetValue(controller);
        var original=(Expedition)typeof(GameBootstrapper).GetField("game",Private).GetValue(controller);
        Assert.NotNull(sound);
        foreach(InfectedVocal cue in Enum.GetValues(typeof(InfectedVocal)))
        for(int take=1;take<=3;take++)
        {
            string path="Art/Audio/Infected/"+cue.ToString().ToLowerInvariant()+"_"+take.ToString("00");
            var imported=Resources.Load<AudioClip>(path);Assert.NotNull(imported,path);
            Assert.AreSame(imported,sound.InfectedClip(cue,take));
            Assert.AreEqual(1,imported.channels);Assert.Greater(imported.samples,1000);
            var samples=new float[imported.samples];Assert.True(imported.GetData(samples,0),path);
            float peak=0;double sum=0;foreach(float sample in samples){peak=Mathf.Max(peak,Mathf.Abs(sample));sum+=sample*sample;}
            Assert.Greater(peak,.02f,path);Assert.LessOrEqual(peak,1,path);Assert.Greater(sum,.1,path);
        }
        foreach(FootGround ground in Enum.GetValues(typeof(FootGround)))
        {
            var request=new InfectedVoice(1,InfectedVocal.Shamble,1,3,0,0,1,1,.3f,ground);
            var contact=sound.InfectedClip(request);Assert.NotNull(contact);Assert.Greater(contact.samples,1000);
            if(ground!=FootGround.Pavement)
            {
                Assert.AreNotSame(sound.InfectedClip(InfectedVocal.Shamble,1),contact);
                Assert.True(contact.name.Contains(ground.ToString().ToLowerInvariant()));
                float[] samples=new float[contact.samples];Assert.True(contact.GetData(samples,0));double sum=0;foreach(float s in samples)sum+=s*s;Assert.Greater(sum,.1);
            }
        }
        var g=InfectedVoiceChecks.Road(out var e);
        float oldVolume=sound.Volume,oldEffects=sound.Effects;bool oldSpatial=sound.Spatial;
        sound.Attach(g);sound.Volume=sound.Effects=1;sound.Spatial=true;
        g.Think(.05f,false);sound.TickInfected(.05f,true);
        Assert.AreEqual(1,sound.LastInfectedStarts.Count);
        var cueStart=sound.LastInfectedStarts[0];
        Assert.AreEqual(e.id,cueStart.Id);Assert.AreEqual(InfectedVocal.Noticed,cueStart.Cue);
        var source=GameObject.Find("Infected individual voice 0").GetComponent<AudioSource>();
        Assert.AreSame(sound.InfectedClip(cueStart.Cue,cueStart.Take),source.clip);
        Assert.AreEqual(new Vector3(e.x,cueStart.Y,e.z),source.transform.position);
        Assert.AreEqual(cueStart.Pitch,source.pitch,.001f);Assert.Greater(source.volume,0);
        Assert.Greater(source.spatialBlend,.9f);
        sound.TickInfected(.05f,false);Assert.AreEqual(0,sound.LastInfectedStarts.Count);
        for(int i=0;i<InfectedVocalDirector.MaxLiveVoices;i++)
            Assert.IsNull(GameObject.Find("Infected individual voice "+i).GetComponent<AudioSource>().clip);
        sound.Effects=0;sound.TickInfected(.05f,true);Assert.AreEqual(0,sound.LastInfectedStarts.Count);
        // With captions enabled, the same actually accepted sources are
        // simulated at zero audible volume; no new hidden enemy information.
        sound.InfectedCaptions=true;sound.Attach(g);sound.Effects=0;g.Think(.05f,false);sound.TickInfected(.05f,true);
        Assert.AreEqual("Agitated rasp",sound.InfectedCaption);Assert.AreEqual(1,sound.LastInfectedStarts.Count);
        Assert.AreEqual(0,GameObject.Find("Infected individual voice 0").GetComponent<AudioSource>().volume);
        sound.TickInfected(.05f,false);Assert.AreEqual("",sound.InfectedCaption);
        sound.InfectedCaptions=false;sound.Volume=oldVolume;sound.Effects=oldEffects;sound.Spatial=oldSpatial;sound.Attach(original);
        LogAssert.NoUnexpectedReceived();
    }
}
