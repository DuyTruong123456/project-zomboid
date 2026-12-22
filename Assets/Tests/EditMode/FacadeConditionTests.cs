using System.Collections.Generic;
using Greywood;
using NUnit.Framework;
public sealed class FacadeConditionTests
{
    [Test] public void AddressesUseUniqueStableRealResidentialFrontWallPositions()
    {
        var numberSet=new HashSet<int>();int count=0;
        foreach(var h in County.Generate())
        {
            if(!FacadeConditionPlanner.TryResidenceHardware(h,out int index,out float x,out int number))continue;
            count++;Assert.True(numberSet.Add(number));Assert.AreEqual(100+h.id,number);
            Assert.True(h.plan<=Plan.Flat||h.plan==Plan.Cabin);Assert.IsNull(h.below);
            var b=h.walls[index];var door=h.Find(Fixture.Door);
            Assert.That(System.Math.Abs(x-b.x)+.24f,Is.LessThanOrEqualTo(b.w*.5f));
            Assert.That(System.Math.Abs(x-door.x),Is.GreaterThanOrEqualTo(.76f));
            Assert.That(System.Math.Abs(b.z-door.z),Is.LessThanOrEqualTo(.22f));
        }
        Assert.Greater(count,40);
    }
    [Test] public void ActualExteriorPaneFrostRequiresClosedIntactGlassAndRealWeather()
    {
        var g=new Expedition{day=CountySeasonChecks.FrostDay(),minutes=325};var w=g.ByKey(19).Find(Fixture.Window);
        Assert.AreEqual(GroundFrost.Heavy,FacadeConditionPlanner.WindowFrost(w,CountyFrostAppearance.Condition(g)));
        w.state.open=true;Assert.AreEqual(GroundFrost.None,FacadeConditionPlanner.WindowFrost(w,GroundFrost.Heavy));w.state.open=false;
        w.state.boarded=true;Assert.AreEqual(GroundFrost.None,FacadeConditionPlanner.WindowFrost(w,GroundFrost.Heavy));w.state.boarded=false;
        w.state.broken=true;Assert.AreEqual(GroundFrost.None,FacadeConditionPlanner.WindowFrost(w,GroundFrost.Heavy));w.state.broken=false;
        g.minutes=740;Assert.AreEqual(GroundFrost.None,FacadeConditionPlanner.WindowFrost(w,CountyFrostAppearance.Condition(g)));
    }
    [Test] public void DistrictAndBuildingStoriesStayDistinctAndRespectAuthoredLandmarks()
    {
        var county=County.Generate();var stories=new HashSet<FacadeStory>();
        Assert.AreEqual(FacadeStory.EvacuationNotice,FacadeConditionPlanner.Story(county.Find(h=>h.id==19)));
        Assert.AreEqual(FacadeStory.None,FacadeConditionPlanner.Story(county.Find(h=>h.id==Parcel.Police)));
        Assert.AreEqual(FacadeStory.None,FacadeConditionPlanner.Story(county.Find(h=>h.id==Parcel.Mercy)));
        Assert.AreEqual(FacadeStory.None,FacadeConditionPlanner.Story(county.Find(h=>h.id==Parcel.Mall)));
        foreach(var h in county)
        foreach(var floor in new[]{h,h.above})
        {
            if(floor==null)continue;
            var before=floor.items.Count;
            var story=FacadeConditionPlanner.Story(floor);stories.Add(story);
            Assert.AreEqual(story,FacadeConditionPlanner.Story(floor));
            if(floor.below!=null)Assert.AreEqual(FacadeStory.None,story);
            if(story==FacadeStory.Storefront)
            {
                Assert.IsNotEmpty(FacadeConditionPlanner.SignText(floor));
                Assert.False(FacadeConditionPlanner.Lit(floor,false));
                var panel=floor.Find(Fixture.Panel);
                if(panel!=null&&floor.Find(Fixture.Generator)==null)
                {
                    bool old=panel.state.on;
                    panel.state.on=false;Assert.False(FacadeConditionPlanner.Lit(floor,true));
                    panel.state.on=true;Assert.True(FacadeConditionPlanner.Lit(floor,true));
                    panel.state.on=old;
                }
            }
            var selected=FacadeConditionPlanner.Selected(floor);
            Assert.LessOrEqual(selected.Count,FacadeConditionPlanner.PassageCap);
            CollectionAssert.AreEqual(selected,FacadeConditionPlanner.Selected(floor));
            foreach(int id in selected)Assert.True(FacadeConditionPlanner.Passage(floor.items.Find(o=>o.id==id)));
            foreach(var f in floor.items)if(f.kind==Fixture.InnerDoor)Assert.False(FacadeConditionPlanner.Passage(f));
            Assert.AreEqual(before,floor.items.Count);
        }
        Assert.GreaterOrEqual(stories.Count,6);
    }
    [Test] public void ActualPanelAndBarricadeDamageAreIndependentAndRepairClearsDamage()
    {
        var h=County.Generate().Find(p=>p.id==19);
        foreach(var f in new[]{h.Find(Fixture.Door),h.Find(Fixture.Window)})
        {
            Assert.True(FacadeConditionPlanner.Passage(f));var s=f.state;
            var look=FacadeConditionPlanner.Look(f);
            Assert.True(look.visible);Assert.False(look.broken);Assert.False(look.boarded);
            Assert.False(FacadeConditionPlanner.PanelCracked(look));Assert.False(FacadeConditionPlanner.BoardScuffed(look));
            s.condition=55;look=FacadeConditionPlanner.Look(f);Assert.True(FacadeConditionPlanner.PanelCracked(look));
            s.boarded=true;s.barricadeIntegrity=100;
            look=FacadeConditionPlanner.Look(f);Assert.True(look.boarded);Assert.AreEqual(2,look.panelTier);Assert.AreEqual(0,look.boardTier);
            Assert.False(FacadeConditionPlanner.BoardScuffed(look));
            s.barricadeIntegrity=20;
            look=FacadeConditionPlanner.Look(f);Assert.True(FacadeConditionPlanner.BoardScuffed(look));Assert.AreEqual(2,look.panelTier);
            s.boarded=false;s.barricadeIntegrity=0;
            look=FacadeConditionPlanner.Look(f);Assert.False(FacadeConditionPlanner.BoardScuffed(look));Assert.True(FacadeConditionPlanner.PanelCracked(look));
            s.broken=true;s.condition=0;
            look=FacadeConditionPlanner.Look(f);Assert.True(look.broken);Assert.False(FacadeConditionPlanner.PanelCracked(look));
            s.broken=false;s.condition=100;
            look=FacadeConditionPlanner.Look(f);Assert.False(look.broken);Assert.False(FacadeConditionPlanner.PanelCracked(look));
            s.removed=true;look=FacadeConditionPlanner.Look(f);Assert.False(look.visible);Assert.AreEqual(-1,look.boardTier);
        }
    }
}
