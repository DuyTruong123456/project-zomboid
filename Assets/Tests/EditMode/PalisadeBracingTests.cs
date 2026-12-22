using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class PalisadeBracingTests
{
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Plant();}
    static Expedition Build(out Installation fence)
    {
        var g=new Expedition{scares=false,silence=999,minutes=450};g.enemies.Clear();g.Refresh(true);g.Claim();g.Claim();g.camp.nextRaid=99;
        g.locker.Add(Item.Wood,6);g.locker.Add(Item.Parts,3);At(g,-2,-6);
        fence=new Installation{kind=Facility.Fence,bay=0};
        Assert.AreEqual("",g.CheckSite(fence));Assert.True(g.PlaceSite(fence).StartsWith("Materials committed"));
        g.Construct(fence,"Work");g.Construct(fence,"Work");Assert.True(fence.Ready);At(g,-4.6f,-7);return g;
    }
    [Test] public void GenuineWeatherWearAndPaidMaintenacePersist()
    {
        PalisadeWeatherChecks.Run();var g=PalisadeWeatherChecks.Aged(out var fence);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.AreEqual(fence.weatherDamage,copy.camp.At(0).weatherDamage,.001f);
            Assert.AreEqual(fence.weatherMinutes,copy.camp.At(0).weatherMinutes,.001f);
            Assert.AreEqual(fence.hp,copy.camp.At(0).hp,.001f);
        }finally{if(File.Exists(path))File.Delete(path);}
        Assert.AreNotEqual("Rain wear",FieldLocalization.Translate("Rain wear",true));
        var worn=new Installation{kind=Facility.Fence,hp=92,weatherDamage=8};Assert.AreEqual(CampBuildLook.Worn,CampConstructionAppearance.Look(worn));
    }
    [Test] public void ActualPhysicalApproachAndFiniteMaterialsAreRequired()
    {
        var g=Build(out var fence);
        At(g,0,0);Assert.AreEqual("Stand beside the actual palisade",g.CheckBrace(fence));
        At(g,-4.6f,-7);Assert.AreEqual("",g.CheckBrace(fence));
        g.obstacles.Add(new Block(-4.95f,-7,.1f,1.3f));Assert.AreEqual("Clear the approach to the palisade",g.CheckBrace(fence));
        g.Refresh(true);fence.hp=90;Assert.AreEqual("Repair the palisade fully first",g.CheckBrace(fence));
        Assert.AreEqual("Repaired",g.Construct(fence,"Repair"));int w=g.locker.Count(Item.Wood),p=g.locker.Count(Item.Parts);
        int xp=g.SkillXP(PlayerSkill.Workshop);float t=g.MealNow;var bounds=fence.Bounds;
        Assert.AreEqual("Cross-bracing installed",g.Construct(fence,Expedition.BraceAction));
        Assert.AreEqual(w-2,g.locker.Count(Item.Wood));Assert.AreEqual(p-1,g.locker.Count(Item.Parts));
        Assert.AreEqual(t+20,g.MealNow,.01f);Assert.AreEqual(xp,g.SkillXP(PlayerSkill.Workshop));
        Assert.AreEqual(140,fence.hp);Assert.AreEqual(140,fence.MaxHealth);Assert.AreEqual(bounds.w,fence.Bounds.w);Assert.AreEqual(bounds.d,fence.Bounds.d);
        Assert.AreEqual("Already cross-braced",g.Construct(fence,Expedition.BraceAction));
    }
    [Test] public void AddedIntegrityAndOriginalRankRepairPersistWithActualSave()
    {
        var g=Build(out var fence);
        Assert.AreEqual("Cross-bracing installed",g.BracePalisade(fence));
        Assert.AreEqual("Upgraded",g.Construct(fence,"Upgrade"));Assert.AreEqual(190,fence.MaxHealth);
        int visual=CampConstructionAppearance.VisualKey(fence,false);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));g=SaveSlots.Read(path);Assert.NotNull(g);
            fence=g.camp.At(0);Assert.True(fence.braced);Assert.AreEqual(190,fence.hp);Assert.AreEqual(190,fence.MaxHealth);
            Assert.AreEqual(visual,CampConstructionAppearance.VisualKey(fence,false));
            fence.hp=110;g.locker.Add(Item.Parts);Assert.AreEqual("Repaired",g.Construct(fence,"Repair"));Assert.AreEqual(190,fence.hp);
            Assert.AreEqual("Already cross-braced",g.BracePalisade(fence));
        } finally {File.Delete(path);}
        var legacy=JsonUtility.FromJson<Installation>("{\"kind\":5,\"hp\":100,\"rank\":1}");
        Assert.False(legacy.braced);Assert.AreEqual(100,legacy.MaxHealth);
    }
    [Test] public void ReclaimedBayAndFiniteRefundSurviveActualSave()
    {
        var g=Build(out var fence);int old=g.locker.Count(Item.Wood);float time=g.MealNow;
        Assert.AreEqual("Structure reclaimed • 1 plank",g.Construct(fence,Expedition.ReclaimAction));
        Assert.IsNull(g.camp.At(0));Assert.AreEqual(old+1,g.locker.Count(Item.Wood));Assert.AreEqual(time+10,g.MealNow,.01f);
        Assert.AreEqual("Choose a built raised bed or palisade",g.ReclaimStructure(fence));
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            Assert.IsNull(copy.camp.At(0));Assert.AreEqual(old+1,copy.locker.Count(Item.Wood));
            At(copy,-2,-6);Assert.AreEqual("",copy.CheckSite(new Installation{kind=Facility.Garden,bay=0}));
        } finally {File.Delete(path);}
        foreach(string key in new[]{"Reclaim • 1 plank • 10 min","Clear wreck • 10 min","Structure reclaimed • 1 plank","Wreck cleared • no reusable wood"})
            Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));
    }
    [Test] public void BilingualLabelsAndRenderedStateAreStable()
    {
        foreach(string key in new[]{"Already cross-braced","Cross-bracing installed","Stand beside the actual palisade","Clear the approach to the palisade","Need 2 planks and 1 scrap","Cross-bracing • +40 structural HP","Brace • 2 planks + 1 scrap • 20 min"})
        {Assert.AreEqual(key,FieldLocalization.Translate(key,false));Assert.AreNotEqual(key,FieldLocalization.Translate(key,true));}
        var fence=new Installation{kind=Facility.Fence};int original=CampConstructionAppearance.VisualKey(fence,false);
        fence.braced=true;fence.hp=140;Assert.AreNotEqual(original,CampConstructionAppearance.VisualKey(fence,false));
        Assert.AreEqual(CampBuildLook.Original,CampConstructionAppearance.Look(fence));
        fence.hp=20;Assert.AreEqual(CampBuildLook.Battered,CampConstructionAppearance.Look(fence));
        fence.hp=0;Assert.AreEqual(CampBuildLook.Wreck,CampConstructionAppearance.Look(fence));
    }
}
