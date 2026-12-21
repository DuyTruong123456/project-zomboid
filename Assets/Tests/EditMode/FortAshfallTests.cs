using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class FortAshfallTests
{
    static Expedition Fresh(bool scares=false)
    {
        var g=new Expedition{scares=scares,silence=999,minutes=740};g.enemies.Clear();g.camp.nextRaid=99;
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);return g;
    }
    static void At(Expedition g,float x,float z)
    {g.level=0;g.climb=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Plant();g.Refresh(true);g.Travel(0);g.Progress();}
    static void Use(Expedition g,Fitting o,string action)
    {At(g,o.X,o.Z-.75f);g.Act(o,action);g.Progress();}
    static Expedition RoundTrip(Expedition g,string path)
    {Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);return copy;}
    [Test] public void FortGeometryAndFinitePopulationPersist()
    {
        var g=Fresh(true);At(g,-180,-120);string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.AreEqual(3,g.parcels.Count(h=>h.MilitarySite));
            foreach(var h in g.parcels.Where(h=>!h.MilitarySite))
                Assert.True(h.x+h.w<FortAshfall.Left||h.x-h.w>FortAshfall.Right||h.z+h.d<FortAshfall.South||h.z-h.d>FortAshfall.North);
            Assert.AreEqual(6,g.enemies.Count(e=>e.id>=16550&&e.id<=16555));g=RoundTrip(g,path);
            g.Travel(0);Assert.AreEqual(6,g.enemies.Count(e=>e.id>=16550&&e.id<=16555));
            Assert.True(g.surveyed.Contains(FortAshfall.Encounter));
        }
        finally{File.Delete(path);}
    }
    [TestCase(true)]
    [TestCase(false)]
    public void ActualRecordsFiniteAidAndHistoricalSafetyPersist(bool cleared)
    {
        var g=Fresh();string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            var gate=g.ByKey(Parcel.MilitaryCheckpoint);var barracks=g.ByKey(Parcel.MilitaryBarracks);var aid=g.ByKey(Parcel.MilitaryAidStore);
            Use(g,gate.items.Find(o=>o.label==Parcel.MilitaryLedger),"Inspect");Assert.True(g.FortMissionActive);
            Assert.True(g.TrackFortMission());Assert.AreEqual(1,g.fortMissionEvidence);g=RoundTrip(g,path);
            Assert.AreEqual(1,g.fortMissionEvidence);Assert.AreEqual(Expedition.FortMissionTracking,g.tracking);
            gate=g.ByKey(Parcel.MilitaryCheckpoint);barracks=g.ByKey(Parcel.MilitaryBarracks);aid=g.ByKey(Parcel.MilitaryAidStore);
            Use(g,barracks.items.Find(o=>o.label==Parcel.MilitaryRollCall),"Inspect");
            Use(g,aid.items.Find(o=>o.label==Parcel.MilitaryAidLog),"Inspect");Assert.AreEqual(7,g.fortMissionEvidence);
            var supply=aid.items.Find(o=>o.label=="Aid reserve");int bandages=g.bag.Count(Item.Bandage);
            Use(g,supply,"Open");Use(g,supply,"Search");g.Travel(4);
            Use(g,supply,"Take");Assert.AreEqual(3,supply.state.stock);Assert.AreEqual(bandages+1,g.bag.Count(Item.Bandage));
            var terminal=gate.items.Find(o=>o.label==Parcel.MilitaryTerminal);Use(g,terminal,"Inspect");Assert.False(g.FortMissionReady);
            Use(g,gate.Find(Fixture.Panel),"Switch on");Use(g,terminal,"Inspect");
            if(!cleared){var spot=FortAshfall.Occupants[4];g.enemies.Add(Infected.Wild(16554,spot.x,spot.z,spot.kind));}
            Assert.True(g.FortCanFile(cleared));Assert.False(g.FortCanFile(!cleared));
            Assert.AreEqual("Compound report filed",g.FileFortMission(cleared));g=RoundTrip(g,path);
            Assert.AreEqual(cleared?Expedition.FortMissionCleared:Expedition.FortMissionCaution,g.fortMissionStatus);
            Assert.AreEqual(cleared?0:1,g.fortMissionThreats);Assert.AreEqual(3,g.ByKey(Parcel.MilitaryAidStore).items.Find(o=>o.label=="Aid reserve").state.stock);
            Assert.AreEqual("Compound report already filed",g.FileFortMission(!cleared));
        }
        finally{File.Delete(path);}
    }
    [Test] public void OldPositionOnNewFenceAndBilingualLabels()
    {
        var g=Fresh();At(g,-192,-90);Assert.True(g.RestoreCounty());Assert.False(g.obstacles.Exists(b=>b.Overlaps(g.X,g.Z)));
        foreach(string label in new[]{"Fort Ashfall • Evacuation checkpoint","Fort Ashfall • Barracks","Fort Ashfall • Aid and stores","Fort Ashfall evacuation records","Read the barracks roll call","Compound report filed"})
        {Assert.AreEqual(label,FieldLocalization.Translate(label,false));Assert.AreNotEqual(label,FieldLocalization.Translate(label,true));}
    }
}
