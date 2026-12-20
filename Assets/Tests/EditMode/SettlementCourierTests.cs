using System.IO;
using Greywood;
using NUnit.Framework;
public class SettlementCourierTests
{
    static Expedition Setup(out Settlement dest,out Resident courier,int id=87)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.camp.nextRaid=99;
        var h=g.ByKey(id);g.X=h.x;g.Z=h.z;g.Refresh(true);g.Establish();dest=g.Current;
        Assert.AreEqual(id,dest.id);dest.nextRaid=99;
        g.selectedCamp=0;g.X=6;g.Z=0;g.Refresh(true);g.Travel(0);
        courier=g.camp.people[0];courier.joined=courier.seen=true;courier.homeId=0;courier.x=5.65f;courier.z=0;courier.hunger=courier.thirst=5;
        g.locker.Add(Item.Water,2);return g;
    }
    [Test] public void RealDistantCourierWalksCarriesFiniteStockSavesDeliversAndReturns()
    {
        var g=Setup(out var dest,out var courier,Parcel.Mercy);
        Assert.AreEqual("Courier dispatched",g.DispatchCourier(courier,dest.id,Item.Water,2));
        Assert.AreEqual(0,g.locker.Count(Item.Water));Assert.AreEqual(0,dest.stores.Count(Item.Water));
        float x=courier.x,z=courier.z;g.Step(0,0,false,false,false,.05f);
        Assert.Less(courier.Gap(x,z),.5f);
        for(int i=0;i<100;i++)g.Step(0,0,false,false,false,.05f);
        Assert.Greater(courier.Gap(x,z),3);Assert.True(courier.courier.HasCargo);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);
            courier=g.camp.people[0];dest=g.Base(Parcel.Mercy);Assert.True(courier.courier.Active);Assert.AreEqual(2,courier.courier.amount);
            g.Advance(220);Assert.AreEqual(2,dest.stores.Count(Item.Water),$"courier {courier.x},{courier.z} hp {courier.hp} activity {courier.activity} index {courier.courier.index} cargo {courier.courier.amount} route {string.Join(",",courier.courier.route)}");Assert.AreEqual(0,g.locker.Count(Item.Water));
            Assert.False(courier.courier.Active);Assert.Less(courier.Gap(g.camp.GateX,g.camp.GateZ),2);
        }
        finally{File.Delete(f);}
    }
    [Test] public void FullReceiverHoldsRealCargoUntilStorageBecomesAvailable()
    {
        var g=Setup(out var dest,out var p);dest.stores.limit=0;
        Assert.AreEqual("Courier dispatched",g.DispatchCourier(p,dest.id,Item.Water,2));g.Advance(90);
        Assert.True(p.courier.Active&&p.courier.HasCargo);Assert.AreEqual(0,dest.stores.Count(Item.Water));
        Assert.Less(p.Gap(dest.GateX,dest.GateZ),1);
        dest.stores.limit=90;g.Advance(8);Assert.AreEqual(2,dest.stores.Count(Item.Water));Assert.False(p.courier.HasCargo);
        g.Advance(90);Assert.False(p.courier.Active);Assert.AreEqual(2,dest.stores.Count(Item.Water));
    }
    [Test] public void RecallReturnsUndeliveredSuppliesAndPreventsWorkerReassignment()
    {
        var g=Setup(out var dest,out var p);
        g.DispatchCourier(p,dest.id,Item.Water,2);Assert.AreEqual("Finish or recall the courier route first",g.Command(p,Order.Follow));
        g.Advance(15);Assert.AreEqual("Courier recalled",g.RecallCourier(p));g.Advance(100);
        Assert.False(p.courier.Active);Assert.AreEqual(2,g.locker.Count(Item.Water));Assert.AreEqual(0,dest.stores.Count(Item.Water));
    }
    [Test] public void DeadCourierCargoIsRecoverableAtActualLocationExactlyOnce()
    {
        var g=Setup(out var dest,out var p);g.DispatchCourier(p,dest.id,Item.Water,2);
        p.hp=5;g.X=9;g.Z=0;g.Refresh(true);g.enemies.Add(new Infected(9912,p.x-.5f,p.z));
        g.Think(.05f,false);Assert.AreEqual(0,p.hp);
        g.enemies.Clear();g.X=p.x+.6f;g.Z=p.z;g.Refresh(true);
        int water=g.bag.Count(Item.Water);Assert.NotNull(g.LostCargoNear());
        Assert.AreEqual("Courier cargo recovered",g.RecoverCrewCargo());Assert.AreEqual(water+2,g.bag.Count(Item.Water));
        Assert.IsNull(g.LostCargoNear());Assert.AreEqual(0,dest.stores.Count(Item.Water));
    }
    [Test] public void ExistingOffscreenThreatInjuresCourierAndTriggersRetreat()
    {
        var g=Setup(out var dest,out var p);g.DispatchCourier(p,dest.id,Item.Water,2);g.Advance(15);
        p.hp=55;g.X=-110;g.Z=60;g.Refresh(true);
        g.enemies.Add(new Infected(9920,p.x+.5f,p.z));g.Advance(5);
        Assert.Less(p.hp,55);Assert.Greater(p.bleedRate,0);Assert.True(p.courier.returning);
        Assert.AreEqual(0,dest.stores.Count(Item.Water));
    }
}
