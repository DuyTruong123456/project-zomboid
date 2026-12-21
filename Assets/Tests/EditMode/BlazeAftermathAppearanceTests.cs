using Greywood;
using NUnit.Framework;
public sealed class BlazeAftermathAppearanceTests
{
    [Test] public void ActualFireDouseRetainsSootButFutureFireAndCarAreExcluded()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();
        Assert.False(BlazeAftermathAppearance.Present(g.fires[0]));
        Assert.False(BlazeAftermathAppearance.Present(g.fires[2]));
        Assert.True(BlazeAftermathAppearance.Present(g.fires[3]));
        Assert.False(BlazeAftermathAppearance.Present(g.fires[4]));
        var fire=g.fires[1];g.X=fire.x;g.Z=fire.z;g.Refresh(true);g.Travel(0);
        Assert.AreEqual(fire.building,g.inside.id);
        float radius=BlazeAftermathAppearance.Radius(fire,g.inside);
        Assert.That(radius,Is.GreaterThan(.18f));g.camp.jug=2;
        g.Douse();Assert.True(fire.Active);Assert.True(BlazeAftermathAppearance.Present(fire));
        g.Douse();Assert.False(fire.Active);Assert.True(fire.charred);Assert.Zero(g.camp.jug);
        Assert.True(BlazeAftermathAppearance.Present(fire));
        Assert.AreEqual(radius,BlazeAftermathAppearance.Radius(fire,g.inside));
    }
    [Test] public void AllAuthoredScorchesFitTheirRealWallsAndRoom()
    {
        var g=new Expedition();
        for(int i=1;i<g.fires.Count;i++)
        {
            var f=g.fires[i];if(!f.charred)f.intensity=.5f;
            var house=f.building==0?null:g.ByKey(f.building);
            float r=BlazeAftermathAppearance.Radius(f,house);Assert.That(r,Is.InRange(.18f,1.34f));
            if(house==null)continue;
            for(int j=0;j<80;j++)
            {
                double angle=j*System.Math.PI*2/80;
                float x=f.x+(float)System.Math.Cos(angle)*r,z=f.z+(float)System.Math.Sin(angle)*r;
                Assert.True(house.Contains(x,z));Assert.AreEqual(house.Room(f.x,f.z),house.Room(x,z));
            }
        }
        Assert.AreEqual(4,BlazeAftermathAppearance.MaxPatches);
        Assert.Less(BlazeAftermathAppearance.Sides(true),BlazeAftermathAppearance.Sides(false));
    }
}
