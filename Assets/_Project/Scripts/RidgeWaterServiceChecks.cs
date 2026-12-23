using System;
using System.Linq;
namespace Greywood
{
    public static class RidgeWaterServiceChecks
    {
        static void Need(bool ok,string why){if(!ok)throw new Exception("Ridge water service: "+why);}
        public static Expedition ActualSupply(out Fitting pumpTap,out Fitting towerTap)
        {
            var g=PumpBlackoutChecks.Setup(out var source,out _,65);
            pumpTap=source.house.Find(Fixture.Sink);towerTap=g.ByKey(RidgeWaterService.TowerId).Find(Fixture.Sink);
            Need(Expedition.Distance(pumpTap.X,pumpTap.Z,towerTap.X,towerTap.Z)>34&&RidgeWaterService.PumpTap(pumpTap)&&RidgeWaterService.TowerTap(towerTap),"actual distant service fittings and fixed pipe radius");
            g.Advance(60);Need(source.raw>0&&g.waterGridDelivered>0,"real previous pump-clock supply");
            g.Advance(5);Need(source.diesel<=.01f&&!g.WaterGridReady,"actual natural outage with water remaining");
            BathWaterChecks.Stand(g,pumpTap);g.enemies.Clear();return g;
        }
        public static void Run()
        {
            var g=ActualSupply(out var from,out var to);
            var source=g.WaterGridSource;int available=source.raw,water=g.bag.Count(Item.Water),stockFrom=from.state.stock,stockTo=to.state.stock,total=source.raw+g.camp.jug+g.ridgeRawReserve;
            int delivered=g.waterGridDelivered,links=g.waterGridLinks.Count;float time=g.MealNow;
            Need(g.ridgeRawReserve==0&&g.camp.jug==0,"dry default reserve, no initial resource");
            var opts=from.Actions(g).ToArray();
            Need(opts.Distinct().Count()==opts.Length&&opts.Contains(RidgeWaterService.PumpDraw)&&opts.Contains("Inspect"),"new raw action distinct from original tap actions");
            Need(source.raw==available&&g.camp.jug==0&&g.MealNow==time,"opening or cancelling menu is read only");
            g.Act(from,RidgeWaterService.Inspect);
            Need(g.notice=="Municipal raw tank • "+available+" L • untreated"&&source.raw==available,"real finite pump readout");
            int n=Math.Min(4,available);
            g.Act(from,RidgeWaterService.PumpDraw);
            Need(g.camp.jug==n&&source.raw==available-n&&g.MealNow-time>=3.99f&&g.bag.Count(Item.Water)==water,"outage withdraws actual stored raw supply, not potable bottle");
            Need(g.RidgeWaterAction(to,RidgeWaterService.Store)=="Approach the water service tap in its room"&&g.ridgeRawReserve==0,"remote deposit rejected");
            BathWaterChecks.Stand(g,to);g.enemies.Clear();time=g.MealNow;
            var choices=to.Actions(g).ToArray();
            Need(choices.Distinct().Count()==choices.Length&&choices.Contains(RidgeWaterService.Draw)&&choices.Contains(RidgeWaterService.Store)&&choices.Contains("Inspect"),"actual tower raw actions plus original sink functions");
            g.Act(to,RidgeWaterService.Inspect);Need(g.notice=="Ridge raw reserve • 0 / 12 L • untreated","empty tower readout");
            g.Act(to,RidgeWaterService.Store);Need(g.ridgeRawReserve==n&&g.camp.jug==0&&g.MealNow-time>=3.99f,"real physically carried raw deposited");
            g.Act(to,RidgeWaterService.Store);Need(g.notice=="Raw jug is empty"&&g.ridgeRawReserve==n,"empty deposit cannot add stock");
            Need(source.raw+g.ridgeRawReserve+g.camp.jug==total&&g.waterGridDelivered==delivered&&g.waterGridLinks.Count==links,"transfer conserves total, no pipe or generated delivery");
            g.enemies.Add(new Infected(99441,g.X+.7f,g.Z){stagger=99});g.Act(to,RidgeWaterService.Draw);
            Need(g.ridgeRawReserve==n&&g.camp.jug==0,"unsafe nearby infected prevents collection");g.enemies.Clear();
            g.Act(to,RidgeWaterService.Draw);Need(g.ridgeRawReserve==0&&g.camp.jug==n&&g.bag.Count(Item.Water)==water,"retrieval consumes actual reserve only");
            if(n<4){g.Act(to,RidgeWaterService.Draw);Need(g.notice=="Ridge raw reserve is dry"&&g.camp.jug==n,"dry withdrawal gives nothing");}
            g.Act(to,RidgeWaterService.Store);Need(g.ridgeRawReserve==n&&g.camp.jug==0,"staged stock for reload");
            g.Advance(24*60);Need(g.ridgeRawReserve==n,"no recharge by day, rain or restored pump");
            Need(g.RestoreCounty()&&g.ridgeRawReserve==n&&g.camp.jug==0,"original restoration preserves finite cache");
            to=g.ByKey(RidgeWaterService.TowerId).Find(Fixture.Sink);BathWaterChecks.Stand(g,to);g.enemies.Clear();
            Need(to.state.stock==stockTo&&from.state.stock==stockFrom&&g.bag.Count(Item.Water)==water,"legacy fixture stock and potable inventory unchanged");
            // Independently exercise exact capacity limits through actual actions.
            g.ridgeRawReserve=11;g.camp.jug=4;g.Act(to,RidgeWaterService.Store);
            Need(g.ridgeRawReserve==12&&g.camp.jug==3,"partial deposit leaves excess in existing jug");
            time=g.MealNow;g.Act(to,RidgeWaterService.Store);Need(g.ridgeRawReserve==12&&g.camp.jug==3&&g.MealNow==time,"full reserve no-op");
            g.Act(to,RidgeWaterService.Draw);Need(g.ridgeRawReserve==11&&g.camp.jug==4,"partial withdrawal respects 4 L jug");
            time=g.MealNow;g.Act(to,RidgeWaterService.Draw);Need(g.ridgeRawReserve==11&&g.camp.jug==4&&g.MealNow==time&&g.notice=="Jug full","full jug rejected");
            g.ridgeRawReserve=-9;g.RestoreRidgeRawReserve();Need(g.ridgeRawReserve==0,"invalid negative legacy value bounded");g.ridgeRawReserve=99;g.RestoreRidgeRawReserve();Need(g.ridgeRawReserve==0,"invalid positive legacy value fails dry");
            var legacy=new Expedition();Need(legacy.ridgeRawReserve==0&&legacy.RestoreCounty()&&legacy.ridgeRawReserve==0,"older absent field safely dry");
            var ordinary=legacy.ByKey(21).Find(Fixture.Sink);Need(!ordinary.Actions(legacy).Contains(RidgeWaterService.Store),"ordinary sink unchanged");
            Console.WriteLine("Ridge raw service: actual municipal pump output, natural outage storage, distinct actions, local jug transport, no free resource, capacity, safety, reload, absent legacy state and unrelated taps passed.");
        }
    }
}
