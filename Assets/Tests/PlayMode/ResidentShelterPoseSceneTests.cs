using System;
using System.Collections;
using System.Reflection;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;
public sealed class ResidentShelterPoseSceneTests
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [UnityTest] public IEnumerator ActualSettledResidentHuddlesWithoutMovingEitherFootOrReplacingRig()
    {
        yield return SceneManager.LoadSceneAsync("Greywood");yield return null;
        var c=Object.FindFirstObjectByType<GameBootstrapper>();Assert.NotNull(c);
        var t=typeof(GameBootstrapper);var art=t.GetField("art",Private).GetValue(c);
        var type=t.GetField("survivor",Private).GetValue(c).GetType();
        var world=ResidentRainRestChecks.ExposedColdBunk();var p=world.camp.people[0];p.armed=false;
        for(int i=0;i<460;i++)world.Step(0,0,false,false,false,.05f);
        Assert.AreEqual(ResidentShelterPose.ColdHuddle,ResidentShelterPoseAppearance.Look(world,p,false));
        var actor=Activator.CreateInstance(type,new object[]{art,0,1,false,false,InfectedVariant.Classic});
        var control=Activator.CreateInstance(type,new object[]{art,0,1,false,false,InfectedVariant.Classic});
        var tick=type.GetMethod("Tick");var loc=new Vector3(p.x,.054f,p.z);
        // Same actual clip time, foot anchor and world context. Only absence
        // of the pose's existing activity distinguishes the control.
        var activity=p.activity;var look=Vector3.forward;
        if(!world.Clear(p.x,p.z,p.x,p.z+.36f))look=Vector3.back;
        void Sample(object target,float swing=0)=>tick.Invoke(target,new object[]{loc,.05f,false,false,0f,swing,false,false,look,0f,world,0f,ZoneHit.Torso,p,null,false});
        for(int i=0;i<16;i++){p.activity=activity;Sample(actor);p.activity="Resting";Sample(control);}
        p.activity=activity;
        Assert.AreEqual(ResidentShelterPose.ColdHuddle,type.GetProperty("AppliedShelterPose").GetValue(actor));
        Assert.Greater((float)type.GetProperty("ShelterPoseWeight").GetValue(actor),.8f);
        var feet=(Transform[])type.GetField("feet",Private).GetValue(actor);var controlFeet=(Transform[])type.GetField("feet",Private).GetValue(control);
        var hands=(Transform[])type.GetField("hands",Private).GetValue(actor);var controlHands=(Transform[])type.GetField("hands",Private).GetValue(control);
        for(int i=0;i<2;i++)Assert.Less(Vector3.Distance(feet[i].position,controlFeet[i].position),.002f);
        Assert.Greater(hands.Select((h,i)=>Vector3.Distance(h.position,controlHands[i].position)).Max(),.06f);
        Sample(actor,.7f);Assert.AreEqual(ResidentShelterPose.Standing,type.GetProperty("AppliedShelterPose").GetValue(actor));
        Assert.AreEqual(0f,type.GetProperty("ShelterPoseWeight").GetValue(actor));
        type.GetMethod("Release").Invoke(actor,null);type.GetMethod("Release").Invoke(control,null);
        yield return SceneManager.LoadSceneAsync("Greywood");LogAssert.NoUnexpectedReceived();
    }
}
