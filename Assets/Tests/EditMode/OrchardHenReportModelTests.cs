using System.Linq;
using Greywood;
using NUnit.Framework;
public sealed class OrchardHenReportModelTests
{
    static void Stand(Expedition g,float x,float z)
    {g.level=0;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.Plant();}
    static void Station(Expedition g,int task){var p=OrchardHen.Station(task);Stand(g,p.x,p.z);}
    static void Use(Expedition g)
    {
        g.Step(0,0,false,false,true,.05f);Assert.True(g.ForestBusy,g.notice);
        for(int i=0;i<150&&g.ForestBusy;i++)g.Step(0,0,false,false,false,.05f);
        Assert.False(g.ForestBusy);
    }
    public static Expedition Care(bool oldNest=false)
    {
        var g=OrchardHenChecks.At();g.bag.Add(Item.Wood,3);g.bag.Add(Item.Water,2);
        Assert.False(g.HenReportActive);Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.HenReport));
        Stand(g,OrchardFruit.TreeX+.89f,OrchardFruit.TreeZ(0));Use(g);Assert.AreEqual(2,g.bag.Count(Item.Apple));
        if(oldNest)g.henEggs=2;
        Station(g,OrchardHen.FeedTask);Use(g);
        Assert.AreEqual(1,g.bag.Count(Item.Apple));Assert.AreEqual(0,g.henReportStatus);
        int water=g.bag.Count(Item.Water);Station(g,OrchardHen.WaterTask);Use(g);
        Assert.AreEqual(water-1,g.bag.Count(Item.Water));Assert.AreEqual(Expedition.HenReportCaring,g.henReportStatus);
        Assert.True(g.HenReportActive);Assert.AreEqual(0,g.tracking);
        Assert.True(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.HenReport));
        return g;
    }
    public static void CookNew(Expedition g)
    {
        g.Advance(OrchardHen.LayMinutes+15);Assert.AreEqual(Expedition.HenReportEgg,g.henReportStatus);Assert.Greater(g.henEggs,0);
        Station(g,OrchardHen.CookTask);int wood=g.bag.Count(Item.Wood),eggs=g.henEggs,meals=g.bag.Count(Item.Ration);
        Use(g);Assert.AreEqual(wood-1,g.bag.Count(Item.Wood));Assert.AreEqual(eggs-1,g.henEggs);Assert.AreEqual(meals+1,g.bag.Count(Item.Ration));
        Assert.AreEqual(Expedition.HenReportCooked,g.henReportStatus);Assert.GreaterOrEqual(g.henReportMealAt,g.henReportEggAt);
    }
    public static void MeetRowan(Expedition g)
    {
        for(int i=0;i<40&&!g.TradeHours;i++)g.Advance(25);
        Assert.True(g.TradeHours);
        Stand(g,OrchardTrade.X-1.65f,OrchardTrade.Z);
        for(int i=0;i<400&&!g.CanTrade;i++)g.Step(0,0,false,false,false,.05f);
        Assert.True(g.CanTrade,g.TradePrompt);Assert.True(g.HenReportReady);
    }
    [Test] public void ActualPaidCareNewEggCookingAndLocalHistoricalReport()
    {
        var g=Care();int origin=g.origin,stage=g.Stage;
        Assert.False(g.HenReportReady);Assert.True(g.TrackHenReport());
        Assert.AreEqual(Expedition.HenReportTracking,g.tracking);Assert.True(g.Destination(out float x,out float z));
        var station=OrchardHen.Station(OrchardHen.CookTask);Assert.AreEqual(station.x,x);Assert.AreEqual(station.z,z);
        CookNew(g);Assert.True(g.Destination(out x,out z));Assert.AreEqual(OrchardTrade.X,x);Assert.AreEqual(OrchardTrade.Z,z);
        Assert.AreEqual("Meet Rowan safely at his open stall after cooking",g.FileHenReport());
        MeetRowan(g);int trust=g.traderTrust,points=g.SkillPointsEarned,meals=g.bag.Count(Item.Ration),water=g.bag.Count(Item.Water);
        Assert.AreEqual("Orchard meal report filed",g.FileHenReport());Assert.AreEqual(Expedition.HenReportFiled,g.henReportStatus);
        Assert.AreEqual(0,g.tracking);Assert.AreEqual(0,g.henEggs);Assert.AreEqual(meals,g.bag.Count(Item.Ration));
        Assert.AreEqual(water,g.bag.Count(Item.Water));Assert.AreEqual(trust,g.traderTrust);Assert.AreEqual(points,g.SkillPointsEarned);
        Assert.AreEqual(origin,g.origin);Assert.AreEqual(stage,g.Stage);Assert.False(ObjectiveInbox.Build(g).Any(r=>r.Kind==ObjectiveInboxKind.HenReport));
        Assert.AreEqual("Orchard meal report already filed",g.FileHenReport());Assert.AreEqual(meals,g.bag.Count(Item.Ration));
    }
    [Test] public void OldNestCannotFakeNewProductionAndLostReportNeverReopens()
    {
        var g=Care(true);Station(g,OrchardHen.CookTask);Use(g); // consumes a preexisting egg
        Assert.AreEqual(Expedition.HenReportCaring,g.henReportStatus);Assert.Zero(g.henReportEggAt);Assert.Zero(g.henReportMealAt);
        Assert.AreEqual(1,g.henEggs);CookNew(g);
        Assert.True(g.TrackHenReport());g.traderDead=true;g.Progress();
        Assert.AreEqual(Expedition.HenReportLost,g.henReportStatus);Assert.AreEqual(0,g.tracking);Assert.False(g.HenReportActive);
        Assert.False(g.TrackHenReport());Assert.AreEqual("Orchard meal report lost",g.FileHenReport());
        int meal=g.bag.Count(Item.Ration);g.RestoreHenReport();Assert.AreEqual(Expedition.HenReportLost,g.henReportStatus);Assert.AreEqual(meal,g.bag.Count(Item.Ration));
    }
}
