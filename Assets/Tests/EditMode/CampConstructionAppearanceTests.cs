using Greywood;
using NUnit.Framework;
public sealed class CampConstructionAppearanceTests
{
    [Test] public void ActualCommittedWorkAndPaidFenceRepairDriveVisuals()
    {
        var g=new Expedition{scares=false,silence=999};g.enemies.Clear();g.Claim();g.Claim();
        g.locker.Add(Item.Wood,20);g.locker.Add(Item.Parts,10);
        var workshop=new Installation{kind=Facility.Workshop,bay=7};
        Assert.True(g.PlaceSite(workshop).StartsWith("Materials committed"));
        Assert.AreEqual(CampBuildLook.MaterialsSet,CampConstructionAppearance.Look(workshop));
        g.Construct(workshop,"Work");Assert.AreEqual(CampBuildLook.MaterialsSet,CampConstructionAppearance.Look(workshop));
        g.Construct(workshop,"Work");Assert.AreEqual(CampBuildLook.Framework,CampConstructionAppearance.Look(workshop));
        g.Construct(workshop,"Work");Assert.AreEqual(CampBuildLook.FinalFit,CampConstructionAppearance.Look(workshop));
        g.Construct(workshop,"Work");Assert.True(workshop.Ready);
        Assert.AreEqual(CampBuildLook.Original,CampConstructionAppearance.Look(workshop));
        var fence=new Installation{kind=Facility.Fence,bay=10};
        Assert.True(g.PlaceSite(fence).StartsWith("Materials committed"));
        while(fence.work>0)g.Construct(fence,"Work");Assert.True(fence.Ready);
        fence.hp=60;Assert.AreEqual(CampBuildLook.Worn,CampConstructionAppearance.Look(fence));
        fence.hp=20;Assert.AreEqual(CampBuildLook.Battered,CampConstructionAppearance.Look(fence));
        fence.hp=0;Assert.AreEqual(CampBuildLook.Wreck,CampConstructionAppearance.Look(fence));
        int parts=g.Stock(Item.Parts);Assert.AreEqual("Repaired",g.Construct(fence,"Repair"));
        Assert.AreEqual(parts-1,g.Stock(Item.Parts));Assert.AreEqual(CampBuildLook.Original,CampConstructionAppearance.Look(fence));
    }
    [Test] public void AppearanceUsesActualRemainingWorkAndRelativeHealth()
    {
        foreach(Facility kind in new[]{Facility.Fence,Facility.Workshop,Facility.Infirmary,Facility.Generator})
        {
            var s=new Installation{kind=kind};
            s.work=s.Plan.time;Assert.AreEqual(CampBuildLook.MaterialsSet,CampConstructionAppearance.Look(s));
            s.work=s.Plan.time*.5f;Assert.AreEqual(CampBuildLook.Framework,CampConstructionAppearance.Look(s));
            s.work=s.Plan.time*.1f;Assert.AreEqual(CampBuildLook.FinalFit,CampConstructionAppearance.Look(s));
            s.work=0;s.hp=0;Assert.AreEqual(CampBuildLook.Wreck,CampConstructionAppearance.Look(s));
            s.hp=100;Assert.AreEqual(CampBuildLook.Original,CampConstructionAppearance.Look(s));
        }
        Assert.AreEqual(7,CampConstructionAppearance.Cap(false));Assert.AreEqual(4,CampConstructionAppearance.Cap(true));
        var upgraded=new Installation{kind=Facility.Fence,rank=3,hp=100};
        Assert.AreEqual(CampBuildLook.Worn,CampConstructionAppearance.Look(upgraded));
        Assert.AreNotEqual(CampConstructionAppearance.VisualKey(upgraded,false),CampConstructionAppearance.VisualKey(upgraded,true));
        Assert.AreEqual(CampBuildLook.Original,CampConstructionAppearance.Look(new Installation{kind=Facility.Store,work=15}));
    }
}
