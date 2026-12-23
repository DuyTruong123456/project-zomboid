using System;
using System.IO;
using NUnit.Framework;
namespace Greywood.Tests
{
    public sealed class RidgeWaterServiceTests
    {
        [Test] public void RealPumpAndTowerConserveRawWater()=>RidgeWaterServiceChecks.Run();
        [Test] public void ActualSaveReloadPreservesReserveAndCarrier()
        {
            var g=RidgeWaterServiceChecks.ActualSupply(out var from,out var to);
            g.Act(from,RidgeWaterService.PumpDraw);int loaded=g.camp.jug;Assert.Greater(loaded,0);
            BathWaterChecks.Stand(g,to);g.Act(to,RidgeWaterService.Store);
            var file=Path.Combine(Path.GetTempPath(),"greywood-ridge-"+Guid.NewGuid()+".json");
            try
            {
                Assert.IsTrue(SaveSlots.Write(file,g));var copy=SaveSlots.Read(file);
                Assert.NotNull(copy);Assert.AreEqual(loaded,copy.ridgeRawReserve);Assert.AreEqual(0,copy.camp.jug);
                var tap=copy.ByKey(RidgeWaterService.TowerId).Find(Fixture.Sink);
                BathWaterChecks.Stand(copy,tap);copy.enemies.Clear();copy.Act(tap,RidgeWaterService.Draw);
                Assert.AreEqual(loaded,copy.camp.jug);Assert.AreEqual(0,copy.ridgeRawReserve);
            }
            finally{if(File.Exists(file))File.Delete(file);}
        }
        [TestCase("Inspect raw reserve","Kiểm tra bể nước thô")]
        [TestCase("Draw municipal raw water","Lấy nước thô trạm bơm")]
        [TestCase("Store raw water at tower","Trữ nước thô tại tháp")]
        [TestCase("Draw tower raw water","Lấy nước thô từ tháp")]
        [TestCase("Ridge raw reserve • 5 / 12 L • untreated","Bể nước thô Ridge • 5 / 12 L • chưa xử lý")]
        [TestCase("Drew raw supply • 3 L • untreated","Đã lấy nước thô • 3 L • chưa xử lý")]
        public void ExactVietnameseAndEnglish(string english,string vietnamese)
        {
            Assert.AreEqual(english,FieldLocalization.Translate(english,false));
            Assert.AreEqual(vietnamese,FieldLocalization.Translate(english,true));
        }
    }
}
