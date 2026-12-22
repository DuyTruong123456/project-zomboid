using System;
using Greywood;
public static class PalisadeBracingChecks
{
    static void Need(bool ok,string why){if(!ok)throw new Exception("Palisade bracing: "+why);}
    static void At(Expedition g,float x,float z){g.X=g.CameraX=x;g.Z=g.CameraZ=z;g.level=0;g.Refresh(true);g.Plant();}
    public static Expedition Built(out Installation fence)
    {
        var g=new Expedition{scares=false,silence=999,minutes=450};g.enemies.Clear();g.Refresh(true);g.Claim();g.Claim();g.camp.nextRaid=99;
        g.locker.Add(Item.Wood,6);g.locker.Add(Item.Parts,3);
        At(g,-2,-6);
        fence=new Installation{kind=Facility.Fence,bay=0};
        Need(g.CheckSite(fence)=="","real viable entrance path: "+g.CheckSite(fence));
        Need(g.PlaceSite(fence).StartsWith("Materials committed")&&g.locker.Count(Item.Wood)==4,"finite original placement");
        Need(g.CheckBrace(fence)=="Repair the palisade fully first","unfinished fixture");
        g.Construct(fence,"Work");g.Construct(fence,"Work");Need(fence.Ready&&fence.hp==100,"original construction completed");
        At(g,-4.6f,-7);return g;
    }
    public static void Paid()
    {
        var g=Built(out var fence);var b=fence.Bounds;int xp=g.SkillXP(PlayerSkill.Workshop);int point=g.MissionSkillPoints;
        At(g,0,0);Need(g.CheckBrace(fence)=="Stand beside the actual palisade","cannot remotely improve from menu");
        At(g,-4.6f,-7);Need(g.CheckBrace(fence)=="","actual approach: "+g.CheckBrace(fence));
        g.obstacles.Add(new Block(-4.95f,-7,.10f,1.3f));Need(g.CheckBrace(fence)=="Clear the approach to the palisade","actual obstruction prevents cross-wall work");
        g.Refresh(true);fence.hp=80;Need(g.CheckBrace(fence)=="Repair the palisade fully first","no bypass of ordinary paid repair");
        Need(g.Construct(fence,"Repair")=="Repaired"&&fence.hp==100,"existing finite repair retained");
        xp=g.SkillXP(PlayerSkill.Workshop);float now=g.MealNow;int wood=g.locker.Count(Item.Wood),scrap=g.locker.Count(Item.Parts);
        while(g.locker.Take(Item.Parts)){}
        Need(g.Construct(fence,Expedition.BraceAction)=="Need 2 planks and 1 scrap"&&g.locker.Count(Item.Wood)==wood&&g.MealNow==now&&!fence.braced,"atomic shortage");
        g.locker.Add(Item.Parts,scrap);
        int shape=CampConstructionAppearance.VisualKey(fence,false);
        Need(g.Construct(fence,Expedition.BraceAction)=="Cross-bracing installed","paid brace");
        Need(fence.braced&&fence.MaxHealth==140&&fence.hp==140&&g.locker.Count(Item.Wood)==wood-2&&g.locker.Count(Item.Parts)==scrap-1&&g.MealNow==now+20,"actual finite structural gain and time");
        Need(g.SkillXP(PlayerSkill.Workshop)==xp&&g.MissionSkillPoints==point&&fence.Bounds.w==b.w&&fence.Bounds.d==b.d&&CampConstructionAppearance.VisualKey(fence,false)!=shape,"no reward, no path footprint change, real visual key");
        now=g.MealNow;Need(g.Construct(fence,Expedition.BraceAction)=="Already cross-braced"&&g.MealNow==now,"one-time only");
        Need(g.Construct(fence,"Upgrade")=="Upgraded"&&fence.hp==190&&fence.MaxHealth==190,"old rank upgrade coexists");
    }
    public static void Wave()
    {
        var plain=Built(out var basic);var braced=Built(out var bonus);
        Need(braced.BracePalisade(bonus)=="Cross-bracing installed","actual paid brace before wave");
        foreach(var g in new[]{plain,braced})
        {
            g.scares=true;
            g.day=2;g.minutes=750;g.clockResidual=0;g.camp.heat=35;g.camp.nextRaid=2;
            At(g,80,80);g.enemies.Add(new Infected(1001,5,15));g.enemies.Add(new Infected(1002,6,-15));
            g.Advance(5);Need(g.camp.physicalRaid,"actual finite attackers started");
        }
        for(int i=0;i<45&&basic.hp==100;i++){plain.Advance(5);braced.Advance(5);}
        Need(basic.hp<100&&bonus.hp==basic.hp+40,"actual identical arrived raider damage leaves added capacity");
        foreach(var e in braced.enemies)e.hp=0;braced.Advance(5);braced.Progress();
        At(braced,-4.6f,-7);braced.locker.Add(Item.Parts,1);
        Need(braced.Construct(bonus,"Repair")=="Repaired"&&bonus.hp==140&&bonus.braced,"existing finite repair preserves structural maximum");
    }
    public static void Reclaim()
    {
        var g=Built(out var fence);int wood=g.locker.Count(Item.Wood),points=g.MissionSkillPoints,xp=g.SkillXP(PlayerSkill.Workshop);
        float time=g.MealNow;At(g,0,0);
        Need(g.ReclaimStructure(fence)=="Stand beside the actual structure"&&g.camp.sites.Contains(fence),"remote no mutation");
        At(g,-4.6f,-7);fence.raidRecoveryPending=true;Need(g.ReclaimStructure(fence)=="Finish the raid recovery first","cannot erase pending real repair");fence.raidRecoveryPending=false;
        var worker=g.camp.people[0];worker.joined=true;worker.homeId=g.camp.id;worker.bay=fence.bay;
        Need(g.ReclaimStructure(fence)=="Reassign the structure's workers first","assigned resident blocks removal");worker.bay=-1;worker.joined=false;
        g.locker.limit=g.locker.Load;Need(g.ReclaimStructure(fence)=="Free locker space"&&g.locker.Count(Item.Wood)==wood&&g.MealNow==time,"full storage atomically rejects");
        g.locker.limit=90;
        Need(g.ReclaimStructure(fence)=="Structure reclaimed • 1 plank"&&!g.camp.sites.Contains(fence)&&g.locker.Count(Item.Wood)==wood+1&&g.MealNow==time+10,"actual finite refund and physical deletion");
        Need(g.MissionSkillPoints==points&&g.SkillXP(PlayerSkill.Workshop)==xp&&g.ReclaimStructure(fence)=="Choose a built raised bed or palisade","no payout/duplicate");
        At(g,-2,-6);var bed=new Installation{kind=Facility.Garden,bay=0};
        Need(g.PlaceSite(bed).StartsWith("Materials committed"),"actual reused freed placement bay");g.Construct(bed,"Work");g.Construct(bed,"Work");
        At(g,-4.6f,-7);bed.crop=1;Need(g.ReclaimStructure(bed)=="Harvest or clear the crop first","actual planted crop protected");bed.crop=-1;bed.hp=0;
        wood=g.locker.Count(Item.Wood);time=g.MealNow;Need(g.ReclaimStructure(bed)=="Wreck cleared • no reusable wood"&&!g.camp.sites.Contains(bed)&&g.locker.Count(Item.Wood)==wood&&g.MealNow==time+10,"real damaged structure clears with no free plank");
        Console.WriteLine("Reclaim: actual finite construction refund, freed bay, crop/crew/raid/remote/full locker exclusions, no duplicate payout");
    }
    public static void Weather()=>PalisadeWeatherChecks.Run();
    public static void Run(){Paid();Wave();Reclaim();Weather();Console.WriteLine("Palisade bracing: actual valid construction and approach, atomic resources, one-time +40 structural health, unchanged route and original upgrade/real wave damage/repair passed");}
}
