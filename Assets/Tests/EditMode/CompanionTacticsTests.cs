using Greywood;
using NUnit.Framework;

public sealed class CompanionTacticsTests
{
    static Expedition Arrange(out Resident shooter, Order order)
    {
        var g=new Expedition{X=8,Z=20,Open=true,minutes=746,scares=false};
        g.enemies.Clear();g.Refresh(true);g.obstacles.Clear();
        shooter=g.camp.people[1];shooter.x=8;shooter.z=18;shooter.level=0;
        shooter.joined=shooter.seen=shooter.pistol=shooter.team=shooter.armed=true;
        shooter.order=order;shooter.ammo=5;
        g.enemies.Add(new Infected(100,8,23.5f));
        return g;
    }
    [Test] public void OtherResidentBlocksShot()
    {
        var g=Arrange(out var shooter,Order.Hold);
        g.X=9.57f;
        var ally=g.camp.people[0];ally.seen=true;ally.hp=100;ally.level=0;ally.x=8;ally.z=20;
        g.Step(0,0,false,false,false,.03f);
        Assert.AreEqual(5,shooter.ammo);
        Assert.That(shooter.activity, Does.StartWith("Holding fire"));
        ally.hp=0;
        g.Step(0,0,false,false,false,.03f);
        Assert.AreEqual(4,shooter.ammo);
    }
    [Test] public void FreeCompanionMakesRoomInsteadOfShootingThroughPlayer()
    {
        var g=Arrange(out var shooter,Order.Follow);
        g.Step(0,0,false,false,false,.03f);
        Assert.AreEqual(5,shooter.ammo);
        Assert.AreEqual("Changing firing lane",shooter.activity);
        Assert.That(shooter.x,Is.Not.EqualTo(8f).Within(.012f));
    }
}
