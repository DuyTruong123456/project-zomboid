using System;
using System.IO;
using System.Text.RegularExpressions;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class RecoveryEpilogueTests
{
    static void Services(Expedition g,Settlement b,int guardId,int medicId)
    {
        b.nextRaid=99;b.water=2;b.diesel=180;
        var store=b==g.camp?g.locker:b.stores;store.Add(Item.Food,2);store.Add(Item.Bandage,2);
        int bay=0;
        foreach(var kind in new[]{Facility.Hearth,Facility.Garden,Facility.Generator,Facility.Infirmary,Facility.Beacon})
        {
            var s=new Installation{kind=kind,bay=bay,placed=true,worldX=b.X+6+bay%2*2,worldZ=b.Z+6+bay/2*2};
            if(kind==Facility.Garden){s.crop=0;s.wet=60;}b.sites.Add(s);bay++;
        }
        var guard=g.camp.people[guardId];guard.joined=guard.seen=true;guard.level=0;guard.hp=100;guard.homeId=b.id;
        guard.job=Duty.Guard;guard.x=b.GateX;guard.z=b.GateZ;guard.hunger=guard.thirst=5;
        var medic=g.camp.people[medicId];medic.joined=medic.seen=true;medic.level=0;medic.hp=100;medic.homeId=b.id;
        medic.job=Duty.Medic;medic.x=b.X;medic.z=b.Z;medic.hunger=medic.thirst=5;
    }
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);}
    static Expedition GenuineGoal(bool chosen=true)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        if(chosen)Assert.True(g.ChooseOrigin(SurvivorOrigin.RailTechnician));
        g.camp.claimed=true;g.boards=2;g.Open=false;g.Kit=g.Done=g.rested=g.transmitted=g.pump=true;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        Services(g,g.camp,0,1);
        var h=g.ByKey(Parcel.Mercy);At(g,h.x,h.z);g.Establish();Assert.AreEqual(Parcel.Mercy,g.Current.id);Services(g,g.Current,2,3);
        h=g.ByKey(Parcel.Police);At(g,h.x,h.z);g.Establish();Assert.AreEqual(Parcel.Police,g.Current.id);Services(g,g.Current,4,5);
        Assert.AreEqual(3,g.StabilizedDistricts);Assert.False(g.recoveryGoalAchieved);
        g.Advance(20);Assert.True(g.recoveryGoalAchieved);return g;
    }
    static Expedition RoundTrip(string path,Expedition g)
    {Assert.True(SaveSlots.Write(path,g));var loaded=SaveSlots.Read(path);Assert.NotNull(loaded);return loaded;}
    [Test] public void GenuineRecoveryAndCharterSnapshotPersistWhileWorldChanges()
    {
        var g=GenuineGoal();Assert.True(g.TrackRecoveryEpilogue());
        var outpost=g.Base(Parcel.Mercy);outpost.autoRelief=true;outpost.communityTrust=2;
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            g=RoundTrip(path,g);Assert.True(g.RecoveryEpilogueActive);Assert.AreEqual(Expedition.RecoveryEpilogueTracking,g.tracking);
            Assert.True(g.Destination(out float x,out float z));Assert.AreEqual(0,x);Assert.AreEqual(0,z);
            Assert.AreEqual("Return to the safe home radio",g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter));
            At(g,0,0);g.selectedCamp=0;g.Open=false;outpost=g.Base(Parcel.Mercy);
            var before=g.RecoveryEpilogueLive();int points=g.MissionSkillPoints,food=g.locker.Count(Item.Food);
            Assert.AreEqual("Recovery charter recorded",g.FileRecoveryEpilogue(Expedition.RecoveryCountyCharter));
            Assert.AreEqual(3,before.stable);Assert.AreEqual(1,before.trusted);
            g=RoundTrip(path,g);Assert.True(g.RecoveryEpilogueFiled);Assert.AreEqual(Expedition.RecoveryCountyCharter,g.recoveryEpilogueChoice);
            Assert.AreEqual(before.services,g.RecoveryEpilogueRecorded.services);Assert.AreEqual(before.residents,g.RecoveryEpilogueRecorded.residents);
            Assert.AreEqual(3,g.RecoveryEpilogueRecorded.stable);Assert.AreEqual(1,g.RecoveryEpilogueRecorded.trusted);
            Assert.AreEqual(points,g.MissionSkillPoints);Assert.AreEqual(food,g.locker.Count(Item.Food));
            outpost=g.Base(Parcel.Mercy);Assert.True(outpost.autoRelief);Assert.AreEqual(2,outpost.communityTrust);
            StringAssert.StartsWith("Eli",g.RecoveryEpilogueReflection);
            g.Open=true;Assert.AreEqual(2,g.RecoveryEpilogueLive().stable);Assert.AreEqual(3,g.RecoveryEpilogueRecorded.stable);
            Assert.AreEqual("Recovery charter already recorded",g.FileRecoveryEpilogue(Expedition.RecoveryRefugeCharter));
        }
        finally{File.Delete(path);}
    }
    [Serializable] sealed class LegacyRecord{public int version=1;public string data;public bool ended;}
    [Test] public void LegacyEarnedGoalNeedsNoReplayAndRecordsActualCurrentCondition()
    {
        var g=GenuineGoal(false);
        // The existing persistent milestone is earned even once a real gate later opens.
        var b=g.Base(Parcel.Police);var gate=b.house.Find(Fixture.Door);
        At(g,gate.X,gate.Z-.8f);if(gate.state.locked)g.Act(gate,"Unlock");g.Act(gate,"Open");
        Assert.AreEqual(2,g.StabilizedDistricts);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var record=new LegacyRecord{data=Regex.Replace(JsonUtility.ToJson(g),",?\\\"recoveryEpilogue(?:Choice|Day|Stable|Claims|Residents|Trusted|Services|Origin|PersonalKnown|PersonalComplete)\\\":(?:true|false|[0-9]+)","")};
            File.WriteAllText(path,JsonUtility.ToJson(record));g=SaveSlots.Read(path);Assert.NotNull(g);
            Assert.True(g.recoveryGoalAchieved);Assert.True(g.RecoveryEpilogueActive);
            At(g,0,0);g.selectedCamp=0;g.Open=false;
            Assert.AreEqual("Recovery charter recorded",g.FileRecoveryEpilogue(Expedition.RecoveryRefugeCharter));
            Assert.AreEqual(2,g.RecoveryEpilogueRecorded.stable);Assert.AreEqual("Personal history unrecorded",g.RecoveryEpiloguePersonalLabel);
            g=RoundTrip(path,g);Assert.AreEqual(Expedition.RecoveryRefugeCharter,g.recoveryEpilogueChoice);
            Assert.AreEqual(2,g.RecoveryEpilogueRecorded.stable);StringAssert.Contains("Free play continues",g.RecoveryEpilogueInstruction);
        }
        finally{File.Delete(path);}
    }
    [Test] public void AllSixOriginReflectionsAndChoiceLabelsAreBilingual()
    {
        for(int i=0;i<SurvivorBackground.Count;i++)
        {
            var g=new Expedition();Assert.True(g.ChooseOrigin((SurvivorOrigin)i));
            Assert.AreNotEqual(g.RecoveryEpilogueReflection,FieldLocalization.Translate(g.RecoveryEpilogueReflection,true));
        }
        foreach(string label in new[]{"The county survives","Mutual-aid charter","Local refuge charter","Recovery charter recorded • Mutual-aid charter","Return home to record the recovery charter"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
