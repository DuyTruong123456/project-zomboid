using Greywood;
using NUnit.Framework;
public sealed class GeneratorServiceAppearanceTests
{
    static void At(Expedition g,float x,float z,int level=0)
    {g.level=level;g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.Refresh(true);g.Travel(0);g.enemies.Clear();g.Plant();}
    [Test] public void ActualPortableFuelAndPowerCycleDrivesAppearance()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};
        var h=g.parcels.Find(q=>q.Find(Fixture.Generator)!=null&&!q.Find(Fixture.Generator).state.broken);
        Assert.NotNull(h);var o=h.Find(Fixture.Generator);
        At(g,o.X,o.Z-.5f,h.Level);o.state.on=false;o.state.fuel=0;
        Assert.AreEqual(GeneratorServiceLook.Off,GeneratorServiceAppearance.FixtureLook(o));
        g.Act(o,"Switch on");Assert.False(o.state.on);
        Assert.True(g.bag.Add(Item.Fuel));g.Act(o,"Refuel");Assert.AreEqual(0,g.bag.Count(Item.Fuel));
        g.Act(o,"Switch on");Assert.True(o.state.on);
        Assert.AreEqual(GeneratorServiceLook.Running,GeneratorServiceAppearance.FixtureLook(o));
        g.Advance(360);Assert.AreEqual(1,o.state.fuel);
        Assert.AreEqual(GeneratorServiceLook.LowFuel,GeneratorServiceAppearance.FixtureLook(o));
        g.Advance(180);Assert.AreEqual(0,o.state.fuel);Assert.False(o.state.on);
        Assert.AreEqual(GeneratorServiceLook.Off,GeneratorServiceAppearance.FixtureLook(o));
        o.state.broken=true;Assert.AreEqual(GeneratorServiceLook.Broken,GeneratorServiceAppearance.FixtureLook(o));
        o.state.removed=true;Assert.AreEqual(GeneratorServiceLook.Absent,GeneratorServiceAppearance.FixtureLook(o));
    }
    [Test] public void ActualCampDieselAndCompletedConstructionDriveService()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.camp.claimed=true;g.camp.nextRaid=99;
        var site=new Installation{kind=Facility.Generator,bay=0,work=4};g.camp.sites.Add(site);
        Assert.AreEqual(GeneratorServiceLook.Absent,GeneratorServiceAppearance.CampLook(site,g.camp));
        Assert.AreEqual("Construction complete",g.Construct(site,"Work"));
        Assert.AreEqual(GeneratorServiceLook.Off,GeneratorServiceAppearance.CampLook(site,g.camp));
        Assert.True(g.bag.Add(Item.Fuel));Assert.AreEqual("Generator fueled",g.WaterAction("Fuel"));
        Assert.AreEqual(0,g.bag.Count(Item.Fuel));Assert.AreEqual(GeneratorServiceLook.Running,GeneratorServiceAppearance.CampLook(site,g.camp));
        g.Advance(305);Assert.That(g.camp.diesel,Is.InRange(0.1f,60));
        Assert.AreEqual(GeneratorServiceLook.LowFuel,GeneratorServiceAppearance.CampLook(site,g.camp));
        g.Advance(65);Assert.AreEqual(0,g.camp.diesel);
        Assert.AreEqual(GeneratorServiceLook.Off,GeneratorServiceAppearance.CampLook(site,g.camp));
        site.hp=0;Assert.AreEqual(GeneratorServiceLook.Absent,GeneratorServiceAppearance.CampLook(site,g.camp));
    }
    [Test] public void ExhaustSamplesAreSmallBoundedDeterministicAndRespectReducedMotion()
    {
        Assert.AreEqual(4,GeneratorServiceAppearance.WispCount(false));Assert.AreEqual(2,GeneratorServiceAppearance.WispCount(true));
        foreach(var state in new[]{GeneratorServiceLook.Absent,GeneratorServiceLook.Broken,GeneratorServiceLook.Off})
            Assert.False(GeneratorServiceAppearance.Running(state));
        Assert.True(GeneratorServiceAppearance.Running(GeneratorServiceLook.Running));Assert.True(GeneratorServiceAppearance.Running(GeneratorServiceLook.LowFuel));
        for(int seed=0;seed<20;seed++)
        for(int i=0;i<4;i++)
        for(int t=0;t<20;t++)
        {
            var s=GeneratorServiceAppearance.Wisp(seed,i,4,t*.25f,false);
            Assert.That(s.X,Is.InRange(-.036f,.196f));Assert.That(s.Y,Is.InRange(.035f,.615f));
            Assert.That(s.Z,Is.InRange(-.046f,.046f));Assert.That(s.Radius,Is.InRange(.05f,.16f));
            Assert.That(s.Opacity,Is.InRange(0f,.38f));
            var fixed0=GeneratorServiceAppearance.Wisp(seed,i,4,0,true);
            var fixed1=GeneratorServiceAppearance.Wisp(seed,i,4,t*.25f,true);
            Assert.AreEqual(fixed0.Y,fixed1.Y);Assert.AreEqual(fixed0.Opacity,fixed1.Opacity);
        }
    }
}
