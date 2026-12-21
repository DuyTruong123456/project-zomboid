using Greywood;
using NUnit.Framework;
public sealed class VehicleConditionAppearanceTests
{
    [Test] public void RealGlassAndElectricalStatesAreVisualOnly()
    {
        var v=Vehicle.Create(400,0,0,0,0,10);
        foreach(var (condition,look) in new[]{(100,WindowLook.Clear),(76,WindowLook.Clear),(75,WindowLook.Hairline),(31,WindowLook.Hairline),(30,WindowLook.Fractured),(1,WindowLook.Fractured),(0,WindowLook.Missing)})
        {
            v.parts[(int)CarPart.Windows]=condition;
            Assert.AreEqual(look,VehicleConditionAppearance.Windows(v));
            Assert.AreEqual(condition,v.parts[(int)CarPart.Windows]);
        }
        v.lights=true;v.braking=true;v.speed=-2;
        Assert.True(VehicleConditionAppearance.Headlamp(v,0));Assert.True(VehicleConditionAppearance.Headlamp(v,1));
        Assert.True(VehicleConditionAppearance.Tail(v));Assert.True(VehicleConditionAppearance.Reverse(v));
        v.parts[(int)CarPart.Lights]=20;
        Assert.True(VehicleConditionAppearance.Headlamp(v,0));Assert.False(VehicleConditionAppearance.Headlamp(v,1));
        v.parts[(int)CarPart.Battery]=0;
        Assert.False(VehicleConditionAppearance.Headlamp(v,0));Assert.False(VehicleConditionAppearance.Tail(v));Assert.False(VehicleConditionAppearance.Reverse(v));
        v.parts[(int)CarPart.Battery]=100;v.parts[(int)CarPart.Lights]=0;
        Assert.False(VehicleConditionAppearance.Powered(v));
        v.parts[(int)CarPart.Lights]=100;v.wreck=Wreck.Burnt;
        Assert.False(VehicleConditionAppearance.Powered(v));
        Assert.AreEqual(3,VehicleConditionAppearance.MaxWindowMeshes);
        Assert.AreEqual(4,VehicleConditionAppearance.MaxPanels);
    }
    [Test] public void ForcedEntryAndRepairHaveActualAppearanceTransitions()
    {
        var g=new Expedition{scares=false,X=5.1f,Z=6};g.enemies.Clear();g.Refresh(true);
        var v=g.fleet[0];v.locked=true;g.bag.Add(Item.Parts,4);g.bag.Add(Item.Hammer);
        Assert.AreEqual(WindowLook.Clear,VehicleConditionAppearance.Windows(v));
        Assert.AreEqual("Lock forced • alarm triggered",g.Service(v,"Force"));
        Assert.AreEqual(WindowLook.Missing,VehicleConditionAppearance.Windows(v));
        Assert.AreEqual("Windows serviced",g.Service(v,"Fix",(int)CarPart.Windows));
        Assert.AreEqual(WindowLook.Hairline,VehicleConditionAppearance.Windows(v));
        Assert.AreEqual("Windows serviced",g.Service(v,"Fix",(int)CarPart.Windows));
        Assert.AreEqual(WindowLook.Clear,VehicleConditionAppearance.Windows(v));
    }
}
