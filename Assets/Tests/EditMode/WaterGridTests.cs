using System.IO;
using Greywood;
using NUnit.Framework;
public class WaterGridTests
{
    static Expedition Setup(out Settlement source,out Resident worker)
    {
        var g=new Expedition{scares=true,silence=999,minutes=740,transmitted=true,pump=true};
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        g.enemies.Clear();g.camp.claimed=true;
        var lot=g.ByKey(Expedition.PumpGridSource);
        g.X=lot.x;g.Z=lot.z;g.Refresh(true);g.Travel(0);g.Establish();
        source=g.Current;Assert.AreEqual(Expedition.PumpGridSource,source.id);
        source.sites.Add(new Installation{kind=Facility.Generator,bay=0,placed=true,worldX=source.X+5,worldZ=source.Z+4});source.diesel=180;
        worker=g.camp.people[3];worker.joined=true;worker.homeId=source.id;worker.level=0;
        var sink=lot.Find(Fixture.Sink);worker.x=sink.X+1.25f;worker.z=sink.Z;
        g.Assign(worker,Duty.Water);
        g.selectedCamp=0;g.X=g.Z=0;g.Refresh(true);g.Travel(0);
        g.camp.sites.Add(new Installation{kind=Facility.Collector,bay=0,placed=true,worldX=-6,worldZ=-7});
        g.bag.Add(Item.Parts,2);g.bag.Add(Item.Wood,1);
        return g;
    }
    [Test] public void FiniteSharedRawSupplyNeedsRealPowerAndWorker()
    {
        var g=Setup(out var source,out var worker);
        Assert.True(g.WaterGridReady,g.WaterGridBlocker);
        int parts=g.Stock(Item.Parts),wood=g.Stock(Item.Wood);
        Assert.True(g.WaterGridConnect().StartsWith("Pipe installed"));
        Assert.AreEqual(parts-2,g.Stock(Item.Parts));Assert.AreEqual(wood-1,g.Stock(Item.Wood));
        Assert.AreEqual("Already connected",g.WaterGridConnect());
        Assert.AreEqual(1,g.waterGridLinks.Count);
        Assert.Zero(source.raw+g.camp.raw);int rated=g.WaterGridRate;
        g.Advance(60);
        Assert.AreEqual(rated,source.raw+g.camp.raw);Assert.AreEqual(rated,g.waterGridDelivered);
        Assert.Greater(source.raw,0);Assert.Greater(g.camp.raw,0);
        Assert.Zero(source.water+g.camp.water,"raw municipal water still needs filtering");
        Assert.AreEqual(120,source.diesel,.01f,"existing generator consumes 60 minutes of fuel");
        Assert.Greater(g.districtNoise[4],0,"running infrastructure emits regional noise");
        worker.job=Duty.Rest;
        Assert.False(g.WaterGridReady);int delivered=g.waterGridDelivered;g.Advance(60);Assert.AreEqual(delivered,g.waterGridDelivered);
    }
    [Test] public void LinksAndPartialProductionPersistButBrokenTankAndOpenDoorStopDelivery()
    {
        var g=Setup(out var source,out _);g.WaterGridConnect();g.Advance(30);
        Assert.AreEqual(30,g.waterGridWork,.01f);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));var copy=SaveSlots.Read(f);Assert.NotNull(copy);
            Assert.AreEqual(30,copy.waterGridWork,.01f);Assert.True(copy.WaterGridConnected(copy.camp));Assert.True(copy.WaterGridReady,copy.WaterGridBlocker);
            copy.camp.sites.Find(s=>s.kind==Facility.Collector).hp=0;
            copy.Advance(30);Assert.Zero(copy.camp.raw);Assert.AreEqual(copy.WaterGridRate,copy.WaterGridSource.raw);
            var door=copy.ByKey(Expedition.PumpGridSource).Find(Fixture.Door);door.state.open=true;
            Assert.False(copy.WaterGridReady);
            int before=copy.waterGridDelivered;copy.Advance(60);Assert.AreEqual(before,copy.waterGridDelivered);
        }
        finally{File.Delete(f);}
    }
    [Test] public void FullTanksCannotDuplicateWaterAndRemoteWorkerMustReachControls()
    {
        var g=Setup(out var source,out var worker);g.WaterGridConnect();
        worker.x=source.GateX;worker.z=source.GateZ;
        Assert.False(g.WaterGridReady);Assert.True(g.WaterGridBlocker.Contains("inside"));
        var sink=g.ByKey(Expedition.PumpGridSource).Find(Fixture.Sink);
        worker.x=sink.X+1.25f;worker.z=sink.Z;
        g.camp.raw=g.camp.Tank;source.raw=source.Tank;
        // Prevent a rain collector or resident from consuming/modifying the tank.
        g.minutes=740;g.Advance(60);
        Assert.AreEqual(source.Tank,source.raw);Assert.AreEqual(g.camp.Tank,g.camp.raw);Assert.Zero(g.waterGridDelivered);
        source.diesel=0;Assert.False(g.WaterGridReady);
    }
}
