using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class BathWaterTests
{
    [Test] public void DynamicVietnameseReceiptDoesNotUseGenericRecoveredPrefix()
    {
        Assert.AreEqual("Đã lấy 2 L nước bồn tắm • chưa xử lý",FieldLocalization.Translate("Recovered raw bathwater • 2 L • untreated",true));
        Assert.AreEqual("Đã lấy 1 L nước bồn tắm • chưa xử lý",FieldLocalization.Translate("Recovered raw bathwater • 1 L • untreated",true));
    }
    [Test] public void FiniteRawWaterAndTreatment()=>BathWaterChecks.Run();
    [Test] public void OptionalFiniteHomeTapPolicyAndDepletionPersist()
    {
        var g=new Expedition{finiteResidentialTaps=true,pump=true,scares=false};
        var tap=g.ByKey(21).Find(Fixture.Sink);Assert.NotNull(tap);
        BathWaterChecks.Stand(g,tap);g.enemies.Clear();tap.state.on=true;int stored=tap.state.stock;
        for(int i=0;i<stored;i++)g.Act(tap,"Fill");
        Assert.AreEqual(0,tap.state.stock);Assert.False(g.WaterTapCanFill(tap));
        string path=System.IO.Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);Assert.True(copy.finiteResidentialTaps);
            Assert.False(copy.WaterTapCanFill(copy.ByKey(21).Find(Fixture.Sink)));
            Assert.True(copy.WaterTapCanFill(copy.shelter.Find(Fixture.Sink)));
            var legacy=new Expedition{pump=true};JsonUtility.FromJsonOverwrite("{}",legacy);
            Assert.False(legacy.finiteResidentialTaps);Assert.True(legacy.WaterTapCanFill(legacy.ByKey(21).Find(Fixture.Sink)));
            Assert.AreEqual("Vòi nhà: hữu hạn",FieldLocalization.Translate(Expedition.TapsFinite,true));
        }
        finally{if(System.IO.File.Exists(path))System.IO.File.Delete(path);}
    }
    [Test] public void FixtureDepletionSurvivesExistingSave()
    {
        var g=BathWaterChecks.OakBath(out var bath);g.Act(bath,"Recover bathwater");
        var r=JsonUtility.FromJson<Expedition>(JsonUtility.ToJson(g));
        Assert.True(r.RestoreCounty());
        var b=r.ByKey(21).Find(Fixture.Bath);
        Assert.AreEqual(1,BathWater.Remaining(b));Assert.AreEqual(2,r.camp.jug);
        r.Act(b,"Recover bathwater");Assert.AreEqual(0,BathWater.Remaining(b));
        Assert.AreEqual(0,JsonUtility.FromJson<Change>("{\"id\":2127}").rawWaterRecovered);
    }
}
