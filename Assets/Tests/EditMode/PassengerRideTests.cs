using System.IO;
using Greywood;
using NUnit.Framework;
public class PassengerRideTests
{
    static Expedition Setup()
    {
        var g=new Expedition{scares=false,X=5.1f,Z=6,minutes=740,silence=999};
        g.enemies.Clear();for(int i=0;i<9;i++)if(!g.explored.Contains(i))g.explored.Add(i);
        g.camp.claimed=true;g.Refresh(true);return g;
    }
    static Resident Follow(Expedition g,int i,float x,float z)
    {
        var p=g.camp.people[i];p.joined=p.team=p.seen=true;p.order=Order.Follow;p.x=x;p.z=z;return p;
    }
    static void Seat(Expedition g)
    {
        for(int i=0;i<360&&g.WaitingPassengers>0;i++)g.Drive(1,0,false,.05f);
        Assert.AreEqual(0,g.WaitingPassengers);
    }
    [Test] public void PhysicalBoardingDistinctSeatsDrivingAndSafeExteriorExit()
    {
        var g=Setup();var v=g.fleet[0];var p=Follow(g,0,8.55f,5.4f);var q=Follow(g,1,4.85f,8);
        float z=v.z;Assert.True(g.Board(v));Assert.AreEqual(2,g.WaitingPassengers);
        Assert.False(p.ride.Seated);Assert.False(q.ride.Seated);
        for(int i=0;i<16;i++)g.Drive(1,0,false,.05f);
        Assert.AreEqual(z,v.z,.02f);Assert.False(q.ride.Seated);
        Seat(g);Assert.AreEqual(2,g.PassengerCount);Assert.AreNotEqual(p.ride.seat,q.ride.seat);
        g.Ignition();for(int i=0;i<45;i++)g.Drive(1,0,false,.05f);
        Assert.Greater(v.z,z+3);Assert.True(v.Contains(p.x,p.z,0)&&v.Contains(q.x,q.z,0));
        for(int i=0;i<140;i++)g.Drive(0,0,true,.05f);
        Assert.True(g.Disembark());
        for(int i=0;i<160&&(p.ride.Active||q.ride.Active);i++)g.Step(0,0,false,false,false,.05f);
        Assert.False(p.ride.Active||q.ride.Active);Assert.False(v.Contains(p.x,p.z,0)||v.Contains(q.x,q.z,0));
        Assert.Greater(p.Gap(q.x,q.z),.75f);
    }
    [Test] public void SavedBoardingStateResumesAndSeatedPositionsPersist()
    {
        var g=Setup();var p=Follow(g,0,8.55f,5.4f);var v=g.fleet[0];Assert.True(g.Board(v));
        for(int i=0;i<4;i++)g.Drive(0,0,false,.05f);
        Assert.True(p.ride.Active);Assert.False(p.ride.Seated);
        string f=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);
            p=g.camp.people[0];Assert.True(p.ride.Active);Seat(g);Assert.True(p.ride.Seated);
            Assert.True(SaveSlots.Write(f,g));g=SaveSlots.Read(f);Assert.NotNull(g);p=g.camp.people[0];v=g.Car;
            Assert.True(p.ride.Seated);Assert.AreEqual(1,g.PassengerCount);Assert.True(v.Contains(p.x,p.z,0));
        }
        finally{File.Delete(f);}
    }
    [Test] public void InsufficientSeatsOrDistantFollowersRejectBoardingAtomically()
    {
        var g=Setup();var v=g.fleet[0];for(int i=0;i<4;i++)Follow(g,i,8.4f,5.3f+i*.5f);
        Assert.False(g.Board(v));Assert.AreEqual(0,g.driver);
        foreach(var p in g.camp.people)Assert.False(p.ride.Active);
        g.camp.people[3].order=Order.Stay;g.camp.people[2].x=23;
        Assert.False(g.Board(v));Assert.AreEqual(0,g.driver);
        foreach(var p in g.camp.people)Assert.False(p.ride.Active);
    }
    [Test] public void WaitingPassengerCanExplicitlyBeLeftAtRoadside()
    {
        var g=Setup();var v=g.fleet[0];var p=Follow(g,0,0,0);
        Assert.True(g.Board(v));float z=v.z;g.Drive(1,0,false,.05f);
        Assert.AreEqual(1,g.WaitingPassengers);Assert.AreEqual(z,v.z,.01f);
        g.LeaveWaitingPassengers();Assert.AreEqual(Order.Stay,p.order);Assert.False(p.ride.Active);
        for(int i=0;i<20;i++)g.Drive(0,0,false,.05f);
        g.Ignition();for(int i=0;i<35;i++)g.Drive(1,0,false,.05f);
        Assert.Greater(v.z,z+1);
    }
    [Test] public void BreachedWindowExposesClosestPassenger()
    {
        var g=Setup();var v=g.fleet[0];var p=Follow(g,0,8.55f,5.4f);Assert.True(g.Board(v));Seat(g);
        v.parts[7]=v.parts[8]=0;
        float side=v.Side(p.x,p.z)>0?1:-1;
        var e=new Infected(9901,v.AtX(side*(v.Spec.width*.5f+.1f),v.Front(p.x,p.z)),v.AtZ(side*(v.Spec.width*.5f+.1f),v.Front(p.x,p.z)));
        g.enemies.Add(e);float before=p.hp;
        for(int i=0;i<30&&p.hp==before;i++)g.Drive(0,0,false,.05f);
        Assert.Less(p.hp,before);
    }
}
