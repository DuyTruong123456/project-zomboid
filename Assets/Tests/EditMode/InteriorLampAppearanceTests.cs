using Greywood;
using NUnit.Framework;
public sealed class InteriorLampAppearanceTests
{
    [Test] public void ActualLampSwitchPowerAndRepairControlOrdinaryLight()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        var h=g.ByKey(19);var lamp=h.Find(Fixture.Lamp);
        Assert.True(InteriorLampAppearance.Supported(lamp));
        void Use(Fitting o,string action){g.level=h.Level;g.X=o.X;g.Z=o.Z-.45f;g.Refresh(true);g.Travel(0);g.Plant();g.Act(o,action);}
        bool Live()=>InteriorLampAppearance.Live(h.Power,lamp.state.on,lamp.state.broken,lamp.state.removed);
        var panel=h.Find(Fixture.Panel);
        if(!panel.state.on)Use(panel,"Switch on");
        Use(lamp,"Switch on");Assert.True(Live());
        Use(panel,"Switch off");Assert.False(Live());
        Use(panel,"Switch on");Assert.True(Live());
        lamp.state.broken=true;Assert.False(Live());g.bag.Add(Item.Parts);
        Use(lamp,"Repair");Assert.True(Live());Assert.AreEqual(100,lamp.state.condition);
        Use(lamp,"Switch off");Assert.False(Live());
    }
    [Test] public void GenuineConditionAndAccessibilityHaveBoundedSmoothOutput()
    {
        for(int i=0;i<1200;i++)
        {
            float t=i*.1f;
            Assert.AreEqual(1,InteriorLampAppearance.Strength(19,100,true,t,1,false));
            Assert.AreEqual(0,InteriorLampAppearance.Strength(19,55,false,t,1,false));
            float low=InteriorLampAppearance.Strength(19,55,true,t,1,false);
            Assert.That(low,Is.InRange(.68f,.84f));
            Assert.AreEqual(InteriorLampAppearance.Strength(19,55,true,0,0,false),InteriorLampAppearance.Strength(19,55,true,t,0,false));
            Assert.AreEqual(InteriorLampAppearance.Strength(19,55,true,0,1,true),InteriorLampAppearance.Strength(19,55,true,t,1,true));
        }
    }
}
