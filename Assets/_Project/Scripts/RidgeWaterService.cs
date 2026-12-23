using System;
using System.Collections.Generic;
namespace Greywood
{
    // The original water tower is well beyond the 34 m municipal pipe radius.
    // Its service reserve is deliberately dry in old/new worlds until the
    // survivor physically transports untreated water in the existing 4 L jug.
    public static class RidgeWaterService
    {
        public const int TowerId=91,Capacity=12;
        public const string Inspect="Inspect raw reserve",PumpDraw="Draw municipal raw water",
            Store="Store raw water at tower",Draw="Draw tower raw water";
        public static bool PumpTap(Fitting f)=>f?.house?.id==Expedition.PumpGridSource&&f.kind==Fixture.Sink&&f.house.Find(Fixture.Sink)==f;
        public static bool TowerTap(Fitting f)=>f?.house?.id==TowerId&&f.kind==Fixture.Sink&&f.house.Find(Fixture.Sink)==f;
    }
    public sealed partial class Expedition
    {
        public int ridgeRawReserve;
        internal void RestoreRidgeRawReserve(){if(ridgeRawReserve<0||ridgeRawReserve>RidgeWaterService.Capacity)ridgeRawReserve=0;}
        bool RealRawServiceTap(Fitting o)=>(RidgeWaterService.PumpTap(o)||RidgeWaterService.TowerTap(o))&&ByKey(o.house.id)==o.house&&o.house.items.Contains(o)&&!o.state.removed&&!o.state.broken;
        bool LocalRawServiceTap(Fitting o)=>RealRawServiceTap(o)&&o.house.Level==level&&o.house.Contains(X,Z)&&
            Range(o.X,o.Z)<=1.95f&&o.house.Sight(X,Z,o.X,o.Z);
        bool PumpReserveClaimed=>pump&&transmitted&&WaterGridSource?.claimed==true;
        public IEnumerable<string> RidgeWaterActions(Fitting o)
        {
            if(!RealRawServiceTap(o))yield break;
            if(RidgeWaterService.TowerTap(o))
            {
                yield return RidgeWaterService.Inspect;yield return RidgeWaterService.Store;yield return RidgeWaterService.Draw;
            }
            else if(PumpReserveClaimed)
            {
                yield return RidgeWaterService.Inspect;yield return RidgeWaterService.PumpDraw;
            }
        }
        public string RidgeWaterAction(Fitting o,string action)
        {
            if(!LocalRawServiceTap(o))return "Approach the water service tap in its room";
            bool tower=RidgeWaterService.TowerTap(o);
            if(!tower&&!PumpReserveClaimed)return "Claim and restore the municipal pump first";
            if(action==RidgeWaterService.Inspect)return tower?
                "Ridge raw reserve • "+ridgeRawReserve+" / "+RidgeWaterService.Capacity+" L • untreated":
                "Municipal raw tank • "+WaterGridSource.raw+" L • untreated";
            if(health<=0||driver!=0||boarding!=0||HandsBusy||Combat||LocalCampDanger(4))
                return "Return to a safe water service tap";
            int n;
            if(tower&&action==RidgeWaterService.Store)
            {
                if(camp.jug<=0)return "Raw jug is empty";
                if(ridgeRawReserve>=RidgeWaterService.Capacity)return "Ridge raw reserve is full";
                n=Math.Min(camp.jug,RidgeWaterService.Capacity-ridgeRawReserve);
                ridgeRawReserve+=n;camp.jug-=n;
            }
            else if(tower&&action==RidgeWaterService.Draw || !tower&&action==RidgeWaterService.PumpDraw)
            {
                if(camp.jug>=4)return "Jug full";
                int raw=tower?ridgeRawReserve:WaterGridSource.raw;
                if(raw<=0)return tower?"Ridge raw reserve is dry":"Municipal raw tank is dry";
                n=Math.Min(raw,4-camp.jug);camp.jug+=n;
                if(tower)ridgeRawReserve-=n;else WaterGridSource.raw-=n;
            }
            else return "Unavailable";
            // Stored water is usable during a pump outage, but never creates
            // potable bottles, free fuel, pipe links, stock or mission rewards.
            // Only the existing independent pump clock may produce new water.
            Advance(4);Noise(o.X,o.Z,4,"splash");
            return action==RidgeWaterService.Store?"Stored at Ridge • "+n+" L • untreated":"Drew raw supply • "+n+" L • untreated";
        }
    }
}
