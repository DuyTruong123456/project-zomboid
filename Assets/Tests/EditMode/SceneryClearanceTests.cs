using Greywood;
using NUnit.Framework;
public sealed class SceneryClearanceTests
{
    [Test] public void EveryCountyBuildingRejectsFoliageEvenAtEdges()
    {
        var world=County.Generate();
        foreach(var h in world)
        {
            Assert.False(SceneryClearance.BuildingFree(world,h.x,h.z,.1f));
            Assert.False(SceneryClearance.BuildingFree(world,h.x+h.w+.2f,h.z,.5f));
        }
        var mall=world.Find(h=>h.id==Parcel.Mall);Assert.NotNull(mall);
        Assert.False(SceneryClearance.BuildingFree(world,mall.x,mall.z,1.8f));
        Assert.False(SceneryClearance.BuildingFree(world,0,0,.1f));
        Assert.False(SceneryClearance.BuildingFree(world,16,0,.1f));
    }
    [Test] public void OpenGroundRemainsAvailable()
    {
        var world=County.Generate();int free=0,blocked=0;
        for(int x=-200;x<=200;x+=8)for(int z=-200;z<=200;z+=8)
            if(SceneryClearance.BuildingFree(world,x,z,1.3f))free++;else blocked++;
        Assert.Greater(free,500);Assert.Greater(blocked,100);
        Assert.False(SceneryClearance.BuildingFree(world,float.NaN,0,1));
    }
}
