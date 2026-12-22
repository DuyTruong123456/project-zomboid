using Greywood;
using NUnit.Framework;
public sealed class BasinFlowAppearanceTests
{
    [Test] public void RealTapFillAndEmptySwitchingDriveFlow()
    {
        var g=new Expedition{scares=false,silence=999,minutes=740};g.enemies.Clear();
        var lot=g.parcels.Find(p=>p.Find(Fixture.Sink)!=null&&p.Find(Fixture.Sink).state.stock>0);
        Assert.NotNull(lot);var sink=lot.Find(Fixture.Sink);g.level=lot.Level;
        g.X=g.CameraX=sink.X;g.Z=g.CameraZ=sink.Z-.75f;g.Refresh(true);g.Travel(0);g.Plant();
        int stock=sink.state.stock,water=g.bag.Count(Item.Water);
        Assert.False(BasinFlowAppearance.Flowing(sink,g.pump));
        g.Act(sink,"Switch on");Assert.True(BasinFlowAppearance.Flowing(sink,g.pump));
        for(int i=0;i<stock;i++)g.Act(sink,"Fill");
        Assert.AreEqual(0,sink.state.stock);Assert.AreEqual(water+stock,g.bag.Count(Item.Water));
        Assert.False(BasinFlowAppearance.Flowing(sink,g.pump));g.Act(sink,"Fill");
        Assert.AreEqual(water+stock,g.bag.Count(Item.Water));
        // Existing global pump restoration allows real Fill despite depleted cistern.
        g.pump=true;Assert.True(BasinFlowAppearance.Flowing(sink,g.pump));g.Act(sink,"Fill");
        Assert.AreEqual(water+stock+1,g.bag.Count(Item.Water));Assert.AreEqual(0,sink.state.stock);
        g.Act(sink,"Switch off");Assert.False(BasinFlowAppearance.Flowing(sink,g.pump));
        g.Act(sink,"Switch on");sink.state.broken=true;Assert.False(BasinFlowAppearance.Flowing(sink,g.pump));
        sink.state.broken=false;sink.state.removed=true;Assert.False(BasinFlowAppearance.Flowing(sink,g.pump));
    }
    [Test] public void DropletsRemainBetweenActualSpoutAndDrainAndStillModeIsStable()
    {
        foreach(bool economy in new[]{false,true})
        {
            foreach(bool clinical in new[]{false,true})
            for(int t=0;t<40;t++)
            {
                float y=BasinFlowAppearance.DropY(t*.07f,0,3,false,clinical);
                Assert.That(y,Is.InRange(BasinFlowAppearance.Drain(clinical)+BasinFlowAppearance.DropHeight*.5f,BasinFlowAppearance.Spout(clinical)-BasinFlowAppearance.DropHeight*.5f));
            }
            int n=BasinFlowAppearance.DropCount(economy);Assert.That(n,Is.InRange(2,3));
            for(int i=0;i<n;i++)
            for(int t=0;t<100;t++)
            {
                float time=t*.09f,y=BasinFlowAppearance.DropY(time,i,n,false);
                Assert.That(y,Is.InRange(BasinFlowAppearance.DrainY+BasinFlowAppearance.DropHeight*.5f,
                    BasinFlowAppearance.OutletY-BasinFlowAppearance.DropHeight*.5f));
                Assert.That(BasinFlowAppearance.Ripple(time,false),Is.InRange(.035f,.1001f));
                Assert.AreEqual(BasinFlowAppearance.DropY(0,i,n,true),BasinFlowAppearance.DropY(time,i,n,true));
                Assert.AreEqual(BasinFlowAppearance.Ripple(0,true),BasinFlowAppearance.Ripple(time,true));
            }
        }
    }
}
