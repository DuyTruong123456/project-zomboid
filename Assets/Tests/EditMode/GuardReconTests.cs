using System.IO;
using Greywood;
using NUnit.Framework;
public class GuardReconTests
{
    static Expedition Setup(out Resident guard)
    {
        var g=new Expedition{scares=false,silence=999,minutes=750,X=5.2f,Z=-1};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        guard=g.camp.people[1];guard.joined=guard.seen=true;guard.job=Duty.Guard;guard.x=5.5f;guard.z=-1;guard.hunger=guard.thirst=5;
        g.Refresh(true);return g;
    }
    [Test] public void ActualGuardSightingsGiveDirectionAndDoNotCreateInfected()
    {
        var g=Setup(out var guard);g.enemies.Add(new Infected(9910,11,-1));g.enemies.Add(new Infected(9911,12,1));
        g.enemies.Add(new Infected(9912,60,60));
        g.Advance(5);Assert.AreEqual(2,g.camp.watchCount);Assert.True(g.WatchRecent(g.camp));
        Assert.True(g.GuardWatchLabel(g.camp).Contains("infected E"));Assert.AreEqual(3,g.enemies.Count);
        float alert=g.camp.watchAlertAt;Assert.Greater(alert,0);
        g.Advance(5);Assert.AreEqual(alert,g.camp.watchAlertAt);
        g.enemies.Clear();g.Advance(5);Assert.AreEqual(0,g.camp.watchCount);Assert.True(g.GuardWatchLabel(g.camp).StartsWith("Watch clear"));
    }
    [Test] public void RemoteRadioRequiresActualBeaconAndGuardReportPersists()
    {
        var g=Setup(out var guard);g.X=80;g.Z=80;g.Refresh(true);
        g.enemies.Add(new Infected(9910,11,-1));g.enemies.Add(new Infected(9911,12,1));
        g.Advance(5);Assert.False(g.WatchAccessible(g.camp));Assert.AreEqual("No radio watch report",g.GuardWatchLabel(g.camp));
        g.transmitted=true;g.camp.sites.Add(new Installation{kind=Facility.Beacon,bay=0});
        g.Advance(5);Assert.True(g.WatchAccessible(g.camp));Assert.AreEqual(2,g.camp.watchCount);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);Assert.True(g.WatchRecent(g.camp));
            Assert.AreEqual(2,g.camp.watchCount);Assert.True(g.GuardWatchLabel(g.camp).Contains("infected E"));
        }finally{File.Delete(f);}
    }
    [Test] public void NightAndRainLimitActualWatchRangeAndAbsentGuardMakesReportStale()
    {
        var g=Setup(out var guard);guard.x=5.5f;guard.z=-3;g.enemies.Add(new Infected(9910,5.5f,-13));
        g.Advance(5);Assert.AreEqual(1,g.camp.watchCount);
        g.minutes=1150;g.Advance(5);Assert.AreEqual(0,g.camp.watchCount);
        guard.job=Duty.Rest;float last=g.camp.watchAt;g.Advance(100);
        Assert.AreEqual(last,g.camp.watchAt);Assert.False(g.WatchRecent(g.camp));Assert.AreEqual("No recent guard report",g.GuardWatchLabel(g.camp));
    }
}
