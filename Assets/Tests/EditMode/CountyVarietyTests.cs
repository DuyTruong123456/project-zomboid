using Greywood;
using NUnit.Framework;
using System.Linq;

public class CountyVarietyTests
{
    [Test] public void StorageKeepsRealInventory()
    {
        var g=new Expedition();
        var cases=g.parcels.Where(ResidentialIdentity.ArtEligible).SelectMany(h=>h.items)
            .Where(o=>o.kind==Fixture.Case && o.label==null).ToList();
        Assert.AreEqual(5,cases.Select(o=>o.Title).Distinct().Count());
        Assert.IsTrue(cases.All(o=>o.Container));
        Assert.AreEqual(7,Enumerable.Range(0,100).Select(ResidentialIdentity.Occupant).Distinct().Count());
    }
    [Test] public void VisitingTwiceCannotRerollAnOccupiedHouse()
    {
        var g=new Expedition{scares=true};
        g.enemies.Clear();
        int occupied=0;
        foreach(var h in g.parcels.Where(ResidentialIdentity.ArtEligible))
        {
            g.X=h.x;g.Z=h.z-h.d+1.2f;g.Refresh(true);g.Travel(0);
            var e=g.enemies.Find(a=>a.id==3000+h.id);
            if(e!=null)
            {
                occupied++;
                Assert.IsFalse(g.Revealed(h,e.x,e.z));
                Assert.GreaterOrEqual(g.Range(e.x,e.z),3.6f);
            }
            g.Travel(0);
            Assert.AreSame(e,g.enemies.Find(a=>a.id==3000+h.id));
        }
        Assert.Greater(occupied,0);
    }
    [Test] public void CargoHasSeparateServiceRooms()
    {
        var g=new Expedition();
        var h=g.ByKey(Parcel.AirportCargo);
        Assert.AreEqual(2,h.items.Count(f=>f.kind==Fixture.InnerDoor));
        Assert.AreEqual(1,h.Room(h.Find(Fixture.Freezer).X,h.Find(Fixture.Freezer).Z));
        Assert.AreEqual(2,h.Room(h.Find(Fixture.Workbench).X,h.Find(Fixture.Workbench).Z));
    }
}
