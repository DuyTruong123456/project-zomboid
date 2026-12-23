using System;
using System.Collections.Generic;
using Greywood;
using NUnit.Framework;

public sealed class StreetTraceTests
{
    [Test] public void RoadEdgeSelectionIsStableBoundedAndNeverBlocksTheRoad()
    {
        var county=County.Generate();var plan=new List<StreetTrace>();var repeat=new List<StreetTrace>();var economy=new List<StreetTrace>();
        int covered=0;var kinds=new HashSet<StreetTraceKind>();
        foreach(var position in new (float x,float z)[]{(-60,0),(-60,-20),(-96,5),(8,0),(60,0),(96,75),(-150,60),(210,-102),(0,95)})
        {
            StreetTracePlanner.Fill(plan,county,position.x,position.z,false);
            StreetTracePlanner.Fill(repeat,county,position.x,position.z,false);
            StreetTracePlanner.Fill(economy,county,position.x,position.z,true);
            if(plan.Count>0)covered++;
            Assert.LessOrEqual(plan.Count,StreetTracePlanner.FullCap);
            Assert.LessOrEqual(economy.Count,StreetTracePlanner.EconomyCap);
            Assert.AreEqual(plan.Count,repeat.Count);
            var keys=new HashSet<int>();
            for(int i=0;i<plan.Count;i++)
            {
                var p=plan[i];var q=repeat[i];kinds.Add(p.kind);
                Assert.True(keys.Add(p.id));Assert.AreEqual(p.id,q.id);
                Assert.AreEqual(p.x,q.x);Assert.AreEqual(p.z,q.z);Assert.AreEqual(p.kind,q.kind);
                Assert.True(StreetTracePlanner.Safe(p,county));
                float offset=County.StreetDistance(p.x,p.z);
                Assert.That(offset-StreetTracePlanner.Across,Is.GreaterThan(2.5f));
                Assert.That(offset+StreetTracePlanner.Across,Is.LessThan(3.91f));
                Assert.Less(Expedition.Distance(position.x,position.z,p.x,p.z),StreetTracePlanner.Range);
                Assert.False(Reedwater.InForest(p.x,p.z));
            }
            for(int i=0;i<economy.Count;i++)Assert.AreEqual(plan[i].id,economy[i].id);
        }
        Assert.GreaterOrEqual(covered,6);
        Assert.AreEqual(3,kinds.Count);
        Assert.AreEqual(16,StreetTracePlanner.Cap(false));Assert.AreEqual(8,StreetTracePlanner.Cap(true));
        // Dense north road sample actually exercises the economy truncation.
        StreetTracePlanner.Fill(plan,county,-100,218,false);
        StreetTracePlanner.Fill(economy,county,-100,218,true);
        Assert.Greater(plan.Count,StreetTracePlanner.EconomyCap);
        Assert.AreEqual(StreetTracePlanner.EconomyCap,economy.Count);
        for(int i=0;i<economy.Count;i++)Assert.AreEqual(plan[i].id,economy[i].id);
    }
    [Test] public void CountyFootprintsClearTheFullStreetAndOtherBuildings()
    {
        var county=County.Generate();
        Assert.AreEqual(221,county.Count);
        foreach(var h in county)
        {
            foreach(int x in County.RoadsX)
                Assert.GreaterOrEqual(Math.Abs(x-h.x)-h.w,County.StreetHalfWidth-.01f,$"Parcel {h.id} intersects vertical street {x}");
            foreach(int z in County.RoadsZ)
                Assert.GreaterOrEqual(Math.Abs(z-h.z)-h.d,County.StreetHalfWidth-.01f,$"Parcel {h.id} intersects horizontal street {z}");
            foreach(var other in county)
                if(other.id>h.id)
                    Assert.True(Math.Abs(h.x-other.x)>=h.w+other.w||Math.Abs(h.z-other.z)>=h.d+other.d,$"Parcels {h.id} and {other.id} overlap");
        }
    }
    [Test] public void CrossingBuildingAndPondExclusionsAndRevisitsAreDeterministic()
    {
        var county=County.Generate();
        int crossingLane=Array.IndexOf(County.RoadsX,-60);
        bool crossingRejected=false,buildingRejected=false,pondRejected=false;
        var empty=new List<Parcel>();
        var ids=new HashSet<int>();
        foreach(bool vertical in new[]{true,false})
        for(int lane=0;lane<(vertical?County.RoadsX:County.RoadsZ).Length;lane++)
        for(int tile=-27;tile<=27;tile++)
        for(int side=-1;side<=1;side+=2)
        {
            var p=StreetTracePlanner.At(vertical,lane,tile,side);Assert.True(ids.Add(p.id));
            // County roads end outside the level; check cross near the actual intersection.
            if(vertical && lane==crossingLane && Math.Abs(p.z-30)<3)
            {Assert.False(StreetTracePlanner.Safe(p,county));crossingRejected=true;}
            if(Reedwater.InForest(p.x,p.z)){Assert.False(StreetTracePlanner.Safe(p,county));pondRejected=true;}
            // Corrected setbacks mean no real building should occupy a road shoulder anymore.
            foreach(var h in county)Assert.False(h.Contains(p.x,p.z),$"Parcel {h.id} overlaps street trace {p.id}");
            // Exercise the production exclusion independently of the corrected layout:
            // introduce a synthetic footprint over a trace that is otherwise valid.
            if(!buildingRejected && StreetTracePlanner.Safe(p,empty))
            {
                var obstruction=new Parcel{id=9999,zone=1,plan=Plan.Cabin,x=p.x,z=p.z,w=2,d=2};
                Assert.False(StreetTracePlanner.Safe(p,new List<Parcel>{obstruction}));
                buildingRejected=true;
            }
        }
        // Crossings and forest remain real map fixtures; the synthetic footprint checks the building exclusion.
        Assert.True(crossingRejected);Assert.True(buildingRejected);Assert.True(pondRejected);
        var first=new List<StreetTrace>();var next=new List<StreetTrace>();
        StreetTracePlanner.Fill(first,county,-60,0,false);
        StreetTracePlanner.Fill(next,county,96,75,false);
        StreetTracePlanner.Fill(next,county,-60,0,false);
        Assert.AreEqual(first.Count,next.Count);
        for(int i=0;i<first.Count;i++)Assert.AreEqual(first[i].id,next[i].id);
    }
}
