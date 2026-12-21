using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentialMainsTests
{
    static Expedition Fresh(int day,float time)
    {
        var g=new Expedition{day=day,minutes=time,scares=false,silence=999};
        g.enemies.Clear();g.camp.nextRaid=999;
        return g;
    }
    [Test] public void ActualMainsScheduleLeavesOtherParcelsAndManualSwitchUntouched()
    {
        var g=Fresh(14,1300);Assert.True(g.shelter.Power);
        Assert.AreEqual(15,g.ShelterNextMainsDay);Assert.AreEqual("18:00",g.ShelterNextMainsTime);
        g.day=15;g.minutes=1080;Assert.False(g.shelter.Power);Assert.True(g.shelter.Find(Fixture.Panel).state.on);
        Assert.True(g.parcels.TrueForAll(p=>p.MainsAvailable));
        g.day=29;g.minutes=1439;Assert.False(g.ColdStorageCooling);Assert.AreEqual("00:00",g.ShelterNextMainsTime);
        Assert.AreEqual(30,g.ShelterNextMainsDay);g.Advance(1);Assert.True(g.shelter.Power);
    }
    [Test] public void PoweredFridgeCrossesExactBoundariesWithoutRevivingSpoiledFish()
    {
        var one=Fresh(15,1070);var many=Fresh(15,1070);
        foreach(var g in new[]{one,many}){g.coldStorage.AddFish(g.MealNow+15);g.coldStorage.AddMeal(g.MealNow+200);}
        float time=one.MealNow;one.Advance(140);for(int i=0;i<140;i++)many.Advance(1);
        Assert.AreEqual(time+20,one.coldStorage.FishDeadline(0),.01f);Assert.AreEqual(time+210,one.coldStorage.MealDeadline(1),.01f);
        Assert.AreEqual(one.coldStorage.FishDeadline(0),many.coldStorage.FishDeadline(0),.01f);
        Assert.AreEqual(one.coldStorage.MealDeadline(1),many.coldStorage.MealDeadline(1),.01f);
    }
    [Test] public void RealSaveRebindsFeederAndPreservesIndependentBreakerAndFood()
    {
        var g=Fresh(22,1200);var panel=g.shelter.Find(Fixture.Panel);
        g.X=g.CameraX=panel.X+.55f;g.Z=g.CameraZ=panel.Z;g.Refresh(true);g.Act(panel,"Switch off");
        Assert.False(panel.state.on);g.coldStorage.AddFish(g.MealNow+200);
        float deadline=g.coldStorage.FishDeadline(0);string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.False(g.ShelterMainsAvailable);Assert.False(g.shelter.Power);Assert.False(g.shelter.Find(Fixture.Panel).state.on);
            Assert.AreEqual(deadline,g.coldStorage.FishDeadline(0),.01f);g.Advance(120);
            Assert.True(g.ShelterMainsAvailable);Assert.False(g.shelter.Power);Assert.False(g.ColdStorageCooling);
            Assert.AreEqual(deadline,g.coldStorage.FishDeadline(0),.01f);
            panel=g.shelter.Find(Fixture.Panel);g.Act(panel,"Switch on");Assert.True(g.shelter.Power);Assert.True(g.ColdStorageCooling);
        } finally {File.Delete(path);}
    }
    [Test] public void NewMainsLabelsAreBilingual()
    {
        foreach(string key in new[]{"Mains available • next outage","Rolling outage • power returns","Rolling mains outage","Power will fail before cooking finishes"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
    }
}
