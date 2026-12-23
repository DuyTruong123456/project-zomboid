using Greywood;
using NUnit.Framework;

public class AnatomicalAimTests
{
    static Expedition Lane(out Infected target)
    {
        var g=new Expedition{X=8,Z=10,scares=false};g.enemies.Clear();
        target=new Infected(597,8,12){hp=210};g.enemies.Add(target);g.Refresh(true);
        return g;
    }
    [TestCase(0,4)]
    [TestCase(1,8)]
    public void SelectedLegDoesNotJumpSides(int side,int expected)
    {
        var g=Lane(out var target);
        g.Attack(true,0,1,ZoneHit.Leg,side,target);
        Assert.That(target.missing,Is.EqualTo(expected));
        Assert.IsTrue(target.crawler);
        g.weaponDelay=0;
        g.Attack(true,0,1,ZoneHit.Leg,side,target);
        Assert.That(target.missing,Is.EqualTo(expected));
    }
    [Test] public void ForegroundActorInterceptsWithoutTakingTheSelectedLegHit()
    {
        var g=Lane(out var target);
        var other=new Infected(599,8,11){hp=110};g.enemies.Add(other);
        g.Attack(true,0,1,ZoneHit.Leg,0,target);
        Assert.Less(other.hp,110);Assert.AreEqual(ZoneHit.Torso,other.zone);
        Assert.Zero(other.missing);Assert.AreEqual(210,target.hp);
    }
}
