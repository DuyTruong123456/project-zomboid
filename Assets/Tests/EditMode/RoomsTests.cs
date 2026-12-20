using System;
using System.IO;
using System.Linq;
using Greywood;
using NUnit.Framework;

public class RoomsTests
{
    [Test] public void PhysicalStairsAllFloorsAndResume()
    {
        var county=new Expedition();
        foreach(var h in county.parcels.Where(p=>p.above!=null))
        {
            foreach(var source in new[]{h,h.above})
            {
                var g=new Expedition{scares=false,silence=999,minutes=750};
                for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
                g.enemies.Clear();
                var a=source.Find(Fixture.Stairs);var b=(source.above??source.below).Find(Fixture.Stairs);
                float dx=b.X-a.X,dz=b.Z-a.Z,l=Expedition.Distance(a.X,a.Z,b.X,b.Z);
                float r=(dx+dz)*.707107f/l,u=(dz-dx)*.707107f/l;
                g.level=source.Level;g.X=a.X-dx/l*.40f;g.Z=a.Z-dz/l*.40f;
                g.Refresh(true);g.Travel(0);g.Plant();
                for(int i=0;i<30 && !g.WalkingStairs;i++)g.Step(r,u,false,false,false,.0333f);
                Assert.True(g.WalkingStairs,source.name+" walk entry "+g.notice+" inside="+g.inside?.name+" hp="+g.health+" gap="+g.Range(a.X,a.Z));
                for(int i=0;i<15;i++)g.Step(r,u,false,false,false,.0333f);
                Assert.AreEqual(source.Level,g.level,source.name+" floor stays until arrival");
                float z=g.Z,x=g.X,height=g.StairHeight;
                Assert.AreNotEqual(source.Elevation,height, source.name+" vertical movement");
                for(int i=0;i<12;i++)g.Step(0,0,false,false,false,.0333f);
                Assert.AreEqual(z,g.Z,.0001f);Assert.AreEqual(x,g.X,.0001f);Assert.AreEqual(height,g.StairHeight,.0001f);
                // Reverse, leave the flight, and enter it again without interaction.
                for(int i=0;i<90 && g.WalkingStairs;i++)g.Step(-r,-u,false,false,false,.0333f);
                Assert.False(g.WalkingStairs,source.name+" reversal");Assert.AreEqual(source.Level,g.level);
                for(int i=0;i<12;i++)g.Step(r,u,false,false,false,.0333f);
                Assert.True(g.WalkingStairs);
                if(h.id==Parcel.Mercy && source.Level==0)
                {
                    string f=Path.GetTempFileName();
                    try
                    {
                        Assert.True(SaveSlots.Write(f,g));var loaded=SaveSlots.Read(f);
                        Assert.NotNull(loaded);Assert.True(loaded.WalkingStairs);
                        Assert.AreEqual(g.StairHeight,loaded.StairHeight,.001f);
                        g=loaded;
                    }
                    finally{File.Delete(f);}
                }
                for(int i=0;i<700 && g.WalkingStairs;i++)g.Step(r,u,false,false,false,.0333f);
                Assert.False(g.WalkingStairs,source.name+" finish");
                Assert.AreEqual(b.house.Level,g.level,source.name+" arrival floor");
                Assert.AreEqual(b.Z,g.Z,.001f);Assert.AreEqual(b.X,g.X,.001f);
            }
        }
    }
    Expedition StairFixture(out Parcel house,out Fitting a,out Fitting b)
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        g.enemies.Clear();house=g.ByKey(Parcel.Mercy);a=house.Find(Fixture.Stairs);b=house.above.Find(Fixture.Stairs);
        g.X=a.X;g.Z=a.Z;g.Refresh(true);g.Travel(0);return g;
    }
    [Test] public void PursuingInfectedClimbsButIdleAndPinnedDoNot()
    {
        var g=StairFixture(out var house,out var a,out var b);
        var e=new Infected(8801,a.X-.85f,a.Z){level=0,intent=Intent.Hunt,memory=5};
        var idle=new Infected(8802,a.X-2,a.Z){level=0,intent=Intent.Idle};
        var pin=new Infected(8803,a.X-1.7f,a.Z+.6f){level=0,intent=Intent.Hunt,memory=5,injury=Affliction.Pinned};
        g.enemies.AddRange(new[]{e,idle,pin});
        for(int i=0;i<20;i++)g.Step(1,1,false,false,false,.0333f);
        Assert.True(g.WalkingStairs);Assert.True(e.stair.Active);Assert.False(idle.stair.Active);Assert.False(pin.stair.Active);
        for(int i=0;i<85;i++)g.Step(0,0,false,false,false,.0333f);
        Assert.True(e.stair.InFlight,"infected actually steps onto stairs");
        Assert.Greater(g.AgentStairHeight(e.stair),0);Assert.Zero(e.level);
        Assert.Less(g.health,100,"stopping with a nearby pursuer is dangerous");
        for(int i=0;i<500 && g.WalkingStairs;i++)g.Step(1,1,false,false,false,.0333f);
        Assert.AreEqual(house.above.Level,g.level);Assert.Zero(e.level);
        for(int i=0;i<28;i++)g.Step(-1,1,false,false,false,.0333f);
        Assert.Greater(g.Range(b.X,b.Z),.83f,"player clears landing");
        for(int i=0;i<450 && e.level==0;i++)g.Step(0,0,false,false,false,.0333f);
        Assert.AreEqual(house.above.Level,e.level,e.x+" "+e.z+" "+e.stair.progress);
        Assert.False(e.stair.Active);Assert.Zero(idle.level);Assert.Zero(pin.level);
    }
    [Test] public void CompanionWalksAndResumesFromSavedStairProgress()
    {
        var g=StairFixture(out var house,out var a,out var b);
        var p=g.camp.people[0];p.joined=p.team=p.seen=true;p.order=Order.Follow;p.level=0;p.x=a.X-.85f;p.z=a.Z;
        for(int i=0;i<35;i++)g.Step(1,1,false,false,false,.0333f);
        Assert.True(p.stair.InFlight,"actual companion travel");
        Assert.Greater(g.AgentStairHeight(p.stair),0f);
        Assert.Zero(p.level);
        var path=Path.GetTempFileName();
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);
            Assert.NotNull(copy);var next=copy.camp.people[0];Assert.True(next.stair.InFlight);
            Assert.AreEqual(g.AgentStairHeight(p.stair),copy.AgentStairHeight(next.stair),.001);
            for(int i=0;i<500 && copy.WalkingStairs;i++)copy.Step(1,1,false,false,false,.0333f);
            Assert.AreEqual(house.above.Level,copy.level);Assert.Zero(next.level,"companion does not teleport");
            for(int i=0;i<28;i++)copy.Step(-1,1,false,false,false,.0333f);
            for(int i=0;i<450 && next.level==0;i++)copy.Step(0,0,false,false,false,.0333f);
            Assert.AreEqual(house.above.Level,next.level,"companion finishes real stair flight");
        }
        finally{File.Delete(path);}
    }
    [Test] public void TurningBackCancelsQueuedFlightAndLoudNoiseCanDrawInfectedAcrossFloors()
    {
        var g=StairFixture(out var house,out var a,out var b);
        var e=new Infected(8804,a.X-.85f,a.Z){level=0,intent=Intent.Hunt,memory=5};
        g.enemies.Add(e);
        for(int i=0;i<25;i++)g.Step(1,1,false,false,false,.0333f);
        Assert.True(e.stair.Active);
        for(int i=0;i<100 && g.WalkingStairs;i++)g.Step(-1,-1,false,false,false,.0333f);
        Assert.Zero(g.level);
        for(int i=0;i<130 && e.stair.Active;i++)g.Step(0,0,false,false,false,.0333f);
        Assert.False(e.stair.Active);Assert.Zero(e.level);
        // Position on the other floor solely for the sound test.
        g.level=house.above.Level;g.X=b.X-.85f;g.Z=b.Z;g.Refresh(true);g.Travel(0);
        e.x=a.X-.85f;e.z=a.Z;e.intent=Intent.Idle;e.memory=0;
        g.Noise(g.X,g.Z,32,"gun");
        Assert.True(e.stair.Active,"same-building loud sound queues a floor link");
        Assert.AreEqual(Intent.Investigate,e.intent);
    }
    [Test] public void ClosedClassroomDoorBlocksCompanionStairRoute()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};
        for(int n=0;n<9;n++)if(!g.explored.Contains(n))g.explored.Add(n);
        g.enemies.Clear();var school=g.ByKey(Parcel.School).above;
        var a=school.Find(Fixture.Stairs);var p=g.camp.people[4];
        p.joined=p.team=p.seen=true;p.order=Order.Follow;
        g.level=school.Level;g.X=a.X;g.Z=a.Z;g.Refresh(true);g.Travel(0);
        var gate=school.items.Find(o=>o.kind==Fixture.InnerDoor && o.state.locked);
        Assert.NotNull(gate);Assert.True(gate.Solid);
        Assert.AreEqual(school.Level,p.level);
        for(int i=0;i<500;i++){g.Step(-1,-1,false,false,false,.0333f);if(g.level==0)break;}
        Assert.Zero(g.level);Assert.True(p.stair.Active,"team companion retains requested route");
        for(int i=0;i<240;i++)g.Step(0,0,false,false,false,.0333f);
        Assert.AreEqual(school.Level,p.level,"locked classroom must not permit a stair teleport");
        Assert.False(p.stair.InFlight);
        foreach(var door in school.items.Where(o=>o.kind==Fixture.InnerDoor))
        {door.state.locked=false;door.state.open=true;}
        for(int i=0;i<30;i++)g.Step(-1,1,false,false,false,.0333f);
        for(int i=0;i<1000 && p.level!=0;i++)g.Step(0,0,false,false,false,.0333f);
        Assert.Zero(p.level,"same physical route becomes traversable after opening door");
    }
    [Test] public void UpstairsSaveAndSound()
    {
        var g=new Expedition{scares=false};
        var h=g.ByKey(131);var steps=h.Find(Fixture.Stairs);
        g.X=steps.X-.9f;g.Z=steps.Z;g.Travel(0);
        g.Act(steps,"Climb");
        for(int i=0;i<30;i++)g.Step(0,0,false,false,false,.05f);
        Assert.AreSame(h.above,g.inside);
        var under=new Infected(4900,g.X-.5f,g.Z);
        g.enemies.Add(under);
        g.Noise(g.X,g.Z,10,"step");
        Assert.AreEqual(Intent.Investigate,under.intent);
        g.Attack(false,-1,0);
        g.Think(.45f,false);Assert.AreEqual(65,under.hp);Assert.AreEqual(100,g.health);
        var d=h.above.Find(Fixture.InnerDoor);g.X=d.X;g.Z=d.Z-1;
        g.Act(d,"Open");g.Z+=2;g.Travel(0);g.Drop(0);
        Assert.IsTrue(g.rooms.Contains(h.above.id*4+1));
        var path=Path.GetTempFileName();
        try
        {
            Assert.IsTrue(SaveSlots.Write(path,g));
            var r=SaveSlots.Read(path);Assert.NotNull(r);r.Travel(0);
            Assert.AreEqual(h.above.id,r.inside.id);
            Assert.IsTrue(r.inside.Find(Fixture.InnerDoor).state.open);
            Assert.IsFalse(r.inside.below.Find(Fixture.InnerDoor).state.open);
            Assert.AreEqual(1,r.local.Count(o=>o.kind==Fixture.Drop));
            var back=r.inside.Find(Fixture.Stairs);r.X=back.X;r.Z=back.Z;r.Act(back,"Descend");
            Assert.Zero(r.level);Assert.IsFalse(r.local.Any(o=>o.kind==Fixture.Drop));
            CollectionAssert.AreEqual(g.rooms,r.rooms);
        }
        finally{File.Delete(path);}
    }
    [Test] public void OccupancyAndPacing()
    {
        var g=new Expedition{fate=20,silence=0,decision=0,tension=1};
        var h=g.ByKey(131);g.X=h.x;g.Z=h.z-h.d+1;g.Travel(0);
        var lurker=g.enemies.Single(e=>e.id==3000+h.id);
        Assert.IsFalse(g.obstacles.Any(b=>b.Overlaps(lurker.x,lurker.z)));
        Assert.IsFalse(g.VisibleAt(lurker.x,lurker.z));Assert.Greater(g.Range(lurker.x,lurker.z),3.6);
        int count=g.enemies.Count;
        for(int i=0;i<30;i++)g.Suspense(1);
        Assert.IsNotNull(g.scare);var last=g.lastCue;Assert.IsTrue(g.scare.state.spent);
        g.silence=12;g.decision=0;g.Suspense(1);Assert.AreEqual(last,g.lastCue);
        g.silence=0;g.health=22;g.Suspense(1);Assert.AreEqual(last,g.lastCue);
        g.health=100;g.scares=false;g.Suspense(1);Assert.AreEqual(last,g.lastCue);
        g.scares=true;g.silence=0;
        for(int i=0;i<60 && g.lastCue==last;i++)g.Suspense(1);
        Assert.AreNotEqual(last,g.lastCue);
        lurker.hp=0;g.Travel(0);Assert.Contains(h.id,g.cleared);
        g.X=0;g.Z=0;g.Travel(0);g.X=h.x;g.Z=h.z-3;g.Travel(0);
        Assert.AreEqual(count,g.enemies.Count);
    }
    [Test] public void BeamAndPortal()
    {
        var g=new Expedition{scares=false};var p=g.ByKey(130);
        g.X=p.x;g.Z=p.z-p.d-1;g.Travel(0);
        Assert.Less(g.BeamRange(0,1,13),1.1f);Assert.IsFalse(g.Revealed(p,p.x,g.Z+2));
        g.Act(p.Find(Fixture.Door),"Open");Assert.Greater(g.BeamRange(0,1,13),4);
        Assert.IsTrue(g.Revealed(p,p.x,g.Z+2));
        Assert.IsFalse(g.Revealed(p,p.x+3,g.Z+1.4f));
        Assert.IsFalse(g.Revealed(p,p.x,p.z+2));
    }

    [Test] public void SurveyCountyTwice()
    {
        var g=new Expedition{fate=20};
        var floors=g.parcels.Concat(g.parcels.Where(p=>p.above!=null).Select(p=>p.above)).ToArray();
        var ids=floors.SelectMany(h=>h.items).Select(o=>o.id).ToArray();
        Assert.AreEqual(ids.Length,ids.Distinct().Count());
        foreach(var a in g.parcels)
            foreach(var b in g.parcels.Where(p=>p.id>a.id))
                Assert.IsTrue(Math.Abs(a.x-b.x)>=a.w+b.w || Math.Abs(a.z-b.z)>=a.d+b.d,a.name+" and "+b.name);
        int count=0;
        for(int pass=0;pass<2;pass++)
        {
            foreach(var h in floors)
            {
                g.level=h.Level;g.X=h.x;g.Z=h.z-h.d+1;g.Refresh(true);
                g.Travel(.1f);Assert.AreSame(h,g.inside);
                var lurker=g.enemies.Find(e=>e.id==3000+h.id);
                if(lurker!=null)
                {
                    Assert.IsFalse(g.obstacles.Any(w=>w.Overlaps(lurker.x,lurker.z)),h.name);
                    Assert.IsFalse(g.VisibleAt(lurker.x,lurker.z),h.name);
                }
            }
            if(pass==0)count=g.enemies.Count;
            else Assert.AreEqual(count,g.enemies.Count);
        }
        Assert.AreEqual(count,g.enemies.Select(e=>e.id).Distinct().Count());
        TestContext.WriteLine($"{floors.Length} floors, {ids.Length} object keys, {count} infected, {g.enemies.Count(e=>e.id>=3000)} concealed");
        var path=Path.GetTempFileName();
        try
        {
            Assert.IsTrue(SaveSlots.Write(path,g));
            var r=SaveSlots.Read(path);Assert.NotNull(r);
            CollectionAssert.AreEqual(g.surveyed,r.surveyed);
            Assert.AreEqual(g.fate,r.fate);Assert.AreEqual(count,r.enemies.Count);
        }
        finally{File.Delete(path);}
    }
}
